/*==========================================================================================================================================================
---------------------------------------API Objects----------------------------------------------------------------------------------------------------------
Controller                             IBAL                         	BAL		 			            DAL		 			        Model                   
------------------------------------------------------------------------------------------------------------------------------------------------------------
LoginCredentialController.cs           ILoginCredentialBAL.cs           LoginCredentialBAL.cs   		LoginCredentialDAL.cs		LoginCredentialModels.cs  
                           
------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------------
Theepanraj S                        	22-JAN-2025              		   Initial

BharatiSenthil Kumar C,                 31-Jan-2025                        Implement Appsettings Encryption.
Dinesh Kumar M
                    
----------------------------------------------------------------------------------------------------------------------------------------------------------*/

using BAL_ADS.Services;
using DAL_ADS.Helpers;
using DAL_ADS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace API_ADS.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class LoginCredentialController : ControllerBase
    {
        private readonly ILoginCredentialBAL _loginCredentialBAL;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _configuration;
        public LoginCredentialController(ILoginCredentialBAL loginCredentialBAL,
            IHttpContextAccessor httpContextAccessor,
            IConfiguration configuration)
        {
            _loginCredentialBAL = loginCredentialBAL;
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
        }


        #region Login Credential
        [HttpPost("SendForgotUserIDPassword")]
        public IActionResult SendForgotUserIDPassword([FromBody] DtoSendForgotUserIDPasswordInModel dtoSendForgotUserIDPasswordInModel)
        {
            try
            {
                string? aspSessionID = _httpContextAccessor?.HttpContext?.Request.Headers["AspSessionID"].FirstOrDefault();
                string? browserIdentifier = "";
                string? sessionSource = _httpContextAccessor?.HttpContext?.Request.Headers["SourceAppName"].FirstOrDefault();
                string? ipAddress = _httpContextAccessor?.HttpContext?.Request.Headers["IPAddress"].FirstOrDefault();
                string? userAgent = _httpContextAccessor?.HttpContext?.Request.Headers["User-Agent"].FirstOrDefault();
                string? deviceType = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();

                var haskeyResult = GenerateHashKey(userAgent);
                dtoSendForgotUserIDPasswordInModel.SelfRegBaseURL = _configuration["InviteUrlSettings:SelfRegistrationUrl"];
                var sendForgotUserIDPasswordResponse = _loginCredentialBAL.SendForgotUserIDPassword(dtoSendForgotUserIDPasswordInModel,
                    ipAddress, sessionSource, aspSessionID, haskeyResult, userAgent, deviceType, Environment.GetEnvironmentVariable("PWDPvtKey"));
                if (sendForgotUserIDPasswordResponse != null)
                {
                    if (sendForgotUserIDPasswordResponse == "SUCCESS")
                    {
                        return Ok(sendForgotUserIDPasswordResponse); // returns 200
                    }
                    else if (sendForgotUserIDPasswordResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }

                    return StatusCode(StatusCodes.Status500InternalServerError, sendForgotUserIDPasswordResponse);
                }

                return StatusCode(StatusCodes.Status500InternalServerError); // returns 400
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        private string GenerateHashKey(string userAgentInfo)
        {
            try
            {
                SHA256 sha256 = SHA256.Create();
                byte[] hashdata = sha256.ComputeHash(Encoding.UTF8.GetBytes(userAgentInfo));
                return Convert.ToBase64String(hashdata);
            }
            catch (Exception ex)
            {
                return "Error|Problem in Creating Session. Please contact Administrator.";
            }
        }
        #endregion
    }
}
