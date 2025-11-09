/*---------------------------------------------------------------------------------------------------------------------------
Who                                     When                What 
-----------------------------------------------------------------------------------------------------------------------------
Theo , Vignesh AB                       11-APR-2023         Initial
Vignesh AB                              24-MAY-2024         Made changes for contact info update  
Vignesh AB                              02-AUG-2024         Added UnlockSelfRegLink method
Vignesh AB                              27-Jan-2025         For database split ( API_CORP to API_ADS ).
-----------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.AES_Service;
using DAL_ADS.Helpers;
using DAL_ADS.Models;
using DAL_ADS.OracleConnectionServices;
using DAL_ADS.PII_Services;
using Oracle.ManagedDataAccess.Client;
using System.Collections.ObjectModel;
using System.Data;

namespace DAL_ADS.Services
{
    public class ADSPortalUsersDAL
    {
        public Tuple<string, IEnumerable<DtoADSPortalUsersOutModel>> GetADSPortalUsers(DtoADSPortalUsersInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                string message = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoBaseInModel.Token);
                ICollection<DtoADSPortalUsersOutModel> GetPortalUsers = new Collection<DtoADSPortalUsersOutModel>();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoBaseInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.GET_ADS_PORTAL_USER, oracleDB.oraCon);
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_ACTIVE_FLAG", OracleDbType.Varchar2).Value = dtoBaseInModel.StudentStatus.ToString();
                                oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.CommandTimeout = 0;
                                oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                                oracleDB.oraAdp.Fill(oracleDB.dt);
                                message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                                if (message == "SUCCESS")
                                {
                                    if (oracleDB.dt.Rows.Count > 0)
                                    {
                                        GetPortalUsers = (from DataRow dr in oracleDB.dt.Rows
                                                          select new DtoADSPortalUsersOutModel()
                                                          {
                                                              PortUserID = dr["port_user_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["port_user_id"].ToString()),
                                                              Mobile = dr["Mobile"] == DBNull.Value ? "" : pIIEncryption.ToPIIEnc(dr["Mobile"].ToString().TrimEnd()),
                                                              Email = dr["Email"] == DBNull.Value ? "" : pIIEncryption.ToPIIEnc(dr["Email"].ToString().TrimEnd()),
                                                              LastName = dr["Last_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["Last_name"].ToString()),
                                                              FirstName = dr["first_name"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["first_name"].ToString()),
                                                              Suffix = dr["suffix"].ToString(),
                                                              MiddleInitial = dr["middle_initial"].ToString(),
                                                              BirthDate = dr["birth_date"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["birth_date"].ToString()),
                                                              UserName = dr["username"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["username"].ToString()),
                                                              StudentID = dr["student_id"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["student_id"].ToString()),
                                                              Sport = dr["sport"] == DBNull.Value ? null : dr["sport"].ToString(),
                                                              UnLockUser = dr["Unlock_user"].ToString(),
                                                              ActiveUserFlag = dr["active_user_flag"].ToString(),
                                                              ResetPwd = dr["reset_pwd"].ToString(),
                                                              NoOfAttempts = dr["No_of_attempts"] == DBNull.Value ? null : dr["No_of_attempts"] as Int16?,
                                                              TfaGridNoOfAttempts = dr["Tfa_grid_no_of_attempts"] == DBNull.Value ? null : dr["Tfa_grid_no_of_attempts"] as Int16?,
                                                              ResetPwdOnLogin = dr["Reset_pwd_on_login"].ToString(),
                                                              DefaultPasswordFlag = dr["Default_password_flag"].ToString(),
                                                              InviteFor = dr["Invite_For"].ToString(),
                                                              StudentStatus = (dr["student_status"].ToString() == "Y" ? "Active" : "Termed"),
                                                              //SelfRegURLLocked = dr["url_locked"].ToString(),
                                                              //SelfRegInvHdrID = dr["self_reg_inv_hdr_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["self_reg_inv_hdr_id"].ToString()),
                                                              //HireDate = dr["hire_date"] == DBNull.Value ? null : Convert.ToDateTime(dr["hire_date"].ToString()),
                                                              //HomeAddress = dr["homeaddress"] == DBNull.Value ? null : pIIEncryption.ToPIIEnc(dr["homeaddress"].ToString()),
                                                          }).ToList();
                                    }
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoADSPortalUsersOutModel>>(message, GetPortalUsers);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        public Tuple<string, string> CreateADSPortalUserContact(DtoInsertADSPortalUserInModel dtoInsertADSPortalUserInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoInsertADSPortalUserInModel.Token);
                string message = "";
                string outMessage = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoInsertADSPortalUserInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.INS_ADS_APP_TFA_CONTACT, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoInsertADSPortalUserInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_TARGET_PORT_USER_ID", OracleDbType.Varchar2).Value = dtoInsertADSPortalUserInModel.TargetPortUserID == null ? null : aesEncrypt.ToDec(dtoInsertADSPortalUserInModel.TargetPortUserID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_CONTACT_TYPE", OracleDbType.Varchar2).Value = dtoInsertADSPortalUserInModel.ContactType.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_CONTACT_INFO", OracleDbType.Varchar2).Value = dtoInsertADSPortalUserInModel.ContactInfo.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_OUT_MSG", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            outMessage = oracleDB.oraCmd.Parameters["P_OUT_MSG"].Value.ToString();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return new Tuple<string, string>(message, outMessage == "null" ? "" : outMessage);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoInsertADSPortalUserInModel.Token);
                return null;
            }
        }
        public string DeleteADSPortalUserContact(DtoDeleteADSPortalUserInModel dtoDeleteADSPortalUserInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoDeleteADSPortalUserInModel.Token);
                string message = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoDeleteADSPortalUserInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.DEL_ADS_APP_TFA_CONTACT, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoDeleteADSPortalUserInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_TARGET_PORT_USER_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoDeleteADSPortalUserInModel.TargetPortUserID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_CONTACT_TYPE", OracleDbType.Varchar2).Value = dtoDeleteADSPortalUserInModel.ContactType.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDeleteADSPortalUserInModel.Token);
                return null;
            }
        }
        public string UnLockADSPortalUser(DtoUnLockADSPortalUserInModel dtoUnLockADSPortalUserInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoUnLockADSPortalUserInModel.Token);
                string message = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesObj = new AESEncrypt(encryptKey, dtoUnLockADSPortalUserInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.UNLOCK_ADS_USER_APP, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoUnLockADSPortalUserInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_TARGET_PORT_USER_ID", OracleDbType.Varchar2).Value = dtoUnLockADSPortalUserInModel.TargetPortUserID == null ? null : aesObj.ToDec(dtoUnLockADSPortalUserInModel.TargetPortUserID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUnLockADSPortalUserInModel.Token);
                return null;
            }
        }
        public string ActivateDeActiveADSPortalUser(DtoActivateDeAactiveADSPortalUserInModel dtoActivateDeAactiveADSPortalUserInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoActivateDeAactiveADSPortalUserInModel.Token);
                string message = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesObj = new AESEncrypt(encryptKey, dtoActivateDeAactiveADSPortalUserInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.ACTIVATE_ADS_USER_APP, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoActivateDeAactiveADSPortalUserInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_TARGET_PORT_USER_ID", OracleDbType.Varchar2).Value = dtoActivateDeAactiveADSPortalUserInModel.TargetPortUserID == null ? null : aesObj.ToDec(dtoActivateDeAactiveADSPortalUserInModel.TargetPortUserID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_ACTIVE_FLAG", OracleDbType.Varchar2).Value = dtoActivateDeAactiveADSPortalUserInModel.ActiveFlag.ToString();
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoActivateDeAactiveADSPortalUserInModel.Token);
                return null;
            }
        }
        public string SendADSPortalUserInvite(DtoSendADSPortalUserInviteInModel dtoSendADSPortalUserInviteInModel)
        {
            try
            {
                string encryptKey = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoSendADSPortalUserInviteInModel.Token);
                string message = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesObj = new AESEncrypt(encryptKey, dtoSendADSPortalUserInviteInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.REQ_ADS_NEW_USER_INVITES, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSendADSPortalUserInviteInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_INVITE_TYPE", OracleDbType.Varchar2).Value = dtoSendADSPortalUserInviteInModel.InviteType;
                            oracleDB.oraCmd.Parameters.Add("P_TARGET_PORT_USER_ID", OracleDbType.Varchar2).Value = dtoSendADSPortalUserInviteInModel.TargetPortUserID == null ? null : aesObj.ToDec(dtoSendADSPortalUserInviteInModel.TargetPortUserID.ToString());
                            oracleDB.oraCmd.Parameters.Add("P_URL_EXP_DATE_TIME_ZONE", OracleDbType.Varchar2).Value = dtoSendADSPortalUserInviteInModel.UrlExpDateTimeZone;
                            oracleDB.oraCmd.Parameters.Add("P_REQUESTING_URL", OracleDbType.Varchar2).Value = dtoSendADSPortalUserInviteInModel.RequestingUrl;
                            oracleDB.oraCmd.Parameters.Add("P_BASE_URL", OracleDbType.Varchar2).Value = dtoSendADSPortalUserInviteInModel.SelfRegBaseURL;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSendADSPortalUserInviteInModel.Token);
                return null;
            }
        }
        public Tuple<string, DtoGetUserExistContactOutModel> GetUserExistContact(DtoGetUserExistContactInModel dtoGetUserExistContactInModel)
        {
            DtoGetUserExistContactOutModel dtoGetUserExistContactOutModel = new DtoGetUserExistContactOutModel();
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoGetUserExistContactInModel.Token);
                string message = "";
                var piiKeys = AESEncrypt.getPIIKeys(dtoGetUserExistContactInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetUserExistContactInModel.Token))
                        {
                            using (PIIEncryption pIIEncryption = new PIIEncryption(piiKeys.browserPublicKey, dtoGetUserExistContactInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.VAL_STU_CON_INFO, oracleDB.oraCon);
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetUserExistContactInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_TARGET_PORT_USER_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoGetUserExistContactInModel.TargetPortUserID);
                                oracleDB.oraCmd.Parameters.Add("P_CONTACT_TYPE", OracleDbType.Varchar2).Value = dtoGetUserExistContactInModel.ContactType;
                                oracleDB.oraCmd.Parameters.Add("P_CONTACT_INFO", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.CommandTimeout = 0;
                                oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                                oracleDB.oraAdp.Fill(oracleDB.dt);
                                message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                                if(message == "SUCCESS")
                                {
                                    dtoGetUserExistContactOutModel.ContactInfo = oracleDB.oraCmd.Parameters["P_CONTACT_INFO"].Value.ToString() == "null" ? "" : pIIEncryption.ToPIIEnc(oracleDB.oraCmd.Parameters["P_CONTACT_INFO"].Value.ToString());
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetUserExistContactOutModel>(message, dtoGetUserExistContactOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetUserExistContactInModel.Token);
                return null;
            }
        }
        public string UnlockSelfRegLink(DtoUnlockSelfRegLinkInModel dtoUnlockSelfRegLinkInModel)
        {
            try
            {
                string message = "";
                string encryptKey = AESEncrypt.getEncryptKey(dtoUnlockSelfRegLinkInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt aesObj = new AESEncrypt(encryptKey, dtoUnlockSelfRegLinkInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.UNLOCK_SELF_REG_INVITE, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoUnlockSelfRegLinkInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_SELF_REG_INV_HDR_ID", OracleDbType.Int64).Value = aesObj.ToDec(dtoUnlockSelfRegLinkInModel.SelfRegInvHdrID.ToString());
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraCmd.ExecuteNonQuery();
                            message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUnlockSelfRegLinkInModel.Token);
                return null;
            }
        }
    }
}
