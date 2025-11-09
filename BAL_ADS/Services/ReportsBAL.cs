/*--------------------------------------------------------------------------------------------------------------------------------------------
Who                             When What 
----------------------------------------------------------------------------------------------------------------------------------------------
Arun Pandian S                  29-JUN-2023         Initial check-in for multiplesites
Vignesh AB                      21-MAY-2024         Removed blob_dir used methods                 
---------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.Helpers;
using DAL_ADS.Models;
using DAL_ADS.Services;

namespace BAL_ADS.Services
{
    public class ReportsBAL : IReportsBAL
    {
        private ReportsDAL _reportsDAL;
        public ReportsBAL()
        {
            _reportsDAL = new ReportsDAL();
        }

        public DtoBOTelerikReportOutModel RunBOReport(DtoBOTelerikReportInModel dtoBOTelerikReportInModel)
        {
            try
            {
                return _reportsDAL.RunBOReport(dtoBOTelerikReportInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBOTelerikReportInModel.Token);
                return null;
            }

        }

    }
}
