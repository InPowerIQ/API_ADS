/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Dinesh Kumar M                      20-May-2022              		    Initial - Login Implementation

BharatiSenthil Kumar.C,             31-Jan-2025                         Implement Appsettings Encryption.
Dinesh Kumar M

------------------------------------------------------------------------------------------------------------------------------------------------------*/

using API_ADS.Resources;
using DAL_ADS.Extension;
using DAL_ADS.Models;
using DAL_ADS.OracleConnectionServices;
using DAL_ADS.PII_Services;
using Oracle.ManagedDataAccess.Client;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.FileSystemGlobbing.Internal;
using System.Text.RegularExpressions;
using DAL_ADS.Helpers;

namespace API_ADS.Services
{
#pragma warning disable CS8604 // Possible null reference argument.
#pragma warning disable CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8600 // Converting null literal or possible null value to non-nullable type.
    public class LoginService
    {
        private IHttpContextAccessor _httpContextAccessor { get; set; }
        private readonly IConfiguration _configuration;

        public LoginService(
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration)
        {
            this._httpContextAccessor = httpContextAccessor;
            this._configuration = configuration;
        }

        OracleParameter errmsg = new OracleParameter(),
                loggedinsamebrowser = new OracleParameter(),
                sessionid = new OracleParameter(),
                encryptKey = new OracleParameter(),
                tfaInfoFound = new OracleParameter();

        public DtoLoginResponseModel CheckLoginForTFA(DtoLoginInModel dtoLoginInModel)
        {
            try
            {
                string? referer = _httpContextAccessor?.HttpContext?.Request.Headers["Referer"].FirstOrDefault();
                string? aspSessionID = _httpContextAccessor?.HttpContext?.Request.Headers["AspSessionID"].FirstOrDefault();
                string? sourceAppName = _httpContextAccessor?.HttpContext?.Request.Headers["SourceAppName"].FirstOrDefault();
                string? ipAddress = _httpContextAccessor?.HttpContext?.Request.Headers["IPAddress"].FirstOrDefault();
                string? userAgent = _httpContextAccessor?.HttpContext?.Request.Headers["User-Agent"].FirstOrDefault();
                string? deviceToken = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceToken"].FirstOrDefault();
                string? deviceFingerPrint = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceFingerPrint"].FirstOrDefault();
                string? notificationFlag = _httpContextAccessor?.HttpContext?.Request.Headers["NotificationFlag"].FirstOrDefault();
                string? deviceType = _httpContextAccessor?.HttpContext?.Request.Headers["DeviceType"].FirstOrDefault();

                DtoLoginResponseModel dtoLoginSessionOutModel = new DtoLoginResponseModel();
                var haskeyResult = GenerateHashKey(userAgent);
                if (!haskeyResult.Result.ToString().Contains("Error|"))
                {
                    using (OracleConnection con = new OracleConnection(OracleDB.OracleConnection))
                    {
                        con.Open();
                        using (OracleCommand cmd = new OracleCommand(Procedures.BO_APP_VAL_LOGIN, con))
                        {
                            cmd.CommandType = System.Data.CommandType.StoredProcedure;
                            cmd.BindByName = true;
                            var pwdPvtKey = Environment.GetEnvironmentVariable("PWDPvtKey");
                            using (PIIDecryption pII = new PIIDecryption(pwdPvtKey, (String.IsNullOrEmpty(dtoLoginInModel.BOCoreSSOKey) ? dtoLoginInModel.Username.ToString() : dtoLoginInModel.BOCoreSSOKey.ToString())))
                            {
                                if (dtoLoginInModel.BOCoreSSOKey != null && dtoLoginInModel.BOCoreSSOKey != "")
                                {
                                    cmd.Parameters.Add("P_USERNAME", OracleDbType.Varchar2, 45).Value = DBNull.Value;
                                    cmd.Parameters.Add("P_PASSWORD", OracleDbType.Varchar2, 45).Value = DBNull.Value;
                                    cmd.Parameters.Add("P_BO_CORE_SSO_KEY", OracleDbType.Varchar2, 80).Value = dtoLoginInModel.BOCoreSSOKey.ToString().Trim().ToHTMLEncoded();
                                }
                                else
                                {
                                    cmd.Parameters.Add("P_USERNAME", OracleDbType.Varchar2, 45).Value = dtoLoginInModel.Username.ToString().ToUpper().Trim().ToHTMLEncoded();
                                    string password = pII.ToPIIDec(dtoLoginInModel.Password.ToString().Trim()).ToHTMLEncoded();
                                    bool isMatch = IsPasswordValid(password);
                                    if (isMatch)
                                    {
                                        cmd.Parameters.Add("P_PASSWORD", OracleDbType.Varchar2, 45).Value = password;
                                    }
                                    else
                                    {
                                        dtoLoginSessionOutModel.Message = "Invalid User ID / Password.";
                                        return dtoLoginSessionOutModel;
                                    }
                                    cmd.Parameters.Add("P_BO_CORE_SSO_KEY", OracleDbType.Varchar2, 80).Value = DBNull.Value;
                                }
                            }
                            cmd.Parameters.Add("P_IP_ADDRESS", OracleDbType.Varchar2, 45).Value = ipAddress.ToString().ToHTMLEncoded();
                            cmd.Parameters.Add("P_FROM_SOURCE", OracleDbType.Varchar2, 80).Value = sourceAppName;
                            cmd.Parameters.Add("P_ASP_SESSION_ID", OracleDbType.Varchar2, 255).Value = aspSessionID;

                            if (sourceAppName == "BO_PORTAL")
                            {
                                cmd.Parameters.Add("P_BROWSER_ID", OracleDbType.Varchar2, 255).Value = haskeyResult.Result.ToString().ToHTMLEncoded();
                                cmd.Parameters.Add("P_DEVICE_TYPE", OracleDbType.Varchar2, 80).Value = "Windows";
                                cmd.Parameters.Add("P_CIO_DEV_FNGR_PRNT", OracleDbType.Varchar2, 128).Value = deviceFingerPrint;
                                cmd.Parameters.Add("P_CIO_DEV_TOKEN", OracleDbType.Varchar2, 128).Value = deviceToken;
                            }
                            else
                            {
                                cmd.Parameters.Add("P_BROWSER_ID", OracleDbType.Varchar2, 255).Value = deviceToken;
                                cmd.Parameters.Add("P_DEVICE_TYPE", OracleDbType.Varchar2, 80).Value = deviceType;
                            }
                            cmd.Parameters.Add("P_NOTIFICATION_FLAG", OracleDbType.Varchar2, 80).Value = notificationFlag;
                            cmd.Parameters.Add("P_USER_AGENT", OracleDbType.Varchar2, 80).Value = userAgent;
                            cmd.Parameters.Add("P_CALLING_URL", OracleDbType.Varchar2, 80).Value = referer;

                            sessionid = new OracleParameter("P_PORT_SESSION_ID", OracleDbType.Char, 50);
                            sessionid.Direction = System.Data.ParameterDirection.Output;
                            errmsg = new OracleParameter("P_MESSAGE", OracleDbType.Char, 250);
                            errmsg.Direction = System.Data.ParameterDirection.Output;
                            loggedinsamebrowser = new OracleParameter("P_LOGGED_IN_SAME_BROWSER", OracleDbType.Char, 1);
                            loggedinsamebrowser.Direction = System.Data.ParameterDirection.Output;
                            encryptKey = new OracleParameter("P_ENCRYPT_KEY", OracleDbType.Char, 500);
                            encryptKey.Direction = System.Data.ParameterDirection.Output;
                            tfaInfoFound = new OracleParameter("P_TFA_INFO_FOUND", OracleDbType.Char, 1);
                            tfaInfoFound.Direction = System.Data.ParameterDirection.Output;

                            OracleDataAdapter da = new OracleDataAdapter(cmd);
                            cmd.Parameters.Add(errmsg);
                            cmd.Parameters.Add(loggedinsamebrowser);
                            cmd.Parameters.Add(sessionid);
                            cmd.Parameters.Add(encryptKey);
                            cmd.Parameters.Add(tfaInfoFound);

                            cmd.ExecuteNonQuery();

                            errmsg.Value = errmsg.Value.ToString().Trim();
                            loggedinsamebrowser.Value = loggedinsamebrowser.Value.ToString();
                            sessionid.Value = sessionid.Value.ToString().Trim();
                            encryptKey.Value = encryptKey.Value.ToString().Trim();
                            tfaInfoFound.Value = tfaInfoFound.Value.ToString().Trim();
                            da.Dispose();
                        }
                        con.Close();
                    }

                    if (errmsg.Value.ToString() == "INVALID_LOGIN_TYPE")
                        dtoLoginSessionOutModel.Message = Messages.InvalidUserIDPwd;
                    else if (errmsg.Value.ToString() == "NEED_PARENT_APPROVAL")
                        dtoLoginSessionOutModel.Message = Messages.UIDLock;
                    else if (errmsg.Value.ToString() == "INVALID_USER_NAME")
                        dtoLoginSessionOutModel.Message = Messages.InvalidUserIDPwd;
                    else if (errmsg.Value.ToString() == "INVALID_PASSWORD")
                        dtoLoginSessionOutModel.Message = Messages.InvalidUserIDPwd;
                    else if (errmsg.Value.ToString() == "INVALID_ROLE")
                        dtoLoginSessionOutModel.Message = Messages.InvalidUserIDPwd;
                    else if (errmsg.Value.ToString() == "LOCKED")
                        dtoLoginSessionOutModel.Message = Messages.UIDLock;
                    else if (errmsg.Value.ToString() == "INACTIVE")
                        dtoLoginSessionOutModel.Message = Messages.UIDLock;
                    else if (errmsg.Value.ToString() == "SSO_TIMED_OUT")
                        dtoLoginSessionOutModel.Message = "Problem in Bocore Login.  Please contact Administrator.";
                    else if (errmsg.Value.ToString() == "DIFF_USER_ALREADY_LOGGED_IN")
                        dtoLoginSessionOutModel.Message = "There is a session already running for different user.";
                    else if (errmsg.Value.ToString() == "DIFF_BROWSER_ID")
                        dtoLoginSessionOutModel.Message = "There is a session already running for same user.";
                    else if (errmsg.Value.ToString() == "LOGGED_IN_CORE_WEBSITE")
                        dtoLoginSessionOutModel.Message = "There is a session already running for different website.";
                    else if (errmsg.Value.ToString() == "INVALID_LOGIN")
                        dtoLoginSessionOutModel.Message = "Invalid User ID / Password.";
                    else if (errmsg.Value.ToString() == "SUCCESS" || errmsg.Value.ToString() == "CHANGE_SECURE_PASSWORD")
                        dtoLoginSessionOutModel.Message = errmsg.Value.ToString();
                    else
                        dtoLoginSessionOutModel.Message = "Problem in Login.  Please contact Administrator.";
                    dtoLoginSessionOutModel.PortSessionID = sessionid.Value.ToString();
                    dtoLoginSessionOutModel.EncryptKey = encryptKey.Value.ToString();
                    dtoLoginSessionOutModel.TFAInfoFound = tfaInfoFound.Value.ToString();
                    dtoLoginSessionOutModel.LoggedInSameBrowser = loggedinsamebrowser.Value.ToString();

                    if (errmsg.Value.ToString() != "SUCCESS")
                    {
                        ErrorLogHandler.LogErrorForLogin("LoginService", "CheckLoginForTFA", dtoLoginInModel.Username, dtoLoginInModel.BOCoreSSOKey, errmsg.Value.ToString());
                    }
                    return dtoLoginSessionOutModel;
                }
                else
                {
                    DtoLoginResponseModel sessionUser = new DtoLoginResponseModel();
                    sessionUser.Message = haskeyResult.ToString();
                    return sessionUser;
                }
            }
            catch (Exception ex)
            {
                ErrorLogHandler.LogErrorForLoginException(ex, dtoLoginInModel.Username, dtoLoginInModel.BOCoreSSOKey);
                DtoLoginResponseModel sessionUser = new DtoLoginResponseModel();
                sessionUser.Message = "Problem in Login. Please contact Administrator.";
                return sessionUser;
            }
        }

        private Task<string> GenerateHashKey(string userAgentInfo)
        {
            try
            {
                SHA256 sha256 = SHA256.Create();
                byte[] hashdata = sha256.ComputeHash(Encoding.UTF8.GetBytes(userAgentInfo));
                return Task.FromResult(Convert.ToBase64String(hashdata));
            }
            catch (Exception)
            {
                return Task.FromResult("Error|Problem in Creating Session. Please contact Administrator.");
            }
        }

        private bool IsPasswordValid(string password)
        {
            const string expressionVal = "^[a-zA-Z0-9._!@#$*()+\\S-]{8,16}$";
            Regex regex = new Regex(expressionVal);

            return regex.IsMatch(password) &&
                    Regex.IsMatch(password, @"\d") &&
                    Regex.IsMatch(password, @"[a-z]") &&
                    Regex.IsMatch(password, @"[A-Z]") &&
                    Regex.IsMatch(password, @"[._!@#$*()+-]");
        }
    }
#pragma warning restore CS8604 // Possible null reference argument.
#pragma warning restore CS8602 // Dereference of a possibly null reference.
#pragma warning restore CS8600 // Converting null literal or possible null value to non-nullable type.
}