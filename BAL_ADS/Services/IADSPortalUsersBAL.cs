/*--------------------------------------------------------------------------------------------------------------------------
Who                                     When                What 
----------------------------------------------------------------------------------------------------------------------------
Theo , Vignesh AB                       11-APR-2023         Initial
Vignesh AB                              24-MAY-2024         Made changes for contact info update  
Vignesh AB                              02-AUG-2024         Added UnlockSelfRegLink method
Vignesh AB                              27-Jan-2025         For database split ( API_CORP to API_ADS ).
----------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.Models;

namespace BAL_ADS.Services
{
    public interface IADSPortalUsersBAL
    {
        Tuple<string, IEnumerable<DtoADSPortalUsersOutModel>> GetADSPortalUsers(DtoADSPortalUsersInModel dtoBaseInModel);
        Tuple<string, string> CreateADSPortalUserContact(DtoInsertADSPortalUserInModel dtoInsertADSPortalUserInModel);
        string DeleteADSPortalUserContact(DtoDeleteADSPortalUserInModel dtoDeleteADSPortalUserInModel);
        string UnLockADSPortalUser(DtoUnLockADSPortalUserInModel dtoUnLockADSPortalUserInModel);
        string ActivateDeActiveADSPortalUser(DtoActivateDeAactiveADSPortalUserInModel dtoActivateDeAactiveADSPortalUserInModel);
        string SendADSPortalUserInvite(DtoSendADSPortalUserInviteInModel dtoSendADSPortalUserInviteInModel);
        Tuple<string, DtoGetUserExistContactOutModel> GetUserExistContact(DtoGetUserExistContactInModel dtoGetUserExistContactInModel);
        public string UnlockSelfRegLink(DtoUnlockSelfRegLinkInModel dtoUnlockSelfRegLinkInModel);
    }
}
