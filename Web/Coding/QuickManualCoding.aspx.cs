using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Net;
using System.Xml;
using System.Drawing;

namespace Acceliant.Coding
{
    public partial class QuickManualCoding : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        public string strColor = string.Empty;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();

                if (!IsPostBack)
                {
                    if (Request.QueryString["DICTCODE"] != null)
                        hinhDictCode.Value = Request.QueryString["DICTCODE"].ToString();

                    if (Request.QueryString["VTERMID"] != null)
                        hinhVTermID.Value= Request.QueryString["VTERMID"].ToString();

                    if (Request.QueryString["LLTNAME"] != null)
                        hinhLLTName.Value = Server.UrlEncode(Request.QueryString["LLTNAME"].ToString());

                    if (Request.QueryString["VTERM"] != null)
                        hinhVTerm.Value = Server.UrlEncode(Request.QueryString["VTERM"].ToString());

                    if (Request.QueryString["JOBID"] != null)
                        hinhJobID.Value = Request.QueryString["JOBID"].ToString();

                    if (Request.QueryString["PACEJOBID"] != null)
                        hinhPaceJobID.Value = Request.QueryString["PACEJOBID"].ToString();

                    if (Request.QueryString["CTERMCODE"] != null)
                        hinhCTermCode.Value = Request.QueryString["CTERMCODE"].ToString();

                    

                    //CoreLibrary.Login objLogin = new CoreLibrary.Login();
                    //bool blnStatus = false;
                    //blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                    //if (!blnStatus)
                    //{
                    //    Session["TranID"] = "CTP004";
                    //    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                    //    return;
                    //}


                    txtEnterTerm.Text =Server.UrlDecode(hinhVTerm.Value.Trim());
                    hinhClose.Value = "0";
                    //hinhValues.Value = Request.QueryString["MANUALCODINGVALUES"].ToString();
                    Localization();
                }
                
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogPageException(strTrialName, ExPageLoad);
            }
        }
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceID = { "RES_LBL_PREFTRM_QCKMANCODE", "RES_LBL_PREFTRM_INPTERM", "RES_LNK_PREFTRM_DONE", "RES_MSG_SRCHRESLT_NOCODE" };
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblEnterTerm.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdDone.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                //lblPrefHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                //cmdOK.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();
                if (objGlobalization != null)
                    objGlobalization = null;
            }
        }
        protected void cmdDone_Click(object sender, EventArgs e)
        {
            CTAdmin objAdmin = new CTAdmin();
            DBCoding objDBCoding = null;
            bool blnResult = true;
            try
            {

                string strMultiTermValue = objAdmin.GetAttribDetails(strTrialName, "cttrialtools", "MULTITERMCODE");
                if (strMultiTermValue == "NO")
                {
                    if (hinhLLTName.Value != "")
                    {
                        hinhClose.Value = "0";
                        lblStatusMsg.Text = "";
                        //txtEnterTerm.Text = "";
                        lblStatusMsg.Text = ViewState["ErrorMsg"].ToString();
                        blnResult = false;
                    }
                    else
                    {
                        hinhEnteredValues.Value =Server.UrlEncode(txtEnterTerm.Text);
                        hinhClose.Value = "1";
                    }
                }                
            }
            catch (Exception ExError)
            {
                AccLogHandler.LogPageException(strTrialName, ExError);
            }
            finally
            {
            }
        }
    }
}