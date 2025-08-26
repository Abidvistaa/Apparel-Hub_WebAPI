using Application.Model;
using Application.Model.Models;
using Application.Service;
using Application.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Transactions;

namespace Application.Web.Controllers
{
    [Authorize]
    public class IncomingProductController : ControllerBase
    {
        private readonly IIncomingProductService incomingProductService;
        private readonly IAcLogIncomingProductService acLogIncomingProductService;
        private readonly IIncomingService incomingService;
        private readonly IProductCodeService productCodeService;
        public IncomingProductController(
            IIncomingProductService _incomingProductService,
            IAcLogIncomingProductService _acLogIncomingProductService,
            IIncomingService _incomingService,
            IProductCodeService _productCodeService
            )
        {
            incomingProductService = _incomingProductService;
            acLogIncomingProductService = _acLogIncomingProductService;
            incomingService = _incomingService;
            productCodeService = _productCodeService;
        }

        public async Task<IActionResult> GetIncomingProduct(int id)
        {
            var item = await this.incomingProductService.GetByIdAsync(id);

            return Ok(item);
        }

        public async Task<IActionResult> GetIncomingProductList()
        {
            var items = await incomingProductService.GetAllAsync();

            var list = items
                .Where(x => x.Status != "Out")
                .OrderByDescending(x => x.ActionDate);

            return Ok(list);
        }
        public async Task<IActionResult> GetPagedIncomingProductList(int currentPageNumber = 1)
        {
            var items = await incomingProductService.GetAllAsync();

            const int pageSize = 50;
            var totalItems = items.Where(x => x.Status != "Out").Count();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            if (currentPageNumber > totalPages)
                return Ok(new { message = "No more data", data = new List<Product>() });

            var data = items
                .Where(x => x.Status != "Out")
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
        public async Task<ActionResult> GetfilteredProductCodeByIncBarcode(string barcode)
        {
            var IncProList = await incomingProductService.GetAllAsync();
            var filteredCodeList = IncProList.Where(x => x.Barcode == barcode).ToList();

            return Ok(filteredCodeList);
        }
        public async Task<IActionResult> GetBycycleStatusForBarcode(string incBar)
        {
            var bycyclestatus = "";

            var incProductlist = await incomingProductService.GetAllAsync();
            var incProObj = incProductlist.Where(x => x.Barcode == incBar).FirstOrDefault();

            var productCodeList = await productCodeService.GetAllAsync(); 
            var proCodeObj = productCodeList
                .Where(x => !string.IsNullOrEmpty(x.AlphaNumericCode)
                && x.AlphaNumericCode.Equals(incProObj.AlphaNumericCode) && x.Status == "Active").ToList().FirstOrDefault();

            bycyclestatus = proCodeObj.BycycleStatus;

            return Ok(bycyclestatus);
        }

        public async Task<string> GetBarcodeIdLastPart(string idPrefix)
        {
            var products = await incomingProductService.GetAllAsync();

            products = products
                .Where(p => p.Barcode.StartsWith(idPrefix))
                .ToList(); 

            var maxIdValue = products
                .Select(p =>
                {
                    var extractedSuffix = p.Barcode.Substring(idPrefix.Length);//This line extracts the part of the barcode that comes after the prefix.
                    return int.TryParse(extractedSuffix, out int number) ? number : 0;
                })
                .DefaultIfEmpty(0)
                .Max();

            int suffix = maxIdValue + 1;
            return suffix.ToString("D4");
        }

        [HttpPost]
        public async Task<ActionResult> CreateIncomingProduct(IncomingProduct incomingproduct)
        {
            bool isSuccess = false;
            var message = "";
            string barcode;
            try
            {
                // Generate barcode number 
                string year = DateTime.Now.Year.ToString().Substring(2);
                string month = DateTime.Now.Month.ToString().PadLeft(2, '0');
                string idFirstPart = "9" + year + month;
                string idLastPart = await GetBarcodeIdLastPart(idFirstPart);
                barcode = idFirstPart + idLastPart;

                var procodeList = await productCodeService.GetAllAsync();
                var checkBicycle = procodeList.Where(x=>x.AlphaNumericCode==incomingproduct.AlphaNumericCode && x.Code == incomingproduct.NumericCode).FirstOrDefault();

                if (checkBicycle.BycycleStatus == "Yes")
                {
                    if (incomingproduct.Weight == 0 || incomingproduct.BycycleUnit == 0)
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
                    if (incomingproduct.Weight == 0)
                    {
                        return Ok(new
                        {
                            isSuccess = false,
                            message = "Please enter valid Weight!"
                        });
                    }
                }

                IncomingProduct productToSave = new IncomingProduct
                {
                    Barcode = barcode,
                    IncomingNo = incomingproduct.IncomingNo.Substring(0, 5),
                    Nickname = incomingproduct.Nickname,
                    AlphaNumericCode = incomingproduct.AlphaNumericCode,
                    NumericCode = incomingproduct.NumericCode,
                    Weight = incomingproduct.Weight,
                    Boxweight = incomingproduct.Boxweight,
                    ActionDate = DateTime.Now,
                    ActionBy = incomingproduct.ActionBy,
                    GaylordWeight = incomingproduct.GaylordWeight,
                    WoodenWeight = incomingproduct.WoodenWeight,
                    BycycleUnit = incomingproduct.BycycleUnit,
                    Status = "In"
                };

                // Create product
                await incomingProductService.AddAsync(productToSave);

                //Now, Save a record to AcLogIncomingProduct
                AcLogIncomingProduct aclogToSave = new AcLogIncomingProduct
                {
                    FId = productToSave.Id,
                    IncomingNo = incomingproduct.IncomingNo.Substring(0, 5),
                    Nickname = incomingproduct.Nickname,
                    AlphaNumericCode = incomingproduct.AlphaNumericCode,
                    NumericCode = incomingproduct.NumericCode,
                    Weight = incomingproduct.Weight,
                    Boxweight = incomingproduct.Boxweight,
                    ActionDate = DateTime.Now,
                    ActionBy = incomingproduct.ActionBy,
                    GaylordWeight = incomingproduct.GaylordWeight,
                    WoodenWeight = incomingproduct.WoodenWeight,
                    BycycleUnit = incomingproduct.BycycleUnit,
                    Status = "In",
                    ActionStatus = "created"
                };
                await acLogIncomingProductService.AddAsync(aclogToSave);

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
        public async Task<ActionResult> DeleteIncomingProduct(int id, string actionBy)
        {
            bool isSuccess = false;
            var message = "";
            var incomingProduct = await incomingProductService.GetByIdAsync(id);

            if (incomingProduct != null)
            {
                try
                {
                    AcLogIncomingProduct aclogToSave = new AcLogIncomingProduct
                    {
                        FId = incomingProduct.Id,
                        Nickname = incomingProduct.Nickname,
                        AlphaNumericCode = incomingProduct.AlphaNumericCode,
                        NumericCode = incomingProduct.NumericCode,
                        Weight = incomingProduct.Weight,
                        Packing = incomingProduct.Packing,
                        Boxweight = incomingProduct.Boxweight,
                        Barcode = incomingProduct.Barcode,
                        IncomingNo = incomingProduct.IncomingNo,
                        ActionBy = actionBy,
                        ActionStatus = "deleted",
                        ActionDate = DateTime.Now,
                        GaylordWeight = incomingProduct.GaylordWeight,
                        WoodenWeight = incomingProduct.WoodenWeight,
                        BycycleUnit = incomingProduct.BycycleUnit,
                        Status = incomingProduct.Status
                    };
                    await acLogIncomingProductService.AddAsync(aclogToSave);

                    // Now, Delete incomingProduct
                    await incomingProductService.DeleteAsync(id);
                    isSuccess = true;
                    message = "Successfully deleted.";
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
        public async Task<ActionResult> MultiDeleteIncomingProduct(IEnumerable<int> productIds, string actionBy)
        {
            bool isSuccess = false;
            string message = "";
            foreach (var item in productIds)
            {
                var product = await incomingProductService.GetByIdAsync(item);
                if (product != null)
                {

                    AcLogIncomingProduct aclogToSave = new AcLogIncomingProduct
                    {
                        FId = product.Id,
                        Nickname = product.Nickname,
                        AlphaNumericCode = product.AlphaNumericCode,
                        NumericCode = product.NumericCode,
                        Weight = product.Weight,
                        Packing = product.Packing,
                        Boxweight = product.Boxweight,
                        Barcode = product.Barcode,
                        IncomingNo = product.IncomingNo,
                        ActionBy = actionBy,
                        ActionStatus = "deleted",
                        ActionDate = DateTime.Now,
                        GaylordWeight = product.GaylordWeight,
                        WoodenWeight = product.WoodenWeight,
                        BycycleUnit = product.BycycleUnit,
                        Status = product.Status
                    };
                    await acLogIncomingProductService.AddAsync(aclogToSave);

                    // Now, Delete incomingProduct
                    await incomingProductService.DeleteAsync(item);

                    isSuccess = true;
                    message = "Successfully deleted.";
                }
            }
            return Ok(new
            {
                isSuccess,
                message
            });
        }
    }
}
