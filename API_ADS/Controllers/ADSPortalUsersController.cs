/*==========================================================================================================================================================
---------------------------------------API Objects----------------------------------------------------------------------------------------------------------
Controller                              IBAL                         	BAL		 			            DAL		 			        Model                   
------------------------------------------------------------------------------------------------------------------------------------------------------------
ADSPortalUsersController.cs             IADSPortalUsersBAL.cs           ADSPortalUsersBAL.cs   		    ADSPortalUsersDAL.cs		ADSPortalUsersModels.cs                           
------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                What 
------------------------------------------------------------------------------------------------------------------------------------------------------------
Theo , Vignesh AB                       11-APR-2023         Initial
Vignesh AB                              24-MAY-2024         Made changes for contact info update                    
Vignesh AB                              02-AUG-2024         Added UnlockSelfRegLink method  
Vignesh AB                              27-Jan-2025         For database split ( API_CORP to API_ADS ).
----------------------------------------------------------------------------------------------------------------------------------------------------------*/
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
    public class ADSPortalUsersController : ControllerBase
    {
        private readonly IADSPortalUsersBAL _adsportalUsersBAL;
        private readonly IConfiguration _configuration;
        public ADSPortalUsersController(
          IADSPortalUsersBAL adsportalUsersBAL,
          IConfiguration configuration)
        {
            _adsportalUsersBAL = adsportalUsersBAL;
            _configuration = configuration;
        }

        [HttpPost("GetADSPortalUsers")]
        public IActionResult GetADSPortalUsers([FromBody] DtoADSPortalUsersInModel dtoBaseInModel)
        {
            try
            {
                var getPortalUsersResponse = _adsportalUsersBAL.GetADSPortalUsers(dtoBaseInModel);
                if (getPortalUsersResponse != null)
                {
                    if (getPortalUsersResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getPortalUsersResponse.Item2);
                        return Ok(getPortalUsersResponse.Item2); // returns 200
                    }
                    else if (getPortalUsersResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getPortalUsersResponse.Item1);// returns 500 
                }

                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("CreateADSPortalUserContact")]
        public IActionResult CreateADSPortalUserContact([FromBody] DtoInsertADSPortalUserInModel dtoInsertPortalUserInModel)
        {
            try
            {
                var createADSPortalUserContactResponse = _adsportalUsersBAL.CreateADSPortalUserContact(dtoInsertPortalUserInModel);
                if (createADSPortalUserContactResponse != null)
                {
                    if (createADSPortalUserContactResponse.Item1 == "SUCCESS")
                    {
                        if (createADSPortalUserContactResponse.Item2 != "")
                        {
                            return Ok(createADSPortalUserContactResponse.Item2);
                        }

                        return Ok(createADSPortalUserContactResponse.Item1); // returns 200
                    }
                    else if (createADSPortalUserContactResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, createADSPortalUserContactResponse.Item1);// returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 400
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoInsertPortalUserInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("DeleteADSPortalUserContact")]
        public IActionResult DeleteADSPortalUserContact([FromBody] DtoDeleteADSPortalUserInModel dtoDeletePortalUserInModel)
        {
            try
            {
                var deleteADSPortalUserContactResponse = _adsportalUsersBAL.DeleteADSPortalUserContact(dtoDeletePortalUserInModel);
                if (deleteADSPortalUserContactResponse != null)
                {
                    if (deleteADSPortalUserContactResponse == "SUCCESS")
                    {
                        return Ok(deleteADSPortalUserContactResponse); // returns 200
                    }
                    else if (deleteADSPortalUserContactResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }

                    return StatusCode(StatusCodes.Status500InternalServerError, deleteADSPortalUserContactResponse);
                }

                return StatusCode(StatusCodes.Status500InternalServerError); // returns 400
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDeletePortalUserInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("UnLockADSPortalUser")]
        public IActionResult UnLockADSPortalUser([FromBody] DtoUnLockADSPortalUserInModel dtoUnLockADSPortalUserInModel)
        {
            try
            {
                var unLockADSPortalUserResponse = _adsportalUsersBAL.UnLockADSPortalUser(dtoUnLockADSPortalUserInModel);
                if (unLockADSPortalUserResponse != null)
                {
                    if (unLockADSPortalUserResponse == "SUCCESS")
                    {
                        return Ok(unLockADSPortalUserResponse); // returns 200
                    }
                    else if (unLockADSPortalUserResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, dtoUnLockADSPortalUserInModel);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);  // returns 400
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUnLockADSPortalUserInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("ActivateDeActiveADSPortalUser")]
        public IActionResult ActivateDeActiveADSPortalUser([FromBody] DtoActivateDeAactiveADSPortalUserInModel dtoActivateDeAactiveADSPortalUserInModel)
        {
            try
            {
                var activateDeActiveADSPortalUserResponse = _adsportalUsersBAL.ActivateDeActiveADSPortalUser(dtoActivateDeAactiveADSPortalUserInModel);
                if (activateDeActiveADSPortalUserResponse != null)
                {
                    if (activateDeActiveADSPortalUserResponse == "SUCCESS")
                    {
                        return Ok(activateDeActiveADSPortalUserResponse); // returns 200
                    }
                    else if (activateDeActiveADSPortalUserResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, activateDeActiveADSPortalUserResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 400
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoActivateDeAactiveADSPortalUserInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("SendADSPortalUserInvite")]
        public IActionResult SendADSPortalUserInvite([FromBody] DtoSendADSPortalUserInviteInModel dtoSendADSPortalUserInviteInModel)
        {
            try
            {
                string inviteurl = dtoSendADSPortalUserInviteInModel.InviteType == "FORGOT_PASSWORD" ? _configuration["InviteUrlSettings:ResetPasswordUrl"] : _configuration["InviteUrlSettings:NewUserUrl"];
                dtoSendADSPortalUserInviteInModel.RequestingUrl = inviteurl;
                dtoSendADSPortalUserInviteInModel.SelfRegBaseURL = _configuration["InviteUrlSettings:SelfRegistrationUrl"];
                var sendADSPortalUserInviteResponse = _adsportalUsersBAL.SendADSPortalUserInvite(dtoSendADSPortalUserInviteInModel);
                if (sendADSPortalUserInviteResponse != null)
                {
                    if (sendADSPortalUserInviteResponse == "SUCCESS")
                    {
                        return Ok(sendADSPortalUserInviteResponse);// returns 200
                    }

                    else if (sendADSPortalUserInviteResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, sendADSPortalUserInviteResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 400
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSendADSPortalUserInviteInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("GetUserExistContact")]
        public IActionResult GetUserExistContact([FromBody] DtoGetUserExistContactInModel dtoGetUserExistContactInModel)
        {
            try
            {
                var getUserExistContactResponse = _adsportalUsersBAL.GetUserExistContact(dtoGetUserExistContactInModel);
                if (getUserExistContactResponse != null)
                {
                    if (getUserExistContactResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getUserExistContactResponse.Item2);
                        return Ok(getUserExistContactResponse.Item2);
                    }
                    else if (getUserExistContactResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getUserExistContactResponse.Item1);// returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetUserExistContactInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("UnlockSelfRegLink")]
        public IActionResult UnlockSelfRegLink([FromBody] DtoUnlockSelfRegLinkInModel dtoUnlockSelfRegLinkInModel)
        {
            try
            {
                var unlockSelfRegLinkResponce = _adsportalUsersBAL.UnlockSelfRegLink(dtoUnlockSelfRegLinkInModel);
                if (unlockSelfRegLinkResponce != null)
                {
                    if (unlockSelfRegLinkResponce == "SUCCESS")
                    {
                        TryValidateModel(unlockSelfRegLinkResponce);
                        return Ok(unlockSelfRegLinkResponce); // returns 200
                    }
                    else if (unlockSelfRegLinkResponce == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, unlockSelfRegLinkResponce);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUnlockSelfRegLinkInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
    }
}
