/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                         	    21-MAY-2024         Initial - Implement the attachment without using blob dir          
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_ADS.Models;

namespace BAL_ADS.Services
{
    public interface IAttBAL
    {
        #region GetAttachmentType Start
        string GetAttTypeId(DtoGetAttTypeIdInModel dtoGetAttTypeIdInModel);

        #endregion GetAttachmentType End

        #region Attachment (Byte)
        public Tuple<string, DtoUploadByteAttachmentOutModel> UploadByteAttachment(DtoUploadByteAttachmentInModel dtoUploadByteAttachmentInModel);
        public Tuple<string, DtoDownloadByteAttachmentOutModel> DownloadByteAttachment(DtoDownloadByteAttachmentInModel dtoDownloadByteAttachmentInModel);
        string UpdateAttachmentDesc(DtoUpdateAttachmentDescInModel dtoUpdateAttachmentDescInModel);
        string UpdateGrpAttInfo(DtoUpdateGrpAttInfoInModel dtoUpdateGrpAttInfoInModel);
        string DeleteAttachment(DtoDeleteAttachmentInModel dtoDeleteAttachmentInModel);
        Tuple<string, IEnumerable<DtoGetAttachmentZipOutModel>> GetAttachmentZip(DtoGetAttachmentZipInModel dtoGetAttachmentZipInModel);
        string ManageProfileImage(ManageProfileImageInModel manageProfileImageInModel);
        #endregion

        #region Portal_Attachment (Byte)
        public Tuple<string, DtoUploadPortalByteAttachmentOutModel> UploadPortalByteAttachment(DtoUploadPortalByteAttachmentInModel dtoUploadPortalByteAttachmentInModel);
        public Tuple<string, DtoDownloadPortalByteAttachmentOutModel> DownloadPortalByteAttachment(DtoDownloadPortalByteAttachmentInModel dtoDownloadPortalByteAttachmentInModel);
        Tuple<string, DtoGetPortalAttachmentOutModel> GetPortalAttachment(DtoGetPortalAttachmentInModel dtoGetPortalAttachmentInModel);

        #endregion
    }
}
