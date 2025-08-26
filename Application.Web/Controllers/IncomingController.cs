using Application.Model;
using Application.Model.Models;
using Application.Service;
using Application.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Transactions;

namespace Application.Web.Controllers
{
    [Authorize]
    public class IncomingController : ControllerBase
    {
        private readonly IIncomingService incomingService;
        private readonly IAcLogIncomingService acLogIncomingService;
        private readonly IVendorService vendorService;
        private readonly IAcLogVendorService acLogVendorService;
        private readonly IIncomingProductService incomingProductService;
        public IncomingController(
            IIncomingService _incomingService,
            IAcLogIncomingService _acLogIncomingService,
            IVendorService _vendorService,
            IAcLogVendorService _acLogVendorService,
            IIncomingProductService _incomingProductService
            )
        {
            incomingService = _incomingService;
            acLogIncomingService = _acLogIncomingService;
            vendorService = _vendorService;
            acLogVendorService = _acLogVendorService;
            incomingProductService = _incomingProductService;
        }

        #region ----------- Incoming -----------
        public async Task<IActionResult> GetIncoming(int id)
        {
            var item = await incomingService.GetByIdAsync(id);

            return Ok(item);
        }

        public async Task<IActionResult> GetIncomingList()
        {
            var itemList = await incomingService.GetAllAsync();
            var list = itemList.OrderByDescending(x => x.Id).ToList();

            return Ok(list);
        }

        public async Task<ActionResult> IncomingNoPlusVendorCodes()
        {
            var items = await incomingService.GetAllAsync();

            var list = items
                .Where(x => (x.Status == "Open" || x.Status == "Reopen") && x.NextInNo == null)
                .Select(item => new IncomingViewModel
                {
                    Id = item.Id,
                    IncomingNo = item.IncomingNo,
                    VendorCode = item.VendorCode,
                    IncomingNoPlusVendorCode = item.IncomingNo + " - " + item.VendorCode,
                    Status = item.Status
                })
                .ToList();

            return Ok(list);
        }

        public async Task<ActionResult> GetfilteredGaylordWeightAndWoodenPalletWeight(string incomingNoPlusVendorCode)
        {
            var incomingNum = incomingNoPlusVendorCode.Substring(0, 5);
            var incomingList = await incomingService.GetAllAsync();
            var incoming = incomingList.Where(x=>x.IncomingNo == incomingNum).FirstOrDefault();
            var vendorList = await vendorService.GetAllAsync();
            var vendor = vendorList.Where(x=>x.VendorCode == incoming.VendorCode).FirstOrDefault();

            return Ok(vendor);
        }

        public async Task<ActionResult> GetfilteredVendorDetails(string vendorCode)
        {
            var vendorList = await vendorService.GetAllAsync();
            var filteredVendor = vendorList.FirstOrDefault(x => x.VendorCode == vendorCode);

            return Ok(filteredVendor);
        }

        public async Task<ActionResult> ResetInNo(string NextInNo)
        {
            var incomingList = await incomingService.GetAllAsync();
            var incomingUpdate = incomingList.First();

            if (NextInNo != null)
            {
                incomingUpdate.NextInNo = NextInNo;
                await incomingService.UpdateAsync(incomingUpdate);
                return Ok(new
                {
                    isSuccess = true,
                    message = "Incoming Reset Successful."
                });
            }
            else
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Failed!!!"
                });
            }
        }

        public async Task<ActionResult> ModifyInNo(string NewInNo, string OldInNo)
        {
            var incomingList = await incomingService.GetAllAsync();
            var incomingUpdate = incomingList.FirstOrDefault(x=> x.IncomingNo == OldInNo);
            var incprList= await incomingProductService.GetAllAsync();
            var FindIncomingOnIncomingProduct = incprList.FirstOrDefault(x=>x.IncomingNo == OldInNo);
            var isExistNewInNo = incomingList.FirstOrDefault(x => x.IncomingNo == NewInNo);

            if (FindIncomingOnIncomingProduct != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "You can't change the IncNo as products have already been weighed under the IncNo!!! You can change only such IncNOs that have not been weighed yet, not even a single product."
                });
            } 

            if (isExistNewInNo != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Incoming number is already exist!!! Give another New InNo"
                });
            }
            
            if (incomingUpdate == null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "There is no Such Incoming No!!!"
                });
            }

            if (NewInNo != null && OldInNo != null)
            {
                incomingUpdate.IncomingNo = NewInNo;

                await incomingService.UpdateAsync(incomingUpdate);

                return Ok(new
                {
                    isSuccess = true,
                    message = "Modified Successfully."
                });
            }
            else
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Failed!!!"
                });
            }


        }
        public async Task<bool> ValidationCheckIncomingInNo(string InNo)
        {
            var list = await incomingService.GetAllAsync();
            var abc = list.Where(c => c.IncomingNo == InNo).ToList();
            bool isExist = false;
            if (abc.Count > 0)
            {
                isExist = true;
            }
            return isExist;
        }
        public string IncrementInNo(string InNo)
        {
            string n = InNo;
            int intIncNo = Convert.ToInt32(n);
            int incrementInNo_INT = intIncNo + 1;
            string incrementInNo_string = incrementInNo_INT.ToString();
            string zero = "00000";
            int get_length = zero.Length - incrementInNo_string.Length;
            string ZeroNeeded = zero.Substring(0, get_length);
            string FinalInNo = ZeroNeeded + incrementInNo_string;
            return FinalInNo;
        }
        public async Task<string> GetIncomingUniqueNo(string InNo)
        {
            var isExist = await ValidationCheckIncomingInNo(InNo);
            if (isExist)
            {
                while (isExist)
                {
                    InNo = IncrementInNo(InNo);
                    isExist = await ValidationCheckIncomingInNo(InNo);
                }
            }
            return InNo;
        }

        [HttpPost]
        public async Task<ActionResult> CreateIncoming(Incoming incoming)
        {
            bool isSuccess = false;
            var message = "";

            var incList = await incomingService.GetAllAsync();
            var firstOfIncoming = incList.First();

            var getSixDigitItem = incList.FirstOrDefault(x => x.IncomingNo == "99999");
            if (getSixDigitItem != null && firstOfIncoming.NextInNo == "99999")
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Sorry!!! You already have the highest ('99999') within 5 digit in IncomingList. As the next IncomingNo is supposed to be '100000' but not supported as 6 digit."
                });
            }

            string uniqueIncomingno = await GetIncomingUniqueNo(firstOfIncoming.NextInNo);

            try
            {
                var vendorList = await vendorService.GetAllAsync();
                var vendorInfo = vendorList.FirstOrDefault(x => x.VendorCode == incoming.VendorCode);

                incoming.IncomingNo = uniqueIncomingno;
                incoming.Status = "Open";
                incoming.CreatedTime = DateTime.Now;

                //Foreign info 
                incoming.VendorId = vendorInfo.Id;
                incoming.VendorName = vendorInfo.VendorName;
                incoming.City = vendorInfo.City;
                incoming.State = vendorInfo.State;
                incoming.Type = vendorInfo.Type;
                incoming.Location = vendorInfo.Location;
                incoming.Route = vendorInfo.Route;
                incoming.Class = vendorInfo.Class;    

                //Create incoming
                await incomingService.AddAsync(incoming);

                //Now, Save a record to AcLogIncomingProduct

                AcLogIncoming aclogToSave = new AcLogIncoming
                {
                    FId = incoming.Id,
                    UnloadingDate = incoming.UnloadingDate,
                    IncomingNo = incoming.IncomingNo,
                    TruckNo = incoming.TruckNo,
                    VendorId = vendorInfo.Id,
                    VendorCode = vendorInfo.VendorCode,
                    VendorName = vendorInfo.VendorName,
                    City = vendorInfo.City,
                    State = vendorInfo.State,
                    Type = vendorInfo.Type,
                    Location = vendorInfo.Location,
                    Class = vendorInfo.Class,
                    RouteNo = incoming.RouteNo,
                    ActionBy = incoming.ActionBy,
                    ActionStatus = "created",
                    ActionDate = DateTime.Now,
                    VehicleType = incoming.VehicleType,
                    SealNo = incoming.SealNo,
                    Unloader = incoming.Unloader,
                    Status = "Open",
                    CreatedTime = incoming.CreatedTime
                };

                await acLogIncomingService.AddAsync(aclogToSave);

                isSuccess = true;
                message = "Successfully Added.";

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

        [HttpPost]
        public async Task<ActionResult> UpdateIncoming(Incoming incoming)
        {
            bool isSuccess = false;
            var message = "";

            try
            {
                var incomingUpdate = await incomingService.GetByIdAsync(incoming.Id);

                var vendorList = await vendorService.GetAllAsync();
                var vendorInfo = vendorList.FirstOrDefault(x => x.VendorCode == incoming.VendorCode);

                incomingUpdate.TruckNo = incoming.TruckNo;
                incomingUpdate.UnloadingDate = incoming.UnloadingDate;
                incomingUpdate.VehicleType = incoming.VehicleType;
                incomingUpdate.SealNo = incoming.SealNo;
                incomingUpdate.Unloader = incoming.Unloader;
                incomingUpdate.RouteNo = incoming.RouteNo;

                //Foreign info 
                incomingUpdate.VendorId = vendorInfo.Id;
                incomingUpdate.VendorCode = vendorInfo.VendorCode;
                incomingUpdate.VendorName = vendorInfo.VendorName;
                incomingUpdate.City = vendorInfo.City;
                incomingUpdate.State = vendorInfo.State;
                incomingUpdate.Type = vendorInfo.Type;
                incomingUpdate.Location = vendorInfo.Location;
                incomingUpdate.Class = vendorInfo.Class;
                incomingUpdate.Route = vendorInfo.Route;

                //Create incoming
                await incomingService.UpdateAsync(incomingUpdate);

                //Now, Save a record to AcLogIncomingProduct

                AcLogIncoming aclogToSave = new AcLogIncoming
                {
                    FId = incoming.Id,
                    UnloadingDate = incoming.UnloadingDate,
                    IncomingNo = incomingUpdate.IncomingNo,
                    TruckNo = incoming.TruckNo,
                    VendorId = vendorInfo.Id,
                    VendorCode = vendorInfo.VendorCode,
                    VendorName = vendorInfo.VendorName,
                    City = vendorInfo.City,
                    State = vendorInfo.State,
                    Type = vendorInfo.Type,
                    Location = vendorInfo.Location,
                    Class = vendorInfo.Class,
                    RouteNo = incoming.RouteNo,
                    ActionBy = incoming.ActionBy,
                    ActionStatus = "updated",
                    ActionDate = DateTime.Now,
                    VehicleType = incoming.VehicleType,
                    SealNo = incoming.SealNo,
                    Unloader = incoming.Unloader,
                    Status = incoming.Status,
                    CreatedTime = incomingUpdate.CreatedTime,
                    FinishedTime = incomingUpdate.FinishedTime
                };

                await acLogIncomingService.AddAsync(aclogToSave);

                isSuccess = true;
                message = "Successfully Updated.";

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

        [HttpPost]
        public async Task<ActionResult> DeleteIncoming(int id)
        {
            bool isSuccess = false;
            var message = "";

            var incoming = await incomingService.GetByIdAsync(id);
            var incProList = await incomingProductService.GetAllAsync();
            var IsExistForeign = incProList.FirstOrDefault(x => x.IncomingNo == incoming.IncomingNo);

            if (IsExistForeign != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Sorry!!  You can't delete this Info. It has dependency on Incoming Product."
                });
            }

            if (incoming != null)
            {
                try
                {
                    //Save a record to AcLogIncomingProduct

                    AcLogIncoming aclogToSave = new AcLogIncoming
                    {
                        FId = incoming.Id,
                        UnloadingDate = incoming.UnloadingDate,
                        IncomingNo = incoming.IncomingNo,
                        TruckNo = incoming.TruckNo,
                        VendorId = incoming.VendorId,
                        VendorCode = incoming.VendorCode,
                        VendorName = incoming.VendorName,
                        City = incoming.City,
                        State = incoming.State,
                        Type = incoming.Type,
                        Location = incoming.Location,
                        Class = incoming.Class,
                        RouteNo = incoming.RouteNo,
                        ActionBy = incoming.ActionBy,
                        ActionStatus = "deleted",
                        ActionDate = DateTime.Now,
                        VehicleType = incoming.VehicleType,
                        SealNo = incoming.SealNo,
                        Status = incoming.Status,
                        Unloader = incoming.Unloader,
                        CreatedTime = incoming.CreatedTime,
                        FinishedTime = incoming.FinishedTime,
                    };
                    await acLogIncomingService.AddAsync(aclogToSave);

                    //Now delete incoming
                    await incomingService.DeleteAsync(id);

                    isSuccess = true;
                    message = "Successfully Deleted.";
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

        [HttpPost]
        public async Task<ActionResult> ReopenIncoming(string incNo)
        {
            bool isSuccess = false;
            string message = string.Empty;

            var incList = await incomingService.GetAllAsync();
            var incoming = incList.FirstOrDefault(x=>x.IncomingNo == incNo);

            if (incoming != null)
            {
                incoming.Status = "Reopen";
                incoming.FinishedTime = DateTime.Now;

                //Now updating for reopen incoming
                await incomingService.UpdateAsync(incoming);

                try
                {
                    //Save a record to AcLogIncoming
                    AcLogIncoming aclogToSave = new AcLogIncoming
                    {
                        FId = incoming.Id,
                        UnloadingDate = incoming.UnloadingDate,
                        IncomingNo = incoming.IncomingNo,
                        TruckNo = incoming.TruckNo,
                        VendorId = incoming.VendorId,
                        VendorCode = incoming.VendorCode,
                        VendorName = incoming.VendorName,
                        City = incoming.City,
                        State = incoming.State,
                        Type = incoming.Type,
                        Location = incoming.Location,
                        Class = incoming.Class,
                        RouteNo = incoming.RouteNo,
                        ActionBy = incoming.ActionBy,
                        ActionStatus = "updated",
                        ActionDate = DateTime.Now,
                        VehicleType = incoming.VehicleType,
                        SealNo = incoming.SealNo,
                        Status = incoming.Status,
                        Unloader = incoming.Unloader,
                        CreatedTime = incoming.CreatedTime,
                        FinishedTime = incoming.FinishedTime
                    };
                    await acLogIncomingService.AddAsync(aclogToSave);

                    isSuccess = true;
                    message = "Updated Successfully";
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

        #endregion ----------- End Incoming -----------

        #region ----------- Vendor -----------
        public async Task<IActionResult> GetVendor(int id)
        {
            var item = await vendorService.GetByIdAsync(id);

            return Ok(item);
        }
        public async Task<ActionResult> GetVendorList()
        {
            var itemList = await vendorService.GetAllAsync();
            var list = itemList.OrderByDescending(x => x.Id).ToList();

            return Ok(list);
        }

        [HttpPost]
        public async Task<ActionResult> CreateVendor(Vendor vendor)
        {
            bool isSuccess = true;
            var message = "";

            var vendList = await vendorService.GetAllAsync();
            var isExist = vendList.FirstOrDefault(x=>x.VendorCode == vendor.VendorCode);

            if (isExist != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "VendorCode is already exist"
                });
            }
            try
            {

                await vendorService.AddAsync(vendor);

                //Now, Save a record to AcLogVendor

                AcLogVendor itemToSaveACLog = new AcLogVendor();

                itemToSaveACLog.FId = vendor.Id;
                itemToSaveACLog.VendorCode = vendor.VendorCode;
                itemToSaveACLog.VendorName = vendor.VendorName;
                itemToSaveACLog.City = vendor.City;
                itemToSaveACLog.State = vendor.State;
                itemToSaveACLog.Type = vendor.Type;
                itemToSaveACLog.Location = vendor.Location;
                itemToSaveACLog.Class = vendor.Class;
                itemToSaveACLog.Route = vendor.Route;
                itemToSaveACLog.ActionBy = vendor.ActionBy;
                itemToSaveACLog.ActionStatus = "created";
                itemToSaveACLog.ActionDate = DateTime.Now;
                itemToSaveACLog.GaylordWeight = vendor.GaylordWeight;
                itemToSaveACLog.WoodenPalletWeight = vendor.WoodenPalletWeight;

                await acLogVendorService.AddAsync(itemToSaveACLog);

                isSuccess = true;
                message = "Successfully Added.";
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

        [HttpPost]
        public async Task<ActionResult> UpdateVendor(Vendor vendor)
        {
            var message = string.Empty;
            bool isSuccess = true;

            var itemToUpdate = await vendorService.GetByIdAsync(vendor.Id);

            try
            {
                itemToUpdate.Id = vendor.Id;
                itemToUpdate.VendorName = vendor.VendorName;
                itemToUpdate.City = vendor.City;
                itemToUpdate.State = vendor.State;
                itemToUpdate.Type = vendor.Type;
                itemToUpdate.Location = vendor.Location;
                itemToUpdate.Class = vendor.Class;
                itemToUpdate.Route = vendor.Route;
                itemToUpdate.GaylordWeight = vendor.GaylordWeight;
                itemToUpdate.WoodenPalletWeight = vendor.WoodenPalletWeight;

                await vendorService.UpdateAsync(itemToUpdate);

                //Now, Save a record to AcLogVendor

                AcLogVendor itemToSaveACLog = new AcLogVendor();

                itemToSaveACLog.FId = vendor.Id;
                itemToSaveACLog.VendorCode = itemToUpdate.VendorCode;
                itemToSaveACLog.VendorName = vendor.VendorName;
                itemToSaveACLog.City = vendor.City;
                itemToSaveACLog.State = vendor.State;
                itemToSaveACLog.Type = vendor.Type;
                itemToSaveACLog.Location = vendor.Location;
                itemToSaveACLog.Class = vendor.Class;
                itemToSaveACLog.Route = vendor.Route;
                itemToSaveACLog.ActionBy = vendor.ActionBy;
                itemToSaveACLog.ActionStatus = "updated";
                itemToSaveACLog.ActionDate = DateTime.Now;
                itemToSaveACLog.GaylordWeight = vendor.GaylordWeight;
                itemToSaveACLog.WoodenPalletWeight = vendor.WoodenPalletWeight;

                await acLogVendorService.AddAsync(itemToSaveACLog);

                isSuccess = true;
                message = "Successfully Updated.";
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

        [HttpPost]
        public async Task<ActionResult> DeleteVendor(int id, string actionBy)
        {
            bool isSuccess = true;
            var message = "";

            var vendor = await vendorService.GetByIdAsync(id);
            var incList = await incomingService.GetAllAsync();
            var isExistVendor = incList.FirstOrDefault(x => x.VendorCode == vendor.VendorCode);

            if (isExistVendor != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Sorry!!  You can't delete this Info. It has dependency with Incoming"
                });
            }
            else
            {
                try
                {
                    //Save a record to AcLogVendor

                    AcLogVendor itemToSaveACLog = new AcLogVendor();

                    itemToSaveACLog.FId = vendor.Id;
                    itemToSaveACLog.VendorCode = vendor.VendorCode;
                    itemToSaveACLog.VendorName = vendor.VendorName;
                    itemToSaveACLog.City = vendor.City;
                    itemToSaveACLog.State = vendor.State;
                    itemToSaveACLog.Type = vendor.Type;
                    itemToSaveACLog.Location = vendor.Location;
                    itemToSaveACLog.Class = vendor.Class;
                    itemToSaveACLog.Route = vendor.Route;
                    itemToSaveACLog.ActionBy = actionBy;
                    itemToSaveACLog.ActionStatus = "deleted";
                    itemToSaveACLog.ActionDate = DateTime.Now;
                    itemToSaveACLog.GaylordWeight = vendor.GaylordWeight;
                    itemToSaveACLog.WoodenPalletWeight = vendor.WoodenPalletWeight;

                    await acLogVendorService.AddAsync(itemToSaveACLog);

                    //Now, Delete vendor
                    await vendorService.DeleteAsync(id);
                    isSuccess = true;
                    message = "Successfully Deleted.";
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
        }
        #endregion ----------- End Vendor -----------
        public async Task<ActionResult> CurrentIncomingSerial()
        {
            var list = await incomingService.GetAllAsync();
            var firstOfIncoming = list.First();
            var nextIncomingNo = firstOfIncoming.NextInNo;
            return Ok(nextIncomingNo);
        }
        public async Task<ActionResult> NextInNoDisplay()
        {
            var list = await incomingService.GetAllAsync();
            var nextInNoSerialObj = list.First();

            var nextInNo = await GetIncomingUniqueNo(nextInNoSerialObj.NextInNo);

            return Ok(nextInNo);
        }
    }
}
