using Application.Model;
using Application.Model.Models;
using Application.Service;
using Application.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Transactions;

namespace Application.Web.Controllers
{
    public class SetupController : ControllerBase
    {
        private readonly ICustomerService customerService;
        private readonly IAcLogCustomerService acLogCustomerService;
        private readonly IExportingAgentService exportingAgentService;
        private readonly IAcLogExportingAgentService acLogExportingAgentService;
        private readonly IForwardingAgentService forwardingAgentService;
        private readonly IAcLogForwardingAgentService acLogForwardingAgentService;
        private readonly IContainerService containerService;
        private readonly IReceiverMailService receiverMailService;
        public SetupController(
            ICustomerService _customerService,
            IAcLogCustomerService _acLogCustomerService,
            IExportingAgentService _exportingAgentService,
            IAcLogExportingAgentService _acLogExportingAgentService,
            IForwardingAgentService _forwardingAgentService,
            IAcLogForwardingAgentService _acLogForwardingAgentService,
            IContainerService _containerService,
            IReceiverMailService _receiverMailService
            )
        {
            customerService = _customerService;
            acLogCustomerService = _acLogCustomerService;
            exportingAgentService = _exportingAgentService;
            acLogExportingAgentService = _acLogExportingAgentService;
            forwardingAgentService = _forwardingAgentService;
            acLogForwardingAgentService = _acLogForwardingAgentService;
            containerService = _containerService;
            receiverMailService = _receiverMailService;
        }

        #region ----------- Customer -----------
        [Authorize]
        public async Task<IActionResult> GetCustomer(int id)
        {
            var item = await customerService.GetByIdAsync(id);

            return Ok(item);
        }

        [Authorize]
        public async Task<ActionResult> GetCustomerList()
        {
            var itemList = await customerService.GetAllAsync();
            var list = itemList.OrderByDescending(x => x.Id).ToList();

            return Ok(list);
        }

        [Authorize]
        public async Task<ActionResult> GetFilteredCustomer(string customerName)
        {
            var customerList = await customerService.GetAllAsync();

            var filteredList = customerList.Where(x => x.Name == customerName).ToList();

            return Ok(filteredList);
        }


        [Authorize]
        [HttpPost]
        public async Task<ActionResult> CreateCustomer(Customer customer)
        {
            bool isSuccess = true;
            var message = "";

            var customerList = await customerService.GetAllAsync();
            var isExist = customerList.FirstOrDefault(x=>x.Ccode == customer.Ccode);

            if (isExist != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Customer Code is already exist."
                });
            }
            try
            {

                await customerService.AddAsync(customer);

                //Now, Save a record 

                AcLogCustomer itemToSaveACLog = new AcLogCustomer();

                itemToSaveACLog.FId = customer.Id;
                itemToSaveACLog.InvoiceStatus = customer.InvoiceStatus;
                itemToSaveACLog.Name = customer.Name;
                itemToSaveACLog.Address = customer.Address;
                itemToSaveACLog.City = customer.City;
                itemToSaveACLog.Country = customer.Country;
                itemToSaveACLog.Ccode = customer.Ccode;
                itemToSaveACLog.NIT = customer.NIT;
                itemToSaveACLog.State = customer.State;
                itemToSaveACLog.ZipCode = customer.ZipCode;
                itemToSaveACLog.FinalDestination = customer.FinalDestination;
                itemToSaveACLog.BankServiceFee = customer.BanckServiceFee; 
                itemToSaveACLog.ActionBy = customer.ActionBy;
                itemToSaveACLog.ActionStatus = "created";
                itemToSaveACLog.ActionDate = DateTime.Now;

                await acLogCustomerService.AddAsync(itemToSaveACLog);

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

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> UpdateCustomer(Customer customer)
        {
            var message = string.Empty;
            bool isSuccess = true;

            var itemToUpdate = await customerService.GetByIdAsync(customer.Id);

            try
            {
                itemToUpdate.Name = customer.Name;
                itemToUpdate.InvoiceStatus = customer.InvoiceStatus;
                itemToUpdate.Address = customer.Address;
                itemToUpdate.City = customer.City;
                itemToUpdate.Country = customer.Country;
                itemToUpdate.Ccode = customer.Ccode;
                itemToUpdate.NIT = customer.NIT;
                itemToUpdate.State = customer.State;
                itemToUpdate.ZipCode = customer.ZipCode;
                itemToUpdate.FinalDestination = customer.FinalDestination;

                await customerService.UpdateAsync(itemToUpdate);

                //Now, Save a record
                AcLogCustomer itemToSaveACLog = new AcLogCustomer();

                itemToSaveACLog.FId = customer.Id;
                itemToSaveACLog.InvoiceStatus = customer.InvoiceStatus;
                itemToSaveACLog.Name = customer.Name;
                itemToSaveACLog.Address = customer.Address;
                itemToSaveACLog.City = customer.City;
                itemToSaveACLog.Country = customer.Country;
                itemToSaveACLog.Ccode = customer.Ccode;
                itemToSaveACLog.NIT = customer.NIT;
                itemToSaveACLog.State = customer.State;
                itemToSaveACLog.ZipCode = customer.ZipCode;
                itemToSaveACLog.FinalDestination = customer.FinalDestination;
                itemToSaveACLog.BankServiceFee = itemToUpdate.BanckServiceFee;
                itemToSaveACLog.ActionBy = customer.ActionBy;
                itemToSaveACLog.ActionStatus = "updated";
                itemToSaveACLog.ActionDate = DateTime.Now;

                await acLogCustomerService.AddAsync(itemToSaveACLog);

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

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> DeleteCustomer(int id, string actionBy)
        {
            bool isSuccess = true;
            var message = "";

            var customer = await customerService.GetByIdAsync(id);
            var containerList = await containerService.GetAllAsync();
            var isExist = containerList.FirstOrDefault(x => x.CustomerId == id);

            if (isExist != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Sorry!!  You can't delete this Info. It has dependency with Container."
                });
            }
            else
            {
                try
                {
                    //Save a record 
                    AcLogCustomer itemToSaveACLog = new AcLogCustomer();

                    itemToSaveACLog.FId = customer.Id;
                    itemToSaveACLog.InvoiceStatus = customer.InvoiceStatus;
                    itemToSaveACLog.Name = customer.Name;
                    itemToSaveACLog.Address = customer.Address;
                    itemToSaveACLog.City = customer.City;
                    itemToSaveACLog.Country = customer.Country;
                    itemToSaveACLog.Ccode = customer.Ccode;
                    itemToSaveACLog.NIT = customer.NIT;
                    itemToSaveACLog.State = customer.State;
                    itemToSaveACLog.ZipCode = customer.ZipCode;
                    itemToSaveACLog.FinalDestination = customer.FinalDestination;
                    itemToSaveACLog.BankServiceFee = customer.BanckServiceFee; 
                    itemToSaveACLog.ActionBy = customer.ActionBy;
                    itemToSaveACLog.ActionStatus = "deleted";
                    itemToSaveACLog.ActionDate = DateTime.Now;

                    //Now, Delete
                    await customerService.DeleteAsync(id);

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
        #endregion ----------- End Customer -----------

        #region ----------- ExportingAgent -----------
        [Authorize]
        public async Task<IActionResult> GetExportingAgent(int id)
        {
            var item = await exportingAgentService.GetByIdAsync(id);

            return Ok(item);
        }

        [Authorize]
        public async Task<ActionResult> GetExportingAgentList()
        {
            var itemList = await exportingAgentService.GetAllAsync();
            var list = itemList.OrderByDescending(x => x.Id).ToList();

            return Ok(list);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> CreateExportingAgent(ExportingAgent exportingAgent)
        {
            bool isSuccess = true;
            var message = "";

            var exportingList = await exportingAgentService.GetAllAsync();
            var isExist = exportingList.FirstOrDefault(x => x.Name == exportingAgent.Name);

            if (isExist != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Exporting Agent is already exist."
                });
            }
            try
            {

                await exportingAgentService.AddAsync(exportingAgent);

                //Now, Save a record 
                AcLogExportingAgent itemToSaveACLog = new AcLogExportingAgent();

                itemToSaveACLog.FId = exportingAgent.Id;
                itemToSaveACLog.Name = exportingAgent.Name;
                itemToSaveACLog.CountryOfOrigin = exportingAgent.CountryOfOrigin;
                itemToSaveACLog.PortOfLoading = exportingAgent.PortOfLoading;
                itemToSaveACLog.PlaceOfDelivery = exportingAgent.PlaceOfDelivery;
                itemToSaveACLog.ActionBy = exportingAgent.ActionBy;
                itemToSaveACLog.ActionStatus = "created";
                itemToSaveACLog.ActionDate = DateTime.Now;

                await acLogExportingAgentService.AddAsync(itemToSaveACLog);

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

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> UpdateExportingAgent(ExportingAgent exportingAgent)
        {
            var message = string.Empty;
            bool isSuccess = true;

            var itemToUpdate = await exportingAgentService.GetByIdAsync(exportingAgent.Id);

            try
            {
                itemToUpdate.Name = exportingAgent.Name;
                itemToUpdate.CountryOfOrigin = exportingAgent.CountryOfOrigin;
                itemToUpdate.PortOfLoading = exportingAgent.PortOfLoading;
                itemToUpdate.PlaceOfDelivery = exportingAgent.PlaceOfDelivery;

                await exportingAgentService.UpdateAsync(itemToUpdate);

                //Now, Save a record
                AcLogExportingAgent itemToSaveACLog = new AcLogExportingAgent();

                itemToSaveACLog.FId = exportingAgent.Id;
                itemToSaveACLog.Name = exportingAgent.Name;
                itemToSaveACLog.CountryOfOrigin = exportingAgent.CountryOfOrigin;
                itemToSaveACLog.PortOfLoading = exportingAgent.PortOfLoading;
                itemToSaveACLog.PlaceOfDelivery = exportingAgent.PlaceOfDelivery;
                itemToSaveACLog.ActionBy = exportingAgent.ActionBy;
                itemToSaveACLog.ActionStatus = "updated";
                itemToSaveACLog.ActionDate = DateTime.Now;

                await acLogExportingAgentService.AddAsync(itemToSaveACLog);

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

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> DeleteExportingAgent(int id, string actionBy)
        {
            bool isSuccess = true;
            var message = "";

            var exportingAgent = await exportingAgentService.GetByIdAsync(id);
            var containerList = await containerService.GetAllAsync();
            var isExist = containerList.FirstOrDefault(x => x.ExportingAgentId == id);

            if (isExist != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Sorry!!  You can't delete this Info. It has dependency with Container."
                });
            }
            else
            {
                try
                {
                    //Save a record 
                    AcLogExportingAgent itemToSaveACLog = new AcLogExportingAgent();

                    itemToSaveACLog.FId = exportingAgent.Id;
                    itemToSaveACLog.Name = exportingAgent.Name;
                    itemToSaveACLog.CountryOfOrigin = exportingAgent.CountryOfOrigin;
                    itemToSaveACLog.PortOfLoading = exportingAgent.PortOfLoading;
                    itemToSaveACLog.PlaceOfDelivery = exportingAgent.PlaceOfDelivery;
                    itemToSaveACLog.ActionBy = exportingAgent.ActionBy;
                    itemToSaveACLog.ActionStatus = "deleted";
                    itemToSaveACLog.ActionDate = DateTime.Now;

                    //Now, Delete
                    await exportingAgentService.DeleteAsync(id);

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
        #endregion ----------- End ExportingAgent -----------

        #region ----------- ForwardingAgent -----------
        [Authorize]
        public async Task<IActionResult> GetForwardingAgent(int id)
        {
            var item = await forwardingAgentService.GetByIdAsync(id);

            return Ok(item);
        }

        [Authorize]
        public async Task<ActionResult> GetForwardingAgentList()
        {
            var itemList = await forwardingAgentService.GetAllAsync();
            var list = itemList.OrderByDescending(x => x.Id).ToList();

            return Ok(list);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> CreateForwardingAgent(ForwardingAgent forwardingAgent)
        {
            bool isSuccess = true;
            var message = "";

            var forwardingList = await forwardingAgentService.GetAllAsync();
            var isExist = forwardingList.FirstOrDefault(x => x.Name == forwardingAgent.Name);

            if (isExist != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Forwarding Agent is already exist."
                });
            }
            try
            {

                await forwardingAgentService.AddAsync(forwardingAgent);

                //Now, Save a record 
                AcLogForwardingAgent itemToSaveACLog = new AcLogForwardingAgent();

                itemToSaveACLog.FId = forwardingAgent.Id;
                itemToSaveACLog.Name = forwardingAgent.Name;
                itemToSaveACLog.Phone = forwardingAgent.Phone;
                itemToSaveACLog.Email = forwardingAgent.Email;
                itemToSaveACLog.Address = forwardingAgent.Address;
                itemToSaveACLog.City = forwardingAgent.City;
                itemToSaveACLog.Country = forwardingAgent.Country;
                itemToSaveACLog.ActionBy = forwardingAgent.ActionBy;
                itemToSaveACLog.ActionStatus = "created";
                itemToSaveACLog.ActionDate = DateTime.Now;

                await acLogForwardingAgentService.AddAsync(itemToSaveACLog);

                isSuccess = true;
                message = "Successfully Added.";
            }
            catch (Exception ex)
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

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> UpdateForwardingAgent(ForwardingAgent forwardingAgent)
        {
            var message = string.Empty;
            bool isSuccess = true;

            var itemToUpdate = await forwardingAgentService.GetByIdAsync(forwardingAgent.Id);

            try
            {
                itemToUpdate.Name = forwardingAgent.Name;
                itemToUpdate.Phone = forwardingAgent.Phone;
                itemToUpdate.Email = forwardingAgent.Email;
                itemToUpdate.Address = forwardingAgent.Address;
                itemToUpdate.City = forwardingAgent.City;
                itemToUpdate.Country = forwardingAgent.Country;

                await forwardingAgentService.UpdateAsync(itemToUpdate);

                //Now, Save a record
                AcLogForwardingAgent itemToSaveACLog = new AcLogForwardingAgent();

                itemToSaveACLog.FId = forwardingAgent.Id;
                itemToSaveACLog.Name = forwardingAgent.Name;
                itemToSaveACLog.Phone = forwardingAgent.Phone;
                itemToSaveACLog.Email = forwardingAgent.Email;
                itemToSaveACLog.Address = forwardingAgent.Address;
                itemToSaveACLog.City = forwardingAgent.City;
                itemToSaveACLog.Country = forwardingAgent.Country;
                itemToSaveACLog.ActionBy = forwardingAgent.ActionBy;
                itemToSaveACLog.ActionStatus = "updated";
                itemToSaveACLog.ActionDate = DateTime.Now;

                await acLogForwardingAgentService.AddAsync(itemToSaveACLog);

                isSuccess = true;
                message = "Successfully Updated.";
            }
            catch (Exception ex)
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

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> DeleteForwardingAgent(int id, string actionBy)
        {
            bool isSuccess = true;
            var message = "";

            var forwardingAgent = await forwardingAgentService.GetByIdAsync(id);
            var containerList = await containerService.GetAllAsync();
            var isExist = containerList.FirstOrDefault(x => x.ForwardingAgentId == id);

            if (isExist != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Sorry!!  You can't delete this Info. It has dependency with Container."
                });
            }
            else
            {
                try
                {
                    //Save a record 
                    AcLogForwardingAgent itemToSaveACLog = new AcLogForwardingAgent();

                    itemToSaveACLog.FId = forwardingAgent.Id;
                    itemToSaveACLog.Name = forwardingAgent.Name;
                    itemToSaveACLog.Phone = forwardingAgent.Phone;
                    itemToSaveACLog.Email = forwardingAgent.Email;
                    itemToSaveACLog.Address = forwardingAgent.Address;
                    itemToSaveACLog.City = forwardingAgent.City;
                    itemToSaveACLog.Country = forwardingAgent.Country;
                    itemToSaveACLog.ActionBy = actionBy;
                    itemToSaveACLog.ActionStatus = "deleted";
                    itemToSaveACLog.ActionDate = DateTime.Now;

                    await acLogForwardingAgentService.AddAsync(itemToSaveACLog);

                    //Now, Delete
                    await forwardingAgentService.DeleteAsync(id);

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
        #endregion ----------- End ForwardingAgent -----------

        #region ----------- ReceiverMail -----------
        [Authorize]
        public async Task<IActionResult> GetReceiverMail(int id)
        {
            var item = await receiverMailService.GetByIdAsync(id);

            return Ok(item);
        }

        [Authorize]
        public async Task<ActionResult> GetReceiverMailList()
        {
            var itemList = await receiverMailService.GetAllAsync();
            var list = itemList.OrderByDescending(x => x.Id).ToList();

            return Ok(list);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> CreateReceiverMail(ReceiverMail receiverMail)
        {
            bool isSuccess = true;
            var message = "";

            //Valid Email or not 
            try
            {
                MailAddress m = new MailAddress(receiverMail.EmailAddress);

            }
            catch (FormatException)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Please avoid invalid Email Address."
                });
            }

            var receiverMailList = await receiverMailService.GetAllAsync();
            var isExist = receiverMailList.FirstOrDefault(x => x.EmailAddress == receiverMail.EmailAddress);

            if (isExist != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "This Email Address is already exist."
                });
            }

            try
            {
                ReceiverMail obj = new ReceiverMail();
                obj.EmailAddress = receiverMail.EmailAddress;
                obj.ActionDate = DateTime.Now;
                obj.ActionBy = receiverMail.ActionBy;

                await receiverMailService.AddAsync(obj);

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

        [Authorize]
        [HttpPost]
        public async Task<ActionResult> DeleteReceiverMail(int id, string actionBy)
        {
            bool isSuccess = true;
            var message = "";

            try
            {
                await receiverMailService.DeleteAsync(id);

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

        #endregion ----------- End ReceiverMail -----------
    }
}
