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
    public class UserManagementController : ControllerBase
    {
        private readonly IUserService userService;
        private readonly IRoleService roleService;
        private readonly IUserRoleService userRoleService;
        private readonly ITabUserService tabUserService;
        private readonly AppDBContext dbContext;
        HashPassword hashpassword = new HashPassword();
        public UserManagementController(
            IUserService _userService,
            IRoleService _roleService,
            ITabUserService _tabUserService,
            IUserRoleService _userRoleService,
            AppDBContext _dbContext
            )
        {
            userService = _userService;
            roleService = _roleService;
            userRoleService = _userRoleService;
            tabUserService = _tabUserService;   
            dbContext = _dbContext;
        }

        #region ----------- User -----------
        public async Task<IActionResult> GetUser(string id)
        {
            var userList = await userService.GetAllAsync();

            var item = userList.FirstOrDefault(x => x.Id == id);

            return Ok(item);
        }
        public async Task<IActionResult> GetUserInfo(string id)
        {

            var userList = await userService.GetAllAsync();
            var userRoleList = await userRoleService.GetAllAsync();

            var item = userList.FirstOrDefault(x => x.Id == id);

            var roleList = await roleService.GetAllAsync();

            var userRoleObj = userRoleList.FirstOrDefault(x => x.UserId == item.Id);
            var roleObj = roleList.FirstOrDefault(x => x.Id == userRoleObj.RoleId);

            UserViewModel userViewModel = new UserViewModel();
            userViewModel.Id = item.Id;
            userViewModel.Name = item.Name;
            userViewModel.Username = item.Username;
            userViewModel.Password = item.Password;
            userViewModel.LoginIP = item.LoginIP;
            userViewModel.LastLoginTime = item.LastLoginTime;
            userViewModel.Created = item.Created;
            userViewModel.RoleName = roleObj?.Name;
            userViewModel.RoleId = roleObj.Id;

            return Ok(userViewModel);
        }
        public async Task<ActionResult> GetUserList()
        {
            var userList = await userService.GetAllAsync();
            var userRoleList = await userRoleService.GetAllAsync();
            var roleList = await roleService.GetAllAsync();

            var list = userList
                .Where(x => x.Username.ToLower() != "sadmin")
                .Select(item => {
                var userRoleObj = userRoleList.FirstOrDefault(x => x.UserId == item.Id);
                var roleObj = roleList.FirstOrDefault(x => x.Id == userRoleObj.RoleId);

                return new UserViewModel
                {
                    Id = item.Id,
                    Name = item.Name,
                    Username = item.Username,
                    Password = item.Password,
                    LoginIP = item.LoginIP,
                    LastLoginTime = item.LastLoginTime,
                    Created = item.Created,
                    RoleName = roleObj?.Name
                };
            }).OrderByDescending(x=>x.Created).ToList();


            return Ok(list);
        }
        public async Task<IActionResult> GetRoleList()
        {
            var list = await roleService.GetAllAsync();

            return Ok(list);
        }

        [HttpPost]
        public async Task<ActionResult> CreateUser(User user)
        {
            bool isSuccess = true;
            var message = "";

            var userList = await userService.GetAllAsync();
            var isExist = userList.FirstOrDefault(x=>x.Username == user.Username);

            if (isExist != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "This User already Exists!"
                });
            }
            try
            {
                var userId = Guid.NewGuid().ToString();
                user.Id = userId;
                user.Password = hashpassword.Encode(user.Password);
                user.IsActive = true;
                user.IsManual = true;
                user.Created = DateTime.Now;

                await userService.AddAsync(user);

                //Now, saving Joining info in UserRole Table

                UserRole userRole = new UserRole();

                userRole.UserId = userId;
                userRole.RoleId = user.RoleId;

                await userRoleService.AddAsync(userRole);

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
        public async Task<ActionResult> UpdateUser(User user)
        {
            var message = string.Empty;
            bool isSuccess = true;

            var userList = await userService.GetAllAsync();
            var userRoleList = await userRoleService.GetAllAsync();

            var itemToUpdate = userList.FirstOrDefault(x => x.Id == user.Id);
            var existingUserRole = userRoleList.FirstOrDefault(x => x.UserId == user.Id.ToString());

            if (itemToUpdate == null || existingUserRole == null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "User or UserRole not found!"
                });
            }

            try
            {
                itemToUpdate.Username = itemToUpdate.Username; // Not allowing edit the UserName
                itemToUpdate.Name = user.Name;
                itemToUpdate.Password = hashpassword.Encode(user.Password);
                itemToUpdate.ActionBy = user.ActionBy;

                dbContext.Users.Update(itemToUpdate);

                // Check if RoleId changed
                if (existingUserRole.RoleId != user.RoleId)
                {
                    // Remove old UserRole
                    dbContext.UserRoles.Remove(existingUserRole);

                    // Add new UserRole
                    var newUserRole = new UserRole
                    {
                        UserId = user.Id.ToString(),
                        RoleId = user.RoleId
                    };

                    dbContext.UserRoles.Add(newUserRole);
                }

                await dbContext.SaveChangesAsync();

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
        public async Task<ActionResult> DeleteUser(string id)
        {
            bool isSuccess = true;
            var message = "";

            var userList = await userService.GetAllAsync();

            var obj = userList.Where(x=>x.Id == id).FirstOrDefault();

            try
            {
                //Delete
                dbContext.Users.Remove(obj);
                await dbContext.SaveChangesAsync();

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
        #endregion ----------- End User -----------

        #region ----------- TabUser -----------
        public async Task<IActionResult> GetTabUser(string id)
        {
            var userList = await tabUserService.GetAllAsync();

            var item = userList.FirstOrDefault(x => x.Id == id);

            return Ok(item);
        }
        public async Task<IActionResult> GetTabUserList()
        {
            var list = await tabUserService.GetAllAsync();
            list = list.OrderByDescending(x => x.Created);
            return Ok(list);
        }
        public async Task<ActionResult> CreateTabUser(TabUser tabUser)
        {
            bool isSuccess = true;
            var message = "";

            var userList = await tabUserService.GetAllAsync();
            var isExist = userList.FirstOrDefault(x => x.TabUserRole == tabUser.TabUserRole && x.Department == tabUser.Department);

            if (isExist != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "This User already Exists!"
                });
            }
            try
            {
                var userId = Guid.NewGuid().ToString();
                tabUser.Id = userId;
                tabUser.Password = hashpassword.Encode(tabUser.Password);
                tabUser.Created = DateTime.Now;
                tabUser.IsActive = true;
                tabUser.IsDelete = false;

                await tabUserService.AddAsync(tabUser);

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
        public async Task<ActionResult> UpdateTabUser(TabUser tabUser)
        {
            var message = string.Empty;
            bool isSuccess = true;

            var userList = await tabUserService.GetAllAsync();

            var itemToUpdate = userList.FirstOrDefault(x => x.Id == tabUser.Id);

            try
            {
                itemToUpdate.TabUserRole = itemToUpdate.TabUserRole; // Not allowing edit the TabUserRole
                itemToUpdate.Department = itemToUpdate.Department; // Not allowing edit the Department
                itemToUpdate.Password = hashpassword.Encode(tabUser.Password);
                itemToUpdate.ComputerName = tabUser.ComputerName;
                itemToUpdate.ComputerIp = tabUser.ComputerIp;
                itemToUpdate.ActionBy = tabUser.ActionBy;

                dbContext.TabUsers.Update(itemToUpdate);

                await dbContext.SaveChangesAsync();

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
        public async Task<ActionResult> DeleteTabUser(string id)
        {
            bool isSuccess = true;
            var message = "";

            var userList = await tabUserService.GetAllAsync();

            var obj = userList.Where(x => x.Id == id).FirstOrDefault();

            try
            {
                //Delete
                dbContext.TabUsers.Remove(obj);
                await dbContext.SaveChangesAsync();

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
        #endregion ----------- End TabUser -----------

    }
}
