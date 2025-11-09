using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_ADS.OracleConnectionServices
{
    public static class Procedures
    {

        #region  Login
        public static readonly string BO_APP_VAL_LOGIN = "BO_APP_LOGIN_PKG.BO_APP_VAL_LOGIN";
        #endregion

        #region  TFA
        public static readonly string GET_TFA_INFO_APP = "BO_APP_LOGIN_PKG.GET_TFA_INFO_APP";
        public static readonly string SEND_TFA_CODE_APP = "BO_APP_LOGIN_PKG.SEND_TFA_CODE_APP";
        public static readonly string VAL_TFA_CODE_APP = "BO_APP_LOGIN_PKG.VAL_TFA_CODE_APP";
        public static readonly string VAL_COOKIE_CORE_APP = "BO_APP_LOGIN_PKG.VAL_COOKIE_CORE_APP";
        #endregion

        #region  Manage Token Details
        public static readonly string MNG_TOKEN_DTL_APP = "BO_APP_LOGIN_PKG.MNG_TOKEN_DTL_APP";
        #endregion

        #region  Token Verification
        public static readonly string VAL_TOKEN_STATUS_APP = "BO_APP_LOGIN_PKG.VAL_TOKEN_STATUS_APP";
        public static readonly string VAL_REFRESH_TOKEN = "BO_APP_LOGIN_PKG.VAL_REFRESH_TOKEN";
        #endregion

        #region  Application Log and Activity Log
        public static readonly string MNG_ACT_LOG_APP = "SET_LOG_PKG.MNG_ACT_LOG_APP";
        public static readonly string SET_LOG_APP_VALS = "BO_APP_LOGIN_PKG.SET_LOG_APP_VALS";
        #endregion

        #region  Set Group and Get Groups and Group Logo
        public static readonly string GET_APP_GROUPS = "BO_APP_LOGIN_PKG.GET_APP_GROUPS";
        public static readonly string GET_APP_GROUP_LOGO = "BO_APP_LOGIN_PKG.GET_APP_GROUP_LOGO";
        public static readonly string SET_APP_GROUP = "BO_APP_LOGIN_PKG.SET_APP_GROUP";
        #endregion

        #region  Get Sports List
        public static readonly string GET_STU_SPORTS = "API_ADS_PKG.GET_STU_SPORTS";
        #endregion

        #region  Set and Get Session
        public static readonly string GET_SESSION_VAL_APP = "BO_APP_LOGIN_PKG.GET_SESSION_VAL_APP";
        public static readonly string SET_SESSION_VAL_APP = "BO_APP_LOGIN_PKG.SET_SESSION_VAL_APP";
        public static readonly string INS_EXCLUDE_PARAMETER_LIST = "BO_APP_LOGIN_PKG.INS_EXCLUDE_PARAMETER_LIST";
        #endregion

        #region  For PII
        public static readonly string SET_PII_KEY_VALS = "BO_APP_LOGIN_PKG.SET_PII_KEY_VALS";
        #endregion

        #region  Can User Access Menu
        public static readonly string CAN_ACC_APP_MENU = "BO_APP_LOGIN_PKG.CAN_ACC_APP_MENU";
        #endregion

        #region  Logout
        public static readonly string VALIDATE_LOGOUT_APP = "BO_APP_LOGIN_PKG.VALIDATE_LOGOUT_APP";
        #endregion

        #region  Reports
        public static readonly string REP_EXPORT_ATTACH = "API_REPORTS_PKG.REP_EXPORT_ATTACH";
        public static readonly string GET_PORTAL_ATTACHE = "API_REPORTS_PKG.GET_PORTAL_ATTACHE";
        public static readonly string GET_BLOB_PATH = "API_REPORTS_PKG.GET_BLOB_PATH";
        public static readonly string CREATE_TRMT_BATID = "API_ADS_TRMT_PKG.CREATE_TRMT_BATID";
        public static readonly string IMPORT_ATTACHMENTS = "API_REPORTS_PKG.IMPORT_ATTACHMENTS";
        public static readonly string UPD_ATTACHMENTS = "API_REPORTS_PKG.UPD_ATTACHMENTS";
        public static readonly string GET_ATT_TYPE_ID = "API_REPORTS_PKG.GET_ATT_TYPE_ID";
        public static readonly string CREATE_REPORT_VALUES = "API_REP_PKG.CREATE_REPORT_VALUES";
        #endregion

        #region  ADS Reports
        public static readonly string GET_SPORT_EVENT_TYPE = "API_ADS_REPORTS_PKG.GET_SPORT_EVENT_TYPE";
        public static readonly string GET_EVENT_CAL_REPORT = "API_APP_NEWS_PKG.GET_EVENT_CAL_REPORT";
        public static readonly string GET_ROSTER_REP_SPORT = "API_APP_NEWS_PKG.GET_ROSTER_REP_SPORT";
        public static readonly string GET_K12_UNIV_ALT_KEY = "API_ADS_ANNUAL_CAL_REP_PKG.GET_K12_UNIV_ALT_KEY";
        public static readonly string GET_ADS_CLM_DTLS = "API_ADS_REPORTS_PKG.GET_ADS_CLM_DTLS";
        public static readonly string GET_ALERT_REPORT = "API_ADS_REPORTS_PKG.GET_ALERT_REPORT";
        public static readonly string GET_INSURANCE_SUMARY = "API_ADS_REPORTS_PKG.GET_INSURANCE_SUMARY";
        public static readonly string GET_STUDENT_ELIGIBILITY_EXPORT = "API_ADS_STUDENT_REPORT_PKG.GET_STUDENT_ELIGIBILITY_EXPORT";
        public static readonly string GET_STUDENT_PROVIDER = "API_ADS_STUDENT_REPORT_PKG.GET_STUDENT_PROVIDER";
        public static readonly string GET_STUDENT_CHECKLIST_REPORT = "API_ADS_STUDENT_REPORT_PKG.GET_STUDENT_CHECKLIST_REPORT";
        #endregion

        #region  AssignSports
        public static readonly string GET_NO_SPORTS_STUDETS = "API_ADS_ASGN_SPORTS_PKG.GET_NO_SPORT_STUD_DETAILS";
        public static readonly string ASSIGN_SPORTS_TO_STUD = "API_ADS_ASGN_SPORTS_PKG.ASSIGN_SPORTS_TO_STUD";
        #endregion

        #region  Covid19VaccinationEntry
        public static readonly string GET_COV19_STUD_DETAILS = "API_ADS_COV19_ENTRY_PKG.GET_COV19_STUD_DETAILS";
        public static readonly string MNG_COV19_VACC_ENTRY = "API_ADS_COV19_ENTRY_PKG.MNG_COV19_VACC_ENTRY";
        #endregion

        #region  AppointmentTimeManagement
        public static readonly string GET_APPT_CHKIN_DETAILS = "API_ADS_APPT_TIME_MNG_PKG.GET_APPT_CHKIN_DETAILS";
        public static readonly string MNG_APPT_CHKIN_TXNS = "API_ADS_APPT_TIME_MNG_PKG.MNG_APPT_CHKIN_TXNS";
        #endregion

        #region  CovidStatusReport
        public static readonly string GET_LIVE_COVID_STATUS = "API_ADS_COVID_STATUS_PKG.GET_COVID_STATUS_LIST";
        #endregion

        #region  KioskBiometricRegReport
        public static readonly string GET_STUD_CLASS = "API_ADS_KIOS_BIO_REG_REP_PKG.GET_STUDENT_CLASS";
        public static readonly string GEN_KIOS_BIO_REG_REPORT = "API_ADS_KIOS_BIO_REG_REP_PKG.GEN_KIOS_BIO_REG_REPORT";
        #endregion

        #region  StrengthMaxSheet
        public static readonly string GET_UOM_BARBELL_WEIGHT = "API_ADS_STR_MAX_SHEET_PKG.GET_UOM_BARBELL_WEIGHT";
        public static readonly string GET_STR_TRAININGS = "API_ADS_STR_MAX_SHEET_PKG.GET_STR_TRAININGS";
        public static readonly string GET_STR_ATHLETES = "API_ADS_STR_MAX_SHEET_PKG.GET_STR_ATHLETES";
        public static readonly string GET_STR_MAX_DETAILS = "API_ADS_STR_MAX_SHEET_PKG.GET_STR_MAX_SHEET_RECORDS";
        public static readonly string MNG_STR_MAX_RECORDS = "API_ADS_STR_MAX_SHEET_PKG.MNG_MAX_SHEET_TARGETS";
        #endregion

        #region ParentUsers
        public static readonly string GET_PARENT_USER_DETAILS = "API_PARENT_USER_PKG.GET_PARENT_USER_DETAILS";
        public static readonly string GET_STUDENT = "API_PARENT_USER_PKG.GET_STUDENT";
        public static readonly string INSERT_TFA_CONTACT_INFO = "API_PARENT_USER_PKG.INSERT_TFA_CONTACT_INFO";
        public static readonly string UPDATE_ATTENDED_COLLEGE_FLAG = "API_PARENT_USER_PKG.UPDATE_ATTENDED_COLLEGE_FLAG";
        public static readonly string UPDATE_ATTENDED_COLLEGE = "API_PARENT_USER_PKG.UPDATE_ATTENDED_COLLEGE";
        public static readonly string UPDATE_OPT_OUT_OF_EMAILS = "API_PARENT_USER_PKG.UPDATE_OPT_OUT_OF_EMAILS";
        public static readonly string INSERT_TERMDATE_PARENT = "API_PARENT_USER_PKG.INSERT_TERMDATE_PARENT";
        #endregion

        #region PerformanceResults
        public static readonly string GET_PR_CAMP_DETAILS = "API_ADS_PERF_RESULTS_PKG.GET_CAMP_DETAILS";
        public static readonly string GET_PR_SPORTS = "API_ADS_PERF_RESULTS_PKG.GET_SPORT_LIST";
        public static readonly string GET_PR_STUDENTS = "API_ADS_PERF_RESULTS_PKG.GET_STUD_LIST";
        public static readonly string GET_PR_TEST_LIST = "API_ADS_PERF_RESULTS_PKG.GET_TEST_LIST";
        public static readonly string GET_TEST_RESULTS = "API_ADS_PERF_RESULTS_PKG.GET_TEST_RESULTS";
        public static readonly string GET_TEST_RESULTS_DETAILS = "API_ADS_PERF_RESULTS_PKG.GET_TEST_RESULTS_DETAILS";
        public static readonly string GET_TEST_RESULTS_REPS = "API_ADS_PERF_RESULTS_PKG.GET_TEST_RESULTS_REPS";
        public static readonly string GET_TEST_RESULTS_HISTORY = "API_ADS_PERF_RESULTS_PKG.GET_TEST_RESULTS_HISTORY";
        #endregion

        #region  Search Students
        public static readonly string GET_MY_ATHLETES = "API_ADS_PKG.GET_MY_ATHLETES";
        public static readonly string GET_MY_ATHLETE = "API_ADS_SEARCH_STU_PKG.GET_MY_ATHLETES";
        #endregion

        #region  Campaign Results
        public static readonly string GET_CAMP_RESULT = "API_APP_CAMPAIGN_PKG.GET_CAMP_RESULT";
        public static readonly string GET_CAMP_PART_LIST = "API_APP_CAMPAIGN_PKG.GET_CAMP_PART_LIST";
        public static readonly string GET_CAMP_EMAIL_LIST = "API_APP_CAMPAIGN_PKG.GET_CAMP_EMAIL_LIST";
        public static readonly string GET_CAMP_SUMMARY = "API_APP_CAMPAIGN_PKG.GET_CAMP_SUMMARY";
        public static readonly string GET_CAMP_DISTR = "API_APP_CAMPAIGN_PKG.GET_CAMP_DISTR";
        #endregion

        #region  Manage Parental Access
        public static readonly string GET_PARENTS = "API_ADS_PORT_PAR_PKG.GET_PARENTS";
        public static readonly string GET_STUDENT_RECORD = "API_ADS_PORT_PAR_PKG.GET_STUDENT_RECORD";
        public static readonly string MNG_PAR_GUARDIAN = "API_ADS_PORT_PAR_PKG.MNG_PAR_GUARDIAN";
        public static readonly string GET_STATES = "API_ADS_PORT_PAR_PKG.GET_STATES";
        #endregion

        #region  Medical Record
        public static readonly string GET_STU_AOB_ATTACH = "API_ADS_MED_REC_PKG.GET_STU_AOB_ATTACH";
        public static readonly string GET_STU_MEDICAL_REC = "API_ADS_MED_REC_PKG.GET_STU_MEDICAL_REC";
        public static readonly string GET_AOB_FILE_NAME = "API_ADS_MED_REC_PKG.GET_AOB_FILE_NAME";
        public static readonly string GET_CHECK_INJURY = "API_ADS_MED_REC_PKG.GET_CHECK_INJURY";
        #endregion

        #region  AdsChartReview
        public static readonly string GET_STU_REVIEW_REC = "API_CHART_REVIEW_PKG.GET_STU_REVIEW_REC";
        public static readonly string GET_STUDENT_INFO = "API_CHART_REVIEW_PKG.GET_STUDENT_INFO";
        #endregion

        #region  Quick treatments
        public static readonly string GET_TRAINING_ROOMS = "API_QUICK_TREATMENTS_PKG.GET_TRAINING_ROOMS";
        public static readonly string GET_GROUP_SPORTS_LIST = "API_QUICK_TREATMENTS_PKG.GET_GROUP_SPORTS_LIST";
        public static readonly string GET_TREATMENT_GROUPS = "API_QUICK_TREATMENTS_PKG.GET_TREATMENT_GROUPS";
        public static readonly string GET_ATHLETIC_TRAINER = "API_QUICK_TREATMENTS_PKG.GET_ATHLETIC_TRAINER";
        public static readonly string GET_TREATMENT_LIST = "API_QUICK_TREATMENTS_PKG.GET_TREATMENT_LIST";
        public static readonly string GET_DEFAULT_DATA = "API_QUICK_TREATMENTS_PKG.GET_DEFAULT_DATA";
        public static readonly string ADD_QUICK_TREATMENT = "API_QUICK_TREATMENTS_PKG.ADD_QUICK_TREATMENT";
        #endregion

        #region  
        //public static readonly string MNG_QUICK_TREATMENT = "API_QUICK_TREATMENTS_PKG.MNG_QUICK_TREATMENT";
        public static readonly string GET_PAIN_RECORD = "API_QUICK_TREATMENTS_PKG.GET_PAIN_RECORD";
        public static readonly string MNG_INJURY_PAIN_DETAILS = "API_QUICK_TREATMENTS_PKG.MNG_INJURY_PAIN_DETAILS";
        public static readonly string MNG_DEFAULT_DATA = "API_QUICK_TREATMENTS_PKG.MNG_DEFAULT_DATA";
        public static readonly string GET_INJURY_PROGRESS = "API_QUICK_TREATMENTS_PKG.GET_INJURY_PROGRESS";
        public static readonly string MNG_INJURY_NOTES = "API_QUICK_TREATMENTS_PKG.MNG_INJURY_NOTES";
        public static readonly string GET_STU_TREATMENT_LIST = "API_QUICK_TREATMENTS_PKG.GET_STU_TREATMENT_LIST";
        public static readonly string GET_STU_TREAT_LIST = "API_QUICK_TREATMENTS_PKG.GET_STU_TREAT_LIST";
        public static readonly string GET_STUDENT_TREATMENT_LIST = "API_QUICK_TREATMENTS_PKG.GET_STUDENT_TREATMENT_LIST";
        public static readonly string GET_INJURY_PROGRESS_NOTES = "API_QUICK_TREATMENTS_PKG.GET_INJURY_PROGRESS_NOTES";
        public static readonly string GET_INJURY_NOTES = "API_QUICK_TREATMENTS_PKG.GET_INJURY_NOTES";
        public static readonly string GET_MEDICAL_ALERT = "API_QUICK_TREATMENTS_PKG.GET_MEDICAL_ALERT";
        public static readonly string UPD_PLAY_STATUS = "API_QUICK_TREATMENTS_PKG.UPD_PLAY_STATUS";
        public static readonly string GET_INJURY_NOTE = "API_QUICK_TREATMENTS_PKG.GET_INJURY_NOTE";
        public static readonly string GET_TRMT_LIST = "API_QUICK_TREATMENTS_PKG.GET_TRMT_LIST";
        public static readonly string GET_PAGE_COUNT = "API_QUICK_TREATMENTS_PKG.GET_PAGE_COUNT";
        #endregion

        #region  Strength Group
        public static readonly string GET_STR_TRN_GROUPS = "API_ADS_STR_GRP_PKG.GET_STR_TRN_GROUPS";
        public static readonly string GET_STRENGTH_SPORTS = "API_ADS_STR_GRP_PKG.GET_STRENGTH_SPORTS";
        public static readonly string MNG_STR_TRN_GRPS = "API_ADS_STR_GRP_PKG.MNG_STR_TRN_GRPS";
        public static readonly string GET_STR_ASSIGNED_ATHLETES = "API_ADS_STR_GRP_PKG.GET_STR_ASSIGNED_ATHLETES";
        public static readonly string GET_STR_SCHDULE_DTLS = "API_ADS_STR_GRP_PKG.GET_STR_SCHDULE_DTLS";
        public static readonly string INS_STRENGTH_GROUP_STU = "API_ADS_STR_GRP_PKG.INS_STRENGTH_GROUP_STU";
        public static readonly string MNG_STRENGTH_GROUP_STU = "API_ADS_STR_GRP_PKG.MNG_STRENGTH_GROUP_STU";
        public static readonly string DEL_STR_TRN_GRP_STU = "API_ADS_STR_GRP_PKG.DEL_STR_TRN_GRP_STU";
        public static readonly string INS_UNASSI_CAMP_STU = "API_ADS_STR_GRP_PKG.INS_UNASSI_CAMP_STU";
        #endregion

        #region  DoctorOrderTemplate
        public static readonly string GET_MY_DOC_ORD_TEMP = "API_DOC_ORD_TEMP_PKG.GET_MY_DOC_ORD_TEMP";
        public static readonly string GET_DOC_ORD_TEM_TRMT = "API_DOC_ORD_TEMP_PKG.GET_DOC_ORD_TEM_TRMT";
        public static readonly string GET_DOC_ORD_TEM_BODY = "API_DOC_ORD_TEMP_PKG.GET_DOC_ORD_TEM_BODY";
        public static readonly string GET_DOC_ORD_TEM_DIAG = "API_DOC_ORD_TEMP_PKG.GET_DOC_ORD_TEM_DIAG";
        public static readonly string GET_BODY_AREA = "API_DOC_ORD_TEMP_PKG.GET_BODY_AREA";
        public static readonly string GET_BODY_PART = "API_DOC_ORD_TEMP_PKG.GET_BODY_PART";
        public static readonly string GET_TREATMENTS = "API_DOC_ORD_TEMP_PKG.GET_TREATMENTS";
        public static readonly string MNG_DOC_ORD_SOP = "API_DOC_ORD_TEMP_PKG.MNG_DOC_ORD_SOP";
        public static readonly string MNG_DOC_ORD_SOP_DTLS = "API_DOC_ORD_TEMP_PKG.MNG_DOC_ORD_SOP_DTLS";
        public static readonly string MNG_BODY_AREA_PART = "API_DOC_ORD_TEMP_PKG.MNG_BODY_AREA_PART";
        #endregion

        #region  Dashboard
        public static readonly string GET_ADS_WIDGET = "DASHBOARD_ADS_PKG.GET_ADS_WIDGET";
        public static readonly string GET_ADS_CUST_WIDGET = "DASHBOARD_ADS_PKG.GET_ADS_CUST_WIDGET";
        public static readonly string GET_ADS_CAL_EVENTS = "DASHBOARD_ADS_PKG.GET_ADS_CAL_EVENTS";
        public static readonly string GET_ADS_CAL_ITEMS = "DASHBOARD_ADS_PKG.GET_ADS_CAL_ITEMS";
        public static readonly string MNG_USR_CAL_ITM_ADS = "DASHBOARD_ADS_PKG.MNG_USR_CAL_ITM_ADS";
        public static readonly string REF_DASHBOARD_ADS = "DASHBOARD_ADS_PKG.REF_DASHBOARD_ADS";
        public static readonly string MNG_USR_WID_ITM_ADS = "DASHBOARD_ADS_PKG.MNG_USR_WID_ITM_ADS";
        public static readonly string GET_ADMIN_NEWS = "DASHBOARD_ADS_PKG.GET_ADMIN_NEWS";
        #endregion

        #region  GetApplication
        public static readonly string GET_APPLICATIONS = "BO_APP_LOGIN_PKG.GET_APPLICATIONS";
        #endregion

        #region  SetApplication
        public static readonly string SET_APPLICATIONS = "BO_APP_LOGIN_PKG.SET_APPLICATIONS";
        #endregion

        #region  Get Refresh Dashboard Widget Items
        public static readonly string GET_CORE_REF_DASH_WID_ITEMS = "BO_APP_LOGIN_PKG.GET_CORE_REF_DASH_WID_ITEMS";
        #endregion

        #region  Notifications History
        public static readonly string NOTIF_GET_MESSAGE = "API_ADS_NOTIF_PKG.NOTIF_GET_MESSAGE";
        public static readonly string NOTIF_GET_ROLE_RECP = "API_ADS_NOTIF_PKG.NOTIF_GET_ROLE_RECP";
        public static readonly string NOTIF_GET_STU_DTLS = "API_ADS_NOTIF_PKG.NOTIF_GET_STU_DTLS";
        public static readonly string NOTIFY_GET_HISTORY = "API_ADS_NOTIF_PKG.NOTIFY_GET_HISTORY";
        #endregion

        #region  SearchInjury
        public static readonly string GET_STU_SEARCH_INJ = "API_SEARCH_INJ_PKG.GET_STU_SEARCH_INJ";
        public static readonly string GET_ATHLETE_DETAILS = "API_SEARCH_INJ_PKG.GET_ATHLETE_DETAILS";
        #endregion

        #region  ManageMassInjuries
        public static readonly string GET_INJ_PROVIDER = "API_ADS_PKG.GET_INJ_PROVIDER";
        public static readonly string GET_INJ_BODY_AREA = "API_ADS_PKG.GET_BODY_AREA";
        public static readonly string GET_PLAY_STATUS = "API_ADS_PKG.GET_PLAY_STATUS";
        public static readonly string GET_ATH_TRAINER = "API_ADS_PKG.GET_ATH_TRAINER";
        public static readonly string GET_DR_ORDER = "API_ADS_PKG.GET_DR_ORDER";
        public static readonly string GET_INJ_BODY_PARTS = "API_ADS_PKG.GET_INJ_BODY_PARTS";
        public static readonly string GET_INIT_EVALUATION = "API_ADS_PKG.GET_INIT_EVALUATION";
        public static readonly string GET_INJURIES = "API_ADS_PKG.GET_INJURIES";
        public static readonly string GET_INJ_STUDENTS = "API_ADS_MNG_INJ_PKG.GET_INJ_STUDENTS";
        public static readonly string GET_INJ_SITES = "API_ADS_PKG.GET_INJ_SITES";
        public static readonly string GET_SEVERITY = "API_ADS_PKG.GET_SEVERITY";
        public static readonly string GET_INJURY_LIST = "API_ADS_MNG_INJ_PKG.GET_INJURY_LIST";
        public static readonly string GET_INJ_DOCTORS = "API_ADS_PKG.GET_INJ_DOCTORS";
        public static readonly string INSERT_MASS_INJURY = "API_ADS_MNG_INJ_PKG.INSERT_MASS_INJURY";
        public static readonly string INCLUDE_INJ_STUDENTS = "API_ADS_MNG_INJ_PKG.INCLUDE_INJ_STUDENTS";
        public static readonly string GET_ATH_TRAINER_ACCESS = "API_ADS_MNG_INJ_PKG.GET_ATH_TRAINER_ACCESS";
        #endregion

        #region  FormsAndDocuments
        public static readonly string GET_ADS_FORMS_DOCS = "API_ADS_PKG.GET_ADS_FORMS_DOCS";
        #endregion

        #region  TreatmentQRCodes
        public static readonly string GET_TRMT_QR_CODE = "API_ADS_TRMT_PKG.GET_TRMT_QR_CODE";
        public static readonly string MNG_TREATMENT_DESC = "API_ADS_TRMT_PKG.MNG_TREATMENT_DESC";
        #endregion

        #region  Manage Summer Camp
        public static readonly string GET_SUMMER_CAMP = "API_MNG_SUM_CAMP_PKG.GET_SUMMER_CAMP";
        public static readonly string GET_GRADE = "API_MNG_SUM_CAMP_PKG.GET_GRADE";
        public static readonly string MANAGE_CAMP_INFO = "API_MNG_SUM_CAMP_PKG.MANAGE_CAMP_INFO";
        public static readonly string GET_CAMP_PARTICIPANT = "API_MNG_SUM_CAMP_PKG.GET_CAMP_PARTICIPANT";
        public static readonly string GET_CAMP = "API_MNG_SUM_CAMP_PKG.GET_CAMP";
        public static readonly string GET_CAMP_FORMS = "API_MNG_SUM_CAMP_PKG.GET_CAMP_FORMS";
        public static readonly string GET_OWNERS = "API_MNG_SUM_CAMP_PKG.GET_OWNERS";
        public static readonly string GET_CAMP_OWNERS = "API_MNG_SUM_CAMP_PKG.GET_CAMP_OWNERS";
        public static readonly string MANAGE_CAMP_OWNERS = "API_MNG_SUM_CAMP_PKG.MANAGE_CAMP_OWNERS";
        public static readonly string GET_CAMP_RUL_STU_CLS = "API_MNG_SUM_CAMP_PKG.GET_CAMP_RUL_STU_CLS";
        public static readonly string GET_CHECK_CAMP_COUNT = "API_MNG_SUM_CAMP_PKG.GET_CHECK_CAMP_COUNT";
        public static readonly string GET_CAMP_CUST_FORMS = "API_MNG_SUM_CAMP_PKG.GET_CAMP_CUST_FORMS";
        public static readonly string GET_CAMP_CUS_FOR_SEC = "API_MNG_SUM_CAMP_PKG.GET_CAMP_CUS_FOR_SEC";
        public static readonly string GET_CAMP_CUS_FOR_QUE = "API_MNG_SUM_CAMP_PKG.GET_CAMP_CUS_FOR_QUE";
        public static readonly string GET_CAMP_CUS_POT_ANS = "API_MNG_SUM_CAMP_PKG.GET_CAMP_CUS_POT_ANS";
        public static readonly string MNG_CAMP_CUSTOM_FORM = "API_MNG_SUM_CAMP_PKG.MNG_CAMP_CUSTOM_FORM";
        public static readonly string MNG_CAMP_CUS_FOR_SEC = "API_MNG_SUM_CAMP_PKG.MNG_CAMP_CUS_FOR_SEC";
        public static readonly string MNG_CAMP_CUS_FOR_QUE = "API_MNG_SUM_CAMP_PKG.MNG_CAMP_CUS_FOR_QUE";
        public static readonly string MNG_CAMP_CUS_POT_ANS = "API_MNG_SUM_CAMP_PKG.MNG_CAMP_CUS_POT_ANS";
        public static readonly string MNG_COPY_CAM_CUS_FOR = "API_MNG_SUM_CAMP_PKG.MNG_COPY_CAM_CUS_FOR";
        public static readonly string UPD_SORT_CUS_FOR_SEC = "API_MNG_SUM_CAMP_PKG.UPD_SORT_CUS_FOR_SEC";
        public static readonly string UPD_SORT_CUS_FOR_QUE = "API_MNG_SUM_CAMP_PKG.UPD_SORT_CUS_FOR_QUE";
        public static readonly string UPD_SORT_CUS_POT_ANS = "API_MNG_SUM_CAMP_PKG.UPD_SORT_CUS_POT_ANS";
        #endregion

        #region  Messages
        public static readonly string GET_STU_MSG_GRP = "API_MESSAGES_PKG.GET_STU_MSG_GRP";
        public static readonly string GET_STU_OWNERS = "API_MESSAGES_PKG.GET_STU_OWNERS";
        public static readonly string GET_STU_CONTEXT = "API_MESSAGES_PKG.GET_STU_CONTEXT";
        public static readonly string GET_STU_TIME_ZONE = "API_MESSAGES_PKG.GET_STU_TIME_ZONE";
        public static readonly string GET_STU_ROLES = "API_MESSAGES_PKG.GET_STU_ROLES";
        public static readonly string GET_STU_RECIPIENTS = "API_MESSAGES_PKG.GET_STU_RECIPIENTS";
        public static readonly string GET_ADMIN_RECIPIENTS = "API_MESSAGES_PKG.GET_ADMIN_RECIPIENTS";
        public static readonly string MNG_APP_MESSAGE_TXNS = "API_MESSAGES_PKG.MNG_APP_MESSAGE_TXNS";
        public static readonly string MNG_APP_MSG_CONTACT = "API_MESSAGES_PKG.MNG_APP_MSG_CONTACT";
        public static readonly string GET_ADMIN_STAFF = "API_MESSAGES_PKG.GET_ADMIN_STAFF";
        public static readonly string GET_MY_MESSAGE_TXNS = "API_MESSAGES_PKG.GET_MY_MESSAGE_TXNS";
        public static readonly string GET_MY_STU_ADMIN_RECP = "API_MESSAGES_PKG.GET_MY_STU_ADMIN_RECP";
        public static readonly string GET_MY_ADMIN_RECP = "API_MESSAGES_PKG.GET_MY_ADMIN_RECP";
        public static readonly string GET_MY_STU_MSG_RECP = "API_MESSAGES_PKG.GET_MY_STU_MSG_RECP";
        public static readonly string GET_MY_ADMIN_MSG_RECP = "API_MESSAGES_PKG.GET_MY_ADMIN_MSG_RECP";
        public static readonly string GET_MY_EDIT_MESSAGES = "API_MESSAGES_PKG.GET_MY_EDIT_MESSAGES";
        public static readonly string GET_MY_EDIT_STU_MSG = "API_MESSAGES_PKG.GET_MY_EDIT_STU_MSG";
        public static readonly string GET_MY_EDIT_ADMIN_MSG = "API_MESSAGES_PKG.GET_MY_EDIT_ADMIN_MSG";
        public static readonly string GET_TIME_ZONE = "API_MESSAGES_PKG.GET_TIME_ZONE";
        #endregion

        #region  Student Class Type
        public static readonly string GET_STU_CLASS = "API_ADS_PKG.GET_STU_CLASS";
        #endregion

        #region  SetupGoalsTherapy
        public static readonly string GET_GOAL_CATEGORY = "API_ADS_SETUP_THERAPY_PKG.GET_GOAL_CATEGORY";
        public static readonly string GET_EDIT_GOAL_CATEGORY = "API_ADS_SETUP_THERAPY_PKG.GET_EDIT_GOAL_CATEGORY";
        public static readonly string GET_GOALS = "API_ADS_SETUP_THERAPY_PKG.GET_GOALS";
        public static readonly string GET_SETUP_THERAPY_LIST = "API_ADS_SETUP_THERAPY_PKG.GET_SETUP_THERAPY_LIST";
        public static readonly string GET_THERAPY_GROUP = "API_ADS_SETUP_THERAPY_PKG.GET_THERAPY_GROUP";
        public static readonly string GET_THERAPY_GROUP_DTLS = "API_ADS_SETUP_THERAPY_PKG.GET_THERAPY_GROUP_DTLS";
        public static readonly string GET_THERAPIES = "API_ADS_SETUP_THERAPY_PKG.GET_THERAPIES";
        public static readonly string MNG_GOAL_CATEGORY = "API_ADS_SETUP_THERAPY_PKG.MNG_GOAL_CATEGORY";
        public static readonly string MNG_GOALS = "API_ADS_SETUP_THERAPY_PKG.MNG_GOALS";
        public static readonly string MNG_THERAPY = "API_ADS_SETUP_THERAPY_PKG.MNG_THERAPY";
        public static readonly string MNG_THERAPY_GROUPS = "API_ADS_SETUP_THERAPY_PKG.MNG_THERAPY_GROUPS";
        public static readonly string MNG_THERAPY_GROUP_DTLS = "API_ADS_SETUP_THERAPY_PKG.MNG_THERAPY_GROUP_DTLS";
        #endregion

        #region  Student Goals
        public static readonly string GET_STU_GOALS = "API_ADS_STU_GOALS_PKG.GET_STU_GOALS";
        public static readonly string GET_EDIT_STU_GOALS = "API_ADS_STU_GOALS_PKG.GET_EDIT_STU_GOALS";
        public static readonly string GET_PROV_NAME = "API_ADS_STU_GOALS_PKG.GET_PROV_NAME";
        public static readonly string GET_GOAL_NAME = "API_ADS_STU_GOALS_PKG.GET_GOAL_NAME";
        public static readonly string MNG_STU_GOALS = "API_ADS_STU_GOALS_PKG.MNG_STU_GOALS";
        public static readonly string GET_MASTERY_HISTORY = "API_ADS_STU_GOALS_PKG.GET_MASTERY_HISTORY";
        public static readonly string GET_STU_GOALS_SPORTS = "API_ADS_STU_GOALS_PKG.GET_STU_GOALS_SPORTS";
        #endregion

        #region  Claim Query
        public static readonly string GET_GRP_STUDENT = "API_CLAIM_QUERY_PKG.GET_GRP_STUDENT";
        public static readonly string GET_CLAIMS_DETAILS = "API_CLAIM_QUERY_PKG.GET_CLAIMS_DETAILS";
        public static readonly string GET_BILLING_ERROR = "API_ADS_PKG.GET_BILLING_ERROR";
        public static readonly string GET_BILLING_CNT = "API_CLAIM_QUERY_PKG.GET_BILLING_CNT";
        public static readonly string GET_CLAIM_HEALTH_CENTER = "API_CLAIM_QUERY_PKG.GET_CLAIM_HEALTH_CENTER";
        public static readonly string GET_CLAIM_PROVIDER_INFO = "API_CLAIM_QUERY_PKG.GET_CLAIM_PROVIDER_INFO";
        #endregion  

        #region  Company News
        public static readonly string GET_APP_COMPANY_NEWS = "API_APP_NEWS_PKG.GET_APP_COMPANY_NEWS";
        public static readonly string MNG_APP_COMP_NEWS = "API_APP_NEWS_PKG.MNG_APP_COMP_NEWS";
        #endregion

        #region  TeamEventGroup
        public static readonly string GET_TMEVNTGRP_BINDS = "API_TM_EVNT_GRP_PKG.GET_TMEVNTGRP_BINDS";
        public static readonly string MNG_TEAM_EVENT_GRP = "API_TM_EVNT_GRP_PKG.MNG_TEAM_EVENT_GRP";
        public static readonly string GET_TEAM_EVENTS = "API_TM_EVNT_GRP_PKG.GET_TEAM_EVENTS";
        public static readonly string GET_ASSIGNED_ATHLETES = "API_TM_EVNT_GRP_PKG.GET_ASSIGNED_ATHLETES";
        public static readonly string DEL_TEAM_EVENT_GRP_STU = "API_TM_EVNT_GRP_PKG.DEL_TEAM_EVENT_GRP_STU";
        public static readonly string MNG_TEAM_EVENT_GRP_STU = "API_TM_EVNT_GRP_PKG.MNG_TEAM_EVENT_GRP_STU";
        public static readonly string INS_TEAM_EVENT_STU = "API_TM_EVNT_GRP_PKG.INS_TEAM_EVENT_STU";
        #endregion

        #region  ICD10_Eff_Date
        public static readonly string Ins_ICD10_DATE = "API_ADS_PKG.INS_ICD10_DATE";
        #endregion

        #region  Get Sports Positions
        public static readonly string GET_SPORT_POSITIONS = "API_ADS_PKG.GET_SPORT_POSITIONS";
        #endregion

        #region  Getscheduled treatment queue  
        public static readonly string GET_ATH_TRAINERS = "API_ADS_SCH_TRMT_PKG.GET_ATH_TRAINERS";
        public static readonly string GET_APPROVE_QUEUE_DTLS = "API_ADS_SCHED_TRMT_QUE_PKG.GET_APPROVE_QUEUE_DTLS";
        public static readonly string GET_REP_QUEUE_DTLS = "API_ADS_SCHED_TRMT_QUE_PKG.GET_REP_QUEUE_DTLS";
        public static readonly string UPD_APPROVE_TXN = "API_ADS_SCH_TRMT_PKG.UPD_APPROVE_TXN";
        public static readonly string GET_SCH_ATHLETIC_TRAINER = "API_ADS_SCHED_TRMT_QUE_PKG.GET_ATHLETIC_TRAINER";
        public static readonly string UPD_APPROVE_REJECT_TXN = "API_ADS_SCHED_TRMT_QUE_PKG.UPD_APPROVE_REJECT_TXN";
        public static readonly string REJECT_KIO_SCH_TRMT = "API_ADS_SCHED_TRMT_QUE_PKG.REJECT_KIO_SCH_TRMT";
        public static readonly string GET_APPROVE_COUNT = "API_ADS_SCHED_TRMT_QUE_PKG.GET_APPROVE_COUNT";
        public static readonly string GET_SCH_INJ_INC = "API_ADS_SCHED_TRMT_QUE_PKG.GET_SCH_INJ_INC";
        public static readonly string GET_SCH_INJ_DTLS = "API_ADS_SCHED_TRMT_QUE_PKG.GET_SCH_INJ_DTLS";
        public static readonly string GET_KIOSK_SCH_TREATMT_DTLS = "API_ADS_SCHED_TRMT_QUE_PKG.GET_KIOSK_SCH_TREATMT_DTLS";
        #endregion

        #region  StudentReviewChartQueue
        public static readonly string GET_STU_REV_CHRT_QUE = "API_CHART_REVIEW_PKG.GET_STU_REV_CHRT_QUE";
        #endregion

        #region  StrengthManualEntry
        public static readonly string GET_ATHLETES = "API_STR_MAN_ETY_PKG.GET_ATHLETES";
        public static readonly string GET_WORKOUT = "API_STR_MAN_ETY_PKG.GET_WORKOUT";
        public static readonly string GET_SCHEDULE_HDRS = "API_STR_MAN_ETY_PKG.GET_SCHEDULE_HDRS";
        public static readonly string GET_ADD_WORKOUT = "API_STR_MAN_ETY_PKG.GET_ADD_WORKOUT";
        public static readonly string GET_ADD_MODIFIER = "API_STR_MAN_ETY_PKG.GET_ADD_MODIFIER";
        public static readonly string GET_SOURCE_GRP = "API_STR_MAN_ETY_PKG.GET_SOURCE_GRP";
        public static readonly string GET_SOURCE_STU = "API_STR_MAN_ETY_PKG.GET_SOURCE_STU";
        public static readonly string GET_STU_TRAINING = "API_STR_MAN_ETY_PKG.GET_STU_TRAINING";
        public static readonly string GET_MANAGE_SETS_REPS = "API_STR_MAN_ETY_PKG.GET_MANAGE_SETS_REPS";
        #endregion

        #region  Add Student
        public static readonly string GET_STU_RACE = "API_ADS_ADD_STU_PKG.GET_EEOC_ETHNICITIES";
        public static readonly string GET_GRP_UOM = "API_ADS_ADD_STU_PKG.GET_GRP_UOM";
        public static readonly string GET_STUDENT_CLASS = "API_ADS_ADD_STU_PKG.GET_STUDENT_CLASS";
        public static readonly string GET_ADD_STUD_DATALYS_FLAG = "API_ADS_ADD_STU_PKG.GET_DATALYS_FLAG";
        public static readonly string PORTAL_MNG_STUDENT = "API_ADS_ADD_STU_PKG.PORTAL_MNG_STUDENT";
        public static readonly string GET_STUDENT_DATA = "API_ADS_ADD_STU_PKG.GET_STUDENT_DATA";
        #endregion

        #region  Get student insurance search
        public static readonly string GET_INSURANCE_SEARCH = "API_ADS_INSURE_PKG.GET_INSURANCE_SEARCH";
        public static readonly string GET_STU_INSURANCE_DTLS = "API_ADS_INSURE_PKG.GET_STU_INSURANCE_DTLS";
        public static readonly string GET_REASON_CODES = "API_ADS_INSURE_PKG.GET_REASON_CODES";
        public static readonly string GET_BILL_PAY_OPTION_DTLS = "API_ADS_INSURE_PKG.GET_BILL_PAY_OPTION_DTLS";
        public static readonly string GET_BILL_OPTION_EDIT_FLAG = "API_ADS_PKG.GET_BILL_OPTION_EDIT_FLAG";
        public static readonly string MNG_STU_INSURANCE = "API_ADS_INSURE_PKG.MNG_STU_INSURANCE";
        public static readonly string MNG_AMD_EXTERNAL_LOOK_UP = "API_ADS_INSURE_PKG.MNG_AMD_EXTERNAL_LOOK_UP";
        public static readonly string GET_VOI_HISTORY = "API_ADS_INSURE_PKG.GET_VOI_HISTORY";
        public static readonly string GET_BIND_EDI_REJ_REASON = "API_ADS_INSURE_PKG.GET_BIND_EDI_REJ_REASON";
        public static readonly string MNG_AMD_EXTERNAL_LOOKUP = "API_APP_STUDENT_INSURANCE_PKG.MNG_AMD_EXTERNAL_LOOKUP";
        public static readonly string PORTAL_ADD_INSURANCE_INFO = "API_APP_STUDENT_INSURANCE_PKG.PORTAL_ADD_INSURANCE_INFO";
        public static readonly string GET_CARRIER_INFO = "API_APP_STUDENT_INSURANCE_PKG.GET_CARRIER_INFO";
        public static readonly string MNG_APP_BILL_PAY_OPT = "API_APP_STUDENT_INSURANCE_PKG.MNG_APP_BILL_PAY_OPT";

        #endregion

        #region  Set Up Role Menus
        public static readonly string GET_GRP_ADMIN_ROLES = "API_ADS_ROLES_PKG.GET_GRP_ADMIN_ROLES";
        public static readonly string GET_ROLE_WIDGET_ITEM = "API_ADS_ROLES_PKG.GET_ROLE_WIDGET_ITEM";
        public static readonly string GET_ADM_ROLE_USERS = "API_ADS_ROLES_PKG.GET_ADM_ROLE_USERS";
        public static readonly string MNG_ROLE_WID_ITEMS = "API_ADS_ROLES_PKG.MNG_ROLE_WID_ITEMS";
        public static readonly string DEL_ADMIN_ROLES = "API_ADS_ROLES_PKG.DEL_ADMIN_ROLES";
        public static readonly string ROLE_ACT_DEACTIVATE = "API_ADS_ROLES_PKG.ROLE_ACT_DEACTIVATE";
        public static readonly string MNG_GRP_ROLE_USERS = "API_ADS_ROLES_PKG.MNG_GRP_ROLE_USERS";
        #endregion

        #region  Injury Incident Common Partial View
        public static readonly string MNG_INJ_INC_ATH_DOC = "API_INJ_INC_COM_PKG.MNG_INJ_INC_ATH_DOC";
        public static readonly string MNG_ADD_SPORT_LOC = "API_INJ_INC_COM_PKG.MNG_ADD_SPORT_LOC";
        public static readonly string MNG_ADD_PRO_GEARS = "API_INJ_INC_COM_PKG.MNG_ADD_PRO_GEARS";
        public static readonly string GET_INJ_SPORT_LOC = "API_INJ_INC_COM_PKG.GET_INJ_SPORT_LOC";
        public static readonly string GET_INJ_PROTECT_GEAR = "API_INJ_INC_COM_PKG.GET_INJ_PROTECT_GEAR";
        public static readonly string GET_INJ_INC_LOG_TRAINER = "API_INJ_INC_COM_PKG.GET_INJ_INC_LOG_TRAINER";
        #endregion

        #region  Add Injury Incident Partial View
        public static readonly string MNG_INJ_BACKGROUND = "API_ADD_INJ_INC_PKG.MNG_INJ_BACKGROUND";
        public static readonly string MANAGE_INJ_INC_DTLS = "API_ADD_INJ_INC_PKG.MANAGE_INJ_INC_DTLS";
        public static readonly string GET_INJ_PAGE_LOAD_DT = "API_ADD_INJ_INC_PKG.GET_INJ_PAGE_LOAD_DT";
        public static readonly string GET_CHANGE_DATALYS = "API_ADD_INJ_INC_PKG.GET_CHANGE_DATALYS";
        public static readonly string GET_LOAD_INJURY_INC = "API_ADD_INJ_INC_PKG.GET_LOAD_INJURY_INC";
        public static readonly string GET_DATALYS_SPORT_EX = "API_ADD_INJ_INC_PKG.GET_DATALYS_SPORT_EX";
        public static readonly string GET_INJ_SUPER_PROVID = "API_ADD_INJ_INC_PKG.GET_INJ_SUPER_PROVID";
        public static readonly string GET_LOG_ATH_TRAINER = "API_ADD_INJ_INC_PKG.GET_LOG_ATH_TRAINER";
        public static readonly string GET_DATALYS_REC = "API_ADD_INJ_INC_PKG.GET_DATALYS_REC";
        public static readonly string GET_INJ_INC_DTLS = "API_ADD_INJ_INC_PKG.GET_INJ_INC_DTLS";
        public static readonly string GET_DAT_INJ_INC_DTLS = "API_ADD_INJ_INC_PKG.GET_DAT_INJ_INC_DTLS";
        public static readonly string GET_INJ_INC_TAB_DATA = "API_ADD_INJ_INC_PKG.GET_INJ_INC_TAB_DATA";
        #endregion

        #region  Injury Incident
        public static readonly string GET_INJ_STU_DTLS = "API_INJ_INC_PKG.GET_INJ_STU_DTLS";
        public static readonly string GET_MY_INJ_INCIDENT = "API_INJ_INC_PKG.GET_MY_INJ_INCIDENT";
        public static readonly string GET_MY_INJ_DTLS = "API_INJ_INC_PKG.GET_MY_INJ_DTLS";
        public static readonly string MNG_INJURY_INCIDENTS = "API_INJ_INC_PKG.MNG_INJURY_INCIDENTS";
        public static readonly string GET_INJ_INC_MED_ALTS = "API_INJ_INC_PKG.GET_INJ_INC_MED_ALTS";
        #endregion

        #region  Add Injury Incident Info Partial View
        public static readonly string GET_INJ_INC_SPORTS = "API_INJ_INC_INFO_PKG.GET_INJ_INC_SPORTS";
        public static readonly string GET_INJ_ATH_TRAINER = "API_INJ_INC_INFO_PKG.GET_INJ_ATH_TRAINER";
        public static readonly string GET_INJ_SUPERVISING = "API_INJ_INC_INFO_PKG.GET_INJ_SUPERVISING";
        public static readonly string GET_INJ_INC_INF_DTLS = "API_INJ_INC_INFO_PKG.GET_INJ_INC_INF_DTLS";
        public static readonly string GET_INJ_DOC_ORDER = "API_INJ_INC_INFO_PKG.GET_INJ_DOC_ORDER";
        public static readonly string GET_INJ_INC_INJURY = "API_INJ_INC_INFO_PKG.GET_INJ_INC_INJURY";
        public static readonly string GET_INJURY_DETAILS = "API_INJ_INC_INFO_PKG.GET_INJURY_DETAILS";
        public static readonly string MNG_INJURY_DETAILS = "API_INJ_INC_INFO_PKG.MNG_INJURY_DETAILS";
        public static readonly string GET_INJURY_SITES = "API_INJ_INC_INFO_PKG.GET_INJURY_SITES";
        public static readonly string GET_INJURY_SEVERITY = "API_INJ_INC_INFO_PKG.GET_INJURY_SEVERITY";
        public static readonly string GET_INJURY_BODY_PART = "API_INJ_INC_INFO_PKG.GET_INJURY_BODY_PART";
        public static readonly string GET_ATH_INJ_DETAILS = "API_INJ_INC_INFO_PKG.GET_ATH_INJ_DETAILS";
        public static readonly string GET_INJURY_DOCTORS = "API_INJ_INC_INFO_PKG.GET_INJURY_DOCTORS";
        public static readonly string GET_INJURY_EDIT_DETS = "API_INJ_INC_INFO_PKG.GET_INJURY_EDIT_DETS";
        public static readonly string GET_INJ_ENC_STS = "API_INJ_INC_INFO_PKG.GET_INJ_ENC_STS";
        public static readonly string GET_INJ_DTL_ENC_STS = "API_INJ_INC_INFO_PKG.GET_INJ_DTL_ENC_STS";
        public static readonly string MNG_INJ_DTL_ENC_STS = "API_INJ_INC_INFO_PKG.MNG_INJ_DTL_ENC_STS";
        public static readonly string GET_INJ_INC_BODY_AREA = "API_INJ_INC_INFO_PKG.GET_INJ_INC_BODY_AREA";
        public static readonly string GET_INJ_INC_PLAY_STATUS = "API_INJ_INC_INFO_PKG.GET_INJ_INC_PLAY_STATUS";
        public static readonly string GET_INJ_INC_INT_EVAL = "API_INJ_INC_INFO_PKG.GET_INJ_INC_INT_EVAL";
        #endregion

        #region  Add Injury Incident More Info Partial View
        public static readonly string GET_INJURY_ACTIONS = "API_INJ_MOR_INFO_PKG.GET_INJURY_ACTIONS";
        public static readonly string GET_INJ_ATH_DOCTORS = "API_INJ_MOR_INFO_PKG.GET_INJ_ATH_DOCTORS";
        public static readonly string GET_INJ_INC_INJURY_MECH = "API_INJ_MOR_INFO_PKG.GET_INJ_INC_INJURY_MECH";
        public static readonly string GET_INJ_INC_INJURY_ONSET = "API_INJ_MOR_INFO_PKG.GET_INJ_INC_INJURY_ONSET";
        public static readonly string GET_INJ_INC_SPORT_ACT = "API_INJ_MOR_INFO_PKG.GET_INJ_INC_SPORT_ACT";
        public static readonly string GET_INJ_INC_SPORT_ENV = "API_INJ_MOR_INFO_PKG.GET_INJ_INC_SPORT_ENV";
        public static readonly string GET_INJ_INC_GROUND_SUR = "API_INJ_MOR_INFO_PKG.GET_INJ_INC_GROUND_SUR";
        public static readonly string GET_INJ_INC_SPORT_SEA = "API_INJ_MOR_INFO_PKG.GET_INJ_INC_SPORT_SEA";
        #endregion

        #region  Add Injury Incident Evaluation Partial View
        public static readonly string GET_INJ_EVAL_TYPES = "API_PV_INJ_EVAL_PKG.GET_INJ_EVAL_TYPES";
        public static readonly string GET_INJ_EVAL_HDRS = "API_PV_INJ_EVAL_PKG.GET_INJ_EVAL_HDRS";
        #endregion

        #region  Add Injury Incident Referral Partial View
        public static readonly string GET_INJ_INC_REFERRAL = "API_PV_INJ_REFER_PKG.GET_INJ_INC_REFERRAL";
        public static readonly string GET_INJ_INC_REF_TO = "API_PV_INJ_REFER_PKG.GET_INJ_INC_REF_TO";
        public static readonly string GET_INJ_INC_REF_BY = "API_PV_INJ_REFER_PKG.GET_INJ_INC_REF_BY";
        public static readonly string GET_INJ_REF_DET = "API_PV_INJ_REFER_PKG.GET_INJ_REF_DET";
        public static readonly string GET_INJ_REF_LOAD_DET = "API_PV_INJ_REFER_PKG.GET_INJ_REF_LOAD_DET";
        public static readonly string INS_ADS_INJ_REFERRAL = "API_PV_INJ_REFER_PKG.INS_ADS_INJ_REFERRAL";
        #endregion

        #region  Add Injury Incident Notes Partial View
        public static readonly string GET_INJ_MED_NOTES = "API_PV_INJ_NOTES_PKG.GET_INJ_MED_NOTES";
        public static readonly string GET_INJ_NOTE_TYPES = "API_PV_INJ_NOTES_PKG.GET_INJ_NOTE_TYPES";
        public static readonly string GET_INJ_REHAP_NOTES = "API_PV_INJ_NOTES_PKG.GET_INJ_REHAP_NOTES";
        public static readonly string MNG_INJURY_NOTE = "API_PV_INJ_NOTES_PKG.MNG_INJURY_NOTE";
        public static readonly string GET_INJ_NOT_ATH_TRAI = "API_PV_INJ_NOTES_PKG.GET_INJ_NOT_ATH_TRAI";
        #endregion

        #region  Add Injury Incident Attachments Partial View
        public static readonly string GET_INJ_ATTACH_TYPES = "API_INJ_ATTACH_PKG.GET_INJ_ATTACH_TYPES";
        public static readonly string GET_INJ_ATTACHMENTS = "API_INJ_ATTACH_PKG.GET_INJ_ATTACHMENTS";
        #endregion

        #region  Add Injury Incident Datalys Partial View
        public static readonly string GET_DAT_PG_LOAD_DTLS = "API_INJ_DATALYS_PKG.GET_DAT_PG_LOAD_DTLS";
        public static readonly string GET_INJ_DATALYS_SIM = "API_INJ_DATALYS_PKG.GET_INJ_DATALYS_SIM";
        public static readonly string GET_DATALYS_INJ_DTLS = "API_INJ_DATALYS_PKG.GET_DATALYS_INJ_DTLS";
        public static readonly string GET_DATALYS_CONC_QUE = "API_INJ_DATALYS_PKG.GET_DATALYS_CONC_QUE";
        public static readonly string GET_DATALYS_CONCUS = "API_INJ_DATALYS_PKG.GET_DATALYS_CONCUS";
        public static readonly string GET_DAT_CONC_RESOL = "API_INJ_DATALYS_PKG.GET_DAT_CONC_RESOL";
        public static readonly string MANAGE_DAT_INJ_INC = "API_INJ_DATALYS_PKG.MANAGE_DAT_INJ_INC";
        public static readonly string GET_TEAM_EVE_VAL = "API_INJ_DATALYS_PKG.GET_TEAM_EVE_VAL";
        public static readonly string GET_DAT_INJ_MECH = "API_INJ_DATALYS_PKG.GET_DAT_INJ_MECH";
        public static readonly string GET_DAT_POSITION = "API_INJ_DATALYS_PKG.GET_DAT_POSITION";
        public static readonly string GET_DAT_ACTIVITY = "API_INJ_DATALYS_PKG.GET_DAT_ACTIVITY";
        public static readonly string GET_DAT_OUTCOMES = "API_INJ_DATALYS_PKG.GET_DAT_OUTCOMES";
        public static readonly string GET_DAT_LOCATIONS = "API_INJ_DATALYS_PKG.GET_DAT_LOCATIONS";
        public static readonly string GET_DAT_TEAM_EVENTS = "API_INJ_DATALYS_PKG.GET_DAT_TEAM_EVENTS";
        public static readonly string GET_DAT_SEGEVENTS = "API_INJ_DATALYS_PKG.GET_DAT_SEGEVENTS";
        #endregion

        #region  Add Injury Incident Concussion Partial View
        public static readonly string GET_INJ_CONCUSS_HDRS = "API_INJ_CONCUSS_PKG.GET_INJ_CONCUSS_HDRS";
        public static readonly string GET_INJ_CONCUSS_DTLS = "API_INJ_CONCUSS_PKG.GET_INJ_CONCUSS_DTLS";
        public static readonly string GET_CON_ATH_TRAINERS = "API_INJ_CONCUSS_PKG.GET_CON_ATH_TRAINERS";
        public static readonly string MNG_CONCUS_CHKLISTS = "API_INJ_CONCUSS_PKG.MNG_CONCUS_CHKLISTS";
        public static readonly string GET_REP_TREATMENT = "API_INJ_CONCUSS_PKG.GET_REP_TREATMENT";
        public static readonly string GET_REP_TRMT_DTLS = "API_INJ_CONCUSS_PKG.GET_REP_TRMT_DTLS";
        #endregion

        #region  Billing Queue
        public static readonly string GET_MY_HEALTH_CENTER = "API_BILL_QUEUE_PKG.GET_MY_HEALTH_CENTER";
        public static readonly string GET_HC_ERRORS = "API_BILL_QUEUE_PKG.GET_HC_ERRORS";
        public static readonly string GET_ADS_BILL_QUEUE = "API_BILL_QUEUE_PKG.GET_ADS_BILL_QUEUE";
        public static readonly string GET_BILLING_QUEUE = "API_BILL_QUEUE_PKG.GET_BILLING_QUEUE";
        public static readonly string GET_SUPERVISING_PROVIDER = "API_BILL_QUEUE_PKG.GET_SUPERVISING_PROVIDER";
        public static readonly string MNG_MANUAL_CLAIMS = "API_BILL_QUEUE_PKG.MNG_MANUAL_CLAIMS";
        public static readonly string VALIDATE_AMD_VISIT = "API_BILL_QUEUE_PKG.VALIDATE_AMD_VISIT";
        public static readonly string GET_AMD_ERRORS = "API_BILL_QUEUE_PKG.GET_AMD_ERRORS";
        public static readonly string AMD_BILLING_BCH = "API_BILL_QUEUE_PKG.AMD_BILLING_BCH";
        #endregion

        #region  BILLING
        public static readonly string GET_BILL_ERROR_DTLS = "API_ADS_BILLING_PKG.GET_BILL_ERROR_DTLS";
        public static readonly string GET_BILL_CLAIM_STATUS = "API_ADS_BILLING_PKG.GET_BILL_CLAIM_STATUS";
        public static readonly string GET_STU_CLAIM_DTLS = "API_ADS_BILLING_PKG.GET_STU_CLAIM_DTLS";
        public static readonly string GET_DIAGNOSIS = "API_ADS_BILLING_PKG.GET_DIAGNOSIS";
        public static readonly string GET_BILLING_NOTES = "API_ADS_BILLING_PKG.GET_BILLING_NOTES";
        public static readonly string MNG_BILLING_NOTE = "API_ADS_BILLING_PKG.MNG_BILLING_NOTE";
        public static readonly string GET_ATTACHMENTS = "API_ADS_BILLING_PKG.GET_ATTACHMENTS";
        public static readonly string GET_ATTACHMENT_TYPES = "API_ADS_BILLING_PKG.GET_ATTACHMENT_TYPES";
        public static readonly string MNG_ATTACHMENT_DOCS = "API_ADS_BILLING_PKG.MNG_ATTACHMENT_DOCS";
        public static readonly string GET_BILLING_DX_CODE = "API_ADS_BILLING_PKG.GET_BILLING_DX_CODE";
        public static readonly string GET_BILLING_PROCEDURE_CODE = "API_ADS_BILLING_PKG.GET_BILLING_PROCEDURE_CODE";
        public static readonly string MNG_ADS_DX_CODES = "API_ADS_BILLING_PKG.MNG_ADS_DX_CODES";
        public static readonly string MNG_ADS_PROC_CODES = "API_ADS_BILLING_PKG.MNG_ADS_PROC_CODES";
        public static readonly string GET_PROC_REASON_CODE = "API_ADS_BILLING_PKG.GET_PROC_REASON_CODE";
        #endregion

        #region  Student Home 
        public static readonly string GET_STU_DETAILS = "API_ADS_STU_HOME_PKG.GET_STU_DETAILS";
        public static readonly string GET_STU_IMAGE = "API_ADS_STU_HOME_PKG.GET_STU_IMAGE";
        public static readonly string GET_STU_ATT_TYP_ID = "API_ADS_STU_HOME_PKG.GET_STU_ATT_TYP_ID";
        #endregion

        #region  Student Home --> Alerts tab
        public static readonly string GET_STU_ALLERGY_TYPES = "API_ADS_ALERTS_PKG.GET_STU_ALLERGY_TYPES";
        public static readonly string GET_STU_ALLERGY_DTLS = "API_ADS_ALERTS_PKG.GET_STU_ALLERGY_DTLS";
        public static readonly string MNG_STU_ALLERGY = "API_ADS_ALERTS_PKG.MNG_STU_ALLERGY";
        public static readonly string GET_STU_ALLERGY_DESC = "API_ADS_ALERTS_PKG.GET_STU_ALLERGY_DESC";
        #endregion

        #region  Student Home --> Other sports tab
        public static readonly string GET_STU_OTHERS_SPORTS = "API_ADS_OTHER_SPORTS_PKG.GET_STU_OTHERS_SPORTS";
        public static readonly string GET_SPORTS = "API_ADS_OTHER_SPORTS_PKG.GET_SPORTS";
        public static readonly string MNG_STU_OTHERS_SPORTS = "API_ADS_OTHER_SPORTS_PKG.MNG_STU_OTHERS_SPORTS";
        #endregion

        #region  Alerts
        public static readonly string GET_ALERTS = "API_ADS_PKG.GET_ALERTS";
        #endregion

        #region  select students
        public static readonly string GET_MY_ATHLETES_TEMP = "API_MESSAGES_PKG.GET_MY_ATHLETES_TEMP";
        #endregion

        #region  Pain
        public static readonly string GET_PAIN_SCALE = "API_PV_PAIN_PKG.GET_PAIN_SCALE";
        public static readonly string GET_PAIN_STATUS = "API_PV_PAIN_PKG.GET_PAIN_STATUS";
        public static readonly string GET_PAIN_SEVERITIES = "API_PV_PAIN_PKG.GET_PAIN_SEVERITIES";
        public static readonly string GET_PAIN_LEVEL = "API_PV_PAIN_PKG.GET_PAIN_LEVEL";
        #endregion

        #region  ADS New User Registration
        public static readonly string GET_NEW_STU_USER_INFO = "API_ADS_PORTAL_USER_PKG.GET_NEW_STU_USER_INFO";
        public static readonly string ADS_NEW_USER_SEND_INVITE = "API_ADS_PORTAL_USER_PKG.ADS_NEW_USER_SEND_INVITE";
        #endregion

        #region  Ads portal user
        public static readonly string GET_ADS_PORTAL_USER = "API_ADS_PORTAL_USER_PKG.GET_ADS_PORTAL_USER";
        public static readonly string DEL_ADS_APP_TFA_CONTACT = "API_ADS_PORTAL_USER_PKG.DEL_ADS_APP_TFA_CONTACT";
        public static readonly string UNLOCK_ADS_USER_APP = "API_ADS_PORTAL_USER_PKG.UNLOCK_ADS_USER_APP";
        public static readonly string ACTIVATE_ADS_USER_APP = "API_ADS_PORTAL_USER_PKG.ACTIVATE_ADS_USER_APP";
        public static readonly string INS_ADS_APP_TFA_CONTACT = "API_ADS_PORTAL_USER_PKG.INS_ADS_APP_TFA_CONTACT";
        public static readonly string REQ_ADS_NEW_USER_INVITES = "API_ADS_PORTAL_USER_PKG.REQ_ADS_NEW_USER_INVITES";
        public static readonly string VAL_STU_CON_INFO = "API_ADS_PORTAL_USER_PKG.VAL_STU_CON_INFO";
        public static readonly string GET_TIME_ZONES = "API_ADS_PORTAL_USER_PKG.GET_TIME_ZONES";
        public static readonly string UNLOCK_SELF_REG_INVITE = "SELF_REG_CORP_PKG.UNLOCK_SELF_REG_INVITE";
        #endregion

        #region  Company Users       
        public static readonly string CHK_EMAIL_CELL_SEARCH_USER = "API_ADS_ADMIN_USER_PKG.CHK_EMAIL_CELL_SEARCH_USER";
        public static readonly string CHK_EMAIL_OR_CELL = "API_ADS_ADMIN_USER_PKG.CHK_EMAIL_OR_CELL";
        public static readonly string DEL_TFA_CONTACT_ADMIN_USERS = "API_ADS_ADMIN_USER_PKG.DEL_TFA_CONTACT_ADMIN_USERS";
        public static readonly string GET_ADMIN_USERS = "API_ADS_ADMIN_USER_PKG.GET_ADMIN_USERS";
        public static readonly string GET_ADS_WIDGETS_MENUS = "API_ADS_ADMIN_USER_PKG.GET_ADS_WIDGETS_MENUS";
        public static readonly string GET_CLAIMS_ATTACHMENTS = "API_ADS_ADMIN_USER_PKG.GET_CLAIMS_ATTACHMENTS";
        public static readonly string GET_DEPARTMENTS = "API_ADS_ADMIN_USER_PKG.GET_DEPARTMENTS";
        public static readonly string GET_GRP_ROLES = "API_ADS_ADMIN_USER_PKG.GET_GRP_ROLES";
        public static readonly string GET_GRP_SPORTS = "API_ADS_ADMIN_USER_PKG.GET_GRP_SPORTS";
        public static readonly string GET_MY_STUDENTS = "API_ADS_ADMIN_USER_PKG.GET_MY_STUDENTS";
        public static readonly string GET_PROV_SEL_TYPE = "API_ADS_ADMIN_USER_PKG.GET_PROV_SEL_TYPE";
        public static readonly string GET_PROVIDER_INFO = "API_ADS_ADMIN_USER_PKG.GET_PROVIDER_INFO";
        public static readonly string GET_ROLES = "API_ADS_ADMIN_USER_PKG.GET_ROLES";
        public static readonly string GET_SEL_EMP_INFO = "API_ADS_ADMIN_USER_PKG.GET_SEL_EMP_INFO";
        public static readonly string GET_TRA_SEL_SPORTS = "API_ADS_ADMIN_USER_PKG.GET_TRA_SEL_SPORTS";
        public static readonly string GET_USER_TYPE = "API_ADS_ADMIN_USER_PKG.GET_USER_TYPE";
        public static readonly string GRANT_ADMIN_TO_PORTAL_USER = "API_ADS_ADMIN_USER_PKG.GRANT_ADMIN_TO_PORTAL_USER";
        public static readonly string INSERT_NOTES_ADMIN_USER = "API_ADS_ADMIN_USER_PKG.INSERT_NOTES_ADMIN_USER";
        public static readonly string INSERT_TERMDATE_ADMIN_USER = "API_ADS_ADMIN_USER_PKG.INSERT_TERMDATE_ADMIN_USER";
        public static readonly string MANAGE_CLAIMS_ATTACHMENTS = "API_ADS_ADMIN_USER_PKG.MANAGE_CLAIMS_ATTACHMENTS";
        public static readonly string MNG_TFA_CON_INFO_ADMIN_USER = "API_ADS_ADMIN_USER_PKG.MNG_TFA_CON_INFO_ADMIN_USER";
        public static readonly string MNG_TFA_CON_INFO_PORTAL_USER = "API_ADS_ADMIN_USER_PKG.MNG_TFA_CON_INFO_PORTAL_USER";
        public static readonly string POP_EXTERNAL_ADMIN_USER = "API_ADS_ADMIN_USER_PKG.POP_EXTERNAL_ADMIN_USER";
        public static readonly string POP_GRP_ADM_USER_DEPT = "API_ADS_ADMIN_USER_PKG.POP_GRP_ADM_USER_DEPT";
        public static readonly string POP_GRP_ADM_USER_PROV = "API_ADS_ADMIN_USER_PKG.POP_GRP_ADM_USER_PROV";
        public static readonly string POP_GRP_ADM_USER_ROLES = "API_ADS_ADMIN_USER_PKG.POP_GRP_ADM_USER_ROLES";
        public static readonly string POP_GRP_ADM_USER_SPORTS = "API_ADS_ADMIN_USER_PKG.POP_GRP_ADM_USER_SPORTS";
        public static readonly string RESET_PWD_ADMIN_USER = "API_ADS_ADMIN_USER_PKG.RESET_PWD_ADMIN_USER";
        public static readonly string UNLOCK_ADMIN_USER = "API_ADS_ADMIN_USER_PKG.UNLOCK_ADMIN_USER";
        public static readonly string UPD_DOB_ADMIN_USER = "API_ADS_ADMIN_USER_PKG.UPD_DOB_ADMIN_USER";
        public static readonly string UPD_STAFF_ID_ADMIN_USER = "API_ADS_ADMIN_USER_PKG.UPD_STAFF_ID_ADMIN_USER";
        #endregion

        #region  ADS ATTACHMENTS
        public static readonly string UPLOAD_BYTE_ATTACHMENT = "API_ADS_ATT_PKG.UPLOAD_BYTE_ATTACHMENT";
        public static readonly string DOWNLOAD_BYTE_ATTACHMENT = "API_ADS_ATT_PKG.DOWNLOAD_BYTE_ATTACHMENT";
        public static readonly string UPDATE_ATT_DESC = "API_ADS_ATT_PKG.UPDATE_ATT_DESC";
        public static readonly string UPDATE_GRP_ATT_INFO = "API_ADS_ATT_PKG.UPDATE_GRP_ATT_INFO";
        public static readonly string DELETE_ATTACHMENT = "API_ADS_ATT_PKG.DELETE_ATTACHMENT";
        public static readonly string UPLOAD_PORT_BYTE_ATTACHMENT = "API_ADS_ATT_PKG.UPLOAD_PORT_BYTE_ATTACHMENT";
        public static readonly string DOWNLOAD_PORT_BYTE_ATTACHMENT = "API_ADS_ATT_PKG.DOWNLOAD_PORT_BYTE_ATTACHMENT";
        public static readonly string MNG_PROFILE_ATTACHMENTS = "API_ADS_ATT_PKG.MNG_PROFILE_ATTACHMENTS";
        public static readonly string GET_PORTAL_ATTACH = "API_REPORTS_PKG.GET_PORTAL_ATTACH";
        #endregion

        #region  RiskAnalysisReport
        public static readonly string GET_RISK_REPORTS = "API_ADS_RISK_REP_PKG.GET_RISK_REPORTS";
        #endregion

        #region  KIOSK Banner Message
        public static readonly string GET_KIOSK_BAN_MSG = "API_ADS_KIOSK_BAN_MSG_PKG.GET_KIOSK_BAN_MSG";
        public static readonly string GET_LOCATIONS = "API_ADS_PKG.GET_LOCATIONS";
        public static readonly string MNG_KIOSK_MSG = "API_ADS_KIOSK_BAN_MSG_PKG.MNG_KIOSK_MSG";
        #endregion

        #region  Ads Events Calendar
        public static readonly string GET_EVENT_CALENDAR = "API_ADS_EVENT_CAL_PKG.GET_EVENT_CALENDAR";
        public static readonly string GET_EVENT_TYPES = "API_ADS_EVENT_CAL_PKG.GET_EVENT_TYPES";
        public static readonly string GET_STU_EVENT_TIME_DTLS = "API_ADS_EVENT_CAL_PKG.GET_STU_EVENT_TIME_DTLS";
        public static readonly string GET_EVENT_SEASON = "API_ADS_EVENT_CAL_PKG.GET_EVENT_SEASON";
        public static readonly string GET_EVENT_VENUES = "API_ADS_EVENT_CAL_PKG.GET_EVENT_VENUES";
        public static readonly string GET_EVENT_SURFACES = "API_ADS_EVENT_CAL_PKG.GET_EVENT_SURFACES";
        public static readonly string GET_EDIT_PARTICIPANT_DTLS = "API_ADS_EVENT_CAL_PKG.GET_EDIT_PARTICIPANT_DTLS";
        public static readonly string INS_ADS_COPY_EVENTS = "API_ADS_EVENT_CAL_PKG.INS_ADS_COPY_EVENTS";
        public static readonly string GET_TIMESLOT_CONTEXT = "API_ADS_EVENT_CAL_PKG.GET_TIMESLOT_CONTEXT";
        public static readonly string GET_PARTICIPANT_CNT = "API_ADS_EVENT_CAL_PKG.GET_PARTICIPANT_CNT";
        public static readonly string GET_COVERED_BY_TRAINER = "API_ADS_EVENT_CAL_PKG.GET_COVERED_BY_TRAINER";
        public static readonly string GET_EVENT_EQUIPMENT = "API_ADS_EVENT_CAL_PKG.GET_EVENT_EQUIPMENT";
        public static readonly string GET_PARTICIPANT_DTLS = "API_ADS_EVENT_CAL_PKG.GET_PARTICIPANT_DTLS";
        public static readonly string GET_DATALYS_FLAG = "API_ADS_EVENT_CAL_PKG.GET_DATALYS_FLAG";
        public static readonly string INS_ADS_SPORTS_PART = "API_ADS_EVENT_CAL_PKG.INS_ADS_SPORTS_PART";
        public static readonly string MNG_ADS_SPORT_EVENTS = "API_ADS_EVENT_CAL_PKG.MNG_ADS_SPORT_EVENTS";
        public static readonly string GET_STUDENT_DTLS = "API_ADS_EVENT_CAL_PKG.GET_STUDENT_DTLS";
        public static readonly string GET_EVENT_DETAILS = "API_ADS_EVENT_CAL_PKG.GET_EVENT_DETAILS";
        public static readonly string INS_MULTI_EVENTS = "API_ADS_EVENT_CAL_PKG.INS_MULTI_EVENTS";
        public static readonly string GET_PRINT_SCHEDULE = "API_ADS_EVENT_CAL_PKG.GET_PRINT_SCHEDULE";
        public static readonly string MNG_TASK_SCH_DTLS = "API_ADS_EVENT_CAL_PKG.MNG_TASK_SCH_DTLS";
        #endregion

        #region  task scheduler
        public static readonly string GET_TASK_SCH_DTLS = "API_ADS_EVENT_CAL_PKG.GET_TASK_SCH_DTLS";
        #endregion

        #region  PV Pain Level
        public static readonly string GET_PAIN_SCALES = "API_PV_ADS_PAIN_LEVEL_PKG.GET_PAIN_SCALES";
        public static readonly string GET_PAIN_SEVERITY = "API_PV_ADS_PAIN_LEVEL_PKG.GET_PAIN_SEVERITY";
        public static readonly string GET_ADS_PAIN_STATUS = "API_PV_ADS_PAIN_LEVEL_PKG.GET_ADS_PAIN_STATUS";
        public static readonly string MNG_PAIN_LEVEL_DTLS = "API_PV_ADS_PAIN_LEVEL_PKG.MNG_PAIN_LEVEL_DTLS";
        public static readonly string GET_INJ_INC_PAIN_LEVEL = "API_PV_ADS_PAIN_LEVEL_PKG.GET_INJ_INC_PAIN_LEVEL";
        public static readonly string MNG_INJURY_PAIN_DTLS = "API_PV_ADS_PAIN_LEVEL_PKG.MNG_INJURY_PAIN_DTLS";
        #endregion

        #region  PV Strength Coaches
        public static readonly string GET_GRP_STR_COACHES = "API_PV_STR_COACH_PKG.GET_GRP_STR_COACHES";
        #endregion

        #region  Family Saving Report
        public static readonly string GET_HEALTH_CENTER = "API_ADS_FAMILY_SAVING_RPT_PKG.GET_HEALTH_CENTER";
        public static readonly string GET_ACADEMIC_MONTH = "API_ADS_FAMILY_SAVING_RPT_PKG.GET_ACADEMIC_MONTH";
        public static readonly string GET_FAMILY_SAVING = "API_ADS_FAMILY_SAVING_RPT_PKG.GET_FAMILY_SAVING";
        #endregion

        #region  Referral Payment
        public static readonly string GET_REFERRAL_PAYMENT = "API_REFERRAL_PAYMENT_PKG.GET_REFERRAL_PAYMENT";
        public static readonly string UPD_ADS_REF_PYMT = "API_REFERRAL_PAYMENT_PKG.UPD_ADS_REF_PYMT";
        #endregion

        #region  Allocation Summary
        public static readonly string GET_ALLOCATION_SUMMARY = "API_ALLOCATION_SUMMARY_PKG.GET_ALLOCATION_SUMMARY";
        public static readonly string GET_ALLOCATION_SUMMARY_REPORT = "API_ALLOCATION_SUMMARY_PKG.GET_ALLOCATION_SUMMARY_REPORT";
        public static readonly string GET_ALLOCATION_HEALTH_CENTER = "API_ALLOCATION_SUMMARY_PKG.GET_HEALTH_CENTER";
        #endregion

        #region  Concussion Evaluation Report
        public static readonly string GET_CON_EVAL_REPORT = "API_ADS_PV_INJ_REP_CON_VAL_PKG.GET_CON_EVAL_REPORT";
        #endregion

        #region  InjuryReportHistoryByStudent
        public static readonly string GET_INJURY_HISTORY_REPORT = "API_ADS_PV_INJ_HIS_STU_PKG.GET_INJURY_HISTORY_REPORT";
        public static readonly string GET_STUDENT_SPORTS = "API_ADS_PV_INJ_HIS_STU_PKG.GET_STUDENT_SPORTS";
        #endregion

        #region  InjuryLossTimeByStudent
        public static readonly string GET_LOSS_TIME_BYSTUDENT = "API_PV_LOSS_TIME_BYSTUD_PKG.GET_LOSS_TIME_BYSTUDENT";
        #endregion

        #region  InjuryReportPainLevel
        public static readonly string GET_PAIN_LEVEL_REPORT = "API_PV_PAIN_LEVEL_REP_PKG.GET_PAIN_LEVEL_REPORT";
        public static readonly string GET_INJURY_ID = "API_PV_PAIN_LEVEL_REP_PKG.GET_INJURY_ID";
        public static readonly string GET_INJURY_INCIDENT_ID = "API_PV_PAIN_LEVEL_REP_PKG.GET_INJURY_INCIDENT_ID";
        public static readonly string GET_PAIN_BODY_PARTS = "API_ADS_PKG.GET_PAIN_BODY_PARTS";
        public static readonly string GET_INJURY = "API_ADS_PKG.GET_INJURY";
        public static readonly string GET_PAIN_LEVEL_INJURIES = "API_PV_PAIN_LEVEL_REP_PKG.GET_PAIN_LEVEL_INJURIES";
        #endregion

        #region  PVInjuryReportLogByDate
        public static readonly string GET_INJ_LOGBY_DATE_REPORT = "API_PV_REP_LOGBY_DATE_PKG.GET_INJ_LOGBY_DATE_REPORT";
        public static readonly string GET_INJ_ATHLETIC_TRAINERS = "API_PV_REP_LOGBY_DATE_PKG.GET_INJ_ATHLETIC_TRAINERS";
        public static readonly string GET_ACTION_TAKEN = "API_PV_REP_LOGBY_DATE_PKG.GET_ACTION_TAKEN";
        #endregion

        #region  PVInjuryReportsNotes
        public static readonly string GET_INJURY_NOTES_REPORT = "API_PV_INJ_REP_NOTES_PKG.GET_INJURY_NOTES_REPORT";
        #endregion

        #region  ADSDatalysReport
        public static readonly string GET_DATALYS_REP_DTLS = "API_ADS_DATALYS_PKG.GET_DATALYS_REP_DTLS";
        public static readonly string GET_DATALYS_XML_REP = "API_ADS_DATALYS_PKG.GET_DATALYS_XML_REP";
        #endregion

        #region  Open Non Specific Injury
        public static readonly string GET_OPEN_SPECIFIC_INJURY = "API_ADS_NON_SPECIFIC_INJ_PKG.GET_OPEN_SPECIFIC_INJURY";
        public static readonly string GET_ATHLETE_TRAINER = "API_ADS_NON_SPECIFIC_INJ_PKG.GET_ATHLETIC_TRAINER";
        public static readonly string GET_NON_INJ_BODY_AREA = "API_ADS_NON_SPECIFIC_INJ_PKG.GET_BODY_AREA";
        public static readonly string GET_BODY_PARTS = "API_ADS_NON_SPECIFIC_INJ_PKG.GET_BODY_PARTS";
        public static readonly string GET_NON_INJ_PLAY_STATUS = "API_ADS_NON_SPECIFIC_INJ_PKG.GET_PLAY_STATUS";
        public static readonly string MNG_PREV_INJ_TEMP = "API_ADS_NON_SPECIFIC_INJ_PKG.MNG_PREV_INJ_TEMP";
        public static readonly string GET_LOGIN_TRAINER = "API_ADS_NON_SPECIFIC_INJ_PKG.GET_LOGIN_TRAINER";
        #endregion

        #region  Claim Errors
        public static readonly string GET_HC_AND_BILL_INFO = "API_CLAIM_ERRORS_PKG.GET_HC_AND_BILL_INFO";
        public static readonly string GET_CLAIM_ERR_ATTACH = "API_CLAIM_ERRORS_PKG.GET_CLAIM_ERR_ATTACH";
        public static readonly string GET_CLAIM_ERRORS = "API_CLAIM_ERRORS_PKG.GET_CLAIM_ERRORS";
        public static readonly string GET_CLAIM_ERROR_UTAB = "API_CLAIM_ERRORS_PKG.GET_CLAIM_ERROR_UTAB";
        public static readonly string GET_CLAIM_ERR_DETAIL = "API_CLAIM_ERRORS_PKG.GET_CLAIM_ERR_DETAIL";
        public static readonly string GET_ERRORS = "API_CLAIM_ERRORS_PKG.GET_ERRORS";
        public static readonly string GET_CLAIM_ATTACH_CNT = "API_CLAIM_ERRORS_PKG.GET_CLAIM_ATTACH_CNT";
        public static readonly string AMD_VALIDATED_VISIT = "API_CLAIM_ERRORS_PKG.AMD_VALIDATED_VISIT";
        public static readonly string UPDATE_UTAB_AR_TXNS = "API_CLAIM_ERRORS_PKG.UPDATE_UTAB_AR_TXNS";
        public static readonly string GET_EDI_BILL_CLAIM = "API_CLAIM_ERRORS_PKG.GET_EDI_BILL_CLAIM";
        public static readonly string GET_CLAIM_PRE_ATTACH = "API_CLAIM_ERRORS_PKG.GET_CLAIM_PRE_ATTACH";
        #endregion

        #region  Cov19 Test Results
        public static readonly string GET_COVID19_TEST_RESULTS = "API_ADS_COV19_TEST_RESULT_PKG.GET_COVID19_TEST_RESULTS";
        public static readonly string GET_COVID19_TEST_RESULTS_INFO = "API_ADS_COV19_TEST_RESULT_PKG.GET_COVID19_TEST_RESULTS_INFO";
        #endregion

        #region  Other Links
        public static readonly string GET_OTHER_LINKS = "API_OTHER_LINKS_PKG.GET_OTHER_LINKS";
        #endregion

        #region  ADS Custom Form Report
        public static readonly string GET_PARTICIPANTS = "API_ADS_CUST_FORM_PKG.GET_PARTICIPANTS";
        public static readonly string GET_BIND_USERS = "API_ADS_CUST_FORM_PKG.GET_BIND_USERS";
        public static readonly string GET_CAMP_DESCRIPTION = "API_ADS_CUST_FORM_PKG.GET_CAMP_DESCRIPTION";
        public static readonly string GET_CAMP_STATUS = "API_ADS_CUST_FORM_PKG.GET_CAMP_STATUS";
        public static readonly string GET_CUST_FORM_REP = "API_ADS_CUST_FORM_PKG.GET_CUST_FORM_REP";
        #endregion

        #region  Kiosk Weight Setup
        public static readonly string GET_KIO_MASK_SPORTS = "API_PV_KIO_WEIGHT_SETUP_PKG.GET_KIO_MASK_SPORTS";
        public static readonly string GET_MASKED_SPORTS = "API_PV_KIO_WEIGHT_SETUP_PKG.GET_MASKED_SPORTS";
        public static readonly string MNG_KIO_MASKED_SPORT = "API_PV_KIO_WEIGHT_SETUP_PKG.MNG_KIO_MASKED_SPORT";        
        #endregion

        #region  Therapy Session
        public static readonly string GET_THERAPY_SESSION = "API_THERAPY_SESSION_PKG.GET_THERAPY_SESSION";
        public static readonly string GET_THERAPY_SESSION2 = "API_THERAPY_SESSION_PKG.GET_THERAPY_SESSION2";
        public static readonly string GET_THERAPY_GROUPS = "API_THERAPY_SESSION_PKG.GET_THERAPY_GROUPS";
        public static readonly string GET_THERAPY_LIST = "API_THERAPY_SESSION_PKG.GET_THERAPY_LIST";
        public static readonly string GET_THERAPY = "API_THERAPY_SESSION_PKG.GET_THERAPY";
        public static readonly string GET_THERAPY_NOTES = "API_THERAPY_SESSION_PKG.GET_THERAPY_NOTES";
        public static readonly string GET_THERAPY_NOTES_HIST = "API_THERAPY_SESSION_PKG.GET_THERAPY_NOTES_HIST";
        public static readonly string MNG_THERAPY_TXNS = "API_THERAPY_SESSION_PKG.MNG_THERAPY_TXNS";
        public static readonly string GET_ATH_DOC_ID = "API_THERAPY_SESSION_PKG.GET_ATH_DOC_ID";
        #endregion

        #region  Strength Workouts
        public static readonly string GET_STR_TRAINER = "API_STR_WORK_OUT_PKG.GET_STR_TRAINER";
        public static readonly string GET_TRAINING_WORKOUT = "API_STR_WORK_OUT_PKG.GET_TRAINING_WORKOUT";
        public static readonly string GET_TRAINING_REPS = "API_STR_WORK_OUT_PKG.GET_TRAINING_REPS";
        public static readonly string GET_TRAINING_SETS = "API_STR_WORK_OUT_PKG.GET_TRAINING_SETS";
        public static readonly string GET_BIND_DERIVATION = "API_STR_WORK_OUT_PKG.GET_BIND_DERIVATION";
        public static readonly string GET_STU_DTLS = "API_STR_WORK_OUT_PKG.GET_STU_DTLS";
        #endregion

        #region  School Property
        public static readonly string GET_SCHOOL_PROPERTY = "API_SCHOOL_PROPERTY_PKG.GET_SCHOOL_PROPERTY";
        public static readonly string GET_SCHOOL_PROPERTY_HIS = "API_SCHOOL_PROPERTY_PKG.GET_SCHOOL_PROPERTY_HIS";
        public static readonly string MNG_PROPERTY_LIST = "API_SCHOOL_PROPERTY_PKG.MNG_PROPERTY_LIST";
        #endregion

        #region  Contacts
        public static readonly string GET_CONTACTS = "API_ADS_CONTACTS_PKG.GET_CONTACTS";
        #endregion 

        #region  BatchQuery
        public static readonly string GET_BATCHES = "API_ADS_BATCH_QUERY_PKG.GET_BATCHES";
        public static readonly string GET_HEALTH_CENTERS = "API_ADS_BATCH_QUERY_PKG.GET_HEALTH_CENTER";
        #endregion

        #region  Strength Movement Results
        public static readonly string GET_STU_ATTACHMENT = "API_ADS_MOVEMENT_RESULT_PKG.GET_STU_ATTACHMENT";
        #endregion

        #region  Signed and unsigned docs
        public static readonly string GET_ACADEMIC_PERIOD = "API_ADS_PV_SIGNED_DOCS_PKG.GET_ACADEMIC_PERIOD";
        public static readonly string GET_SIGNED_UNSIGNED_DOCS = "API_ADS_PV_SIGNED_DOCS_PKG.GET_SIGNED_UNSIGNED_DOCS";
        #endregion

        #region  Student Context
        public static readonly string GET_STUDENT_CONTEXT = "API_ADS_GET_CONTEXT_PKG.GET_CONTEXT";
        #endregion

        #region  Reports
        public static readonly string GET_PARENT_INFO_REPORT = "API_ADS_STUDENT_REPORT_PKG.GET_PARENT_INFO_REPORT";
        public static readonly string GET_STUDENT_INFO_REPORT = "API_ADS_STUDENT_REPORT_PKG.GET_STUDENT_INFO_REPORT";
        public static readonly string GET_STUDENT_SSN_LIST = "API_ADS_STUDENT_REPORT_PKG.GET_STUDENT_SSN_LIST";
        public static readonly string GET_STUDENT_EMER_CONTACT = "API_ADS_STUDENT_REPORT_PKG.GET_STUDENT_EMER_CONTACT";
        public static readonly string GET_STU_WEIGHT_HIS = "API_ADS_STUDENT_REPORT_PKG.GET_STU_WEIGHT_HIS";
        public static readonly string GET_STU_WEIGHT_UOM = "API_ADS_STUDENT_REPORT_PKG.GET_STU_WEIGHT_UOM";
        public static readonly string GET_STU_WEIGHT_ENTRY = "API_ADS_STUDENT_REPORT_PKG.GET_STU_WEIGHT_ENTRY";
        public static readonly string GET_EVENT_CALENDAR_REPORT = "API_ADS_ANNUAL_CAL_REP_PKG.GET_EVENT_CALENDAR_REPORT";
        public static readonly string GET_EVENT_TYPE = "API_ADS_ANNUAL_CAL_REP_PKG.GET_EVENT_TYPE";
        public static readonly string GET_INSURANCE_ID_MISSING = "API_ADS_INSURANCE_REPORTS_PKG.GET_INSURANCE_ID_MISSING";
        public static readonly string GET_INSURANCE_SUMMARY = "API_ADS_INSURANCE_REPORTS_PKG.GET_INSURANCE_SUMMARY";
        public static readonly string GET_STUDENT_CLM_DTLS = "API_ADS_INSURANCE_REPORTS_PKG.GET_STUDENT_CLM_DTLS";
        public static readonly string GET_STUDENT_ALERT_REPORT = "API_ADS_STUDENT_REPORT_PKG.GET_STUDENT_ALERT_REPORT";
        public static readonly string GET_STUDENT_ROSTER_REPORT = "API_ADS_STUDENT_REPORT_PKG.GET_STUDENT_ROSTER_REPORT";
        #endregion

        #region  Kiosk_Allowed_IP
        public static readonly string GET_KIOSK_ALLOWED_IP = "API_ADS_KIOSK_ALLOWED_IP_PKG.GET_KIOSK_ALLOWED_IP";
        public static readonly string MNG_KIOSK_ALLOWED_IP = "API_ADS_KIOSK_ALLOWED_IP_PKG.MNG_KIOSK_ALLOWED_IP";
        #endregion

        #region  Treatment
        public static readonly string GET_TREATMENT_DETAILS = "API_TREATMENT_PKG.GET_TREATMENT_DETAILS";
        public static readonly string GET_TREATMENT_VALUES = "API_TREATMENT_PKG.GET_TREATMENT_VALUES";
        public static readonly string GET_INJURY_DTLS = "API_TREATMENT_PKG.GET_INJURY_DTLS";
        public static readonly string GET_INJ_INCIDENT_DTLS = "API_TREATMENT_PKG.GET_INJ_INCIDENT_DTLS";
        public static readonly string MNG_DUP_TRMT = "API_TREATMENT_PKG.MNG_DUP_TRMT";
        public static readonly string GET_PRIMARY_PROVIDER_DTLS = "API_TREATMENT_PKG.GET_PRIMARY_PROVIDER_DTLS";
        public static readonly string GET_SECONDARY_PROVIDER_DTLS = "API_TREATMENT_PKG.GET_SECONDARY_PROVIDER_DTLS";
        public static readonly string GET_DOCTOR_ORDER_DTLS = "API_TREATMENT_PKG.GET_DOCTOR_ORDER_DTLS";
        public static readonly string GET_PLAY_STATUS_DTLS = "API_TREATMENT_PKG.GET_PLAY_STATUS_DTLS";
        public static readonly string GET_BODY_AREA_DTLS = "API_TREATMENT_PKG.GET_BODY_AREA_DTLS";
        public static readonly string GET_BODY_PART_DTLS = "API_TREATMENT_PKG.GET_BODY_PART_DTLS";
        public static readonly string GET_TRMT_SPORTS = "API_TREATMENT_PKG.GET_TRMT_SPORTS";
        public static readonly string GET_TRMT_ATH_TRAINER = "API_TREATMENT_PKG.GET_TRMT_ATH_TRAINER";
        public static readonly string BIND_TRMT_DTLS = "API_TREATMENT_PKG.BIND_TRMT_DTLS";
        public static readonly string GET_TREATMENT = "API_TREATMENT_PKG.GET_TREATMENTS";
        public static readonly string ADD_TRMT_HDRS = "API_TREATMENT_PKG.ADD_TRMT_HDRS";
        public static readonly string ADD_TRMT_DTLS = "API_TREATMENT_PKG.ADD_TRMT_DTLS";
        public static readonly string GET_RELATED_TREAT_NOTES = "API_TREATMENT_PKG.GET_RELATED_TREAT_NOTES";
        public static readonly string GET_TRMT_TRAINER_NOTES = "API_TREATMENT_PKG.GET_TRMT_TRAINER_NOTES";
        public static readonly string GET_TRMT_INJ_PROGRESS = "API_TREATMENT_PKG.GET_TRMT_INJ_PROGRESS";
        public static readonly string GET_TRMT_INJ_NOTES = "API_TREATMENT_PKG.GET_TRMT_INJ_NOTES";
        public static readonly string GET_TRMT_PROGRESS_NOTES = "API_TREATMENT_PKG.GET_TRMT_PROGRESS_NOTES";
        public static readonly string GET_ALERTS_DTLS = "API_TREATMENT_PKG.GET_ALERTS_DTLS";
        public static readonly string GET_KIOSK_SCH_TRMT_CNT = "API_TREATMENT_PKG.GET_KIOSK_SCH_TRMT_CNT";

        #endregion

        #region  Internal AuditLog
        public static readonly string GET_AUDIT_LOGS = "API_ADS_INTR_AUD_PKG.GET_AUDIT_LOGS";
        public static readonly string UPD_INTER_CHANG_FLAG = "API_ADS_INTR_AUD_PKG.UPD_INTER_CHANG_FLAG";
        #endregion

        #region  Doctor's Order
        public static readonly string GET_DOCTORS_ORDER = "API_DOCTOR_ORDER_PKG.GET_DOCTORS_ORDER";
        public static readonly string GET_DOC_ORD_TREATMENT = "API_DOCTOR_ORDER_PKG.GET_DOC_ORD_TREATMENT";
        public static readonly string MNG_PORTAL_DOCTORS_ORDER = "API_DOCTOR_ORDER_PKG.MNG_PORTAL_DOCTORS_ORDER";
        public static readonly string GET_DOC_ORD_INJURY_INCIDENTS = "API_DOCTOR_ORDER_PKG.GET_DOC_ORD_INJURY_INCIDENTS";
        public static readonly string GET_DOC_ORD_INJURY_DETAILS = "API_DOCTOR_ORDER_PKG.GET_DOC_ORD_INJURY_DETAILS";
        public static readonly string GET_DOC_ORD_TEMPLATES = "API_DOCTOR_ORDER_PKG.GET_DOC_ORD_TEMPLATES";
        public static readonly string GET_DOCTORS = "API_DOCTOR_ORDER_PKG.GET_DOCTORS";
        public static readonly string GET_DOC_ORD_TREATMENTS = "API_DOCTOR_ORDER_PKG.GET_DOC_ORD_TREATMENTS";
        public static readonly string GET_CHECK_CLAIM_EXIST = "API_DOCTOR_ORDER_PKG.GET_CHECK_CLAIM_EXIST";
        public static readonly string GET_CHECK_PROCEDURE_COUNT = "API_DOCTOR_ORDER_PKG.GET_CHECK_PROCEDURE_COUNT";
        public static readonly string GET_DOCTORS_ORDER_INFO = "API_DOCTOR_ORDER_PKG.GET_DOCTORS_ORDER_INFO";
        public static readonly string MNG_DOC_ORD_DTLS = "API_DOCTOR_ORDER_PKG.MNG_DOC_ORD_DTLS";
        public static readonly string MNG_DOC_ORDER_DETAIL = "API_DOCTOR_ORDER_PKG.MNG_DOC_ORDER_DETAIL";
        public static readonly string MNG_DOC_ORDER_TEMPLATES = "API_DOCTOR_ORDER_PKG.MNG_DOC_ORDER_TEMPLATES";
        #endregion

        #region  Weight Height Entry
        public static readonly string GET_WEIGHT_HEIGHT_ENTRY = "API_WEIGHT_HEIGHT_ENTRY_PKG.GET_WEIGHT_HEIGHT_ENTRY";
        public static readonly string UPD_WEIGHT_HEIGHT_ENTRY = "API_WEIGHT_HEIGHT_ENTRY_PKG.UPD_WEIGHT_HEIGHT_ENTRY";
        public static readonly string GET_WEI_HEI_MEASUREMENT = "API_WEIGHT_HEIGHT_ENTRY_PKG.GET_WEI_HEI_MEASUREMENT";
        #endregion

        #region  Covid USer Locations
        public static readonly string GET_USERNAME = "API_ADS_COVID_USER_LOC_PKG.GET_USERNAME";
        public static readonly string GET_ASSIGN_USER_GROUPS = "API_ADS_COVID_USER_LOC_PKG.GET_ASSIGN_USER_GROUPS";
        public static readonly string GET_UNASSIGN_USER_GROUPS = "API_ADS_COVID_USER_LOC_PKG.GET_UNASSIGN_USER_GROUPS";
        public static readonly string MNG_COVID_USER_GROUPS = "API_ADS_COVID_USER_LOC_PKG.MNG_COVID_USER_GROUPS";
        #endregion

        #region  View Established Dates
        public static readonly string GET_ATHLETE_HEALTH_CENTER = "API_VIEW_ESTABLISHED_DATES_PKG.GET_ATHLETE_HEALTH_CENTER";
        public static readonly string GET_ESTABLISHED_DATES = "API_VIEW_ESTABLISHED_DATES_PKG.GET_ESTABLISHED_DATES";
        #endregion

        #region  Injury History
        public static readonly string GET_INJURY_HISTORY = "API_ADS_INJURY_HISTORY_PKG.GET_INJURY_HISTORY";
        public static readonly string GET_INJURY_HIS_DETAILS = "API_ADS_INJURY_HISTORY_PKG.GET_INJURY_HIS_DETAILS";
        public static readonly string GET_INJURY_HIS_NOTES = "API_ADS_INJURY_HISTORY_PKG.GET_INJURY_HIS_NOTES";
        public static readonly string GET_INJURY_HIS_TREATMENTS = "API_ADS_INJURY_HISTORY_PKG.GET_INJURY_HIS_TREATMENTS";
        public static readonly string GET_INJURY_HISTORY_DETAILS = "API_ADS_INJURY_HISTORY_PKG.GET_INJURY_HISTORY_DETAILS";
        #endregion

        #region  Strength Reports
        public static readonly string GET_SCHEDULE_HDRS_NAME = "API_ADS_STRENGTH_REPORTS_PKG.GET_SCHEDULE_HDRS_NAME";
        public static readonly string GET_CLASS_TYPE = "API_ADS_STRENGTH_REPORTS_PKG.GET_CLASS_TYPE";
        public static readonly string GET_STR_TRAIN_DAILY_SCH = "API_ADS_STRENGTH_REPORTS_PKG.GET_STR_TRAIN_DAILY_SCH";
        public static readonly string GET_STR_WORKOUT_ATTENDANCE = "API_ADS_STRENGTH_REPORTS_PKG.GET_STR_WORKOUT_ATTENDANCE";
        public static readonly string GET_WORKOUT_DETAILS = "API_ADS_STRENGTH_REPORTS_PKG.GET_WORKOUT_DETAILS";
        public static readonly string GET_WEIGHT_UOM_SPEED_LABEL = "API_ADS_STRENGTH_REPORTS_PKG.GET_WEIGHT_UOM_SPEED_LABEL";
        public static readonly string GET_WORKOUT_SUMMARY_ATHLETE = "API_ADS_STRENGTH_REPORTS_PKG.GET_WORKOUT_SUMMARY_ATHLETE";
        public static readonly string GET_NXT_360_GRP_SETUP = "API_ADS_STRENGTH_REPORTS_PKG.GET_NXT_360_GRP_SETUP";
        public static readonly string GET_WORKOUT_SUMMARY_TEAM = "API_ADS_STRENGTH_REPORTS_PKG.GET_WORKOUT_SUMMARY_TEAM";
        public static readonly string GET_SCH_VS_ACTUAL = "API_ADS_STRENGTH_REPORTS_PKG.GET_SCH_VS_ACTUAL";
        public static readonly string GET_STR_TRA_GROUPS = "API_ADS_STRENGTH_REPORTS_PKG.GET_STR_TRA_GROUPS";
        public static readonly string GET_COACH_REP_BY_SPORT = "API_ADS_STRENGTH_REPORTS_PKG.GET_COACH_REP_BY_SPORT";
        public static readonly string GET_STR_WEIGHT_HISTORY = "API_ADS_STRENGTH_REPORTS_PKG.GET_STR_WEIGHT_HISTORY";
        public static readonly string GET_WEIGHT_UOM = "API_ADS_STRENGTH_REPORTS_PKG.GET_WEIGHT_UOM";
        public static readonly string GET_KIOSK_REGISTER_REPORT = "API_ADS_STRENGTH_REPORTS_PKG.GET_KIOSK_REGISTER_REPORT";
        public static readonly string GET_STR_KIOSK_CHECK_IN_REP = "API_ADS_STRENGTH_REPORTS_PKG.GET_STR_KIOSK_CHECK_IN_REP";
        #endregion

        #region  Student Information 
        //public static readonly string GET_STU_INFO = "API_ADS_STU_HOME_PKG.GET_STU_INFO";
        public static readonly string GET_STU_INFO = "API_ADS_PV_STU_INFO_PKG.GET_STU_INFO";
        #endregion

        #region  PVStudentInfoAlerts
        public static readonly string GET_STU_ALLERGY_DETAILS = "API_ADS_PV_STU_INFO_ALERTS_PKG.GET_STU_ALLERGY_DETAILS";
        public static readonly string GET_ALLERGY_TYPES = "API_ADS_PV_STU_INFO_ALERTS_PKG.GET_ALLERGY_TYPES";
        public static readonly string MNG_STU_ALLERGY_DETAILS = "API_ADS_PV_STU_INFO_ALERTS_PKG.MNG_STU_ALLERGY_DETAILS";
        #endregion

        #region  PVStuEmergencyContact
        public static readonly string GET_STU_EMER_CONTACT_DTLS = "API_ADS_PV_STU_EMER_CNCT_PKG.GET_STU_EMER_CONTACT_DTLS";
        public static readonly string MNG_STU_EMER_CONTACT_DTLS = "API_ADS_PV_STU_EMER_CNCT_PKG.MNG_STU_EMER_CONTACT_DTLS";
        #endregion

        #region  PVStuParentalAccess
        public static readonly string GET_STU_PARNTL_ACC_DTLS = "API_ADS_PV_STU_PARNTL_ACC_PKG.GET_STU_PARNTL_ACC_DTLS";
        #endregion

        #region  PVStuScholarship
        public static readonly string GET_STU_SCHOLARSHP_DTLS = "API_ADS_PV_STU_SCHOLARSHIP_PKG.GET_STU_SCHOLARSHP_DTLS";
        public static readonly string GET_SCHOLARSHIPS = "API_ADS_PV_STU_SCHOLARSHIP_PKG.GET_SCHOLARSHIPS";
        public static readonly string MNG_STU_SCHOLARSHP_DTLS = "API_ADS_PV_STU_SCHOLARSHIP_PKG.MNG_STU_SCHOLARSHP_DTLS";
        #endregion

        #region  PVStuCovid
        public static readonly string GET_STU_COVID_VAX_RECORD = "API_ADS_PV_STU_COVID_PKG.GET_STU_COVID_VAX_RECORD";
        public static readonly string GET_STU_TEST_RESULT = "API_ADS_PV_STU_COVID_PKG.GET_STU_TEST_RESULT";
        public static readonly string DELETE_STU_COV19_VACC_ENTRY = "API_ADS_PV_STU_COVID_PKG.DELETE_STU_COV19_VACC_ENTRY";
        #endregion

        #region  PVStuCamp
        public static readonly string GET_CAMP_DETAILS = "API_ADS_PV_STU_CAMP_PKG.GET_CAMP_DETAILS";
        public static readonly string MNG_STU_CAMP_PARTICIPANTS = "API_ADS_PV_STU_CAMP_PKG.MNG_STU_CAMP_PARTICIPANTS";
        public static readonly string GET_CAMP_PRT_PREF_POS = "API_ADS_PV_STU_CAMP_PKG.GET_CAMP_PRT_PREF_POS";
        public static readonly string GET_STU_SPORT = "API_ADS_PV_STU_CAMP_PKG.GET_STU_SPORTS";
        public static readonly string GET_STU_SPORT_POSITIONS = "API_ADS_PV_STU_CAMP_PKG.GET_STU_SPORT_POSITIONS";
        public static readonly string MNG_CMP_PRT_PREF_POS = "API_ADS_PV_STU_CAMP_PKG.MNG_CMP_PRT_PREF_POS";
        #endregion

        #region  CoachPackage
        public static readonly string GET_COACH = "API_ADS_COACH_PKG.GET_COACH";
        public static readonly string MNG_IPC_PKGS = "API_ADS_COACH_PKG.MNG_IPC_PKGS";
        public static readonly string GET_IPC_STR_COACH = "API_ADS_COACH_PKG.GET_IPC_STR_COACH";
        #endregion

        #region  StrengthSetup
        public static readonly string GET_GRP_STRN_TRAIN = "API_ADS_STRENGTH_SETUP_PKG.GET_GRP_STRN_TRAIN";
        public static readonly string SORT_GRP_STR_TRAINING = "API_ADS_STRENGTH_SETUP_PKG.SORT_GRP_STR_TRAINING";
        public static readonly string MNG_GRP_TRAIN_SPORTS = "API_ADS_STRENGTH_SETUP_PKG.MNG_GRP_TRAIN_SPORTS";
        public static readonly string MNG_GRP_COND_TEST_SPORTS = "API_ADS_STRENGTH_SETUP_PKG.MNG_GRP_COND_TEST_SPORTS";
        public static readonly string MNG_GRP_STR_TRAINING = "API_ADS_STRENGTH_SETUP_PKG.MNG_GRP_STR_TRAINING";
        public static readonly string INSERT_GRP_STR_TRAININGS = "API_ADS_STRENGTH_SETUP_PKG.INSERT_GRP_STR_TRAININGS";
        public static readonly string GET_STR_TOLERENCE = "API_ADS_STRENGTH_SETUP_PKG.GET_STR_TOLERENCE";
        public static readonly string GET_GRP_STR_TRAININGS = "API_ADS_STRENGTH_SETUP_PKG.GET_GRP_STR_TRAININGS";
        public static readonly string GET_STRENGTH_SPORT_LIST = "API_ADS_STRENGTH_SETUP_PKG.GET_STRENGTH_SPORT_LIST";
        public static readonly string GET_STRENGTH_COACH = "API_ADS_STRENGTH_SETUP_PKG.GET_STRENGTH_COACH";
        public static readonly string GET_PERF_CHILD_TEST = "API_ADS_STRENGTH_SETUP_PKG.GET_PERF_CHILD_TEST";
        public static readonly string MNG_PERFORMANCE_TESTS = "API_ADS_STRENGTH_SETUP_PKG.MNG_PERFORMANCE_TESTS";
        public static readonly string INSERT_GRP_COND_TESTS = "API_ADS_STRENGTH_SETUP_PKG.INSERT_GRP_COND_TESTS";
        public static readonly string GET_PERFORMANCE_TEST_LIST = "API_ADS_STRENGTH_SETUP_PKG.GET_PERFORMANCE_TEST_LIST";
        //public static readonly string GET_TEST_ALIAS = "API_ADS_STRENGTH_SETUP_PKG.GET_TEST_ALIAS";
        public static readonly string GET_PERFORMANCE_TESTS = "API_ADS_STRENGTH_SETUP_PKG.GET_PERFORMANCE_TESTS";
        public static readonly string GET_WGT_MODIFIERS = "API_ADS_STRENGTH_SETUP_PKG.GET_WGT_MODIFIERS";
        public static readonly string GET_COMBO_SET = "API_ADS_STRENGTH_SETUP_PKG.GET_COMBO_SET";
        public static readonly string GET_STRENGTH_VENUES = "API_ADS_STRENGTH_SETUP_PKG.GET_STRENGTH_VENUES";
        public static readonly string MNG_KONGIQ_VENUES = "API_ADS_STRENGTH_SETUP_PKG.MNG_KONGIQ_VENUES";
        public static readonly string MNG_KONG_COMBO_SET = "API_ADS_STRENGTH_SETUP_PKG.MNG_KONG_COMBO_SET";
        public static readonly string MNG_STR_COACH = "API_ADS_STRENGTH_SETUP_PKG.MNG_STR_COACH";
        public static readonly string MNG_STR_WT_MODIFIERS = "API_ADS_STRENGTH_SETUP_PKG.MNG_STR_WT_MODIFIERS";
        public static readonly string GET_SIREN_FILE = "API_ADS_STRENGTH_SETUP_PKG.GET_SIREN_FILE";
        public static readonly string RESET_NXT_360_COLORS = "API_ADS_STRENGTH_SETUP_PKG.RESET_NXT_360_COLORS";
        public static readonly string GET_PERF_ATTACHMENT = "API_ADS_STRENGTH_SETUP_PKG.GET_PERF_ATTACHMENT";
        public static readonly string MNG_NXT360_GRP_SETUP = "API_ADS_STRENGTH_SETUP_PKG.MNG_NXT360_GRP_SETUP";
        public static readonly string UPD_STRENGTH_SETUP = "API_ADS_STRENGTH_SETUP_PKG.UPD_STRENGTH_SETUP";
        public static readonly string MNG_STRENGTH_SETUP = "API_ADS_STRENGTH_SETUP_PKG.MNG_STRENGTH_SETUP";
        #endregion

        #region  Print Participants Qr Codes
        public static readonly string GET_CAMPS = "API_ADS_PARTCPNT_QR_PKG.GET_CAMPS";
        public static readonly string GET_PARTICIPANTS_DTLS = "API_ADS_PARTCPNT_QR_PKG.GET_PARTICIPANTS_DTLS";
        #endregion

        #region  PortalHelp
        public static readonly string GET_PORTAL_HELP_INFO = "API_ADS_PORTAL_HELP_INFO_PKG.GET_PORTAL_HELP_INFO";
        public static readonly string DOWNLOAD_BYTE_MANUAL = "API_ADS_PORTAL_HELP_INFO_PKG.DOWNLOAD_BYTE_MANUAL";
        #endregion

        #region  Unsigned Documents
        public static readonly string GET_ACA_REP_PERIODS = "API_ADS_UNSIGN_COMPLIANCE_PKG.GET_ACA_REP_PERIODS";
        public static readonly string GET_UNSIGNED_COMP = "API_ADS_UNSIGN_COMPLIANCE_PKG.GET_UNSIGNED_COMP";
        #endregion

        #region  School Property Reports
        public static readonly string GET_SCHOOL_PROPERTY_DTLS = "API_PV_SCHOOL_PROPERTY_PKG.GET_SCHOOL_PROPERTY_DTLS";
        public static readonly string GET_EQUIPMENT_DTLS = "API_PV_SCHOOL_PROPERTY_PKG.GET_EQUIPMENT_DTLS";
        #endregion

        #region  VIEW CLAIMS
        public static readonly string GET_VIEW_CLAIMS = "API_ADS_VIEW_CLAIMS_PKG.GET_VIEW_CLAIMS";
        #endregion

        #region  PV Biometric Enroll
        public static readonly string GET_BIO_INFO_COUNT = "API_ADS_BIO_ENROLL_PKG.GET_BIO_INFO_COUNT";
        public static readonly string BIOMETRIC_ENROLL = "API_ADS_BIO_ENROLL_PKG.BIOMETRIC_ENROLL";
        #endregion

        #region  View Student File School Property Partial View
        public static readonly string GET_PROPERTY_LIST = "API_SCH_PROPERTY_PKG.GET_PROPERTY_LIST";
        public static readonly string GET_SCH_PROPERTY = "API_SCH_PROPERTY_PKG.GET_SCH_PROPERTY";
        public static readonly string MNG_SCH_PROPERTY = "API_SCH_PROPERTY_PKG.MNG_SCH_PROPERTY";
        #endregion

        #region  SURVEY ALERT REPORT
        public static readonly string GET_SURVEYNAME = "API_ADS_SURVEYALERT_REPORT_PKG.GET_SURVEYNAME";
        public static readonly string GET_SPORT = "API_ADS_SURVEYALERT_REPORT_PKG.GET_SPORT";
        public static readonly string GET_SURVEY = "API_ADS_SURVEYALERT_REPORT_PKG.GET_SURVEY";
        public static readonly string GET_STRENGTH = "API_ADS_SURVEYALERT_REPORT_PKG.GET_STRENGTH";
        public static readonly string GET_TEAM_EVENT = "API_ADS_SURVEYALERT_REPORT_PKG.GET_TEAM_EVENT";
        public static readonly string GET_ACCESS_MENU = "API_ADS_SURVEYALERT_REPORT_PKG.GET_ACCESS_MENU";
        public static readonly string GET_SURVEY_AlERT = "API_ADS_SURVEYALERT_REPORT_PKG.GET_SURVEY_AlERT";
        #endregion

        #region  View Student File Student Trainings Partial View
        public static readonly string GET_STU_TRAIN_CAT = "API_SCH_TRAINING_PKG.GET_STU_TRAIN_CAT";
        public static readonly string GET_STU_TRAININGS = "API_SCH_TRAINING_PKG.GET_STU_TRAININGS";
        public static readonly string MNG_STU_TRAININGS = "API_SCH_TRAINING_PKG.MNG_STU_TRAININGS";
        #endregion

        #region  Outstanding Reports
        public static readonly string GET_OUTSTANDING_REPORT_DTLS = "API_PV_OUTSTANDING_REPORT_PKG.GET_OUTSTANDING_REPORT_DTLS";
        #endregion

        #region  View Student File Student Test Results Partial View
        public static readonly string GET_STU_TEST_RESULTS = "API_TEST_RESULT_PKG.GET_STU_TEST_RESULTS";
        public static readonly string MNG_STU_TEST_RESULTS = "API_TEST_RESULT_PKG.MNG_STU_TEST_RESULTS";
        #endregion

        #region  View Student File Documents Partial View
        public static readonly string GET_PORT_STU_DOCS = "API_STU_FILE_DOC_PKG.GET_PORT_STU_DOCS";
        #endregion

        #region  View Student File  Claim Forms Partial View
        public static readonly string GET_STU_CLAIM_FORMS = "API_STU_CLM_FORM_PKG.GET_STU_CLAIM_FORMS";
        #endregion

        #region  View Student File Payments Partial View
        public static readonly string GET_STU_PAYMENTS = "API_STU_PAYMENTS_PKG.GET_STU_PAYMENTS";
        #endregion

        #region  View Student File Physicals Partial View
        public static readonly string GET_STU_PHYSICAL_ATT = "API_STU_PHY_ATT_PKG.GET_STU_PHYSICAL_ATT";
        #endregion

        #region  View Student File Confidential Partial View
        public static readonly string GET_STU_CONFIDENTIAL = "API_STU_CONFI_PKG.GET_STU_CONFIDENTIAL";
        #endregion

        #region  View Student File Covid19 Test Results Partial View
        public static readonly string GET_STU_COVID19_ATT = "API_STU_COVID19_PKG.GET_STU_COVID19_ATT";
        #endregion

        #region  View Student File ID Cards Partial View
        public static readonly string GET_STU_ID_CARDS = "API_STU_ID_CARDS_PKG.GET_STU_ID_CARDS";
        #endregion

        #region  View Student File Claims Partial View
        public static readonly string GET_STU_CLAIMS_ATT = "API_STU_CLA_ATT_PKG.GET_STU_CLAIMS_ATT";
        #endregion

        #region  Student Calender
        public static readonly string GET_STU_CALENDER_SPORTS = "API_ADS_STUDENT_CALENDAR_PKG.GET_SPORTS";
        public static readonly string GET_STU_CALENDER_GROUP = "API_ADS_STUDENT_CALENDAR_PKG.GET_GROUP";
        public static readonly string GET_STU_CALENDER_PARTICIPANTS = "API_ADS_STUDENT_CALENDAR_PKG.GET_PARTICIPANTS";
        public static readonly string GET_STU_CALENDER_STUDENTCALENDAR = "API_ADS_STUDENT_CALENDAR_PKG.GET_STUDENTCALENDAR";
        #endregion

        #region  Custom Alert Report
        public static readonly string GET_CUSTOM_ALERT_REPORT = "API_CAMPAIGN_REPORTS_PKG.GET_CUSTOM_ALERT_REPORT";
        #endregion

        #region  Campaign Participants
        public static readonly string GET_ADMIN_CAMP_PENDING_LIST = "API_ADS_CAMP_PARTICIPANT_PKG.GET_ADMIN_CAMP_PENDING_LIST";
        public static readonly string GET_ADMIN_CAMP_COMPLETED_LIST = "API_ADS_CAMP_PARTICIPANT_PKG.GET_ADMIN_CAMP_COMPLETED_LIST";
        public static readonly string GET_STU_CAMP_PENDING_LIST = "API_ADS_CAMP_PARTICIPANT_PKG.GET_STU_CAMP_PENDING_LIST";
        public static readonly string GET_STU_CAMP_COMPLETED_LIST = "API_ADS_CAMP_PARTICIPANT_PKG.GET_STU_CAMP_COMPLETED_LIST";
        public static readonly string GET_CAMPAIGN_DETAILS = "API_ADS_CAMP_PARTICIPANT_PKG.GET_CAMPAIGN_DETAILS";
        #endregion

        #region  Edit Team Events
        public static readonly string GET_TEAM_EVENT_CONTEXTS = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_TEAM_EVENT_CONTEXTS";
        public static readonly string GET_TEAM_EVENT_TYPES = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_TEAM_EVENT_TYPES";
        public static readonly string GET_TEAM_EVENT_GROUPS = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_TEAM_EVENT_GROUPS";
        public static readonly string GET_TEAM_EVE_ATH_PARTICIPANTS = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_TEAM_EVE_ATH_PARTICIPANTS";
        public static readonly string GET_TEAM_EVENT_PARTICIPANTS = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_TEAM_EVENT_PARTICIPANTS";
        public static readonly string GET_TEAM_EVENT_ATH_USER = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_TEAM_EVENT_ATH_USER";
        public static readonly string GET_TEAM_EVENT_PORT_USER = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_TEAM_EVENT_PORT_USER";
        public static readonly string GET_EDIT_TEAM_EVENTS = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_EDIT_TEAM_EVENTS";
        public static readonly string MNG_EDIT_TEAM_EVENT = "API_ADS_EDIT_TEAM_EVENT_PKG.MNG_EDIT_TEAM_EVENT";
        public static readonly string GET_EVENT_PARTICIPANT = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_EVENT_PARTICIPANT";
        public static readonly string GET_EVENT_ADMIN = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_EVENT_ADMIN";
        public static readonly string GET_VIEW_EVENT_DATA = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_VIEW_EVENT_DATA";
        public static readonly string GET_VIEW_EVENT_STAFF_USERS = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_VIEW_EVENT_STAFF_USERS";
        public static readonly string GET_VIEW_TRANSPORT = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_VIEW_TRANSPORT";
        public static readonly string GET_VIEW_COVID_USERS = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_VIEW_COVID_USERS";
        public static readonly string GET_EDITED_BY_USERS = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_EDITED_BY_USERS";
        public static readonly string GET_FLIGHT_SEAT_ALLOTMENT = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_FLIGHT_SEAT_ALLOTMENT";
        public static readonly string GET_UNASSIGN_PARTICIPANTS = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_UNASSIGN_PARTICIPANTS";
        public static readonly string GET_ASSIGN_PARTICIPANTS = "API_ADS_EDIT_TEAM_EVENT_PKG.GET_ASSIGN_PARTICIPANTS";
        #endregion

        #region  Terminate Student
        public static readonly string UPD_STUD_TERMINATION = "API_TERM_STU_PKG.UPD_STUD_TERMINATION";
        public static readonly string GET_STUD_VALUES = "API_TERM_STU_PKG.GET_STUD_VALUES";
        public static readonly string MNG_PORT_TERM_TXN = "API_TERM_STU_PKG.MNG_PORT_TERM_TXN";
        public static readonly string GET_EMP_COVG = "API_TERM_STU_PKG.GET_EMP_COVG";
        #endregion

        #region  InjuryHistoryExport
        public static readonly string GET_INJ_HIS_NOTES_DATA = "API_ADS_INJ_HIS_EXPORT_PKG.GET_INJ_HIS_NOTES_DATA";
        public static readonly string GET_INJURY_DATA = "API_ADS_INJ_HIS_EXPORT_PKG.GET_INJURY_DATA";
        #endregion

        #region  revenue share
        public static readonly string GET_INVOICE_DTLS = "API_APP_REVENUE_SHARE_PKG.GET_INVOICE_DTLS";
        public static readonly string GET_INS_COLL_TAB_DTLS = "API_APP_REVENUE_SHARE_PKG.GET_INS_COLL_TAB_DTLS";
        public static readonly string GET_MIS_CHARGE_TAB_DTLS = "API_APP_REVENUE_SHARE_PKG.GET_MIS_CHARGE_TAB_DTLS";
        public static readonly string GET_ADJ_TAB_DTLS = "API_APP_REVENUE_SHARE_PKG.GET_ADJ_TAB_DTLS";
        public static readonly string GET_EXP_SUM_DTLS = "API_APP_REVENUE_SHARE_PKG.GET_EXP_SUM_DTLS";
        public static readonly string GET_EXP_DTLS = "API_APP_REVENUE_SHARE_PKG.GET_EXP_DTLS";
        #endregion

        #region  New Parent User Registration
        public static readonly string GET_NEW_PARENT_USERS = "API_ADS_PORTAL_PARENT_USER_PKG.GET_NEW_PARENT_USERS";
        public static readonly string SEND_INVITE_NEW_PARENT_USER = "API_ADS_PORTAL_PARENT_USER_PKG.SEND_INVITE_NEW_PARENT_USER";
        #endregion

        #region  Portal Parent User
        public static readonly string GET_PARENT_USERS = "API_ADS_PORTAL_PARENT_USER_PKG.GET_PARENT_USERS";
        public static readonly string MNG_PARENT_USER_TFA_CONTACT = "API_ADS_PORTAL_PARENT_USER_PKG.MNG_PARENT_USER_TFA_CONTACT";
        public static readonly string DEL_PARENT_USER_TFA_CONTACT = "API_ADS_PORTAL_PARENT_USER_PKG.DEL_PARENT_USER_TFA_CONTACT";
        public static readonly string UNLOCK_PARENT_USER = "API_ADS_PORTAL_PARENT_USER_PKG.UNLOCK_PARENT_USER";
        public static readonly string ACT_DEACT_PARENT_USER = "API_ADS_PORTAL_PARENT_USER_PKG.ACT_DEACT_PARENT_USER";
        public static readonly string SEND_INVITE_PARENT_USER = "API_ADS_PORTAL_PARENT_USER_PKG.SEND_INVITE_PARENT_USER";
        #endregion

        #region  Emp FIllIn Form
        public static readonly string GET_ADS_EMP_FIL_FORM = "API_ADS_FIL_FORM_PKG.GET_ADS_EMP_FIL_FORM";
        public static readonly string GET_STU_INFO_DTLS = "API_ADS_FIL_FORM_PKG.GET_STU_INFO_DTLS";
        #endregion

        #region  Wellness Group
        public static readonly string GET_WELLNESSGRP_BIND = "API_WELLNESS_GRP_PKG.GET_WELLNESSGRP_BIND";
        public static readonly string GET_WELLNESS_ASSIGNED_ATHLETES = "API_WELLNESS_GRP_PKG.GET_ASSIGNED_ATHLETES";
        public static readonly string GET_ASSIGNED_SURVEY = "API_WELLNESS_GRP_PKG.GET_ASSIGNED_SURVEY";
        public static readonly string MNG_SURVEY_GROUP = "API_WELLNESS_GRP_PKG.MNG_SURVEY_GROUP";
        public static readonly string DEL_SURVEY_GRP_ATHLETES = "API_WELLNESS_GRP_PKG.DEL_SURVEY_GRP_ATHLETES";
        public static readonly string MNG_SURVEY_GRP_STU = "API_WELLNESS_GRP_PKG.MNG_SURVEY_GRP_STU";
        public static readonly string INS_SURVEY_GRP_STU = "API_WELLNESS_GRP_PKG.INS_SURVEY_GRP_STU";
        #endregion

        #region  View Student File 
        public static readonly string GET_STU_FIL_PAG_LOAD = "API_VW_STU_FILE_PKG.GET_STU_FIL_PAG_LOAD";
        #endregion

        #region  Student Drug Test
        public static readonly string GET_BATCH_STUDENT = "API_STU_DRUG_TEST_PKG.GET_BATCH_STUDENT";
        public static readonly string GET_RANDOM_STU_DRUG_TEST_LIST = "API_STU_DRUG_TEST_PKG.GET_RANDOM_STU_DRUG_TEST_LIST";
        public static readonly string MNG_STUDENT_DRUG_BATCH = "API_STU_DRUG_TEST_PKG.MNG_STUDENT_DRUG_BATCH";
        public static readonly string GET_BATCH_SELECTED_STUDENTS = "API_STU_DRUG_TEST_PKG.GET_BATCH_SELECTED_STUDENTS";
        #endregion

        #region  Manage Custom Forms
        public static readonly string GET_CUSTOM_FORMS_BIND = "API_ADS_MNG_CUSTOM_FORMS_PKG.GET_CUSTOM_FORMS_BIND";
        public static readonly string GET_CUSTOM_FORM = "API_ADS_MNG_CUSTOM_FORMS_PKG.GET_CUSTOM_FORM";
        public static readonly string GET_CAMPAIGN_LIST = "API_ADS_MNG_CUSTOM_FORMS_PKG.GET_CAMPAIGN_LIST";
        public static readonly string COPY_CUSTOM_FORMS = "API_ADS_MNG_CUSTOM_FORMS_PKG.COPY_CUSTOM_FORMS";
        public static readonly string MNG_CUSTOM_FORMS = "API_ADS_MNG_CUSTOM_FORMS_PKG.MNG_CUSTOM_FORMS";
        public static readonly string GET_CF_PANELS = "API_ADS_MNG_CUSTOM_FORMS_PKG.GET_CF_PANELS";
        public static readonly string GET_CF_SECTIONS_CHILD = "API_ADS_MNG_CUSTOM_FORMS_PKG.GET_CF_SECTIONS_CHILD";
        public static readonly string MNG_CUST_FORM_PANELS = "API_ADS_MNG_CUSTOM_FORMS_PKG.MNG_CUST_FORM_PANELS";
        public static readonly string MNG_CUST_FORM_SECTIONS = "API_ADS_MNG_CUSTOM_FORMS_PKG.MNG_CUST_FORM_SECTIONS";
        public static readonly string GET_CF_QUESTIONS = "API_ADS_MNG_CUSTOM_FORMS_PKG.GET_CF_QUESTIONS";
        public static readonly string MNG_CUST_FORM_QUESTIONS = "API_ADS_MNG_CUSTOM_FORMS_PKG.MNG_CUST_FORM_QUESTIONS";
        public static readonly string GET_CF_POT_ANS = "API_ADS_MNG_CUSTOM_FORMS_PKG.GET_CF_POT_ANS";
        public static readonly string MNG_CF_POT_ANSWERS = "API_ADS_MNG_CUSTOM_FORMS_PKG.MNG_CF_POT_ANSWERS";
        #endregion

        #region  ADS Admin Users       
        public static readonly string ADS_CHK_EMAIL_CELL_SEARCH_USER = "API_ADS_ADMIN_USER_PKG.CHK_EMAIL_CELL_SEARCH_USER";
        public static readonly string ADS_CHK_EMAIL_OR_CELL = "API_ADS_ADMIN_USER_PKG.CHK_EMAIL_OR_CELL";
        public static readonly string ADS_CHK_TFA_CONTACT_INFO = "API_ADS_ADMIN_USER_PKG.CHK_TFA_CONTACT_INFO";
        public static readonly string ADS_DEL_TFA_CONTACT_ADMIN_USERS = "API_ADS_ADMIN_USER_PKG.DEL_TFA_CONTACT_ADMIN_USERS";
        public static readonly string ADS_GET_ADMIN_USERS = "API_ADS_ADMIN_USER_PKG.GET_ADMIN_USERS";
        public static readonly string ADS_GET_ADS_WIDGETS_MENUS = "API_ADS_ADMIN_USER_PKG.GET_ADS_WIDGETS_MENUS";
        public static readonly string ADS_GET_CLAIMS_ATTACHMENTS = "API_ADS_ADMIN_USER_PKG.GET_CLAIMS_ATTACHMENTS";
        public static readonly string ADS_GET_DEPARTMENTS = "API_ADS_ADMIN_USER_PKG.GET_DEPARTMENTS";
        public static readonly string ADS_GET_GRP_ROLES = "API_ADS_ADMIN_USER_PKG.GET_GRP_ROLES";
        public static readonly string ADS_GET_GRP_ADM_SEL_ROLES = "API_ADS_ADMIN_USER_PKG.GET_GRP_ADM_SEL_ROLES";
        public static readonly string ADS_GET_GRP_ADM_SEL_SPORTS = "API_ADS_ADMIN_USER_PKG.GET_GRP_ADM_SEL_SPORTS";
        public static readonly string ADS_GET_GRP_SPORTS = "API_ADS_ADMIN_USER_PKG.GET_GRP_SPORTS";
        public static readonly string ADS_GET_MY_STUDENTS = "API_ADS_ADMIN_USER_PKG.GET_MY_STUDENTS";
        public static readonly string ADS_GET_PROV_SEL_TYPE = "API_ADS_ADMIN_USER_PKG.GET_PROV_SEL_TYPE";
        public static readonly string ADS_GET_PROVIDER_INFO = "API_ADS_ADMIN_USER_PKG.GET_PROVIDER_INFO";
        public static readonly string ADS_GET_REACT_ADMIN_DETAILS = "API_ADS_ADMIN_USER_PKG.GET_REACT_ADMIN_DETAILS";
        public static readonly string ADS_GET_ROLES = "API_ADS_ADMIN_USER_PKG.GET_ROLES";
        public static readonly string GET_SEL_ADS_EMP_INFO = "API_ADS_ADMIN_USER_PKG.GET_SEL_ADS_EMP_INFO";
        public static readonly string ADS_GET_SEL_EMP_INFO = "API_ADS_ADMIN_USER_PKG.GET_SEL_EMP_INFO";
        public static readonly string ADS_GET_TRA_SEL_SPORTS = "API_ADS_ADMIN_USER_PKG.GET_TRA_SEL_SPORTS";
        public static readonly string ADS_GET_USER_TYPE = "API_ADS_ADMIN_USER_PKG.GET_USER_TYPE";
        public static readonly string ADS_GRANT_ADMIN_TO_PORTAL_USER = "API_ADS_ADMIN_USER_PKG.GRANT_ADMIN_TO_PORTAL_USER";
        public static readonly string ADS_INSERT_NOTES_ADMIN_USER = "API_ADS_ADMIN_USER_PKG.INSERT_NOTES_ADMIN_USER";
        public static readonly string ADS_INSERT_TERMDATE_ADMIN_USER = "API_ADS_ADMIN_USER_PKG.INSERT_TERMDATE_ADMIN_USER";
        public static readonly string ADS_MANAGE_CLAIMS_ATTACHMENTS = "API_ADS_ADMIN_USER_PKG.MANAGE_CLAIMS_ATTACHMENTS";
        public static readonly string ADS_MNG_TFA_CON_INFO_ADMIN_USER = "API_ADS_ADMIN_USER_PKG.MNG_TFA_CON_INFO_ADMIN_USER";
        public static readonly string ADS_MNG_TFA_CON_INFO_PORTAL_USER = "API_ADS_ADMIN_USER_PKG.MNG_TFA_CON_INFO_PORTAL_USER";
        public static readonly string ADS_POP_EXTERNAL_ADMIN_USER = "API_ADS_ADMIN_USER_PKG.POP_EXTERNAL_ADMIN_USER";
        public static readonly string ADS_POP_GRP_ADM_USER_DEPT = "API_ADS_ADMIN_USER_PKG.POP_GRP_ADM_USER_DEPT";
        public static readonly string ADS_POP_GRP_ADM_USER_PROV = "API_ADS_ADMIN_USER_PKG.POP_GRP_ADM_USER_PROV";
        public static readonly string ADS_POP_GRP_ADM_USER_ROLES = "API_ADS_ADMIN_USER_PKG.POP_GRP_ADM_USER_ROLES";
        public static readonly string ADS_POP_GRP_ADM_USER_SPORTS = "API_ADS_ADMIN_USER_PKG.POP_GRP_ADM_USER_SPORTS";
        public static readonly string ADS_RESET_PWD_ADMIN_USER = "API_ADS_ADMIN_USER_PKG.RESET_PWD_ADMIN_USER";
        public static readonly string ADS_UNLOCK_ADMIN_USER = "API_ADS_ADMIN_USER_PKG.UNLOCK_ADMIN_USER";
        public static readonly string ADS_UPD_DOB_ADMIN_USER = "API_ADS_ADMIN_USER_PKG.UPD_DOB_ADMIN_USER";
        public static readonly string ADS_UPD_STAFF_ID_ADMIN_USER = "API_ADS_ADMIN_USER_PKG.UPD_STAFF_ID_ADMIN_USER";
        #endregion

        #region  Custom Campaign
        public static readonly string GET_CAMPAIGN_DTLS = "API_ADS_MANAGE_CAMPAIGN_PKG.GET_CAMPAIGN_DTLS";
        public static readonly string GET_CAMPAIGN_PTY_LIST = "API_ADS_MANAGE_CAMPAIGN_PKG.GET_CAMPAIGN_PTY_LIST";
        public static readonly string GET_PROVIDER_NAME = "API_ADS_MANAGE_CAMPAIGN_PKG.GET_PROVIDER_NAME";
        public static readonly string MNG_MANAGE_CAMPAIGN = "API_ADS_MANAGE_CAMPAIGN_PKG.MNG_MANAGE_CAMPAIGN";
        public static readonly string GET_MANAGE_CAMP_ROLES = "API_ADS_MANAGE_CAMPAIGN_PKG.GET_MANAGE_CAMP_ROLES";
        public static readonly string GET_PROVIDERS_DTLS = "API_ADS_MANAGE_CAMPAIGN_PKG.GET_PROVIDERS_DTLS";
        public static readonly string GET_FORM_DESIGN_DTLS = "API_ADS_MANAGE_CAMPAIGN_PKG.GET_FORM_DESIGN_DTLS";
        public static readonly string GET_CUST_CAMP_SPORTS = "API_ADS_MANAGE_CAMPAIGN_PKG.GET_CUST_CAMP_SPORTS";
        public static readonly string GET_PROVIDER_DTLS = "API_ADS_MANAGE_CAMPAIGN_PKG.GET_PROVIDER_DTLS";
        public static readonly string GET_CUST_CAMP_PAGE_LOAD = "API_ADS_MANAGE_CAMPAIGN_PKG.GET_CUST_CAMP_PAGE_LOAD";
        public static readonly string GET_CAMP_PARTICIPANS = "API_ADS_MANAGE_CAMPAIGN_PKG.GET_CAMP_PARTICIPANS";
        public static readonly string GET_EDIT_ACTIVE_STU = "API_ADS_MANAGE_CAMPAIGN_PKG.GET_EDIT_ACTIVE_STU";
        public static readonly string GET_ACTIVE_ALL = "API_ADS_MANAGE_CAMPAIGN_PKG.GET_ACTIVE_ALL";

        #endregion

        #region  PVCampParticipant
        public static readonly string GET_CAMP_DTLS = "API_ADS_CAMP_PARTCPNT_PKG.GET_CAMPS_DTLS";
        public static readonly string GET_CAMP_PARTICIPANTS = "API_ADS_CAMP_PARTCPNT_PKG.GET_CAMP_PARTICIPANTS";
        public static readonly string GET_CAMP_PARTICIPANT_DTLS = "API_ADS_CAMP_PARTCPNT_PKG.GET_CAMP_PARTICIPANT_DTLS";
        #endregion

        #region  Wellness Survey
        public static readonly string GET_WELLNESS_SURVEYS = "API_ADS_WELLNESS_SURVEY_PKG.GET_SURVEY_DETAILS";
        public static readonly string GET_SURVEY_DATE = "API_ADS_WELLNESS_SURVEY_PKG.GET_SURVEY_DATE";
        public static readonly string GET_SURVEY_PARTICIPANTS = "API_ADS_WELLNESS_SURVEY_PKG.GET_SURVEY_PARTICIPANTS";
        public static readonly string GET_QUESTION_TIMEZONE = "API_ADS_WELLNESS_SURVEY_PKG.GET_QUESTION_TIMEZONE";
        public static readonly string GET_SURVEY_PART_DETAILS = "API_ADS_WELLNESS_SURVEY_PKG.GET_SURVEY_PART_DETAILS";
        public static readonly string GET_SURVEY_STUDENT_LIST = "API_ADS_WELLNESS_SURVEY_PKG.GET_STUDENT_LIST";

        #endregion

        #region Treatment Reports
        //Treatment Log Date Reports
        public static readonly string GET_TREATMENT_LOG_BODY_AREA = "API_TREATMENT_REPORT_PKG.GET_TREATMENT_LOG_BODY_AREA";
        public static readonly string GET_TREATMENT_LOG_TREATMENTS = "API_TREATMENT_REPORT_PKG.GET_TREATMENT_LOG_TREATMENTS";
        public static readonly string GEN_TREATMENT_LOG_REPORT = "API_TREATMENT_REPORT_PKG.GEN_TREATMENT_LOG_REPORT";      

        //Treatment Log By Date (No Notes) Report
        public static readonly string GEN_TRMT_LOG_NO_NOTES_REPORT = "API_TREATMENT_REPORT_PKG.GEN_TRMT_LOG_NO_NOTES_REPORT";
        public static readonly string GET_TRMT_LOG_ATHLETIC_TRAINERS = "API_TREATMENT_REPORT_PKG.GET_TRMT_LOG_ATHLETIC_TRAINERS";       

        //Treatment Summary Report
        public static readonly string GEN_TRMT_SUMMARY_REPORT = "API_TREATMENT_REPORT_PKG.GEN_TRMT_SUMMARY_REPORT";        

        //Treatment Notes Report
        public static readonly string GEN_TRMT_NOTES_REPORT = "API_TREATMENT_REPORT_PKG.GEN_TRMT_NOTES_REPORT";
        public static readonly string GET_TREATMENT_NOTES_TYPE = "API_TREATMENT_REPORT_PKG.GET_TREATMENT_NOTES_TYPE";
        public static readonly string GET_INJURY_ID_LIST = "API_TREATMENT_REPORT_PKG.GET_INJURY_ID_LIST";     

        //Medical History Report
        public static readonly string GEN_MEDICAL_HISTORY_REPORT = "API_TREATMENT_REPORT_PKG.GEN_MEDICAL_HISTORY_REPORT";        

        //Missed Scheduled Treatment Report
        public static readonly string GEN_MIS_SCHEDULED_TRMT_REPORT = "API_TREATMENT_REPORT_PKG.GEN_MIS_SCHEDULED_TRMT_REPORT";       

        #endregion

        #region  Medical History
        public static readonly string GET_COMPLETED_DOCS = "API_ADS_MEDICAL_HISTORY_PKG.GET_COMPLETED_DOCS";
        public static readonly string GET_PENDING_DOCS = "API_ADS_MEDICAL_HISTORY_PKG.GET_PENDING_DOCS";
        #endregion

        #region  Add Medical History
        public static readonly string GET_MEDICAL_HISTORY_DTLS = "API_ADS_MEDICAL_HISTORY_PKG.GET_MEDICAL_HISTORY_DTLS";
        #endregion 

        #region Nutrition Setup
        public static readonly string GET_NUTRITIONIST_DTLS = "API_ADS_NUTRITION_SETUP_PKG.GET_NUTRITIONIST_DTLS";
        public static readonly string GET_ROOMS_DTLS = "API_ADS_NUTRITION_SETUP_PKG.GET_ROOMS_DTLS";
        public static readonly string GET_NUTRI_NOTES_TYPE_DTLS = "API_ADS_NUTRITION_SETUP_PKG.GET_NUTRI_NOTES_TYPE_DTLS";
        public static readonly string GET_NUTRI_FORM_DTLS = "API_ADS_NUTRITION_SETUP_PKG.GET_NUTRI_FORM_DTLS";
        public static readonly string GET_NUTRI_ATT_TYPE_DTLS = "API_ADS_NUTRITION_SETUP_PKG.GET_NUTRI_ATT_TYPE_DTLS";
        public static readonly string GET_NUTRI_NOTE_TEMP_DTLS = "API_ADS_NUTRITION_SETUP_PKG.GET_NUTRI_NOTE_TEMP_DTLS";
        public static readonly string GET_NUTRI_NOTES = "API_ADS_NUTRITION_SETUP_PKG.GET_NUTRI_NOTES";
        public static readonly string MNG_ADS_RESOURCES = "API_ADS_NUTRITION_SETUP_PKG.MNG_ADS_RESOURCES";
        public static readonly string MNG_NUTRI_NOTE_TYPES = "API_ADS_NUTRITION_SETUP_PKG.MNG_NUTRI_NOTE_TYPES";
        public static readonly string MNG_NUTRI_FORM_TYPES = "API_ADS_NUTRITION_SETUP_PKG.MNG_NUTRI_FORM_TYPES";
        public static readonly string MNG_NUTRI_ATTACH_TYPES = "API_ADS_NUTRITION_SETUP_PKG.MNG_NUTRI_ATTACH_TYPES";
        public static readonly string MNG_NUTRI_NOTE_TEMP = "API_ADS_NUTRITION_SETUP_PKG.MNG_NUTRI_NOTE_TEMP";
        public static readonly string SORT_NUTRI_NOT_TYPES = "API_ADS_NUTRITION_SETUP_PKG.SORT_NUTRI_NOT_TYPES";
        public static readonly string SORT_NUTRI_FORM_TYPE = "API_ADS_NUTRITION_SETUP_PKG.SORT_NUTRI_FORM_TYPE";
        public static readonly string GET_NUTRI_FORM_SEC = "API_ADS_NUTRITION_SETUP_PKG.GET_NUTRI_FORM_SEC";
        public static readonly string MNG_NUTRI_FORM_SEC = "API_ADS_NUTRITION_SETUP_PKG.MNG_NUTRI_FORM_SEC";
        public static readonly string SORT_NUTRI_FORM_SEC = "API_ADS_NUTRITION_SETUP_PKG.SORT_NUTRI_FORM_SEC";
        public static readonly string GET_NUTRI_FORM_QUESTION = "API_ADS_NUTRITION_SETUP_PKG.GET_NUTRI_FORM_QUESTION";
        public static readonly string MNG_NUTRI_FORM_QUESTION = "API_ADS_NUTRITION_SETUP_PKG.MNG_NUTRI_FORM_QUESTION";
        public static readonly string SORT_NUTRI_FORM_QUESTION = "API_ADS_NUTRITION_SETUP_PKG.SORT_NUTRI_FORM_QUESTION";
        public static readonly string GET_NUTRI_FORM_POT_ANS = "API_ADS_NUTRITION_SETUP_PKG.GET_NUTRI_FORM_POT_ANS";
        public static readonly string MNG_NUTRI_FORM_POT_ANS = "API_ADS_NUTRITION_SETUP_PKG.MNG_NUTRI_FORM_POT_ANS";
        public static readonly string SORT_NUTRI_FORM_POT_ANS = "API_ADS_NUTRITION_SETUP_PKG.SORT_NUTRI_FORM_POT_ANS";
        #endregion

        #region  Nutrition Appointment Queue
        public static readonly string GET_ADS_RES_ID = "API_ADS_NUT_APPT_QUE_PKG.GET_ADS_RES_ID";
        public static readonly string GET_APPOINTMENT_QUEUE = "API_ADS_NUT_APPT_QUE_PKG.GET_APPOINTMENT_QUEUE";
        public static readonly string GET_SUP_NUTRITIONIST = "API_ADS_NUT_APPT_QUE_PKG.GET_SUP_NUTRITIONIST";
        public static readonly string MNG_ADS_NUTRI_VISITS = "API_ADS_NUT_APPT_QUE_PKG.MNG_ADS_NUTRI_VISITS";
        #endregion

        #region  Partial view for student classifications
        public static readonly string GET_STUDENT_CLASSIFI = "API_PV_STU_CLASS_PKG.GET_STUDENT_CLASSIFI";
        #endregion

        #region  Wellness Questionnaire
        public static readonly string GET_WELLNESS_SURVEY_CUST_FORM = "API_ADS_WELLNESS_QUES_PKG.GET_WELLNESS_SURVEY_CUST_FORM";
        public static readonly string GET_CUST_FORM_SECTIONS = "API_ADS_WELLNESS_QUES_PKG.GET_CUST_FORM_SECTIONS";
        public static readonly string GET_CUST_FORM_QUESTIONS = "API_ADS_WELLNESS_QUES_PKG.GET_CUST_FORM_QUESTIONS";
        public static readonly string GET_CUST_FORM_POT_ANS = "API_ADS_WELLNESS_QUES_PKG.GET_CUST_FORM_POT_ANS";
        public static readonly string GET_CUSTOM_FORM_DETAILS = "API_ADS_WELLNESS_QUES_PKG.GET_CUSTOM_FORM_DETAILS";
        public static readonly string MNG_ADS_CUSTOM_FORMS = "API_ADS_WELLNESS_QUES_PKG.MNG_CUSTOM_FORMS";
        public static readonly string MNG_CUST_FORM_SEC = "API_ADS_WELLNESS_QUES_PKG.MNG_CUST_FORM_SEC";
        public static readonly string MNG_CUST_FORM_QUES = "API_ADS_WELLNESS_QUES_PKG.MNG_CUST_FORM_QUES";
        public static readonly string MNG_CUST_POT_ANSWER = "API_ADS_WELLNESS_QUES_PKG.MNG_CUST_POT_ANSWER";
        public static readonly string SORT_CUST_FORM_SEC = "API_ADS_WELLNESS_QUES_PKG.SORT_CUST_FORM_SEC";
        public static readonly string SORT_CUST_FORM_QUES = "API_ADS_WELLNESS_QUES_PKG.SORT_CUST_FORM_QUES";
        public static readonly string SORT_CUST_POT_ANS = "API_ADS_WELLNESS_QUES_PKG.SORT_CUST_POT_ANS";
        public static readonly string MNG_COPY_CUSTOM_FORMS = "API_ADS_WELLNESS_QUES_PKG.MNG_COPY_CUSTOM_FORMS";
        #endregion

        #region  InpowerIQ Reports
        public static readonly string GET_CASH_DEPOSITS = "API_ADS_CASH_DEPOSIT_REP_PKG.GET_CASH_DEPOSITS";
        public static readonly string GET_STRENGTH_COACHES = "API_ADS_PACKAGE_ACT_REP_PKG.GET_STRENGTH_COACHES";
        public static readonly string GET_PACKAGE_ACT_REPORT = "API_ADS_PACKAGE_ACT_REP_PKG.GET_PACKAGE_ACT_REPORT";
        public static readonly string GET_STRENGTH_COACHES_DTLS = "API_ADS_UNPAID_REP_PKG.GET_STRENGTH_COACHES_DTLS";
        public static readonly string GET_UNPAID_PACKAGE_REPORT = "API_ADS_UNPAID_REP_PKG.GET_UNPAID_PACKAGE_REPORT";
        #endregion

        #region  ADSCompliance
        public static readonly string GET_SIGNED_DOC = "API_ADS_COMPLIANCE_PKG.GET_SIGNED_DOC";
        public static readonly string GET_UNSIGNED_DOC = "API_ADS_COMPLIANCE_PKG.GET_UNSIGNED_DOC";
        public static readonly string MNG_STU_COMP_DOCS = "API_ADS_COMPLIANCE_PKG.MNG_STU_COMP_DOCS";
        #endregion

        #region  CampManulEntry
        public static readonly string GET_TEST_SCH_HDRS_NAME = "API_ADS_CAMP_MAN_ENTRY_PKG.GET_TEST_SCH_HDRS_NAME";
        public static readonly string GET_ATTEMPT = "API_ADS_CAMP_MAN_ENTRY_PKG.GET_ATTEMPT";
        public static readonly string GET_TEST_LIST = "API_ADS_CAMP_MAN_ENTRY_PKG.GET_TEST_LIST";
        public static readonly string GET_SCORES = "API_ADS_CAMP_MAN_ENTRY_PKG.GET_SCORES";
        public static readonly string MNG_CAMP_TEST_RESULTS = "API_ADS_CAMP_MAN_ENTRY_PKG.MNG_CAMP_TEST_RESULTS";
        public static readonly string GET_STUDENT_LIST = "API_ADS_CAMP_MAN_ENTRY_PKG.GET_STUDENT_LIST";
        #endregion

        #region  Tutor Appointments
        public static readonly string BIND_SCHEDULER = "API_ADS_TUTOR_APP_PKG.BIND_SCHEDULER";
        public static readonly string GET_RESOURCES = "API_ADS_TUTOR_APP_PKG.GET_RESOURCES";
        public static readonly string LOAD_RESOURCES = "API_ADS_TUTOR_APP_PKG.LOAD_RESOURCES";
        public static readonly string MANAGE_TUT_APPOINTMENTS = "API_ADS_TUTOR_APP_PKG.MANAGE_TUT_APPOINTMENTS";
        public static readonly string GET_ROOMS = "API_ADS_TUTOR_APP_PKG.GET_ROOMS";
        public static readonly string GET_SUBJECTS = "API_ADS_TUTOR_APP_PKG.GET_SUBJECTS";
        public static readonly string GET_TUTORS = "API_ADS_TUTOR_APP_PKG.GET_TUTORS";
        public static readonly string GET_STUDENTS = "API_ADS_TUTOR_APP_PKG.GET_STUDENTS";
        public static readonly string GET_ADS_APPT_EXC_MSG = "API_ADS_TUTOR_APP_PKG.GET_ADS_APPT_EXC_MSG";
        public static readonly string UPDATE_STATUS = "API_ADS_TUTOR_APP_PKG.UPDATE_STATUS";
        public static readonly string GET_APP_DATA = "API_ADS_TUTOR_APP_PKG.GET_APP_DATA";
        public static readonly string GET_TUT_ATT_DATA = "API_ADS_TUTOR_APP_PKG.GET_TUT_ATT_DATA";
        public static readonly string GET_STU_ATT_DATA = "API_ADS_TUTOR_APP_PKG.GET_STU_ATT_DATA";
        public static readonly string GET_SUP_PROVIDERS = "API_ADS_TUTOR_APP_PKG.GET_SUP_PROVIDERS";
        public static readonly string MNG_ADS_GRP_STU_APPT = "API_ADS_TUTOR_APP_PKG.MNG_ADS_GRP_STU_APPT";

        #endregion

        #region PM Appointments
        public static readonly string GET_CENTERS = "API_ADS_PM_APPT_PKG.GET_CENTERS";
        public static readonly string PM_BIND_SCHEDULER = "API_ADS_PM_APPT_PKG.BIND_SCHEDULER";
        public static readonly string PM_GET_RESOURCES = "API_ADS_PM_APPT_PKG.GET_RESOURCES";
        public static readonly string PM_LOAD_RESOURCES = "API_ADS_PM_APPT_PKG.LOAD_RESOURCES";
        public static readonly string MNG_PU_HC_RES_PREFS = "API_ADS_PM_APPT_PKG.MNG_PU_HC_RES_PREFS";
        public static readonly string GET_RESCH_WAIT_CNT = "API_ADS_PM_APPT_PKG.GET_RESCH_WAIT_CNT";
        public static readonly string GET_WAIT_LIST = "API_ADS_PM_APPT_PKG.GET_WAIT_LIST";
        public static readonly string GET_RESCH_LIST = "API_ADS_PM_APPT_PKG.GET_RESCH_LIST";
        public static readonly string GET_PM_APPOINTMENT_TYPES = "API_ADS_PM_APPT_PKG.GET_APPT_TYPES";
        public static readonly string GET_PM_FORM_TYPES = "API_ADS_PM_APPT_PKG.GET_FORM_TYPES";
        public static readonly string GET_PM_PROVIDERS = "API_ADS_PM_APPT_PKG.GET_PM_PROVIDERS";
        public static readonly string GET_PM_RESOURCES = "API_ADS_PM_APPT_PKG.GET_PM_RESOURCES";
        public static readonly string GET_PM_APPT_REASONS = "API_ADS_PM_APPT_PKG.GET_APPT_REASONS";
        public static readonly string GET_PM_APPT_SYMPTOMS = "API_ADS_PM_APPT_PKG.GET_SYMPTOMS";
        public static readonly string GET_PM_APPT_SYS_SECTIONS = "API_ADS_PM_APPT_PKG.GET_SYSTEM_SECTIONS";
        public static readonly string GET_PM_STUDENT_INFO = "API_ADS_PM_APPT_PKG.GET_PM_STUDENT_INFO";
        public static readonly string GET_PM_APPT_EXC_MESG = "API_ADS_PM_APPT_PKG.GET_PM_APPT_EXC_MESG";
        public static readonly string MNG_PM_APPOINTMENTS = "API_ADS_PM_APPT_PKG.MNG_PM_APPOINTMENTS";
        public static readonly string GET_GROUP_PARTICIPANTS = "API_ADS_PM_APPT_PKG.GET_GROUP_PARTICIPANTS";
        public static readonly string GET_PAYMENT_INFO_FOR_APPT = "API_ADS_PM_APPT_PKG.GET_PAYMENT_INFO_FOR_APPT";
        public static readonly string GET_AMD_CLM_RECONS = "API_ADS_PM_APPT_PKG.GET_AMD_CLM_RECONS";
        public static readonly string MNG_PM_APPT_STATUS = "API_ADS_PM_APPT_PKG.MNG_PM_APPT_STATUS";
        public static readonly string AMD_APPLY_VISIT_PYMT = "API_ADS_PM_APPT_PKG.AMD_APPLY_VISIT_PYMT";
        public static readonly string GET_GROUP_STUDENTS_INFO = "API_ADS_PM_APPT_PKG.GET_GROUP_STUDENTS_INFO";
        public static readonly string MNG_PM_GRP_APPT = "API_ADS_PM_APPT_PKG.MNG_PM_GRP_APPT";
        #endregion

        #region  PVNutrition Visit Info
        public static readonly string GET_NUTRI_STU_INFO = "API_ADS_NUTRI_VISIT_INFO_PKG.GET_NUTRI_STU_INFO";
        public static readonly string GET_NUTRI_STU_ELAPSED = "API_ADS_NUTRI_VISIT_INFO_PKG.GET_NUTRI_STU_ELAPSED";
        public static readonly string ADS_NUTRI_VISIT_CERTIFY = "API_ADS_NUTRI_VISIT_INFO_PKG.ADS_NUTRI_VISIT_CERTIFY";
        #endregion

        #region  PVNutAttachments
        public static readonly string GET_NUTRI_ATTACH_INFO = "API_ADS_NUTRI_ATTACHMENTS_PKG.GET_NUTRI_ATTACH_INFO";
        public static readonly string GET_NUTRI_ATTACH_TYPE = "API_ADS_NUTRI_ATTACHMENTS_PKG.GET_NUTRI_ATTACH_TYPE";
        public static readonly string GET_ATTACH_NOTES_DATA = "API_ADS_NUTRI_ATTACHMENTS_PKG.GET_ATTACH_NOTES_DATA";
        public static readonly string UPD_NUTRITION_ATTACHMENT = "API_ADS_NUTRI_ATTACHMENTS_PKG.UPD_NUTRITION_ATTACHMENT";
        #endregion

        #region  PVNutNotes
        public static readonly string GET_NUTRITION_NOTES = "API_ADS_NUTRI_NOTES_PKG.GET_NUTRITION_NOTES";
        public static readonly string GET_NOTES_TYPES = "API_ADS_NUTRI_NOTES_PKG.GET_NOTES_TYPES";
        public static readonly string GET_NOTES_TEMPLATE = "API_ADS_NUTRI_NOTES_PKG.GET_NOTES_TEMPLATE";
        public static readonly string GET_NOTES_DATA_FOR = "API_ADS_NUTRI_NOTES_PKG.GET_NOTES_DATA_FOR";
        public static readonly string MNG_NUTRITION_NOTES = "API_ADS_NUTRI_NOTES_PKG.MNG_NUTRITION_NOTES";
        #endregion

        #region  Daily IPC Check In
        public static readonly string GET_IPC_CHECK_IN_REP = "API_IPC_CHECK_IN_PKG.GET_IPC_CHECK_IN_REP";
        #endregion

        #region  SURVEY STATUS REPORT
        public static readonly string GET_SURVEY_STATUS = "API_ADS_SURVEY_STATUS_PKG.GET_SURVEY_STATUS";
        public static readonly string GET_SURVEY_STATUS_REPORT = "API_ADS_SURVEY_STATUS_PKG.GET_SURVEY_STATUS_REPORT";
        #endregion

        #region  Alert Types
        public static readonly string GET_ALERT_TYPES = "API_PV_ALERT_TYPE_PKG.GET_ALERT_TYPES";
        public static readonly string MNG_ALLERGY_TYPES = "API_PV_ALERT_TYPE_PKG.MNG_ALLERGY_TYPES";
        public static readonly string UPD_SORT_ALLERGY_TYPES = "API_PV_ALERT_TYPE_PKG.UPD_SORT_ALLERGY_TYPES";
        #endregion

        #region  Partial view for Add Scheduled Treatments 
        public static readonly string GET_SCH_TRE_ATH_TRAI = "API_ADD_SCH_TRMT_PKG.GET_SCH_TRE_ATH_TRAI";
        public static readonly string GET_PV_SCH_TREATMENT = "API_ADD_SCH_TRMT_PKG.GET_PV_SCH_TREATMENT";
        public static readonly string MNG_PV_SCHEDULE_TRMT = "API_ADD_SCH_TRMT_PKG.MNG_PV_SCHEDULE_TRMT";
        public static readonly string GET_ADD_TRMT_DTLS = "API_ADD_SCH_TRMT_PKG.GET_ADD_TRMT_DTLS";
        public static readonly string GET_SCH_TRMT_PG_LOAD = "API_ADD_SCH_TRMT_PKG.GET_SCH_TRMT_PG_LOAD";
        public static readonly string MNG_TRMT_SCH_DTLS = "API_ADD_SCH_TRMT_PKG.MNG_TRMT_SCH_DTLS";
        public static readonly string MNG_SORT_TRE_SCH_DTL = "API_ADD_SCH_TRMT_PKG.MNG_SORT_TRE_SCH_DTL";
        #endregion

        #region  Partial view for ADS Injury Eval 
        public static readonly string GET_EVAL_ATH_TRAINER = "API_ADS_INJ_EVAL_PKG.GET_EVAL_ATH_TRAINER";
        public static readonly string MNG_INJ_EVAL_DTLS = "API_ADS_INJ_EVAL_PKG.MNG_INJ_EVAL_DTLS";
        public static readonly string GET_ADS_INJ_EVAL_REP = "API_ADS_INJ_EVAL_PKG.GET_ADS_INJ_EVAL_REP";
        public static readonly string MNG_INJURY_EVAL_DTLS = "API_ADS_INJ_EVAL_PKG.MNG_INJURY_EVAL_DTLS";
        public static readonly string GET_INJ_EVAL_PG_LOAD = "API_ADS_INJ_EVAL_PKG.GET_INJ_EVAL_PG_LOAD";
        public static readonly string GET_INJ_EVAL_DTLS = "API_ADS_INJ_EVAL_PKG.GET_INJ_EVAL_DTLS";
        #endregion

        #region  PVNutSummary
        public static readonly string GET_NUTRI_SUMMARY_INFO_ATT = "API_ADS_NUTRI_SUMMARY_PKG.GET_NUTRI_SUMMARY_INFO_ATT";
        #endregion

        #region  Login Credential
        public static readonly string REQUEST_FORGOT_CREDENTIAL = "API_APP_CRED_PKG.REQUEST_FORGOT_CREDENTIAL";
        #endregion

        #region  PVNutCounselForms
        public static readonly string GET_NUTRI_COUNSEL_FORMS = "API_ADS_NUTRI_FORMS_PKG.GET_NUTRI_COUNSEL_FORMS";
        public static readonly string GET_COUNSEL_FORMS_TYPES = "API_ADS_NUTRI_FORMS_PKG.GET_COUNSEL_FORMS_TYPES";
        public static readonly string GET_FORM_ANSWER = "API_ADS_NUTRI_FORMS_PKG.GET_FORM_ANSWER";
        public static readonly string GET_POTENTIAL_ANSWERS = "API_ADS_NUTRI_FORMS_PKG.GET_POTENTIAL_ANSWERS";
        public static readonly string GET_FORMS_DATA_FOR = "API_ADS_NUTRI_FORMS_PKG.GET_FORMS_DATA_FOR";
        public static readonly string MNG_NUTRI_FORM_ANS = "API_ADS_NUTRI_FORMS_PKG.MNG_NUTRI_FORM_ANS";
        #endregion

        #region  PVNutrition Notes
        public static readonly string GET_STU_NUTRI_NOTES = "API_ADS_PV_STU_NUT_NOTES_PKG.GET_STU_NUTRI_NOTES";
        #endregion

        #region  InjuryHisAttachment
        public static readonly string GET_STU_GRP_ATT_TYPE = "API_ADS_INJURY_HIS_ATTACH_PKG.GET_STU_GRP_ATT_TYPE";
        public static readonly string GET_STU_INJURY_HIS_ATTACH = "API_ADS_INJURY_HIS_ATTACH_PKG.GET_STU_INJURY_HIS_ATTACH";
        #endregion

        #region  Camp Approve Queue
        public static readonly string GET_CAMP_LIST = "API_CAMP_APPROVE_QUEUE_PKG.GET_CAMP_LIST";
        public static readonly string GET_CAMP_APPROVE_LIST = "API_CAMP_APPROVE_QUEUE_PKG.GET_CAMP_APPROVE_LIST";
        public static readonly string MNG_APPROVE_CAMP_ONLINE_REG = "API_CAMP_APPROVE_QUEUE_PKG.MNG_APPROVE_CAMP_ONLINE_REG";
        #endregion

        #region  PVStudentInsurance
        public static readonly string GET_STU_BILL_INS_DTLS = "API_APP_STUDENT_INSURANCE_PKG.GET_STU_BILL_INS_DTLS";
        public static readonly string GET_REASON_CODE = "API_APP_STUDENT_INSURANCE_PKG.GET_REASON_CODE";
        public static readonly string GET_STU_INSURANCE_DTL = "API_APP_STUDENT_INSURANCE_PKG.GET_STU_INSURANCE_DTL";
        public static readonly string GET_INSURANCE_SEARCH_RESULT = "API_APP_STUDENT_INSURANCE_PKG.GET_INSURANCE_SEARCH_RESULT";
        public static readonly string GET_BIND_EDI_REJ_REASONS = "API_APP_STUDENT_INSURANCE_PKG.GET_BIND_EDI_REJ_REASONS";
        public static readonly string GET_VOI_HIS = "API_APP_STUDENT_INSURANCE_PKG.GET_VOI_HIS";
        public static readonly string GET_BILL_PAY_OPT_DTLS = "API_APP_STUDENT_INSURANCE_PKG.GET_BILL_PAY_OPT_DTLS";
        #endregion

        #region  Add Injury Incident Doctor Orders Partial View
        public static readonly string GET_INJ_INC_DOC_ORDER = "API_ADD_INJ_DOC_ORD_PKG.GET_INJ_INC_DOC_ORDER";
        public static readonly string GET_INJ_DOC_ORD_DET_NES = "API_ADD_INJ_DOC_ORD_PKG.GET_INJ_DOC_ORD_DET_NES";
        public static readonly string GET_INJ_DOC_ORD_TEMP = "API_ADD_INJ_DOC_ORD_PKG.GET_INJ_DOC_ORD_TEMP";
        public static readonly string GET_DOC_ORD_ATH_DOC = "API_ADD_INJ_DOC_ORD_PKG.GET_DOC_ORD_ATH_DOC";
        public static readonly string GET_INJ_DOC_ORD_DETAILS = "API_ADD_INJ_DOC_ORD_PKG.GET_INJ_DOC_ORD_DETAILS";
        public static readonly string GET_INJ_DOC_ORD_PRO = "API_ADD_INJ_DOC_ORD_PKG.GET_INJ_DOC_ORD_PRO";
        public static readonly string GET_DOC_ORD_INJ_DET = "API_ADD_INJ_DOC_ORD_PKG.GET_DOC_ORD_INJ_DET";
        public static readonly string GET_DR_ORD_TEMP_SAVE_CLK = "API_ADD_INJ_DOC_ORD_PKG.GET_DR_ORD_TEMP_SAVE_CLK";
        public static readonly string GET_DR_ORD_CHK_CLM_EXIT = "API_ADD_INJ_DOC_ORD_PKG.GET_DR_ORD_CHK_CLM_EXIT";
        public static readonly string GET_LOAD_DOCTORS_ORD = "API_ADD_INJ_DOC_ORD_PKG.GET_LOAD_DOCTORS_ORD";
        public static readonly string MNG_DOCTOR_ORD_DTLS = "API_ADD_INJ_DOC_ORD_PKG.MNG_DOCTOR_ORD_DTLS";
        public static readonly string MNG_DOCTOR_ORDERS = "API_ADD_INJ_DOC_ORD_PKG.MNG_DOCTOR_ORDERS";
        public static readonly string MNG_DOC_ORDER_DET_WRAP = "API_ADD_INJ_DOC_ORD_PKG.MNG_DOC_ORDER_DET_WRAP";
        public static readonly string MNG_DOCOTOR_ORDER_TEMP = "API_ADD_INJ_DOC_ORD_PKG.MNG_DOCOTOR_ORDER_TEMP";
        #endregion

        #region  BillNotes
        public static readonly string GET_NOTES = "API_APP_BILL_NOTES_PKG.GET_NOTES";
        public static readonly string MNG_APP_BILLING_NOTES = "API_APP_BILL_NOTES_PKG.MNG_APP_BILLING_NOTES";
        #endregion

        #region  BillAttachments
        public static readonly string GET_BILL_ATTACHMENT = "API_APP_BILL_ATT_PKG.GET_BILL_ATTACHMENT";
        public static readonly string GET_BILL_ATTACHMENT_TYPES = "API_APP_BILL_ATT_PKG.GET_BILL_ATTACHMENT_TYPES";
        #endregion

        #region  AdsStandardReport
        public static readonly string GET_GOAL_SUMMARY = "API_ADS_STANDARD_REP_PKG.GET_GOAL_SUMMARY";
        public static readonly string GET_THERAPYS_BY_DATE = "API_ADS_STANDARD_REP_PKG.GET_THERAPYS_BY_DATE";
        public static readonly string GET_THERAPY_BY_DATE = "API_ADS_STANDARD_REP_PKG.GET_THERAPY_BY_DATE";
        public static readonly string GET_GOAL_DTLS = "API_ADS_STANDARD_REP_PKG.GET_GOAL_DTLS";
        public static readonly string GET_THERAPY_BY_STU_GOAL_DTLS = "API_ADS_STANDARD_REP_PKG.GET_THERAPY_BY_STU_GOAL_DTLS";
        #endregion

        #region  Nut Schedules Partial View
        public static readonly string GET_NUT_SCH_NUT_LIST = "API_NUT_SCHEDULES_PKG.GET_NUT_SCH_NUT_LIST";
        public static readonly string GET_NUT_SCH_WORK_HOURS = "API_NUT_SCHEDULES_PKG.GET_NUT_SCH_WORK_HOURS";
        public static readonly string GET_NUT_SCH_AVAIL = "API_NUT_SCHEDULES_PKG.GET_NUT_SCH_AVAIL";
        public static readonly string MNG_POP_REC_ADS_RES_SCH = "API_NUT_SCHEDULES_PKG.MNG_POP_REC_ADS_RES_SCH";
        public static readonly string GET_ADS_OVL_SCH_MESSAGE = "API_NUT_SCHEDULES_PKG.GET_ADS_OVL_SCH_MESSAGE";
        public static readonly string FIND_RESCHEDULES_ADS_APPT = "API_NUT_SCHEDULES_PKG.FIND_RESCHEDULES_ADS_APPT";
        public static readonly string MANAGE_ADS_RES_SCH = "API_NUT_SCHEDULES_PKG.MANAGE_ADS_RES_SCH";
        #endregion

        #region  Review Chart Queue
        public static readonly string GET_REVIEW_DATE_FLAG = "API_ADS_CHART_QUEUE_PKG.GET_REVIEW_DATE_FLAG";
        public static readonly string GET_CHART_VISIBILITY_COUNT = "API_ADS_CHART_QUEUE_PKG.GET_CHART_VISIBILITY_COUNT";
        public static readonly string GET_CHART_REVIEW_STUDENT = "API_ADS_CHART_QUEUE_PKG.GET_CHART_REVIEW_STUDENT";
        public static readonly string GET_CHART_STUDENT_INFO = "API_ADS_CHART_QUEUE_PKG.GET_STUDENT_INFO";
        public static readonly string GET_PROVIDER_FLAG = "API_ADS_CHART_QUEUE_PKG.GET_PROVIDER_FLAG";
        public static readonly string GET_REVIEW_RECORD = "API_ADS_CHART_QUEUE_PKG.GET_REVIEW_RECORD";
        public static readonly string GET_REVIEW_INJURY_DETAILS = "API_ADS_CHART_QUEUE_PKG.GET_INJURY_DETAILS";
        public static readonly string GET_VIEW_CONCUSSION = "API_ADS_CHART_QUEUE_PKG.GET_VIEW_CONCUSSION";
        public static readonly string GET_REVIEW_INJURY_NOTE = "API_ADS_CHART_QUEUE_PKG.GET_INJURY_NOTE";
        public static readonly string GET_TREAT_NOTE = "API_ADS_CHART_QUEUE_PKG.GET_TREAT_NOTE";
        public static readonly string GET_TREAT_NOTES_HISTORY = "API_ADS_CHART_QUEUE_PKG.GET_TREAT_NOTES_HISTORY";
        public static readonly string GET_TREAT_NOTE_TYPE = "API_ADS_CHART_QUEUE_PKG.GET_TREAT_NOTE_TYPE";
        public static readonly string GET_NOTES_TRAINER = "API_ADS_CHART_QUEUE_PKG.GET_NOTES_TRAINER";
        public static readonly string GET_REV_ATHLETIC_TRAINER = "API_ADS_CHART_QUEUE_PKG.GET_REV_ATHLETIC_TRAINER";
        public static readonly string MNG_ADS_INJURY_NOTES = "API_ADS_CHART_QUEUE_PKG.MNG_ADS_INJURY_NOTES";
        public static readonly string MANAGE_REVIEW_ADS = "API_ADS_CHART_QUEUE_PKG.MANAGE_REVIEW_ADS";
        #endregion

        #region  Billcontext
        public static readonly string GET_BILL_STU_CONTEXT = "API_APP_BILL_GET_CONTEXT_PKG.GET_BILL_STU_CONTEXT";
        #endregion

        #region  Academic Setup
        public static readonly string GET_ADS_RESOURCES = "API_ADS_APPT_PKG.GET_ADS_RESOURCES";
        public static readonly string GET_ACADEMIC_SUBJECTS = "API_ADS_APPT_PKG.GET_SUBJECTS";
        public static readonly string MNG_ACAD_SUBJECT = "API_ADS_APPT_PKG.MNG_ACAD_SUBJECT";
        #endregion

        #region  BillErrors
        public static readonly string GET_BILL_ERRORS = "API_APP_BILL_ERRORS_PKG.GET_BILL_ERRORS";
        public static readonly string GET_BILL_ERROR_NOTES = "API_APP_BILL_ERRORS_PKG.GET_BILL_ERROR_NOTES";
        #endregion

        #region  PVBillExcludeClaims
        public static readonly string GET_EXCLUDE_DTLS = "API_APP_BILL_EXC_CLAIMS_PKG.GET_EXCLUDE_DTLS";
        public static readonly string GET_EXCLUDE_REASON_CODES = "API_APP_BILL_EXC_CLAIMS_PKG.GET_EXCLUDE_REASON_CODES";
        public static readonly string MNG_APP_CLAIM_WRITEOFF = "API_APP_BILL_EXC_CLAIMS_PKG.MNG_APP_CLAIM_WRITEOFF";
        public static readonly string MNG_APP_VOID_CLAIM = "API_APP_BILL_EXC_CLAIMS_PKG.MNG_APP_VOID_CLAIM";
        #endregion

        #region  PVBillPayments
        public static readonly string GET_AMD_CLM_RECON_PAY_DTLS = "API_APP_BILL_PAYMENTS_PKG.GET_AMD_CLM_RECON_PAY_DTLS";
        public static readonly string GET_AMD_INS_PYMT_DTLS = "API_APP_BILL_PAYMENTS_PKG.GET_AMD_INS_PYMT_DTLS";
        #endregion

        #region  Survey Results Report
        public static readonly string GET_SURVEY_NAME = "API_ADS_SURVEY_RESULTS_PKG.GET_SURVEY_NAME";
        public static readonly string GET_CAMP_COUNTS = "API_ADS_SURVEY_RESULTS_PKG.GET_CAMP_COUNTS";
        public static readonly string GET_SURVEY_RESULT_REPORT = "API_ADS_SURVEY_RESULTS_PKG.GET_SURVEY_RESULT_REPORT";
        #endregion

        #region  ADSBilling
        public static readonly string GET_STU_BILL_CLAIM_DTLS = "API_APP_BILLING_PKG.GET_STU_BILL_CLAIM_DTLS";
        #endregion

        #region  ADSBillingCodes
        public static readonly string GET_NUTRI_FLAG_DTLS = "API_APP_BILLING_CODES_PKG.GET_NUTRI_FLAG_DTLS";
        public static readonly string GET_APP_BILL_PROC_CODE = "API_APP_BILLING_CODES_PKG.GET_APP_BILL_PROC_CODE";
        public static readonly string GET_BILLING_DX_CODES = "API_APP_BILLING_CODES_PKG.GET_BILLING_DX_CODES";
        public static readonly string GET_MODIFIERS = "API_APP_BILLING_CODES_PKG.GET_MODIFIERS";
        public static readonly string GET_RSN_CODES = "API_APP_BILLING_CODES_PKG.GET_RSN_CODES";
        public static readonly string MNG_ADS_BILLING_DX_CODE = "API_APP_BILLING_CODES_PKG.MNG_ADS_BILLING_DX_CODE";
        public static readonly string MNG_ADS_BILLING_PROC_CODE = "API_APP_BILLING_CODES_PKG.MNG_ADS_BILLING_PROC_CODE";
        public static readonly string GET_BILL_DIAGNOSIS = "API_APP_BILLING_CODES_PKG.GET_BILL_DIAGNOSIS";
        public static readonly string GET_BILL_PROCEDURE_CODES = "API_APP_BILLING_CODES_PKG.GET_BILL_PROCEDURE_CODES";
        public static readonly string MNG_PROCEDURE_CODES = "API_APP_BILLING_CODES_PKG.MNG_PROCEDURE_CODES";
        public static readonly string MNG_DX_CODES = "API_APP_BILLING_CODES_PKG.MNG_DX_CODES";
        public static readonly string GET_SUGGEST_CPT_CODE = "API_APP_BILLING_CODES_PKG.GET_SUGGEST_CPT_CODE";
        public static readonly string GET_GRP_BILLING_DTLS = "API_APP_BILLING_CODES_PKG.GET_GRP_BILLING_DTLS";
        public static readonly string GET_APP_STU_DTLS = "API_APP_BILLING_CODES_PKG.GET_APP_STU_DTLS";

        #endregion

        #region  Coach's Reports      
        public static readonly string GET_ALPHA_BYSTUDENT = "API_COACHES_REPORTS_PKG.GET_ALPHA_BYSTUDENT";
        public static readonly string GET_MISSED_PRACTICE_GAME = "API_COACHES_REPORTS_PKG.GET_MISSED_PRACTICE_GAME";
        public static readonly string GET_COACH_REPORT_NOTE = "API_COACHES_REPORTS_PKG.GET_COACH_REPORT_NOTE";
        #endregion

        #region  PVGeneralMedicalHistory
        public static readonly string GET_QUICK_REVIEW = "API_ADS_GEN_MED_HIS_PKG.GET_QUICK_REVIEW";
        #endregion

        #region  PVSOAPNoteHistory
        public static readonly string GET_SOAP_NOTES = "API_ADS_SOAP_NOTE_HIS_PKG.GET_SOAP_NOTES";
        #endregion

        #region  PVInsuranceDetails
        public static readonly string GET_INSURANCE_DETAILS = "API_ADS_INSURANCE_DETAILS_PKG.GET_INSURANCE_DETAILS";
        #endregion

        #region  GetApplicationList
        public static readonly string GET_APPS_LIST = "API_ADS_INSURANCE_DETAILS_PKG.GET_APPS_LIST";
        #endregion

        #region  PVDemographicInfo
        public static readonly string GET_STU_DEMOGRPAHIC_INFO = "API_ADS_PV_CHART_REVIEW_PKG.GET_STU_DEMOGRPAHIC_INFO";
        #endregion  

        #region PVAddMedicalDocument
        public static readonly string GET_ADD_DOC_ATT_TYPE = "API_ADD_MED_DOC_PKG.GET_ADD_DOC_ATT_TYPE";
        public static readonly string GET_VIR_FILE_DETAILS = "API_ADD_MED_DOC_PKG.GET_VIR_FILE_DETAILS";
        public static readonly string GET_ADD_DOC_CONTEXT = "API_ADD_MED_DOC_PKG.GET_ADD_DOC_CONTEXT";
        #endregion

        #region  Query Appointments
        public static readonly string GET_QRY_APPT_HEALTH_CENTER = "API_QUERY_APPOINTMENTS_PKG.GET_QRY_APPT_HEALTH_CENTER";
        public static readonly string GET_APPT_TYPES = "API_QUERY_APPOINTMENTS_PKG.GET_APPT_TYPES";
        public static readonly string GET_APPT_REASONS = "API_QUERY_APPOINTMENTS_PKG.GET_APPT_REASONS";
        public static readonly string GET_QUERY_APPT_PROV = "API_QUERY_APPOINTMENTS_PKG.GET_QUERY_APPT_PROV";
        public static readonly string GET_SCHOOL_OF_STUDY = "API_QUERY_APPOINTMENTS_PKG.GET_SCHOOL_OF_STUDY";
        public static readonly string GET_QUERY_APPOINTMENTS = "API_QUERY_APPOINTMENTS_PKG.GET_QUERY_APPOINTMENTS";
        #endregion

        #region  Portal Audit Log
        public static readonly string GET_PORTAL_AUDIT_LOGS = "API_ADS_PORTAL_AUDIT_LOG_PKG.GET_PORTAL_AUDIT_LOG";
        #endregion

        #region Immunization
        public static readonly string GET_STU_IMMU_INFO = "API_ADS_IMMU_PKG.GET_STU_IMMU_INFO";
        public static readonly string GET_STU_IMMU_DOCS = "API_ADS_IMMU_PKG.GET_STU_IMMU_DOCS";
        public static readonly string GET_STU_IMMU_DTLS = "API_ADS_IMMU_PKG.GET_STU_IMMU_DTLS";
        public static readonly string GET_STU_IMMU_TB_QUES = "API_ADS_IMMU_PKG.GET_STU_IMMU_TB_QUES";
        public static readonly string GET_IMMU_COMP_NOTES = "API_ADS_IMMU_PKG.GET_IMMU_COMP_NOTES";
        #endregion

        #region ADS Setup LookUp Lists

        //ADSSetup LookupLists Athletic Trainer Partia View
        public static readonly string GET_ATHLETIC_TRAINERS = "API_ADS_SETUP_ATH_TRAINER_PKG.GET_ATHLETIC_TRAINERS";
        public static readonly string GET_TRAINER_TYPES = "API_ADS_SETUP_ATH_TRAINER_PKG.GET_TRAINER_TYPES";
        public static readonly string MNG_ATHLETIC_TRAINERS = "API_ADS_SETUP_ATH_TRAINER_PKG.MNG_ATHLETIC_TRAINERS";

        //ADSSetup LookupLists Sports Partial View
        public static readonly string GET_TRAINER_SEL_SPORTS = "API_ADS_SET_LOOK_SPORT_PKG.GET_TRAINER_SEL_SPORTS";
        public static readonly string MANAGE_GROUP_SPORTS = "API_ADS_SET_LOOK_SPORT_PKG.MANAGE_GROUP_SPORTS";
        public static readonly string GET_CHECK_GROUP_SPORTS = "API_ADS_SET_LOOK_SPORT_PKG.GET_CHECK_GROUP_SPORTS";

        // ADSSetup LookupLists Medical Provider Partia View
        public static readonly string GET_MEDICAL_PROVIDER = "API_ADS_SETUP_MEDICAL_PROV_PKG.GET_MEDICAL_PROVIDER";
        public static readonly string MNG_ADD_DOCTORS = "API_ADS_SETUP_MEDICAL_PROV_PKG.MNG_ADD_DOCTORS";

        //ADSSetup LookupLists Sports Locations Partial View
        public static readonly string GET_SPORTS_LOCATIONS = "API_ADS_SPORTS_LOC_PKG.GET_SPORTS_LOCATIONS";
        public static readonly string MNG_SPORTS_LOCATIONS = "API_ADS_SPORTS_LOC_PKG.MNG_SPORTS_LOCATIONS";

        //ADSSetup LookupLists Training Room Partial View
        public static readonly string GET_TRAINING_ROOM = "API_ADS_SETUP_TRAIN_ROOM_PKG.GET_TRAINING_ROOM";
        public static readonly string GET_TRAINING_ROOM_TEAM_SPORTS = "API_ADS_SETUP_TRAIN_ROOM_PKG.GET_TRAINING_ROOM_TEAM_SPORTS";
        public static readonly string MNG_ADS_TRAINING_ROOMS = "API_ADS_SETUP_TRAIN_ROOM_PKG.MNG_ADS_TRAINING_ROOMS";
        public static readonly string MNG_ADS_TRAINING_TEAMS = "API_ADS_SETUP_TRAIN_ROOM_PKG.MNG_ADS_TRAINING_TEAMS";
        public static readonly string GET_TRAIN_TEAM_SPORT = "API_ADS_SETUP_TRAIN_ROOM_PKG.GET_TRAIN_TEAM_SPORT";

        //ADSSetup LookupLists Student Training Category Partial View
        public static readonly string GET_STU_TRAIN_CATEGORY = "API_ADS_STU_TRAIN_CAT_PKG.GET_STU_TRAIN_CATEGORY";
        public static readonly string MNG_STU_TRAIN_CATEGORY = "API_ADS_STU_TRAIN_CAT_PKG.MNG_STU_TRAIN_CATEGORY";

        //ADSSetup LookupLists Student Event Type Partial View
        public static readonly string GET_STU_EVT_TYPES = "API_ADS_STU_EVT_TYPES_PKG.GET_STU_EVT_TYPES";
        public static readonly string MNG_STU_EVT_TYPES = "API_ADS_STU_EVT_TYPES_PKG.MNG_STU_EVT_TYPES";

        //ADSSetup LookupLists Protective Gear Partial View
        public static readonly string GET_PROTECTIVE_GEARS = "API_ADS_PRO_GEARS_PKG.GET_PROTECTIVE_GEARS";
        public static readonly string MNG_PROTECTIVE_GEARS = "API_ADS_PRO_GEARS_PKG.MNG_PROTECTIVE_GEARS";

        //ADSSetup LookupLists Referral Info Partial View
        public static readonly string GET_REFERRAL_INFO = "API_ADS_REFERRAL_INFO_PKG.GET_REFERRAL_INFO";
        public static readonly string MNG_REFERRAL_INFO = "API_ADS_REFERRAL_INFO_PKG.MNG_REFERRAL_INFO";

        //ADSSetup LookupLists Body Area Partial View
        public static readonly string GET_ADS_BODY_AREA = "API_ADS_BODY_AREA_PKG.GET_ADS_BODY_AREA";
        public static readonly string MNG_ADS_BOADY_AREAS = "API_ADS_BODY_AREA_PKG.MNG_ADS_BOADY_AREAS";
        public static readonly string GET_CHECK_BODY_AREAS = "API_ADS_BODY_AREA_PKG.GET_CHECK_BODY_AREAS";

        //ADSSetup LookupLists Play Status Partial View
        public static readonly string GET_PLAY_TYPES = "API_ADS_PLAY_TYPES_PKG.GET_PLAY_TYPES";
        public static readonly string MNG_PLAY_TYPES = "API_ADS_PLAY_TYPES_PKG.MNG_PLAY_TYPES";

        //ADSSetup LookupLists Play Status Partial View
        public static readonly string GET_ADS_PLAY_STATUS = "API_ADS_PLAY_STATUS_PKG.GET_ADS_PLAY_STATUS";
        public static readonly string MNG_PLAY_STATUS = "API_ADS_PLAY_STATUS_PKG.MNG_PLAY_STATUS";
        public static readonly string UPD_SORT_PLAY_STATUS = "API_ADS_PLAY_STATUS_PKG.UPD_SORT_PLAY_STATUS";

        //ADSSetup LookupLists Treatment Partial View
        public static readonly string GET_ADS_SET_UP_TREATMENT = "API_ADS_SETUP_TREATMENT_PKG.GET_ADS_SET_UP_TREATMENT";
        public static readonly string MNG_ADS_SETUP_TREATMENTS = "API_ADS_SETUP_TREATMENT_PKG.MNG_ADS_SETUP_TREATMENTS";

        //ADSSetup LookupLists Treatment Group Partial View
        public static readonly string GET_ADS_TREATMENT_GROUPS = "API_ADS_SETUP_TRMT_GROUPS_PKG.GET_ADS_TREATMENT_GROUPS";
        public static readonly string MNG_ADS_TRMT_GROUPS = "API_ADS_SETUP_TRMT_GROUPS_PKG.MNG_ADS_TRMT_GROUPS";
        public static readonly string GET_ADS_TRMT_GROUPS_DTLS = "API_ADS_SETUP_TRMT_GROUPS_PKG.GET_ADS_TRMT_GROUPS_DTLS";
        public static readonly string MNG_ADS_TRMT_GROUPS_DTLS = "API_ADS_SETUP_TRMT_GROUPS_PKG.MNG_ADS_TRMT_GROUPS_DTLS";
        public static readonly string UPD_SORT_TRMT_GROUPS_DTLS = "API_ADS_SETUP_TRMT_GROUPS_PKG.UPD_SORT_TRMT_GROUPS_DTLS";
        public static readonly string GET_ADS_TRMT_DTLS = "API_ADS_SETUP_TRMT_GROUPS_PKG.GET_ADS_TRMT_DTLS";

        //ADSSetup LookupLists Attachment Type Partial View
        public static readonly string GET_ADS_ATTACHMENT_TYPES = "API_ADS_ATTACH_TYPES_PKG.GET_ADS_ATTACHMENT_TYPES";
        public static readonly string MNG_ADS_ATTACHMENT_TYPES = "API_ADS_ATTACH_TYPES_PKG.MNG_ADS_ATTACHMENT_TYPES";

        //ADSSetup LookupLists Notes Type Partial View
        public static readonly string GET_ADS_NOTES_TYPE = "API_ADS_NOTES_TYPE_PKG.GET_ADS_NOTES_TYPE";
        public static readonly string MNG_ADS_NOTES_TYPE = "API_ADS_NOTES_TYPE_PKG.MNG_ADS_NOTES_TYPE";

        //ADSSetup LookupLists Self Treatment List Partial View
        public static readonly string GET_ADS_SELF_TRMT_LIST = "API_SELF_TRMT_LIST_PKG.GET_ADS_SELF_TRMT_LIST";
        public static readonly string MNG_ADS_SELF_TRMT_LIST = "API_SELF_TRMT_LIST_PKG.MNG_ADS_SELF_TRMT_LIST";
        public static readonly string UPD_SORT_SELF_TRMT_LIST = "API_SELF_TRMT_LIST_PKG.UPD_SORT_SELF_TRMT_LIST";
        public static readonly string GET_ADS_SELF_TRMT = "API_SELF_TRMT_LIST_PKG.GET_ADS_SELF_TRMT";

        //ADSSetup LookupLists Alert Types Partial View
        public static readonly string GET_ADS_ALERT_TYPES = "API_ADS_ALERT_TYPES_PKG.GET_ADS_ALERT_TYPES";
        public static readonly string MNG_ADS_ALERT_TYPES = "API_ADS_ALERT_TYPES_PKG.MNG_ADS_ALERT_TYPES";
        public static readonly string UPD_SORT_ALERT_TYPES = "API_ADS_ALERT_TYPES_PKG.UPD_SORT_ALERT_TYPES";

        //ADSSetup LookupLists Surgery List Partial View -- kksri added on 05-10-2025
        public static readonly string GET_PV_SURGERY_LIST = "API_ADS_SURGERY_LIST_PKG.GET_ADS_INJURY_LIST";
        public static readonly string MNG_PV_SURGERY_LIST = "API_ADS_SURGERY_LIST_PKG.MNG_ADS_INJURY_LIST";

        //ADSSetup LookupLists School of Study Partial View -- kksri added on 05-10-2025
        public static readonly string GET_PV_SCHOOL_OF_STUDY = "API_ADS_SCHOOL_OF_STUDY_PKG.GET_ADS_SCHOOL_OF_STUDY";
        public static readonly string MNG_PV_SCHOOL_OF_STUDY = "API_ADS_SCHOOL_OF_STUDY_PKG.MNG_ADS_SCHOOL_OF_STUDY";

        //ADSSetup LookupLists On Campus Housing Partial View -- kksri added on 05-10-2025
        public static readonly string GET_PV_ON_CAMPUS_HOUSING = "API_ADS_ON_CAMPUS_HOUSING_PKG.GET_ADS_ON_CAMPUS_HOUSING";
        public static readonly string MNG_PV_ON_CAMPUS_HOUSING = "API_ADS_ON_CAMPUS_HOUSING_PKG.MNG_ADS_ON_CAMPUS_HOUSING";

        //ADSSetup LookupLists Immunization Waivers Partial View -- kksri added on 05-10-2025
        public static readonly string GET_PV_IMMUNE_WAIVER = "API_ADS_GRP_IMMUN_WAIVERS_PKG.GET_ADS_GRP_IMMUN_WAIVERS";
        public static readonly string MNG_PV_IMMUNE_WAIVER = "API_ADS_GRP_IMMUN_WAIVERS_PKG.MNG_ADS_GRP_IMMUN_WAIVERS";

        //ADSSetup LookupLists Surgery Types Partial View -- kksri added on 05-10-2025
        public static readonly string GET_PV_SURGERY_TYPE = "API_ADS_SURGERY_TYPE_PKG.GET_ADS_SURGERY_TYPE";
        public static readonly string MNG_PV_SURGERY_TYPE = "API_ADS_SURGERY_TYPE_PKG.MNG_ADS_SURGERY_TYPE";

        #endregion

        #region Camp Registration
        public static readonly string GET_CAMP_REG_SPORTS = "API_CAMP_REGISTRATION_PKG.GET_CAMP_REG_SPORTS";
        public static readonly string GET_CAMP_SCH_STATE = "API_CAMP_REGISTRATION_PKG.GET_CAMP_SCH_STATE";
        public static readonly string GET_CAMP_CHID_REG = "API_CAMP_REGISTRATION_PKG.GET_CAMP_CHID_REG";
        public static readonly string GET_CAMP_SPORT_POSITION = "API_CAMP_REGISTRATION_PKG.GET_CAMP_SPORT_POSITION";
        public static readonly string MANAGE_CAMP_PAR_STU_INF = "API_CAMP_REGISTRATION_PKG.MANAGE_CAMP_PAR_STU_INF";
        public static readonly string MANAGE_CAMP_STU_INFO = "API_CAMP_REGISTRATION_PKG.MANAGE_CAMP_STU_INFO";
        public static readonly string MANAGE_CAMP_STU_IMAGE = "API_CAMP_REGISTRATION_PKG.MANAGE_CAMP_STU_IMAGE";
        public static readonly string GET_CAMP_REG_FORMS = "API_CAMP_REGISTRATION_PKG.GET_CAMP_REG_FORMS";
        public static readonly string GET_CAMP_REG_PG_LOAD = "API_CAMP_REGISTRATION_PKG.GET_CAMP_REG_PG_LOAD";
        public static readonly string GET_CAMP_REG_STU_IMAGE = "API_CAMP_REGISTRATION_PKG.GET_CAMP_REG_STU_IMAGE";
        public static readonly string GET_STU_CAMP_DETAILS = "API_CAMP_REGISTRATION_PKG.GET_STU_CAMP_DETAILS";
        public static readonly string GET_STU_CAMP_INFO = "API_CAMP_REGISTRATION_PKG.GET_STU_CAMP_INFO";
        public static readonly string MANAGE_CAMP_PRTCPT_REG = "API_CAMP_REGISTRATION_PKG.MANAGE_CAMP_PRTCPT_REG";
        public static readonly string GET_CAMP_LOAD_DETAILS = "API_CAMP_REGISTRATION_PKG.GET_CAMP_LOAD_DETAILS";
        public static readonly string GET_CAMP_STU_NAME_CLK = "API_CAMP_REGISTRATION_PKG.GET_CAMP_STU_NAME_CLK";
        public static readonly string MANAGE_CAMP_FORM_ANSWERS = "API_CAMP_REGISTRATION_PKG.MANAGE_CAMP_FORM_ANSWERS";
        #endregion

        #region AddendumDetails
        public static readonly string GET_COUNSEL_CENTER        = "API_ADDENDUM_DTLS_PKG.GET_COUNSEL_CENTER";
        public static readonly string GET_COUNSEL_QUEUE         = "API_ADDENDUM_DTLS_PKG.GET_COUNSEL_QUEUE";
        public static readonly string GET_ADDENDUM              = "API_ADDENDUM_DTLS_PKG.GET_ADDENDUM";
        public static readonly string GET_ADDENDUM_STU_DTLS     = "API_ADDENDUM_DTLS_PKG.GET_ADDENDUM_STU_DTLS";
        public static readonly string GET_ADDENDUM_RESOURCE     = "API_ADDENDUM_DTLS_PKG.GET_ADDENDUM_RESOURCE";
        public static readonly string MNG_COUN_VIS_ADDEND       = "API_ADDENDUM_DTLS_PKG.MNG_COUN_VIS_ADDEND";
        public static readonly string GET_ADDENDUM_DTLS_REPORT  = "API_ADDENDUM_DTLS_PKG.GET_ADDENDUM_DTLS_REPORT";
        public static readonly string GET_ADDENDUM_VISIT        = "API_ADDENDUM_DTLS_PKG.GET_ADDENDUM_VISIT";
        public static readonly string GET_RESOURCE_NAME         = "API_ADDENDUM_DTLS_PKG.GET_RESOURCE_NAME";
        public static readonly string GET_CM_APPOINMENT_DTLS    = "API_ADDENDUM_DTLS_PKG.GET_CM_APPOINMENT_DTLS";
        public static readonly string GET_ADDEND_ALL_PART       = "API_ADDENDUM_DTLS_PKG.GET_ADDEND_ALL_PART";
        public static readonly string GET_ADDENDUM_DTLS = "API_ADDENDUM_DTLS_PKG.GET_ADDENDUM_DTLS";
        #endregion

        #region Address Changes
        public static readonly string GET_STU_DETAILS_INFO = "API_ADS_ADDRESS_CHNAGE_PKG.GET_STU_DETAILS_INFO";
        public static readonly string GET_STU_CURRENT_ADDRESS = "API_ADS_ADDRESS_CHNAGE_PKG.GET_STU_CURRENT_ADDRESS";
        public static readonly string UPDATE_STU_ADDR_INFO = "API_ADS_ADDRESS_CHNAGE_PKG.UPDATE_STU_ADDR_INFO";
        #endregion

        #region EstablishedDates
        public static readonly string GET_ESTABLISH_PM_RES_ID = "API_ADS_ESTABLISH_DATE_PKG.GET_ESTABLISH_PM_RES_ID";
        public static readonly string GET_ESTABLISH_HEALTH_CENTER = "API_ADS_ESTABLISH_DATE_PKG.GET_ESTABLISH_HEALTH_CENTER";
        public static readonly string GET_ESTABLISHED_DATE = "API_ADS_ESTABLISH_DATE_PKG.GET_ESTABLISHED_DATE";
        public static readonly string INS_ESTABLISHED_DATE = "API_ADS_ESTABLISH_DATE_PKG.INS_ESTABLISHED_DATE";
        #endregion

        #region AdsChart
        public static readonly string GET_PRINT_CHART_BYTREATMENTS = "API_ADS_CHART_PKG.GET_PRINT_CHART_BYTREATMENTS";
        public static readonly string GET_GRP_REV_DEF_UNIT = "API_ADS_CHART_PKG.GET_GRP_REV_DEF_UNIT";
        public static readonly string GET_TRMT_INJURY_DETAILS = "API_ADS_CHART_PKG.GET_TRMT_INJURY_DETAILS";
        #endregion AdsChart

        #region  Ads Report
        public static readonly string GET_PAGE_LOAD_QUERY = "API_ADS_REPORT_PKG.GET_PAGE_LOAD_QUERY";
        public static readonly string GET_RISK_EXPOSURES = "API_ADS_REPORT_PKG.GET_RISK_EXPOSURES";
        public static readonly string GET_ANALYSIS_REPORT = "API_ADS_REPORT_PKG.GET_ANALYSIS_REPORT";
        public static readonly string GET_GRP_RISK_EXPOSURES = "API_ADS_REPORT_PKG.GET_GRP_RISK_EXPOSURES";
        public static readonly string GET_REPORT_DESC = "API_ADS_REPORT_PKG.GET_REPORT_DESC";
        public static readonly string GET_REPORT_AREA = "API_ADS_REPORT_PKG.GET_REPORT_AREA";
        public static readonly string MNG_RISK_EXPOSURES = "API_ADS_REPORT_PKG.MNG_RISK_EXPOSURES";
        public static readonly string ADS_REPORT_GENERATE = "API_ADS_REPORT_PKG.ADS_REPORT_GENERATE";
        public static readonly string UPD_REPORT_STATUS = "API_ADS_REPORT_PKG.UPD_REPORT_STATUS";
        public static readonly string MNG_ADS_REPORT = "API_ADS_REPORT_PKG.MNG_ADS_REPORT";
        #endregion

        #region  Delete Schedules
        public static readonly string GET_CENTER_RESOURCES = "API_DELETE_SCHEDULES_PKG.GET_CENTER_RESOURCES";
        public static readonly string GET_DELETE_SCHEDULES = "API_DELETE_SCHEDULES_PKG.GET_DELETE_SCHEDULES";
        public static readonly string DELETE_SCHEDULES = "API_DELETE_SCHEDULES_PKG.DELETE_SCHEDULES";
        #endregion

        #region View Student Vitals
        public static readonly string GET_STU_VITALS_UOM = "API_ADS_VIEW_STU_VITALS_PKG.GET_STU_VITALS_UOM";
        public static readonly string GET_GRP_DEFAULT_UNIT = "API_ADS_VIEW_STU_VITALS_PKG.GET_GRP_DEFAULT_UNIT";
        public static readonly string GET_VITALS = "API_ADS_VIEW_STU_VITALS_PKG.GET_VITALS";
        public static readonly string GET_STU_WEIGHT_HEIGHT_HSITORY = "API_ADS_VIEW_STU_VITALS_PKG.GET_STU_WEIGHT_HEIGHT_HSITORY";
        public static readonly string GET_STU_GRAPH_INFO = "API_ADS_VIEW_STU_VITALS_PKG.GET_STU_GRAPH_INFO";
        #endregion

        #region QueryReferrals
        public static readonly string GET_QUERY_REF_HEALTH_CENTERS = "API_ADS_QUERY_REFERRALS_PKG.GET_HEALTH_CENTERS";
        public static readonly string GET_QUERY_REF_PROVIDERS = "API_ADS_QUERY_REFERRALS_PKG.GET_PROVIDERS";
        public static readonly string GET_EMR_REFERRAL_TO_INFO = "API_ADS_QUERY_REFERRALS_PKG.GET_EMR_REFERRAL_TO_INFO";
        public static readonly string GET_QUERY_REFERRAL_INFO = "API_ADS_QUERY_REFERRALS_PKG.GET_QUERY_REFERRAL_INFO";
        public static readonly string GET_REFERRAL_ATT_INFO = "API_ADS_QUERY_REFERRALS_PKG.GET_REFERRAL_ATT_INFO";
        #endregion

        #region Menu
        public static readonly string GET_MENU = "API_MENU.GET_MENU";
        public static readonly string GET_ADS_MENU = "API_ADS_MENU_PKG.GET_ADS_MENU";
        #endregion

        #region Medication History
        public static readonly string GET_STU_MED_HISTORY = "API_ADS_PV_MED_HISTORY_PKG.GET_STU_MED_HISTORY";
        #endregion

        #region View Student Lab
        public static readonly string GET_STU_LAB_RESULTS = "API_ADS_PV_VIEW_STU_LABS_PKG.GET_STU_LAB_RESULTS";
        public static readonly string GET_STU_LAB_TESTS = "API_ADS_PV_VIEW_STU_LABS_PKG.GET_STU_LAB_TESTS";
        #endregion

        #region PMResourceHistory
        public static readonly string GET_RESOURCE_HISTORY = "API_ADS_RES_HIS_PKG.GET_RESOURCE_HISTORY";
        #endregion

        #region Templates
        public static readonly string GET_TEMPLATES = "API_ADS_TEMPLATE_PKG.GET_TEMPLATES";
        public static readonly string GET_TEMPLATE_DTLS = "API_ADS_TEMPLATE_PKG.GET_TEMPLATE_DTLS";
        public static readonly string MNG_GRP_EMR_TEMPLATE = "API_ADS_TEMPLATE_PKG.MNG_GRP_EMR_TEMPLATE";
        public static readonly string MNG_GRP_EMR_TMP_LINE = "API_ADS_TEMPLATE_PKG.MNG_GRP_EMR_TMP_LINE";
        public static readonly string GET_COPY_FROM_PROVIDER = "API_ADS_TEMPLATE_PKG.GET_COPY_FROM_PROVIDER";
        public static readonly string GET_IMPORT_TEMPLATES = "API_ADS_TEMPLATE_PKG.GET_IMPORT_TEMPLATES";
        public static readonly string GET_COPY_TO_PROVIDER = "API_ADS_TEMPLATE_PKG.GET_COPY_TO_PROVIDER";
        public static readonly string GET_PROVIDER_TEMPLATE = "API_ADS_TEMPLATE_PKG.GET_PROVIDER_TEMPLATE";
        public static readonly string GET_PROV_TEMP_DTLS = "API_ADS_TEMPLATE_PKG.GET_PROV_TEMP_DTLS";
        public static readonly string GET_PM_CENTER_PROC_CODES = "API_ADS_TEMPLATE_PKG.GET_PM_CENTER_PROC_CODES";
        public static readonly string GET_PM_CENTER_DX_CODES = "API_ADS_TEMPLATE_PKG.GET_PM_CENTER_DX_CODES";
        public static readonly string GET_MODIFIER = "API_ADS_TEMPLATE_PKG.GET_MODIFIER";
        public static readonly string UPD_SORT_GRP_EMR_TEMP = "API_ADS_TEMPLATE_PKG.UPD_SORT_GRP_EMR_TEMP";
        public static readonly string UPD_SORT_GRP_TEMP_LINES = "API_ADS_TEMPLATE_PKG.UPD_SORT_GRP_TEMP_LINES";
        public static readonly string COPY_TEMPLATE_TO_RES = "API_ADS_TEMPLATE_PKG.COPY_TEMPLATE_TO_RES";
        public static readonly string IMP_GROUP_EMR_TEMPLATE = "API_ADS_TEMPLATE_PKG.IMP_GROUP_EMR_TEMPLATE";
        public static readonly string GET_EMR_TEMP_LINE_DTLS = "API_ADS_TEMPLATE_PKG.GET_EMR_TEMP_LINE_DTLS";
        #endregion

        #region  PMManageToDOList
        public static readonly string GET_PM_HEALTH_CENTERS = "API_PM_MANAGE_TO_DO_LIST_PKG.GET_PM_HEALTH_CENTERS";
        public static readonly string GET_STUDENT_DETAILS = "API_PM_MANAGE_TO_DO_LIST_PKG.GET_STUDENT_DETAILS";
        public static readonly string GET_PORT_USERNAME = "API_PM_MANAGE_TO_DO_LIST_PKG.GET_PORT_USERNAME";
        public static readonly string GET_EMR_PORTAL_USER = "API_PM_MANAGE_TO_DO_LIST_PKG.GET_EMR_PORTAL_USER";
        public static readonly string GET_TO_DO_HISTORY = "API_PM_MANAGE_TO_DO_LIST_PKG.GET_TO_DO_HISTORY";
        public static readonly string GET_TO_DO_RECORDS = "API_PM_MANAGE_TO_DO_LIST_PKG.GET_TO_DO_RECORDS";
        public static readonly string MNG_TO_DO_HDRS = "API_PM_MANAGE_TO_DO_LIST_PKG.MNG_TO_DO_HDRS";
        #endregion

        #region  PMGroupLabTemplates
        public static readonly string GET_LAB_TEMPLATES = "API_ADS_GRP_LAB_TEMPLATES_PKG.GET_LAB_TEMPLATES";
        public static readonly string GET_PHRASES = "API_ADS_GRP_LAB_TEMPLATES_PKG.GET_PHRASES";
        public static readonly string GET_TEMP_DIAGNOSIS = "API_ADS_GRP_LAB_TEMPLATES_PKG.GET_TEMP_DIAGNOSIS";
        public static readonly string GET_DIAGNOS = "API_ADS_GRP_LAB_TEMPLATES_PKG.GET_DIAGNOS";
        #endregion

        #region Chart Established Date
        public static readonly string GET_CHART_ESTABLISHED_DATES = "API_ADS_PV_QUICK_REVIEW_PKG.GET_CHART_ESTABLISHED_DATES";
        #endregion

        #region Quick Review
        public static readonly string CAN_SHOW_ESTABLISH_DATE = "API_ADS_PV_QUICK_REVIEW_PKG.CAN_SHOW_ESTABLISH_DATE";
        public static readonly string GET_STU_QUICK_REVIEW = "API_ADS_PV_QUICK_REVIEW_PKG.GET_STU_QUICK_REVIEW";
        public static readonly string GET_STU_INJ_DETAILS = "API_ADS_PV_QUICK_REVIEW_PKG.GET_STU_INJ_DETAILS";
        #endregion

        #region Setup Medications
        public static readonly string GET_FREQ_DETAILS = "API_SETUP_MEDICATIONS_PKG.GET_FREQ_DETAILS";
        public static readonly string GET_MEDICATION_SCHEDULES = "API_SETUP_MEDICATIONS_PKG.GET_MEDICATION_SCHEDULES";
        public static readonly string GET_MEDICATIONS = "API_SETUP_MEDICATIONS_PKG.GET_MEDICATIONS";
        public static readonly string GET_MED_FREQ_DETAILS = "API_SETUP_MEDICATIONS_PKG.GET_MED_FREQ_DETAILS";
        public static readonly string MANAGE_FREQUENCIES = "API_SETUP_MEDICATIONS_PKG.MANAGE_FREQUENCIES";
        public static readonly string MANAGE_MEDICATIONS = "API_SETUP_MEDICATIONS_PKG.MANAGE_MEDICATIONS";
        public static readonly string MANAGE_MED_SCHEDULES = "API_SETUP_MEDICATIONS_PKG.MANAGE_MED_SCHEDULES";
        public static readonly string MANAGE_MED_FREQUENCIES = "API_SETUP_MEDICATIONS_PKG.MANAGE_MED_FREQUENCIES";
        public static readonly string GET_FREQ_MED_DETAILS = "API_SETUP_MEDICATIONS_PKG.GET_FREQ_MED_DETAILS";
        #endregion

        #region EmrForms
        public static readonly string GET_EMR_FORMS = "API_PV_EMR_FORMS_PKG.GET_EMR_FORMS";
        public static readonly string GET_EMR_CHART_FORMS_COUNT = "API_PV_EMR_FORMS_PKG.GET_EMR_CHART_FORMS_COUNT";
        public static readonly string GET_EMR_CHART_FORMS = "API_PV_EMR_FORMS_PKG.GET_EMR_CHART_FORMS";
        public static readonly string GET_POTENTIAL_COUNSEL_ANSWERS = "API_PV_EMR_FORMS_PKG.GET_POTENTIAL_COUNSEL_ANSWERS";

        #endregion

        #region AdministerMedications    
        public static readonly string GET_SCHEDULE_LIST = "API_PM_ADMIN_MEDICATIONS_PKG.GET_SCHEDULE_LIST";
        public static readonly string GET_QUICK_MEDICATION = "API_PM_ADMIN_MEDICATIONS_PKG.GET_QUICK_MEDICATION";
        public static readonly string GET_SCHEDULE_NOTES = "API_PM_ADMIN_MEDICATIONS_PKG.GET_SCHEDULE_NOTES";
        public static readonly string GET_STU_MEDICATION_ORDERS = "API_PM_ADMIN_MEDICATIONS_PKG.GET_STU_MEDICATION_ORDERS";
        public static readonly string GET_MED_SCHEDULE_LIST = "API_PM_ADMIN_MEDICATIONS_PKG.GET_MED_SCHEDULE_LIST";
        public static readonly string MNG_MEDICATION_TXNS = "API_PM_ADMIN_MEDICATIONS_PKG.MNG_MEDICATION_TXNS";
        #endregion

        #region Partial View Camp Custom Forms    
        public static readonly string GET_CAMP_FORM = "API_CAMP_CUSTOM_FORMS_PKG.GET_CAMP_FORM";
        public static readonly string GET_STU_CAMP_FORMS = "API_CAMP_CUSTOM_FORMS_PKG.GET_STU_CAMP_FORMS";
        public static readonly string GET_CAMP_PART_FORMS = "API_CAMP_CUSTOM_FORMS_PKG.GET_CAMP_PART_FORMS";
        public static readonly string GET_CAMP_PART_DTLS = "API_CAMP_CUSTOM_FORMS_PKG.GET_CAMP_PART_DTLS";
        public static readonly string GET_CAMP_FORM_VAL_MSG = "API_CAMP_CUSTOM_FORMS_PKG.GET_CAMP_FORM_VAL_MSG";
        public static readonly string GET_CUST_POT_ANSWERS = "API_CAMP_CUSTOM_FORMS_PKG.GET_CUST_POT_ANSWERS";
        public static readonly string GET_CAMP_REVIEW_FORM = "API_CAMP_CUSTOM_FORMS_PKG.GET_CAMP_REVIEW_FORM";
        #endregion

        #region Add PM/COUNSEL STUDENT       
        public static readonly string GET_STU_SCHOOL_OF_STUDY = "API_STUDENT_PKG.GET_STU_SCHOOL_OF_STUDY";
        public static readonly string GET_STU_ON_CAMPUS_HOUSING = "API_STUDENT_PKG.GET_STU_ON_CAMPUS_HOUSING";
        public static readonly string GET_STU_PREFERRED_PROVIDER = "API_STUDENT_PKG.GET_STU_PREFERRED_PROVIDER";
        public static readonly string PORTAL_PM_MNG_STUDENT = "API_STUDENT_PKG.PORTAL_PM_MNG_STUDENT";
        public static readonly string GET_PM_STUDENT_DATA = "API_STUDENT_PKG.GET_PM_STUDENT_DATA";
        public static readonly string GET_PM_STUDENT_CLASS = "API_STUDENT_PKG.GET_PM_STUDENT_CLASS";
        #endregion

        #region Add CMTaskList      
        public static readonly string GET_HEALTH_CENTER_DTLS = "API_ADS_TASK_LIST_PKG.GET_HEALTH_CENTER_DTLS";
        public static readonly string GET_COUNSELLING_QUEUE = "API_ADS_TASK_LIST_PKG.GET_COUNSELLING_QUEUE";
        public static readonly string MNG_ADS_COUN_VISITS = "API_ADS_TASK_LIST_PKG.MNG_ADS_COUN_VISITS";
        public static readonly string GET_RESOURCES_DTLS = "API_ADS_TASK_LIST_PKG.GET_RESOURCES_DTLS";

        #endregion

        #region CMClientFile       
        public static readonly string GET_STU_VISIT_EXSIT = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_STU_VISIT_EXSIT";
        public static readonly string GET_COUNSELING_QUEUE = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_COUNSELING_QUEUE";
        public static readonly string GET_COUNSEL_NOTES = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_COUNSEL_NOTES";
        public static readonly string GET_CM_SOAP_NOTES = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_CM_SOAP_NOTES";
        public static readonly string GET_CM_THERAPY = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_CM_THERAPY";
        public static readonly string GET_GOAL_THERAPY = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_GOAL_THERAPY";
        public static readonly string GET_COUNSEL_FORMS = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_COUNSEL_FORMS";
        //public static readonly string GET_POTENTIAL_COUNSEL_ANSWERS = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_POTENTIAL_COUNSEL_ANSWERS";
        public static readonly string GET_COUN_POT_ANS = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_COUN_POT_ANS";
        public static readonly string GET_CM_COUNSELING_FORMS = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_CM_COUNSELING_FORMS";
        public static readonly string GET_COUNSEL_DIAGNOSIS = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_COUNSEL_DIAGNOSIS";
        public static readonly string GET_CM_DIAGNOSIS_CF = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_CM_DIAGNOSIS_CF";
        public static readonly string GET_GROUP_DIAGNOSIS = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_GROUP_DIAGNOSIS";
        public static readonly string GET_STU_COUNSEL_REFERRAL = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_STU_COUNSEL_REFERRAL";
        public static readonly string GET_COUNSEL_REFERRAL = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_COUNSEL_REFERRAL";
        public static readonly string GET_CON_VISIT_ATTACHMENTS = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_CON_VISIT_ATTACHMENTS";
        public static readonly string GET_COUNSEL_DIAG = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_COUNSEL_DIAG";
        public static readonly string GET_ADDENDUM_HISTORY = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_ADDENDUM_HISTORY";
        public static readonly string GET_ADDENDUM_INFO = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_ADDENDUM_INFO";
        public static readonly string GET_LOAD_ADDENDUM_DETAILS = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_LOAD_ADDENDUM_DETAILS";
        public static readonly string GET_MEDICATION_HISTORY = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_MEDICATION_HISTORY";
        //public static readonly string GET_ACTIVE_MEDICATIONS = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_ACTIVE_MEDICATIONS";
        public static readonly string GET_GRP_ATT_TYPE = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_GRP_ATT_TYPE";
        public static readonly string GET_VIRTUAL_FILES = "API_COUNSEL_CM_CLIENT_FILE_PKG.GET_VIRTUAL_FILES";
        #endregion

        #region ProviderAppointment       
        public static readonly string GET_APPOINTMENTS = "API_APPOINTMENT_PKG.GET_APPOINTMENTS";
        public static readonly string GET_SCH_TIME_SLOT_PR = "API_APPOINTMENT_PKG.GET_SCH_TIME_SLOT_PR";
        public static readonly string GET_APPT_CENTER = "API_APPOINTMENT_PKG.GET_APPT_CENTER";
        public static readonly string GET_PROV_APPOINTMENT = "API_APPOINTMENT_PKG.GET_PROV_APPOINTMENT";
        public static readonly string GET_APPT_TYPE_COLOR_CODE = "API_APPOINTMENT_PKG.GET_APPT_TYPE_COLOR_CODE";
        #endregion

        #region PVAppointment 
        public static readonly string GET_APPOINTMENT_TYPES = "API_PV_APPOINTMENT_PKG.GET_APPOINTMENT_TYPES";
        public static readonly string GET_FORM_TYPES = "API_PV_APPOINTMENT_PKG.GET_FORM_TYPES";
        public static readonly string GET_LOCATION = "API_PV_APPOINTMENT_PKG.GET_LOCATION";
        public static readonly string GET_REASONS = "API_PV_APPOINTMENT_PKG.GET_REASONS";
        public static readonly string GET_APPT_HEALTH_CENTER = "API_PV_APPOINTMENT_PKG.GET_APPT_HEALTH_CENTER";
        public static readonly string GET_APPT_PROVIDER = "API_PV_APPOINTMENT_PKG.GET_APPT_PROVIDER";
        public static readonly string GET_PORT_USER_PROV_INFO = "API_PV_APPOINTMENT_PKG.GET_PORT_USER_PROV_INFO";
        #endregion

        #region ADS Event Calendar
        public static readonly string GET_STU_EVENT_DETAILS = "API_STU_EVENT_CAL_PKG.GET_STU_EVENT_DETAILS";
        public static readonly string GET_STU_EVENT_BIND_DATA = "API_STU_EVENT_CAL_PKG.GET_STU_EVENT_BIND_DATA";
        public static readonly string GET_STU_EVENT_DATA = "API_STU_EVENT_CAL_PKG.GET_STU_EVENT_DATA";
        public static readonly string GET_MY_EVENT_TYPES = "API_STU_EVENT_CAL_PKG.GET_EVENT_TYPES";
        #endregion
       
        #region Partial View ucSocialHistory
        public static readonly string GET_SOCIAL = "API_SOCIAL_HISTORY_PKG.GET_SOCIAL";
        public static readonly string GET_SOCIAL_LOAD_DATAS = "API_SOCIAL_HISTORY_PKG.GET_SOCIAL_LOAD_DATAS";
        public static readonly string GET_SOCIAL_VISIT_INFO = "API_SOCIAL_HISTORY_PKG.GET_SOCIAL_VISIT_INFO";
        public static readonly string GET_SOC_HIS_PAGE_PRE_RENDER = "API_SOCIAL_HISTORY_PKG.GET_SOC_HIS_PAGE_PRE_RENDER";
        public static readonly string MANAGE_SOCIAL_HISTORY = "API_SOCIAL_HISTORY_PKG.MANAGE_SOCIAL_HISTORY";
        #endregion
        #region Partial View ucSexualHistory
        public static readonly string GET_SEXUAL = "API_SEXUAL_HISTORY_PKG.GET_SEXUAL";
        public static readonly string GET_SEXUAL_LOAD_DATAS = "API_SEXUAL_HISTORY_PKG.GET_SEXUAL_LOAD_DATAS";
        public static readonly string GET_SEXUAL_VISIT_INFO = "API_SEXUAL_HISTORY_PKG.GET_SEXUAL_VISIT_INFO";
        public static readonly string GET_SEX_HIS_PAGE_PRE_RENDER = "API_SEXUAL_HISTORY_PKG.GET_SEX_HIS_PAGE_PRE_RENDER";
        public static readonly string MANAGE_SEXUAL_HISTORY = "API_SEXUAL_HISTORY_PKG.MANAGE_SEXUAL_HISTORY";
        #endregion

        #region   IMMUNIZATION RULES
        public static readonly string GET_IMMUNIZATION = "API_ADS_IMMUNIZATION_RULES_PKG.GET_IMMUNIZATION";
        public static readonly string GET_DETAILS_FOR_IMMU = "API_ADS_IMMUNIZATION_RULES_PKG.GET_DETAILS_FOR_IMMU";
        public static readonly string GET_CLS_SCH_HOUSE = "API_ADS_IMMUNIZATION_RULES_PKG.GET_CLS_SCH_HOUSE";
        public static readonly string MANAGE_IMMUNIZATIONS = "API_ADS_IMMUNIZATION_RULES_PKG.MANAGE_IMMUNIZATIONS";
        public static readonly string GET_EQUIVALENT = "API_ADS_IMMUNIZATION_RULES_PKG.GET_EQUIVALENT";
        public static readonly string MANAGE_IMM_EVALENTS = "API_ADS_IMMUNIZATION_RULES_PKG.MANAGE_IMM_EVALENTS";
        #endregion

        #region Health History - Student
        public static readonly string FN_COUNT_PERSONAL_HISTORY = "API_STU_HEALTH_HISTORY_PKG.FN_COUNT_PERSONAL_HISTORY";
        public static readonly string MNG_STUDENT_HISTORY = "API_STU_HEALTH_HISTORY_PKG.MNG_STUDENT_HISTORY";
        #endregion
        #region Surgical History
        public static readonly string GET_STU_SURGICAL_HISTORY = "API_SURGICAL_HISTORY_PKG.GET_STU_SURGICAL_HISTORY";
        public static readonly string GET_SURGERY_LIST = "API_SURGICAL_HISTORY_PKG.GET_SURGERY_LIST";
        public static readonly string GET_SURGICAL_TYPE = "API_SURGICAL_HISTORY_PKG.GET_SURGICAL_TYPE";
        public static readonly string MANAGE_SURGICAL_HISTORY = "API_SURGICAL_HISTORY_PKG.MANAGE_SURGICAL_HISTORY";
        #endregion

        #region  GetSearchAvailability
        public static readonly string GET_SEARCH_AVAIL = "API_ADS_SEARCH_AVL_PKG.GET_SEARCH_AVAIL";
        public static readonly string GET_SEARCH_AVA_APPT_PROV = "API_ADS_SEARCH_AVL_PKG.GET_SEARCH_AVA_APPT_PROV";
        public static readonly string GET_SEARCH_AVA_APPT_TYPES = "API_ADS_SEARCH_AVL_PKG.GET_SEARCH_AVA_APPT_TYPES";
        public static readonly string GET_SEARCH_AVA_HC = "API_ADS_SEARCH_AVL_PKG.GET_SEARCH_AVA_HC";
        #endregion

        #region  AddEMRDocumentsNotes
        public static readonly string GET_VISIT = "API_ADS_ADD_DOC_NOTE_PKG.GET_VISIT";
        public static readonly string GET_DOCUMENT = "API_ADS_ADD_DOC_NOTE_PKG.GET_DOCUMENT";
        public static readonly string GET_DOCUMENT_DTLS = "API_ADS_ADD_DOC_NOTE_PKG.GET_DOCUMENT_DTLS";
        public static readonly string GET_POST_VISIT_NOTES = "API_ADS_ADD_DOC_NOTE_PKG.GET_POST_VISIT_NOTES";
        public static readonly string GET_EMR_AUDIT_TRAIL = "API_ADS_ADD_DOC_NOTE_PKG.GET_EMR_AUDIT_TRAIL";
        public static readonly string GET_GROUP_ATT_TYPE = "API_ADS_ADD_DOC_NOTE_PKG.GET_GROUP_ATT_TYPE";
        public static readonly string MNG_VISIT_ANCILLARY = "API_ADS_ADD_DOC_NOTE_PKG.MNG_VISIT_ANCILLARY";
        public static readonly string GET_ADD_DOC_PROVIDER = "API_ADS_ADD_DOC_NOTE_PKG.GET_ADD_DOC_PROVIDER";
        public static readonly string MNG_VISIT_ANCILLARY_DOC = "API_ADS_ADD_DOC_NOTE_PKG.MNG_VISIT_ANCILLARY_DOC";
        public static readonly string MNG_POST_VISIT_NOTES = "API_ADS_ADD_DOC_NOTE_PKG.MNG_POST_VISIT_NOTES";
        public static readonly string GET_LOAD_PROVIDERS = "API_ADS_ADD_DOC_NOTE_PKG.GET_LOAD_PROVIDERS";
        public static readonly string GET_LOAD_PROVIDERS_PMVISIT = "API_ADS_ADD_DOC_NOTE_PKG.GET_LOAD_PROVIDERS_PMVISIT";
        public static readonly string MNG_VISIT_ANCILLARY_NEW = "API_ADS_ADD_DOC_NOTE_PKG.MNG_VISIT_ANCILLARY_NEW";

        #endregion

        #region EMR Chart
        public static readonly string GET_EMR_CHART_APPOINTMENTS = "API_EMR_CHART_PKG.GET_EMR_CHART_APPOINTMENTS";
        #endregion


        #region ViewBillingCodes
        public static readonly string GET_COUNSEL_DIAG_DETAILS = "API_APP_VW_BILLINGCODE_PKG.GET_COUNSEL_DIAG_DETAILS";
        public static readonly string GET_VW_BILLING_DX_CODES = "API_APP_VW_BILLINGCODE_PKG.GET_VW_BILLING_DX_CODES";
        public static readonly string GET_VW_BILLING_PROC_CODES = "API_APP_VW_BILLINGCODE_PKG.GET_VW_BILLING_PROC_CODES";
        #endregion

        #region ucQuickReview Partial View
        public static readonly string GET_PV_QUICK_REVIEW = "API_PV_QUICK_REVIEW_PKG.GET_PV_QUICK_REVIEW";
        public static readonly string GET_QUICK_REVIEW_INSURANCE = "API_PV_QUICK_REVIEW_PKG.GET_QUICK_REVIEW_INSURANCE";
        public static readonly string MANAGE_QUICK_REVIEW = "API_PV_QUICK_REVIEW_PKG.MANAGE_QUICK_REVIEW";
        public static readonly string GET_SHOW_REVIEW_FLAG = "API_PV_QUICK_REVIEW_PKG.GET_SHOW_REVIEW_FLAG";
        #endregion

        #region ReleaseNotes Partial View
        public static readonly string GET_RELEASE_NOTES = "API_PV_RELEASE_NOTES_PKG.GET_RELEASE_NOTES";
        #endregion

        #region ucViewMessageList Partial View
        public static readonly string GET_MESSAGE_RECORDS = "API_VIEW_MSG_LIST_PKG.GET_MESSAGE_RECORDS";
        public static readonly string GET_VW_MSG_LIST_MESSAGES = "API_VIEW_MSG_LIST_PKG.GET_VW_MSG_LIST_MESSAGES";
        public static readonly string UPD_SECURE_MESSAGE_TXNS = "API_VIEW_MSG_LIST_PKG.UPD_SECURE_MESSAGE_TXNS";
        #endregion

        #region  Team Event Calendar
        public static readonly string GET_CONTEXT = "API_ADS_TEAM_EVENT_CAL_PKG.GET_CONTEXT";
        public static readonly string GET_TEAM_EVENT_EVENT_TYPES = "API_ADS_TEAM_EVENT_CAL_PKG.GET_EVENT_TYPES";
        public static readonly string GET_EVENT_GROUPS = "API_ADS_TEAM_EVENT_CAL_PKG.GET_EVENT_GROUPS";
        public static readonly string GET_TEAM_EVENT_CAL_PARTICIPANTS = "API_ADS_TEAM_EVENT_CAL_PKG.GET_PARTICIPANTS";
        public static readonly string GET_TEAM_EVENT_TIMEZONE = "API_ADS_TEAM_EVENT_CAL_PKG.GET_TIMEZONE";
        public static readonly string GET_GROUP_TIMEZONE = "API_ADS_TEAM_EVENT_CAL_PKG.GET_GROUP_TIMEZONE";
        public static readonly string GET_EVENTS_FOR_SCHEDULER = "API_ADS_TEAM_EVENT_CAL_PKG.GET_EVENTS_FOR_SCHEDULER";
        public static readonly string GET_IS_PASTTIME = "API_ADS_TEAM_EVENT_CAL_PKG.GET_IS_PASTTIME";
        public static readonly string GET_TEAM_EVENT_OVERLAP = "API_ADS_TEAM_EVENT_CAL_PKG.GET_TEAM_EVENT_OVERLAP";
        public static readonly string MNG_TEAM_EVENT_APP = "API_ADS_TEAM_EVENT_CAL_PKG.MNG_TEAM_EVENT_APP";
        public static readonly string GET_EVENT_STAFF_LIST = "API_ADS_TEAM_EVENT_CAL_PKG.GET_EVENT_STAFF_LIST";
        public static readonly string GET_EDIT_BY_LIST = "API_ADS_TEAM_EVENT_CAL_PKG.GET_EDIT_BY_LIST";
        public static readonly string CANCEL_TEAM_EVENT_CAL = "API_ADS_TEAM_EVENT_CAL_PKG.CANCEL_EVENT";
        #endregion

        #region  EMRSystem Audit Trial Partial View
        public static readonly string GET_PV_AUDIT_TRAIL = "API_PV_AUDIT_TRAIL_PKG.GET_PV_AUDIT_TRAIL";
        public static readonly string GET_SUBJECT_AUDIT_TRAIL = "API_PV_AUDIT_TRAIL_PKG.GET_SUBJECT_AUDIT_TRAIL";
        #endregion

        #region Stu Custom Forms
        public static readonly string GET_PENDING_FORMS = "API_STU_CUST_FORM_PKG.GET_PENDING_FORMS";
        public static readonly string GET_SUBMITTED_FORMS = "API_STU_CUST_FORM_PKG.GET_SUBMITTED_FORMS";
        public static readonly string GET_STU_CUSTOM_FORM = "API_STU_CUST_FORM_PKG.GET_CUSTOM_FORM";
        public static readonly string MNG_AUTO_CUS_FORM = "API_STU_CUST_FORM_PKG.MNG_AUTO_CUS_FORM";
        public static readonly string MNG_CUS_FORM_SUBMIT = "API_STU_CUST_FORM_PKG.MNG_CUS_FORM_SUBMIT";
        #endregion

        #region ucSetupSchedule Partial View
        public static readonly string GET_KONGIQ_VENUES = "API_PV_SETUP_SCHEDULE_PKG.GET_KONGIQ_VENUES";
        public static readonly string GET_SET_SCH_STR_COACHES = "API_PV_SETUP_SCHEDULE_PKG.GET_SET_SCH_STR_COACHES";
        public static readonly string MANAGE_STR_TRA_SCH_HDRS = "API_PV_SETUP_SCHEDULE_PKG.MANAGE_STR_TRA_SCH_HDRS";
        #endregion


        #region AssignCoach
        public static readonly string GET_OWNER_DTLS = "API_ADS_ASS_STR_COACHES_PKG.GET_OWNER_DTLS";
        public static readonly string GET_STRENGTH_COACH_DTLS = "API_ADS_ASS_STR_COACHES_PKG.GET_STRENGTH_COACH_DTLS";
        #endregion


        #region Schedule treatment
        public static readonly string GET_REP_SCH_TRMT = "API_SCHED_TRMT_PKG.GET_REP_SCH_TRMT";
        public static readonly string GET_SCH_TRMT_DTLS = "API_SCHED_TRMT_PKG.GET_SCH_TRMT_DTLS";
        public static readonly string GET_COPY_SCH_TRMT = "API_SCHED_TRMT_PKG.GET_COPY_SCH_TRMT";
        public static readonly string GET_SEL_INJURY_DTLS = "API_SCHED_TRMT_PKG.GET_SEL_INJURY_DTLS";
        public static readonly string DEL_REP_SCH_TRMT = "API_SCHED_TRMT_PKG.DEL_REP_SCH_TRMT";
        public static readonly string GET_EXPAND_INJURY_DTLS = "API_SCHED_TRMT_PKG.GET_EXPAND_INJURY_DTLS";
        #endregion

        #region ucManageExercise Partial View
        public static readonly string GET_MNG_EXER_GET_TRAI = "API_PV_MANAGE_EXER_PKG.GET_MNG_EXER_GET_TRAI";
        public static readonly string GET_MNG_EXER_GET_MODIFI = "API_PV_MANAGE_EXER_PKG.GET_MNG_EXER_GET_MODIFI";
        public static readonly string GET_MNG_EXER_COMBO_SETS = "API_PV_MANAGE_EXER_PKG.GET_MNG_EXER_COMBO_SETS";
        public static readonly string GET_MNG_EXER_OVER_LAP = "API_PV_MANAGE_EXER_PKG.GET_MNG_EXER_OVER_LAP";
        public static readonly string GET_MULTI_DATE_FOR_SCH = "API_PV_MANAGE_EXER_PKG.GET_MULTI_DATE_FOR_SCH";
        public static readonly string MNG_STR_SCH_POP_SETS = "API_PV_MANAGE_EXER_PKG.MNG_STR_SCH_POP_SETS";
        public static readonly string GET_MNG_EXER_SET_VALUE = "API_PV_MANAGE_EXER_PKG.GET_MNG_EXER_SET_VALUE";
        #endregion

        #region ucPMSummary Partial View
        public static readonly string GET_LAB_DTLS = "API_PM_SUMMARY_PKG.GET_LAB_DTLS";
        public static readonly string GET_LOAD_DTLS = "API_PM_SUMMARY_PKG.GET_LOAD_DTLS";

        #endregion

        #region ucAdministerImmunization Partial View
        public static readonly string GET_STUDENT_IMM_RECORD = "API_PV_ADM_IMMU_PKG.GET_STUDENT_IMM_RECORD";
        public static readonly string GET_PM_RES_VACCINATOR = "API_PV_ADM_IMMU_PKG.GET_PM_RES_VACCINATOR";
        public static readonly string GET_IMMU_DRUG_LIST = "API_PV_ADM_IMMU_PKG.GET_IMMU_DRUG_LIST";
        public static readonly string MANAGE_PM_VISIT_IMMU = "API_PV_ADM_IMMU_PKG.MANAGE_PM_VISIT_IMMU";
        public static readonly string GET_IMMU_ADM_CODE = "API_PV_ADM_IMMU_PKG.GET_IMMU_ADM_CODE";
        #endregion
        #region PVKioskWellnessSurvey
        public static readonly string GET_SURVEY_LIST = "API_ADS_KIOSK_WELL_SUR_PKG.GET_SURVEY_LIST";
        public static readonly string GET_POTENTIAL_ANSWER = "API_ADS_KIOSK_WELL_SUR_PKG.GET_POTENTIAL_ANSWER";
        public static readonly string GET_WELLNESS_QUESTIONS = "API_ADS_KIOSK_WELL_SUR_PKG.GET_WELLNESS_QUESTIONS";
        public static readonly string MNG_WELL_SURVEY = "API_KONGIQ_WELLNESS_PKG.MNG_WELL_SURVEY";
        #endregion
    }
}
