/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Dinesh Kumar M                      20-May-2023              		    Initial - Insert Activity Log , Application Log , Token Details - Implemented

Suresh Kannan R                     06-Mar-2024                         Changed AddActivityLog for logging errorMessage with 401 status code.
                    
Dinesh Kumar M                      31-May-2024              		    Fixed Split issue in AddActivityLog.
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_ADS.AES_Service;
using DAL_ADS.OracleConnectionServices;
using Oracle.ManagedDataAccess.Client;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Diagnostics;

namespace DAL_ADS.Helpers
{
    public static class LogService
    {
        public static void AddLogForLogin(Exception ex, string portSessionId)
        {
            StackTrace trace = new StackTrace(ex, true);
            var st = trace.GetFrames()[trace.FrameCount - 1];
            string controllerName = st.GetMethod().DeclaringType.Name;
            string methodName = st.GetMethod().Name;
            string exception = ex.Message + " &-& " + ex.StackTrace;
            var ApiName = st.GetMethod().DeclaringType.Assembly.GetName().Name;

            using (OracleDB oracleDB = new OracleDB())
            {
                oracleDB.oraCmd = new OracleCommand(Procedures.SET_LOG_APP_VALS, oracleDB.oraCon);
                oracleDB.oraCmd.BindByName = true;
                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                oracleDB.oraCmd.Parameters.Add("P_API_NAME", OracleDbType.Varchar2).Value = ApiName;
                oracleDB.oraCmd.Parameters.Add("P_CONTROLLER_NAME", OracleDbType.Varchar2).Value = controllerName;
                oracleDB.oraCmd.Parameters.Add("P_METHOD_NAME", OracleDbType.Varchar2).Value = methodName;
                oracleDB.oraCmd.Parameters.Add("P_ERROR_MSG", OracleDbType.Varchar2).Value = exception;
                oracleDB.oraCmd.Parameters.Add("P_PORT_SESSION_ID", OracleDbType.Int64).Value = Convert.ToInt64(portSessionId);
                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracleDB.oraCmd.CommandTimeout = 0;
                oracleDB.oraCmd.ExecuteNonQuery();
                string pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
            }
        }

        public static void AddLogs(string methodName, string controllerName, string ApiName, string exception, string token)
        {
            using (OracleDB oracleDB = new OracleDB())
            {
                oracleDB.oraCmd = new OracleCommand(Procedures.SET_LOG_APP_VALS, oracleDB.oraCon);
                oracleDB.oraCmd.BindByName = true;
                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                oracleDB.oraCmd.Parameters.Add("P_API_NAME", OracleDbType.Varchar2).Value = ApiName;
                oracleDB.oraCmd.Parameters.Add("P_CONTROLLER_NAME", OracleDbType.Varchar2).Value = controllerName;
                oracleDB.oraCmd.Parameters.Add("P_METHOD_NAME", OracleDbType.Varchar2).Value = methodName;
                oracleDB.oraCmd.Parameters.Add("P_ERROR_MSG", OracleDbType.Varchar2).Value = exception;
                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracleDB.oraCmd.CommandTimeout = 0;
                oracleDB.oraCmd.ExecuteNonQuery();
                string pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
            }
        }

        public static void AddLog(Exception ex, string token)
        {
            StackTrace trace = new StackTrace(ex, true);
            var st = trace.GetFrames()[trace.FrameCount - 1];
            string controllerName = st.GetMethod().DeclaringType.Name;
            string methodName = st.GetMethod().Name;
            string exception = ex.Message + " &-& " + ex.StackTrace;
            var ApiName = st.GetMethod().DeclaringType.Assembly.GetName().Name;

            using (OracleDB oracleDB = new OracleDB())
            {
                oracleDB.oraCmd = new OracleCommand(Procedures.SET_LOG_APP_VALS, oracleDB.oraCon);
                oracleDB.oraCmd.BindByName = true;
                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                oracleDB.oraCmd.Parameters.Add("P_API_NAME", OracleDbType.Varchar2).Value = ApiName;
                oracleDB.oraCmd.Parameters.Add("P_CONTROLLER_NAME", OracleDbType.Varchar2).Value = controllerName;
                oracleDB.oraCmd.Parameters.Add("P_METHOD_NAME", OracleDbType.Varchar2).Value = methodName;
                oracleDB.oraCmd.Parameters.Add("P_ERROR_MSG", OracleDbType.Varchar2).Value = exception;
                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracleDB.oraCmd.CommandTimeout = 0;
                oracleDB.oraCmd.ExecuteNonQuery();
                string pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
            }
        }

        public static void AddLogForDec(Exception ex, string token, string PlainValue)
        {
            StackTrace trace = new StackTrace(ex, true);
            var st = trace.GetFrames()[trace.FrameCount - 1];
            string controllerName = st.GetMethod().DeclaringType.Name;
            string methodName = st.GetMethod().Name;
            string exception = ex.Message + " &-& " + ex.StackTrace;
            var ApiName = st.GetMethod().DeclaringType.Assembly.GetName().Name;

            using (OracleDB oracleDB = new OracleDB())
            {
                oracleDB.oraCmd = new OracleCommand(Procedures.SET_LOG_APP_VALS, oracleDB.oraCon);
                oracleDB.oraCmd.BindByName = true;
                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                oracleDB.oraCmd.Parameters.Add("P_API_NAME", OracleDbType.Varchar2).Value = ApiName;
                oracleDB.oraCmd.Parameters.Add("P_CONTROLLER_NAME", OracleDbType.Varchar2).Value = controllerName;
                oracleDB.oraCmd.Parameters.Add("P_METHOD_NAME", OracleDbType.Varchar2).Value = methodName;
                oracleDB.oraCmd.Parameters.Add("P_ERROR_MSG", OracleDbType.Varchar2).Value = exception;
                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracleDB.oraCmd.CommandTimeout = 0;
                oracleDB.oraCmd.ExecuteNonQuery();
                string pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
            }
        }

        public static Tuple<string, string> AddActivityLog(string urlPath, string request, string portalSessionID, string token, long statusCode, string errorMessage, string fromModelvalidation = "N")
        {
            string pmsg = "";
            string actLogID = "";
            string controller = urlPath.Split('/')[2];
            string method = urlPath.Split('/')[3];
            using (OracleDB oracleDB = new OracleDB())
            {
                oracleDB.oraCmd = new OracleCommand(Procedures.MNG_ACT_LOG_APP, oracleDB.oraCon);
                oracleDB.oraCmd.BindByName = true;
                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                oracleDB.oraCmd.Parameters.Add("P_URL_PATH", OracleDbType.Varchar2).Value = urlPath;
                oracleDB.oraCmd.Parameters.Add("P_REQUEST", OracleDbType.Clob).Value = request;
                oracleDB.oraCmd.Parameters.Add("P_PORT_SESSION_ID", OracleDbType.Varchar2).Value = Convert.ToInt64(portalSessionID);
                oracleDB.oraCmd.Parameters.Add("P_STATUS_CODE", OracleDbType.Varchar2).Value = statusCode;
                if (statusCode == 400 || statusCode == 406 || statusCode == 500 ||(fromModelvalidation == "Y" && statusCode == 401))
                {
                    if (!string.IsNullOrWhiteSpace(errorMessage))
                    {
                        oracleDB.oraCmd.Parameters.Add("P_ERROR_MESSAGE", OracleDbType.Clob).Value = errorMessage;
                    }
                }
                else if (statusCode == 401)
                {
                    oracleDB.oraCmd.Parameters.Add("P_ERROR_MESSAGE", OracleDbType.Clob).Value = "Unauthorized access to this method.";
                }
                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracleDB.oraCmd.Parameters.Add("P_ACT_LOG_ID", OracleDbType.Int64, 10).Direction = ParameterDirection.Output;

                oracleDB.oraCmd.CommandTimeout = 0;
                oracleDB.oraCmd.ExecuteNonQuery();
                pmsg = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                actLogID = oracleDB.oraCmd.Parameters["P_ACT_LOG_ID"].Value.ToString();
                if (pmsg != "SUCCESS")
                {
                    LogService.AddLogs(method, controller, BusinessConstants.applicationName, "Problem in insert the request details in Activity_Logs table.", token);
                }
                return new Tuple<string, string>(pmsg, actLogID.ToString());
            }
        }

        public static string ManageTokenDetails(string token, string portSessionID, string mode)
        {
            using (OracleDB oracleDB = new OracleDB())
            {
                oracleDB.oraCmd = new OracleCommand(Procedures.MNG_TOKEN_DTL_APP, oracleDB.oraCon);
                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                oracleDB.oraCmd.Parameters.Add("P_PORT_SESSION_ID", OracleDbType.Int64).Value = Convert.ToInt64(portSessionID);
                oracleDB.oraCmd.Parameters.Add("P_MODE", OracleDbType.Varchar2).Value = mode;
                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                oracleDB.oraCmd.CommandTimeout = 0;
                oracleDB.oraCmd.ExecuteNonQuery();
                string message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                return message;
            }
        }

        /// <summary>
        /// This method logs in Activity Log table if model validation fails for each parameter
        /// </summary>
        /// <param name="ex"></param>
        /// <param name="tokenJWT"></param>
        /// <param name="portSessionID"></param>
        /// <param name="context"></param>
        /// <param name="requestedParameter"></param>
        /// <param name="urlPath"></param>
        /// <returns></returns>
        public static string AddLogForModelValidation(Exception ex, string tokenJWT, string portSessionID, ValidationContext context, string requestedParameter, string urlPath)
        {
            if (!string.IsNullOrWhiteSpace(tokenJWT))
            {
                string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == tokenJWT).Value;
                string decryptedPortSessionId = string.Empty;
                using (AESEncrypt aesEncrypt = new(encryptKey, tokenJWT))
                {
                    decryptedPortSessionId = aesEncrypt.ToDec(portSessionID);
                }
                int statusCode = 401;
                var message = LogService.AddActivityLog(urlPath, requestedParameter, decryptedPortSessionId, tokenJWT, statusCode, ex.Message, "Y");
                return message.Item2;
            }
            return string.Empty;
        }
    }
}
