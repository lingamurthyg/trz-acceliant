using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Net;
using System.Xml;

namespace Acceliant.Coding
{
    public partial class CodingMaster : System.Web.UI.MasterPage
    {
        public string PageSelected = string.Empty;
        public string ImageSelected = string.Empty;
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        public int intRecPerPage = 0;
        public string strLanguage = string.Empty;
        string strSelectedItems = string.Empty;
        string strKeyPhrase = string.Empty;
        string strPhrase = string.Empty;
        public string strCreatePermission = string.Empty;
        public string strViewPermission = string.Empty;
        public string strBackFillJobList = string.Empty;
        public string strBackFillCreateJob = string.Empty;        
        public string strVal = string.Empty;
        string strSelectedValue = string.Empty;
        string[] strarrKeyPhrase = null;
        string[] strarrPhrase = null;
        string[] strarrPhraseSplit = null;
        string strPageNum = "1";
        string strPageSize = "20";
        string strCreateVal = string.Empty;
        string strValues = string.Empty;
        string strJobID = string.Empty;
        string strPaceJobID = string.Empty;
        string strVTermID = string.Empty;
        public string strClassName = string.Empty;
        
        protected void Page_Load(object sender, EventArgs e)
        {            
            try
            {

                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);

                if (Session["ALLOWSCROLL"].ToString() == "Y")
                    strClassName = "scroll";
                else
                    strClassName = "noscroll";

                if (Request["PageSelected"] != null)
                    hinhDisplayFlag.Value = Convert.ToString(Request["PageSelected"]);
                hinhCurrMenu.Value = hinhDisplayFlag.Value;
                strSelectedValue = Convert.ToString(Request["SelectedValue"]);

                if (Request.QueryString["FromPage"] != null)
                strCreateVal = Request.QueryString["FromPage"].ToString();

                if (Request.QueryString["Val"] != null)
                    strValues = Request.QueryString["Val"].ToString();
              
                Localization();
                GetPermissions();                              
            }
            catch (Exception ExCodingMasterPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExCodingMasterPageLoad);
            }
        }

        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceId = new string[18];
                strarrResourceId[0] = "RES_LBL_UPDJBLIST_CDJOB";
                strarrResourceId[1] = "RES_LBL_JOBLIST";
                strarrResourceId[2] = "RES_BTN_JOBLST_SCHMODJOBS";
                strarrResourceId[3] = "RES_BTN_JOBLST_VWALLTRMS";
                strarrResourceId[4] = "RES_LBL_MODJOBS_DICTNRY";
                strarrResourceId[5] = "RES_LBL_STATUS";
                strarrResourceId[6] = "RES_LBL_ALL";
                strarrResourceId[7] = "RES_LBL_CODINGPENDING";
                strarrResourceId[8] = "RES_LBL_CODINGQUEUED";
                strarrResourceId[9] = "RES_LBL_CODINGSCHEDULED";
                strarrResourceId[10] = "RES_LBL_CODINGRUNNING";
                strarrResourceId[11] = "RES_LBL_CODINGERRORED";
                strarrResourceId[12] = "RES_LBL_CODINGCOMPLETED";
                strarrResourceId[13] = "RES_LBL_VIEWALTRMS_SUBFLTR";
                strarrResourceId[14] = "RES_LBL_VIEWALTRMS_VERFLTR";
                strarrResourceId[15] = "RES_LBL_VIEWALTRMS_PREFLTR";                
                strarrResourceId[16] = "RES_LBL_PREFTRM_PHRSFLTRS";
                strarrResourceId[17] = "RES_LBL_PREFTRM_SRCHDCN";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                
                lnkJobList.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lnkCreateJob.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();                
              

                if (hinhDisplayFlag.Value.Trim() == "JobList" || hinhDisplayFlag.Value.Trim() == string.Empty)
                {
                    PageSelected = "JobList";
                    strBackFillJobList = "selectedlist-bg";
                }
                else if (hinhDisplayFlag.Value.Trim() == "CreateJob")
                {
                    PageSelected = "CreateJob";
                    strBackFillCreateJob = "selectedlist-bg";
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();
                if (objGlobalization != null)
                    objGlobalization = null;
            }
        }
        private void GetPermissions()
        {
            DataTable dtblRole = null;
            int intRoleId = 0;
            DataTable dtblDictionary = null;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                Role objRole = new Role();
                dtblRole = new DataTable();
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2701");

                if (dtblRole.Rows.Count > 0)
                {
                    strCreatePermission = dtblRole.Rows[0]["PERMISSION"].ToString();                    
                }

                strQuery.Length = 0;
                strQuery.Append("SELECT DISTINCT(DICTID),DICTNAME,DICT_CLASS,DICT_CODE FROM CODEDTERMS ORDER BY DICTID");
                dtblDictionary = new DataTable();
                objDBHelper = new DBHelper(strTrialName);
                dtblDictionary = objDBHelper.FillDataTable(strQuery.ToString());

                DBCoding objDBCoding = new DBCoding();
                string strPacePath = string.Empty;
                objDBCoding.GetPacePath(strTrialName, ref strPacePath);
                if (strPacePath.ToLower().Contains("servername"))
                {
                    strCreatePermission = "0";
                }

                if (dtblDictionary.Rows.Count == 0)
                {
                    strCreatePermission = "0";
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                if (dtblRole != null)
                    dtblRole.Dispose();
                if (dtblDictionary != null)
                    dtblDictionary.Dispose();
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }       
    }
}