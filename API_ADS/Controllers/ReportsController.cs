/*============================================================================================================================================================================
---------------------------------------API Objects----------------------------------------------------------------------------------------------------------------------------
Controller                      IBAL                    BAL                     DAL                          Model                   
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
ReportsController.cs            IReportsBAL.cs          ReportsBAL.cs           ReportsDAL.cs                ReportsModels.cs  
                           
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                             When                What 
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Arun Pandian S                  29-JUN-2023         Initial check-in for multiplesites
Vignesh AB                      21-MAY-2024         Removed blob_dir used methods                 
----------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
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
    public class ReportsController : ControllerBase
    {
        private readonly IReportsBAL _reportsBAL;
        public ReportsController( IReportsBAL reportsBAL)
        {
            _reportsBAL = reportsBAL;
        }

        [HttpPost("RunBOReport")]
        public IActionResult RunBOReport([FromBody] DtoBOTelerikReportInModel dtoBOTelerikReportInModel)
        {
            try
            {
                var response = _reportsBAL.RunBOReport(dtoBOTelerikReportInModel);
                if (response != null)
                {
                    return Ok(response); // returns 200
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBOTelerikReportInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

    }
}