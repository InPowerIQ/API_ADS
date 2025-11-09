/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Suresh Kannan R                     30-Apr-2025             		    Changes related KioskLogin                                                      
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using DAL_ADS.Extension;
using Newtonsoft.Json;
using DAL_ADS.Helpers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using DAL_ADS.OracleConnectionServices;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using DAL_ADS.AES_Service;

namespace API_ADS.Services
{
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var uniqueReqID = context.HttpContext.Request.Headers["UniqueReqID"].FirstOrDefault();
            var deviceType = context.HttpContext.Request.Headers["DeviceType"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(uniqueReqID))
            {
                var controller = context.RouteData.Values["controller"].ToString();
                var method = context.RouteData.Values["action"].ToString();
                var dictionary = context.ActionArguments;
                string portSessionID = "";
                string token = "";
                string request = "";
                foreach (var key in dictionary.Keys)
                {
                    var dictionaryKey = dictionary[key];
                    var dictionaryJsonObject = JsonConvert.SerializeObject(dictionaryKey);
                    if (method != "Login" && method != "RefreshToken" && method != "SendEmail" && method != "SendForgotUserIDPassword" && method != "KioskLogin")
                    {
                        var reqParam = JsonConvert.DeserializeObject<dynamic>(dictionaryJsonObject.ToString());
                        request = reqParam.ToString();
                        portSessionID = reqParam.PortSessionID;
                        token = reqParam.Token;
                    }
                    context.HttpContext.Items[uniqueReqID] = dictionaryJsonObject;
                }

                string[] annonymousMethod = { "Login", "RefreshToken", "Logout", "Decrypt", "GetTFADeliveryDetails", "SendTFAAccessCode", "VerifyTFAAccessCode", "VerifyTFATrustDevice",
                                              "GetGroups", "GetGroupLogo", "CanUserAccessMenu", "SetGroup", "GetSessionValue", "GetSessionValueForEncrypt", "SetSessionValue",
                                              "SetSessionValueForDecrypt", "SetSessionValueList", "SetSessionValueForList", "GetSports", "GetAllowUserNameChange",
                                              "PiiApiKeyGen","InsICD10Date", "SendForgotUserIDPassword", "GetApplications", "SetApplication", "KioskLogin", "ValidateKiosk" };

                if (string.Equals(deviceType, "Windows"))
                {
                    if (!annonymousMethod.Contains(method))
                    {
                        string retVal = "";
                        using (OracleDB oracleDB = new OracleDB())
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.CAN_ACC_APP_MENU, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                            oracleDB.oraCmd.Parameters.Add("P_ACTION_NAME", OracleDbType.Varchar2).Value = method;
                            oracleDB.oraCmd.Parameters.Add("P_APPLICATION_NAME", OracleDbType.Varchar2).Value = BusinessConstants.applicationName;
                            oracleDB.oraCmd.Parameters.Add("P_CONTROLLER_NAME", OracleDbType.Varchar2).Value = controller;
                            oracleDB.oraCmd.Parameters.Add("retVal", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.ReturnValue;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            retVal = oracleDB.oraCmd.Parameters["retVal"].Value.ToString();
                        }

                        if (retVal == "N")
                        {
                            string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == token).Value;
                            string decryptedPortSessionID = "";
                            using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                            {
                                decryptedPortSessionID = aesEncrypt.ToDec(portSessionID.ToString());
                            }
                            int statusCode = 401;
                            string urlPath = "/api/" + controller + "/" + method;
                            var message = LogService.AddActivityLog(urlPath, request, decryptedPortSessionID, token, statusCode, "");
                            context.Result = new ObjectResult("Access Denied")
                            {
                                StatusCode = 401
                            };
                            base.OnActionExecuting(context);
                            context.HttpContext.Items.Remove(uniqueReqID);
                        }
                    }
                }

                if (method != "Login" && method != "RefreshToken" && method != "Decrypt" && method != "SendEmail" && method != "SendForgotUserIDPassword" && method != "KioskLogin" && method != "ValidateKiosk")
                {
                    bool isValid = HttpContextExtentions.TokenVerification(context.HttpContext, portSessionID, token);
                    if (!isValid)
                    {
                        string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == token).Value;
                        string decryptedPortSessionID = "";
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                        {
                            decryptedPortSessionID = aesEncrypt.ToDec(portSessionID.ToString());
                        }
                        int statusCode = 401;
                        string urlPath = "/api/" + controller + "/" + method;
                        var message = LogService.AddActivityLog(urlPath, request, decryptedPortSessionID, token, statusCode, "");
                        context.Result = new ObjectResult(message.Item2)
                        {
                            StatusCode = 401
                        };
                        base.OnActionExecuting(context);
                        context.HttpContext.Items.Remove(uniqueReqID);
                    }
                }
            }
            else
            {
                context.Result = new UnauthorizedResult();
            }
        }
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            var uniqueReqID = context.HttpContext.Request.Headers["UniqueReqID"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(uniqueReqID))
            {
                if (!context.ModelState.IsValid)
                {
                    context.Result = new BadRequestObjectResult(context.ModelState);
                }
                base.OnActionExecuted(context);
                var controller = context.RouteData.Values["controller"].ToString();
                var method = context.RouteData.Values["action"].ToString();
                long statusCode = Convert.ToInt64((context.Result as IStatusCodeActionResult)?.StatusCode);
                string urlPath = "/api/" + controller + "/" + method;
                var dictionary = context.HttpContext.Items[uniqueReqID];
                var reqParam = JsonConvert.DeserializeObject<dynamic>(dictionary.ToString());
                string request = reqParam.ToString();
                context.HttpContext.Items.Remove(uniqueReqID);

                //For Login Call
                if (method == "Login")
                {
                    var result = context.Result as ObjectResult;
                    var value = result.Value;
                    var dicJsonObject = JsonConvert.SerializeObject(value);
                    var responseParams = JsonConvert.DeserializeObject<dynamic>(dicJsonObject.ToString());
                    string resMessage = responseParams.Message;
                    string loggedInSameBrowser = responseParams.LoggedInSameBrowser;

                    if (string.Equals(resMessage, "SUCCESS"))
                    {
                        if (string.Equals(loggedInSameBrowser, "N"))
                        {
                            string token = responseParams.Token;
                            string resPortalSessionID = responseParams.PortSessionID;
                            string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == token).Value;
                            string decryptedPortSessionID = "";
                            using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                            {
                                decryptedPortSessionID = aesEncrypt.ToDec(resPortalSessionID.ToString());
                            }
                            var message = LogService.AddActivityLog(urlPath, request, decryptedPortSessionID, token, statusCode, "");
                        }
                    }
                }

                // For Refresh token call
                else if (method == "RefreshToken")
                {
                    var result = context.Result as ObjectResult;
                    if (result != null)
                    {
                        string token = result.Value.ToString();
                        string portSessionID = reqParam.PortSessionID;
                        string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == token).Value;
                        string decryptedPortSessionID = "";
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                        {
                            decryptedPortSessionID = aesEncrypt.ToDec(portSessionID.ToString());
                        }
                        var message = LogService.AddActivityLog(urlPath, request, decryptedPortSessionID, token, statusCode, "");
                    }
                }
                else if (method == "ValidateKiosk")
                {
                    return;
                }

                // For Logout call
                else if (method == "Logout" || method == "Decrypt" || method == "SendEmail" || method == "SendForgotUserIDPassword")
                {
                    return;
                }

                // For canUserAccessMenu call
                else if (method == "CanUserAccessMenu")
                {
                    string token = reqParam.Token;
                    string portSessionID = reqParam.PortSessionID;
                    var result = context.Result as ObjectResult;
                    if (result != null)
                    {
                        var response = result.Value;
                        if (string.Equals(response, "Y"))
                        {
                            statusCode = 200;
                        }
                        else
                        {
                            statusCode = 401;
                        }
                    }
                    string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == token).Value;
                    string decryptedPortSessionID = "";
                    using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                    {
                        decryptedPortSessionID = aesEncrypt.ToDec(portSessionID.ToString());
                    }
                    var message = LogService.AddActivityLog(urlPath, request, decryptedPortSessionID, token, statusCode, "");
                }

                //For Common Call
                else
                {
                    string token = reqParam.Token;
                    string portSessionID = reqParam.PortSessionID;
                    if (!string.IsNullOrWhiteSpace(token))
                    {
                        string encryptKey = StaticValues.tokenList.FirstOrDefault(x => x.Key == token).Value;
                        if (!string.IsNullOrWhiteSpace(encryptKey))
                        {
                            string decryptedPortSessionID = "";
                            using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, token))
                            {
                                decryptedPortSessionID = aesEncrypt.ToDec(portSessionID.ToString());
                            }
                            string errorMessage = "";
                            if (statusCode == 400 || statusCode == 406 || statusCode == 500)
                            {
                                var result = context.Result as ObjectResult;
                                if (result != null)
                                {
                                    if (statusCode == 400)
                                    {
                                        var value = result.Value;
                                        errorMessage = JsonConvert.SerializeObject(value);
                                    }
                                    else if (statusCode == 406 || statusCode == 500)
                                    {
                                        errorMessage = result.Value.ToString();
                                    }
                                }
                            }
                            var message = LogService.AddActivityLog(urlPath, request, decryptedPortSessionID, token, statusCode, errorMessage);
                            if (statusCode == 400)
                            {
                                context.Result = new ObjectResult(message.Item2)
                                {
                                    StatusCode = 400
                                };
                            }
                            else if (statusCode == 401)
                            {
                                context.Result = new ObjectResult(message.Item2)
                                {
                                    StatusCode = 401
                                };
                            }
                            else if (statusCode == 500)
                            {
                                context.Result = new ObjectResult(message.Item2)
                                {
                                    StatusCode = 500
                                };
                            }
                        }
                    }
                }
            }
            else
            {
                context.Result = new UnauthorizedResult();
            }
        }
    }
}