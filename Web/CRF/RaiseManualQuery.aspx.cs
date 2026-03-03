/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Visits.cs
Type : Business Object 
Description : This class is used to raise manual queries.
Author : Prabhakaran.K 
Copyright : Trianz
Current Version : 0.00
Created on : 1-Aug-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.IO;
using System.Data;

namespace Acceliant.CRF
{
    public partial class RaiseManualQuery : System.Web.UI.Page
    {
        GlobalizationManager objGlobal = null;
        string strResourceDesc = string.Empty;
        string strResourceValue = string.Empty;
        public string strColor = string.Empty;
        public int intCRF_Currentpage = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string strEditRowID = string.Empty;
                string strMRTableName = string.Empty;
                objGlobal = new GlobalizationManager();
                if (Convert.ToString(Session["LoginID"]) == string.Empty && Convert.ToString(Session["TrialName"]) == string.Empty)
                {
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), Guid.NewGuid().ToString(), "window.parent.location.href='../Portal/SessionExpiry.aspx';", true);
                    return;
                }
                if (!IsPostBack)
                {

                    ViewState["LOGINID"] = Session["LoginID"];
                    ViewState["TRIALNAME"] = Session["TrialName"];
                    ViewState["LANGUAGE"] = Session["Language"];
                    ViewState["ROLEID"] = Session["RoleID"];

                    strColor = Session["COLOR"].ToString();

                    //Validate Session
                    CoreLibrary.Login objLogin = new CoreLibrary.Login();
                    bool blnStatus = false;
                    blnStatus = objLogin.ValidateSession(ViewState["TRIALNAME"].ToString(), ViewState["LOGINID"].ToString(), Session["SESSIONID"].ToString());
                    if (!blnStatus)
                    {
                        Session["TranID"] = "CTP004";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + ViewState["TRIALNAME"].ToString() + "');", true);
                        return;
                    }

                    ViewState["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"];
                    ViewState["SECTIONID"] = Request.QueryString["SECTIONID"];
                    ViewState["VISITID"] = Request.QueryString["VISITID"];
                    ViewState["FIELDID"] = Request.QueryString["FIELDID"];
                    ViewState["MRROWID"] = Request.QueryString["MRROWID"];

                    if (Request.QueryString["TRANID"] != null)
                    {
                        CheckTranID(Request.QueryString["TRANID"].ToString());
                    }
                    else
                    {
                        Localization();

                        GetFieldInfo();
                        strResourceValue = objGlobal.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_SUBCHANGEDATA_ALRT_P_I", ref strResourceDesc);
                        //cmdSubmit.Attributes.Add("onclick", "return SubmitManualQuery('" + txtReason.ClientID + "','" + strResourceValue + "');");
                    }
                }
                else
                {
                    if (Session["REMEMBERPAGE"] != null)
                    {
                        if (Convert.ToString(Session["REMEMBERPAGE"]).Equals("YES") && Session["CRFCURRPAGE_PB"] != null)
                        {
                            
                                if (!Int32.TryParse(Convert.ToString(Session["CRFCURRPAGE_PB"]), out intCRF_Currentpage))
                                {
                                    intCRF_Currentpage = 1;
                                }

                        }
                    }
                }
            }
            catch(Exception exPageLoad)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(),exPageLoad);
            }
        }

        private void CheckTranID(string pstrTranID)
        {
            try
            {
                string strAlertMessage = string.Empty;
                switch (pstrTranID)
                {
                    case "CT001":
                        Session["CRFOBJECTID"] = ViewState["CRFOBJECTID"].ToString();
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ClosePage('" + ViewState["CRFOBJECTID"].ToString() + "'," +
                                                           "'" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "')", true);
                        break;
                }
            }
            catch(Exception ExCheckTranID)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExCheckTranID);
            }
        }

        private void Localization()
        {
            string[] arrResourcelabels = { "RES_BTN_SUBMIT", "RES_LBL_RAISEQUERY", "RES_MSG_COMMENTSAREMANDATORY", "RES_MSG_SUMMARYHEADING", "RES_LBL_RADIOYES", "RES_LBL_RADIONO", "RES_LBL_QCHK_APPR", "RES_LBL_RAISQRY_QRYDESC", "RES_MSG_SUBCHANGEDATA_ALRT_P_I" };
            try
            {
                DataTable dtblResources = objGlobal.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), arrResourcelabels);
                cmdSubmit.Text = dtblResources.Select("RESOURCEID = 'RES_BTN_SUBMIT'")[0][1].ToString();
                lblHeader.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_RAISEQUERY'")[0][1].ToString();
                hinhUserCommentsErrMsg.Value = dtblResources.Select("RESOURCEID = 'RES_MSG_COMMENTSAREMANDATORY'")[0][1].ToString() + "|" + dtblResources.Select("RESOURCEID = 'RES_MSG_SUBCHANGEDATA_ALRT_P_I'")[0][1].ToString();
                vsumUser.HeaderText = dtblResources.Select("RESOURCEID = 'RES_MSG_SUMMARYHEADING'")[0][1].ToString();
                rdlApprovalRequired.Items[0].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_RADIOYES'")[0][1].ToString();
                rdlApprovalRequired.Items[1].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_RADIONO'")[0][1].ToString();
                lblApprovalRequired.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_QCHK_APPR'")[0][1].ToString();
                lblDescription.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_RAISQRY_QRYDESC'")[0][1].ToString();
            }
            catch (Exception exLocalization)
            {
                throw exLocalization;
            }
        }

        private void GetFieldInfo()
        {
            try
            {
                Subject objSubject = new Subject();
                FieldManagement objFldMgmt = new FieldManagement();
                string[] strarrFieldIDs = ViewState["FIELDID"].ToString().Split(',');
                string strVersionID = objSubject.GetSubjectVersion(ViewState["TRIALNAME"].ToString(),ViewState["CRFOBJECTID"].ToString());
                ViewState["VERSIONID"] = strVersionID;
                string strFieldLabel = string.Empty;
                foreach (string strFieldId in strarrFieldIDs)
                {
                    strFieldLabel += objFldMgmt.GetFieldLabelForFieldID(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), strFieldId,
                                                        strVersionID) + "," ;
                }
                lblFieldLabel.Text = strFieldLabel.TrimEnd(',');
            }
            catch (Exception ExGetFieldInfo)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExGetFieldInfo);
            }
        }

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                Query objQuery = new Query(rdlApprovalRequired.SelectedValue.ToString().Trim());
                string strFieldValue = string.Empty;
                string lstrFieldIDs = string.Empty;
                string lstrSelectQuery = string.Empty;
                string lstroldvalue = string.Empty;
                lstrFieldIDs = ViewState["FIELDID"].ToString();
                string lstrSectionName = string.Empty;
                string lstrFldName = string.Empty;
                SectionManagement objSecMgmt = new SectionManagement();
                string strMRTableID = string.Empty;
                string strMRETableName = string.Empty;
                FieldManagement objFieldMgmt = new FieldManagement();
                DBHelper pobjDBHelper = new DBHelper();
                pobjDBHelper = new DBHelper(ViewState["TRIALNAME"].ToString(), SchemaName.TRIAL);
                string lstrControlType = objFieldMgmt.GetControlTypeForFieldID(Convert.ToString(ViewState["TRIALNAME"]), Convert.ToInt32(ViewState["SECTIONID"]), Convert.ToString(ViewState["FIELDID"]), Convert.ToInt32(ViewState["VERSIONID"]));
                if (Convert.ToInt32(ViewState["MRROWID"]) == 0)
                {                   
                    string lstrFieldID = string.Empty;
                    if (lstrControlType.ToUpper() == "IMAGEMAP")
                    {
                        DataTable ldtblField = new DataTable();
                        objFieldMgmt.GetImageFieldInfo(Convert.ToString(ViewState["TRIALNAME"]), Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["VERSIONID"]), ref ldtblField);
                        lstrFieldIDs = string.Empty;
                        for (int lintFieldLoop = 0; lintFieldLoop < ldtblField.Rows.Count; lintFieldLoop++)
                        {
                            lstrFieldIDs = lstrFieldIDs + Convert.ToString(ldtblField.Rows[lintFieldLoop]["FIELDID"]) + ",";
                        }
                        lstrFieldIDs = lstrFieldIDs.Trim().TrimEnd(',');
                    }
                }

                if (lstrControlType.ToUpper() != "IMAGEMAP")
                {
                    //To get old value 
                    if (Convert.ToString(ViewState["MRROWID"]) == "0")
                    {
                        //SR table
                        lstrSelectQuery = " SELECT SECTIONNAME FROM ALLSECTIONLIST WHERE SECTIONID = " + Convert.ToString(ViewState["SECTIONID"]);
                        lstrSelectQuery = lstrSelectQuery + " AND VERSIONID = " +  Convert.ToString(ViewState["VERSIONID"]);
                        lstrSectionName = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery));

                        lstrSelectQuery = " SELECT FIELDNAME FROM ALLFIELDLIST WHERE SECTIONID = " + Convert.ToString(ViewState["SECTIONID"]);
                        lstrSelectQuery = lstrSelectQuery + " AND FIELDID = " + lstrFieldIDs;
                        lstrSelectQuery = lstrSelectQuery + " AND VERSIONID = " + Convert.ToString(ViewState["VERSIONID"]);
                        lstrFldName = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery));

                        lstrSelectQuery = " SELECT " + lstrFldName + " FROM CRF_" + lstrSectionName + " WHERE CRFOBJECTID = " + Convert.ToString(ViewState["CRFOBJECTID"]);
                        lstrSelectQuery = lstrSelectQuery + " AND VISITID = " + Convert.ToString(ViewState["VISITID"]);
                        lstroldvalue = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery));
                    }
                    else
                    {
                        //MR table
                        objSecMgmt.GetMRTableNameAndID(ViewState["TRIALNAME"].ToString(), Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["VERSIONID"]), ref strMRETableName, ref strMRTableID);

                        lstrSelectQuery = " SELECT COLUMNNAME FROM  ALLMRTABLECOLUMNDETAILS WHERE TABLEID= " + strMRTableID;
                        lstrSelectQuery = lstrSelectQuery + " AND COLUMNID = " + lstrFieldIDs;
                        lstrSelectQuery = lstrSelectQuery + " AND VERSIONID = " + Convert.ToString(ViewState["VERSIONID"]);
                        lstrFldName = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery));

                        lstrSelectQuery = " SELECT " + lstrFldName + " FROM " + strMRETableName + " WHERE CRFOBJECTID = " + Convert.ToString(ViewState["CRFOBJECTID"]);
                        lstrSelectQuery = lstrSelectQuery + " AND VISITID = " + Convert.ToString(ViewState["VISITID"]);
                        lstrSelectQuery = lstrSelectQuery + " AND ROW_ID = " + Convert.ToString(ViewState["MRROWID"]);
                        lstroldvalue = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery));
                    }


                }
                string strQryDescription = objGlobal.GetResourceLabel(ViewState["LANGUAGE"].ToString(),"RES_MANUAL_QUERYRAISED", ref strResourceDesc);
                objQuery.RaiseManualQuery(ViewState["TRIALNAME"].ToString(), ViewState["LOGINID"].ToString(),ViewState["ROLEID"].ToString(),
                                          ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                          ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), lstrFieldIDs,
                                          strQryDescription, txtReason.Text.Trim(),
                                          ViewState["MRROWID"].ToString(), lstroldvalue, null, null);
                //Server.Transfer("RaiseManualQuery.aspx?TRANID=CT001&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&VISITID=" + ViewState["VISITID"].ToString() + "&SECTIONID=" + ViewState["SECTIONID"].ToString());
                Session["CRFOBJECTID"] = ViewState["CRFOBJECTID"].ToString();
                if(intCRF_Currentpage != 0)
                    UpdateCurrentPageForMRE();
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), Guid.NewGuid().ToString(), "ClosePage('" + ViewState["CRFOBJECTID"].ToString() + "'," +
                                                   "'" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "')", true);
            }
            catch (Exception ExGetFieldInfo)
            {
                AccLogHandler.LogMessage(ViewState["TRIALNAME"].ToString(), ExGetFieldInfo.Message);
            }
        }

        private void UpdateCurrentPageForMRE()
        {
            IDbTransaction objTrans = null;
            IDbConnection objConn = null;
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                DBHelper objDBHelper = new DBHelper(ViewState["TRIALNAME"].ToString(), SchemaName.TRIAL);
                objConn = objDBHelper.GetConnObject();
                objSecMgmt.UpdateCurrentPage(ViewState["TRIALNAME"].ToString(), Convert.ToString(intCRF_Currentpage), Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]), objDBHelper, objTrans);
            }
            catch (Exception ex)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ex);
            }

        }
    }
}