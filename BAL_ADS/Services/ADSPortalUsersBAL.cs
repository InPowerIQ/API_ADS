/*----------------------------------------------------------------------------------------------------------------------
Who                                 When                What 
------------------------------------------------------------------------------------------------------------------------
Theo , Vignesh AB                   11-APR-2023         Initial
Vignesh AB                          24-MAY-2024         Made changes for contact info update              
Vignesh AB                          02-AUG-2024         Added UnlockSelfRegLink method
Vignesh AB                          27-Jan-2025         For database split ( API_CORP to API_ADS ).
------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.Helpers;
using DAL_ADS.Models;
using DAL_ADS.Services;

namespace BAL_ADS.Services
{
    public class ADSPortalUsersBAL : IADSPortalUsersBAL
    {
        private ADSPortalUsersDAL _aDSPortalUsersDAL;
        public ADSPortalUsersBAL()
        {
            _aDSPortalUsersDAL = new ADSPortalUsersDAL();
        }

        public Tuple<string, IEnumerable<DtoADSPortalUsersOutModel>> GetADSPortalUsers(DtoADSPortalUsersInModel dtoBaseInModel)
        {
            try
            {
                return _aDSPortalUsersDAL.GetADSPortalUsers(dtoBaseInModel);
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
                return _aDSPortalUsersDAL.CreateADSPortalUserContact(dtoInsertADSPortalUserInModel);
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

                return _aDSPortalUsersDAL.DeleteADSPortalUserContact(dtoDeleteADSPortalUserInModel);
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

                return _aDSPortalUsersDAL.UnLockADSPortalUser(dtoUnLockADSPortalUserInModel);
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

                return _aDSPortalUsersDAL.ActivateDeActiveADSPortalUser(dtoActivateDeAactiveADSPortalUserInModel);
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
                return _aDSPortalUsersDAL.SendADSPortalUserInvite(dtoSendADSPortalUserInviteInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSendADSPortalUserInviteInModel.Token);
                return null;
            }
        }
        public Tuple<string, DtoGetUserExistContactOutModel> GetUserExistContact(DtoGetUserExistContactInModel dtoGetUserExistContactInModel)
        {
            try
            {
                return _aDSPortalUsersDAL.GetUserExistContact(dtoGetUserExistContactInModel);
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
                return _aDSPortalUsersDAL.UnlockSelfRegLink(dtoUnlockSelfRegLinkInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoUnlockSelfRegLinkInModel.Token);
                return null;
            }

        }
    }
}
