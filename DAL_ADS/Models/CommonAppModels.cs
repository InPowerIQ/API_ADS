/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Dinesh Kumar M                      02-Aug-2023              		    Initial 
MuthuPandi  K                       24-May-2024                         Add New method common Report calling(GETREPORTVALUE)
MuthuPandi  K                       10-Sep-2024                         Added stu_id, sport_id FOR SESSION_RECORD_REC_TYPE
Manoj Britto A                      27-Mar-2025                         Added RefreshDashWidItem for Dashboard
Prema Latha S                       02-Apr-2025                         Made changes in Manage Mass Injuries Models
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.Helpers;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DAL_ADS.Models
{
    public class DtoCanUserAccessMenuInModel : DtoBaseInModel
    {
        [StringLength(60)]
        public string? ActionName { get; set; }
        [Required]
        [StringLength(10)]
        public string? ApplicationName { get; set; }
        [Required]
        [StringLength(60)]
        public string? ControllerName { get; set; }
    }
    public class DtoGetGroupsOutModel
    {
        [StringLength(40)]
        public string? Name { get; set; }

        [StringLength(10)]
        public string? GrpNum { get; set; }

        [IDORStrLength]
        [Description("ENC")]
        public string? GrpID { get; set; }

    }
    public class DtoSetGroupInModel : DtoBaseInModel
    {
        [Required]
        [IDORStrLength]
        public string? GrpID { get; set; }
    }
    public class DtoGetSessionValueInModel : DtoBaseInModel
    {
        [Required]
        [StringLength(60)]
        public string? SessionName { get; set; }
    }
    public class DtoSetSessionValueInModel : DtoBaseInModel
    {
        [Required]
        [StringLength(60)]
        public string? SessionName { get; set; }
        [Required]
        [StringLength(500)]
        public string? SessionValue { get; set; }
    }

    public class DtoSetSessionValueListInModel : DtoBaseInModel
    {
        public List<DtoSetSessionValuesInModel>? dtoSetSessionValueInModel { get; set; }

    }
    public class DtoSetSessionValuesInModel
    {
        [Required]
        [StringLength(60)]
        public string? SessionName { get; set; }
        [StringLength(500)]
        public string? SessionValue { get; set; }
    }

    public class DtoSetSessionValueForListInModel : DtoBaseInModel
    {
        public List<DtoSetSessionValuesListInModel>? dtoSetSessionValuesListInModel { get; set; }

    }

    public class DtoSetSessionValuesListInModel
    {
        [Required]
        [StringLength(60)]
        public string? SessionName { get; set; }
        [StringLength(500)]
        public string? SessionValue { get; set; }
        [Required]
        [StringLength(1)]
        public string? Decrypt { get; set; }
    }

    public class DtoGetSportsOutModel
    {
        [IDORStrLength]
        public string? SportID { get; set; }

        [StringLength(60)]
        public string? SportDsc { get; set; }

        [StringLength(50)]
        public string? CssClass { get; set; }
    }
    public class DtoGetSportPositionsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? SportID { get; set; }
    }
    public class DtoGetSportPositionsOutModel
    {
        [IDORStrLength]
        public string? SportPosID { get; set; }

        [StringLength(60)]
        public string? SportDesc { get; set; }

        [IDORStrLength]
        public string? SportID { get; set; }
    }

    public class DtoGetStatesOutModel
    {
        
        [IDORStrLength]
        public string? PayrollStateID { get; set; }

        [StringLength(40)]
        public string? StateName { get; set; }

        [StringLength(2)]
        public string? StateCode { get; set; }

    }
    public class DtoGetStuClassInModel : DtoBaseInModel
    {
        [StringLength(20)]
        public string? ClassType { get; set; }
    }
    public class DtoGetStuClassOutModel
    {
        [IDORStrLength]
        public string? StuClassID { get; set; }

        [StringLength(60)]
        public string? ClassDsc { get; set; }
    }

    public class DtoExcludeParamInModel : DtoBaseInModel
    {
        [StringLength(500)]
        public string? Contact_Info { get; set; }

        public List<DtoExcludeParamModel>? dtoExcludeParamModel { get; set; }

    }

    public class DtoRunBOReportsOutModel
    {
        [Required]
        [StringLength(4000)]
        public string? ErrMsg { get; set; }
        [Required]
        [StringLength(75)]
        public string? FileName { get; set; }
        [Required]
        public byte[]? OutFile { get; set; }
    }

    public class DtoExcludeParamModel
    {
        [IDORStrLength]
        public string? GroupInsuredID { get; set; }
        [IDORStrLength]
        public string? PartyID { get; set; }
        [IDORStrLength]
        public string? PortUserID { get; set; }
        [IDORStrLength]
        public string? SelfRegOnBoardID { get; set; }
        [IDORStrLength]
        public string? AttachmentTypeID { get; set; }
        [IDORStrLength]
        public string? CustomFormID { get; set; }

        [IDORStrLength]
        public string? StuID { get; set; }

        [IDORStrLength]
        public string? SportID { get; set; }

    }

    [OracleCustomTypeMapping("ecs.SESSION_RECORD_TAB_TYPE")]
    public class DtoGetExcludeParamRecInModelLst : IOracleCustomType, INullable, IOracleCustomTypeFactory, IOracleArrayTypeFactory
    {
        [OracleArrayMapping()]
        public DtoGetExcludeParamRecINModel[] objExcludeParam;
        private bool ObjectIsNull;
        public void FromCustomObject(OracleConnection con, object udt)
        {
            OracleUdt.SetValue(con, udt, 0, objExcludeParam);
        }
        public void ToCustomObject(OracleConnection con, object udt)
        {
            objExcludeParam = (DtoGetExcludeParamRecINModel[])OracleUdt.GetValue(con, udt, 0);
        }
        IOracleCustomType IOracleCustomTypeFactory.CreateObject()
        {
            return new DtoGetExcludeParamRecInModelLst();
        }
        Array IOracleArrayTypeFactory.CreateArray(int numElems)
        {
            return new DtoGetExcludeParamRecInModelLst[numElems];
        }
        Array IOracleArrayTypeFactory.CreateStatusArray(int numElems)
        {
            return null;
        }
        public bool IsNull
        {
            get { return ObjectIsNull; }
        }
        public static DtoGetExcludeParamRecInModelLst Null
        {
            get
            {
                DtoGetExcludeParamRecInModelLst obj = new DtoGetExcludeParamRecInModelLst();
                obj.ObjectIsNull = true;
                return obj;
            }
        }


    }

    [OracleCustomTypeMapping("ecs.SESSION_RECORD_REC_TYPE")]
    public class DtoGetExcludeParamRecINModel : IOracleCustomType, IOracleCustomTypeFactory, INullable
    {
        private bool _isNull;


        [OracleObjectMapping("GRP_INS_ID")]
        public long GroupInsuredID { get; set; }
        [OracleObjectMapping("PTY_ID")]
        public long PartyID { get; set; }
        [OracleObjectMapping("PORT_USER_ID")]
        public long PortUserID { get; set; }
        [OracleObjectMapping("SELF_REG_ONB_ID")]
        public long SelfRegOnBoardID { get; set; }
        [OracleObjectMapping("ATT_TYP_ID")]
        public long AttachmentTypeID { get; set; }
        [OracleObjectMapping("CUST_FORM_ID")]
        public long CustomFormID { get; set; }

        [OracleObjectMapping("STU_ID")]
        public long StudentID { get; set; }

        [OracleObjectMapping("SPORT_ID")]
        public long SportID { get; set; }

        public void FromCustomObject(Oracle.ManagedDataAccess.Client.OracleConnection con, object udt)
        {

            OracleUdt.SetValue(con, udt, "GRP_INS_ID", GroupInsuredID);
            OracleUdt.SetValue(con, udt, "PTY_ID", PartyID);
            OracleUdt.SetValue(con, udt, "PORT_USER_ID", PortUserID);
            OracleUdt.SetValue(con, udt, "SELF_REG_ONB_ID", SelfRegOnBoardID);
            OracleUdt.SetValue(con, udt, "ATT_TYP_ID", AttachmentTypeID);
            OracleUdt.SetValue(con, udt, "CUST_FORM_ID", CustomFormID);
            OracleUdt.SetValue(con, udt, "STU_ID", StudentID);
            OracleUdt.SetValue(con, udt, "SPORT_ID", SportID);
        }
        public void ToCustomObject(Oracle.ManagedDataAccess.Client.OracleConnection con, object udt)
        {
            GroupInsuredID = (int)OracleUdt.GetValue(con, udt, "GRP_INS_ID");
            PartyID = (int)OracleUdt.GetValue(con, udt, "PTY_ID");
            PortUserID = (int)OracleUdt.GetValue(con, udt, "PORT_USER_ID");
            SelfRegOnBoardID = (int)OracleUdt.GetValue(con, udt, "SELF_REG_ONB_ID");
            AttachmentTypeID = (int)OracleUdt.GetValue(con, udt, "ATT_TYP_ID");
            CustomFormID = (int)OracleUdt.GetValue(con, udt, "CUST_FORM_ID");
            StudentID = (int)OracleUdt.GetValue(con, udt, "STU_ID");
            SportID = (int)OracleUdt.GetValue(con, udt, "SPORT_ID");

        }
        public bool IsNull
        {
            get { return this._isNull; }
        }
        IOracleCustomType IOracleCustomTypeFactory.CreateObject()
        {
            return new DtoGetExcludeParamRecINModel();
        }
    }

    #region GetBillErrorDetails
    public class DtoGetBillErrorInModel : DtoBaseInModel
    {
        [StringLength(25)]
        public string? AmdClmHdrID { get; set; }
    }

    public class DtoGetBillErrorOutModel
    {
        [StringLength(60)]
        public string? BillErrorDesc { get; set; }

        [StringLength(4000)]
        public string? ClientResolution { get; set; }

        [StringLength(4000)]
        public string? ErrorText { get; set; }
    }
    #endregion GetBillErrorDetails

    #region GetBillOptionEditFlag

    public class DtoGetBillOptionEditFlagOutModel
    {
        [StringLength(1)]
        public string? CounEdtBillPayOptFlag { get; set; }

        [StringLength(1)]
        public string? PmEdtBillPayOptFlag { get; set; }

        [StringLength(1)]
        public string? AdsEdtBillPayOptFlag { get; set; }

        [StringLength(1)]
        public string? BillThroughAmdflag { get; set; }

        [StringLength(60)]
        public string? GetInternalUser { get; set; }
    }
    #endregion GetBillOptionEditFlag
    #region GetAlerts

    public class DtoGetAlertsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? StuID { get; set; }
    }
    public class DtoGetAlertsOutModel
    {
        [IDORStrLength]
        public string? AllergyID { get; set; }

        [StringLength(60)]
        public string? AllergyType { get; set; }

        [IDORStrLength]
        public string? StuAllergyID { get; set; }

        [StringLength(80)]
        public string? StuAllergyDesc { get; set; }

        [StringLength(4000)]
        public string? AllergyComment { get; set; }
        [StringLength(20)]
        public string? ApplicationName { get; set; }
        [StringLength(85)]
        public string? StudentName { get; set; }
    }
    #endregion GetAlerts
    #region Get Provider Start 
    public class DtoGetSupProviderOutModel
    {
        [IDORStrLength]
        public string? BillingPmResID { get; set; }

        [StringLength(103)]
        public string? ProviderName { get; set; }

    }
    #endregion
    #region Get Injury Body Area Start 
    public class DtoGetInjBodyAreaOutModel
    {
        [StringLength(60)]
        public string? BodyAreaDesc { get; set; }

        [IDORStrLength]
        public string? BodyAreaID { get; set; }
    }
    #endregion
    #region Get Play Status Start
    public class DtoGetPlayStatusOutModel
    {
        [IDORStrLength]
        public string? PlayStatID { get; set; }

        [StringLength(60)]
        public string? PlayStatDesc { get; set; }
    }
    #endregion
    #region Get Athletic trainer start
    public class DtoGetInjuryTrainerInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? SportID { get; set; }
    }
    public class DtoGetInjuryTrainerOutModel
    {
        [IDORStrLength]
        public string? AthTrainerID { get; set; }

        [StringLength(82)]
        public string? AthTrnDesc { get; set; }

    }
    #endregion
    #region Get Dr Order start
    public class DtoGetDrOrderInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? BodyPartID { get; set; }
        [IDORStrLength]
        public string? BodyAreaID { get; set; }
    }
    public class DtoGetDrOrderOutModel
    {
        [StringLength(60)]
        public string? ShortDesc { get; set; }

        [IDORStrLength]
        public string? DocOrderTempID { get; set; }
    }
    #endregion
    #region Get Inj Body Part start
    public class DtoGetInjBodyPartInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? BodyAreaID { get; set; }
    }
    public class DtoGetInjBodyPartOutModel
    {
        [StringLength(60)]
        public string? BodyPartDesc { get; set; }

        [IDORStrLength]
        public string? BodyPartID { get; set; }
    }
    #endregion
    #region Get Init Evaluation start
    public class DtoGetInitEvaluationInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? InjIncID { get; set; }
    }

    public class DtoGetInitEvaluationOutModel
    {
        [IDORStrLength]
        public string? AthTrainInitEvalID { get; set; }

        [StringLength(20)]
        public string? InitEvalCode { get; set; }

        [StringLength(60)]
        public string? InitEvalDesc { get; set; }

        [StringLength(1)]
        public string? DisplayFlag { get; set; }

        [Range(0, float.MaxValue)]
        public decimal? DisplaySeq { get; set; }
    }
    #endregion
    #region Get Injuries start
    public class DtoGetInjuriesInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? BodyPartID { get; set; }
    }
    public class DtoGetInjuiesOutModel
    {
        [IDORStrLength]
        public string? InjID { get; set; }

        [StringLength(60)]
        public string? InjDesc { get; set; }
    }
    #endregion
    #region Get Injuries Sites start
    public class DtoGetInjurySitesInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? InjID { get; set; }

    }
    public class DtoGetInjurySitesOutModel
    {
        [IDORStrLength]
        public string? InjSiteID { get; set; }

        [StringLength(60)]
        public string? InjSiteDesc { get; set; }

        [StringLength(20)]
        public string? IcdCode { get; set; }

        [StringLength(30)]
        public string? BaseIcd10Code { get; set; }
    }
    #endregion
    #region Get Injury Severity Start
    public class DtoGetSeverityOutModel
    {
        [StringLength(60)]
        public string? SeverityDesc { get; set; }

        [IDORStrLength]
        public string? InjSeverityID { get; set; }
    }
    #endregion
    #region Get Injury Doctors Start
    public class DtoGetInjDoctorsInModel : DtoBaseInModel
    {
        [IDORStrLength]
        public string? InjIncID { get; set; }
    }
    public class DtoGetInjDoctorsOutModel
    {
        [StringLength(82)]
        public string? AthDoctorDesc { get; set; }

        [IDORStrLength]
        public string? AthDoctorID { get; set; }

        [StringLength(1)]
        public string? DisplayFlag { get; set; }
    }
    #endregion

    #region TimeZones
    public class DtoGetTimeZonesOutModel
    {
        [IDORStrLength]
        public string ZoneID { get; set; }

        [StringLength(10)]
        public string? ZoneCode { get; set; }

        [StringLength(60)]
        public string? ZoneDesc { get; set; }
    }
    #endregion
    #region GetBodyParts Start
    public class DtoGetBodyPartsOutModel
    {
        [IDORStrLength]
        public string? BodyPartID { get; set; }

        [StringLength(10)]
        public string? BodyPartDesc { get; set; }

    }
    #endregion GetBodyParts End

    #region GetInjury Start
    public class DtoGetInjuryOutModel
    {
        [IDORStrLength]
        public string? InjID { get; set; }

        [StringLength(10)]
        public string? InjuryDescription { get; set; }

    }
    #endregion GetInjury End

    #region Location
    public class DtoGetLocationsOutModel
    {
        [StringLength(40)]
        public string? LocationName { get; set; }
    }
    #endregion
    public class DtoGetRefreshDashWidItemOutModels
    {
        [StringLength(40)]
        public string? WidItemCode { get; set; }
    }

    #region GetApplications
    public class DtoGetApplicationsOutModel
    {
        [StringLength(20)]
        public string? AppName { get; set; }

        [StringLength(20)]
        public string? AppDesc { get; set; }

        [IDORStrLength]
        public string? AppID { get; set; }
    }
    #endregion

    #region SetApplication
    public class DtoSetApplicationInModel : DtoBaseInModel
    {
        [Required]
        [IDORStrLength]
        public string? AppID { get; set; }
    }
    #endregion

}