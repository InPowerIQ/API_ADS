/*--------------------------------------------------------------------------------------------------------------------------
Who                                 When                What
----------------------------------------------------------------------------------------------------------------------------
Vignesh AB                          09-APR-2024         Initial.
Vignesh AB                          27-Jan-2025         For database split ( API_CORP to API_ADS ).
--------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.Models;

namespace BAL_ADS.Services
{
    public interface IADSNewUserRegistrationBAL
    {
        Tuple<string, IEnumerable<DtoGetNewStudentOutModel>>? GetNewStudent(DtoGetNewStudentInModel dtoGetNewStudentInModel);
        Tuple<string, string>? ManageAdsNewUserSendInvite(DtoManageAdsNewUserSendInviteInModel dtoManageAdsNewUserSendInviteInModel);
    }
}
