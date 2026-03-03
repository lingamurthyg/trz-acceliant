/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Rules
File Name : RulesRerun.aspx.cs
Type : User Interface 
Description : This class is used to Re run the rules
Author : R.SaravanaPerumal 
Copyright : Trianz
Current Version : 0.00
Created on : 03-Jun-2013
Last Modified on : 21-Dec-2013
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

namespace Acceliant.Subjects
{
    public partial class RulesRerun : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
            {
                Session["Theme"] = "Blue";
            }
            Page.Theme = Convert.ToString(Session["Theme"]);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
              
                if (!IsPostBack)
                {
                    txtSiteID.Enabled = false;
                    Localization();
                    radRunallrules.Checked = true;
                    radRunRulesForOne.Checked = true;
                    radRunRuleForAllSec.Checked = true;
                    GetAllSections(strTrialName);
                }
                DisableSection();
                cmdSubmit.Attributes.Add("onclick", "javascript:return Validate('" + txtSubjectID.ClientID + "','" + ViewState["CHECKBOXMSG"].ToString() + "')");
                cmdSelectSite.Attributes.Add("onclick", "javascript:return SelectSites('" + txtSiteID.ClientID + "','" + hinhSiteIDs.ClientID + "');");
                radRunRulesForOne.Attributes.Add("onclick", "javascript:TextEnable();");
                radRunRulesForAll.Attributes.Add("onclick", "javascript:TextEnable();");
                radRunRuleForAllSec.Attributes.Add("onclick", "javascript:DisableSection();");
                radRunRuleForSelect.Attributes.Add("onclick", "javascript:EnableSection();");
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }

        }

       /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : DisableSection
       Description   : This Method is used to assign disable the section list at page load
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void DisableSection()
        {
            if (radRunRuleForAllSec.Checked == true)
            {
                for (int count = 0; count < dbgSectionList.Rows.Count; count++)
                {
                    CheckBox chkSection = (CheckBox)dbgSectionList.Rows[count].FindControl("chkSection");
                    chkSection.Enabled = false;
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
                string[] strarrResourceId = new string[27];
                strarrResourceId[0] = "RES_RRUN_PAGE_HEADER";
                strarrResourceId[1] = "RES_RRUN_SELRULE";
                strarrResourceId[2] = "RES_RRUN_RUNALL";
                strarrResourceId[3] = "RES_RRUN_NORUN";
                strarrResourceId[4] = "RES_RRUN_NOTRIGGER";
                strarrResourceId[5] = "RES_RRUN_RUNLOCTION";
                strarrResourceId[6] = "RES_RRUN_RULEFORONE";
                strarrResourceId[7] = "RES_RRUN_ENTER";
                strarrResourceId[8] = "RES_LBL_QUERYHIST_ID";
                strarrResourceId[9] = "RES_RRUN_RULEFORALL";
                strarrResourceId[10] = "RES_RRUN_ONSITES";
                strarrResourceId[11] = "RES_RRUN_ENTSITEIDS";
                strarrResourceId[12] = "RES_TRMLIST_SITID";
                strarrResourceId[13] = "RES_RRUN_SELSTS";
                strarrResourceId[14] = "RES_RRUN_SELST";
                strarrResourceId[15] = "RES_RRUN_DISPALLSTS";
                strarrResourceId[16] = "RES_RRUN_SECTIONS";
                strarrResourceId[17] = "RES_RRUN_ALLSEC";
                strarrResourceId[18] = "RES_RRUN_SELSEC";
                strarrResourceId[19] = "RES_BTN_SUBMIT";
                strarrResourceId[20] = "RES_LBL_CANCEL";
                strarrResourceId[21] = "RES_LBL_SUBJECT";
                strarrResourceId[22] = "RES_LBL_ENTERSUBJECTID";
                strarrResourceId[23] = "RES_LBL_SELECTSECTIONSTORUNRULES";
                strarrResourceId[24] = "RES_RRUN_PAGE_MSG";
                strarrResourceId[25] = "RES_RRUN_BTNSHRULE_TXT";
                strarrResourceId[26] = "RES_RRUN_RUNSPECRULE";
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);

                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblSubHeaderWRTR.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                radRunallrules.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                radDonNot.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                radRerun.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lblSubHeaderWTRR.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();

                radRunRulesForOne.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                radRunRulesForAll.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[21]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[10]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                //lblSiteID.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                cmdSelectSite.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                            lblSubHeaderSTRR.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                radRunRuleForAllSec.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                radRunRuleForSelect.Text = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();

                cmdSubmit.Text = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["CHECKBOXMSG"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[23]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                lblMandatory.Text = dtblResources.Rows[24]["RESOURCEVALUE"].ToString()+"*";
                cmdShowRules.Text = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                {
                    dtblResources.Dispose();
                }
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllSections
        Description   : This Method is used to get the section list
        Author        : R.SaravanaPerumal
        Arguments     : Trial Name
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetAllSections(string pstrTrialName)
        {
           
            string strVersionID = string.Empty;
            DataTable dtblSectionList = null;
            SectionManagement objSection = null;
            try
            {
                dtblSectionList = new DataTable();
                objSection = new SectionManagement();
                objSection.GetDeployedVersionID(pstrTrialName, ref strVersionID);
                objSection.GetAllSectionNames(pstrTrialName, strVersionID, ref dtblSectionList);
                dbgSectionList.DataSource = dtblSectionList;
                dbgSectionList.DataBind();

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                dtblSectionList.Dispose();
                if (objSection != null)
                {
                    objSection = null;
                }
            }
            
        }

        protected void dbgSectionList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSection = (CheckBox)e.Row.Cells[0].FindControl("chkSection");
                    HiddenField hinhSectionID = (HiddenField)e.Row.Cells[0].FindControl("hinhSectionID");
                    HiddenField hinhSectionName = (HiddenField)e.Row.Cells[0].FindControl("hinhSectionName");
                    chkSection.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONLABEL"));
                    hinhSectionID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONID"));
                    hinhSectionName.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME"));
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : RerunRules
        Description   : This Method is used to format the selected otpions to run the rules and post it to queue
        Author        : R.SaravanaPerumal
        Arguments     : Trial Name, Login ID, intsiteOrSubjectFlag, intRuleFlag, strSubjectORSiteID, strSelectedSections
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool RerunRules(string pstrTrialName, string pstrLoginID, int intsiteOrSubjectFlag, int intRuleFlag, string strSubjectORSiteID, string strSelectedSections)
        {
            DataTable dtblSubject = null;
            DataTable dtblVisitSection = null;
            DataTable dtblCrfdata = null;
            DBHelper objDBHelper = null;
            StringBuilder strQryBuilder = null;
            StringBuilder strMessage = null;
            StringBuilder strSQL = null;
            StringBuilder strMessageQ = null;
            User objUser = null;
            try
            {
                objUser = new User();
                strQryBuilder = new StringBuilder();
                strMessage = new StringBuilder();
                strSQL = new StringBuilder();
                strMessageQ = new StringBuilder();
                objDBHelper = new DBHelper(pstrTrialName);
                if (strSubjectORSiteID != "")
                {
                    strSubjectORSiteID = strSubjectORSiteID.Trim(' ');
                }
                if (intsiteOrSubjectFlag == 0)
                {
                    
                    string strSiteID = objUser.GetUserSiteIds(pstrTrialName, pstrLoginID);
                    strQryBuilder.Append("SELECT CRFOBJECTID,SUBJECTID,SCREENINGID FROM CRFDATA WHERE ((SUBJECTID IS NOT NULL AND (SUBJECTID = '");
                    strQryBuilder.Append(strSubjectORSiteID);
                    strQryBuilder.Append("') ) OR (SUBJECTID IS NULL AND (SCREENINGID = '");
                    strQryBuilder.Append(strSubjectORSiteID);
                    strQryBuilder.Append("')))");
                    strQryBuilder.Append(" AND LOCKSTATUS <> 'L'");
                    if(strSiteID != "-10000")
                    {
                        strQryBuilder.Append(" AND SITEID IN (");
                        strQryBuilder.Append(strSiteID);
                        strQryBuilder.Append(")");
                    }
                                        
                    dtblSubject = new DataTable();
                    dtblSubject = objDBHelper.FillDataTable(strQryBuilder.ToString());
                    strQryBuilder.Length = 0;
                    if (dtblSubject.Rows.Count == 0)
                    {
                        return true;
                    }
                    if (dtblSubject.Rows.Count == 1)
                    {
                        string strCrfObjectID = dtblSubject.Rows[0]["CRFOBJECTID"].ToString();
                        strQryBuilder.Append("SELECT VISITID, SECTIONID FROM CRFVISITSECTIONS WHERE CRFOBJECTID = " + strCrfObjectID + " AND LOCKSTATUS <> 'L' AND STATUS IN ('I','C')");
                        if (strSelectedSections != "")
                        {
                            strQryBuilder.Append(" AND SECTIONID IN (" + strSelectedSections + ") ");
                        }

                        dtblVisitSection = new DataTable();
                        dtblVisitSection = objDBHelper.FillDataTable(strQryBuilder.ToString());
                        strQryBuilder = null;

                        foreach (DataRow dRow in dtblVisitSection.Rows)
                        {
                            strMessage.Append(strCrfObjectID + ";");
                            strMessage.Append(pstrTrialName + ";");
                            strMessage.Append(dRow["VISITID"].ToString() + ";");
                            strMessage.Append(dRow["SECTIONID"].ToString());
                            if (intRuleFlag == 0)
                            {
                                strMessage.Append(";0;4");
                            }
                            else if (intRuleFlag == 6)
                            {
                                strMessage.Append(";0;6");
                            }
                            else
                            {
                                strMessage.Append(";0;3");
                            }
                            NotifyEvent(pstrTrialName, 1000, strMessage.ToString());
                            strMessage.Length = 0;
                        }
                        strMessage = null;


                    }
                }
                else
                {

                    strSQL.Append("SELECT  A.CRFOBJECTID,  B.VISITID, B.SECTIONID ");
                    strSQL.Append(" FROM CRFVISITSECTIONS B, CRFDATA A,  SITE C");
                    strSQL.Append(" WHERE  A.CRFOBJECTID = B.CRFOBJECTID AND A.LOCKSTATUS <> 'L' AND B.LOCKSTATUS <> 'L' AND B.STATUS IN ('C','I') AND ");
                    strSQL.Append("  A.SITEID = C.SITEID ");
                    if (strSubjectORSiteID != string.Empty)
                    {
                        strSubjectORSiteID = strSubjectORSiteID.Insert(0, "'");
                        strSubjectORSiteID = strSubjectORSiteID.Insert(strSubjectORSiteID.Length, "'").Replace(",", "','");
                        strSQL.Append(" AND  C.SITEIDENTIFIER IN (" + strSubjectORSiteID + ")");
                    }
                    if (strSelectedSections != "")
                    {
                        strSQL.Append(" AND B.SECTIONID IN (" + strSelectedSections + ") ");
                    }

                    dtblCrfdata = new DataTable();
                    dtblCrfdata = objDBHelper.FillDataTable(strSQL.ToString());
                    strSQL = null;
                    if (dtblCrfdata.Rows.Count == 0)
                    {
                        return true;
                    }

                    foreach (DataRow dRow in dtblCrfdata.Rows)
                    {
                        strMessageQ.Append(dRow["CRFOBJECTID"].ToString() + ";");
                        strMessageQ.Append(pstrTrialName + ";");
                        strMessageQ.Append(dRow["VISITID"].ToString() + ";");
                        strMessageQ.Append(dRow["SECTIONID"].ToString());
                        if (intRuleFlag == 0)
                        {
                            strMessageQ.Append(";0;4");
                        }
                        else if (intRuleFlag == 6)
                        {
                            strMessageQ.Append(";0;6");
                        }
                        else
                        {
                            strMessageQ.Append(";0;3");
                        }
                        NotifyEvent(pstrTrialName, 1000, strMessageQ.ToString());
                        strMessageQ.Length = 0;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                strMessageQ = null;
                strQryBuilder = null;
                strMessage = null;
                strSQL = null;
                AccLogHandler.LogException(pstrTrialName, ex);
                return false;
            }
            finally
            {
                if (strMessageQ != null)
                {
                    strMessageQ = null;
                }
                if (strQryBuilder != null)
                {
                    strQryBuilder = null;
                }
                if (strMessage != null)
                {
                    strMessage = null;
                }
                if (strSQL != null)
                {
                    strSQL = null;
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objUser != null)
                {
                    objUser = null;
                }
                if (dtblCrfdata != null)
                {
                    dtblCrfdata.Dispose();
                }
                if (dtblSubject != null)
                {
                    dtblSubject.Dispose();
                }
                if (dtblVisitSection != null)
                {
                    dtblVisitSection.Dispose();
                }
            }
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
          Function Name : NotifyEvent
          Description   : This Method is used to post the message to event notifier
          Author        : R.SaravanaPerumal
          Arguments     : Trial Name,Login ID, Site Type
          Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */

        private void NotifyEvent(string pstrTrialName, int pintEventID, string pstrFormat)
        {
            string strBuffer = string.Empty;
            EventNotifier objEventNotifier = null;
            try
            {
                objEventNotifier = new EventNotifier();
                strBuffer = pintEventID + ";" + "EDITCHECKS" + ";" + pstrFormat;
                objEventNotifier.PostMessage(pstrTrialName, QueueName.EventQueue, strBuffer);
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            finally
            {
                if (objEventNotifier != null)
                {
                    objEventNotifier = null;
                }
            }

        }

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            int intSiteORSubjectFlag = -1;
            int intRuleFlag = -1;
            string strSubjectORSiteID = string.Empty;
            string strSelectedSections = string.Empty;
            bool blnStatus = false;
            try
            {
                if (radRunRulesForOne.Checked == true)
                {
                    intSiteORSubjectFlag = 0;
                    strSubjectORSiteID = txtSubjectID.Text.ToString();
                }
                else if (radRunRulesForAll.Checked == true)
                {
                    intSiteORSubjectFlag = 1;
                    strSubjectORSiteID = txtSiteID.Text.ToString();
                }

                if (radRunallrules.Checked == true)
                {
                    intRuleFlag = 0;
                }
                else if (radDonNot.Checked == true)
                {
                    intRuleFlag = 3;
                }
                else if (radRerun.Checked == true)
                {
                    intRuleFlag = 6;
                }

                if (radRunRuleForSelect.Checked == true)
                {
                    for (int count = 0; count < dbgSectionList.Rows.Count; count++)
                    {
                        if (((CheckBox)dbgSectionList.Rows[count].FindControl("chkSection")).Checked)
                        {
                            HiddenField hinhSectionID = (HiddenField)dbgSectionList.Rows[count].FindControl("hinhSectionID");
                            if (strSelectedSections == "")
                                strSelectedSections = hinhSectionID.Value;
                            else
                                strSelectedSections = strSelectedSections + "," + hinhSectionID.Value;
                        }

                    }
                }

                blnStatus = RerunRules(strTrialName, strLoginID, intSiteORSubjectFlag, intRuleFlag, strSubjectORSiteID, strSelectedSections);

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if(blnStatus)
                    Server.Transfer("SubjectList.aspx?PageSelected=SubjectList");
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("SubjectList.aspx?PageSelected=SubjectList");
        }

        protected void cmdShowRules_Click(object sender, EventArgs e)
        {
            Server.Transfer("ShowRules.aspx");
        }
  
    }
}