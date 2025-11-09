/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Dinesh Kumar M                      02-Aug-2023              		    Initial 
MuthuPandi  K                       24-May-2024                         Add New method common Report calling(GETREPORTVALUE)
MuthuPandi  K                       10-Sep-2024                         Added stu_id, sport_id FOR SESSION_RECORD_REC_TYPE
Manoj Britto A                      18-Sep-2024                         Added New method GetAddStudDatalysFlag for Add Student
Manoj Britto A                      27-Mar-2025                         Added RefreshDashWidItem for Dashboard
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using BAL_ADS.Services;
using DAL_ADS.Helpers;
using DAL_ADS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_ADS.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CommonAppController : ControllerBase
    {
        private readonly ICommonAppBAL _commonAppBAL;
        public CommonAppController(ICommonAppBAL commonAppBAL)
        {
            _commonAppBAL = commonAppBAL;
        }

        [HttpPost("GetGroups")]
        public IActionResult GetGroups([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getMyGroupsResponse = _commonAppBAL.GetGroups(dtoBaseInModel);
                if (getMyGroupsResponse != null)
                {
                    if (getMyGroupsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getMyGroupsResponse.Item2);
                        return Ok(getMyGroupsResponse.Item2);   // returns 200
                    }
                    else if (getMyGroupsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401  
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getMyGroupsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
        }

        [HttpPost("GetGroupLogo")]
        public IActionResult GetGroupLogo([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getGroupLogoResponse = _commonAppBAL.GetGroupLogo(dtoBaseInModel);
                if (getGroupLogoResponse != null)
                {
                    TryValidateModel(getGroupLogoResponse);
                    return Ok(getGroupLogoResponse);   // returns 200
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
        }

        [HttpPost("SetGroup")]
        public IActionResult SetGroup(DtoSetGroupInModel dtoSetGroupInModel)
        {
            try
            {
                var setMyGroupResponse = _commonAppBAL.SetGroup(dtoSetGroupInModel);
                if (setMyGroupResponse != null)
                {
                    if (setMyGroupResponse == "SUCCESS")
                    {
                        TryValidateModel(setMyGroupResponse);
                        return Ok(setMyGroupResponse);   // returns 200
                    }
                    else if (setMyGroupResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, setMyGroupResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetGroupInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500             
            }
        }

        [HttpPost("GetSessionValue")]
        public IActionResult GetSessionValue(DtoGetSessionValueInModel dtoGetSessionValueInModel)
        {
            try
            {
                var getSessionValueResponse = _commonAppBAL.GetSessionValue(dtoGetSessionValueInModel);
                if (getSessionValueResponse != null)
                {
                    if (getSessionValueResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getSessionValueResponse.Item2);
                        return Ok(getSessionValueResponse.Item2);   // returns 200
                    }
                    else if (getSessionValueResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSessionValueResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSessionValueInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500             
            }
        }

        [HttpPost("GetSessionValueForEncrypt")]
        public IActionResult GetSessionValueForEncrypt(DtoGetSessionValueInModel dtoGetSessionValueInModel)
        {
            try
            {
                var getSessionValueResponse = _commonAppBAL.GetSessionValueForEncrypt(dtoGetSessionValueInModel);
                if (getSessionValueResponse != null)
                {
                    if (getSessionValueResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getSessionValueResponse.Item2);
                        return Ok(getSessionValueResponse.Item2);   // returns 200
                    }
                    else if (getSessionValueResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSessionValueResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSessionValueInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500             
            }
        }

        [HttpPost("SetSessionValue")]
        public IActionResult SetSessionValue(DtoSetSessionValueInModel dtoSetSessionValueInModel)
        {
            try
            {
                var setSessionValueResponse = _commonAppBAL.SetSessionValue(dtoSetSessionValueInModel);
                if (setSessionValueResponse != null)
                {
                    if (setSessionValueResponse == "SUCCESS")
                    {
                        TryValidateModel(setSessionValueResponse);
                        return Ok(setSessionValueResponse);   // returns 200
                    }
                    else if (setSessionValueResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, setSessionValueResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500             
            }
        }

        [HttpPost("SetSessionValueForDecrypt")]
        public IActionResult SetSessionValueForDecrypt(DtoSetSessionValueInModel dtoSetSessionValueInModel)
        {
            try
            {
                var setSessionValueForDecryptResponse = _commonAppBAL.SetSessionValueForDecrypt(dtoSetSessionValueInModel);
                if (setSessionValueForDecryptResponse != null)
                {
                    if (setSessionValueForDecryptResponse == "SUCCESS")
                    {
                        TryValidateModel(setSessionValueForDecryptResponse);
                        return Ok(setSessionValueForDecryptResponse);   // returns 200
                    }
                    else if (setSessionValueForDecryptResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, setSessionValueForDecryptResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500             
            }
        }

        [HttpPost("GetSports")]
        public IActionResult GetSports([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getSportsResponse = _commonAppBAL.GetSports(dtoBaseInModel);
                if (getSportsResponse != null)
                {
                    if (getSportsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getSportsResponse.Item2);
                        return Ok(getSportsResponse.Item2); // returns 200
                    }
                    else if (getSportsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSportsResponse.Item1);     // returns 500  
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500 
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("GetStuClass")]
        public IActionResult GetStuClass([FromBody] DtoGetStuClassInModel dtoGetStuClassInModel)
        {
            try
            {
                var getStuClassResponse = _commonAppBAL.GetStuClass(dtoGetStuClassInModel);
                if (getStuClassResponse != null)
                {
                    if (getStuClassResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getStuClassResponse.Item2);
                        return Ok(getStuClassResponse.Item2); // returns 200
                    }
                    else if (getStuClassResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getStuClassResponse.Item1);     // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);        // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStuClassInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("SetSessionValueList")]
        public IActionResult SetSessionValueList(DtoSetSessionValueListInModel dtoSetSessionValueInModel)
        {
            try
            {
                var setSessionValueResponse = _commonAppBAL.SetSessionValueList(dtoSetSessionValueInModel);
                if (setSessionValueResponse != null)
                {
                    if (setSessionValueResponse == "SUCCESS")
                    {
                        TryValidateModel(setSessionValueResponse);
                        return Ok(setSessionValueResponse);   // returns 200
                    }
                    else if (setSessionValueResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, setSessionValueResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500             
            }
        }

        [HttpPost("SetSessionValueForList")]
        public IActionResult SetSessionValueForList(DtoSetSessionValueForListInModel dtoSetSessionValueForListInModel)
        {
            try
            {
                var setSessionValueForListResponse = _commonAppBAL.SetSessionValueForList(dtoSetSessionValueForListInModel);
                if (setSessionValueForListResponse != null)
                {
                    if (setSessionValueForListResponse == "SUCCESS")
                    {
                        TryValidateModel(setSessionValueForListResponse);
                        return Ok(setSessionValueForListResponse);   // returns 200
                    }
                    else if (setSessionValueForListResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, setSessionValueForListResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueForListInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500             
            }
        }

        [HttpPost("InsICD10Date")]
        public IActionResult InsICD10Date(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var insICD10DateResponse = _commonAppBAL.InsICD10Date(dtoBaseInModel);
                if (insICD10DateResponse != null)
                {
                    if (insICD10DateResponse == "SUCCESS")
                    {
                        TryValidateModel(insICD10DateResponse);
                        return Ok(insICD10DateResponse);   // returns 200
                    }
                    else if (insICD10DateResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, insICD10DateResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500             
            }
        }
        [HttpPost("GetSportPositions")]
        public IActionResult GetSportPositions([FromBody] DtoGetSportPositionsInModel dtoGetSportPositionsInModel)
        {
            try
            {
                var getSportPositionsResponse = _commonAppBAL.GetSportPositions(dtoGetSportPositionsInModel);
                if (getSportPositionsResponse != null)
                {
                    TryValidateModel(getSportPositionsResponse);
                    if (getSportPositionsResponse.Item1 == "SUCCESS")
                    {
                        return Ok(getSportPositionsResponse.Item2); // returns 200
                    }
                    else if (getSportPositionsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getSportPositionsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSportPositionsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #region States start
        [HttpPost("Getstates")]
        public IActionResult Getstates([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getstatesresponse = _commonAppBAL.Getstates(dtoBaseInModel);
                if (getstatesresponse != null)
                {
                    if (getstatesresponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getstatesresponse.Item2);
                        return Ok(getstatesresponse.Item2);     // returns 200
                    }
                    else if (getstatesresponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getstatesresponse.Item1);   // returns 500  
                }
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        [HttpPost("SetExcludeSessionRecordForList")]
        public IActionResult SetExcludeSessionRecordForList(DtoExcludeParamInModel dtoExcludeParamInModel)
        {
            try
            {
                var setExcludeSessionRecordResponse = _commonAppBAL.SetExcludeSessionRecordForList(dtoExcludeParamInModel);
                if (setExcludeSessionRecordResponse != null)
                {
                    if (setExcludeSessionRecordResponse == "SUCCESS")
                    {
                        TryValidateModel(setExcludeSessionRecordResponse);
                        return Ok(setExcludeSessionRecordResponse);   // returns 200
                    }
                    else if (setExcludeSessionRecordResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, setExcludeSessionRecordResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoExcludeParamInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500             
            }
        }

        #region GetBillErrorDetails
        [HttpPost("GetBillErrorDetails")]
        public IActionResult GetBillErrorDetails([FromBody] DtoGetBillErrorInModel dtoGetBillErrorInModel)
        {
            try
            {
                var getBillErrorDetailsResponse = _commonAppBAL.GetBillErrorDetails(dtoGetBillErrorInModel);
                if (getBillErrorDetailsResponse != null)
                {
                    if (getBillErrorDetailsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getBillErrorDetailsResponse.Item2);
                        return Ok(getBillErrorDetailsResponse.Item2); // returns 200
                    }
                    else if (getBillErrorDetailsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();  // returns 401
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, getBillErrorDetailsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);    // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetBillErrorInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion GetBillErrorDetails

        #region GetBillOptionEditFlag
        [HttpPost("GetBillOptionEditFlag")]
        public IActionResult GetBillOptionEditFlag([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getBillOptionEditFlagResponse = _commonAppBAL.GetBillOptionEditFlag(dtoBaseInModel);
                if (getBillOptionEditFlagResponse != null)
                {
                    if (getBillOptionEditFlagResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getBillOptionEditFlagResponse.Item2);
                        return Ok(getBillOptionEditFlagResponse.Item2);   // returns 200
                    }
                    else if (getBillOptionEditFlagResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401  
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getBillOptionEditFlagResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
        }
        #endregion GetBillOptionEditFlag

        #region GetAlerts
        [HttpPost("GetAlerts")]
        public IActionResult GetAlerts([FromBody] DtoGetAlertsInModel dtoGetAlertsInModel)
        {
            try
            {
                var getAlertsResponse = _commonAppBAL.GetAlerts(dtoGetAlertsInModel);
                if (getAlertsResponse != null)
                {
                    if (getAlertsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getAlertsResponse.Item2);
                        return Ok(getAlertsResponse.Item2);   // returns 200
                    }
                    else if (getAlertsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401  
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getAlertsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAlertsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
        }
        #endregion GetAlerts       

        #region Get Injury Provider Start  
        [HttpPost("GetInjProvider")]
        public IActionResult GetInjProvider([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getInjProviderResponse = _commonAppBAL.GetInjProvider(dtoBaseInModel);
                if (getInjProviderResponse != null)
                {
                    TryValidateModel(getInjProviderResponse.Item2);
                    if (getInjProviderResponse.Item1 == "SUCCESS")
                    {
                        return Ok(getInjProviderResponse.Item2); // returns 200
                    }
                    else if (getInjProviderResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, getInjProviderResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region Get Injury Body Area Start   
        [HttpPost("GetInjBodyArea")]
        public IActionResult GetInjBodyArea([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getInjBodyAreaResponse = _commonAppBAL.GetInjBodyArea(dtoBaseInModel);
                if (getInjBodyAreaResponse != null)
                {
                    TryValidateModel(getInjBodyAreaResponse.Item2);
                    if (getInjBodyAreaResponse.Item1 == "SUCCESS")
                    {
                        return Ok(getInjBodyAreaResponse.Item2); // returns 200
                    }
                    else if (getInjBodyAreaResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, getInjBodyAreaResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region Get Play Status Start    
        [HttpPost("GetPlayStatus")]
        public IActionResult GetPlayStatus([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getPlayStatusResponse = _commonAppBAL.GetPlayStatus(dtoBaseInModel);
                if (getPlayStatusResponse != null)
                {
                    TryValidateModel(getPlayStatusResponse.Item2);
                    if (getPlayStatusResponse.Item1 == "SUCCESS")
                    {
                        return Ok(getPlayStatusResponse.Item2); // returns 200
                    }
                    else if (getPlayStatusResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, getPlayStatusResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region Get Athletic trainer start        
        [HttpPost("GetAthleticTrainer")]
        public IActionResult GetAthleticTrainer([FromBody] DtoGetInjuryTrainerInModel dtoGetAthleticTrainerInModel)
        {
            try
            {
                var getAthleticTrainerResponse = _commonAppBAL.GetAthleticTrainer(dtoGetAthleticTrainerInModel);
                if (getAthleticTrainerResponse != null)
                {
                    TryValidateModel(getAthleticTrainerResponse.Item2);
                    if (getAthleticTrainerResponse.Item1 == "SUCCESS")
                    {
                        return Ok(getAthleticTrainerResponse.Item2); // returns 200
                    }
                    else if (getAthleticTrainerResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, getAthleticTrainerResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAthleticTrainerInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region GET DRS ORDER
        [HttpPost("GetDrOrder")]
        public IActionResult GetDrOrder([FromBody] DtoGetDrOrderInModel dtoGetDrOrderInModel)
        {
            try
            {
                var getDrOrderResponse = _commonAppBAL.GetDrOrder(dtoGetDrOrderInModel);
                if (getDrOrderResponse != null)
                {
                    TryValidateModel(getDrOrderResponse.Item2);
                    if (getDrOrderResponse.Item1 == "SUCCESS")
                    {
                        return Ok(getDrOrderResponse.Item2); // returns 200
                    }
                    else if (getDrOrderResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, getDrOrderResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetDrOrderInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region Get Inj Body Part Start
        [HttpPost("GetInjBodyPart")]
        public IActionResult GetInjBodyPart([FromBody] DtoGetInjBodyPartInModel dtoGetInjBodyPartInModel)
        {
            try
            {
                var getInjBodyPartResponse = _commonAppBAL.GetInjBodyPart(dtoGetInjBodyPartInModel);
                if (getInjBodyPartResponse != null)
                {
                    TryValidateModel(getInjBodyPartResponse.Item2);
                    if (getInjBodyPartResponse.Item1 == "SUCCESS")
                    {
                        return Ok(getInjBodyPartResponse.Item2); // returns 200
                    }
                    else if (getInjBodyPartResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, getInjBodyPartResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInjBodyPartInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region Get Init Evaluation Start
        [HttpPost("GetInitEvaluation")]
        public IActionResult GetInitEvaluation([FromBody] DtoGetInitEvaluationInModel dtoGetInitEvaluationInModel)
        {
            try
            {
                var getInitEvaluationResponse = _commonAppBAL.GetInitEvaluation(dtoGetInitEvaluationInModel);
                if (getInitEvaluationResponse != null)
                {
                    TryValidateModel(getInitEvaluationResponse.Item2);
                    if (getInitEvaluationResponse.Item1 == "SUCCESS")
                    {
                        return Ok(getInitEvaluationResponse.Item2); // returns 200
                    }
                    else if (getInitEvaluationResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, getInitEvaluationResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInitEvaluationInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region Get Injuries start
        [HttpPost("GetInjuries")]
        public IActionResult GetInjuries([FromBody] DtoGetInjuriesInModel dtoGetInjuriesInModel)
        {
            try
            {
                var getInjuriesResponse = _commonAppBAL.GetInjuries(dtoGetInjuriesInModel);
                if (getInjuriesResponse != null)
                {
                    TryValidateModel(getInjuriesResponse.Item2);
                    if (getInjuriesResponse.Item1 == "SUCCESS")
                    {
                        return Ok(getInjuriesResponse.Item2); // returns 200
                    }
                    else if (getInjuriesResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, getInjuriesResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInjuriesInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region Get Injury Sites Start
        [HttpPost("GetInjSites")]
        public IActionResult GetInjSites([FromBody] DtoGetInjurySitesInModel dtoGetInjurySitesInModel)
        {
            try
            {
                var getInjSitesResponse = _commonAppBAL.GetInjSites(dtoGetInjurySitesInModel);
                if (getInjSitesResponse != null)
                {
                    TryValidateModel(getInjSitesResponse.Item2);
                    if (getInjSitesResponse.Item1 == "SUCCESS")
                    {
                        return Ok(getInjSitesResponse.Item2); // returns 200
                    }
                    else if (getInjSitesResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, getInjSitesResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInjurySitesInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region Get Injury Severity Start
        [HttpPost("getInjSeverity")]
        public IActionResult GetInjSeverity([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getInjSeverityResponse = _commonAppBAL.GetInjSeverity(dtoBaseInModel);
                if (getInjSeverityResponse != null)
                {
                    TryValidateModel(getInjSeverityResponse.Item2);
                    if (getInjSeverityResponse.Item1 == "SUCCESS")
                    {
                        return Ok(getInjSeverityResponse.Item2); // returns 200
                    }
                    else if (getInjSeverityResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, getInjSeverityResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region Get Injury Doctors Start
        [HttpPost("GetInjDoctors")]
        public IActionResult GetInjDoctors([FromBody] DtoGetInjDoctorsInModel dtoGetInjDoctorsInModel)
        {
            try
            {
                var getInjDoctorsResponse = _commonAppBAL.GetInjDoctors(dtoGetInjDoctorsInModel);
                if (getInjDoctorsResponse != null)
                {
                    TryValidateModel(getInjDoctorsResponse.Item2);
                    if (getInjDoctorsResponse.Item1 == "SUCCESS")
                    {
                        return Ok(getInjDoctorsResponse.Item2); // returns 200
                    }
                    else if (getInjDoctorsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status406NotAcceptable, getInjDoctorsResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInjDoctorsInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region TimeZones
        [HttpPost("GetTimeZones")]
        public IActionResult GetTimeZones([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getTimeZonesResponse = _commonAppBAL.GetTimeZones(dtoBaseInModel);
                if (getTimeZonesResponse != null)
                {
                    if (getTimeZonesResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getTimeZonesResponse.Item2);
                        return Ok(getTimeZonesResponse.Item2); // returns 200
                    }
                    else if (getTimeZonesResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();      // returns 500 
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getTimeZonesResponse.Item1);  // returns 401
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion
        #region GetBodyPart Start
        [HttpPost("GetBodyParts")]
        public IActionResult GetBodyParts([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getBodyPartsResponse = _commonAppBAL.GetBodyParts(dtoBaseInModel);
                if (getBodyPartsResponse != null)
                {
                    if (getBodyPartsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getBodyPartsResponse.Item2);
                        return Ok(getBodyPartsResponse.Item2);   // returns 200
                    }
                    else if (getBodyPartsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401  
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getBodyPartsResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
        }
        #endregion GetBodyPart End

        #region GetInjury Start
        [HttpPost("GetInjury")]
        public IActionResult GetInjury([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getInjuryResponse = _commonAppBAL.GetInjury(dtoBaseInModel);
                if (getInjuryResponse != null)
                {
                    if (getInjuryResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getInjuryResponse.Item2);
                        return Ok(getInjuryResponse.Item2);   // returns 200
                    }
                    else if (getInjuryResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401  
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getInjuryResponse.Item1);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
        }
        #endregion GetBodyPart End

        #region Location
        [HttpPost("GetLocations")]
        public IActionResult GetLocations([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getLocationsResponse = _commonAppBAL.GetLocations(dtoBaseInModel);

                if (getLocationsResponse != null)
                {
                    if (getLocationsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getLocationsResponse.Item2);
                        return Ok(getLocationsResponse.Item2); // returns 200
                    }
                    else if (getLocationsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getLocationsResponse.Item1);
                }

                return StatusCode(StatusCodes.Status500InternalServerError); // returns 400
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region DataLysFlag
        [HttpPost("GetAddStudDatalysFlag")]
        public IActionResult GetAddStudDatalysFlag([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getAddStudDatalysFlagResponse = _commonAppBAL.GetAddStudDatalysFlag(dtoBaseInModel);
                if (getAddStudDatalysFlagResponse != null)
                {
                    TryValidateModel(getAddStudDatalysFlagResponse);
                    return Ok(getAddStudDatalysFlagResponse);   // returns 200
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
        }
        #endregion

        [HttpPost("GetRefreshDashWidItem")]
        public IActionResult GetRefreshDashWidItem([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getRefreshDashWidItemResponse = _commonAppBAL.GetRefreshDashWidItem(dtoBaseInModel);

                if (getRefreshDashWidItemResponse != null)
                {
                    if (getRefreshDashWidItemResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getRefreshDashWidItemResponse.Item2);
                        return Ok(getRefreshDashWidItemResponse.Item2); // returns 200
                    }
                    else if (getRefreshDashWidItemResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getRefreshDashWidItemResponse.Item1);
                }

                return StatusCode(StatusCodes.Status500InternalServerError); // returns 400
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #region GetApplications
        [HttpPost("GetApplications")]
        public IActionResult GetApplications([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getApplicationsResponse = _commonAppBAL.GetApplications(dtoBaseInModel);

                if (getApplicationsResponse != null)
                {
                    if (getApplicationsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getApplicationsResponse.Item2);
                        return Ok(getApplicationsResponse.Item2); // returns 200
                    }
                    else if (getApplicationsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getApplicationsResponse.Item1);
                }

                return StatusCode(StatusCodes.Status500InternalServerError); // returns 400
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region SetApplication
        [HttpPost("SetApplication")]
        public IActionResult SetApplication(DtoSetApplicationInModel dtoSetApplicationInModel)
        {
            try
            {
                var setApplicationResponse = _commonAppBAL.SetApplication(dtoSetApplicationInModel);
                if (setApplicationResponse != null)
                {
                    if (setApplicationResponse == "SUCCESS")
                    {
                        TryValidateModel(setApplicationResponse);
                        return Ok(setApplicationResponse);   // returns 200
                    }
                    else if (setApplicationResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, setApplicationResponse);   // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetApplicationInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);   // returns 500             
            }
        }

        #endregion

    }

}
