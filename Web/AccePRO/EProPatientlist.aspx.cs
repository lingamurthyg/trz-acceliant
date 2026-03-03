/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AccePRO
File Name : EProPatientlist.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the EPro Patient list
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 14-Feb-2013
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
using System.Data;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using EProCommonLib;

namespace Acceliant.AccePRO
{
    public partial class EProPatientlist : System.Web.UI.Page
    {
        EProCommon objEProCommon;
        DataTable dt = new DataTable();
        string strColumnValue = string.Empty;
        public string strTitlePatientList = string.Empty;
        public string strlblPatientList = string.Empty;
        public string stralertNumValMob = string.Empty;
        public string stralertAlphaFirName = string.Empty;
        public string stralertAlphaLastName = string.Empty;
        public string stralertAlphaNumAdd = string.Empty;
        public string stralertAlphaCity = string.Empty;
        public string stralertAlphaState = string.Empty;
        public string stralertAlphaNumSite = string.Empty;
        public string stralertAlphaNumSSN = string.Empty;
        string strEproSiteName = string.Empty;
        string strHeaderFirstName = string.Empty;
        string strLanguage = string.Empty;
        private int intTotalRecords = 0;
        int intCurrentPage = 1;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        delegate void DelMethodWithParam(int strParam);

        protected void Page_Load(object sender, EventArgs e)
        {
            intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
            DelMethodWithParam delParam = new DelMethodWithParam(LoadPatientDetails);
            //Set method reference to a user control delegate
            this.ctlCustomPaging.PageMethodWithParamRef = delParam;
            ctlCustomPaging.intRecPerPage = intRecPerPage;
            strLanguage = Convert.ToString(Session["Language"]);
            Localization();
            if (!IsPostBack || hdnRefreshFlag.Value == "1")
            {
                try
                {
                    hdnRefreshFlag.Value = "0";
                    ViewState["TRIALNAME"] = Convert.ToString(Session["TrialName"]);
                    ViewState["LOGINID"] = Convert.ToString(Session["LoginID"]);
                    ViewState["SESSIONID"] = Convert.ToString(Session["SESSIONID"]);
                    ViewState["TRANID"] = Request.QueryString["TranID"];
                    ViewState["AdditionalWhereCondition"] = "";
                    ViewState["SortExpression"] = "STATUS DESC";
                    LoadPatientDetails(1);
                    dbgEproList.Attributes["SortExpression"] = "STATUS DESC,";
                }
                catch (Exception ExPageLoad)
                {
                    lblMessage.Text = Convert.ToString(ViewState["RES_MSG_ERRFETCHINGPATIENT"]) + ExPageLoad.Message;
                    AccLogHandler.LogException(Convert.ToString(ViewState["TRIALNAME"]), ExPageLoad);
                }
            }           
        }

        public void Localization()
        {
            string lstrResourceDesc = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                this.Page.Title = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROPATIENTLIST", ref lstrResourceDesc);
                ViewState["RES_LBL_EPATIENTLIST"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPATIENTLIST", ref lstrResourceDesc);
                stralertNumValMob = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PLENTERNUMVALINMOB", ref lstrResourceDesc); 
                stralertAlphaFirName = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ALPHABETSINFIRSTNAME", ref lstrResourceDesc); 
                stralertAlphaLastName = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ALPHABETSINLASTNAME", ref lstrResourceDesc); 
                stralertAlphaNumAdd = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ALPHANUMINADDRESS", ref lstrResourceDesc); 
                stralertAlphaCity = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ALPHABETSINCITYFIL", ref lstrResourceDesc); 
                stralertAlphaState = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ALPHABETSINSTATEFIL", ref lstrResourceDesc); 
                stralertAlphaNumSite = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ALPHANUMINSITENAME", ref lstrResourceDesc); 
                stralertAlphaNumSSN = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PLENTERNUMVALINSSN", ref lstrResourceDesc); 
                ViewState["EntriesFound"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ENTRIESFOUNDCOLON", ref lstrResourceDesc);
                //txtFirstName.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_FIRSTNAME", ref lstrResourceDesc); 
                //txtLastName.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_LASTNAME", ref lstrResourceDesc); 
                //txtAddress.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ADDRESS", ref lstrResourceDesc);
                //txtCity.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CITY", ref lstrResourceDesc); 
                //txtState.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSTATE", ref lstrResourceDesc); 
                //txtMobile.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MOBILE", ref lstrResourceDesc); 
                //txtSSN.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSSN", ref lstrResourceDesc); 
                //txtSitename.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SITENAME", ref lstrResourceDesc); 
                cmdFilter.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_FILTER", ref lstrResourceDesc); 
                cmdReset.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RESET", ref lstrResourceDesc); 
                strHeaderFirstName = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RPTFIRSTNAME", ref lstrResourceDesc); 
                ViewState["RejectMsg"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_EPROREJECTPATIENT", ref lstrResourceDesc); 

                ViewState["RES_MSG_ERRFETCHINGPATIENT"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_ERRFETCHINGPATIENT", ref lstrResourceDesc);
                ViewState["RES_MSG_ERRORREJECTINGPAT"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_ERRFETCHINGPATIENT", ref lstrResourceDesc);
                ViewState["RES_MSG_NODETAILSFOUND"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_NODETAILSFOUND", ref lstrResourceDesc);
                ViewState["RES_LBL_RPTFIRSTNAME"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RPTFIRSTNAME", ref lstrResourceDesc);
                ViewState["RES_LBL_LASTNAME"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_LASTNAME", ref lstrResourceDesc);
                ViewState["RES_LBL_ADDRESS"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ADDRESS", ref lstrResourceDesc);
                ViewState["RES_LBL_CITY"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CITY", ref lstrResourceDesc);
                ViewState["RES_LBL_EPROSTATE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSTATE", ref lstrResourceDesc);
                ViewState["RES_LBL_MOBILE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MOBILE", ref lstrResourceDesc);
                ViewState["RES_LBL_EPROSSN"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSSN", ref lstrResourceDesc);
                ViewState["RES_LBL_SITENAME"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SITENAME", ref lstrResourceDesc);
                ViewState["RES_LBL_ACCEPTREJECT"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ACCEPTREJECT", ref lstrResourceDesc);
                ViewState["RES_LBL_ACCEPT"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ACCEPT", ref lstrResourceDesc);
                ViewState["RES_BTN_REJECT"] = objGlobalization.GetResourceLabel(strLanguage, "RES_BTN_REJECT", ref lstrResourceDesc);
                ViewState["RES_LBL_ACCEPTED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ACCEPTED", ref lstrResourceDesc);
                ViewState["RES_LBL_REJECTED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_REJECTED", ref lstrResourceDesc);
                ViewState["RES_LBL_ERRFETCHINGPATIENTDETAIL"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ERRFETCHINGPATIENTDETAIL", ref lstrResourceDesc);
                ViewState["MsgFilterNoSpecialChars"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_FILTERNOSPECIALCHARS", ref lstrResourceDesc); 
                dbgEproList.EmptyDataText = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SEARCHCRITERIANOTFOUND", ref lstrResourceDesc);
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(Convert.ToString(ViewState["TRIALNAME"]), ExLocalization);
            }
        }

        private void LoadPatientDetails(int pIntCurrentPage)
        {
            try
            {
                lblMessage.Text = string.Empty;
                string strError = "";
                objEProCommon = new EProCommon();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                bool retVal = objEProCommon.GetEproPatientList(Convert.ToString(ViewState["TRIALNAME"]), Convert.ToString(ViewState["LOGINID"]), Convert.ToString(ViewState["AdditionalWhereCondition"]), Convert.ToString(ViewState["SortExpression"]), intStartNum, intEndNum, ref intTotalRecords, ref dt, ref strError);
                if (!retVal)
                {
                    lblMessage.Text = Convert.ToString(ViewState["RES_LBL_ERRFETCHINGPATIENTDETAIL"]) + strError;
                }
                else
                {
                    lblPatientListHeading.Text = Convert.ToString(ViewState["RES_LBL_EPATIENTLIST"]) + " (" + intTotalRecords.ToString() + ")";
                    ctlCustomPaging.intTotalRecords = intTotalRecords;
                    dbgEproList.DataSource = dt;
                    dbgEproList.DataBind();
                }
                dbgEproList.Columns[0].SortExpression = "FirstName";
                dbgEproList.Columns[1].SortExpression = "Lastname";
                dbgEproList.Columns[2].SortExpression = "Address";
                dbgEproList.Columns[3].SortExpression = "City";
                dbgEproList.Columns[4].SortExpression = "State";
                dbgEproList.Columns[5].SortExpression = "Mobile";
                dbgEproList.Columns[6].SortExpression = "SSN";
                dbgEproList.Columns[7].SortExpression = "SITEID";
                dbgEproList.Columns[8].SortExpression = "STATUS";
            }
            catch (Exception ex)
            {
                lblMessage.Text = Convert.ToString(ViewState["RES_MSG_ERRORFETCHINGPAT"]) + ex.Message;
            }
        }

        public void GetEmptyRows()
        {
            DataTable dtTemp = new DataTable();
            DataRow drEmptyPatient;
            for (int col = 0; col < dt.Columns.Count; col++)
            {
                dtTemp.Columns.Add(dt.Columns[col].ColumnName);
            }
            drEmptyPatient = dtTemp.NewRow();
            dtTemp.Rows.Add(drEmptyPatient);
            dbgEproList.DataSource = dtTemp;
            dbgEproList.DataBind();
        }

        protected void dbgEproList_RowCreated(object sender, GridViewRowEventArgs e)
        {
        }

        protected void dbgEproList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lkbFirstName = (LinkButton)e.Row.Cells[0].FindControl("lkbFirstName");
                    LinkButton lkbLastName = (LinkButton)e.Row.Cells[1].FindControl("lkbLastName");
                    LinkButton lkbAddress = (LinkButton)e.Row.Cells[2].FindControl("lkbAddress");
                    LinkButton lkbCity = (LinkButton)e.Row.Cells[3].FindControl("lkbCity");
                    LinkButton lkbState = (LinkButton)e.Row.Cells[4].FindControl("lkbState");
                    LinkButton lkbMobile = (LinkButton)e.Row.Cells[5].FindControl("lkbMobile");
                    LinkButton lkbSSN = (LinkButton)e.Row.Cells[6].FindControl("lkbSSN");
                    LinkButton lkbSitename = (LinkButton)e.Row.Cells[7].FindControl("lkbSitename");
                    LinkButton lkbStatus = (LinkButton)e.Row.Cells[8].FindControl("lkbStatus");
                    lkbFirstName.Text = Convert.ToString(ViewState["RES_LBL_RPTFIRSTNAME"]);
                    lkbLastName.Text = Convert.ToString(ViewState["RES_LBL_LASTNAME"]);
                    lkbAddress.Text = Convert.ToString(ViewState["RES_LBL_ADDRESS"]);
                    lkbCity.Text = Convert.ToString(ViewState["RES_LBL_CITY"]);
                    lkbState.Text = Convert.ToString(ViewState["RES_LBL_EPROSTATE"]);
                    lkbMobile.Text = Convert.ToString(ViewState["RES_LBL_MOBILE"]);
                    lkbSSN.Text = Convert.ToString(ViewState["RES_LBL_EPROSSN"]);
                    lkbSitename.Text = Convert.ToString(ViewState["RES_LBL_SITENAME"]);
                    lkbStatus.Text = Convert.ToString(ViewState["RES_LBL_ACCEPTREJECT"]);

                    TextBox txtFirstName = (TextBox)e.Row.Cells[0].FindControl("txtFirstName");
                    TextBox txtLastName = (TextBox)e.Row.Cells[1].FindControl("txtLastName");
                    TextBox txtAddress = (TextBox)e.Row.Cells[2].FindControl("txtAddress");
                    TextBox txtCity = (TextBox)e.Row.Cells[3].FindControl("txtCity");
                    TextBox txtState = (TextBox)e.Row.Cells[4].FindControl("txtState");
                    TextBox txtMobile = (TextBox)e.Row.Cells[5].FindControl("txtMobile");
                    TextBox txtSSN = (TextBox)e.Row.Cells[6].FindControl("txtSSN");
                    TextBox txtSitename = (TextBox)e.Row.Cells[7].FindControl("txtSitename");
                    txtFirstName.Text = Convert.ToString(ViewState["txtFirstName"]);
                    txtLastName.Text = Convert.ToString(ViewState["txtLastName"]);
                    txtAddress.Text = Convert.ToString(ViewState["txtAddress"]);
                    txtCity.Text = Convert.ToString(ViewState["txtCity"]);
                    txtState.Text = Convert.ToString(ViewState["txtState"]);
                    txtMobile.Text = Convert.ToString(ViewState["txtMobile"]);
                    txtSSN.Text = Convert.ToString(ViewState["txtSSN"]);
                    txtSitename.Text = Convert.ToString(ViewState["txtSitename"]);

                    hinhSortFlag.Value = "0";
                    DisplaySortOrderImages(Convert.ToString(ViewState["SortExpression"]), e.Row);
                }

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    int intIncrement = 0;  //This variable is used to divide string into no.of substrings
                    System.Text.StringBuilder strBuild = new System.Text.StringBuilder();
                    string[] strarrColumns = new string[] { "FirstName", "Lastname", "Address", "City", "State" };
                    int[] intarrSplitIndex = new int[] { 15, 20, 27, 20, 20 };
                    int[] intarrColumns = new int[] { 0, 1, 2, 3, 4 };
                    for (int c = 0; c < strarrColumns.Length; c++)
                    {
                        #region "Splitting into sub string"
                        try
                        {
                            intIncrement = Convert.ToInt32(intarrSplitIndex[c]);
                            strBuild.Length = 0;
                            strColumnValue = Convert.ToString(DataBinder.Eval(e.Row.DataItem, Convert.ToString(strarrColumns[c])));
                            if (strColumnValue != string.Empty)
                            {
                                strBuild.Append("<div>");
                                for (int i = 0; i < strColumnValue.Length; i += intIncrement)
                                {
                                    if (intIncrement == strColumnValue.Length)
                                        intIncrement--;
                                    if ((i + intIncrement - 1) > strColumnValue.Length - 1)
                                        strBuild.Append(strColumnValue.Substring(i, strColumnValue.Length - i));
                                    else
                                        strBuild.Append(strColumnValue.Substring(i, intIncrement));

                                    strBuild.Append("<br>");
                                }
                                strBuild.Append("</div>");
                                e.Row.Cells[Convert.ToInt32(intarrColumns[c])].Text = strBuild.ToString();
                            }
                        }
                        catch (Exception ex)
                        {
                            Response.Write(ex.Message);
                        }
                        #endregion "Splitting into sub string"
                    }
                    Label lblMobile = (Label)e.Row.Cells[5].FindControl("lblMobile");
                    Label lblSSN = (Label)e.Row.Cells[6].FindControl("lblSSN");
                    Label lblSitename = (Label)e.Row.Cells[7].FindControl("lblSitename");
                    lblMobile.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Mobile"));
                    lblSSN.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SSN"));
                    lblSitename.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Sitename"));

                    Label lblPatientID = (Label)e.Row.Cells[8].FindControl("lblPatientID");
                    string strQueryString = "TRANID=" + Convert.ToString(ViewState["TRANID"]) + "&" +
                                            "PATIENTID=" + lblPatientID.Text.Trim() + "&SiteType=E";

                    Button btnAccept = (Button)e.Row.Cells[8].FindControl("btnAccept");
                    btnAccept.Attributes.Add("onclick", "javascript:return OpenCreateSubjectWindow('" + strQueryString + "');");

                    Button btnReject = (Button)e.Row.Cells[8].FindControl("btnReject");
                    btnReject.Attributes.Add("onclick", "return window.confirm('" + Convert.ToString(ViewState["RejectMsg"]) + "');");

                    ImageButton imgBtn = (ImageButton)e.Row.Cells[8].FindControl("imgPatientDet");
                    imgBtn.Attributes.Add("onclick", "javascript:return showPatientDet('" + strQueryString + "')");
                    Label lblRejected = (Label)e.Row.Cells[8].FindControl("lblReject");
                    if (lblPatientID.Text.Trim() == string.Empty)
                    {
                        imgBtn.Visible = false;
                        lblRejected.Visible = false;
                        lblRejected.Text = string.Empty;
                    }
                    btnAccept.Text = Convert.ToString(ViewState["RES_LBL_ACCEPT"]);
                    btnReject.Text = Convert.ToString(ViewState["RES_BTN_REJECT"]);
                    Label lblStatus = (Label)e.Row.Cells[8].FindControl("lblStatus");

                    if (lblStatus.Text.Trim() != "2")
                    {
                        btnAccept.Visible = false;
                        btnReject.Visible = false;

                        Label lblReject = (Label)e.Row.Cells[8].FindControl("lblReject");
                        lblReject.Visible = true;

                        if (lblStatus.Text.Trim() == "1")
                        {
                            lblReject.ForeColor = System.Drawing.Color.Green;
                            lblReject.Text = Convert.ToString(ViewState["RES_LBL_ACCEPTED"]);
                        }
                        if (lblStatus.Text.Trim() == "0")
                        {
                            lblReject.ForeColor = System.Drawing.Color.Red;
                            lblReject.Text = Convert.ToString(ViewState["RES_LBL_REJECTED"]);
                        }
                    }
                }
            }
            catch (Exception ExdbgerolistRowDataBound)
            {
                AccLogHandler.LogException(Convert.ToString(ViewState["TRIALNAME"]), ExdbgerolistRowDataBound);
            }
        }

        protected void dbgEproList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string strError = string.Empty;
            objEProCommon = new EProCommon();
            if (e.CommandName.Equals("REJECT"))
            {
                bool retVal = objEProCommon.UpdateEProPatientStatus(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(e.CommandArgument), 0, ref strError);
                if (!retVal)
                    lblMessage.Text = Convert.ToString(ViewState["RES_MSG_ERRORREJECTINGPAT"]) + strError;
                LoadPatientDetails(Convert.ToInt32(ViewState["intCurrentPage"]));
            }
        }

        protected void dbgEproList_RowUpdating(object sender, GridViewUpdateEventArgs e) { }

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            FilterString();
        }

        public void FilterString()
        {
            string strFilter = string.Empty;
            string strConnection = string.Empty;
            string strSiteID = string.Empty;
            string strFinal = string.Empty;
            DBHelper objDBHelper = new DBHelper(Convert.ToString(ViewState["TRIALNAME"]));
            try
            {
                GridViewRow gvRow = dbgEproList.HeaderRow;
                if (gvRow != null)
                {
                    TextBox txtFirstName = (TextBox)gvRow.Cells[0].FindControl("txtFirstName");
                    TextBox txtLastName = (TextBox)gvRow.Cells[1].FindControl("txtLastName");
                    TextBox txtAddress = (TextBox)gvRow.Cells[2].FindControl("txtAddress");
                    TextBox txtCity = (TextBox)gvRow.Cells[3].FindControl("txtCity");
                    TextBox txtState = (TextBox)gvRow.Cells[4].FindControl("txtState");
                    TextBox txtMobile = (TextBox)gvRow.Cells[5].FindControl("txtMobile");
                    TextBox txtSSN = (TextBox)gvRow.Cells[6].FindControl("txtSSN");
                    TextBox txtSitename = (TextBox)gvRow.Cells[7].FindControl("txtSitename");
                    if (!txtFirstName.Text.Trim().Equals(""))
                    {
                        strFinal = txtFirstName.Text.Trim().ToUpper();
                        if (strFinal.IndexOf("*") > 0)
                        {
                            strFinal = strFinal.Substring(0, (strFinal.Length - 1));
                            strFilter += " UPPER(EP.FIRSTNAME) LIKE '" + strFinal + "%' AND ";
                        }
                        else
                        {
                            strFilter += " UPPER(EP.FIRSTNAME) LIKE '" + strFinal + "' AND ";
                        }
                    }
                    if (!txtLastName.Text.Trim().Equals(""))
                    {
                        strFinal = txtLastName.Text.Trim().ToUpper();
                        if (strFinal.IndexOf("*") > 0)
                        {
                            strFinal = strFinal.Substring(0, (strFinal.Length - 1));
                            strFilter += " UPPER(EP.LASTNAME) LIKE '" + strFinal + "%' AND ";
                        }
                        else
                        {
                            strFilter += " UPPER(EP.LASTNAME) LIKE '" + strFinal + "' AND ";
                        }
                    }
                    if (!txtAddress.Text.Trim().Equals(""))
                    {
                        strFinal = txtAddress.Text.Trim().ToUpper();
                        if (strFinal.IndexOf("*") > 0)
                        {
                            strFinal = strFinal.Substring(0, (strFinal.Length - 1));
                            strFilter += " UPPER(EP.ADDRESS) LIKE '" + strFinal + "%' AND ";
                        }
                        else
                        {
                            strFilter += " UPPER(EP.ADDRESS) LIKE '" + strFinal + "' AND ";
                        }
                    }
                    if (!txtCity.Text.Trim().Equals(""))
                    {
                        strFinal = txtCity.Text.Trim().ToUpper();
                        if (strFinal.IndexOf("*") > 0)
                        {
                            strFinal = strFinal.Substring(0, (strFinal.Length - 1));
                            strFilter += " UPPER(EP.CITY) LIKE '" + strFinal + "%' AND ";
                        }
                        else
                        {
                            strFilter += " UPPER(EP.CITY) LIKE '" + strFinal + "' AND ";
                        }
                    }
                    if (!txtState.Text.Trim().Equals(""))
                    {
                        strFinal = txtState.Text.Trim().ToUpper();
                        if (strFinal.IndexOf("*") > 0)
                        {
                            strFinal = strFinal.Substring(0, (strFinal.Length - 1));
                            strFilter += " UPPER(EP.STATE) LIKE '" + strFinal + "%' AND ";
                        }
                        else
                        {
                            strFilter += " UPPER(EP.STATE) LIKE '" + strFinal + "' AND ";
                        }
                    }
                    if (!txtMobile.Text.Trim().Equals(""))
                    {
                        strFinal = txtMobile.Text.Trim().ToUpper();
                        if (strFinal.IndexOf("*") > 0)
                        {
                            strFinal = strFinal.Substring(0, (strFinal.Length - 1));
                            strFilter += " UPPER(EP.MOBILE) LIKE '" + strFinal + "%' AND ";
                        }
                        else
                        {
                            strFilter += " UPPER(EP.MOBILE) LIKE '" + strFinal + "' AND ";
                        }

                    }
                    if (!txtSSN.Text.Trim().Equals(""))
                    {
                        strFinal = txtSSN.Text.Trim().ToUpper();
                        if (strFinal.IndexOf("*") > 0)
                        {
                            strFinal = strFinal.Substring(0, (strFinal.Length - 1));
                            strFilter += " UPPER(EP.SSN) LIKE '" + strFinal + "%' AND ";
                        }
                        else
                        {
                            strFilter += " UPPER(EP.SSN) LIKE '" + strFinal + "' AND ";
                        }

                    }
                    if (!txtSitename.Text.Trim().Equals(""))
                    {
                        string strQuery = "SELECT SITEID FROM SITE WHERE UPPER(SITEIDENTIFIER) = '" + txtSitename.Text.Trim().ToUpper() + "'";
                        strSiteID = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
                        strFinal = txtSitename.Text.Trim().ToUpper();
                        if (strFinal.IndexOf("*") > 0)
                        {
                            strFilter += " UPPER(EP.SITEID) LIKE '" + strSiteID + "%' AND ";
                        }
                        else
                        {
                            strFilter += " UPPER(EP.SITEID) LIKE '" + strSiteID + "' AND ";
                        }
                    }
                    ViewState["txtFirstName"] = txtFirstName.Text.Trim();
                    ViewState["txtLastName"] = txtLastName.Text.Trim();
                    ViewState["txtAddress"] = txtAddress.Text.Trim();
                    ViewState["txtCity"] = txtCity.Text.Trim();
                    ViewState["txtState"] = txtState.Text.Trim();
                    ViewState["txtMobile"] = txtMobile.Text.Trim();
                    ViewState["txtSSN"] = txtSSN.Text.Trim();
                    ViewState["txtSitename"] = txtSitename.Text.Trim();
                }
                objDBHelper = null;
                ViewState["AdditionalWhereCondition"] = strFilter;
                LoadPatientDetails(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch
            {
                objDBHelper = null;
            }
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            GridViewRow gvRow = dbgEproList.HeaderRow;
            if (gvRow != null)
            {
                ViewState["txtFirstName"] = string.Empty;
                ViewState["txtLastName"] = string.Empty;
                ViewState["txtAddress"] = string.Empty;
                ViewState["txtCity"] = string.Empty;
                ViewState["txtState"] = string.Empty;
                ViewState["txtMobile"] = string.Empty;
                ViewState["txtSSN"] = string.Empty;
                ViewState["txtSitename"] = string.Empty;
            }
            LoadPatientDetails(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }

        protected void btnUserlist_Click(object sender, EventArgs e)
        {
            Server.Transfer("Eprousers.aspx?TRANID=USERS");
        }

        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the user list
        Author : GOWRISHANKAR S
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgEproList, e));
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description : This Method is used to get sort expression for the user list
        Author : GOWRISHANKAR S
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetSortExpression(GridView dbgView, GridViewSortEventArgs e)
        {
            string[] sortColumns = null;
            string sortAttribute = dbgView.Attributes["SortExpression"];
            //Check to See if we have an existing Sort Order already in the Grid.	
            //If so get the Sort Columns into an array
            if (sortAttribute != String.Empty)
            {
                sortColumns = sortAttribute.Split(",".ToCharArray());
            }
            //if User clicked on the columns in the existing sort sequence.
            //Toggle the sort order or remove the column from sort appropriately
            if (sortAttribute.IndexOf(e.SortExpression) > 0 || sortAttribute.StartsWith(e.SortExpression))
                sortAttribute = ModifySortExpression(sortColumns, e.SortExpression);
            else
                sortAttribute = e.SortExpression + " ASC,";
            dbgView.Attributes["SortExpression"] = sortAttribute;
            return sortAttribute;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortedData
        Description : This Method is used to display sorted data for the user list
        Author : GOWRISHANKAR S
        Arguments : pstrSortExpressions
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortedData(string pstrSortExpression)
        {
            ViewState["SortExpression"] = pstrSortExpression.TrimEnd(',');
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            LoadPatientDetails(1);
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description : This Method is used to modify sorted expression for the user list
        Author : GOWRISHANKAR S
        Arguments : string array sortColumns, pstrSortExpressions
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string ModifySortExpression(string[] sortColumns, string pstrSortExpressions)
        {
            string ascSortExpression = String.Concat(pstrSortExpressions, " ASC");
            string descSortExpression = String.Concat(pstrSortExpressions, " DESC");
            for (int i = 0; i < sortColumns.Length; i++)
            {
                if (ascSortExpression.Equals(sortColumns[i]))
                    sortColumns[i] = descSortExpression;
                else if (descSortExpression.Equals(sortColumns[i]))
                    sortColumns[i] = ascSortExpression;
            }
            return String.Join(",", sortColumns).Replace(",,", ",").TrimStart(",".ToCharArray());
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SearchSortExpression
        Description : This Method is used to Search in the sort expression
        Author : GOWRISHANKAR S
        Arguments : string array sortColumns, pstrSortColumn, pstrSortOrder, pintSortOrderNo
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SearchSortExpression(string[] sortColumns, string pstrSortColumn, out string pstrSortOrder, out int pintSortOrderNo)
        {
            pstrSortOrder = "";
            pintSortOrderNo = -1;
            for (int i = 0; i < sortColumns.Length; i++)
            {
                if (sortColumns[i].StartsWith(pstrSortColumn))
                {
                    pintSortOrderNo = i + 1;
                    pstrSortOrder = sortColumns[i].Substring(pstrSortColumn.Length).Trim();
                }
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortOrderImages
        Description : This Method is used to show sorted order image
        Author : GOWRISHANKAR S
        Arguments : pstrSortExpression, gridviewrow
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortOrderImages(string pstrSortExpression, GridViewRow dbgRow)
        {
            string[] sortColumns = pstrSortExpression.Split(',');
            for (int i = 0; i < dbgRow.Cells.Count; i++)
            {
                int indx = 0;
                foreach (Control ctrl in dbgRow.Cells[i].Controls)
                {
                    if (ctrl is LinkButton)
                        break;
                    indx++;
                }
                if (dbgRow.Cells[i].Controls.Count > 0 && dbgRow.Cells[i].Controls[indx] is LinkButton)
                {
                    string sortOrder;
                    int sortOrderNo;
                    string column = ((LinkButton)dbgRow.Cells[i].Controls[indx]).CommandArgument;
                    //((LinkButton)dbgRow.Cells[i].Controls[indx]).CssClass = "LinkStyleBold";
                    SearchSortExpression(sortColumns, column, out sortOrder, out sortOrderNo);
                    if (sortOrderNo > 0)
                    {
                        if (sortOrder.Equals("ASC"))
                        {
                            System.Web.UI.WebControls.Image imgUp = new System.Web.UI.WebControls.Image();
                            imgUp.ImageUrl = "~/images/SortUp.png";
                            Table tbl = new Table();
                            TableRow tblrow = new TableRow();
                            TableCell tblcell = new TableCell();
                            dbgRow.Cells[i].Controls.AddAt(indx + 1, imgUp);
                        }
                        else if (sortOrder.Equals("DESC"))
                        {
                            System.Web.UI.WebControls.Image imgDown = new System.Web.UI.WebControls.Image();
                            imgDown.ImageUrl = "~/images/SortDown.png";
                            dbgRow.Cells[i].Controls.AddAt(indx + 1, imgDown);
                        }
                    }
                }
            }
        }
        #endregion "Sorting Methods"
    }
}