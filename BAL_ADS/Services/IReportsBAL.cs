/*--------------------------------------------------------------------------------------------------------------------------------------------
Who                             When What 
----------------------------------------------------------------------------------------------------------------------------------------------
Arun Pandian S                  29-JUN-2023         Initial check-in for multiplesites
Vignesh AB                      21-MAY-2024         Removed blob_dir used methods                 
---------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.Models;

namespace BAL_ADS.Services
{
    public interface IReportsBAL
    {      
        DtoBOTelerikReportOutModel RunBOReport(DtoBOTelerikReportInModel dtoBOTelerikReportInModel);
    }
}
