/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Theepanraj S                        	22-JAN-2025              		   Initial
                    
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_ADS.Models;

namespace BAL_ADS.Services
{
    public interface ILoginCredentialBAL
    {
        string SendForgotUserIDPassword(DtoSendForgotUserIDPasswordInModel dtoSendForgotUserIDPasswordInModel,
   string ipAddress, string sourceAppName, string aspSessionID, string browserID, string userAgent, string deviceType, string pwdpvtkey);

    }
}
