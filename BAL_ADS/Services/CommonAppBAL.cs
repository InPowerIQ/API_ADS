/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Dinesh Kumar M                      02-Aug-2023              		    Initial 
MuthuPandi  K                       24-May-2024                         Add New method common Report calling(GETREPORTVALUE)
MuthuPandi  K                       10-Sep-2024                         Added stu_id, sport_id FOR SESSION_RECORD_REC_TYPE
Manoj Britto A                      18-Sep-2024                         Added New method GetAddStudDatalysFlag for Add Student
Manoj Britto A                      27-Mar-2025                         Added RefreshDashWidItem for Dashboard
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.Helpers;
using DAL_ADS.Models;
using DAL_ADS.OracleConnectionServices;
using DAL_ADS.Services;
using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace BAL_ADS.Services
{
    public class CommonAppBAL : ICommonAppBAL
    {
        private CommonAppDAL _commonAppDAL;

        public CommonAppBAL()
        {
            _commonAppDAL = new CommonAppDAL();
        }

        public Tuple<string, IEnumerable<DtoGetGroupsOutModel>> GetGroups(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetGroups(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public string GetGroupLogo(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetGroupLogo(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public string SetGroup(DtoSetGroupInModel dtoSetGroupInModel)
        {
            try
            {
                return _commonAppDAL.SetGroup(dtoSetGroupInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetGroupInModel.Token);
                return null;
            }
        }

        public Tuple<string, string> GetSessionValue(DtoGetSessionValueInModel dtoGetSessionValueInModel)
        {
            try
            {
                return _commonAppDAL.GetSessionValue(dtoGetSessionValueInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSessionValueInModel.Token);
                return null;
            }
        }

        public Tuple<string, string> GetSessionValueForEncrypt(DtoGetSessionValueInModel dtoGetSessionValueInModel)
        {
            try
            {
                return _commonAppDAL.GetSessionValueForEncrypt(dtoGetSessionValueInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSessionValueInModel.Token);
                return null;
            }
        }

        public string SetSessionValue(DtoSetSessionValueInModel dtoSetSessionValueInModel)
        {
            try
            {
                return _commonAppDAL.SetSessionValue(dtoSetSessionValueInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return null;
            }
        }

        public string SetSessionValueForDecrypt(DtoSetSessionValueInModel dtoSetSessionValueInModel)
        {
            try
            {
                return _commonAppDAL.SetSessionValueForDecrypt(dtoSetSessionValueInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return null;
            }
        }

        public string SetSessionValueList(DtoSetSessionValueListInModel dtoSetSessionValueInModel)
        {
            try
            {
                return _commonAppDAL.SetSessionValueList(dtoSetSessionValueInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return null;
            }
        }

        public string SetSessionValueForList(DtoSetSessionValueForListInModel dtoSetSessionValueForListInModel)
        {
            try
            {
                return _commonAppDAL.SetSessionValueForList(dtoSetSessionValueForListInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueForListInModel.Token);
                return null;
            }
        }

        public Tuple<string, IEnumerable<DtoGetSportsOutModel>> GetSports(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetSports(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public Tuple<string, IEnumerable<DtoGetStuClassOutModel>> GetStuClass(DtoGetStuClassInModel dtoGetStuClassInModel)
        {
            try
            {
                return _commonAppDAL.GetStuClass(dtoGetStuClassInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStuClassInModel.Token);
                return null;
            }
        }
        public string InsICD10Date(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.InsICD10Date(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        public Tuple<string, IEnumerable<DtoGetSportPositionsOutModel>> GetSportPositions(DtoGetSportPositionsInModel dtoGetSportPositionsInModel)
        {
            try
            {
                return _commonAppDAL.GetSportPositions(dtoGetSportPositionsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSportPositionsInModel.Token);
                return null;
            }
        }

        #region states
        public Tuple<string, IEnumerable<DtoGetStatesOutModel>> Getstates(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.Getstates(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        public string SetExcludeSessionRecordForList(DtoExcludeParamInModel dtoExcludeParamInModel)
        {
            try
            {
                return _commonAppDAL.SetExcludeSessionRecordForList(dtoExcludeParamInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoExcludeParamInModel.Token);
                return null;
            }
        }

        #region GetBillErrorDetails
        public Tuple<string, IEnumerable<DtoGetBillErrorOutModel>> GetBillErrorDetails(DtoGetBillErrorInModel dtoGetBillErrorInModel)
        {
            try
            {
                return _commonAppDAL.GetBillErrorDetails(dtoGetBillErrorInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetBillErrorInModel.Token);
                return null;
            }
        }
        #endregion GetBillErrorDetails

        #region GetBillOptionEditFlag
        public Tuple<string, DtoGetBillOptionEditFlagOutModel> GetBillOptionEditFlag(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetBillOptionEditFlag(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion GetBillOptionEditFlag

        #region GetAlerts
        public Tuple<string, IEnumerable<DtoGetAlertsOutModel>> GetAlerts(DtoGetAlertsInModel dtoGetAlertsInModel)
        {
            try
            {
                return _commonAppDAL.GetAlerts(dtoGetAlertsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAlertsInModel.Token);
                return null;
            }
        }
        #endregion GetAlerts

        #region Get Injury Provider Start        
        public Tuple<string, IEnumerable<DtoGetSupProviderOutModel>> GetInjProvider(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetInjProvider(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Injury Body Area Start        
        public Tuple<string, IEnumerable<DtoGetInjBodyAreaOutModel>> GetInjBodyArea(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetInjBodyArea(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Play Status Start       
        public Tuple<string, IEnumerable<DtoGetPlayStatusOutModel>> GetPlayStatus(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetPlayStatus(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Athletic trainer start        
        public Tuple<string, IEnumerable<DtoGetInjuryTrainerOutModel>> GetAthleticTrainer(DtoGetInjuryTrainerInModel dtoGetAthleticTrainerInModel)
        {
            try
            {
                return _commonAppDAL.GetAthleticTrainer(dtoGetAthleticTrainerInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAthleticTrainerInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Drs Order start        
        public Tuple<string, IEnumerable<DtoGetDrOrderOutModel>> GetDrOrder(DtoGetDrOrderInModel dtoGetDrOrderInModel)
        {
            try
            {
                return _commonAppDAL.GetDrOrder(dtoGetDrOrderInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetDrOrderInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Inj Body Part start        
        public Tuple<string, IEnumerable<DtoGetInjBodyPartOutModel>> GetInjBodyPart(DtoGetInjBodyPartInModel dtoGetInjBodyPartInModel)
        {
            try
            {
                return _commonAppDAL.GetInjBodyPart(dtoGetInjBodyPartInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInjBodyPartInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Initial Evaluation start        
        public Tuple<string, IEnumerable<DtoGetInitEvaluationOutModel>> GetInitEvaluation(DtoGetInitEvaluationInModel dtoGetInitEvaluationInModel)
        {
            try
            {
                return _commonAppDAL.GetInitEvaluation(dtoGetInitEvaluationInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInitEvaluationInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Injuries start       
        public Tuple<string, IEnumerable<DtoGetInjuiesOutModel>> GetInjuries(DtoGetInjuriesInModel dtoGetInjuriesInModel)
        {
            try
            {
                return _commonAppDAL.GetInjuries(dtoGetInjuriesInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInjuriesInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Injury Sites Start      
        public Tuple<string, IEnumerable<DtoGetInjurySitesOutModel>> GetInjSites(DtoGetInjurySitesInModel dtoGetInjurySitesInModel)
        {
            try
            {
                return _commonAppDAL.GetInjSites(dtoGetInjurySitesInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInjurySitesInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Injury Severity Start        
        public Tuple<string, IEnumerable<DtoGetSeverityOutModel>> GetInjSeverity(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetInjSeverity(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Injury Doctors Start        
        public Tuple<string, IEnumerable<DtoGetInjDoctorsOutModel>> GetInjDoctors(DtoGetInjDoctorsInModel dtoGetInjDoctorsInModel)
        {
            try
            {
                return _commonAppDAL.GetInjDoctors(dtoGetInjDoctorsInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInjDoctorsInModel.Token);
                return null;
            }
        }
        #endregion

        #region timzones
        public Tuple<string, IEnumerable<DtoGetTimeZonesOutModel>> GetTimeZones(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetTimeZones(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion


        #region GetBodyParts Start
        public Tuple<string, IEnumerable<DtoGetBodyPartsOutModel>> GetBodyParts(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetBodyParts(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion GetBodyParts End

        #region GetInjury Start
        public Tuple<string, IEnumerable<DtoGetInjuryOutModel>> GetInjury(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetInjury(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion GetInjury End

        #region Location
        public Tuple<string, IEnumerable<DtoGetLocationsOutModel>> GetLocations(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetLocations(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region DatalysFlag
        public string GetAddStudDatalysFlag(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetAddStudDatalysFlag(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        public Tuple<string, IEnumerable<DtoGetRefreshDashWidItemOutModels>> GetRefreshDashWidItem(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                ICollection<DtoGetRefreshDashWidItemOutModels> dtoGetRefreshDashWidItemOutModels = new List<DtoGetRefreshDashWidItemOutModels>();
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.GET_CORE_REF_DASH_WID_ITEMS, oracleDB.oraCon);
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                    oracleDB.oraAdp.Fill(oracleDB.dt);
                    message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                    if (message == "SUCCESS")
                    {
                        if (oracleDB.dt.Rows.Count > 0)
                        {
                            dtoGetRefreshDashWidItemOutModels = (from DataRow dr in oracleDB.dt.Rows
                                                                 select new DtoGetRefreshDashWidItemOutModels()
                                                                 {
                                                                     WidItemCode = dr["wid_item_code"] == DBNull.Value ? null : dr["wid_item_code"].ToString(),
                                                                 }).ToList();
                        }
                    }
                }

                return new Tuple<string, IEnumerable<DtoGetRefreshDashWidItemOutModels>>(message, dtoGetRefreshDashWidItemOutModels);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #region GetApplications
        public Tuple<string, IEnumerable<DtoGetApplicationsOutModel>> GetApplications(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _commonAppDAL.GetApplications(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region SetApplication
        public string SetApplication(DtoSetApplicationInModel dtoSetApplicationInModel)
        {
            try
            {
                return _commonAppDAL.SetApplication(dtoSetApplicationInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetApplicationInModel.Token);
                return null;
            }
        }
        #endregion
    }
}
