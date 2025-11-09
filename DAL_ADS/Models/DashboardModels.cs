/*----------------------------------------------------------------------------------------------------------------------------------------------------
Who                                     When                               What 
------------------------------------------------------------------------------------------------------------------------------------------------------
Manoj Britto A                       	29-Jul-2023              		   Initial
Govind M           

Dinesh Kumar M                       	27-Mar-2024              		   Model Attribute change from OrchrStringLength to StringLength for OutModels
------------------------------------------------------------------------------------------------------------------------------------------------------*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using DAL_ADS.Helpers;

namespace DAL_ADS.Models
{
    #region Dashboard
    public class DtoGetDashboardOutModel
    {
        [IDORStrLength]
        public string? WidConID { get; set; }

        [StringLength(60)]
        public string? ContDesc { get; set; }

        [Range(0, long.MaxValue)]
        public long ContSeq { get; set; }

        [StringLength(60)]
        public string? ItemDesc { get; set; }

        [IDORStrLength]
        public string? WidItemID { get; set; }

        [Range(0, long.MaxValue)]
        public long ItemSeq { get; set; }

        [StringLength(128)]
        public string? MenuAction { get; set; }

        [StringLength(1)]
        public string? DefaultFlag { get; set; }

        [StringLength(1)]
        public string? ItemCustomizeFlag { get; set; }

        [StringLength(1)]
        public string? ContCustomizeFlag { get; set; }

        [StringLength(60)]
        public string? Icon { get; set; }

      /*  [Range(0, float.MaxValue)]*/
        public decimal CondLinkCnt { get; set; }

        [StringLength(40)]
        public string? WidItemCode { get; set; }

        [StringLength(60)]
        public string? ControllerName { get; set; }

        [StringLength(60)]
        public string? ActionName { get; set; }

        [StringLength(10)]
        public string? ApplicationName { get; set; }

        [StringLength(1)]
        public string? BoCoreFlag { get; set; }

    }
    public class DtoGetDashboardCustomizeOutModel
    {
        [StringLength(1)]
        public string? ContDispFlag { get; set; }

        [Range(0, long.MaxValue)]
        public decimal ContDispSeq { get; set; }

        [StringLength(1)]
        public string? ItemDispFlag { get; set; }

        [Range(0, long.MaxValue)]
        public decimal ItemDispSeq { get; set; }

        [StringLength(60)]
        public string? ContDesc { get; set; }

        [StringLength(60)]
        public string? ItemDesc { get; set; }

        [StringLength(40)]
        public string? WidItemCode { get; set; }

        [StringLength(30)]
        public string? Type { get; set; }

        [StringLength(1)]
        public string? ContCustomizeFlag { get; set; }

        [StringLength(1)]
        public string? ItemCustomizeFlag { get; set; }


        [StringLength(60)]
        public string? Icon { get; set; }

        [IDORStrLength]
        public string? WidItemID { get; set; }

        [IDORStrLength]
        public string? UserWidConItemID { get; set; }

        [IDORStrLength]
        public string? WidConID { get; set; }

        [IDORStrLength]
        public string? WidConItemID { get; set; }

    }
    public class DtoGetTblchartOutModel
    {
        public string? ItemDesc { get; set; }
        public decimal CondLinkCnt { get; set; }
    }
    public class DtoGetDashboardCalenderInModel : DtoBaseInModel
    {
        [OrchrStringLength(6)]
        public string? CalDate { get; set; }
    }
    public class DtoGetDashboardCalenderOutModel
    {
        [StringLength(100)]
        public string? ItemDesc { get; set; }

        [IDORStrLength]
        public string? WidItemID { get; set; }

        [StringLength(1)]
        public string? DefaultFlag { get; set; }

        [StringLength(10)]
        public string? LegendColor { get; set; }
    }
    public class DtoGetDashboardCalenderItemsOutModel
    {
        [StringLength(100)]
        public string? ItemDesc { get; set; }

        [IDORStrLength]
        public string? WidItemID { get; set; }

        [StringLength(1)]
        public string? DefaultFlag { get; set; }

        [StringLength(10)]
        public string? LegendColor { get; set; }

        [DataType(DataType.Date)]
        public DateTime? CalendarDate { get; set; }

        [StringLength(4000)]
        public string? CalDesc { get; set; }
    }
    public class DtoDashboardCalenderInModel : DtoBaseInModel
    {
        public List<DtoAddDashboardCalender>? dtoAddDashboardCalender { get; set; }

        [OrchrStringLength(1)]
        public string? ResetToDefault { get; set; }
    }
    public class DtoAddDashboardCalender
    {
        [IDORStrLength]
        public string? WidItemID { get; set; }

        [OrchrStringLength(1)]
        public string? DefaultFlag { get; set; }
    }
    public class DtoDashboardResetToDefaultInModel : DtoBaseInModel
    {
        [OrchrStringLength(1)]
        public string? ResetToDefault { get; set; }
    }
    public class DtoDashboardCustomizeInModel : DtoBaseInModel
    {
        public List<DtoGetCustomizeDashboardSave>? dtoAddCustomizeDashboardSave { get; set; }

        [OrchrStringLength(30)]
        public string? PType { get; set; }
    }
    public class DtoGetCustomizeDashboardSave
    {
        [Range(0, float.MaxValue)]
        public decimal ContDispSeq { get; set; }

        [Range(0, float.MaxValue)]
        public decimal ItemDispSeq { get; set; }

        [OrchrStringLength(1)]
        public string? ContDispFlag { get; set; }

        [OrchrStringLength(1)]
        public string? ItemDispFlag { get; set; }

        [IDORStrLength]
        public string? WidConID { get; set; }

        [IDORStrLength]
        public string? WidItemID { get; set; }

        [IDORStrLength]
        public string? WidConItemID { get; set; }
    }
    #endregion

    #region GetAdminNews
    public class DtoGetAdminNewsOutModel
    {
        [StringLength(4000)]
        public string? AdminNewsDesc { get; set; }
    }
    #endregion

    #region Menu
    public class DtoGetADSMenuOutModel
    {
        [IDORStrLength]
        public string? PortMenuID { get; set; }

        [StringLength(40)]
        public string? MenuName { get; set; }

        [StringLength(60)]
        public string? MenuDesc { get; set; }

        [IDORStrLength]
        public string? ParentPortMenuID { get; set; }

        [StringLength(60)]
        public string? ParentPortMenuDesc { get; set; }

        [StringLength(128)]
        public string? MenuAction { get; set; }

        [StringLength(60)]
        public string? ControllerName { get; set; }

        [StringLength(60)]
        public string? ActionName { get; set; }      
        
    }
    #endregion


}
