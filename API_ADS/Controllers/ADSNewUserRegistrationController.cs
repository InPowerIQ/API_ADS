/*=======================================================================================================================================================================
---------------------------------------API Objects-----------------------------------------------------------------------------------------------------------------------
Controller                              IBAL                            BAL		 			            DAL		 			            Model                   
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------
ADSNewUserRegistrationController.cs     IADSNewUserRegistrationBAL.cs   ADSNewUserRegistrationBAL.cs   	ADSNewUserRegistrationDAL.cs	ADSNewUserRegistrationModels.cs                           
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                What
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                          09-APR-2024         Initial.
Vignesh AB                          27-Jan-2025         For database split ( API_CORP to API_ADS ).
------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BAL_ADS.Services;
using DAL_ADS.Models;

namespace API_ADS.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ADSNewUserRegistrationController : ControllerBase
    {
        private readonly IADSNewUserRegistrationBAL _adsNewUserRegistrationBAL;
        private readonly IConfiguration _configuration;

        public ADSNewUserRegistrationController(IADSNewUserRegistrationBAL newUserRegistrationBAL, IConfiguration configuration)
        {
            _adsNewUserRegistrationBAL = newUserRegistrationBAL;
            _configuration = configuration;
        }
        
        [HttpPost("GetNewStudent")]
        public IActionResult GetNewStudent(DtoGetNewStudentInModel dtoGetNewStudentInModel)
        {
            try
            {
                var getNewStudentResponse = _adsNewUserRegistrationBAL.GetNewStudent(dtoGetNewStudentInModel);
                if (getNewStudentResponse != null)
                {

                    if (getNewStudentResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getNewStudentResponse.Item2);
                        return Ok(getNewStudentResponse.Item2);
                    }
                    else if (getNewStudentResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, getNewStudentResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetNewStudentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("ManageAdsNewUserSendInvite")]
        public IActionResult ManageAdsNewUserSendInvite(DtoManageAdsNewUserSendInviteInModel dtoManageAdsNewUserSendInviteInModel)
        {
            try
            {
                dtoManageAdsNewUserSendInviteInModel.SelfRegBaseURL = _configuration["InviteUrlSettings:SelfRegistrationUrl"];
                dtoManageAdsNewUserSendInviteInModel.RequestingURL = _configuration["InviteUrlSettings:NewUserUrl"];
                var ManageAdsNewUserSendInviteResponse = _adsNewUserRegistrationBAL.ManageAdsNewUserSendInvite(dtoManageAdsNewUserSendInviteInModel);
                if (ManageAdsNewUserSendInviteResponse != null)
                {
                    if (ManageAdsNewUserSendInviteResponse.Item1 == "SUCCESS")
                    {
                        return Ok(ManageAdsNewUserSendInviteResponse.Item2);
                    }
                    else if (ManageAdsNewUserSendInviteResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, ManageAdsNewUserSendInviteResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageAdsNewUserSendInviteInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
