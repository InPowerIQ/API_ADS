/*====================================================================================================================================================
---------------------------------------API Objects----------------------------------------------------------------------------------------------------
Controller                             IBAL                         	BAL		 			        DAL		 			        Model                   
------------------------------------------------------------------------------------------------------------------------------------------------------
DashboardController.cs            IDashboardWidgetBAL.cs           DashboardWidgetBAL.cs   		DashboardWidgetDAL.cs		DashboardModels.cs  
                           
------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Manoj Britto A                      26-Sep-2023              		   Initial
                    
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using BAL_ADS.Services;
using DAL_ADS.Helpers;
using DAL_ADS.Models;
using DAL_ADS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API_ADS.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardWidgetBAL _dashboardWidgetBAL;
        public DashboardController(IDashboardWidgetBAL dashboardWidgetBAL)
        {
            _dashboardWidgetBAL = dashboardWidgetBAL;

        }

        #region Dashboard

        [HttpPost("GetWidget")]
        public IActionResult GetWidget([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getWidgetResponse = _dashboardWidgetBAL.GetWidget(dtoBaseInModel);
                if (getWidgetResponse != null)
                {
                    if (getWidgetResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getWidgetResponse.Item2);
                        return Ok(getWidgetResponse.Item2); // returns 200
                    }
                    else if (getWidgetResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getWidgetResponse.Item1); // return 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // return 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
       

        [HttpPost("GetCalenderEvents")]
        public IActionResult GetCalenderEvents([FromBody] DtoGetDashboardCalenderInModel dtoGetDshbordCalenderInModel)
        {
            try
            {
                var getCalenderEventsResponse = _dashboardWidgetBAL.GetCalenderEvents(dtoGetDshbordCalenderInModel);
                if (getCalenderEventsResponse != null)
                {
                    if (getCalenderEventsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getCalenderEventsResponse.Item2);
                        return Ok(getCalenderEventsResponse.Item2); // returns 200
                    }
                    else if (getCalenderEventsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getCalenderEventsResponse.Item1); // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetDshbordCalenderInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("GetCalenderItems")]
        public IActionResult GetCalenderItems([FromBody] DtoGetDashboardCalenderInModel dtoGetDshbordCalenderInModel)
        {
            try
            {
                //List<DtoGetDashboardCalenderItemsOutModel> dtoGetDashboardCalenderItemsOutModels = new List<DtoGetDashboardCalenderItemsOutModel>();
                //return Ok(dtoGetDashboardCalenderItemsOutModels);

                var getCalenderItemsResponse = _dashboardWidgetBAL.GetCalenderItems(dtoGetDshbordCalenderInModel);
                if (getCalenderItemsResponse != null)
                {
                    if (getCalenderItemsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getCalenderItemsResponse.Item2);
                        return Ok(getCalenderItemsResponse.Item2); // returns 200
                    }
                    else if (getCalenderItemsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getCalenderItemsResponse.Item1); // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetDshbordCalenderInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("CalenderItemsSave")]
        public IActionResult CalenderItemsSave([FromBody] DtoDashboardCalenderInModel dtoDashbordCalenderInModel)
        {
            try
            {
                var saveCalenderItemsResponse = _dashboardWidgetBAL.CalenderItemsSave(dtoDashbordCalenderInModel);
                if (saveCalenderItemsResponse != null)
                {
                    if (saveCalenderItemsResponse == "SUCCESS")
                    {
                        return Ok(saveCalenderItemsResponse); // returns 200
                    }
                    else if (saveCalenderItemsResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDashbordCalenderInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("RefreshFlag")]
        public IActionResult RefreshFlag([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var RefreshFlagResponse = _dashboardWidgetBAL.RefreshFlag(dtoBaseInModel);
                if (RefreshFlagResponse != null)
                {
                    if (RefreshFlagResponse == "SUCCESS")
                    {
                        return Ok(RefreshFlagResponse); // returns 200
                    }
                    else if (RefreshFlagResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region Customize Dashboard
        [HttpPost("GetCustWidget")]
        public IActionResult GetCustWidget([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getCustWidgetResponse = _dashboardWidgetBAL.GetCustWidget(dtoBaseInModel);
                if (getCustWidgetResponse != null)
                {
                    if (getCustWidgetResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getCustWidgetResponse.Item2);
                        return Ok(getCustWidgetResponse.Item2); // returns 200
                    }
                    else if (getCustWidgetResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getCustWidgetResponse.Item1);  // returns 500 
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("GetDashBoardResetToDefault")]
        public IActionResult GetDashBoardResetToDefault([FromBody] DtoDashboardResetToDefaultInModel dtoDashboardResetToDefault)
        {
            try
            {
                var DashBoardResetToDefaultResponse = _dashboardWidgetBAL.GetDashBoardResetToDefault(dtoDashboardResetToDefault);
                if (DashBoardResetToDefaultResponse != null)
                {
                    if (DashBoardResetToDefaultResponse == "SUCCESS")
                    {
                        return Ok(DashBoardResetToDefaultResponse); // returns 200
                    }
                    else if (DashBoardResetToDefaultResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                }
                return StatusCode(StatusCodes.Status500InternalServerError);  // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDashboardResetToDefault.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("SaveCustomizeWidget")]
        public IActionResult SaveCustomizeWidget([FromBody] DtoDashboardCustomizeInModel dtoDashbordCustomizeInModel)
        {
            try
            {
                var saveCustomizeWidgetResponse = _dashboardWidgetBAL.SaveCustomizeWidget(dtoDashbordCustomizeInModel);
                if (saveCustomizeWidgetResponse != null)
                {
                    if (saveCustomizeWidgetResponse == "SUCCESS")
                    {
                        return Ok(saveCustomizeWidgetResponse); // returns 200
                    }
                    else if (saveCustomizeWidgetResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDashbordCustomizeInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion

        #region GetAdminNews

        [HttpPost("GetAdminNews")]
        public IActionResult GetAdminNews([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getAdminNewsResponse = _dashboardWidgetBAL.GetAdminNews(dtoBaseInModel);
                if (getAdminNewsResponse != null)
                {
                    if (getAdminNewsResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getAdminNewsResponse.Item2);
                        return Ok(getAdminNewsResponse.Item2); // returns 200
                    }
                    else if (getAdminNewsResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getAdminNewsResponse.Item1); // return 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError); // return 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        #endregion

        #region  Menu
        [HttpPost("GetMenu")]
        public IActionResult GetMenu([FromBody] DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                var getMenuResponse = _dashboardWidgetBAL.GetMenu(dtoBaseInModel);
                if (getMenuResponse != null)
                {
                    if (getMenuResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getMenuResponse.Item2);
                        return Ok(getMenuResponse.Item2);
                    }
                    else if (getMenuResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getMenuResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion


    }
}
