using Acceliant.CoreLibrary;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Acceliant.SDTM
{
    public partial class SdtmExport : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        public string strPageType = string.Empty;
        string strCreateUpdatePermission = string.Empty;
        string lstrSectionIDs = string.Empty;
        string lstrVisitIDs = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            if (!IsPostBack)
            {
                Localization();
                GetAllVisits();
            }
            radExportBySite.Attributes.Add("onclick", "javascript:return SiteSelected();");
            radExportBySubject.Attributes.Add("onclick", "javascript:return SubjectSelected();");            
            cmdSelectSite.Attributes.Add("onclick", "javascript:return openSiteWindow('" + txtSiteIDs.ClientID + "','" + hinhSiteIDs.ClientID + "')");
            strPageType = Convert.ToString(ViewState["Type"]);
            txtSubjectIDs.Attributes.Add("readonly", "readonly");
            txtSiteIDs.Attributes.Add("readonly", "readonly");
        }
        #region Initialize
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author : Vasanth M
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            try
            {
                strLoginID = Convert.ToString(Session["LoginID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);
                if (Request.QueryString["Type"] != null)
                    ViewState["Type"] = Request.QueryString["Type"].ToString();
                if (Convert.ToString(ViewState["CreatePermission"]) == string.Empty)
                    GetPermissions();
                else
                    strCreateUpdatePermission = ViewState["CreatePermission"].ToString();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        #endregion
        #region Localization
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to assign localized text for controls and alerts
        Author : Vasanth M
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[25];
                strarrResourceId[0] = "RES_LBL_EXPORTFILEOPTIONS";
                strarrResourceId[1] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[2] = "RES_LBL_EXPORT";
                strarrResourceId[3] = "RES_LBL_RESET";
                strarrResourceId[4] = "RES_LBL_FILETYPE";
                strarrResourceId[5] = "RES_LBL_SELECTFILETYPETOEXPORT";
                strarrResourceId[6] = "RES_LBL_SAS";
                strarrResourceId[7] = "RES_LBL_EXCELLOWERCASE";
                strarrResourceId[8] = "RES_LBL_FILTERTABLETOEXPORT";
                strarrResourceId[9] = "RES_LBL_SITE";
                strarrResourceId[10] = "RES_BTN_SELECTSITE";
                strarrResourceId[11] = "RES_BTN_SUBJECTID";
                strarrResourceId[12] = "RES_LBL_NOWILDCARDORRANGEFILTERING";
                strarrResourceId[13] = "RES_MSG_SELECTTABLETOEXPORT";
                strarrResourceId[14] = "RES_MSG_YOUWILLRECEIVEMSGCHKINBOX";
                strarrResourceId[15] = "RES_MSG_STARTDATEMUSTBELATERTHANTODAYS";
                strarrResourceId[16] = "RES_MSG_SITEIDREPEATEDENTERDIFFID";
                strarrResourceId[17] = "RES_MSG_SUBIDREPEATEDENTERDIFFID";
                strarrResourceId[18] = "RES_MSG_SUBJIDNOSPECIALCHARS";
                strarrResourceId[19] = "RES_MSG_SITENOTALLOWEDFORLOGGEDINUSER";
                strarrResourceId[20] = "RES_MSG_INVALIDSUBJECTIDSITENOTASSIGNEDTOUSER";
                strarrResourceId[21] = "RES_BTN_CODELISTS";
                strarrResourceId[22] = "RES_LBL_ECRFDBTABLESNOTDEFINED";
                strarrResourceId[23] = "RES_LBL_UNSCHEDULEDVISITS";
                strarrResourceId[24] = "RES_IMG_SUBJECTLEFTTOP_TTIP_SUBJECTLIST";	
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                vsumExport.HeaderText = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdSave.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();                
                lblFileType.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lblSelectFileType.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                string[] strarrFileTypeId = { "XPT", "XLS" };
                int lintarrLoop = 0;
                for (int lintcboLoop = 6; lintcboLoop <= 7; lintcboLoop++)
                {
                    ListItem liFileType = new ListItem(dtblResources.Rows[lintcboLoop]["RESOURCEVALUE"].ToString(), strarrFileTypeId[lintarrLoop].ToString());
                    cboFileType.Items.Add(liFileType);
                    lintarrLoop++;
                }
               
                lblExportBy.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                radExportBySite.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                cmdSelectSite.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                radExportBySubject.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lblExportFilterMessage.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();                
                ViewState["RES_MSG_SELECTTABLETOEXPORT"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_YOUWILLRECEIVEMSGCHKINBOX"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();               
                ViewState["RES_MSG_STARTDATEMUSTBELATERTHANTODAYS"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_UNSCHEDULEDVISITS"] = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                hinhSiteIDsErrMsg.Value = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                hinhSubjectIDsErrMsg.Value = dtblResources.Rows[17]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_SITENOTALLOWEDFORLOGGEDINUSER"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_INVALIDSUBJECTIDSITENOTASSIGNEDTOUSER"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["RES_BTN_CODELISTS"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                ViewState["ECRFNOTDEFINED"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                ViewState["SubjectList"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                lblDeployedMsg.Text = Convert.ToString(ViewState["ECRFNOTDEFINED"]);
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(strTrialName, Ex);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();
                if (objGlobalization != null)
                    objGlobalization = null;
            }
        }
        #endregion
        #region GetPermissions
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetPermissions
       Description : This Method is used to get permission for the users
       Author : Vasanth M
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void GetPermissions()
        {
            DataTable dtblRole = new DataTable();
            int intRoleId = 0;
            try
            {
                Role objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2600");
                if (dtblRole.Rows.Count > 0)
                {
                    strCreateUpdatePermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["CreatePermission"] = strCreateUpdatePermission;
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(strTrialName, Ex);
            }
            finally
            {
                dtblRole.Dispose();
            }
        }
        #endregion
        #region GetAllVisits
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllVisits
        Description : This Method is used to get all Visits
        Author :vasanth M
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetAllVisits()
        {
            Acceliant.CoreLibrary.Export objDBExport = null;
            DataTable dtblVisits = new DataTable();
            try
            {
                objDBExport = new CoreLibrary.Export();
                dtblVisits = objDBExport.GetAllVisits(strTrialName, false);
                if (dtblVisits.Rows.Count > 0)
                {
                    pnlMessage.Visible = false;
                    pnlPageDetail.Visible = true;
                    for (int visitrowindex = 0; visitrowindex < dtblVisits.Rows.Count; visitrowindex++)
                    {
                        lstrVisitIDs += visitrowindex == 0 ? dtblVisits.Rows[visitrowindex]["VISITID"] : "," + dtblVisits.Rows[visitrowindex]["VISITID"];
                    }
                }
                else
                {
                    pnlMessage.Visible = true;
                    pnlPageDetail.Visible = false;
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(strTrialName, Ex);
            }
            finally
            {
                if (objDBExport != null)
                {
                    objDBExport = null;
                }
            }
        }
        #endregion
        #region GetAllSections
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : GetAllSections
      Description : This Method is used to get all sections
      Author : Vasanth M
      Arguments : N/A
      Returns : N/A
      --------------------------------------------------------------------------------------------------------------------------------
      */
        private void GetAllSections()
        {
            Acceliant.CoreLibrary.Export objDBExport = new CoreLibrary.Export();
            try
            {                
                DataTable dtblSections = new DataTable();
                DataRow drSec;
                dtblSections = objDBExport.GetAllSections(strTrialName, false);
                if (dtblSections.Rows.Count > 0)
                {
                    drSec = dtblSections.NewRow();
                    drSec["SECTIONID"] = "-100";
                    drSec["SECTIONNAME"] = Convert.ToString(ViewState["RES_BTN_CODELISTS"]);
                    drSec["SECTIONLABEL"] = Convert.ToString(ViewState["RES_BTN_CODELISTS"]);
                    dtblSections.Rows.Add(drSec);
                    drSec = dtblSections.NewRow();
                    drSec["SECTIONID"] = "-200";
                    drSec["SECTIONNAME"] = Convert.ToString(ViewState["SubjectList"]);
                    drSec["SECTIONLABEL"] = Convert.ToString(ViewState["SubjectList"]);
                    dtblSections.Rows.Add(drSec);
                    dtblSections.AcceptChanges();
                    for (int Secrowindex = 0; Secrowindex < dtblSections.Rows.Count; Secrowindex++)
                    {
                        lstrSectionIDs += Secrowindex == 0 ? dtblSections.Rows[Secrowindex]["SECTIONID"] : "," + dtblSections.Rows[Secrowindex]["SECTIONID"];
                    }
                }               
               
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(strTrialName, Ex);
            }
            finally
            {
                if (objDBExport != null)
                {
                    objDBExport = null;
                }
            }
        }
        #endregion
        #region VerifySelectedSubjects
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : VerifySelectedSubjects
        Description : This Method is used to verify the selected sites/subjects
        Author : Vasath M 
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool VerifySelectedSubjects()
        {
            bool lblnReturn = false;
            CoreLibrary.Export objExport = null;
            string lstrSiteSubjectIDs = string.Empty;
            try
            {
                if (txtSiteIDs.Text == string.Empty && txtSubjectIDs.Text.Trim() == string.Empty)
                {
                    lblnReturn = true;
                }
                else
                {
                    if (radExportBySite.Checked)
                    {
                        lstrSiteSubjectIDs = txtSiteIDs.Text.TrimEnd(',');
                    }
                    else
                    {
                        lstrSiteSubjectIDs = txtSubjectIDs.Text.TrimEnd(',');
                    }
                    objExport = new CoreLibrary.Export();
                    lblnReturn = objExport.VerifySelectedSiteSubjects(strTrialName, radExportBySite.Checked, lstrSiteSubjectIDs);
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(strTrialName, Ex);
            }
            return lblnReturn;
        }
        #endregion
        #region ExportData
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ExportData
        Description : This Method is used to place the export request in queue
        Author : Vasanth M
        Arguments : lstrSectionIDs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool ExportData(string lstrSectionIDs, string lstrVisitIDs)
        {
            string lstrExportDetails = string.Empty;
           int lintFormatType = 0;
            int lintCodeListType = 0;
            int lintExportType = 0;
            string lstrFileType = string.Empty;
           int lintCompressFile = 0;
            string lstrSiteSubjectID = string.Empty;
            string lstrSelectedSiteIDs = string.Empty;
            string lstrSelectedSubjectIDs = string.Empty;
            CoreLibrary.Export objExport = null;
            Hashtable htblJobDetail = null;
            bool lblnReturn = false;
            try
            {
                lstrFileType = cboFileType.SelectedValue;
                lstrSelectedSubjectIDs = "N/A";
                lstrSelectedSiteIDs = "N/A";
                if (radExportBySite.Checked)
                {
                    lstrSelectedSubjectIDs = "N/A";
                    lintExportType = 0;
                    if (txtSiteIDs.Text.Trim() != string.Empty)
                    {
                        lstrSiteSubjectID = txtSiteIDs.Text.TrimEnd(',');
                        lstrSelectedSiteIDs = lstrSiteSubjectID;
                    }
                }
                else
                {
                    lstrSelectedSiteIDs = "N/A";
                    lintExportType = 1;
                    if (txtSubjectIDs.Text.Trim() != string.Empty)
                    {
                        lstrSiteSubjectID = txtSubjectIDs.Text.TrimEnd(',');
                        lstrSelectedSubjectIDs = lstrSiteSubjectID;
                    }
                }
                htblJobDetail = new Hashtable();
                htblJobDetail.Add("SectionIDs", lstrSectionIDs);
                htblJobDetail.Add("FormatType", lintFormatType.ToString());
                htblJobDetail.Add("SiteIDs", lstrSelectedSiteIDs);
                htblJobDetail.Add("SubjectIDs", lstrSelectedSubjectIDs);
                htblJobDetail.Add("FileType", lstrFileType);
                htblJobDetail.Add("ExportType", lintExportType.ToString());
                htblJobDetail.Add("CompressFile", lintCompressFile.ToString());
                htblJobDetail.Add("CodeListType", lintCodeListType.ToString());
                htblJobDetail.Add("VisitIDs", lstrVisitIDs);
                objExport = new CoreLibrary.Export();
                lblnReturn = objExport.SDTMExportData(strTrialName, strLoginID, htblJobDetail);
                lblMessage.Visible = true;
                lblMessage.Text = Convert.ToString(ViewState["RES_MSG_YOUWILLRECEIVEMSGCHKINBOX"]);
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(strTrialName, Ex);
            }
            finally
            {
                if (objExport != null)
                    objExport = null;
            }
            return lblnReturn;
        }
        #endregion
        protected void cmdSave_Click(object sender, EventArgs e)
        {
            bool lblnRedirect = false;
            try
            {
                if (VerifySelectedSubjects())
                {
                    GetAllSections();
                    GetAllVisits();
                    ExportData(lstrSectionIDs,lstrVisitIDs);
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = Convert.ToString(ViewState["RES_MSG_INVALIDSUBJECTIDSITENOTASSIGNEDTOUSER"]);
                    return;
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(strTrialName, Ex);
            }
            finally
            {
            }
            if (lblnRedirect)
                Response.Redirect("~/SDTM/SdtmExport.aspx?PageSelected=SDTMExport");
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/SDTM/SdtmExport.aspx?PageSelected=SDTMExport");
        }
    }
}