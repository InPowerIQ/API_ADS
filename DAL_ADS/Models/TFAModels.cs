using System.ComponentModel.DataAnnotations;

namespace DAL_ADS.Models
{
    public class DtoTFAVerifySendAccessCodeInModel : DtoBaseInModel
    {

        [Required]
        [StringLength(100)]
        public string? AccessCodeID { get; set; }

        [StringLength(6)]
        [RegularExpression(@"^.{6,}$", ErrorMessage = "Invalid access code")]
        [Required(ErrorMessage = "Enter access code")]
        public string? AccessCode { get; set; }

        [StringLength(1)]
        public string? TrustDeviceFlag { get; set; }

        [StringLength(100)]
        public string? UserName { get; set; }

        [StringLength(4000)]
        public string? BrowserDet { get; set; }
    }
    public class DtoTFADeliveryDetailsOutModel
    {
        [StringLength(1000)]
        public string? MaskedContact { get; set; }

        [StringLength(100)]
        public string? ContactType { get; set; }

        [StringLength(100)]
        public string? ContactInfoID { get; set; }
    }

    public class DtoTFASendAccessCodeOutModel
    {
        [StringLength(100)]
        public string? AccessCodeID { get; set; }

        [StringLength(2000)]
        public string? DisplayInformation { get; set; }

        [StringLength(1000)]
        public string? ErrorMessage { get; set; }
    }

    public class DtoTFASendAccessCodeInModel : DtoBaseInModel
    {
        [StringLength(100)]
        public string? ContactInfoID { get; set; }

        [StringLength(1)]
        public string? ResendFlag { get; set; }
    }

    public class DtoTFAVerifyAccessCodeOutModel
    {
        [Required]
        [StringLength(2000)]
        public string? ErrorMessage { get; set; }

        [StringLength(100)]
        public string? ContactInfoID { get; set; }
    }

    public class DtoTFADeviceVerifyOutModel
    {
        [StringLength(2000)]
        public string? ErrorMessage { get; set; }

        [StringLength(4000)]
        public string? CookieToken { get; set; }
    }
    public class DtoTFAVerifyTrustDeviceInModel : DtoBaseInModel
    {
        [StringLength(4000)]
        public string? CookieTokenValue { get; set; }
    }

    public class DtoTFATrustDeviceInModel : DtoBaseInModel
    {
        [StringLength(100)]
        public string? ContactInfoId { get; set; }
    }
}
