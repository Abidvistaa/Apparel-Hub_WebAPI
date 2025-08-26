using Application.Model.Models;
using Application.Service;
using Application.Web.Models;
using Application.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Numerics;
using System.Security.Claims;
using System.Text;

namespace Application.Web.Controllers
{
    [Authorize]
    public class SecurityController : Controller
    {
        private readonly IUserService userService;
        private readonly IWhiteBlackIPService whiteBlackIPService;
        HashPassword hashpassword = new HashPassword();
        public SecurityController(IUserService _userService, IWhiteBlackIPService _whiteBlackIPService)
        {
            userService = _userService;
            whiteBlackIPService = _whiteBlackIPService;
        }
        string GenerateJwtToken(string username)
        {
            var key = "26456dkj[i753(947kdl90rioe]utu9405u9]fg";
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username)
            };

            var token = new JwtSecurityToken(
                issuer: "Amedig",
                audience: "Amedig",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(24),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel  model)
        {
            bool isSuccess = false;
            var userList = await userService.GetAllAsync();
            var userWithHash = userList.Where(x=>x.Username == model.Username && x.Password == hashpassword.Encode(model.Password)).FirstOrDefault();
            var userWithoutHash = userList.Where(x => x.Username == model.Username && x.Password == model.Password).FirstOrDefault();
            var user = new User();

            if (userWithHash != null)
            {
                user = userWithHash;
            }

            if (userWithoutHash != null)
            {
                user = userWithHash;
            }

            if (user.Username != null) 
            {
                isSuccess = true;
                var token = GenerateJwtToken(model.Username);
                return Ok(new
                {
                    isSuccess,
                    userName = model.Username,
                    token 
                });
            }
            else
            {
                return Ok(new
                {
                    isSuccess,
                    message = "Please Enter Valid User Info!"
                });
            }
        }

        #region WhiteBlackIP
        public async Task<IActionResult> GetWhiteBlackIP(int id)
        {
            var item = await whiteBlackIPService.GetByIdAsync(id);

            return Ok(item);
        }
        public async Task<ActionResult> GetWhiteIPList()
        {
            var itemList = await whiteBlackIPService.GetAllAsync();
            var list = itemList.Where(x=>x.Status == "White").OrderByDescending(x => x.ActionDate).ToList();

            return Ok(list);
        }
        public async Task<ActionResult> GetBlackIPList()
        {
            var itemList = await whiteBlackIPService.GetAllAsync();
            var list = itemList.Where(x => x.Status == "Black").OrderByDescending(x => x.ActionDate).ToList();

            return Ok(list);
        }

        [HttpPost]
        public async Task<ActionResult> CreateWhiteBlackIP(WhiteBlackIP whiteBlackIP)
        {
            bool isSuccess = true;
            var message = "";

            var list = await whiteBlackIPService.GetAllAsync();
            var isExistWhite = list.FirstOrDefault(x => x.IPAddress == whiteBlackIP.IPAddress && x.Status == "White");
            var isExistBlack = list.FirstOrDefault(x => x.IPAddress == whiteBlackIP.IPAddress && x.Status == "Black");

            if (isExistWhite != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "This IP Address is Already Whitelisted!"
                });
            }

            if (isExistBlack != null)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "This IP Address is Already Blacklisted!"
                });
            }

            try
            {
                whiteBlackIP.ActionDate = DateTime.Now;

                await whiteBlackIPService.AddAsync(whiteBlackIP);

                isSuccess = true;
                message = "Successfully Added.";
            }
            catch (Exception)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Exception Occurred!!!"
                });
            }

            return Ok(new
            {
                isSuccess,
                message
            });
        }

        [HttpPost]
        public async Task<ActionResult> UpdateWhiteToBlack(int id)
        {
            var message = string.Empty;
            bool isSuccess = true;

            var itemToUpdate = await whiteBlackIPService.GetByIdAsync(id);

            try
            {
                itemToUpdate.Status = "Black";
                itemToUpdate.ActionDate = DateTime.Now;

                await whiteBlackIPService.UpdateAsync(itemToUpdate);


                isSuccess = true;
                message = "Successfully Updated.";
            }
            catch (Exception)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Exception Occurred!!!"
                });
            }

            return Ok(new
            {
                isSuccess,
                message
            });
        }

        [HttpPost]
        public async Task<ActionResult> UpdateBlackToWhite(int id)
        {
            var message = string.Empty;
            bool isSuccess = true;

            var itemToUpdate = await whiteBlackIPService.GetByIdAsync(id);

            try
            {
                itemToUpdate.Status = "White";
                itemToUpdate.ActionDate = DateTime.Now;

                await whiteBlackIPService.UpdateAsync(itemToUpdate);


                isSuccess = true;
                message = "Successfully Updated.";
            }
            catch (Exception)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Exception Occurred!!!"
                });
            }

            return Ok(new
            {
                isSuccess,
                message
            });
        }

        [HttpPost]
        public async Task<ActionResult> DeleteWhiteBlackIP(int id)
        {
            bool isSuccess = true;
            var message = "";

            var obj = await whiteBlackIPService.GetByIdAsync(id);

            try
            {
                await whiteBlackIPService.DeleteAsync(id);
                isSuccess = true;
                message = "Successfully Deleted.";
            }
            catch (Exception)
            {
                return Ok(new
                {
                    isSuccess = false,
                    message = "Exception Occurred!!!"
                });
            }

            return Ok(new
            {
                isSuccess,
                message
            });
        }
       
        #endregion WhiteBlackIP
    }
}
