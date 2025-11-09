/*---------------------------------------------------------------------------------------------------------------------------
Who                                 When                What 
-----------------------------------------------------------------------------------------------------------------------------
Theo , Vignesh AB                   11-APR-2023         Initial
Vignesh AB                          24-MAY-2024         Made changes for contact info update 
Vignesh AB                          02-AUG-2024         Added UnlockSelfRegLink method
Vignesh AB                          27-Jan-2025         For database split ( API_CORP to API_ADS ).
-----------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.Helpers;
using System.ComponentModel.DataAnnotations;

namespace DAL_ADS.Models
{
    public class DtoADSPortalUsersInModel : DtoBaseInModel
    {
        [StringLength(3)]
        public string? StudentStatus { get; set; }
    }
    public class DtoADSPortalUsersOutModel
    {
        [IDORStrLength]
        public string? PortUserID { get; set; }

        [StringLength(400)]
        public string? Mobile { get; set; }

        [StringLength(400)]
        public string? Email { get; set; }

        [StringLength(100)]
        public string? LastName { get; set; }

        [StringLength(100)]
        public string? FirstName { get; set; }

        [StringLength(4)]
        public string? Suffix { get; set; }

        [StringLength(10)]
        public string? MiddleInitial { get; set; }

        [StringLength(400)]
        public string? StudentID { get; set; }

        [StringLength(88)]
        public string? BirthDate { get; set; }

        [StringLength(100)]
        public string? UserName { get; set; }
        [StringLength(1)]
        public string? ActiveUserFlag { get; set; }

        [StringLength(10)]
        public string? ResetPwd { get; set; }
        [StringLength(10)]
        public string? UnLockUser { get; set; }

        [Range(0, Int16.MaxValue)]
        public Int16? NoOfAttempts { get; set; }

        [Range(0, Int16.MaxValue)]
        public Int16? TfaGridNoOfAttempts { get; set; }

        [StringLength(1)]
        public string? ResetPwdOnLogin { get; set; }

        [StringLength(1)]
        public string? DefaultPasswordFlag { get; set; }

        [IDORStrLength]
        public string? SelfRegInvHdrID { get; set; }

        [StringLength(20)]
        public string? InviteFor { get; set; }

        [StringLength(100)]
        public string? DisplayInviteLink { get { return InviteFor == null ? "" : (Mobile != "" || Email != "") ? InviteFor : ""; } set { } }

        [StringLength(100)]
        public string? Sport { get; set; }

        [StringLength(10)]
        public string? StudentStatus { get; set; }

        [StringLength(1)]
        public string? SelfRegURLLocked { get; set; }

        //[DataType(DataType.DateTime)]
        //public DateTime? HireDate { get; set; }

        //[StringLength(300)]
        //public string? HomeAddress { get; set; }
    }

    public class DtoInsertADSPortalUserInModel : DtoBaseInModel
    {

        //[OrchrStringLength(25)]
        [IDORStrLength]
        [OrchrRequired]
        [AntiXssText]
        public string? TargetPortUserID { get; set; }

        [OrchrStringLength(1)]
        [OrchrRequired]
        [AntiXssText]
        public string? ContactType { get; set; }

        [OrchrStringLength(100)]
        [OrchrRequired]
        [AntiXssText("PIIDec", "60")]
        public string? ContactInfo { get; set; }
    }

    public class DtoDeleteADSPortalUserInModel : DtoBaseInModel
    {
        [IDORStrLength]
        [OrchrRequired]
        [AntiXssText]
        public string? TargetPortUserID { get; set; }

        [OrchrStringLength(1)]
        [OrchrRequired]
        [AntiXssText]
        public string ContactType { get; set; }
    }

    public class DtoUnLockADSPortalUserInModel : DtoBaseInModel
    {
        [IDORStrLength]
        [OrchrRequired]
        [AntiXssText]
        public string? TargetPortUserID { get; set; }
        //public string? P_TARGET_PORT_USER_ID { get; set; }
    }

    public class DtoActivateDeAactiveADSPortalUserInModel : DtoBaseInModel
    {

        [IDORStrLength]
        [OrchrRequired]
        [AntiXssText]
        public string? TargetPortUserID { get; set; }

        [OrchrStringLength(1)]
        [Flag]
        public string? ActiveFlag { get; set; }
    }
    public class DtoSendADSPortalUserInviteInModel : DtoBaseInModel
    {
        [OrchrStringLength(20)]
        [AntiXssText]
        public string? InviteType { get; set; }
        [IDORStrLength]
        [AntiXssText]
        public string? TargetPortUserID { get; set; }

        [OrchrStringLength(100)]
        [AntiXssText]
        public string? UrlExpDateTimeZone { get; set; }

        [StringLength(200)]
        public string? RequestingUrl { get; set; }

        [StringLength(200)]
        public string? SelfRegBaseURL { get; set; }
    }

    public class DtoGetUserExistContactInModel : DtoBaseInModel
    {
        [IDORStrLength]
        [AntiXssText]
        public string? TargetPortUserID { get; set; }

        [OrchrStringLength(1)]
        [AntiXssText]
        public string? ContactType { get; set; }
    }

    public class DtoGetUserExistContactOutModel
    {
        [OrchrStringLength(100)]
        public string? ContactInfo { get; set; }
    }

    public class DtoUnlockSelfRegLinkInModel : DtoBaseInModel
    {
        [IDORStrLength]
        [Required]
        public string? SelfRegInvHdrID { get; set; }
    }
}
