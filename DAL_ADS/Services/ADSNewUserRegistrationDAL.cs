/*--------------------------------------------------------------------------------------------------------------------------
Who                                 When                What
----------------------------------------------------------------------------------------------------------------------------
Vignesh AB                          09-APR-2024         Initial.
Vignesh AB                          27-Jan-2025         For database split ( API_CORP to API_ADS ).
--------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.AES_Service;
using DAL_ADS.Extension;
using DAL_ADS.Helpers;
using DAL_ADS.Models;
using DAL_ADS.OracleConnectionServices;
using DAL_ADS.PII_Services;
using Oracle.ManagedDataAccess.Client;
using System.Collections.ObjectModel;
using System.Data;
using System.Xml;
using System.Xml.Serialization;

namespace DAL_ADS.Services
{
    public class ADSNewUserRegistrationDAL
    {
        public Tuple<string, IEnumerable<DtoGetNewStudentOutModel>>? GetNewStudent(DtoGetNewStudentInModel dtoGetNewStudentInModel)
        {
            string encKey = "";
            string pmsg = "";
            ICollection<DtoGetNewStudentOutModel> dtoGetNewStudentOutModel = new Collection<DtoGetNewStudentOutModel>();
            try
            {
                encKey = AESEncrypt.getEncryptKey(dtoGetNewStudentInModel.Token);
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetNewStudentInModel.Token);
                if (encKey != "")
                {
                    using OracleDB oracleDB = new();
                    using AESEncrypt aesEncrypt = new(encKey, dtoGetNewStudentInModel.Token);
                    oracleDB.oraCmd = new OracleCommand(Procedures.GET_NEW_STU_USER_INFO, oracleDB.oraCon);
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetNewStudentInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("P_CON_INFO_UPD_FLAG", OracleDbType.Varchar2).Value = dtoGetNewStudentInModel.ConInfoUpdFlag;
                    oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                    oracleDB.oraAdp.Fill(oracleDB.dt);
                    pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                    if (pmsg == "SUCCESS")
                    {
                        if (oracleDB.dt.Rows.Count > 0)
                        {
                            using PIIEncryption pIIEncryption = new(piiKeys.browserPublicKey, dtoGetNewStudentInModel.Token);
                            dtoGetNewStudentOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                         select new DtoGetNewStudentOutModel()
                                                         {
                                                             NewUserDetailID = dr["new_user_reg_dtl_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["new_user_reg_dtl_id"].ToString()),
                                                             FirstName = dr["first_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["first_name"].ToString()),
                                                             Name = dr["last_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["last_name"].ToString()),
                                                             BirthDate = dr["birth_date"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["birth_date"].ToString()),//Convert.ToDateTime(dr["birth_date"].ToString()),
                                                             EMail = dr["email"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["email"].ToString()),
                                                             CellPhone = dr["cell_phone"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["cell_phone"].ToString()),
                                                             LastActMsg = dr["last_action_msg"] == DBNull.Value ? null : dr["last_action_msg"].ToString(),
                                                             StudentID = dr["student_id"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["student_id"].ToString()),
                                                             Sports = dr["Sports"] == DBNull.Value ? null : dr["Sports"].ToString()
                                                         }).ToList();
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetNewStudentOutModel>>(pmsg, dtoGetNewStudentOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetNewStudentInModel.Token);
                return null;
            }
        }
        public Tuple<string, string>? ManageAdsNewUserSendInvite(DtoManageAdsNewUserSendInviteInModel dtoManageAdsNewUserSendInviteInModel)
        {
            string pmsg = string.Empty;
            string pSendEmailSucCnt = string.Empty;
            string encKey = "";
            try
            {
                using OracleDB oracleDB = new OracleDB();
                encKey = AESEncrypt.getEncryptKey(dtoManageAdsNewUserSendInviteInModel.Token);
                var piiKeys = AESEncrypt.getPIIKeys(dtoManageAdsNewUserSendInviteInModel.Token);
                if (encKey != "")
                {
                    using AESEncrypt aesEncrypt = new(encKey, dtoManageAdsNewUserSendInviteInModel.Token);
                    using (PIIDecryption pIIDecryption = new PIIDecryption(piiKeys.apiPrivateKey, dtoManageAdsNewUserSendInviteInModel.Token))
                    {
                        dtoManageAdsNewUserSendInviteInModel.SendInviteList.ForEach(x =>
                        {
                            x.NewUserRegDtlID = x.NewUserRegDtlID == null ? null : aesEncrypt.ToDec(x.NewUserRegDtlID);
                            x.EMail = x.EMail == null ? null : pIIDecryption.ToPIIDec(x.EMail)?.ToHTMLEncoded();
                            x.CellPhone = x.CellPhone == null ? null : pIIDecryption.ToPIIDec(x.CellPhone)?.ToHTMLEncoded();
                        });
                    }
                    oracleDB.oraCmd = new OracleCommand(Procedures.ADS_NEW_USER_SEND_INVITE, oracleDB.oraCon);
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoManageAdsNewUserSendInviteInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("P_SEND_INVITE_XML", OracleDbType.Clob).Value = ToXML(dtoManageAdsNewUserSendInviteInModel.SendInviteList);
                    oracleDB.oraCmd.Parameters.Add("P_URL_EXPIRY_DATE", OracleDbType.Varchar2).Value = dtoManageAdsNewUserSendInviteInModel.UrlExpiryDate?.ToHTMLEncoded();
                    oracleDB.oraCmd.Parameters.Add("P_TIME_ZONE", OracleDbType.Varchar2).Value = dtoManageAdsNewUserSendInviteInModel.TimeZone?.ToHTMLEncoded();
                    oracleDB.oraCmd.Parameters.Add("P_BASE_URL", OracleDbType.Varchar2).Value = dtoManageAdsNewUserSendInviteInModel.SelfRegBaseURL;
                    oracleDB.oraCmd.Parameters.Add("P_REQUESTING_URL", OracleDbType.Varchar2).Value = dtoManageAdsNewUserSendInviteInModel.RequestingURL;
                    oracleDB.oraCmd.Parameters.Add("P_SENT_MAIL_SUC_CNT", OracleDbType.Varchar2, 20).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraCmd.ExecuteNonQuery();
                    pSendEmailSucCnt = oracleDB.oraCmd.Parameters["P_SENT_MAIL_SUC_CNT"].Value.ToString();
                    pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                }
                return new Tuple<string, string>(pmsg, pSendEmailSucCnt);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageAdsNewUserSendInviteInModel.Token);
                return null;
            }
        }
        private static string ToXML(Object oObject)
        {
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                XmlSerializer xmlSerializer = new XmlSerializer(oObject.GetType());
                using (MemoryStream xmlStream = new MemoryStream())
                {
                    xmlSerializer.Serialize(xmlStream, oObject);
                    xmlStream.Position = 0;
                    xmlDoc.Load(xmlStream);
                    return xmlDoc.InnerXml;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }
        }
    }
}
