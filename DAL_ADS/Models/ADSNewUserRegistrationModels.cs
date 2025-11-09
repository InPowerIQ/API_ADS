/*--------------------------------------------------------------------------------------------------------------------------
Who                                 When                What
----------------------------------------------------------------------------------------------------------------------------
Vignesh AB                          09-APR-2024         Initial.
Vignesh AB                          27-Jan-2025         For database split ( API_CORP to API_ADS ).
--------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.Helpers;
using System.ComponentModel.DataAnnotations;

namespace DAL_ADS.Models
{
    public class DtoGetNewStudentOutModel
    {
        [IDORStrLength]
        public string? NewUserDetailID { get; set; }

        [StringLength(64)]
        public string? FirstName { get; set; }

        [StringLength(64)]
        public string? Name { get; set; }

        [StringLength(44)]
        public string? BirthDate { get; set; }

        [StringLength(64)]
        public string? SSN { get; set; }
      
        [StringLength(88)]
        public string? EMail { get; set; }

        [StringLength(88)]
        public string? CellPhone { get; set; }

        [StringLength(100)]
        public string? LastActMsg { get; set; }

        [StringLength(64)]
        public string? StudentID { get; set; }

        [StringLength(64)]
        public string? Sports { get; set; }
    }

    public class DtoManageAdsNewUserSendInviteInModel : DtoBaseInModel
    {
        public List<DtoSendInvite>? SendInviteList { get; set; }
        [OrchrStringLength(60)]
        [AntiXssText]
        public string? UrlExpiryDate { get; set; }

        [OrchrStringLength(40)]
        [AntiXssText]
        public string? TimeZone { get; set; }

        [OrchrStringLength(200)]
        public string? SelfRegBaseURL { get; set; }

        [OrchrStringLength(200)]
        public string? RequestingURL { get; set; }
    }
    public class DtoSendInvite
    {
        [IDORStrLength]
        public string? NewUserRegDtlID { get; set; }
        [OrchrStringLength(130)]
        public string? EMail { get; set; }
        [OrchrStringLength(130)]
        public string? CellPhone { get; set; }

    }
    public class DtoGetNewStudentInModel : DtoBaseInModel
    {
        [StringLength(1)]
        public string? ConInfoUpdFlag { get; set; }
    }
}
