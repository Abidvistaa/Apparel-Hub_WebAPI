using Application.Model;
using Application.Model.Models;
using Application.Service;
using Application.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Numerics;
using System.Threading.Tasks;
using System.Transactions;

namespace Application.Web.Controllers
{
    [Authorize]
    public class HeadingWeightController : ControllerBase
    {
        private IHeadingWeightService headingWeightService;
        private IDeletedHeadingWeightService deletedHeadingWeightService;
        private IWoodenBoxHeadingWeightService woodenBoxHeadingWeightService;
        private IDeletedWoodenBoxHeadingWeightService deletedwoodenBoxHeadingWeightService;
        public HeadingWeightController(
            IHeadingWeightService headingWeightService, 
            IDeletedHeadingWeightService deletedHeadingWeightService,
            IWoodenBoxHeadingWeightService woodenBoxHeadingWeightService, 
            IDeletedWoodenBoxHeadingWeightService deletedwoodenBoxHeadingWeightService
            )
        {
            this.headingWeightService = headingWeightService;
            this.deletedHeadingWeightService = deletedHeadingWeightService;
            this.woodenBoxHeadingWeightService = woodenBoxHeadingWeightService;
            this.deletedwoodenBoxHeadingWeightService = deletedwoodenBoxHeadingWeightService;
        }


        #region ----------- Trolly HeadingWeight -----------
        public async Task<IActionResult> GetTrollyHeadingWeight(int id)
        {
            var item = await headingWeightService.GetByIdAsync(id);

            return Ok(item);
        }
        public async Task<ActionResult> GetTrollyHeadingWeightList()
        {
            var itemList = await headingWeightService.GetAllAsync();
            var list = itemList.OrderByDescending(x => x.Id).ToList();

            return Ok(list);
        }

        [HttpPost]
        public async Task<ActionResult> CreateTrollyHeadingWeight(HeadingWeight headingWeight)
        {
            bool isSuccess = true;
            var message = "";

            var headingWeightList = await headingWeightService.GetAllAsync();
            var isExist = headingWeightList.FirstOrDefault(x=>x.Heading == headingWeight.Heading);

            if (isExist != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Sorry!!  This Entry Already Exists"
                });
            }
            try
            {
                headingWeight.ActionDate = DateTime.Now;

                await headingWeightService.AddAsync(headingWeight);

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
        public async Task<ActionResult> DeleteTrollyHeadingWeight(int id, string actionBy)
        {
            bool isSuccess = true;
            var message = "";

            var headingWeight = await headingWeightService.GetByIdAsync(id);

            try
            {
                //Save a record

                DeletedHeadingWeight itemToSaveACLog = new DeletedHeadingWeight();

                itemToSaveACLog.FId = headingWeight.Id;
                itemToSaveACLog.Heading = headingWeight.Heading;
                itemToSaveACLog.Weight = headingWeight.Weight;
                itemToSaveACLog.ActionBy = headingWeight.ActionBy;
                itemToSaveACLog.ActionDate = DateTime.Now;

                await deletedHeadingWeightService.AddAsync(itemToSaveACLog);

                //Now, Delete 
                await headingWeightService.DeleteAsync(id);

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
        #endregion ----------- End  Trolly HeadingWeight -----------

        #region ----------- WoodenBox HeadingWeight -----------
        public async Task<IActionResult> GetWoodenBoxHeadingWeight(int id)
        {
            var item = await woodenBoxHeadingWeightService.GetByIdAsync(id);

            return Ok(item);
        }
        public async Task<ActionResult> GetWoodenBoxHeadingWeightList()
        {
            var itemList = await woodenBoxHeadingWeightService.GetAllAsync();
            var list = itemList.OrderByDescending(x => x.Id).ToList();

            return Ok(list);
        }

        [HttpPost]
        public async Task<ActionResult> CreateWoodenBoxHeadingWeight(WoodenBoxHeadingWeight headingWeight)
        {
            bool isSuccess = true;
            var message = "";

            var headingWeightList = await woodenBoxHeadingWeightService.GetAllAsync();
            var isExist = headingWeightList.FirstOrDefault(x => x.Heading == headingWeight.Heading);

            if (isExist != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Sorry!!  This Entry Already Exists"
                });
            }
            try
            {
                headingWeight.ActionDate = DateTime.Now;

                await woodenBoxHeadingWeightService.AddAsync(headingWeight);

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
        public async Task<ActionResult> DeleteWoodenBoxHeadingWeight(int id, string actionBy)
        {
            bool isSuccess = true;
            var message = "";

            var headingWeight = await woodenBoxHeadingWeightService.GetByIdAsync(id);

            try
            {
                //Save a record
                DeletedWoodenBoxHeadingWeight itemToSaveACLog = new DeletedWoodenBoxHeadingWeight();

                itemToSaveACLog.FId = headingWeight.Id;
                itemToSaveACLog.Heading = headingWeight.Heading;
                itemToSaveACLog.Weight = headingWeight.Weight;
                itemToSaveACLog.ActionBy = headingWeight.ActionBy;
                itemToSaveACLog.ActionDate = DateTime.Now;

                await deletedwoodenBoxHeadingWeightService.AddAsync(itemToSaveACLog);

                //Now, Delete 
                await woodenBoxHeadingWeightService.DeleteAsync(id);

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
        #endregion ----------- End  WoodenBox HeadingWeight -----------
    }
}
