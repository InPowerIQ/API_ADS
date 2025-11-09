/* --------------------------------------------------------------------------------------------------------------------------------------------------------
    Who                                 When                What
----------------------------------------------------------------------------------------------------------------------------------------------------------
    Padmanaban R                        12-JUN-2023         Initial.
--------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_ADS.Models;

namespace BAL_ADS.Services
{
    #region PII Key Generation
    public interface IPIIAPIKeyGenBAL
    {
        Tuple<string, PIIAPIKeyOutModel> PiiApiKeyGen(PIIBrowKeyInModel pIIBrowKeyInModel, string PIIEncPvtKey);
    }
    #endregion
}
