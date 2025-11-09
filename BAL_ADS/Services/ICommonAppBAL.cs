/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Dinesh Kumar M                      02-Aug-2023              		    Initial 
MuthuPandi  K                       24-May-2024                         Add New method common Report calling(GETREPORTVALUE)
MuthuPandi  K                       10-Sep-2024                         Added stu_id, sport_id FOR SESSION_RECORD_REC_TYPE
Manoj Britto A                      18-Sep-2024                         Added New method GetAddStudDatalysFlag for Add Student
Manoj Britto A                      27-Mar-2025                         Added RefreshDashWidItem for Dashboard
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.Models;

namespace BAL_ADS.Services
{
    public interface ICommonAppBAL
    {
        Tuple<string, IEnumerable<DtoGetGroupsOutModel>> GetGroups(DtoBaseInModel dtoGetDashboardIntModel);
        string GetGroupLogo(DtoBaseInModel dtoBaseInModel);
        string SetGroup(DtoSetGroupInModel dtoSetGroupInModel);
        Tuple<string, string> GetSessionValue(DtoGetSessionValueInModel dtoGetSessionValueInModel);
        Tuple<string, string> GetSessionValueForEncrypt(DtoGetSessionValueInModel dtoGetSessionValueInModel);
        string SetSessionValue(DtoSetSessionValueInModel dtoSetSessionValueInModel);
        string SetSessionValueForDecrypt(DtoSetSessionValueInModel dtoSetSessionValueInModel);
        Tuple<string, IEnumerable<DtoGetSportsOutModel>> GetSports(DtoBaseInModel dtoBaseInModel);
        Tuple<string, IEnumerable<DtoGetStuClassOutModel>> GetStuClass(DtoGetStuClassInModel dtoGetStuClassInModel);
        string SetSessionValueList(DtoSetSessionValueListInModel dtoSetSessionValueInModel);
        string SetSessionValueForList(DtoSetSessionValueForListInModel dtoSetSessionValueForListInModel);
        string InsICD10Date(DtoBaseInModel dtoBaseInModel);
        Tuple<string, IEnumerable<DtoGetSportPositionsOutModel>> GetSportPositions(DtoGetSportPositionsInModel dtoGetSportPositionsInModel);
        Tuple<string, IEnumerable<DtoGetStatesOutModel>> Getstates(DtoBaseInModel dtoBaseInModel);
        string SetExcludeSessionRecordForList(DtoExcludeParamInModel dtoExcludeParamInModel);
        Tuple<string, IEnumerable<DtoGetBillErrorOutModel>> GetBillErrorDetails(DtoGetBillErrorInModel dtoGetBillErrorInModel);
        Tuple<string, DtoGetBillOptionEditFlagOutModel> GetBillOptionEditFlag(DtoBaseInModel dtoBaseInModel);
        Tuple<string, IEnumerable<DtoGetAlertsOutModel>> GetAlerts(DtoGetAlertsInModel dtoGetAlertsInModel);
        #region Get Provider Start 
        Tuple<string, IEnumerable<DtoGetSupProviderOutModel>> GetInjProvider(DtoBaseInModel dtoBaseInModel);
        #endregion
        #region Get Injury Body Area Start 
        Tuple<string, IEnumerable<DtoGetInjBodyAreaOutModel>> GetInjBodyArea(DtoBaseInModel dtoBaseInModel);
        #endregion
        #region Get Play Status Start 
        Tuple<string, IEnumerable<DtoGetPlayStatusOutModel>> GetPlayStatus(DtoBaseInModel dtoBaseInModel);
        #endregion
        #region Get Athletic trainer start
        Tuple<string, IEnumerable<DtoGetInjuryTrainerOutModel>> GetAthleticTrainer(DtoGetInjuryTrainerInModel dtoGetAthleticTrainerInModel);
        #endregion
        #region Get Drs Order start
        Tuple<string, IEnumerable<DtoGetDrOrderOutModel>> GetDrOrder(DtoGetDrOrderInModel dtoGetDrOrderInModel);
        #endregion
        #region Get Inj Body Part start
        Tuple<string, IEnumerable<DtoGetInjBodyPartOutModel>> GetInjBodyPart(DtoGetInjBodyPartInModel dtoGetInjBodyPartInModel);
        #endregion
        #region Get Init Evaluation start
        Tuple<string, IEnumerable<DtoGetInitEvaluationOutModel>> GetInitEvaluation(DtoGetInitEvaluationInModel dtoGetInitEvaluationInModel);
        #endregion
        #region Get Injuries start
        Tuple<string, IEnumerable<DtoGetInjuiesOutModel>> GetInjuries(DtoGetInjuriesInModel dtoGetInjuriesInModel);
        #endregion
        #region Get Injury Site Start
        Tuple<string, IEnumerable<DtoGetInjurySitesOutModel>> GetInjSites(DtoGetInjurySitesInModel dtoGetInjurySitesInModel);
        #endregion
        #region Get Injury Severity Start
        Tuple<string, IEnumerable<DtoGetSeverityOutModel>> GetInjSeverity(DtoBaseInModel dtoBaseInModel);
        #endregion
        #region Get Injury Doctors Start
        Tuple<string, IEnumerable<DtoGetInjDoctorsOutModel>> GetInjDoctors(DtoGetInjDoctorsInModel dtoGetInjDoctorsInModel);
        #endregion
        #region TimeZones
        public Tuple<string, IEnumerable<DtoGetTimeZonesOutModel>> GetTimeZones(DtoBaseInModel dtoBaseInModel);
        #endregion
        #region GetBodyParts Start
        Tuple<string, IEnumerable<DtoGetBodyPartsOutModel>> GetBodyParts(DtoBaseInModel dtoBaseInModel);
        #endregion GetBodyParts End

        #region GetInjury Start
        Tuple<string, IEnumerable<DtoGetInjuryOutModel>> GetInjury(DtoBaseInModel dtoBaseInModel);
        #endregion GetInjury End
        public Tuple<string, IEnumerable<DtoGetLocationsOutModel>> GetLocations(DtoBaseInModel dtoBaseInModel);

        string GetAddStudDatalysFlag(DtoBaseInModel dtoBaseInModel);

        Tuple<string, IEnumerable<DtoGetRefreshDashWidItemOutModels>> GetRefreshDashWidItem(DtoBaseInModel dtoBaseInModel);
        Tuple<string, IEnumerable<DtoGetApplicationsOutModel>> GetApplications(DtoBaseInModel dtoBaseInModel);
        string SetApplication(DtoSetApplicationInModel dtoSetApplicationInModel);
    }
}
