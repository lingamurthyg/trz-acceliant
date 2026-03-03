/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : AddFollowupVisit.aspx.cs
Type : User Interface 
Description : This class is used to add followup visit
Author : R.SaravanaPerumal 
Copyright : Trianz
Current Version : 0.00
Created on : 21-Jun-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Data;
using Acceliant.EventHandler;
using System.Net;
using System.IO;

namespace Acceliant.CRF
{
    public partial class AddFollowupVisit : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                if (!IsPostBack)
                {
                    Localization();
                    radCurVisitName.Checked = true;
                    txtNewVisitName.Enabled = false;
                    LoadExistingSchFollowupVisits();
                }
                radCurVisitName.Attributes.Add("onclick", "javascript:TextEnable();");
                radNewVisitName.Attributes.Add("onclick", "javascript:TextEnable();");
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
   
         }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : Initialize
       Description   : This method is used to Initialize all the entry level variables and controls
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void Initialize()
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                txtCurrentVisitName.Enabled = false;
                if (Request.QueryString["CRFOBJECTID"] != null)
                    ViewState["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"].ToString();
                if (Request.QueryString["VERSIONID"] != null)
                    ViewState["VERSIONID"] = Request.QueryString["VERSIONID"].ToString();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }

        }

        private void LoadExistingSchFollowupVisits()
        {
            VisitManagement objVisitMgmt = null;
            DataTable dtblFVisit = null;
            DataTable dtblGFVisitName = null;
          
            try
            {
                objVisitMgmt = new VisitManagement();
                dtblFVisit = new DataTable();

                objVisitMgmt.GetAllVisitNamesForFollowup(strTrialName, ViewState["CRFOBJECTID"].ToString(), ref dtblFVisit);
                cboInsertVisitList.DataSource = dtblFVisit;
                cboInsertVisitList.DataTextField = "VISITNAME";
                cboInsertVisitList.DataValueField = "VISITID";
                cboInsertVisitList.DataBind();

                dtblGFVisitName = new DataTable();
                objVisitMgmt.GetFollowupVisitNames(strTrialName, ViewState["CRFOBJECTID"].ToString(), ViewState["VERSIONID"].ToString(), ref dtblGFVisitName);
                ViewState["FOLLOWUPTABLE"] = dtblGFVisitName;
                cboFVisitList.DataSource = dtblGFVisitName;
                cboFVisitList.DataTextField = "VISITNAME";
                cboFVisitList.DataValueField = "VISITID";
                cboFVisitList.DataBind();
                txtCurrentVisitName.Text = dtblGFVisitName.Rows[0]["SEQVISITNAME"].ToString();
              
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objVisitMgmt != null)
                {
                    objVisitMgmt = null;
                }
                if (dtblFVisit != null)
                {
                    dtblFVisit.Dispose();
                }
                if (dtblGFVisitName != null)
                {
                    dtblGFVisitName.Dispose();
                }
            }
        }
       
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : This Method is used to assign localized text for controls and alerts
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceId = new string[12];
                strarrResourceId[0] = "RES_SHWFOLWUPINFO_PAGE_HEADER";
                strarrResourceId[1] = "RES_SHWFOLWUPINFO_PAGE_ITEM";
                strarrResourceId[2] = "RES_SHWFOLWUPINFO_PAGE_INSRTVIS";
                strarrResourceId[3] = "RES_SHWFOLWUPINFO_RADIO_CURVISNAME";
                strarrResourceId[4] = "RES_SHWFOLWUPINFO_RADIO_INPVISNAME";
                strarrResourceId[5] = "RES_BTN_OK";
                strarrResourceId[6] = "RES_LBL_CANCEL";
                strarrResourceId[7] = "RES_MSG_VISRENAME_ALERT_NOEMPTY";
                strarrResourceId[8] = "RES_MSG_VISRENAME_ALERT_ALPVALIDATE";
                strarrResourceId[9] = "RES_MSG_VISRENAME_ALERT_NOSPECCHR";
                strarrResourceId[10] = "RES_LBL_ADDEDFOLLOWUPVISIT";
                strarrResourceId[11] = "RES_MSG_UNSCHVISIT_ALERT";
                dtblResources = new DataTable();
                objGlobalization = new GlobalizationManager();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);

                lblCreateFollowupVisit.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblFollowupDetails.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblFollowupvisit.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblInsertVisitAfter.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                radCurVisitName.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                radNewVisitName.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdOk.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = dtblResources.Rows[7]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[8]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["AUDITLOGMSG"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["VISITNAMEDUPLICATE"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                
                
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblResources != null)
                {
                    dtblResources.Dispose();
                }
                
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : AddFollowUpVisit
        Description   : This Method is used to create the followupvisit
        Author        : R.SaravanaPerumal
        Arguments     : Trial Name
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool AddFollowUpVisit()
        {
            DBHelper objDBHelper  = null;
            DataTable dtblVisitID  = null;
            VisitManagement objVisit  = null;
            int intVisitNameCount = -1;
            string strQuery = string.Empty;
            string strNewSequence = string.Empty;
            string strNewVisitName = string.Empty;
            string strOrginalVisitName = string.Empty;
            string strCboInsertVisitList = string.Empty;
            string strCboFVisitList = string.Empty;
            string strVisitIDList = string.Empty;
            bool blnStatus = false;
           

            try
            {
                objDBHelper = new DBHelper(strTrialName);
                dtblVisitID = new DataTable();
                if (radCurVisitName.Checked)
                {
                    strNewVisitName = txtCurrentVisitName.Text;
                }
                else
                {
                    strNewVisitName = txtNewVisitName.Text;
                }
                strQuery = "SELECT COUNT(*) VISITNAME FROM CRFVISITS WHERE VISITNAME = '" + txtNewVisitName.Text + "' AND CRFOBJECTID = " + ViewState["CRFOBJECTID"].ToString();
                intVisitNameCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                strCboInsertVisitList = cboInsertVisitList.SelectedValue;
                strOrginalVisitName = cboFVisitList.SelectedItem.Text;
                strCboFVisitList = cboFVisitList.SelectedValue;
                if (intVisitNameCount > 0)
                {
                    lblErrorMessage.Text = ViewState["VISITNAMEDUPLICATE"].ToString();
                    lblErrorMessage.Visible = true;
                    return false;
                }
                else
                {
                    lblErrorMessage.Text = "";
                    lblErrorMessage.Visible = false;
                }
                objVisit = new VisitManagement();
                objVisit.AddFollowupVisit(strTrialName, strLanguage, strLoginID, Session["DEVICETYPE"].ToString(), ViewState["CRFOBJECTID"].ToString(), strNewVisitName, strCboInsertVisitList, strCboFVisitList, 
                                          ViewState["AUDITLOGMSG"].ToString(), ViewState["VERSIONID"].ToString(), strOrginalVisitName, ref blnStatus);
                return blnStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return blnStatus;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblVisitID != null)
                {
                    dtblVisitID = null;
                }
                if (objVisit != null)
                {
                    objVisit = null;
                }
            }
            
        }

        protected void cboFVisitList_SelectedIndexChanged(object sender, EventArgs e)
        {
            string strSelectedVisit = string.Empty;
            DataTable dtblVisits = null;
            try
            {
                strSelectedVisit = cboFVisitList.SelectedValue;
                if (ViewState["FOLLOWUPTABLE"] != null)
                {
                    dtblVisits = (DataTable)ViewState["FOLLOWUPTABLE"];
                    DataRow[] drowColl = dtblVisits.Select("VISITID=" + strSelectedVisit);
                    txtCurrentVisitName.Text = drowColl[0]["SEQVISITNAME"].ToString();
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {

                if (dtblVisits != null)
                {
                    dtblVisits = null;
                }
            }
        }

        protected void cmdOk_Click(object sender, EventArgs e)
        {
            bool blnStatus = false;
            try
            {
                if (AddFollowUpVisit())
                {
                    blnStatus = true;
                }

            }
            catch (Exception ExCmdOK)
            {
                AccLogHandler.LogException(strTrialName, ExCmdOK);
            }
            finally
            {
                if (blnStatus)
                    Server.Transfer("SectionCRF.aspx?CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString());
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("SectionCRF.aspx?CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString());
        }
    }
}