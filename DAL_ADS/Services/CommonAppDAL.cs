/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Dinesh Kumar M                      02-Aug-2023              		    Initial 
MuthuPandi  K                       24-May-2024                         Add New method common Report calling(GETREPORTVALUE)
MuthuPandi  K                       10-SEP-2024                         Added stu_id, sport_id FOR SESSION_RECORD_REC_TYPE
Manoj Britto A                      27-Mar-2025                         Added RefreshDashWidItem for Dashboard
Prema Latha S                       02-Apr-2025                         Made changes in Manage Mass Injuries Methods
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using System.Data;
using DAL_ADS.Models;
using System.Drawing;
using DAL_ADS.Helpers;
using DAL_ADS.Extension;
using DAL_ADS.AES_Service;
using System.Drawing.Imaging;
using System.Collections.ObjectModel;
using Oracle.ManagedDataAccess.Client;
using DAL_ADS.OracleConnectionServices;
using System.Reflection;
using Oracle.ManagedDataAccess.Types;

namespace DAL_ADS.Services
{
    public class CommonAppDAL
    {
        public Tuple<string, IEnumerable<DtoGetGroupsOutModel>> GetGroups(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                string message = "";
                ICollection<DtoGetGroupsOutModel> dtoGetGroupsOutModel = new Collection<DtoGetGroupsOutModel>();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_APP_GROUPS, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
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
                                    dtoGetGroupsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                            select new DtoGetGroupsOutModel()
                                                            {
                                                                //GrpID = dr["grp_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["grp_id"].ToString()),
                                                                GrpID = dr["grp_id"].ToString(),
                                                                GrpNum = dr["grp_num"].ToString(),
                                                                Name = dr["name"].ToString(),
                                                            }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetGroupsOutModel>>(message, dtoGetGroupsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        public string GetGroupLogo(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string attID = "", message;
                string imageData = "";
                byte[] ExportFile = null;
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.GET_APP_GROUP_LOGO, oracleDB.oraCon);
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("retVal", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.ReturnValue;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraCmd.ExecuteNonQuery();
                    attID = oracleDB.oraCmd.Parameters["retVal"].Value.ToString();
                }

                if (attID != "null" && attID != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        oracle.oraCmd = new OracleCommand(Procedures.DOWNLOAD_BYTE_ATTACHMENT, oracle.oraCon);
                        oracle.oraCmd.BindByName = true;
                        oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                        oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2, 4000).Value = dtoBaseInModel.Token;
                        oracle.oraCmd.Parameters.Add("P_ATT_ID", OracleDbType.Int64).Value = attID;
                        oracle.oraCmd.Parameters.Add("P_FILE_NAME", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                        oracle.oraCmd.Parameters.Add("P_FILE_BYTE", OracleDbType.Blob).Direction = ParameterDirection.Output;
                        oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                        oracle.oraCmd.CommandTimeout = 0;
                        oracle.oraCmd.ExecuteNonQuery();
                        message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();

                        if (message == "SUCCESS")
                        {
                            Stream streamFile = (Stream)oracle.oraCmd.Parameters["P_FILE_BYTE"].Value;
                            AttachmentByte attachmentByte = new AttachmentByte();
                            ExportFile = attachmentByte.BufferedStream(streamFile);
                            if (ExportFile != null)
                            {
                                System.IO.MemoryStream stream = new System.IO.MemoryStream(ExportFile, true);
                                stream.Write(ExportFile, 0, ExportFile.Length);

                                // Create a bitmap from the stream
                                Bitmap bmp = new Bitmap(stream);

                                Size new_size = new Size();
                                var outputWidthSize = 150;
                                var outputHeightSize = 150;
                                double heightCnt;

                                if (bmp.Height > 150)
                                {
                                    heightCnt = bmp.Height / (double)150;
                                    new_size.Height = outputHeightSize;
                                    new_size.Width = (int)(bmp.Width / heightCnt);
                                }
                                else
                                {
                                    new_size.Height = bmp.Height;
                                    new_size.Width = bmp.Width;
                                }

                                Bitmap bmNewImage = new Bitmap((Bitmap)System.Drawing.Image.FromStream(stream, true, false));
                                Bitmap bnDispImage = new Bitmap(bmNewImage.GetThumbnailImage(new_size.Width, new_size.Height, null, IntPtr.Zero));
                                using (MemoryStream mStream = new MemoryStream())
                                {
                                    bnDispImage.Save(mStream, ImageFormat.Png);
                                    byte[] data = mStream.ToArray();
                                    imageData = Convert.ToBase64String(data);
                                    bnDispImage.Dispose();
                                    bmNewImage.Dispose();
                                    stream.Dispose();
                                    stream.Close();
                                    mStream.Dispose();
                                    mStream.Close();
                                }
                            }
                        }
                    }
                }
                return imageData;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        public string SetGroup(DtoSetGroupInModel dtoSetGroupInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoSetGroupInModel.Token);
                string message = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoSetGroupInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.SET_APP_GROUP, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSetGroupInModel.Token;
                            //oracleDB.oraCmd.Parameters.Add("P_GRP_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoSetGroupInModel.GrpID);
                            oracleDB.oraCmd.Parameters.Add("P_GRP_ID", OracleDbType.Varchar2).Value = dtoSetGroupInModel.GrpID;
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
                LogService.AddLog(ex, dtoSetGroupInModel.Token);
                return null;
            }
        }
        public Tuple<string, string> GetSessionValue(DtoGetSessionValueInModel dtoGetSessionValueInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoGetSessionValueInModel.Token);
                string message = "";
                string sessionValue = "";
                using (OracleDB OracleDB = new OracleDB())
                {
                    OracleDB.oraCmd = new OracleCommand(Procedures.GET_SESSION_VAL_APP, OracleDB.oraCon);
                    OracleDB.oraCmd.BindByName = true;
                    OracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    OracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetSessionValueInModel.Token;
                    OracleDB.oraCmd.Parameters.Add("P_SESSION_NAME", OracleDbType.Varchar2).Value = dtoGetSessionValueInModel.SessionName;
                    OracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    OracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    OracleDB.oraCmd.CommandTimeout = 0;
                    OracleDB.oraAdp = new OracleDataAdapter(OracleDB.oraCmd);
                    OracleDB.oraAdp.Fill(OracleDB.dt);
                    message = OracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                    if (message == "SUCCESS")
                    {
                        if (OracleDB.dt.Rows.Count > 0)
                        {
                            sessionValue = OracleDB.dt.Rows[0]["session_value"].ToString();
                        }
                    }
                }
                return new Tuple<string, string>(message, sessionValue);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSessionValueInModel.Token);
                return null;
            }
        }
        public Tuple<string, string> GetSessionValueForEncrypt(DtoGetSessionValueInModel dtoGetSessionValueInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoGetSessionValueInModel.Token);
                string message = "";
                string sessionValue = "";
                using (OracleDB OracleDB = new OracleDB())
                {
                    OracleDB.oraCmd = new OracleCommand(Procedures.GET_SESSION_VAL_APP, OracleDB.oraCon);
                    OracleDB.oraCmd.BindByName = true;
                    OracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    OracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetSessionValueInModel.Token;
                    OracleDB.oraCmd.Parameters.Add("P_SESSION_NAME", OracleDbType.Varchar2).Value = dtoGetSessionValueInModel.SessionName;
                    OracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    OracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    OracleDB.oraCmd.CommandTimeout = 0;
                    OracleDB.oraAdp = new OracleDataAdapter(OracleDB.oraCmd);
                    OracleDB.oraAdp.Fill(OracleDB.dt);
                    message = OracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                    if (message == "SUCCESS")
                    {
                        if (OracleDB.dt.Rows.Count > 0)
                        {
                            //sessionValue = OracleDB.dt.Rows[0]["session_value"].ToString();
                            AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetSessionValueInModel.Token);
                            sessionValue = aesEncrypt.ToEnc(OracleDB.dt.Rows[0]["session_value"].ToString());
                        }
                    }
                }
                return new Tuple<string, string>(message, sessionValue);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSessionValueInModel.Token);
                return null;
            }
        }
        public string SetSessionValue(DtoSetSessionValueInModel dtoSetSessionValueInModel)
        {
            try
            {
                string message = "";
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.SET_SESSION_VAL_APP, oracleDB.oraCon);
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSetSessionValueInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("P_SESSION_NAME", OracleDbType.Varchar2).Value = dtoSetSessionValueInModel.SessionName;
                    oracleDB.oraCmd.Parameters.Add("P_SESSION_VALUE", OracleDbType.Varchar2).Value = dtoSetSessionValueInModel.SessionValue;
                    oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraCmd.ExecuteNonQuery();
                    message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return null;
            }
        }
        public string SetSessionValueForDecrypt(DtoSetSessionValueInModel dtoSetSessionValueInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoSetSessionValueInModel.Token);
                string message = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoSetSessionValueInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.SET_SESSION_VAL_APP, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSetSessionValueInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_SESSION_NAME", OracleDbType.Varchar2).Value = dtoSetSessionValueInModel.SessionName;
                            oracleDB.oraCmd.Parameters.Add("P_SESSION_VALUE", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoSetSessionValueInModel.SessionValue);
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                else
                {
                    message = "UNAUTHORIZED";
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return null;
            }
        }
        public Tuple<string, IEnumerable<DtoGetSportsOutModel>> GetSports(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetSportsOutModel> dtoGetSportsOutModel = new Collection<DtoGetSportsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesObj = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_STU_SPORTS, oracleDB.oraCon);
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
                                    dtoGetSportsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                            select new DtoGetSportsOutModel()
                                                            {
                                                                SportID = dr["sport_id"] == DBNull.Value ? null : aesObj.ToEnc(dr["sport_id"].ToString()),
                                                                SportDsc = dr["description"].ToString(),
                                                                CssClass = dr["css_class"].ToString(),
                                                            }).ToList();

                                }
                            }

                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetSportsOutModel>>(message, dtoGetSportsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }

        }
        public Tuple<string, IEnumerable<DtoGetStuClassOutModel>> GetStuClass(DtoGetStuClassInModel dtoGetStuClassInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoGetStuClassInModel.Token);
                ICollection<DtoGetStuClassOutModel> dtoGetStuClassOutModel = new Collection<DtoGetStuClassOutModel>();
                string message = "";
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetStuClassInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_STU_CLASS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetStuClassInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_CLASS_TYPE", OracleDbType.Varchar2).Value = dtoGetStuClassInModel.ClassType;
                            oracleDB.oraCmd.Parameters.Add("P_STU_CLASS_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetStuClassOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                              select new DtoGetStuClassOutModel()
                                                              {
                                                                  StuClassID = dr["stu_class_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["stu_class_id"].ToString()),
                                                                  ClassDsc = dr["description"].ToString(),
                                                              }).ToList();

                                }
                            }

                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetStuClassOutModel>>(message, dtoGetStuClassOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetStuClassInModel.Token);
                return null;
            }

        }
        public string SetSessionValueList(DtoSetSessionValueListInModel dtoSetSessionValueInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoSetSessionValueInModel.Token);
                string message = "";
                bool isValid = true;
                if (encryptKey != "")
                {

                    foreach (var det in dtoSetSessionValueInModel.dtoSetSessionValueInModel)
                    {
                        if (det.SessionName != "employee_name" && det.SessionName != "Incident_type" && det.SessionName != "EmpListStatus" && det.SessionName != "stu_name")
                        {

                            using (OracleDB oracleDB = new OracleDB())
                            {
                                using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoSetSessionValueInModel.Token))
                                {
                                    oracleDB.oraCmd = new OracleCommand(Procedures.SET_SESSION_VAL_APP, oracleDB.oraCon);
                                    oracleDB.oraCmd.BindByName = true;
                                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSetSessionValueInModel.Token;
                                    oracleDB.oraCmd.Parameters.Add("P_SESSION_NAME", OracleDbType.Varchar2).Value = det.SessionName;
                                    oracleDB.oraCmd.Parameters.Add("P_SESSION_VALUE", OracleDbType.Varchar2).Value = (String.IsNullOrEmpty(det.SessionValue) ? null : aesEncrypt.ToDec(det.SessionValue));
                                    oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                                    oracleDB.oraCmd.CommandTimeout = 0;
                                    oracleDB.oraCmd.ExecuteNonQuery();
                                    message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                                }
                            }
                        }
                        else
                        {
                            using (OracleDB oracleDB = new OracleDB())
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.SET_SESSION_VAL_APP, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSetSessionValueInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_SESSION_NAME", OracleDbType.Varchar2).Value = det.SessionName;
                                oracleDB.oraCmd.Parameters.Add("P_SESSION_VALUE", OracleDbType.Varchar2).Value = det.SessionValue;
                                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.CommandTimeout = 0;
                                oracleDB.oraCmd.ExecuteNonQuery();
                                message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            }
                        }

                        if (message != "SUCCESS")
                        {
                            isValid = false;
                        }
                    }
                }
                else
                {
                    message = "UNAUTHORIZED";
                }

                if (isValid)
                {
                    return "SUCCESS";
                }
                return "FAILED";
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueInModel.Token);
                return null;
            }
        }
        public string SetSessionValueForList(DtoSetSessionValueForListInModel dtoSetSessionValueForListInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoSetSessionValueForListInModel.Token);
                string message = "";
                bool isValid = true;
                if (encryptKey != "")
                {
                    foreach (var dtoSetSessionValuesListInModel in dtoSetSessionValueForListInModel.dtoSetSessionValuesListInModel)
                    {
                        using (OracleDB oracleDB = new OracleDB())
                        {
                            using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoSetSessionValueForListInModel.Token))
                            {
                                oracleDB.oraCmd = new OracleCommand(Procedures.SET_SESSION_VAL_APP, oracleDB.oraCon);
                                oracleDB.oraCmd.BindByName = true;
                                oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                                oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSetSessionValueForListInModel.Token;
                                oracleDB.oraCmd.Parameters.Add("P_SESSION_NAME", OracleDbType.Varchar2).Value = dtoSetSessionValuesListInModel.SessionName;
                                oracleDB.oraCmd.Parameters.Add("P_SESSION_VALUE", OracleDbType.Varchar2).Value = ((dtoSetSessionValuesListInModel.Decrypt == "Y") ? aesEncrypt.ToDec(dtoSetSessionValuesListInModel.SessionValue) : dtoSetSessionValuesListInModel.SessionValue);
                                oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                                oracleDB.oraCmd.CommandTimeout = 0;
                                oracleDB.oraCmd.ExecuteNonQuery();
                                message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            }
                        }

                        if (message != "SUCCESS")
                        {
                            isValid = false;
                        }
                    }
                }
                else
                {
                    message = "UNAUTHORIZED";
                }
                if (isValid)
                {
                    return "SUCCESS";
                }
                return "FAILED";
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoSetSessionValueForListInModel.Token);
                return null;
            }
        }
        public string InsICD10Date(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.Ins_ICD10_DATE, oracleDB.oraCon);
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraCmd.ExecuteNonQuery();
                    message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        public Tuple<string, IEnumerable<DtoGetSportPositionsOutModel>> GetSportPositions(DtoGetSportPositionsInModel dtoGetSportPositionsInModel)
        {
            string encryptKey = "";
            string message = "";
            ICollection<DtoGetSportPositionsOutModel> dtoGetSportPositionsOutModel = new Collection<DtoGetSportPositionsOutModel>();
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoGetSportPositionsInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetSportPositionsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_SPORT_POSITIONS, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetSportPositionsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_SPORT_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoGetSportPositionsInModel.SportID).ToHTMLEncoded();
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR_SPORT_POSITION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetSportPositionsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                         select new DtoGetSportPositionsOutModel()
                                                         {
                                                             SportPosID = dr["sport_pos_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["sport_pos_id"].ToString()),
                                                             SportDesc = dr["description"] == DBNull.Value ? null : dr["description"].ToString(),
                                                             SportID = dr["sport_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["sport_id"].ToString()),
                                                         }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetSportPositionsOutModel>>(message, dtoGetSportPositionsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetSportPositionsInModel.Token);
                return null;
            }
        }

        #region States start
        public Tuple<string, IEnumerable<DtoGetStatesOutModel>> Getstates(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                string message = "";
                ICollection<DtoGetStatesOutModel> dtoGetStatesOutModel = new Collection<DtoGetStatesOutModel>();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_STATES, oracleDB.oraCon);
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
                                    dtoGetStatesOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                            select new DtoGetStatesOutModel()
                                                            {
                                                                PayrollStateID = dr["payroll_state_id"] == DBNull.Value ? null :aesEncrypt.ToEnc(dr["payroll_state_id"].ToString()),
                                                                StateName = dr["state_name"].ToString(),
                                                                StateCode = dr["state_code"].ToString(),

                                                            }).ToList();
                                }

                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetStatesOutModel>>(message, dtoGetStatesOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion
        public string SetExcludeSessionRecordForList(DtoExcludeParamInModel dtoExcludeParamInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoExcludeParamInModel.Token);
                string message = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoExcludeParamInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.INS_EXCLUDE_PARAMETER_LIST, oracleDB.oraCon);
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoExcludeParamInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_CONTACT_INFO", OracleDbType.Varchar2).Value = dtoExcludeParamInModel.Contact_Info.ToHTMLEncoded();
                            ICollection<DtoGetExcludeParamRecINModel> dtoGetExcludeParamRecINModel = new Collection<DtoGetExcludeParamRecINModel>();
                            dtoExcludeParamInModel.dtoExcludeParamModel.ForEach(x =>
                            {
                                dtoGetExcludeParamRecINModel.Add(new DtoGetExcludeParamRecINModel
                                {
                                    GroupInsuredID = Convert.ToInt64(x.GroupInsuredID = (x.GroupInsuredID == null ? null : aesEncrypt.ToDec(x.GroupInsuredID.ToString()))),
                                    PartyID = Convert.ToInt64(x.PartyID = (x.PartyID == null ? null : aesEncrypt.ToDec(x.PartyID.ToString()))),
                                    PortUserID = Convert.ToInt64(x.PortUserID = (x.PortUserID == null ? null : aesEncrypt.ToDec(x.PortUserID.ToString()))),
                                    SelfRegOnBoardID = Convert.ToInt64(x.SelfRegOnBoardID = (x.SelfRegOnBoardID == null ? null : aesEncrypt.ToDec(x.SelfRegOnBoardID.ToString()))),
                                    AttachmentTypeID = Convert.ToInt64(x.AttachmentTypeID = (x.AttachmentTypeID == null ? null : aesEncrypt.ToDec(x.AttachmentTypeID.ToString()))),
                                    CustomFormID = Convert.ToInt64(x.CustomFormID = (x.CustomFormID == null ? null : aesEncrypt.ToDec(x.CustomFormID.ToString()))),
                                    StudentID = Convert.ToInt64(x.StuID = (x.StuID == null ? null : aesEncrypt.ToDec(x.StuID.ToString()))),
                                    SportID = Convert.ToInt64(x.SportID = (x.SportID == null ? null : aesEncrypt.ToDec(x.SportID.ToString()))),

                                });
                            });
                            OracleParameter addArray = new OracleParameter
                            {
                                ParameterName = "P_CONTACT_ID",
                                OracleDbType = OracleDbType.Object,
                                UdtTypeName = "ecs.SESSION_RECORD_TAB_TYPE",
                                Value = dtoGetExcludeParamRecINModel.ToArray()
                            };
                            oracleDB.oraCmd.Parameters.Add(addArray);
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraCmd.ExecuteNonQuery();
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                        }
                    }
                }
                else
                {
                    message = "UNAUTHORIZED";
                }
                return message;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoExcludeParamInModel.Token);
                return null;
            }
        }

        #region GetBillErrorDetails
        public Tuple<string, IEnumerable<DtoGetBillErrorOutModel>> GetBillErrorDetails(DtoGetBillErrorInModel dtoGetBillErrorInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoGetBillErrorInModel.Token);
                string message = "";
                ICollection<DtoGetBillErrorOutModel> dtoGetBillErrorOutModel = new Collection<DtoGetBillErrorOutModel>();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetBillErrorInModel.Token))
                        {

                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_BILLING_ERROR, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetBillErrorInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_AMD_CLM_HDR_ID", OracleDbType.Varchar2).Value = dtoGetBillErrorInModel.AmdClmHdrID.ToHTMLEncoded().ToString();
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
                                    dtoGetBillErrorOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                               select new DtoGetBillErrorOutModel()
                                                               {
                                                                   BillErrorDesc = dr["description"].ToString(),
                                                                   ClientResolution = dr["client_resolution"].ToString(),
                                                                   ErrorText = dr["error_text"].ToString(),

                                                               }).ToList();
                                }

                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetBillErrorOutModel>>(message, dtoGetBillErrorOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetBillErrorInModel.Token);
                return null;
            }
        }
        #endregion GetBillErrorDetails

        #region GetBillOptionEditFlag
        public Tuple<string, DtoGetBillOptionEditFlagOutModel> GetBillOptionEditFlag(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                string message = "";
                DtoGetBillOptionEditFlagOutModel dtoGetBillOptionEditFlagOutModel = new DtoGetBillOptionEditFlagOutModel();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_BILL_OPTION_EDIT_FLAG, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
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
                                    dtoGetBillOptionEditFlagOutModel.CounEdtBillPayOptFlag = oracleDB.dt.Rows[0]["coun_edt_bill_pay_opt_flag"].ToString();
                                    dtoGetBillOptionEditFlagOutModel.PmEdtBillPayOptFlag = oracleDB.dt.Rows[0]["pm_edt_bill_pay_opt_flag"].ToString();
                                    dtoGetBillOptionEditFlagOutModel.AdsEdtBillPayOptFlag = oracleDB.dt.Rows[0]["ads_edt_bill_pay_opt_flag"].ToString();
                                    dtoGetBillOptionEditFlagOutModel.BillThroughAmdflag = oracleDB.dt.Rows[0]["bill_through_amd_flag"].ToString();
                                    dtoGetBillOptionEditFlagOutModel.GetInternalUser = oracleDB.dt.Rows[0]["Get_Internal_User"].ToString();

                                }
                            }
                        }
                    }
                }
                return new Tuple<string, DtoGetBillOptionEditFlagOutModel>(message, dtoGetBillOptionEditFlagOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion GetBillOptionEditFlag

        #region GetAlerts
        public Tuple<string, IEnumerable<DtoGetAlertsOutModel>> GetAlerts(DtoGetAlertsInModel dtoGetAlertsInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoGetAlertsInModel.Token);
                string message = "";
                ICollection<DtoGetAlertsOutModel> dtoGetAlertsOutModel = new Collection<DtoGetAlertsOutModel>();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetAlertsInModel.Token))
                        {

                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ALERTS, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetAlertsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_STU_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoGetAlertsInModel.StuID).ToString();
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
                                    dtoGetAlertsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                            select new DtoGetAlertsOutModel()
                                                            {
                                                                AllergyID = dr["allergy_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["allergy_id"].ToString()),
                                                                AllergyType = dr["allergy_type"].ToString(),
                                                                StuAllergyID = dr["stu_allergy_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["stu_allergy_id"].ToString()),
                                                                StuAllergyDesc = dr["stu_allergy_desc"].ToString(),
                                                                AllergyComment = dr["allergy_comment"].ToString(),
                                                                ApplicationName = dr["application_name"].ToString(),
                                                                StudentName = dr["student_name"].ToString(),
                                                            }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetAlertsOutModel>>(message, dtoGetAlertsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAlertsInModel.Token);
                return null;
            }
        }
        #endregion GetAlerts

        #region Get Injury Provider Start      
        public Tuple<string, IEnumerable<DtoGetSupProviderOutModel>> GetInjProvider(DtoBaseInModel dtoBaseInModel)
        {
            string encryptKey = "";
            string message = "";
            ICollection<DtoGetSupProviderOutModel> dtoGetSupProviderOutModel = new Collection<DtoGetSupProviderOutModel>();
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedure.GetProcedureName(dtoBaseInModel.Token, this.GetType().Name, MethodBase.GetCurrentMethod().Name), oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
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
                                    dtoGetSupProviderOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                 select new DtoGetSupProviderOutModel()
                                                                 {
                                                                     BillingPmResID = aesEncrypt.ToEnc(dr["billing_pm_res_id"].ToString()),
                                                                     ProviderName = dr["provider_name"].ToString()
                                                                 }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetSupProviderOutModel>>(message, dtoGetSupProviderOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Injury Body Area Start     
        public Tuple<string, IEnumerable<DtoGetInjBodyAreaOutModel>> GetInjBodyArea(DtoBaseInModel dtoBaseInModel)
        {
            string encryptKey = "";
            string message = "";
            ICollection<DtoGetInjBodyAreaOutModel> dtoGetInjBodyAreaOutModel = new Collection<DtoGetInjBodyAreaOutModel>();
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedure.GetProcedureName(dtoBaseInModel.Token, this.GetType().Name, MethodBase.GetCurrentMethod().Name), oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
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
                                    dtoGetInjBodyAreaOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                 select new DtoGetInjBodyAreaOutModel()
                                                                 {
                                                                     BodyAreaID = dr["body_area_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["body_area_id"].ToString()),
                                                                     BodyAreaDesc = dr["Description"] == DBNull.Value ? null : dr["Description"].ToString()
                                                                 }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetInjBodyAreaOutModel>>(message, dtoGetInjBodyAreaOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Play Status Start     
        public Tuple<string, IEnumerable<DtoGetPlayStatusOutModel>> GetPlayStatus(DtoBaseInModel dtoBaseInModel)
        {
            string encryptKey = "";
            string message = "";
            ICollection<DtoGetPlayStatusOutModel> dtoGetPlayStatusOutModel = new Collection<DtoGetPlayStatusOutModel>();
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedure.GetProcedureName(dtoBaseInModel.Token, this.GetType().Name, MethodBase.GetCurrentMethod().Name), oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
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
                                    dtoGetPlayStatusOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                                select new DtoGetPlayStatusOutModel()
                                                                {
                                                                    PlayStatID = dr["play_stat_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["play_stat_id"].ToString()),
                                                                    PlayStatDesc = dr["description"] == DBNull.Value ? null : dr["description"].ToString()
                                                                }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetPlayStatusOutModel>>(message, dtoGetPlayStatusOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Athletic trainer start
        public Tuple<string, IEnumerable<DtoGetInjuryTrainerOutModel>> GetAthleticTrainer(DtoGetInjuryTrainerInModel dtoGetAthleticTrainerInModel)
        {
            string encryptKey = "";
            string message = "";
            ICollection<DtoGetInjuryTrainerOutModel> dtoGetInjuryTrainerOutModel = new Collection<DtoGetInjuryTrainerOutModel>();
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoGetAthleticTrainerInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetAthleticTrainerInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedure.GetProcedureName(dtoGetAthleticTrainerInModel.Token, this.GetType().Name, MethodBase.GetCurrentMethod().Name), oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_SPORT_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoGetAthleticTrainerInModel.SportID.ToString()).ToHTMLEncoded();
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetAthleticTrainerInModel.Token;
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
                                    dtoGetInjuryTrainerOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                          select new DtoGetInjuryTrainerOutModel()
                                                          {
                                                              AthTrainerID = dr["ath_trainer_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["ath_trainer_id"].ToString()),
                                                              AthTrnDesc = dr["description"] == DBNull.Value ? null : dr["description"].ToString()
                                                          }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetInjuryTrainerOutModel>>(message, dtoGetInjuryTrainerOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetAthleticTrainerInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Drs Order Start
        public Tuple<string, IEnumerable<DtoGetDrOrderOutModel>> GetDrOrder(DtoGetDrOrderInModel dtoGetDrOrderInModel)
        {
            string encryptKey = "";
            string message = "";
            ICollection<DtoGetDrOrderOutModel> dtoGetDrOrderOutModel = new Collection<DtoGetDrOrderOutModel>();
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoGetDrOrderInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetDrOrderInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedure.GetProcedureName(dtoGetDrOrderInModel.Token, this.GetType().Name, MethodBase.GetCurrentMethod().Name), oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_BODY_PART_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoGetDrOrderInModel.BodyPartID.ToString()).ToHTMLEncoded();
                            oracleDB.oraCmd.Parameters.Add("P_BODY_AREA_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoGetDrOrderInModel.BodyAreaID.ToString()).ToHTMLEncoded();
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetDrOrderInModel.Token;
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
                                    dtoGetDrOrderOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                  select new DtoGetDrOrderOutModel()
                                                  {
                                                      DocOrderTempID = dr["doc_order_temp_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["doc_order_temp_id"].ToString()),
                                                      ShortDesc = dr["short_desc"] == DBNull.Value ? null : dr["short_desc"].ToString()
                                                  }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetDrOrderOutModel>>(message, dtoGetDrOrderOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetDrOrderInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Inj Body Part Start
        public Tuple<string, IEnumerable<DtoGetInjBodyPartOutModel>> GetInjBodyPart(DtoGetInjBodyPartInModel dtoGetInjBodyPartInModel)
        {
            string encryptKey = "";
            string message = "";
            ICollection<DtoGetInjBodyPartOutModel> dtoGetInjBodyPartOutModel = new Collection<DtoGetInjBodyPartOutModel>();
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoGetInjBodyPartInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetInjBodyPartInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedure.GetProcedureName(dtoGetInjBodyPartInModel.Token, this.GetType().Name, MethodBase.GetCurrentMethod().Name), oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_BODY_AREA_ID", OracleDbType.Varchar2).Value = aesEncrypt.ToDec(dtoGetInjBodyPartInModel.BodyAreaID.ToString()).ToHTMLEncoded();
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetInjBodyPartInModel.Token;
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
                                    dtoGetInjBodyPartOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                      select new DtoGetInjBodyPartOutModel()
                                                      {
                                                          BodyPartDesc = dr["description"] == DBNull.Value ? null : dr["description"].ToString(),
                                                          BodyPartID = dr["body_part_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["body_part_id"].ToString())
                                                      }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetInjBodyPartOutModel>>(message, dtoGetInjBodyPartOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInjBodyPartInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Init Evaluation Start
        public Tuple<string, IEnumerable<DtoGetInitEvaluationOutModel>> GetInitEvaluation(DtoGetInitEvaluationInModel dtoGetInitEvaluationInModel)
        {
            string encryptKey = "";
            string message = "";
            ICollection<DtoGetInitEvaluationOutModel> dtoGetInitEvaluationOutModel = new Collection<DtoGetInitEvaluationOutModel>();
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoGetInitEvaluationInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetInitEvaluationInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_INIT_EVALUATION, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_INJ_INC_ID", OracleDbType.Varchar2).Value = dtoGetInitEvaluationInModel.InjIncID == "0" ? "0" : aesEncrypt.ToDec(dtoGetInitEvaluationInModel.InjIncID.ToString()).ToHTMLEncoded();
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetInitEvaluationInModel.Token;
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
                                    dtoGetInitEvaluationOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                            select new DtoGetInitEvaluationOutModel()
                                                            {
                                                                AthTrainInitEvalID = dr["ath_train_init_eval_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["ath_train_init_eval_id"].ToString()),
                                                                InitEvalCode = dr["init_eval_code"] == DBNull.Value ? null : dr["init_eval_code"].ToString(),
                                                                InitEvalDesc = dr["description"] == DBNull.Value ? null : dr["description"].ToString(),
                                                                DisplayFlag = dr["display_flag"] == DBNull.Value ? null : dr["display_flag"].ToString(),
                                                                DisplaySeq = Convert.ToDecimal(dr["display_seq"]),
                                                            }).ToList();
                                }
                            }
                        }
                    }

                }

                return new Tuple<string, IEnumerable<DtoGetInitEvaluationOutModel>>(message, dtoGetInitEvaluationOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInitEvaluationInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Injuries start
        public Tuple<string, IEnumerable<DtoGetInjuiesOutModel>> GetInjuries(DtoGetInjuriesInModel dtoGetInjuriesInModel)
        {
            string encryptKey = "";
            string message = "";
            ICollection<DtoGetInjuiesOutModel> dtoGetInjuiesOutModel = new Collection<DtoGetInjuiesOutModel>();
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoGetInjuriesInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetInjuriesInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedure.GetProcedureName(dtoGetInjuriesInModel.Token, this.GetType().Name, MethodBase.GetCurrentMethod().Name), oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_BODY_PART_ID", OracleDbType.Varchar2).Value = dtoGetInjuriesInModel.BodyPartID == null ? null : aesEncrypt.ToDec(dtoGetInjuriesInModel.BodyPartID.ToString()).ToHTMLEncoded();
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetInjuriesInModel.Token;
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
                                    dtoGetInjuiesOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                   select new DtoGetInjuiesOutModel()
                                                   {
                                                       InjID = dr["inj_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["inj_id"].ToString()),
                                                       InjDesc = dr["description"] == DBNull.Value ? null : dr["description"].ToString()
                                                   }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetInjuiesOutModel>>(message, dtoGetInjuiesOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInjuriesInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Injury Sites Start
        public Tuple<string, IEnumerable<DtoGetInjurySitesOutModel>> GetInjSites(DtoGetInjurySitesInModel dtoGetInjurySitesInModel)
        {
            string encryptKey = "";
            string message = "";
            ICollection<DtoGetInjurySitesOutModel> dtoGetInjurySitesOutModel = new Collection<DtoGetInjurySitesOutModel>();
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoGetInjurySitesInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetInjurySitesInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedure.GetProcedureName(dtoGetInjurySitesInModel.Token, this.GetType().Name, MethodBase.GetCurrentMethod().Name), oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_INJ_ID", OracleDbType.Varchar2).Value = (String.IsNullOrEmpty(dtoGetInjurySitesInModel.InjID) ? null : aesEncrypt.ToDec(dtoGetInjurySitesInModel.InjID.ToString()).ToHTMLEncoded());
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetInjurySitesInModel.Token;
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
                                    dtoGetInjurySitesOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                   select new DtoGetInjurySitesOutModel()
                                                   {
                                                       InjSiteID = dr["inj_site_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["inj_site_id"].ToString()),
                                                       InjSiteDesc = dr["description"] == DBNull.Value ? null : dr["description"].ToString(),
                                                       IcdCode = dr["icd_code"] == DBNull.Value ? null : dr["icd_code"].ToString(),
                                                       BaseIcd10Code = dr["base_icd10_code"] == DBNull.Value ? null : dr["base_icd10_code"].ToString()
                                                   }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetInjurySitesOutModel>>(message, dtoGetInjurySitesOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInjurySitesInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Injury Severity Start
        public Tuple<string, IEnumerable<DtoGetSeverityOutModel>> GetInjSeverity(DtoBaseInModel dtoBaseInModel)
        {
            string encryptKey = "";
            string message = "";
            ICollection<DtoGetSeverityOutModel> dtoGetSeverityOutModel = new Collection<DtoGetSeverityOutModel>();
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedure.GetProcedureName(dtoBaseInModel.Token, this.GetType().Name, MethodBase.GetCurrentMethod().Name), oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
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
                                    dtoGetSeverityOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                      select new DtoGetSeverityOutModel()
                                                      {
                                                          SeverityDesc = dr["description"] == DBNull.Value ? null : dr["description"].ToString(),
                                                          InjSeverityID = dr["inj_severity_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["inj_severity_id"].ToString())
                                                      }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetSeverityOutModel>>(message, dtoGetSeverityOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region Get Injury Doctors Start
        public Tuple<string, IEnumerable<DtoGetInjDoctorsOutModel>> GetInjDoctors(DtoGetInjDoctorsInModel dtoGetInjDoctorsInModel)
        {
            string encryptKey = "";
            string message = "";
            ICollection<DtoGetInjDoctorsOutModel> dtoGetInjDoctorsOutModel = new Collection<DtoGetInjDoctorsOutModel>();
            try
            {
                encryptKey = AESEncrypt.getEncryptKey(dtoGetInjDoctorsInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        string xmldata = "";
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoGetInjDoctorsInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedure.GetProcedureName(dtoGetInjDoctorsInModel.Token, this.GetType().Name, MethodBase.GetCurrentMethod().Name), oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoGetInjDoctorsInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_INJ_INC_ID", OracleDbType.Varchar2).Value = dtoGetInjDoctorsInModel.InjIncID == "0" ? "0" : aesEncrypt.ToDec(dtoGetInjDoctorsInModel.InjIncID).ToHTMLEncoded();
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
                                    dtoGetInjDoctorsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                     select new DtoGetInjDoctorsOutModel()
                                                     {
                                                         AthDoctorDesc = dr["description"] == DBNull.Value ? null : dr["description"].ToString(),
                                                         AthDoctorID = dr["ath_doctor_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["ath_doctor_id"].ToString()),
                                                         DisplayFlag = dr["display_flag"] == DBNull.Value ? null : dr["display_flag"].ToString(),
                                                     }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetInjDoctorsOutModel>>(message, dtoGetInjDoctorsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoGetInjDoctorsInModel.Token);
                return null;
            }
        }
        #endregion

        #region TimeZones
        public Tuple<string, IEnumerable<DtoGetTimeZonesOutModel>> GetTimeZones(DtoBaseInModel dtoBaseInModel)
        {
            ICollection<DtoGetTimeZonesOutModel> dtoGetTimeZonesOutModel = new Collection<DtoGetTimeZonesOutModel>();
            try
            {
                string message = "";
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt objAESEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.GET_TIME_ZONES, oracle.oraCon);
                            oracle.oraCmd.BindByName = true;
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                            oracle.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Connection = oracle.oraCon;
                            oracle.oraCmd.CommandTimeout = 0;
                            oracle.oraAdp = new OracleDataAdapter(oracle.oraCmd);
                            oracle.oraAdp.Fill(oracle.dt);
                            message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracle.dt.Rows.Count > 0)
                                {
                                    dtoGetTimeZonesOutModel = (from DataRow dr in oracle.dt.Rows
                                                               select new DtoGetTimeZonesOutModel()
                                                               {
                                                                   ZoneID = dr["wrk_time_zone_id"] == DBNull.Value ? null : objAESEncrypt.ToEnc(dr["wrk_time_zone_id"].ToString()),
                                                                   ZoneCode = dr["wrk_time_zone_code"] == DBNull.Value ? null : dr["wrk_time_zone_code"].ToString(),
                                                                   ZoneDesc = dr["description"] == DBNull.Value ? null : dr["description"].ToString()

                                                               }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetTimeZonesOutModel>>(message, dtoGetTimeZonesOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion



        public Tuple<string, DtoRunBOReportsOutModel> GetReportValue(List<DtoRunReportValDtlsInModel> dtoRunReportValInModel, string token)
        {
            try
            {
                string message = "";
                string encryptKey = AESEncrypt.getEncryptKey(token);
                byte[] downloadfile;
                DtoRunBOReportsOutModel dtoRunBOReportsOutModel = new DtoRunBOReportsOutModel();
                if (encryptKey != "")
                {
                    using (OracleDB oracle = new OracleDB())
                    {
                        using (AESEncrypt aesObj = new AESEncrypt(encryptKey, token))
                        {
                            oracle.oraCmd = new OracleCommand(Procedures.CREATE_REPORT_VALUES, oracle.oraCon);
                            oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = token;
                            ICollection<DtoReportValDetailsInModels> dtoReportValsDetailsInModels = new Collection<DtoReportValDetailsInModels>();
                            dtoRunReportValInModel.ForEach(x =>
                            {
                                dtoReportValsDetailsInModels.Add(new DtoReportValDetailsInModels
                                {
                                    ParamName = x.ParameterName == null ? null : x.ParameterName.ToString(),
                                    ParamValue = x.ParameterValue == null ? null : x.ParameterValue.ToString(),
                                });
                            });
                            OracleParameter addArray = new OracleParameter
                            {
                                ParameterName = "P_REP_VAL_DTLS",
                                OracleDbType = OracleDbType.Object,
                                UdtTypeName = "ecs.run_rep_value_TAB_TYPE",
                                Value = dtoReportValsDetailsInModels.ToArray()
                            };
                            oracle.oraCmd.Parameters.Add(addArray);
                            oracle.oraCmd.Parameters.Add("P_FILE_NAME", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_OUT_BLOB", OracleDbType.Blob).Direction = ParameterDirection.Output;
                            oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracle.oraCmd.CommandTimeout = 45;
                            oracle.oraCmd.ExecuteNonQuery();
                            message = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {

                                OracleBlob? oracleBlob = oracle.oraCmd.Parameters["P_OUT_BLOB"].Value == DBNull.Value ? null : (OracleBlob)oracle.oraCmd.Parameters["P_OUT_BLOB"].Value;
                                byte[] blobValue;

                                using (var memoryStream = new MemoryStream())
                                {
                                    oracleBlob.CopyTo(memoryStream);
                                    blobValue = memoryStream.ToArray();
                                }                             
                                dtoRunBOReportsOutModel.ErrMsg = "SUCCESS";
                                dtoRunBOReportsOutModel.OutFile = blobValue;
                            }
                        }
                    }
                }
                return new Tuple<string, DtoRunBOReportsOutModel>(message, dtoRunBOReportsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, token);
                return null;
            }
        }


        #region GetBodyParts Start
        public Tuple<string, IEnumerable<DtoGetBodyPartsOutModel>> GetBodyParts(DtoBaseInModel dtoBaseInModel)
        {
            ICollection<DtoGetBodyPartsOutModel> dtoGetBodyPartsOutModel = new Collection<DtoGetBodyPartsOutModel>();
            try
            {
                string message = "";
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedure.GetProcedureName(dtoBaseInModel.Token, this.GetType().Name, MethodBase.GetCurrentMethod().Name), oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                            oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                            oracleDB.oraCmd.Connection = oracleDB.oraCon;
                            oracleDB.oraCmd.CommandTimeout = 0;
                            oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                            oracleDB.oraAdp.Fill(oracleDB.dt);
                            message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                            if (message == "SUCCESS")
                            {
                                if (oracleDB.dt.Rows.Count > 0)
                                {
                                    dtoGetBodyPartsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                               select new DtoGetBodyPartsOutModel()
                                                               {
                                                                   BodyPartID = dr["body_part_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["body_part_id"].ToString()),
                                                                   BodyPartDesc = dr["description"] == DBNull.Value ? null : dr["description"].ToString()

                                                               }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetBodyPartsOutModel>>(message, dtoGetBodyPartsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion GetBodyParts End


        #region GetInjury Start
        public Tuple<string, IEnumerable<DtoGetInjuryOutModel>> GetInjury(DtoBaseInModel dtoBaseInModel)
        {
            ICollection<DtoGetInjuryOutModel> dtoGetInjuryOutModel = new Collection<DtoGetInjuryOutModel>();
            try
            {
                string message = "";
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedure.GetProcedureName(dtoBaseInModel.Token, this.GetType().Name, MethodBase.GetCurrentMethod().Name), oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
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
                                    dtoGetInjuryOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                            select new DtoGetInjuryOutModel()
                                                            {
                                                                InjID = dr["inj_id"] == DBNull.Value ? null : aesEncrypt.ToEnc(dr["inj_id"].ToString()),
                                                                InjuryDescription = dr["description"] == DBNull.Value ? null : dr["description"].ToString()

                                                            }).ToList();
                                }
                            }
                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetInjuryOutModel>>(message, dtoGetInjuryOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion GetInjury End

        #region Locations
        public Tuple<string, IEnumerable<DtoGetLocationsOutModel>> GetLocations(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                string message = "";
                ICollection<DtoGetLocationsOutModel> dtoGetLocationsOutModel = new Collection<DtoGetLocationsOutModel>();
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_LOCATIONS, oracleDB.oraCon);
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
                                    dtoGetLocationsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                               select new DtoGetLocationsOutModel()
                                                               {

                                                                   LocationName = dr["location_name"] == DBNull.Value ? null : (dr["location_name"].ToString()),

                                                               }).ToList();
                                }
                            }

                        }
                    }
                }

                return new Tuple<string, IEnumerable<DtoGetLocationsOutModel>>(message, dtoGetLocationsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region DatalysFlag
        public string GetAddStudDatalysFlag(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                string message = "";
                string datalysFlag = "";

                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_ADD_STUD_DATALYS_FLAG, oracleDB.oraCon);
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
                                    datalysFlag = oracleDB.dt.Rows[0]["datalys_Flag"].ToString();
                                }
                            }
                        }
                    }
                }
                return datalysFlag;
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        public Tuple<string, IEnumerable<DtoGetRefreshDashWidItemOutModels>> GetRefreshDashWidItem(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                ICollection<DtoGetRefreshDashWidItemOutModels> dtoGetRefreshDashWidItemOutModels = new List<DtoGetRefreshDashWidItemOutModels>();
                using (OracleDB oracleDB = new OracleDB())
                {
                    oracleDB.oraCmd = new OracleCommand(Procedures.GET_CORE_REF_DASH_WID_ITEMS, oracleDB.oraCon);
                    oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                    oracleDB.oraCmd.BindByName = true;
                    oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoBaseInModel.Token;
                    oracleDB.oraCmd.Parameters.Add("P_OUT_CUR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 4000).Direction = ParameterDirection.Output;
                    oracleDB.oraCmd.CommandTimeout = 0;
                    oracleDB.oraAdp = new OracleDataAdapter(oracleDB.oraCmd);
                    oracleDB.oraAdp.Fill(oracleDB.dt);
                    message = oracleDB.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                    if (message == "SUCCESS")
                    {
                        if (oracleDB.dt.Rows.Count > 0)
                        {
                            dtoGetRefreshDashWidItemOutModels = (from DataRow dr in oracleDB.dt.Rows
                                                                 select new DtoGetRefreshDashWidItemOutModels()
                                                                 {
                                                                     WidItemCode = dr["wid_item_code"] == DBNull.Value ? null : dr["wid_item_code"].ToString(),
                                                                 }).ToList();
                        }
                    }
                }

                return new Tuple<string, IEnumerable<DtoGetRefreshDashWidItemOutModels>>(message, dtoGetRefreshDashWidItemOutModels);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #region  GetApplications
        public Tuple<string, IEnumerable<DtoGetApplicationsOutModel>> GetApplications(DtoBaseInModel dtoBaseInModel)
        {
            try
            {
                string message = "";
                string encryptKey = "";
                IEnumerable<DtoGetApplicationsOutModel> dtoGetApplicationsOutModel = new Collection<DtoGetApplicationsOutModel>();
                encryptKey = AESEncrypt.getEncryptKey(dtoBaseInModel.Token);
                if (encryptKey != null)
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesObj = new AESEncrypt(encryptKey, dtoBaseInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.GET_APPLICATIONS, oracleDB.oraCon);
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
                                    dtoGetApplicationsOutModel = (from DataRow dr in oracleDB.dt.Rows
                                                            select new DtoGetApplicationsOutModel()
                                                            {
                                                                AppName = dr["app_name"].ToString(),
                                                                AppDesc = dr["app_desc"].ToString(),
                                                                //AppID = dr["port_app_id"] == DBNull.Value ? null : aesObj.ToEnc(dr["port_app_id"].ToString()),
                                                                AppID =  dr["port_app_id"].ToString(),
                                                            }).ToList();
                                }
                            }

                        }
                    }
                }
                return new Tuple<string, IEnumerable<DtoGetApplicationsOutModel>>(message, dtoGetApplicationsOutModel);
            }
            catch (Exception ex)
            {
                LogService.AddLog(ex, dtoBaseInModel.Token);
                return null;
            }
        }
        #endregion

        #region SetApplication
        public string SetApplication(DtoSetApplicationInModel dtoSetApplicationInModel)
        {
            try
            {
                string encryptKey = AESEncrypt.getEncryptKey(dtoSetApplicationInModel.Token);
                string message = "";
                if (encryptKey != "")
                {
                    using (OracleDB oracleDB = new OracleDB())
                    {
                        using (AESEncrypt aesEncrypt = new AESEncrypt(encryptKey, dtoSetApplicationInModel.Token))
                        {
                            oracleDB.oraCmd = new OracleCommand(Procedures.SET_APPLICATIONS, oracleDB.oraCon);
                            oracleDB.oraCmd.BindByName = true;
                            oracleDB.oraCmd.CommandType = CommandType.StoredProcedure;
                            oracleDB.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = dtoSetApplicationInModel.Token;
                            //oracleDB.oraCmd.Parameters.Add("P_APP_ID", OracleDbType.Int64).Value = aesEncrypt.ToDec(dtoSetApplicationInModel.AppID);
                            oracleDB.oraCmd.Parameters.Add("P_APP_ID", OracleDbType.Int64).Value = dtoSetApplicationInModel.AppID;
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
                LogService.AddLog(ex, dtoSetApplicationInModel.Token);
                return null;
            }
        }

        #endregion

    }
}
