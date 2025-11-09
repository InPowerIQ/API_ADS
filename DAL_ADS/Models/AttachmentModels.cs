/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                    What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Vignesh AB                         	    22-FEB-2024             Implement the attachment without using blob dir          
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_ADS.Helpers;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace DAL_ADS.Models
{
    #region GetAttachmentType Start
    public class DtoGetAttTypeIdInModel : DtoBaseInModel
    {
        [OrchrStringLength(10)]
        public string? AttTypCode { get; set; }
    }
    #endregion GetAttachmentType End

    #region Byte Attachment
    public class DtoUploadByteAttachmentInModel : DtoBaseInModel
    {
        [OrchrStringLength(60)]
        [AntiXssText]
        public string? FileName { get; set; }

        [OrchrStringLength(200)]
        [AntiXssText]
        public string? FileSpec { get; set; }

        [IDORStrLength]
        public string? AttTypID { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? ReceivedDate { get; set; }

        [IDORStrLength]
        public string? GrpAttTypID { get; set; }
        [IDORStrLength]
        public string? StuID { get; set; }

        public byte[] Filebyte { get; set; }

        [OrchrStringLength(35)]
        public string? ARCColumnName { get; set; }

        [IDORStrLength]
        public string? ARCColumnValue { get; set; }
    }

    public class DtoUploadByteAttachmentOutModel
    {
        [IDORStrLength]
        public string? AttID { get; set; }
    }

    public class DtoDownloadByteAttachmentInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? AttID { get; set; }
    }

    public class DtoDownloadByteAttachmentOutModel
    {
        [StringLength(200)]
        public string? DownloadFileName { get; set; }
        public byte[]? DownloadByte { get; set; }
    }

    public class DtoUpdateAttachmentDescInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? AttID { get; set; }

        [OrchrStringLength(200)]
        [AntiXssText]
        public string? FileSpec { get; set; }
    }

    public class DtoUpdateGrpAttInfoInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? AttID { get; set; }

        [IDORStrLength]
        public string? PtyID { get; set; }

        [OrchrStringLength(60)]
        [AntiXssText]
        public string? FileName { get; set; }

        [IDORStrLength]
        public string? AttTypID { get; set; }

        [IDORStrLength]
        public string? StuID { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? ReceivedDate { get; set; }

        [IDORStrLength]
        public string? GrpAttTypID { get; set; }

        [IDORStrLength]
        public string? StuInsInfoID { get; set; }

        [OrchrStringLength(200)]
        [AntiXssText]
        public string? FileSpec { get; set; }

        public byte[]? Filebyte { get; set; }
    }

    public class DtoDeleteAttachmentInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? AttID { get; set; }
    }

    public class DtoGetAttachmentZipInModel : DtoBaseInModel
    {
        [OrchrRequired]
        [StringLength(int.MaxValue)]
        public string? AttID { get; set; }
    }
    public class DtoGetAttachmentZipOutModel
    {
        public Byte[]? OutFile { get; set; }

        [StringLength(150)]
        public string? FileName { get; set; }

        [StringLength(150)]
        public string? OutFileName { get; set; }
    }

    public class ManageProfileImageInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? AttID { get; set; }

        [IDORStrLength]
        public string? PtyID { get; set; }


        [StringLength(10)]
        public string? Mode { get; set; }

        public byte[]? FileByte { get; set; }
    }
    #endregion

    #region Portal_Attachment
    public class DtoUploadPortalByteAttachmentInModel : DtoBaseInModel
    {
        [OrchrStringLength(200)]
        [AntiXssText]
        public string? FileDesc { get; set; }
        public byte[]? Filebyte { get; set; }
        [IDORStrLength]
        public string? PortAttTypID { get; set; }
        [IDORStrLength]
        public string? PayHdrID { get; set; }
        [IDORStrLength]
        public string? BilHdrID { get; set; }
        [IDORStrLength]
        public string? PayTxnID { get; set; }
        [IDORStrLength]
        public string? InjIncID { get; set; }
    }

    public class DtoUploadPortalByteAttachmentOutModel
    {
        [IDORStrLength]
        public string? PortAttID { get; set; }
    }

    public class DtoDownloadPortalByteAttachmentInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? PortAttID { get; set; }
    }

    public class DtoDownloadPortalByteAttachmentOutModel
    {
        [StringLength(200)]
        public string? DownloadFileName { get; set; }
        public byte[]? DownloadByte { get; set; }
    }

    public class DtoGetPortalAttachmentInModel : DtoBaseInModel
    {
        [OrchrRequired]
        [IDORStrLength]
        public string? DocID { get; set; }

        [OrchrStringLength(150)]
        [OrchrRequired]
        [AntiXssText]
        public string? DocType { get; set; }
    }

    public class DtoGetPortalAttachmentOutModel
    {
        public byte[]? OutFile { get; set; }

        [StringLength(200)]
        public string? OutFileName { get; set; }
    }
    #endregion
}
