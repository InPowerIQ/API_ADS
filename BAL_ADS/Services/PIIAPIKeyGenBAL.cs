/* --------------------------------------------------------------------------------------------------------------------------------------------------------
    Who                                 When                What
----------------------------------------------------------------------------------------------------------------------------------------------------------
    Padmanaban R                        12-JUN-2023         Initial.
--------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.Helpers;
using DAL_ADS.Models;
using DAL_ADS.Services;

namespace BAL_ADS.Services
{
    public class PIIAPIKeyGenBAL : IPIIAPIKeyGenBAL
    {
        private PIIAPIKeyGenDAL pIIAPIKeyGenDAL;

        public PIIAPIKeyGenBAL()
        {
            pIIAPIKeyGenDAL = new PIIAPIKeyGenDAL();
        }
        #region PII Key Generation
        public Tuple<string, PIIAPIKeyOutModel> PiiApiKeyGen(PIIBrowKeyInModel pIIBrowKeyInModel, string PIIEncPvtKey)
        {
            try
            {
                return pIIAPIKeyGenDAL.PiiApiKeyGen(pIIBrowKeyInModel, PIIEncPvtKey);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, pIIBrowKeyInModel.Token);
                return null;
            }
        }
        #endregion
    }
}
