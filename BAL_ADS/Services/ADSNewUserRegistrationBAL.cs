/*--------------------------------------------------------------------------------------------------------------------------
Who                                 When                What
----------------------------------------------------------------------------------------------------------------------------
Vignesh AB                          09-APR-2024         Initial.
Vignesh AB                          27-Jan-2025         For database split ( API_CORP to API_ADS ).
--------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.Helpers;
using DAL_ADS.Models;
using DAL_ADS.Services;

namespace BAL_ADS.Services
{
    public class ADSNewUserRegistrationBAL : IADSNewUserRegistrationBAL
    {
        private readonly ADSNewUserRegistrationDAL _adsNewUserRegistrationDAL;

        public ADSNewUserRegistrationBAL()
        {
            _adsNewUserRegistrationDAL = new ADSNewUserRegistrationDAL();
        }

        public Tuple<string, IEnumerable<DtoGetNewStudentOutModel>>? GetNewStudent(DtoGetNewStudentInModel dtoGetNewStudentInModel)
        {
            try
            {
                return _adsNewUserRegistrationDAL.GetNewStudent(dtoGetNewStudentInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetNewStudentInModel.Token);
                return null;
            }
        }
        public Tuple<string, string>? ManageAdsNewUserSendInvite(DtoManageAdsNewUserSendInviteInModel dtoManageAdsNewUserSendInviteInModel)
        {
            try
            {
                return _adsNewUserRegistrationDAL.ManageAdsNewUserSendInvite(dtoManageAdsNewUserSendInviteInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoManageAdsNewUserSendInviteInModel.Token);
                return null;
            }
        }
    }
}
