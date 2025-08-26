using Application.Model;
using Application.Model.Models;
using Application.Service;
using Application.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Transactions;

namespace Application.Web.Controllers
{
    [Authorize]
    public class ProductController : ControllerBase
    {
        private readonly IProductService productService;
        private readonly IProductHistoryService productHistoryService;
        private readonly IDeletedProductService deletedProductService;
        private readonly IProductOutService productOutService;
        private readonly IProductOutHistoryService productOutHistoryService;
        private readonly IProductCodeService productCodeService;
        private readonly IContainerService containerService;
        private readonly ICustomerService customerService;
        private readonly IReserveQtyService reserveQtyService;
        private readonly AppDBContext dbContext;
        public ProductController(
            IProductService _productService,
            IProductHistoryService _productHistoryService,
            IDeletedProductService _deletedProductService,
            IProductOutService _productOutService,
            IProductOutHistoryService _productOutHistoryService,
            IProductCodeService _productCodeService,
            IContainerService _containerService,
            ICustomerService _customerService,
            IReserveQtyService _reserveQtyService,
            AppDBContext _dbContext
            )
        {
            productService = _productService;
            productHistoryService = _productHistoryService;
            deletedProductService = _deletedProductService;
            productOutService = _productOutService;
            productOutHistoryService = _productOutHistoryService;
            productCodeService = _productCodeService;
            containerService = _containerService;
            customerService = _customerService;
            reserveQtyService = _reserveQtyService;
            dbContext = _dbContext;
        }

        //Status = 0=> ProductOut; Status = 1=> ProductWeight; Status = 2=> DeletedProduct;
        //ProductHistory table=> store Added data, also change status=2 for deleted data; DeletedProduct=> store Deleted data
        #region ------- Weight Product -----------
        public async Task<IActionResult> GetProduct(string id)
        {
            var items = await productService.GetAllAsync();
            var item = items.Where(x => x.Id == id).FirstOrDefault();
            return Ok(item);
        }

        public async Task<IActionResult> GetProductList()
        {
            var items = await productService.GetAllAsync();
            var proCodeList = await productCodeService.GetAllAsync();

            var list = items
                .Where(x => x.Status == 1)
                .Select(item =>
                {
                    var proCodeObj = proCodeList.Where(x => x.AlphaNumericCode == item.AlphanumericCode && item.NumericCode == item.NumericCode).FirstOrDefault();

                    return new ProductViewModel
                    {
                        Id = item.Id,
                        Department = proCodeObj ?.ProductType,
                        NumericCode = item.NumericCode,
                        AlphanumericCode = item.AlphanumericCode,
                        Weight = item.Weight,
                        BycycleUnit = item.BycycleUnit,
                        ActionDate = item.ActionDate,
                        ActionBy = item.ActionBy
                    };
                })
                .OrderByDescending(x => x.ActionDate);

            return Ok(list);
        }
        public async Task<IActionResult> GetPagedProductList(int currentPageNumber = 1)
        {
            var items = await productService.GetAllAsync();
            var proCodeList = await productCodeService.GetAllAsync();

            const int pageSize = 50;
            var totalItems = items.Where(x => x.Status == 1).Count();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            if (currentPageNumber > totalPages)
                return Ok(new { message = "No more data", data = new List<Product>() });

            var data = items
                .Where(x => x.Status == 1)
                .Select(item =>
                {
                    var proCodeObj = proCodeList.Where(x => x.AlphaNumericCode == item.AlphanumericCode && item.NumericCode == item.NumericCode).FirstOrDefault();

                    return new ProductViewModel
                    {
                        Id = item.Id,
                        Department = proCodeObj?.ProductType,
                        NumericCode = item.NumericCode,
                        AlphanumericCode = item.AlphanumericCode,
                        Weight = item.Weight,
                        BycycleUnit = item.BycycleUnit,
                        ActionDate = item.ActionDate,
                        ActionBy = item.ActionBy
                    };
                })
                .OrderBy(p => p.ActionDate)
                .Skip((currentPageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Ok(new
            {
                currentPageNumber,
                maxRowsPerPage = pageSize,
                totalItems,
                totalPages,
                showingItems = data.Count(),
                data
            });
        }
        public async Task<string> GetBarcodeIdLastPart(string idPrefix)
        {
            var products = await productService.GetAllAsync();

            products = products
                .Where(p => p.BarcodeId.StartsWith(idPrefix))
                .ToList(); 

            var maxIdValue = products
                .Select(p =>
                {
                    var extractedSuffix = p.BarcodeId.Substring(idPrefix.Length);//This line extracts the part of the barcode that comes after the prefix.
                    return int.TryParse(extractedSuffix, out int number) ? number : 0;
                })
                .DefaultIfEmpty(0)
                .Max();

            int suffix = maxIdValue + 1;
            return suffix.ToString("D4");
        }

        [HttpPost]
        public async Task<ActionResult> CreateProduct(Product product)
        {
            bool isSuccess = false;
            var message = "";
            string barcode;
            try
            {
                // Generate barcode number 
                string year = DateTime.Now.Year.ToString().Substring(2);
                string month = DateTime.Now.Month.ToString().PadLeft(2, '0');
                string idFirstPart = year + month;
                string idLastPart = await GetBarcodeIdLastPart(idFirstPart);
                barcode = idFirstPart + idLastPart;

                var procodeList = await productCodeService.GetAllAsync();
                var checkBicycle = procodeList.Where(x=>x.AlphaNumericCode == product.AlphanumericCode && x.Code == product.NumericCode).FirstOrDefault();

                if (checkBicycle.BycycleStatus == "Yes")
                {
                    if (product.Weight == 0 || product.BycycleUnit == 0)
                    {
                        return Ok(new
                        {
                            isSuccess = false,
                            message = "Please enter valid Weight or Unit!"
                        });
                    }

                }
                else
                {
                    if (product.Weight == 0)
                    {
                        return Ok(new
                        {
                            isSuccess = false,
                            message = "Please enter valid Weight!"
                        });
                    }
                }

                Product productToSave = new Product
                {
                    Id = barcode,
                    BarcodeId = barcode,
                    AlphanumericCode = product.AlphanumericCode,
                    NumericCode = product.NumericCode,
                    Weight = product.Weight,
                    BycycleUnit = product.BycycleUnit,
                    Status = 1,
                    ActionDate = DateTime.Now,
                    ActionBy = product.ActionBy,
                };

                // Create product
                await productService.AddAsync(productToSave);

                //Now, Save a record 
                ProductHistory productHisToSave = new ProductHistory
                {
                    Id = barcode,
                    BarcodeId = barcode,
                    AlphanumericCode = product.AlphanumericCode,
                    NumericCode = product.NumericCode,
                    Weight = product.Weight,
                    BycycleUnit = product.BycycleUnit,
                    Status = 1,
                    ActionDate = DateTime.Now,
                    ActionBy = product.ActionBy,
                };
                await productHistoryService.AddAsync(productHisToSave);

                isSuccess = true;
                message = "Successfully added.";
            }
            catch (Exception)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Exception occurred!!!"
                });
            }

            return Ok(new
            {
                isSuccess,
                message
            });
        }
        public async Task<ActionResult> DeleteProduct(string id, string actionBy)
        {
            bool isSuccess = false;
            var message = "";

            var productList = await productService.GetAllAsync();
            var product = productList.Where(x => x.Id == id).FirstOrDefault();
            var productHisList = await productHistoryService.GetAllAsync();
            var productHisObj = productHisList.Where(x=>x.Id == product.BarcodeId).FirstOrDefault();

            if (product != null)
            {
                try
                {
                    //Amedig Previous product delete which has no record in ProductHistory(productHis == null)
                    if (productHisObj == null && product != null)
                    {
                        // Save a record deletedProduct
                        DeletedProduct deletedProduct = new DeletedProduct
                        {
                            FId = Int32.Parse(product.BarcodeId),
                            BarcodeId = product.BarcodeId,
                            AlphanumericCode = product.AlphanumericCode,
                            NumericCode = product.NumericCode,
                            Weight = product.Weight,
                            BycycleUnit = product.BycycleUnit,
                            Status = product.Status,
                            ActionDate = DateTime.Now,
                            ActionBy = actionBy
                        };
                        await deletedProductService.AddAsync(deletedProduct);

                        //Now, Delete product
                        dbContext.Products.Remove(product);
                        await dbContext.SaveChangesAsync();

                        isSuccess = true;
                        message = "Successfully deleted.";
                    }

                    //With History 
                    if (productHisObj != null && product != null)
                    {
                        productHisObj.Status = 2;
                        await productHistoryService.UpdateAsync(productHisObj);

                        // Save a record deletedProduct
                        DeletedProduct deletedProduct = new DeletedProduct
                        {
                            FId = Int32.Parse(product.BarcodeId),
                            BarcodeId = product.BarcodeId,
                            AlphanumericCode = product.AlphanumericCode,
                            NumericCode = product.NumericCode,
                            Weight = product.Weight,
                            BycycleUnit = product.BycycleUnit,
                            Status = product.Status,
                            ActionDate = DateTime.Now,
                            ActionBy = actionBy
                        };
                        await deletedProductService.AddAsync(deletedProduct);

                        //Now, Delete product
                        dbContext.Products.Remove(product);
                        await dbContext.SaveChangesAsync();

                        isSuccess = true;
                        message = "Successfully deleted.";
                    }
                }
                catch (Exception)
                {
                    return Ok(new
                    {
                        isSuccess = false,
                        message = "Exception occurred!!!"
                    });
                }
            }

            return Ok(new
            {
                isSuccess,
                message
            });
        }
        public async Task<ActionResult> MultiDeleteProduct(IEnumerable<string> productIds, string actionBy)
        {
            bool isSuccess = false;
            string message = "";
            foreach (var item in productIds)
            {
                var productList = await productService.GetAllAsync();
                var product = productList.Where(x => x.Id == item).FirstOrDefault();
                var productHisList = await productHistoryService.GetAllAsync();
                var productHisObj = productHisList.Where(x => x.Id == product.BarcodeId).FirstOrDefault();

                if (product != null)
                {

                    //Amedig Previous product delete which has no record in ProductHistory(productHis == null)
                    if (productHisObj == null && product != null)
                    {
                        // Save a record deletedProduct
                        DeletedProduct deletedProduct = new DeletedProduct
                        {
                            FId = Int32.Parse(product.BarcodeId),
                            BarcodeId = product.BarcodeId,
                            AlphanumericCode = product.AlphanumericCode,
                            NumericCode = product.NumericCode,
                            Weight = product.Weight,
                            BycycleUnit = product.BycycleUnit,
                            Status = product.Status,
                            ActionDate = DateTime.Now,
                            ActionBy = actionBy
                        };
                        await deletedProductService.AddAsync(deletedProduct);

                        //Now, Delete product
                        dbContext.Products.Remove(product);
                        await dbContext.SaveChangesAsync();

                        isSuccess = true;
                        message = "Successfully deleted.";
                    }

                    //With History 
                    if (productHisObj != null && product != null)
                    {
                        productHisObj.Status = 2;
                        await productHistoryService.UpdateAsync(productHisObj);

                        // Save a record deletedProduct
                        DeletedProduct deletedProduct = new DeletedProduct
                        {
                            FId = Int32.Parse(product.BarcodeId),
                            BarcodeId = product.BarcodeId,
                            AlphanumericCode = product.AlphanumericCode,
                            NumericCode = product.NumericCode,
                            Weight = product.Weight,
                            BycycleUnit = product.BycycleUnit,
                            Status = product.Status,
                            ActionDate = DateTime.Now,
                            ActionBy = actionBy
                        };
                        await deletedProductService.AddAsync(deletedProduct);

                        //Now, Delete product
                        dbContext.Products.Remove(product);
                        await dbContext.SaveChangesAsync();

                        isSuccess = true;
                        message = "Successfully deleted.";
                    }
                }
            }
            return Ok(new
            {
                isSuccess,
                message
            });
        }

        #endregion ------- End Weight Product -----------

        #region ------- Product Out -----------
        [HttpPost]
        public async Task<ActionResult> SaveProductOut(ProductOutViewModel productOut)
        {
            var productList = await productService.GetAllAsync();
            var productOutList = await productOutService.GetAllAsync();
            var proCodeList = await productCodeService.GetAllAsync();
            var productHistoryList = await productHistoryService.GetAllAsync();
            var reserveQtyList = await reserveQtyService.GetAllAsync();
            var containerList = await containerService.GetAllAsync();
            var customerList = await customerService.GetAllAsync();

            bool isSuccess = false;
            var message = string.Empty;

            var productId = string.Empty;
            var containerId = string.Empty;

            if (string.IsNullOrEmpty(productOut.ProductId) || string.IsNullOrEmpty(productOut.OutNo)) 
            {
                productId = productOut.Id.ToString();
                containerId = productOut.ContainerId.ToString();
            }


            var product = productList.Where(x=>x.BarcodeId == productOut.ProductId).FirstOrDefault();
            var productHistory = productHistoryList.Where(x => x.Id == product?.BarcodeId).FirstOrDefault();
            var containerObj = containerList.Where(x => x.OutNo == productOut.OutNo).FirstOrDefault();

            if (product == null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Sorry, Invalid Product Code!"
                });
            }
            else
            {
                productId = product.BarcodeId;
            }

            if (containerObj == null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Sorry, Invalid OutNo!"
                });
            }
            else
            {
                containerId = containerObj.Id.ToString();
            }

            //It is the handling of such rare case in 'Processing', when all the reserve would be deleted from particular invoice of reserve
            var containerObject = containerList.Where(x=>x.Id == int.Parse(containerId)).FirstOrDefault();
            if (containerObject.Status == "processing")
            {
                var multiAlphas = reserveQtyList.Where(x => x.InvoiceNo == containerObject.InvoiceNo);
                var objCount = multiAlphas.Count();
                int zeroReserveCount = 0;
                foreach (var item in multiAlphas)
                {
                    if (item.ReservedQty == 0)
                    {
                        zeroReserveCount = zeroReserveCount + 1;
                    }
                }
                if (objCount == zeroReserveCount)
                {
                    return Ok(new
                    {
                        isSuccess = false,
                        message = "Sorry, This OutNo holding Invoice needs an Estimation. You must have a minimum Reserve Information under the Invoice!"
                    });
                }
            }

            var isExists = productOutList.Where(x=>x.ContainerId == Convert.ToInt32(containerId) && x.ProductId == productId).FirstOrDefault();

            if (isExists !=null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "This product is already added to container!"
                });
            }

            var container = await containerService.GetByIdAsync(int.Parse(containerId));

            var getCustomer = customerList.Where(x=>x.Id == container.CustomerId).FirstOrDefault();

            var Ccode = getCustomer.Ccode.ToString();

            var Countrycode = Ccode.ToCharArray();

            var NCode = product.NumericCode.ToCharArray();

            bool _isExistCcode = false;

            if (Ccode.Length == 1)
            {
                if (NCode[0] == Countrycode[0])
                {
                    _isExistCcode = true;

                }
                else
                {
                    var new_code = proCodeList
                                .Where(x => x.AlphaNumericCode == product.AlphanumericCode
                                            && x.Status == "Active"
                                            && x.Code[0].ToString() == Countrycode[0].ToString())
                                .FirstOrDefault();

                    if (new_code != null)
                    {
                        _isExistCcode = true;
                        product.NumericCode = new_code.Code;
                        await productService.UpdateAsync(product);
                    }
                }
            }

            if (Ccode.Length == 2)
            {
                if (NCode[0] == Countrycode[0] && NCode[1] == Countrycode[1])
                {
                    _isExistCcode = true;

                }
                else
                {
                    var new_code = proCodeList
                                .Where(x => x.AlphaNumericCode == product.AlphanumericCode
                                            && x.Status == "Active"
                                            && x.Code[0].ToString() == Countrycode[0].ToString()
                                            && x.Code[1].ToString() == Countrycode[1].ToString())
                                .FirstOrDefault();

                    if (new_code != null)
                    {
                        _isExistCcode = true;
                        product.NumericCode = new_code.Code;
                        await productService.UpdateAsync(product);
                    }
                }
            }

            if (Ccode.Length == 3)
            {
                if (NCode[0] == Countrycode[0] && NCode[1] == Countrycode[1] && NCode[2] == Countrycode[2])
                {
                    _isExistCcode = true;

                }
                else
                {
                    var new_code = proCodeList
                                .Where(x => x.AlphaNumericCode == product.AlphanumericCode
                                            && x.Status == "Active"
                                            && x.Code[0].ToString() == Countrycode[0].ToString()
                                            && x.Code[1].ToString() == Countrycode[1].ToString()
                                            && x.Code[2].ToString() == Countrycode[2].ToString())
                                .FirstOrDefault();

                    if (new_code != null)
                    {
                        _isExistCcode = true;
                        product.NumericCode = new_code.Code;
                        await productService.UpdateAsync(product);
                    }
                }

            }


            var po = new ProductOut
            {
                OutNo = container.OutNo,
                ContainerId = int.Parse(containerId),
                ProductId = product.Id,
                NumericCode = product.NumericCode,
                AlphanumericCode = product.AlphanumericCode,
                Weight = product.Weight,
                BycycleUnit = product.BycycleUnit,
                Status = product.Status,
                ActionDate = DateTime.Now,
                ActionBy = product.ActionBy,
                IsEstimate = false
            };

            try
            {

                if (_isExistCcode == true)
                {
                    await productOutService.AddAsync(po);
                    // product update after product out.
                    product.Status = 0;
                    await productService.UpdateAsync(product);

                    if (productHistory != null)
                    {
                        productHistory.Status = 0;
                        await productHistoryService.UpdateAsync(productHistory);
                    }

                    // ProductoutHistory creating with status 1 , after productOut.
                    ProductOutHistory productOutHisToSave = new ProductOutHistory
                    {
                        Id = product.Id,
                        Status = 1,
                        NumericCode = product.NumericCode,
                        AlphanumericCode = product.AlphanumericCode,
                        Weight = product.Weight,
                        BycycleUnit = product.BycycleUnit,
                        BarcodeId = product.BarcodeId,
                        ActionDate = DateTime.Now,
                        ActionBy = product.ActionBy
                    };

                    // Create productOutHistory
                    await productOutHistoryService.AddAsync(productOutHisToSave);

                    // update with reserve quantity table
                    var proCode = proCodeList.Where(x=>x.AlphaNumericCode == po.AlphanumericCode).FirstOrDefault();

                    int customerid = container.CustomerId.Value;

                    if (container.Status == "processing")
                    {
                        var reserveQtyAndCustomer = reserveQtyList.Where(x=>x.InvoiceNo == container.InvoiceNo && x.CustomerId == customerid && x.AlphanumericCode == proCode.AlphaNumericCode).FirstOrDefault();
                        if (reserveQtyAndCustomer != null)
                        {
                            reserveQtyAndCustomer.ReservedQty = reserveQtyAndCustomer.ReservedQty - 1;

                            await reserveQtyService.UpdateAsync(reserveQtyAndCustomer);

                            proCode.ReserveQty = proCode.ReserveQty - 1;
                            await productCodeService.UpdateAsync(proCode);
                        }
                    }

                    //When Reservation fulfill the container should be auto closed
                    if (container.Status == "processing")
                    {
                        var multipleAlphas = reserveQtyList.Where(x => x.InvoiceNo == container.InvoiceNo).ToList();
                        var objCount = multipleAlphas.Count();
                        int zeroReserveCount = 0;
                        foreach (var item in multipleAlphas)
                        {
                            if (item.ReservedQty == 0)
                            {
                                zeroReserveCount = zeroReserveCount + 1;
                            }
                        }
                        if (objCount == zeroReserveCount)
                        {
                            container.Status = "closed";
                            containerService.UpdateAsync(container);
                        }
                    }
                }

                else
                {
                    return Ok(new
                    {
                        isSuccess = false,
                        message = "This product didn't match according to Country Code."
                    });
                }
            }
            catch (Exception exp)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Exception occurred!!!"
                });
            }

            return Ok(new
            {
                isSuccess = true,
                message = "Successfully Added"
            });
        }

        [HttpPost]
        public async Task<ActionResult> HardDeleteProductOut(int id)
        {
            bool isSuccess = false;
            var message = "";
            var productOut = await productOutService.GetByIdAsync(id);
            var productList = await productService.GetAllAsync();
            var productHistoryList = await productOutHistoryService.GetAllAsync();
            var proCodeList = await productCodeService.GetAllAsync();
            var containerList = await containerService.GetAllAsync();
            var reserveQtyList = await reserveQtyService.GetAllAsync();

            var container = containerList.Where(x=>x.OutNo == productOut.OutNo).FirstOrDefault();
            var proCode = proCodeList.Where(x=>x.AlphaNumericCode == productOut.AlphanumericCode).FirstOrDefault();

            int customerid = container.CustomerId.Value;

            if (container.Status == "processing")
            {
                var reserveQtyAndCustomer = reserveQtyList.Where(x => x.InvoiceNo == container.InvoiceNo && x.CustomerId == customerid && x.AlphanumericCode == proCode.AlphaNumericCode).FirstOrDefault();

                if (reserveQtyAndCustomer != null)
                {
                    reserveQtyAndCustomer.ReservedQty = reserveQtyAndCustomer.ReservedQty + 1;
                    proCode.ReserveQty = proCode.ReserveQty + 1;

                    await reserveQtyService.UpdateAsync(reserveQtyAndCustomer);
                    await productCodeService.UpdateAsync(proCode);
                }
            }

            if (productOut != null)
            {
                var prod = productList.Where(x=>x.BarcodeId == productOut.ProductId).FirstOrDefault();
                var prodOutHis = productHistoryList.Where(x => x.Id == productOut.ProductId).FirstOrDefault();

                if (prod != null)
                {
                    prod.Status = 1;
                    await productService.UpdateAsync(prod);
                }

                await productOutService.DeleteAsync(id);

                isSuccess = true;
                message = "Successfully Deleted";
            }

            return Ok(new
            {
                isSuccess,
                message
            });
        }
        #endregion ------- End Weight Product -----------
    }
}
