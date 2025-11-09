/*==========================================================================================================================================================
---------------------------------------API Objects----------------------------------------------------------------------------------------------------------
Controller                             IBAL                         	BAL		 			            DAL		 			        Model                   
------------------------------------------------------------------------------------------------------------------------------------------------------------
AttachmentController.cs                 IAttachmentBAL.cs               AttachmentBAL.cs   		        IAttachmentDAL.cs	        IAttachmentModels.cs  
                           
------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			    When                What 
------------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                         	    22-MAY-2024         Initial - Implement the attachment without using blob dir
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
    public class AttachmentController : ControllerBase
    {
        private readonly IAttBAL _attBAL;
        public AttachmentController(IAttBAL attBAL)
        {
            _attBAL = attBAL;
        }

        #region GetAttachmentType Start
        [HttpPost("GetAttTypeId")]
        public IActionResult GetAttTypeId([FromBody] DtoGetAttTypeIdInModel dtoGetAttTypeIdInModel)
        {
            try
            {
                var GetAttTypeIdResponse = _attBAL.GetAttTypeId(dtoGetAttTypeIdInModel);
                if (GetAttTypeIdResponse != null)
                {

                    return Ok(GetAttTypeIdResponse); // returns 200
                }
                return StatusCode(StatusCodes.Status500InternalServerError, GetAttTypeIdResponse); // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAttTypeIdInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion GetAttachmentType End

        #region Attachment (Byte)
        [HttpPost("UploadByteAttachment")]
        public IActionResult UploadByteAttachment(DtoUploadByteAttachmentInModel dtoUploadByteAttachmentInModel)
        {
            try
            {
                var uploadByteAttachmentResponse = _attBAL.UploadByteAttachment(dtoUploadByteAttachmentInModel);
                if (uploadByteAttachmentResponse != null)
                {
                    if (uploadByteAttachmentResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(uploadByteAttachmentResponse.Item2);
                        return Ok(uploadByteAttachmentResponse.Item2);
                    }
                    else if (uploadByteAttachmentResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, uploadByteAttachmentResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500   
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUploadByteAttachmentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("DownloadByteAttachment")]
        public IActionResult DownloadByteAttachment(DtoDownloadByteAttachmentInModel dtoDownloadByteAttachmentInModel)
        {
            try
            {
                var downloadByteAttachmentResponse = _attBAL.DownloadByteAttachment(dtoDownloadByteAttachmentInModel);
                if (downloadByteAttachmentResponse != null)
                {
                    if (downloadByteAttachmentResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(downloadByteAttachmentResponse.Item2);
                        return Ok(downloadByteAttachmentResponse.Item2); // returns 200
                    }
                    else if (downloadByteAttachmentResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, downloadByteAttachmentResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500   
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDownloadByteAttachmentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("UpdateAttachmentDesc")]
        public IActionResult UpdateAttachmentDesc([FromBody] DtoUpdateAttachmentDescInModel dtoUpdateAttachmentDescInModel)
        {
            try
            {
                var updateAttachmentDescResponse = _attBAL.UpdateAttachmentDesc(dtoUpdateAttachmentDescInModel);
                if (updateAttachmentDescResponse != null)
                {
                    if (updateAttachmentDescResponse == "SUCCESS")
                    {
                        return Ok(updateAttachmentDescResponse); // returns 200
                    }
                    else if (updateAttachmentDescResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized(); // returns 401
                    }
                }
                return StatusCode(StatusCodes.Status500InternalServerError);  // returns 500 

            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUpdateAttachmentDescInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("UpdateGrpAttInfo")]
        public IActionResult UpdateGrpAttInfo(DtoUpdateGrpAttInfoInModel dtoUpdateGrpAttInfoInModel)
        {
            try
            {
                var updateGrpAttInfoResponse = _attBAL.UpdateGrpAttInfo(dtoUpdateGrpAttInfoInModel);
                if (updateGrpAttInfoResponse != null)
                {
                    if (updateGrpAttInfoResponse == "SUCCESS")
                    {
                        TryValidateModel(updateGrpAttInfoResponse);
                        return Ok(updateGrpAttInfoResponse);
                    }
                    else if (updateGrpAttInfoResponse == "NO_DATA_FOUND")
                    {
                        return StatusCode(StatusCodes.Status406NotAcceptable, "No data found.");
                    }
                    else if (updateGrpAttInfoResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, updateGrpAttInfoResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500   
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUpdateGrpAttInfoInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("DeleteAttachment")]
        public IActionResult DeleteAttachment([FromBody] DtoDeleteAttachmentInModel dtoDeleteAttachmentInModel)
        {
            try
            {
                var deleteAttachmentResponse = _attBAL.DeleteAttachment(dtoDeleteAttachmentInModel);
                if (deleteAttachmentResponse != null)
                {
                    if (deleteAttachmentResponse == "SUCCESS")
                    {
                        return Ok(deleteAttachmentResponse); // returns 200
                    }
                    else if (deleteAttachmentResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized(); // returns 401
                    }
                }
                return StatusCode(StatusCodes.Status500InternalServerError);  // returns 500 

            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDeleteAttachmentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("GetAttachmentZip")]
        public IActionResult GetAttachmentZip([FromBody] DtoGetAttachmentZipInModel dtoGetAttachmentZipInModel)
        {
            try
            {
                var getAttachmentZipResponse = _attBAL.GetAttachmentZip(dtoGetAttachmentZipInModel);
                if (getAttachmentZipResponse != null)
                {
                    if (getAttachmentZipResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getAttachmentZipResponse.Item2);
                        return Ok(getAttachmentZipResponse.Item2); // returns 200
                    }
                    else if (getAttachmentZipResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getAttachmentZipResponse.Item1);     // returns 500
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAttachmentZipInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("ManageProfileImage")]
        public IActionResult ManageProfileImage(ManageProfileImageInModel manageProfileImageInModel)
        {
            try
            {
                var manageProfileImageResponse = _attBAL.ManageProfileImage(manageProfileImageInModel);
                if (manageProfileImageResponse != null)
                {
                    if (manageProfileImageResponse == "SUCCESS")
                    {
                        TryValidateModel(manageProfileImageResponse);
                        return Ok(manageProfileImageResponse);
                    }
                    else if (manageProfileImageResponse == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, manageProfileImageResponse);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, manageProfileImageInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion

        #region Portal_Attachment (Byte)

        [HttpPost("UploadPortalByteAttachment")]
        public IActionResult UploadPortalByteAttachment(DtoUploadPortalByteAttachmentInModel dtoUploadPortalByteAttachmentInModel)
        {
            try
            {
                var uploadPortalByteAttachmentResponse = _attBAL.UploadPortalByteAttachment(dtoUploadPortalByteAttachmentInModel);
                if (uploadPortalByteAttachmentResponse != null)
                {
                    if (uploadPortalByteAttachmentResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(uploadPortalByteAttachmentResponse.Item2);
                        return Ok(uploadPortalByteAttachmentResponse.Item2);
                    }
                    else if (uploadPortalByteAttachmentResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, uploadPortalByteAttachmentResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500   
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUploadPortalByteAttachmentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("DownloadPortalByteAttachment")]
        public IActionResult DownloadPortalByteAttachment(DtoDownloadPortalByteAttachmentInModel dtoDownloadPortalByteAttachmentInModel)
        {
            try
            {
                var downloadPortalByteAttachmentResponse = _attBAL.DownloadPortalByteAttachment(dtoDownloadPortalByteAttachmentInModel);
                if (downloadPortalByteAttachmentResponse != null)
                {
                    if (downloadPortalByteAttachmentResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(downloadPortalByteAttachmentResponse.Item2);
                        return Ok(downloadPortalByteAttachmentResponse.Item2); // returns 200
                    }
                    else if (downloadPortalByteAttachmentResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, downloadPortalByteAttachmentResponse.Item1);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500   
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDownloadPortalByteAttachmentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }

        [HttpPost("GetPortalAttachment")]
        public IActionResult GetPortalAttachment([FromBody] DtoGetPortalAttachmentInModel dtoGetPortalAttachmentInModel)
        {
            try
            {
                var getPortalAttachmentResponse = _attBAL.GetPortalAttachment(dtoGetPortalAttachmentInModel);
                if (getPortalAttachmentResponse != null)
                {
                    if (getPortalAttachmentResponse.Item1 == "SUCCESS")
                    {
                        TryValidateModel(getPortalAttachmentResponse.Item2);
                        return Ok(getPortalAttachmentResponse.Item2); // returns 200
                    }
                    else if (getPortalAttachmentResponse.Item1 == "UNAUTHORIZED")
                    {
                        return Unauthorized();   // returns 401
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError, getPortalAttachmentResponse.Item1);     // returns 500  
                }
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPortalAttachmentInModel.Token);
                return StatusCode(StatusCodes.Status500InternalServerError);     // returns 500  
            }
        }
        #endregion
    }
}
