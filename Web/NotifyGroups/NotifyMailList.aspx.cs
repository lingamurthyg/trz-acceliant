/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : NotifyGroups.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the the mail list(Sent/Failed)
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 05-Sep-2012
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
namespace Acceliant.NotifyGroups
{
    public partial class NotifyMailList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strRoleID = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strLanguage = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        string strAllLocalized = string.Empty;
        private int intTotalRecords = 0;
        int intCurrentPage = 1;
        delegate void DelMethodWithParam(int strParam);

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Visible = true;
                lblMessage.Text = string.Empty;
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                Initialize();
                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    ViewState["SortExpression"] = "ERROR_DATETIME ASC";
                    FilterMails();
                    dbgMailList.Attributes["SortExpression"] = "ERROR_DATETIME ASC,";
                }              
            }
            catch (Exception ExMotifyMailListPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExMotifyMailListPageLoad);
            }
        }
        #region "User Defined Functions"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                DelMethodWithParam delParam = new DelMethodWithParam(GetMailList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            DataTable dtblResources = new DataTable();
            int i = 0;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[19];
                strarrResourceId[0] = "RES_LBL_NOTIFMAILLISTPAGETITLE";
                strarrResourceId[1] = "RES_LBL_NOTIFICATIONMAILLOG";
                strarrResourceId[2] = "RES_LBL_MAILLISTTYPE";
                strarrResourceId[3] = "RES_LBL_FILTER";
                strarrResourceId[4] = "RES_BTN_RESENDMAILS";
                strarrResourceId[5] = "RES_LBL_TYPE";
                strarrResourceId[6] = "RES_LBL_SUBJECT";
                strarrResourceId[7] = "RES_LBL_SENT";
                strarrResourceId[8] = "RES_LBL_DATE";
                strarrResourceId[9] = "RES_LBL_ALL";
                strarrResourceId[10] = "RES_LBL_SENT";
                strarrResourceId[11] = "RES_LBL_FAILED";
                strarrResourceId[12] = "RES_LBL_MAILSFOUND";
                strarrResourceId[13] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                strarrResourceId[14] = "RES_LBL_STATUS";
                strarrResourceId[15] = "RES_LBL_NOTIFICATION";
                strarrResourceId[16] = "RES_MSG_PLZSELECTONEMSG";
                strarrResourceId[17] = "RES_LBL_RESET";
                strarrResourceId[18] = "RES_MSG_FILTERNOSPECIALCHARS";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblMailListHeading.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["MailList"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["EntriesFound"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                cmdFilter.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                cmdResendMails.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_TYPE"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SUBJECT"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SENT"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DATE"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["Sent"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["Failed"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["ALL"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["SEND"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["FAILED"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                dbgMailList.EmptyDataText = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_PLZSELECTONEMSG"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();

                string[] strarrWildCardmsgResourceId = { "RES_LBL_WILDCARDSEARCHEX", "RES_LBL_ANASTERIK", "RES_LBL_ALLNOTIFYTYPETRNGWITHAN" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrWildCardmsgResourceId);
                for (i = 0; i < dtblResources.Rows.Count; i++)
                {
                    lblUserNameSearchResult.Text = lblUserNameSearchResult.Text + " " + dtblResources.Rows[i]["RESOURCEVALUE"].ToString();
                }
                lblUserNameSearchResult.Text.Trim();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                dtblResources.Dispose();
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetMailList
        Description : To List selected type mails
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetMailList(int pIntCurrentPage)
        {
            DataTable dtblMail = new DataTable();
            string strResourceDesc = string.Empty;
            try
            {
                NotifyGroup objNotifyGroup = new NotifyGroup();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblMail = objNotifyGroup.GetMailList(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                lblMailListHeading.Text = ViewState["MailList"].ToString() + " (" + intTotalRecords.ToString() + ")";
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgMailList.DataSource = dtblMail;
                dbgMailList.DataBind();
            }
            catch (Exception ExGetMailList)
            {
                AccLogHandler.LogException(strTrialName, ExGetMailList);
            }
            finally
            {
                dtblMail.Dispose();
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterMails
        Description : To filter selected type mails
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterMails()
        {
            strAdditionalWhereCondition = string.Empty;
            string strUserSearchText = string.Empty;
            string strStatus = string.Empty;
            try
            {
                GridViewRow gvRow = dbgMailList.HeaderRow;
                if (gvRow != null)
                {
                TextBox txtNotifyType = (TextBox)gvRow.Cells[1].FindControl("txtNotifyType");
                DropDownList cboMailType = (DropDownList)gvRow.Cells[2].FindControl("cboMailType");
                if (txtNotifyType.Text.Trim() != string.Empty)
                {
                    strUserSearchText = txtNotifyType.Text.Replace('*', '%');
                    strAdditionalWhereCondition = " where upper(NOTIF_TYPE) like upper('" + strUserSearchText + "') ";
                }
                ViewState["txtNotifyType"] = txtNotifyType.Text;
                if (cboMailType.SelectedValue != "A")
                {
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " and NOTIF_SENT_STATUS = '" + cboMailType.SelectedValue + "' ";
                    else
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " WHERE NOTIF_SENT_STATUS = '" + cboMailType.SelectedValue + "' ";
                }
                ViewState["cboMailType"] = cboMailType.SelectedValue;
                }
                ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                GetMailList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch (Exception ExFilterMails)
            {
                AccLogHandler.LogException(strTrialName, ExFilterMails);
            }

        }
        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : Reset
         Description : This Method is used to reset the selection
         Author : GOWRISHANKAR S
         Arguments : N/A
         Returns : N/A
         --------------------------------------------------------------------------------------------------------------------------------
         */
        private void Reset()
        {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            GridViewRow gvRow = dbgMailList.HeaderRow;
            if (gvRow != null)
            {
                TextBox txtNotifyType = (TextBox)gvRow.Cells[1].FindControl("txtNotifyType");
                DropDownList cboMailType = (DropDownList)gvRow.Cells[2].FindControl("cboMailType");
                txtNotifyType.Text = string.Empty;
                cboMailType.SelectedIndex = -1;
                ViewState["txtNotifyType"] = string.Empty;
                ViewState["cboMailType"] = string.Empty;
            }
            GetMailList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ResendMails
        Description : To resend selected type mails
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool ResendMails()
        {
            string strErrMsgId = string.Empty;
            bool blnSend = false;
            string strQuery = string.Empty;
            int intExeucteResult = 0;
            IDataReader drdrMail = null;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strSendStatus = string.Empty;
            bool lblnSelected = false;
            try
            {
                SMTPNotify objSMTPNotify = new SMTPNotify();
                DBHelper objDBHelper = new DBHelper(strTrialName);
                IDbConnection dconMail = objDBHelper.GetConnObject();
                foreach(GridViewRow dbgRow in dbgMailList.Rows)
                {
                    
                    strErrMsgId = ((HiddenField)dbgRow.FindControl("hinhErrorId")).Value;
                    
                    blnSend = ((CheckBox)dbgRow.FindControl("chkSelect")).Checked;
                    if (blnSend)
                    {
                        lblnSelected = true;
                        strQuery = "SELECT NOTIF_SUBJECT, NOTIF_BODY, NOTIF_MAILS FROM NOTIFY_ERR_LOG WHERE NOTIF_ERRID = '" + strErrMsgId + "'";
                        drdrMail = objDBHelper.ExecuteDataReader(strQuery,dconMail);
                        while (drdrMail.Read())
                        {
                            strSendStatus = objSMTPNotify.SendSMTPNotify(drdrMail["NOTIF_MAILS"].ToString(), Convert.ToString(drdrMail["NOTIF_BODY"]), Convert.ToString(drdrMail["NOTIF_SUBJECT"]));
                        }
                        drdrMail.Close();
                        if (strSendStatus.ToUpper() == "SUCCESS")
                        {
                            strQuery = "UPDATE NOTIFY_ERR_LOG SET NOTIF_SENT_STATUS = 'Y' WHERE NOTIF_ERRID = '" + strErrMsgId + "'";
                            intExeucteResult = Convert.ToInt32(objDBHelper.ExecuteNonQuery(strQuery));
                        }
                        strQuery = "INSERT INTO NOTIFY_MAILTRAILS (NOTIF_ERRID, LOGINID, NOTIF_DATETIME) VALUES ('" + strErrMsgId + "', '" + strLoginID;
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery=strQuery+"',to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery=strQuery+"',convert(datetime,'" + strUTCDateTime + "')";
                        strQuery = strQuery + ")";
                        intExeucteResult = Convert.ToInt32(objDBHelper.ExecuteNonQuery(strQuery));
                    } //if (blnSend)
                } //foreach(GridViewRow dbgRow in dbgMailList.Rows)
                if (drdrMail != null)
                {
                    drdrMail.Dispose();
                    drdrMail = null;
                }
                dconMail.Close();
                if (!lblnSelected)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = ViewState["RES_MSG_PLZSELECTONEMSG"].ToString();
                }
                return lblnSelected;
            } //try
            catch (Exception ExResendMails)
            {
                AccLogHandler.LogException(strTrialName, ExResendMails);
                return false;
            }
            finally
            {
            }
        }

        #endregion "User Defined Functions"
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
            DisplaySortedData(GetSortExpression(dbgMailList, e));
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
            GetMailList(1);
            //dviwUserList.Sort = sortExpression;
            //dbgUserList.DataSource = dviwUserList;
            //dbgUserList.DataBind();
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
                if (dbgRow.Cells[i].Controls.Count > indx)
                {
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
        }
        #endregion "Sorting Methods"
        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            try
            {
                FilterMails();
            }
            catch (Exception ExcmdFilterClick)
            {
                AccLogHandler.LogException(strTrialName, ExcmdFilterClick);
            }
            finally
            {
            }
        }
        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }
        protected void dbgMailList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lkbType = (LinkButton)e.Row.Cells[1].FindControl("lkbType");
                    LinkButton lkbStatus = (LinkButton)e.Row.Cells[2].FindControl("lkbStatus");
                    LinkButton lkbSubject = (LinkButton)e.Row.Cells[3].FindControl("lkbSubject");
                    LinkButton lkbSentDate = (LinkButton)e.Row.Cells[4].FindControl("lkbSentDate");
                    lkbType.Text = Convert.ToString(ViewState["RES_LBL_TYPE"]);
                    lkbStatus.Text = Convert.ToString(ViewState["RES_LBL_SENT"]);
                    lkbSubject.Text = Convert.ToString(ViewState["RES_LBL_SUBJECT"]);
                    lkbSentDate.Text = Convert.ToString(ViewState["RES_LBL_DATE"]);
                    TextBox txtNotifyType = (TextBox)e.Row.Cells[1].FindControl("txtNotifyType");
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgMailList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                    DropDownList cboMailType = (DropDownList)e.Row.Cells[2].FindControl("cboMailType");
                    cboMailType.Items.Clear();
                    cboMailType.Items.Add(new ListItem(ViewState["ALL"].ToString(), "A"));
                    cboMailType.Items.Add(new ListItem(ViewState["SEND"].ToString(), "Y"));
                    cboMailType.Items.Add(new ListItem(ViewState["FAILED"].ToString(), "N"));
                    cboMailType.SelectedValue = Convert.ToString(ViewState["cboMailType"]);
                    txtNotifyType.Text = Convert.ToString(ViewState["txtNotifyType"]);
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    HiddenField hinhErrorId = (HiddenField)e.Row.Cells[0].FindControl("hinhErrorId");
                    Label lblType = (Label)e.Row.Cells[1].FindControl("lblType");
                    Label lblStatus = (Label)e.Row.Cells[2].FindControl("lblStatus");
                    Label lblSubject = (Label)e.Row.Cells[3].FindControl("lblSubject");
                    Label lblSentDate = (Label)e.Row.Cells[4].FindControl("lblSentDate");
                    hinhErrorId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NOTIF_ERRID"));
                    lblType.Text =  Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NOTIF_TYPE"));
                    if(Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NOTIF_SENT_STATUS")).ToUpper()=="Y")
                        lblStatus.Text = Convert.ToString(ViewState["Sent"]); 
                    else
                        lblStatus.Text = Convert.ToString(ViewState["Failed"]);
                    lblSubject.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NOTIF_SUBJECT"));
                    lblSentDate.Text =  Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ERROR_DATETIME"));
                    chkSelect.Attributes.Add("onclick", "javascript:return ChildClick('" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgMailList.ClientID + "')");
                }
            }
            catch (Exception ExMailListRowBound)
            {
                AccLogHandler.LogException(strTrialName, ExMailListRowBound);
            }
            finally
            {
            }
        }

        protected void cmdResendMails_Click(object sender, EventArgs e)
        {
            if (ResendMails())
                FilterMails();
        }
    }
}