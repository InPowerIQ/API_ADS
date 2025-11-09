/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Manoj Britto A                       	29-Jul-2023              		   Initial
Govind M      
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using DAL_ADS.Helpers;
using DAL_ADS.Models;
using DAL_ADS.Services;

namespace BAL_ADS.Services
{
    public class DashboardWidgetBAL: IDashboardWidgetBAL
    {

        private DashboardWidgetDAL _dashboardWidgetDAL;

        public DashboardWidgetBAL()
        {
            _dashboardWidgetDAL = new DashboardWidgetDAL();
        }

        #region Dashboard Get Widget and TableChart
        public Tuple<string, IEnumerable<DtoGetDashboardOutModel>> GetWidget(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _dashboardWidgetDAL.GetWidget(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null; ;
            }
        }

        public Tuple<string, IEnumerable<DtoGetDashboardCustomizeOutModel>> GetCustWidget(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _dashboardWidgetDAL.GetCustWidget(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null; ;
            }
        }      

        public Tuple<string, IEnumerable<DtoGetDashboardCalenderOutModel>> GetCalenderEvents(DtoGetDashboardCalenderInModel dtoGetDshbordCalenderInModel)
        {
            try
            {
                return _dashboardWidgetDAL.GetCalenderEvents(dtoGetDshbordCalenderInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetDshbordCalenderInModel.Token);
                return null; ;
            }
        }

        public Tuple<string, IEnumerable<DtoGetDashboardCalenderItemsOutModel>> GetCalenderItems(DtoGetDashboardCalenderInModel dtoGetDshbordCalenderInModel)
        {
            try
            {
                return _dashboardWidgetDAL.GetCalenderItems(dtoGetDshbordCalenderInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetDshbordCalenderInModel.Token);
                return null; ;
            }
        }

        public string CalenderItemsSave(DtoDashboardCalenderInModel dtoDashbordCalenderInModel)
        {
            try
            {
                return _dashboardWidgetDAL.CalenderItemsSave(dtoDashbordCalenderInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDashbordCalenderInModel.Token);
                return null; ;
            }
        }

        public string RefreshFlag(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _dashboardWidgetDAL.RefreshFlag(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null; ;
            }
        }
        #endregion 

        #region Customize Dashboard
        public string GetDashBoardResetToDefault(DtoDashboardResetToDefaultInModel dtoDashboardResetToDefault)
        {
            try
            {
                return _dashboardWidgetDAL.GetDashBoardResetToDefault(dtoDashboardResetToDefault);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDashboardResetToDefault.Token);
                return null; ;
            }
        }

        public string SaveCustomizeWidget(DtoDashboardCustomizeInModel dtoDashbordCustomizeInModel)
        {
            try
            {
                return _dashboardWidgetDAL.SaveCustomizeWidget(dtoDashbordCustomizeInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDashbordCustomizeInModel.Token);
                return null; ;
            }
        }
        #endregion

        #region GetAdminNews

        public Tuple<string, IEnumerable<DtoGetAdminNewsOutModel>> GetAdminNews(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _dashboardWidgetDAL.GetAdminNews(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null; ;
            }
        }

        #endregion

        #region Menu
        public Tuple<string, IEnumerable<DtoGetADSMenuOutModel>> GetMenu(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                return _dashboardWidgetDAL.GetMenu(dtoBaseInModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion
    }
}
