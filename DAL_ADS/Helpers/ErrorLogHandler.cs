/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Dinesh Kumar M                      26-Mar-2024              		    Initial - To Log the Error in IIS Server
         
Dinesh Kumar M                      24-Dec-2024                         Modified Hex Converts method for Encryption and Added Logs for Encrypt, Decrypt Errors.

------------------------------------------------------------------------------------------------------------------------------------------------------*/

using System.Diagnostics;

namespace DAL_ADS.Helpers
{
    public static class ErrorLogHandler
    {
        public static void LogErrorForLoginException(Exception ex , string userName , string ssoKey)
        {
            string filepath = GetLogFilePath();
            filepath = filepath + "/" + DateTime.Now.ToString("MM-dd-yyyy-HH") + "_ErrorLog.txt";   //Text File Name
            if (!File.Exists(filepath))
            {
                File.Create(filepath).Dispose();
            }

            StackTrace stackTrace = new(ex, true);
            var st = stackTrace.GetFrames()[stackTrace.FrameCount - 1];

            StreamWriter streamWriter = File.AppendText(filepath);
            string message = string.Format("DateTime: {0}", GetDateAndTime());
            message += Environment.NewLine;
            message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
            message += Environment.NewLine;

            message += string.Format("UserName: {0}", userName);
            message += Environment.NewLine;
            message += string.Format("SSOKey: {0}", ssoKey);
            message += Environment.NewLine;
            message += string.Format("ControllerName: {0}", st.GetMethod().DeclaringType.Name);
            message += Environment.NewLine;
            message += string.Format("MethodName: {0}", st.GetMethod().Name);
            message += Environment.NewLine;
            message += string.Format("ErrorlineNo: {0}", "Line: " + st.GetFileLineNumber());
            message += Environment.NewLine;
            message += string.Format("ErrorMessage: {0}", ex.GetType().Name.ToString());
            message += Environment.NewLine;
            message += string.Format("ExtType: {0}", ex.GetType().Name.ToString());
            message += Environment.NewLine;
            message += string.Format("Message: {0}", ex.Message);

            if (ex.InnerException != null)
            {
                message += Environment.NewLine;
                message += string.Format("InnerExceptionMessage: {0}", ConcatenateExceptionMessages(ex.InnerException));
            }

            message += Environment.NewLine;
            message += string.Format("StackTrace: {0}", ex.StackTrace);
            message += Environment.NewLine;
            message += string.Format("Source: {0}", ex.Source);
            message += Environment.NewLine;
            message += string.Format("TargetSite: {0}", ex.TargetSite.ToString());
            message += Environment.NewLine;
            message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
            message += Environment.NewLine;
            streamWriter.WriteLine(message);
            streamWriter.Flush();
            streamWriter.Close();
        }

        public static void LogErrorForLogin(string controllerName , string methodName , string userName, string ssoKey , string response )
        {
            string filepath = GetLogFilePath();
            filepath = filepath + "/" + DateTime.Now.ToString("MM-dd-yyyy-HH") + "_ErrorLog.txt";   //Text File Name
            if (!File.Exists(filepath))
            {
                File.Create(filepath).Dispose();
            }

            StreamWriter streamWriter = File.AppendText(filepath);
            string message = string.Format("DateTime: {0}", GetDateAndTime());
            message += Environment.NewLine;
            message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
            message += Environment.NewLine;

            message += string.Format("UserName: {0}", userName);
            message += Environment.NewLine;
            message += string.Format("SSOKey: {0}", ssoKey);
            message += Environment.NewLine;
            message += string.Format("ControllerName: {0}", controllerName);
            message += Environment.NewLine;
            message += string.Format("MethodName: {0}", methodName);
            message += Environment.NewLine;
            message += string.Format("Message: {0}", response);
            message += Environment.NewLine;

            message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
            message += Environment.NewLine;
            streamWriter.WriteLine(message);
            streamWriter.Flush();
            streamWriter.Close();
        }

        public static void LogForEncryptionNonHex(string controllerName, string methodName, string plainValue, string encryptedValue )
        {
            string filepath = GetLogFilePath();
            filepath = filepath + "/" + DateTime.Now.ToString("MM-dd-yyyy-HH") + "_ErrorLog.txt";   //Text File Name
            if (!File.Exists(filepath))
            {
                File.Create(filepath).Dispose();
            }

            StreamWriter streamWriter = File.AppendText(filepath);
            string message = string.Format("DateTime: {0}", GetDateAndTime());
            message += Environment.NewLine;
            message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
            message += Environment.NewLine;

            message += string.Format("ControllerName: {0}", controllerName);
            message += Environment.NewLine;
            message += string.Format("MethodName: {0}", methodName);
            message += Environment.NewLine;
            message += string.Format("PlainValue: {0}", plainValue);
            message += Environment.NewLine;
            message += string.Format("Encrypted Value: {0}", encryptedValue);
            message += Environment.NewLine;
            message += string.Format("Error: Includes characters that are not valid in hexadecimal during encryption");
            message += Environment.NewLine;

            message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
            message += Environment.NewLine;
            streamWriter.WriteLine(message);
            streamWriter.Flush();
            streamWriter.Close();
        }

        public static void LogErrorForLoginCredentialException(Exception ex, string ContactType, string ContactInfo , string RequestingUrl)
        {
            string filepath = GetLogFilePath();
            filepath = filepath + "/" + DateTime.Now.ToString("MM-dd-yyyy-HH") + "_ErrorLog.txt";   //Text File Name
            if (!File.Exists(filepath))
            {
                File.Create(filepath).Dispose();
            }

            StackTrace stackTrace = new(ex, true);
            var st = stackTrace.GetFrames()[stackTrace.FrameCount - 1];

            StreamWriter streamWriter = File.AppendText(filepath);
            string message = string.Format("DateTime: {0}", GetDateAndTime());
            message += Environment.NewLine;
            message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
            message += Environment.NewLine;

            message += string.Format("ContactType: {0}", ContactType);
            message += Environment.NewLine;
            message += string.Format("ContactInfo: {0}", ContactInfo);
            message += Environment.NewLine;
            message += string.Format("RequestingUrl: {0}", RequestingUrl);
            message += Environment.NewLine;
            message += string.Format("ControllerName: {0}", st.GetMethod().DeclaringType.Name);
            message += Environment.NewLine;
            message += string.Format("MethodName: {0}", st.GetMethod().Name);
            message += Environment.NewLine;
            message += string.Format("ErrorlineNo: {0}", "Line: " + st.GetFileLineNumber());
            message += Environment.NewLine;
            message += string.Format("ErrorMessage: {0}", ex.GetType().Name.ToString());
            message += Environment.NewLine;
            message += string.Format("ExtType: {0}", ex.GetType().Name.ToString());
            message += Environment.NewLine;
            message += string.Format("Message: {0}", ex.Message);

            if (ex.InnerException != null)
            {
                message += Environment.NewLine;
                message += string.Format("InnerExceptionMessage: {0}", ConcatenateExceptionMessages(ex.InnerException));
            }

            message += Environment.NewLine;
            message += string.Format("StackTrace: {0}", ex.StackTrace);
            message += Environment.NewLine;
            message += string.Format("Source: {0}", ex.Source);
            message += Environment.NewLine;
            message += string.Format("TargetSite: {0}", ex.TargetSite.ToString());
            message += Environment.NewLine;
            message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
            message += Environment.NewLine;
            streamWriter.WriteLine(message);
            streamWriter.Flush();
            streamWriter.Close();
        }

        public static void LogErrorForLoginCredential(string controllerName, string methodName, string ContactType, string ContactInfo, string RequestingUrl, string response)
        {
            string filepath = GetLogFilePath();
            filepath = filepath + "/" + DateTime.Now.ToString("MM-dd-yyyy-HH") + "_ErrorLog.txt";   //Text File Name
            if (!File.Exists(filepath))
            {
                File.Create(filepath).Dispose();
            }

            StreamWriter streamWriter = File.AppendText(filepath);
            string message = string.Format("DateTime: {0}", GetDateAndTime());
            message += Environment.NewLine;
            message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
            message += Environment.NewLine;

            message += string.Format("ContactType: {0}", ContactType);
            message += Environment.NewLine;
            message += string.Format("ContactInfo: {0}", ContactInfo);
            message += Environment.NewLine;
            message += string.Format("RequestingUrl: {0}", RequestingUrl);
            message += Environment.NewLine;
            message += string.Format("ControllerName: {0}", controllerName);
            message += Environment.NewLine;
            message += string.Format("MethodName: {0}", methodName);
            message += Environment.NewLine;
            message += string.Format("Message: {0}", response);
            message += Environment.NewLine;

            message += "-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------";
            message += Environment.NewLine;
            streamWriter.WriteLine(message);
            streamWriter.Flush();
            streamWriter.Close();
        }

        private static string ConcatenateExceptionMessages(Exception ex)
        {
            string fullMessage = ex.Message;
            Exception innerEx = ex.InnerException;

            while (innerEx != null)
            {
                fullMessage += " --> " + innerEx.Message;
                innerEx = innerEx.InnerException;
            }

            return fullMessage;
        }

        private static string GetDateAndTime()
        {
            string output = string.Empty;
            string timeZoneName = TimeZone.CurrentTimeZone.StandardName;
            string[] timeZoneWords = timeZoneName.Split(' ');
            foreach (string timeZoneWord in timeZoneWords)
            {
                if (timeZoneWord[0] != '(')
                    output += timeZoneWord[0];
                else
                    output += timeZoneWord;
            }
            return DateTime.Now + " " + output;
        }

        private static string GetLogFilePath()
        {
            string serverName = Environment.MachineName;
            string siteName = BusinessConstants.applicationName;
            string filepath = Path.Combine(@"E:\ErrorLogs\" + serverName + "/" + siteName + "_ErrorLogs/" + DateTime.Today.ToString("MM-dd-yyyy"));
            if (!Directory.Exists(filepath))
            {
                try
                {
                    Directory.CreateDirectory(filepath);
                }
                catch
                {
                    // If creating directory on E drive fails, try creating on D drive
                    filepath = Path.Combine(@"D:\ErrorLogs\" + serverName + "/" + siteName + "_ErrorLogs/" + DateTime.Today.ToString("MM-dd-yyyy"));

                    if (!Directory.Exists(filepath))
                    {
                        try
                        {
                            Directory.CreateDirectory(filepath);
                        }
                        catch
                        {
                            // If creating directory on D drive fails, create on C drive
                            filepath = Path.Combine(@"C:\ErrorLogs\" + serverName + "/" + siteName + "_ErrorLogs/" + DateTime.Today.ToString("MM-dd-yyyy"));

                            if (!Directory.Exists(filepath))
                            {
                                Directory.CreateDirectory(filepath);
                            }
                        }
                    }
                }
            }
            return filepath;
        }
    }
}