/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Theepanraj S                        	22-JAN-2025              		   Initial
                    
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_ADS.Helpers;
using DAL_ADS.Models;
using DAL_ADS.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL_ADS.Services
{
    public class LoginCredentialBAL : ILoginCredentialBAL
    {
        private LoginCredentialDAL _loginCredentialDAL;

        public LoginCredentialBAL()
        {
            _loginCredentialDAL = new LoginCredentialDAL();
        }

        public string SendForgotUserIDPassword(DtoSendForgotUserIDPasswordInModel dtoSendForgotUserIDPasswordInModel,
            string ipAddress, string sourceAppName, string aspSessionID, string browserID, string userAgent, string deviceType, string pwdpvtkey)
        {
            try
            {
                return _loginCredentialDAL.SendForgotUserIDPassword(dtoSendForgotUserIDPasswordInModel,
                            ipAddress, sourceAppName, aspSessionID, browserID, userAgent, deviceType, pwdpvtkey);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
