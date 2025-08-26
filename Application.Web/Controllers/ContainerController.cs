using Application.Model;
using Application.Model.Models;
using Application.Service;
using Application.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel;
using System.Data;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Xml.Linq;
using ContainerModel = Application.Model.Models.Container;

namespace Application.Web.Controllers
{
    [Authorize]
    public class ContainerController : ControllerBase
    {
        private readonly IContainerService containerService;
        private readonly IAcLogContainerService acLogContainerService;
        private readonly ICustomerService customerService;
        private readonly IExportingAgentService exportingAgentService;
        private readonly IForwardingAgentService forwardingAgentService;
        public ContainerController(
            IContainerService _containerService,
            IAcLogContainerService _acLogContainerService,
            ICustomerService _customerService,
            IAcLogCustomerService _acLogCustomerService,
            IExportingAgentService _exportingAgentService,
            IForwardingAgentService _forwardingAgentService
            )
        {
            containerService = _containerService;
            acLogContainerService = _acLogContainerService;
            customerService = _customerService;
            exportingAgentService = _exportingAgentService;
            forwardingAgentService = _forwardingAgentService;
        }

        #region ----------- Container -----------
        public async Task<IActionResult> GetContainer(int id)
        {
            var container = await containerService.GetByIdAsync(id);

            var customer = await customerService.GetByIdAsync(container.CustomerId ?? 0);
            var forwardingAgent = await forwardingAgentService.GetByIdAsync(container.ForwardingAgentId ?? 0);
            var exportingAgent = await exportingAgentService.GetByIdAsync(container.ExportingAgentId ?? 0);

            var viewModel = new ContainerViewModel
            {
                Id = container.Id,
                OutNo = container.OutNo,
                InvoiceNo = container.InvoiceNo,
                CustomerName = customer?.Name ?? "",
                ForwardingAgent = forwardingAgent?.Name ?? "",
                ExportingAgent = exportingAgent?.Name ?? "",
                CountryName = customer?.Country ?? "",
                Status = container.Status,
                BookingNo = container.BookingNo,
                ReferenceNo = container.ReferenceNo,
                ContainerNo = container.ContainerNo,
                Size = container.Size,
                SealNo = container.SealNo,
                TareWeight = container.TareWeight,
                Freight = container.Freight,
                TrailerTag = container.TrailerTag,
                InvoiceStatus = customer?.InvoiceStatus ?? "",
                CCode = customer?.Ccode?.ToString() ?? "",
                PaymentMethod = container.PaymentMethod,
                OtherdA = container.OtherdA,
                OtherdB = container.OtherdB,
                OtherdC = container.OtherdC,
                OtherdD = container.OtherdD,
                OtherdE = container.OtherdE,
                OthervA = container.OthervA,
                OthervB = container.OthervB,
                OthervC = container.OthervC,
                OthervD = container.OthervD,
                OthervE = container.OthervE
            };

            return Ok(viewModel);
        }

        public async Task<ActionResult> GetContainerList()
        {
            var items = await containerService.GetAllAsync();
            var customerList = await customerService.GetAllAsync();
            var frdAgentList = await forwardingAgentService.GetAllAsync();
            var expAgentList = await exportingAgentService.GetAllAsync();

            var list = items.Select(c =>
            {

                var customerObj = customerList.Where(x => x.Id == c.CustomerId).FirstOrDefault();
                var frdObj = frdAgentList.Where(x => x.Id == c.ForwardingAgentId).FirstOrDefault();
                var expObj = expAgentList.Where(x => x.Id == c.ExportingAgentId).FirstOrDefault();

                return new ContainerViewModel
                {
                    Id = c.Id,
                    OutNo = c.OutNo,
                    InvoiceNo = c.InvoiceNo,
                    LoadingDate = c.LoadingDate,
                    BillingDate = c.BillingDate,
                    CustomerName = customerObj?.Name,
                    ForwardingAgent = frdObj?.Name,
                    ExportingAgent = expObj?.Name,
                    CountryName = customerObj.Country,
                    Status = c.Status,
                    BookingNo = c.BookingNo,
                    ReferenceNo = c.ReferenceNo,
                    ContainerNo = c.ContainerNo,
                    Size = c.Size,
                    SealNo = c.SealNo,
                    TareWeight = c.TareWeight,
                    Freight = c.Freight,
                    TrailerTag = c.TrailerTag,
                    InvoiceStatus = customerObj?.InvoiceStatus,
                    CCode = customerObj.Ccode.ToString(),
                    PaymentMethod = c.PaymentMethod,
                    OtherdA = c.OtherdA,
                    OtherdB = c.OtherdB,
                    OtherdC = c.OtherdC,
                    OtherdD = c.OtherdD,
                    OtherdE = c.OtherdE,
                    OthervA = c.OthervA,
                    OthervB = c.OthervB,
                    OthervC = c.OthervC,
                    OthervD = c.OthervD,
                    OthervE = c.OthervE
                };
            }).OrderByDescending(x=>x.Id).ToList();

            return Ok(list);

        }
        public async Task<ActionResult> ResetOutNo(string NextOutNo)
        {
            var list = await containerService.GetAllAsync();
            var containerUpdate = list.First();

            if (NextOutNo != null)
            {
                containerUpdate.NextOutNo = NextOutNo;
                await containerService.UpdateAsync(containerUpdate);
                return Ok(new
                {
                    isSuccess = true,
                    message = "OutNo Reset Successful."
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
        public async Task<ActionResult> ModifyInNo(string NewOutNo, string OldOutNo)
        {
            var containerList = await containerService.GetAllAsync();
            var containerUpdate = containerList.FirstOrDefault(x => x.OutNo == OldOutNo);

            var isExistNewOutNo = containerList.FirstOrDefault(x => x.OutNo == NewOutNo);

            if (isExistNewOutNo != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Out number is already exist!!! Give another New OutNo"
                });
            }

            if (containerUpdate == null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "There is no Such Out No!!!"
                });
            }

            if (NewOutNo != null && OldOutNo != null)
            {
                containerUpdate.OutNo = NewOutNo;

                await containerService.UpdateAsync(containerUpdate);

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
        public async Task<bool> ValidationCheckContainerOutNo(string outNo)
        {
            var list = await containerService.GetAllAsync();
            var abc = list.Where(c => c.OutNo == outNo).ToList();
            bool isExist = false;
            if (abc.Count > 0)
            {
                isExist = true;
            }
            return isExist;
        }
        public string IncrementOutNo(string OutNo)
        {
            string n = OutNo;
            int intIncNo = Convert.ToInt32(n);
            int incrementOutNo_INT = intIncNo + 1;
            string incrementOutNo_string = incrementOutNo_INT.ToString();
            string zero = "0000";
            int get_length = zero.Length - incrementOutNo_string.Length;
            string ZeroNeeded = zero.Substring(0, get_length);
            string FinalInNo = ZeroNeeded + incrementOutNo_string;
            return FinalInNo;
        }
        public async Task<string> GetOutgoingUniqueNo(string OutNo)
        {
            var isExist = await ValidationCheckContainerOutNo(OutNo);
            if (isExist)
            {
                while (isExist)
                {
                    OutNo = IncrementOutNo(OutNo);
                    isExist = await ValidationCheckContainerOutNo(OutNo);
                }
            }
            return OutNo;
        }
        [HttpPost]
        public async Task<ActionResult> CreateContainer(ContainerModel container)
        {
            bool isSuccess = false;
            var message = "";

            var containerList = await containerService.GetAllAsync();
            var firstOfOutgoing = containerList.First();

            var getSixDigitItem = containerList.FirstOrDefault(x => x.OutNo == "9999");
            if (getSixDigitItem != null && firstOfOutgoing.NextOutNo == "9999")
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Sorry!!! You already have the highest ('9999') within 4 digit in IncomingList. As the next IncomingNo is supposed to be '10000' but not supported as 5 digit."
                });
            }

            string uniqueOutNo = await GetOutgoingUniqueNo(firstOfOutgoing.NextOutNo);

            try
            {
                container.OutNo = uniqueOutNo;
                container.Status = "final";
                container.ModifyOutNo = false;
                container.ResetOutNo = false;
                //Create 
                await containerService.AddAsync(container);

                //Now, Save a record to AcLogIncomingProduct


                AcLogContainer aclogToSave = new AcLogContainer
                {
                    FId = container.Id,
                    OutNo = container.OutNo,
                    LoadingDate = container.LoadingDate,
                    BillingDate = container.BillingDate,
                    InvoiceNo = container.InvoiceNo,
                    CustomerId = container.CustomerId,
                    FinalDestinationCustomerId = container.FinalDestinationCustomerId,
                    ForwardingAgentId = container.ForwardingAgentId,
                    ExportingAgentId = container.ExportingAgentId,
                    PaymentMethod = container.PaymentMethod,
                    NIT = container.NIT,
                    BookingNo = container.BookingNo,
                    ReferenceNo = container.ReferenceNo,
                    ContainerNo = container.ContainerNo,
                    Size = container.Size,
                    SealNo = container.SealNo,
                    TareWeight = container.TareWeight,
                    BanckServiceFee = container.BanckServiceFee,
                    Labor = container.Labor,
                    StorageFee = container.StorageFee,
                    PreviousBalance = container.PreviousBalance,
                    Freight = container.Freight,
                    TrailerTag = container.TrailerTag,
                    OtherdA = container.OtherdA,
                    OtherdB = container.OtherdB,
                    OtherdC = container.OtherdC,
                    OtherdD = container.OtherdD,
                    OtherdE = container.OtherdE,
                    OthervA = container.OthervA,
                    OthervB = container.OthervB,
                    OthervC = container.OthervC,
                    OthervD = container.OthervD,
                    OthervE = container.OthervE,
                    Status = container.Status,
                    ActionBy = container.ActionBy,
                    ActionStatus = "created",
                    ActionDate = DateTime.Now
                };

                await acLogContainerService.AddAsync(aclogToSave);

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
        public async Task<ActionResult> UpdateContainer(ContainerModel container)
        {
            bool isSuccess = false;
            var message = "";

            try
            {
                var containerUpdate = await containerService.GetByIdAsync(container.Id);

                containerUpdate.LoadingDate = container.LoadingDate;
                containerUpdate.BillingDate = container.BillingDate;
                containerUpdate.ForwardingAgentId = container.ForwardingAgentId;
                containerUpdate.ExportingAgentId = container.ExportingAgentId;
                containerUpdate.InvoiceNo = container.InvoiceNo;
                containerUpdate.CustomerId = container.CustomerId;
                containerUpdate.FinalDestinationCustomerId = container.FinalDestinationCustomerId;
                containerUpdate.Status = container.Status;
                containerUpdate.NIT = container.NIT;
                containerUpdate.BookingNo = container.BookingNo;
                containerUpdate.ReferenceNo = container.ReferenceNo;
                containerUpdate.ContainerNo = container.ContainerNo;
                containerUpdate.SealNo = container.SealNo;
                containerUpdate.TareWeight = container.TareWeight;
                containerUpdate.Size = container.Size;
                containerUpdate.BanckServiceFee = container.BanckServiceFee;
                containerUpdate.Labor = container.Labor;
                containerUpdate.Freight = container.Freight;
                containerUpdate.StorageFee = container.StorageFee;
                containerUpdate.PreviousBalance = container.PreviousBalance;
                containerUpdate.TrailerTag = container.TrailerTag;
                containerUpdate.OtherdA = container.OtherdA;
                containerUpdate.OtherdB = container.OtherdB;
                containerUpdate.OtherdC = container.OtherdC;
                containerUpdate.OtherdD = container.OtherdD;
                containerUpdate.OtherdE = container.OtherdE;
                containerUpdate.OthervA = container.OthervA;
                containerUpdate.OthervB = container.OthervB;
                containerUpdate.OthervC = container.OthervC;
                containerUpdate.OthervD = container.OthervD;
                containerUpdate.OthervE = container.OthervE;
                containerUpdate.PaymentMethod = container.PaymentMethod;

                //Create 
                await containerService.UpdateAsync(containerUpdate);

                //Now, Save a record 
                AcLogContainer aclogToSave = new AcLogContainer
                {
                    FId = containerUpdate.Id,
                    OutNo = containerUpdate.OutNo,
                    LoadingDate = container.LoadingDate,
                    BillingDate = container.BillingDate,
                    InvoiceNo = container.InvoiceNo,
                    CustomerId = container.CustomerId,
                    FinalDestinationCustomerId = container.FinalDestinationCustomerId,
                    ForwardingAgentId = container.ForwardingAgentId,
                    ExportingAgentId = container.ExportingAgentId,
                    NIT = container.NIT,
                    BookingNo = container.BookingNo,
                    ReferenceNo = container.ReferenceNo,
                    ContainerNo = container.ContainerNo,
                    Size = container.Size,
                    SealNo = container.SealNo,
                    TareWeight = container.TareWeight,
                    BanckServiceFee = container.BanckServiceFee,
                    Labor = container.Labor,
                    StorageFee = container.StorageFee,
                    PreviousBalance = container.PreviousBalance,
                    Freight = container.Freight,
                    TrailerTag = container.TrailerTag,
                    PaymentMethod = container.PaymentMethod,
                    OtherdA = container.OtherdA,
                    OtherdB = container.OtherdB,
                    OtherdC = container.OtherdC,
                    OtherdD = container.OtherdD,
                    OtherdE = container.OtherdE,
                    OthervA = container.OthervA,
                    OthervB = container.OthervB,
                    OthervC = container.OthervC,
                    OthervD = container.OthervD,
                    OthervE = container.OthervE,
                    IncNo = container.IncNo,
                    Status = container.Status,
                    ActionBy = container.ActionBy,
                    ActionStatus = "updated",
                    ActionDate = DateTime.Now
                };

                await acLogContainerService.AddAsync(aclogToSave);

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
        public async Task<ActionResult> DeleteContainer(int id)
        {
            bool isSuccess = false;
            var message = "";

            var container = await containerService.GetByIdAsync(id);

            if (container != null)
            {
                try
                {
                    //Save a record

                    AcLogContainer aclogToSave = new AcLogContainer
                    {
                        FId = container.Id,
                        OutNo = container.OutNo,
                        LoadingDate = container.LoadingDate,
                        BillingDate = container.BillingDate,
                        InvoiceNo = container.InvoiceNo,
                        CustomerId = container.CustomerId,
                        FinalDestinationCustomerId = container.FinalDestinationCustomerId,
                        ForwardingAgentId = container.ForwardingAgentId,
                        ExportingAgentId = container.ExportingAgentId,
                        PaymentMethod = container.PaymentMethod,
                        NIT = container.NIT,
                        BookingNo = container.BookingNo,
                        ReferenceNo = container.ReferenceNo,
                        ContainerNo = container.ContainerNo,
                        Size = container.Size,
                        SealNo = container.SealNo,
                        TareWeight = container.TareWeight,
                        BanckServiceFee = container.BanckServiceFee,
                        Labor = container.Labor,
                        StorageFee = container.StorageFee,
                        PreviousBalance = container.PreviousBalance,
                        Freight = container.Freight,
                        TrailerTag = container.TrailerTag,
                        OtherdA = container.OtherdA,
                        OtherdB = container.OtherdB,
                        OtherdC = container.OtherdC,
                        OtherdD = container.OtherdD,
                        OtherdE = container.OtherdE,
                        OthervA = container.OthervA,
                        OthervB = container.OthervB,
                        OthervC = container.OthervC,
                        OthervD = container.OthervD,
                        OthervE = container.OthervE,
                        Status = container.Status,
                        ActionBy = container.ActionBy,
                        ActionStatus = "deleted",
                        ActionDate = DateTime.Now,
                    };
                    await acLogContainerService.AddAsync(aclogToSave);

                    //Now delete incoming
                    await containerService.DeleteAsync(id);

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
        #endregion ----------- End Customer -----------

        #region ----------- Estimated Container -----------
        public async Task<ActionResult> CreateEstimatedContainer(ContainerModel container)
        {
            bool isSuccess = false;
            var message = "";

            var containerList = await containerService.GetAllAsync();
            var firstOfOutgoing = containerList.First();

            var getSixDigitItem = containerList.FirstOrDefault(x => x.OutNo == "9999");
            if (getSixDigitItem != null && firstOfOutgoing.NextOutNo == "9999")
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Sorry!!! You already have the highest ('9999') within 4 digit in IncomingList. As the next IncomingNo is supposed to be '10000' but not supported as 5 digit."
                });
            }

            string uniqueOutNo = await GetOutgoingUniqueNo(firstOfOutgoing.NextOutNo);

            try
            {
                //Create 
                await containerService.AddAsync(container);

                //Now, Save a record to AcLogIncomingProduct


                AcLogContainer aclogToSave = new AcLogContainer
                {
                    FId = container.Id,
                    OutNo = container.OutNo,
                    LoadingDate = container.LoadingDate,
                    BillingDate = container.BillingDate,
                    InvoiceNo = container.InvoiceNo,
                    CustomerId = container.CustomerId,
                    FinalDestinationCustomerId = container.FinalDestinationCustomerId,
                    ForwardingAgentId = container.ForwardingAgentId,
                    ExportingAgentId = container.ExportingAgentId,
                    PaymentMethod = container.PaymentMethod,
                    NIT = container.NIT,
                    BookingNo = container.BookingNo,
                    ReferenceNo = container.ReferenceNo,
                    ContainerNo = container.ContainerNo,
                    Size = container.Size,
                    SealNo = container.SealNo,
                    TareWeight = container.TareWeight,
                    BanckServiceFee = container.BanckServiceFee,
                    Labor = container.Labor,
                    StorageFee = container.StorageFee,
                    PreviousBalance = container.PreviousBalance,
                    Freight = container.Freight,
                    TrailerTag = container.TrailerTag,
                    OtherdA = container.OtherdA,
                    OtherdB = container.OtherdB,
                    OtherdC = container.OtherdC,
                    OtherdD = container.OtherdD,
                    OtherdE = container.OtherdE,
                    OthervA = container.OthervA,
                    OthervB = container.OthervB,
                    OthervC = container.OthervC,
                    OthervD = container.OthervD,
                    OthervE = container.OthervE,
                    Status = container.Status,
                    ActionBy = container.ActionBy,
                    ActionStatus = "created",
                    ActionDate = DateTime.Now
                };

                await acLogContainerService.AddAsync(aclogToSave);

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

        #endregion ----------- End Estimated Container -----------
        public async Task<ActionResult> CurrentOutSerial()
        {
            var list = await containerService.GetAllAsync();
            var nextOutNoSerialObj = list.First();
            var nextOutSerialNo = nextOutNoSerialObj.NextOutNo;
            return Ok(nextOutSerialNo);
        }
        public async Task<ActionResult> NextOutNoDisplay()
        {
            var list = await containerService.GetAllAsync();
            var nextOutNoSerialObj = list.First();

            var nextOutNo = GetOutgoingUniqueNo(nextOutNoSerialObj.NextOutNo);

            return Ok(nextOutNo);
        }
    }
}
