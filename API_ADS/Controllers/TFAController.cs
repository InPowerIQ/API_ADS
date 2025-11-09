using API_ADS.JWT;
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
    public class TFAController : ControllerBase
    {
        private readonly ITFABAL _tfaBAL;
        private readonly IJWTRepository _jwtRepository;
        

        public TFAController(IJWTRepository jwtRepository,
           ITFABAL tfaBAL)
        {
            this._jwtRepository = jwtRepository;
            _tfaBAL = tfaBAL;
        }

        [HttpPost("GetTFADeliveryDetails")]
        public IActionResult GetTFADeliveryDetails([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getTFADeliveryDetailsresponse = _tfaBAL.GetTFADeliveryDetails(dtoBaseInModel);
                if (getTFADeliveryDetailsresponse != null)
                {
                    if (getTFADeliveryDetailsresponse.Item1 == "SUCCESS")
                    {
                        return Ok(getTFADeliveryDetailsresponse.Item2); // returns 200
                    }
                    else if (getTFADeliveryDetailsresponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }

                    return StatusCode(StatusCodes.Status500InternalServerError, getTFADeliveryDetailsresponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("SendTFAAccessCode")]
        public IActionResult SendTFAAccessCode([FromBody] DtoTFASendAccessCodeInModel dtoTFASendAccessCodeInModel)
        {
            try
            {
                var sendTFAAccessCoderesponse = _tfaBAL.SendTFAAccessCode(dtoTFASendAccessCodeInModel);
                if (sendTFAAccessCoderesponse != null)
                {
                    if (sendTFAAccessCoderesponse.Item1 == "SUCCESS")
                    {
                        return Ok(sendTFAAccessCoderesponse.Item2); // returns 200
                    }
                    else if (sendTFAAccessCoderesponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }

                    return StatusCode(StatusCodes.Status500InternalServerError, sendTFAAccessCoderesponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoTFASendAccessCodeInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("VerifyTFAAccessCode")]
        public IActionResult VerifyTFAAccessCode([FromBody] DtoTFAVerifySendAccessCodeInModel dtoTFAVerifySendAccessCodeInModel)
        {
            try
            {
                var verifyTFAAccessCoderesponse = _tfaBAL.VerifyTFAAccessCode(dtoTFAVerifySendAccessCodeInModel);

                if (verifyTFAAccessCoderesponse != null)
                {
                    if (verifyTFAAccessCoderesponse.Item1 == "SUCCESS")
                    {
                        DtoTFAVerifyAccessCodeOutModel dtoTFAVerifyAccessCodeOutModel = verifyTFAAccessCoderesponse.Item2;

                        DtoTFADeviceVerifyOutModel dtoTFADeviceVerifyOutModel = new DtoTFADeviceVerifyOutModel();
                        dtoTFADeviceVerifyOutModel.ErrorMessage = dtoTFAVerifyAccessCodeOutModel.ErrorMessage;

                        if (dtoTFAVerifyAccessCodeOutModel.ContactInfoID != "")
                        {
                            dtoTFAVerifyAccessCodeOutModel.ContactInfoID = dtoTFAVerifyAccessCodeOutModel.ContactInfoID;
                            string cookieToken = _jwtRepository.GenerateTFADeviceTrustToken(dtoTFAVerifyAccessCodeOutModel.ContactInfoID, dtoTFAVerifySendAccessCodeInModel.Token);
                            dtoTFADeviceVerifyOutModel.CookieToken = cookieToken;
                        }

                        return Ok(dtoTFADeviceVerifyOutModel);

                    }
                    else if (verifyTFAAccessCoderesponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    else if (verifyTFAAccessCoderesponse.Item1 == "INVALID_ACCESS_CODE" ||
                            verifyTFAAccessCoderesponse.Item1 == "INVALID_ACCESS_CODE_1_REM" ||
                            verifyTFAAccessCoderesponse.Item1 == "INVALID_ACCESS_CODE_LOCK_ACCT" ||
                            verifyTFAAccessCoderesponse.Item1 == "RESET_PASSWORD")
                    {
                        return StatusCode(StatusCodes.Status406NotAcceptable, verifyTFAAccessCoderesponse.Item1);
                    }

                    return StatusCode(StatusCodes.Status500InternalServerError, verifyTFAAccessCoderesponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoTFAVerifySendAccessCodeInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("VerifyTFATrustDevice")]
        public IActionResult VerifyTFATrustDevice([FromBody] DtoTFAVerifyTrustDeviceInModel dtoTFAVerifyTrustDeviceInModel)
        {
            try
            {
                string conInfoId = "";
                var returnMessage = _jwtRepository.GetTFATrustId(dtoTFAVerifyTrustDeviceInModel.CookieTokenValue, ref conInfoId);
                if (returnMessage != "SUCCESS")
                {
                    DtoTFADeviceVerifyOutModel dtoLoginVerifyOutModel = new DtoTFADeviceVerifyOutModel();
                    dtoLoginVerifyOutModel.ErrorMessage = returnMessage;

                    return Ok(dtoLoginVerifyOutModel);
                }

                DtoTFATrustDeviceInModel dtoTFATrustDeviceInModel = new DtoTFATrustDeviceInModel
                {
                    Token = dtoTFAVerifyTrustDeviceInModel.Token,
                    PortSessionID = dtoTFAVerifyTrustDeviceInModel.PortSessionID,
                    ContactInfoId = conInfoId
                };

                var verifyTFATrustDeviceresponse = _tfaBAL.VerifyTFATrustDevice(dtoTFATrustDeviceInModel);

                if (verifyTFATrustDeviceresponse != null)
                {
                    DtoTFAVerifyAccessCodeOutModel dtoTFAVerifyAccessCodeOutModel = verifyTFATrustDeviceresponse.Item2;
                    if (verifyTFATrustDeviceresponse.Item1 == "SUCCESS")
                    {

                        DtoTFADeviceVerifyOutModel dtoLoginVerifyOutModel = new DtoTFADeviceVerifyOutModel();
                        dtoLoginVerifyOutModel.ErrorMessage = dtoTFAVerifyAccessCodeOutModel.ErrorMessage;
                        return Ok(dtoLoginVerifyOutModel);

                    }
                    else if (verifyTFATrustDeviceresponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized(verifyTFATrustDeviceresponse.Item1);
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, verifyTFATrustDeviceresponse.Item1);
                }

                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoTFAVerifyTrustDeviceInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
    }
}
