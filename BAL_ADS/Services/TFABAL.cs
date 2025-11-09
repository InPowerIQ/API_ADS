using DAL_ADS.Helpers;
using DAL_ADS.Models;
using DAL_ADS.Services;

namespace BAL_ADS.Services
{
    public class TFABAL : ITFABAL
    {
        private TFADAL _tfaDAL;

        public TFABAL()
        {
            _tfaDAL = new TFADAL();
        }

        public Tuple<string, IEnumerable<DtoTFADeliveryDetailsOutModel>> GetTFADeliveryDetails(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _tfaDAL.GetTFADeliveryDetails(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoTFASendAccessCodeOutModel> SendTFAAccessCode(DtoTFASendAccessCodeInModel dtoTFASendAccessCodeInModel)
        {
            try
            {
                return _tfaDAL.SendTFAAccessCode(dtoTFASendAccessCodeInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoTFASendAccessCodeInModel.Token);
                return null;
            }
        }
        public Tuple<string, DtoTFAVerifyAccessCodeOutModel> VerifyTFAAccessCode(DtoTFAVerifySendAccessCodeInModel dtoTFAVerifySendAccessCodeInModel)
        {
            try
            {
                return _tfaDAL.VerifyTFAAccessCode(dtoTFAVerifySendAccessCodeInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoTFAVerifySendAccessCodeInModel.Token);
                return null;
            }
        }

        public Tuple<string, DtoTFAVerifyAccessCodeOutModel> VerifyTFATrustDevice(DtoTFATrustDeviceInModel dtoTFATrustDeviceInModel)
        {
            try
            {
                return _tfaDAL.VerifyTFATrustDevice(dtoTFATrustDeviceInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoTFATrustDeviceInModel.Token);
                return null;
            }
        }
    }
}
