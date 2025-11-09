/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                         	    21-MAY-2024         Initial - Implement the attachment without using blob dir          
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_ADS.Helpers;
using DAL_ADS.Models;
using DAL_ADS.Services;

namespace BAL_ADS.Services
{
    public class AttBAL : IAttBAL
    {
        private AttDAL _attDAL;

        public AttBAL()
        {
            _attDAL = new AttDAL();
        }

        #region GetAttachmentType Start
        public string GetAttTypeId(DtoGetAttTypeIdInModel dtoGetAttTypeIdInModel)
        {
            try
            {
                return _attDAL.GetAttTypeId(dtoGetAttTypeIdInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAttTypeIdInModel.Token);
                return null;
            }
        }
        #endregion GetAttachmentType End

        #region Attachment (Byte)
        public Tuple<string, DtoUploadByteAttachmentOutModel> UploadByteAttachment(DtoUploadByteAttachmentInModel dtoUploadByteAttachmentInModel)
        {
            try
            {
                return _attDAL.UploadByteAttachment(dtoUploadByteAttachmentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUploadByteAttachmentInModel.Token);
                return null;
            }
        }
        public Tuple<string, DtoDownloadByteAttachmentOutModel> DownloadByteAttachment(DtoDownloadByteAttachmentInModel dtoDownloadByteAttachmentInModel)
        {
            try
            {
                return _attDAL.DownloadByteAttachment(dtoDownloadByteAttachmentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDownloadByteAttachmentInModel.Token);
                return null;
            }
        }
        public string UpdateAttachmentDesc(DtoUpdateAttachmentDescInModel dtoUpdateAttachmentDescInModel)
        {
            try
            {
                return _attDAL.UpdateAttachmentDesc(dtoUpdateAttachmentDescInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUpdateAttachmentDescInModel.Token);
                return null;
            }

        }
        public string UpdateGrpAttInfo(DtoUpdateGrpAttInfoInModel dtoUpdateGrpAttInfoInModel)
        {
            try
            {
                return _attDAL.UpdateGrpAttInfo(dtoUpdateGrpAttInfoInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUpdateGrpAttInfoInModel.Token);
                return null;
            }
        }
        public string DeleteAttachment(DtoDeleteAttachmentInModel dtoDeleteAttachmentInModel)
        {
            try
            {
                return _attDAL.DeleteAttachment(dtoDeleteAttachmentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDeleteAttachmentInModel.Token);
                return null;
            }

        }
        public Tuple<string, IEnumerable<DtoGetAttachmentZipOutModel>> GetAttachmentZip(DtoGetAttachmentZipInModel dtoGetAttachmentZipInModel)
        {
            try
            {
                return _attDAL.GetAttachmentZip(dtoGetAttachmentZipInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAttachmentZipInModel.Token);
                return null;
            }
        }
        public string ManageProfileImage(ManageProfileImageInModel manageProfileImageInModel)
        {
            try
            {
                return _attDAL.ManageProfileImage(manageProfileImageInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, manageProfileImageInModel.Token);
                return null;
            }
        }
        #endregion

        #region Portal_Attachment (Byte)
        public Tuple<string, DtoUploadPortalByteAttachmentOutModel> UploadPortalByteAttachment(DtoUploadPortalByteAttachmentInModel dtoUploadPortalByteAttachmentInModel)
        {
            try
            {
                return _attDAL.UploadPortalByteAttachment(dtoUploadPortalByteAttachmentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUploadPortalByteAttachmentInModel.Token);
                return null;
            }
        }
        public Tuple<string, DtoDownloadPortalByteAttachmentOutModel> DownloadPortalByteAttachment(DtoDownloadPortalByteAttachmentInModel dtoDownloadPortalByteAttachmentInModel)
        {
            try
            {
                return _attDAL.DownloadPortalByteAttachment(dtoDownloadPortalByteAttachmentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDownloadPortalByteAttachmentInModel.Token);
                return null;
            }
        }
        public Tuple<string, DtoGetPortalAttachmentOutModel> GetPortalAttachment(DtoGetPortalAttachmentInModel dtoGetPortalAttachmentInModel)
        {
            try
            {
                return _attDAL.GetPortalAttachment(dtoGetPortalAttachmentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetPortalAttachmentInModel.Token);
                return null;
            }
        }
        #endregion
    }
}
