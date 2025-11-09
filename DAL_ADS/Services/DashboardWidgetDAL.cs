/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Manoj Britto A                       	29-Jul-2023              		   Initial
Govind M                
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using DAL_ADS.AES_Service;
using DAL_ADS.Helpers;
using DAL_ADS.Models;
using DAL_ADS.OracleConnectionServices;
using Oracle.ManagedDataAccess.Client;
using System.Collections.ObjectModel;
using System.Data;

namespace DAL_ADS.Services
{
    public class DashboardWidgetDAL
    {
        #region Dashboard Get Widget and TableChart
        public Tuple<string, IEnumerable<DtoGetDashboardOutModel>> GetWidget(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                string message = "";
                ICollection<DtoGetDashboardOutModel> dtoGetDashboardOutModel = new Collection<DtoGetDashboardOutModel>();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ADS_WIDGET, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetDashboardOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                               select new DtoGetDashboardOutModel()
                                                               {
                                                                   WidConID = dr["wid_con_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["wid_con_id"].ToString()),
                                                                   ContDesc = dr["cont_desc"].ToString(),
                                                                   ContSeq = dr["cont_seq"] == DBNull.Value ? 0 : Convert.ToInt64(dr["cont_seq"].ToString()),
                                                                   ItemDesc = dr["item_desc"].ToString(),
                                                                   WidItemID = dr["wid_item_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["wid_item_id"].ToString()),
                                                                   ItemSeq = dr["item_seq"] == DBNull.Value ? 0 : Convert.ToInt64(dr["item_seq"].ToString()),
                                                                   MenuAction = dr["menu_action"].ToString(),
                                                                   DefaultFlag = dr["default_flag"].ToString(),
                                                                   ItemCustomizeFlag = dr["item_customize_flag"].ToString(),
                                                                   ContCustomizeFlag = dr["cont_customize_flag"].ToString(),
                                                                   Icon = dr["icon"].ToString(),
                                                                   CondLinkCnt = dr["cond_lnk_cnt"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["cond_lnk_cnt"].ToString()),
                                                                   WidItemCode = dr["wid_item_code"].ToString(),
                                                                   ControllerName = dr["controller_name"].ToString(),
                                                                   ActionName = dr["action_name"].ToString(),
                                                                   ApplicationName = dr["application_name"].ToString(),
                                                                   BoCoreFlag = dr["bo_core_flag"].ToString()

                                                               }).ToList();
                                }
                                return new Tuple<string, IEnumerable<DtoGetDashboardOutModel>>(message, dtoGetDashboardOutModel);
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetDashboardOutModel>>(message, dtoGetDashboardOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }   
        public Tuple<string, IEnumerable<DtoGetDashboardCalenderOutModel>> GetCalenderEvents(DtoGetDashboardCalenderInModel dtoGetDshbordCalenderInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoGetDshbordCalenderInModel.Token);
                string message = "";
                ICollection<DtoGetDashboardCalenderOutModel> dtoGetDshbordCalenderOutModel = new Collection<DtoGetDashboardCalenderOutModel>();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetDshbordCalenderInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ADS_CAL_EVENTS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetDshbordCalenderInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_CAL_DATE", OracleDbType.Varchar2).Value = dtoGetDshbordCalenderInModel.CalDate;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetDshbordCalenderOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                     select new DtoGetDashboardCalenderOutModel()
                                                                     {
                                                                         ItemDesc = dr["item_Desc"].ToString(),
                                                                         WidItemID = dr["wid_Item_ID"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["wid_Item_ID"].ToString()),
                                                                         DefaultFlag = dr["default_Flag"].ToString(),
                                                                         LegendColor = dr["legend_Color"].ToString()
                                                                     }).ToList();
                                }
                                //return new Tuple<string, IEnumerable<DtoGetDshbordCalenderOutModel>>(message, dtoGetDshbordCalenderOutModel);
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetDashboardCalenderOutModel>>(message, dtoGetDshbordCalenderOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetDshbordCalenderInModel.Token);
                return null;
            }
        }
        public Tuple<string, IEnumerable<DtoGetDashboardCalenderItemsOutModel>> GetCalenderItems(DtoGetDashboardCalenderInModel dtoGetDshbordCalenderInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoGetDshbordCalenderInModel.Token);
                string message = "";
                ICollection<DtoGetDashboardCalenderItemsOutModel> dtoGetDshbordCalenderItemsOutModel = new Collection<DtoGetDashboardCalenderItemsOutModel>();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetDshbordCalenderInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ADS_CAL_ITEMS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetDshbordCalenderInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_CAL_DATE", OracleDbType.Varchar2).Value = dtoGetDshbordCalenderInModel.CalDate;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetDshbordCalenderItemsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                          select new DtoGetDashboardCalenderItemsOutModel()
                                                                          {
                                                                              ItemDesc = dr["item_Desc"].ToString(),
                                                                              WidItemID = dr["wid_Item_ID"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["wid_Item_ID"].ToString()),
                                                                              DefaultFlag = dr["default_Flag"].ToString(),
                                                                              LegendColor = dr["legend_Color"].ToString(),
                                                                              CalendarDate = dr["calendar_Date"] == DBNull.Value ? null : Convert.ToDateTime(dr["calendar_Date"].ToString()),
                                                                              CalDesc = dr["Description"].ToString()
                                                                          }).ToList();
                                }
                                //return new Tuple<string, IEnumerable<DtoGetDshbordCalenderItemsOutModel>>(message, dtoGetDshbordCalenderItemsOutModel);
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetDashboardCalenderItemsOutModel>>(message, dtoGetDshbordCalenderItemsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetDshbordCalenderInModel.Token);
                return null;
            }
        }
        public string CalenderItemsSave(DtoDashboardCalenderInModel dtoDashbordCalenderInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoDashbordCalenderInModel.Token);
                string message = "";
                string xmldata = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoDashbordCalenderInModel.Token))
                        {
                            if (dtoDashbordCalenderInModel.dtoAddDashboardCalender.Count > 0)
                            {
                                xmldata += "<usr_wid_cal_item>";
                                dtoDashbordCalenderInModel.dtoAddDashboardCalender.ForEach(daitem =>
                                {
                                    xmldata += "<dtls>";
                                    xmldata += "<wid_item_id>" + aesEncrypt.ToDec(daitem.WidItemID.ToString()) + "</wid_item_id >";
                                    xmldata += "<default_flag>" + daitem.DefaultFlag + "</default_flag>";
                                    xmldata += "</dtls>";
                                });
                                xmldata += "</usr_wid_cal_item>";
                            }
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_USR_CAL_ITM_ADS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoDashbordCalenderInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_USR_WID_CAL_ITEM_XML", OracleDbType.Clob).Value = xmldata;
                            oracleDB.oraCmd.Parameters.Add("P_RESET_TO_DEFAULT", OracleDbType.Varchar2).Value = dtoDashbordCalenderInModel.ResetToDefault;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDashbordCalenderInModel.Token);
                return null;
            }

        }
        public string RefreshFlag(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.REF_DASHBOARD_ADS, oracleDB.oraCon);
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraCmd.ExecuteNonQuery();
                    message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                    return message;
                }
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }

        }
        #endregion

        #region Customize Dashboard
        public Tuple<string, IEnumerable<DtoGetDashboardCustomizeOutModel>> GetCustWidget(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                string message = "";
                ICollection<DtoGetDashboardCustomizeOutModel> dtoGetDashboardCustomizeOutModel = new Collection<DtoGetDashboardCustomizeOutModel>();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ADS_CUST_WIDGET, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetDashboardCustomizeOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                        select new DtoGetDashboardCustomizeOutModel()
                                                                        {
                                                                            ContDispFlag = dr["cont_disp_flag"].ToString(),
                                                                            ContDispSeq = dr["cont_disp_seq"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["cont_disp_seq"].ToString()),
                                                                            ItemDispFlag = dr["item_disp_flag"].ToString(),
                                                                            ItemDispSeq = dr["item_disp_seq"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["item_disp_seq"].ToString()),
                                                                            ContDesc = dr["cont_desc"].ToString(),
                                                                            ItemDesc = dr["item_desc"].ToString(),
                                                                            WidItemCode = dr["wid_item_code"].ToString(),
                                                                            Type = dr["type"].ToString(),
                                                                            ContCustomizeFlag = dr["cont_customize_flag"].ToString(),
                                                                            ItemCustomizeFlag = dr["item_customize_flag"].ToString(),
                                                                            Icon = dr["icon"].ToString(),
                                                                            WidItemID = dr["wid_item_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["wid_item_id"].ToString()),
                                                                            UserWidConItemID = dr["user_wid_con_item_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["user_wid_con_item_id"].ToString()),
                                                                            WidConID = dr["wid_con_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["wid_con_id"].ToString()),
                                                                            WidConItemID = dr["wid_con_item_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["wid_con_item_id"].ToString()),


                                                                        }).ToList();
                                }
                                return new Tuple<string, IEnumerable<DtoGetDashboardCustomizeOutModel>>(message, dtoGetDashboardCustomizeOutModel);
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetDashboardCustomizeOutModel>>(message, dtoGetDashboardCustomizeOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        public string GetDashBoardResetToDefault(DtoDashboardResetToDefaultInModel dtoDashboardResetToDefault)
        {
            try
            {
                string message = "";
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.MNG_USR_CAL_ITM_ADS, oracleDB.oraCon);
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoDashboardResetToDefault.Token;
                    oracleDB.oraCmd.Parameters.Add("P_USR_WID_CAL_ITEM_XML", OracleDbType.Clob).Value = null;
                    oracleDB.oraCmd.Parameters.Add("P_RESET_TO_DEFAULT", OracleDbType.Varchar2).Value = dtoDashboardResetToDefault.ResetToDefault;
                    oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraCmd.ExecuteNonQuery();
                    message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDashboardResetToDefault.Token);
                return null;
            }

        }
        public string SaveCustomizeWidget(DtoDashboardCustomizeInModel dtoDashbordCustomizeInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoDashbordCustomizeInModel.Token);
                string message = "";
                string xmldata = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoDashbordCustomizeInModel.Token))
                        {
                            if (dtoDashbordCustomizeInModel.dtoAddCustomizeDashboardSave.Count > 0)
                            {
                                xmldata += "<usr_wid_cont_item>";
                                dtoDashbordCustomizeInModel.dtoAddCustomizeDashboardSave.ForEach(daitem =>
                                {
                                    xmldata += "<dtls>";
                                    xmldata += "<wid_con_id>" + aesEncrypt.ToDec(daitem.WidConID.ToString()) + "</wid_con_id>";
                                    xmldata += "<wid_item_id>" + aesEncrypt.ToDec(daitem.WidItemID.ToString()) + "</wid_item_id>";
                                    xmldata += "<cont_disp_seq>" + daitem.ContDispSeq + "</cont_disp_seq>";
                                    xmldata += "<item_disp_seq>" + daitem.ItemDispSeq + "</item_disp_seq>";
                                    xmldata += "<wid_con_item_id>" + aesEncrypt.ToDec(daitem.WidConItemID.ToString()) + "</wid_con_item_id>";
                                    xmldata += "<cont_disp_flag>" + daitem.ContDispFlag + "</cont_disp_flag>";
                                    xmldata += "<item_disp_flag>" + daitem.ItemDispFlag + "</item_disp_flag>";
                                    xmldata += "</dtls>";
                                });
                                xmldata += "</usr_wid_cont_item>";
                            }
                            oracleDB.oraCmd = new OracleCommand(Procedures.MNG_USR_WID_ITM_ADS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoDashbordCustomizeInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_USR_WID_CONT_ITEM_XML", OracleDbType.Clob).Value = xmldata;
                            oracleDB.oraCmd.Parameters.Add("P_TYPE", OracleDbType.Varchar2).Value = dtoDashbordCustomizeInModel.PType;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoDashbordCustomizeInModel.Token);
                return null;
            }

        }
        #endregion

        #region GetAdminNews
        public Tuple<string, IEnumerable<DtoGetAdminNewsOutModel>> GetAdminNews(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                string message = "";
                ICollection<DtoGetAdminNewsOutModel> dtoGetAdminNewsOutModel = new Collection<DtoGetAdminNewsOutModel>();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ADMIN_NEWS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetAdminNewsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                               select new DtoGetAdminNewsOutModel()
                                                               {
                                                                   AdminNewsDesc = dr["admin_news_desc"].ToString()
                                                               }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetAdminNewsOutModel>>(message, dtoGetAdminNewsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region Menu
        public Tuple<string, IEnumerable<DtoGetADSMenuOutModel>> GetMenu(DtoBaseInModel dtoBaseInModel)
        {
            try
            {              
                IEnumerable<DtoGetADSMenuOutModel> dtoGetADSMenuOutModel = new Collection<DtoGetADSMenuOutModel>();
                string encryptKey = "";
                string message = "";
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);                               
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ADS_MENU, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {                                   
                                    dtoGetADSMenuOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                          select new DtoGetADSMenuOutModel()
                                                          {
                                                              PortMenuID = dr["port_menu_id"] == DBNull.Value ? null : dr["port_menu_id"].ToString(),
                                                              MenuName = dr["menu_name"].ToString(),
                                                              MenuDesc = dr["menu_desc"].ToString(),
                                                              ParentPortMenuID = dr["parent_port_menu_id"].ToString(),
                                                              ParentPortMenuDesc = dr["parent_menu_desc"].ToString(),
                                                              MenuAction = dr["menu_action"].ToString(),
                                                              ActionName = dr["action_name"].ToString(),
                                                              ControllerName = dr["controller_name"].ToString(),
                                                          }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetADSMenuOutModel>>(message, dtoGetADSMenuOutModel);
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
