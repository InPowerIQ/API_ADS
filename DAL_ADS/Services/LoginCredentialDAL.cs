/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Theepanraj S                        	22-JAN-2025              		   Initial
                    
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_ADS.AES_Service;
using DAL_ADS.Extension;
using DAL_ADS.Helpers;
using DAL_ADS.Models;
using DAL_ADS.OracleConnectionServices;
using DAL_ADS.PII_Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_ADS.Services
{
    public class LoginCredentialDAL
    {
        public string SendForgotUserIDPassword(DtoSendForgotUserIDPasswordInModel dtoSendForgotUserIDPasswordInModel,
           string ipAddress, string sourceAppName, string aspSessionID, string browserIdentifier, string userAgent, string deviceType, string pwdpvtkey)
        {
            try
            {
                string message = "";

                using (OracleDB oracleDB = new OracleDB())
                {
                    using (PIIDecryption pII = new PIIDecryption(pwdpvtkey, dtoSendForgotUserIDPasswordInModel.InviteType))
                    {
                        string userID = pII.ToPIIDec(dtoSendForgotUserIDPasswordInModel.UserID).ToHTMLEncoded();
                        string contactType = (pII.ToPIIDec(dtoSendForgotUserIDPasswordInModel.ContactType.ToString().Trim()) == "Email" ? "E" : "C").ToHTMLEncoded();
                        DateTime? birthdate = dtoSendForgotUserIDPasswordInModel.BirthDate == "" ? null : Convert.ToDateTime(pII.ToPIIDec(dtoSendForgotUserIDPasswordInModel.BirthDate).ToHTMLEncoded());
                        string ssnorStudentId = dtoSendForgotUserIDPasswordInModel.SSNOrStudentID == "" ? "" : pII.ToPIIDec(dtoSendForgotUserIDPasswordInModel.SSNOrStudentID).ToHTMLEncoded();
                        string contactInfo = pII.ToPIIDec(dtoSendForgotUserIDPasswordInModel.ContactInfo).ToHTMLEncoded();
                        string requestingUrl = pII.ToPIIDec(dtoSendForgotUserIDPasswordInModel.RequestingUrl).ToHTMLEncoded();


                        oracleDB.oraCmd = new OracleCommand(Procedures.REQUEST_FORGOT_CREDENTIAL, oracleDB.oraCon);
                        oracleDB.oraCmd.BindByName = true;
                        oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                        oracleDB.oraCmd.Parameters.Add("P_INVITE_TYPE", OracleDbType.Varchar2).Value = dtoSendForgotUserIDPasswordInModel.InviteType.ToUpper().ToHTMLEncoded();
                        oracleDB.oraCmd.Parameters.Add("P_USER_ID", OracleDbType.Varchar2).Value = userID;
                        oracleDB.oraCmd.Parameters.Add("P_CONTACT_TYPE", OracleDbType.Varchar2).Value = contactType;
                        oracleDB.oraCmd.Parameters.Add("P_CONTACT_INFO", OracleDbType.Varchar2).Value = contactInfo;
                        oracleDB.oraCmd.Parameters.Add("P_SSN", OracleDbType.Varchar2).Value = ssnorStudentId;
                        oracleDB.oraCmd.Parameters.Add("P_BIRTH_DATE", OracleDbType.Date).Value = birthdate;
                        oracleDB.oraCmd.Parameters.Add("P_URL_EXP_DATE_TIME_ZONE", OracleDbType.Varchar2).Value = (dtoSendForgotUserIDPasswordInModel.UrlExpDateTimeZone == null ? null : dtoSendForgotUserIDPasswordInModel.UrlExpDateTimeZone);
                        oracleDB.oraCmd.Parameters.Add("P_IP_ADDRESS", OracleDbType.Varchar2).Value = ipAddress.ToHTMLEncoded();
                        oracleDB.oraCmd.Parameters.Add("P_SESSION_SOURCE", OracleDbType.Varchar2).Value = sourceAppName.ToHTMLEncoded();
                        oracleDB.oraCmd.Parameters.Add("P_ASP_SESSION_ID", OracleDbType.Varchar2).Value = aspSessionID.ToHTMLEncoded();
                        oracleDB.oraCmd.Parameters.Add("P_BROWSER_IDENTIFIER", OracleDbType.Varchar2).Value = browserIdentifier.ToHTMLEncoded();
                        oracleDB.oraCmd.Parameters.Add("P_USER_AGENT", OracleDbType.Varchar2).Value = userAgent.ToHTMLEncoded();
                        oracleDB.oraCmd.Parameters.Add("P_DEVICE_TYPE", OracleDbType.Varchar2).Value = deviceType.ToHTMLEncoded();
                        oracleDB.oraCmd.Parameters.Add("P_REQUESTING_URL", OracleDbType.Varchar2).Value = requestingUrl;
                        oracleDB.oraCmd.Parameters.Add("P_BASE_URL", OracleDbType.Varchar2).Value = dtoSendForgotUserIDPasswordInModel.SelfRegBaseURL;
                        oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        oracleDB.oraCmd.CommandTimeout = 0;
                        oracleDB.oraCmd.ExecuteNonQuery();
                        message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        if (message != "SUCCESS")
                        {
                            ErrorLogHandler.LogErrorForLoginCredential("LoginCredentialDAL", "SendForgotUserIDPassword", contactType, contactInfo, requestingUrl, message);
                        }
                    }
                }

                return message;
            }
            catch (Exception ex)
            {
                ErrorLogHandler.LogErrorForLoginCredentialException(ex, dtoSendForgotUserIDPasswordInModel.ContactType, dtoSendForgotUserIDPasswordInModel.ContactInfo, dtoSendForgotUserIDPasswordInModel.RequestingUrl);
                return null;
            }

        }
    }
}
