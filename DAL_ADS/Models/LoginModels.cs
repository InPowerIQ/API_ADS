using DAL_ADS.Helpers;
using System.ComponentModel.DataAnnotations;

namespace DAL_ADS.Models
{
    public class DtoLoginInModel
    {
        [StringLength(40)]
        public string? Username { get; set; }

        [StringLength(4000)]
        public string? Password { get; set; }

        [StringLength(1000)]
        public string? BOCoreSSOKey { get; set; }
    }

    public class DtoLoginResponseModel
    {
        [Required]
        [StringLength(2000)]
        public string? Message { get; set; }

        [Required]
        [StringLength(10)]
        public string? PortSessionID { get; set; }

        [Required]
        [StringLength(500)]
        public string? EncryptKey { get; set; }

        [Required]
        [StringLength(1)]
        public string? TFAInfoFound { get; set; }

        [Required]
        [StringLength(1)]
        public string? LoggedInSameBrowser { get; set; }
    }

    public class DtoLoginOutModel
    {
        [Required]
        [StringLength(2000)]
        public string? Message { get; set; }

        [StringLength(4000)]
        public string? Token { get; set; }

        [Required]
        [IDORStrLength]
        public string? PortSessionID { get; set; }

        [Required]
        [StringLength(1)]
        public string? TFAInfoFound { get; set; }
        [Required]
        [StringLength(1)]
        public string? LoggedInSameBrowser { get; set; }
    }

    public class DtoRefreshTokenInModel
    {
        [Required]
        [StringLength(4000)]
        public string? Token { get; set; }

        [Required]
        [IDORStrLength]
        public string? PortSessionID { get; set; }
    }

    public class DtoLogoutInModel
    {
        [Required]
        [IDORStrLength]
        public string? PortSessionID { get; set; }

        [Required]
        [StringLength(4000)]
        public string? Token { get; set; }
    }

    public class DtoBaseInModel
    {
        [Required]
        [IDORStrLength]
        public string? PortSessionID { get; set; }

        [Required]
        [StringLength(4000)]
        public string? Token { get; set; }
    }
    public class DtoKioskLogInModel
    {
        [StringLength(int.MaxValue)]
        public string? BiometricID { get; set; }
        [StringLength(200)]
        public string? GrpID { get; set; }
        [StringLength(200)]
        public string? StudentID { get; set; }
        [StringLength(200)]
        public string? LastName { get; set; }
        [StringLength(200)]
        public string? DOB { get; set; }
        [StringLength(200)]
        public string? ListnerType { get; set; }
    }
    public class DtoKioskLoginOutModel
    {
        [Required]
        [StringLength(2000)]
        public string? Message { get; set; }

        [Required]
        [StringLength(10)]
        public string? PortSessionID { get; set; }

        [Required]
        [StringLength(500)]
        public string? EncryptKey { get; set; }

        [Required]
        [StringLength(24)]
        public string? PtyID { get; set; }
        [Required]
        [StringLength(24)]
        public string? StuID { get; set; }
        [StringLength(24)]
        public string? SportID { get; set; }
        public string? ShowWeight { get; set; }
        public string? PortUserID {  get; set; }

        [Required]
        [StringLength(1)]
        public string? LoggedInSameBrowser { get; set; }
        public string? UserName { get; set; }
        public string? PortAppName { get; set; }
        public string? GroupIsUniv { get; set; }
        public string? GroupServCount { get; set; }
    }
    public class DtoKioskLoginResponse
    {
        [Required]
        [StringLength(2000)]
        public string? Message { get; set; }

        [StringLength(4000)]
        public string? Token { get; set; }
        [Required]
        [StringLength(10)]
        public string? PortSessionID { get; set; }

        [Required]
        [StringLength(500)]
        public string? EncryptKey { get; set; }

        [Required]
        [StringLength(24)]
        public string? PtyID { get; set; }
        [Required]
        [StringLength(24)]
        public string? StuID { get; set; }
        [StringLength(24)]
        public string? SportID { get; set; }
        public string? ShowWeight { get; set; }
        public string? PortUserID { get; set; }

        [Required]
        [StringLength(1)]
        public string? LoggedInSameBrowser { get; set; }
        public string? UserName { get; set; }
        public string? PortAppName { get; set; }
        public string? GroupIsUniv { get; set; }
        public string? GroupServCount { get; set; }
    }
}