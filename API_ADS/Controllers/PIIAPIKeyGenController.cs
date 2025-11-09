/*--------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                            What
----------------------------------------------------------------------------------------------------------------------------------------------------------
Padmanaban R                        24-MAR-2023                     Initial.

BharatiSenthil Kumar C,             31-Jan-2025                     Implement Appsettings Encryption.
Dinesh Kumar M

--------------------------------------------------------------------------------------------------------------------------------------------------------*/

using BAL_ADS.Services;
using DAL_ADS.Helpers;
using DAL_ADS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_ADS.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PIIAPIKeyGenController : ControllerBase
    {
        private readonly IPIIAPIKeyGenBAL _pIIAPIKeyGenBAL;
        private readonly IConfiguration _configuration;
        public PIIAPIKeyGenController(IPIIAPIKeyGenBAL pIIAPIKeyGenBAL, IConfiguration configuration)
        {
            _pIIAPIKeyGenBAL = pIIAPIKeyGenBAL;
            _configuration = configuration;
        }
        #region PII Key Generation
        [HttpPost("PiiApiKeyGen")]
        public IActionResult PiiApiKeyGen([FromBody] PIIBrowKeyInModel pIIBrowKeyInModel)
        {
            try
            {
                var PiiApiKeyGenResponse = _pIIAPIKeyGenBAL.PiiApiKeyGen(pIIBrowKeyInModel, Environment.GetEnvironmentVariable("PIIEncPvtKey"));
                if (PiiApiKeyGenResponse != null)
                {
                    if (PiiApiKeyGenResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(PiiApiKeyGenResponse.Item2);
                        return Ok(PiiApiKeyGenResponse.Item2); // returns 200
                    }
                    else if (PiiApiKeyGenResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, PiiApiKeyGenResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, pIIBrowKeyInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion
    }
}
