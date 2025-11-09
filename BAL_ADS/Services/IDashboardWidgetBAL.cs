/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Manoj Britto A                       	29-Jul-2023              		   Initial
Govind M           

Dinesh Kumar M                       	27-Mar-2024              		   Model Attribute change from OrchrStringLength to StringLength for OutModels
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.Models;

namespace BAL_ADS.Services
{
    public interface IDashboardWidgetBAL
    {
        #region Dashboard
        Tuple<string, IEnumerable<DtoGetDashboardOutModel>> GetWidget(DtoBaseInModel dtoBaseInModel);       
        Tuple<string, IEnumerable<DtoGetDashboardCalenderOutModel>> GetCalenderEvents(DtoGetDashboardCalenderInModel dtoGetDshbordCalenderInModel);
        Tuple<string, IEnumerable<DtoGetDashboardCalenderItemsOutModel>> GetCalenderItems(DtoGetDashboardCalenderInModel dtoGetDshbordCalenderInModel);
        string CalenderItemsSave(DtoDashboardCalenderInModel dtoDashbordCalenderInModel);
        string RefreshFlag(DtoBaseInModel dtoBaseInModel);
        #endregion

        #region Customize Dashboard
        Tuple<string, IEnumerable<DtoGetDashboardCustomizeOutModel>> GetCustWidget(DtoBaseInModel dtoBaseInModel);
        string GetDashBoardResetToDefault(DtoDashboardResetToDefaultInModel dtoBaseInModel);
        string SaveCustomizeWidget(DtoDashboardCustomizeInModel dtoDashbordCustomizeInModel);
        #endregion

        #region GetAdminNews

        Tuple<string, IEnumerable<DtoGetAdminNewsOutModel>> GetAdminNews(DtoBaseInModel dtoBaseInModel);

        #endregion

        #region Menu
        Tuple<string, IEnumerable<DtoGetADSMenuOutModel>> GetMenu(DtoBaseInModel dtoBaseInModel);
        #endregion
    }
}
