/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AccePRO
File Name : EProUsers.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the EPro Users
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 11-Feb-2013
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
    public partial class EProUsers : System.Web.UI.Page
    {
        EProCommonLib.EProCommon objePRO = new EProCommon();
        EProCommonLib.EProCommon objEProCommon;
        DataTable dt = new DataTable();
        string strColumnValue = string.Empty;
        public string strUserList = string.Empty;
        public string strUserListEntriesFound = string.Empty;
        public string strEprolblStatusActive = string.Empty;
        public string strEprolblStatusInActive = string.Empty;
        public string strEprolblLoginID = string.Empty;
        public string strLoginIDFilter = string.Empty;
        public string strFirstNameFilter = string.Empty;
        public string strLastNameFilter = string.Empty;
        public string strEmailIDFilter = string.Empty;
        public string strSiteNameFilter = string.Empty;
        string strLanguage = string.Empty;
        private int intTotalRecords = 0;
        int intCurrentPage = 1;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        delegate void DelMethodWithParam(int strParam);

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                DelMethodWithParam delParam = new DelMethodWithParam(LoadPatientDetails);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                strLanguage = Session["Language"].ToString();
                Localization();
                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    ViewState["TRIALNAME"] = Session["TrialName"].ToString();
                    ViewState["LOGINID"] = Session["LoginID"].ToString();
                    ViewState["SortExpression"] = "LOGINID ASC";
                    LoadPatientDetails(1);
                    dbgEproList.Attributes["SortExpression"] = "LOGINID ASC,";
                }              
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogMessage(Convert.ToString(ViewState["TRIALNAME"]), ExPageLoad.ToString());
                lblMessage.Text = Convert.ToString(ViewState["RES_MSG_ERRFETCHINGTRIALDETAILS"]) + ExPageLoad.Message;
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
        public void Localization()
        {
            string lstrResourceDesc = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                ViewState["RES_LBL_EPROUSERLIST"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROUSERLIST", ref lstrResourceDesc);
                //strUserListEntriesFound = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_USERLISTENTRIESFOUND", ref lstrResourceDesc);
                cmdFilter.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_FILTER", ref lstrResourceDesc);
                cmdReset.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RESET", ref lstrResourceDesc);
                strEprolblStatusActive = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MODJOBS_ACTIVE", ref lstrResourceDesc);
                strEprolblStatusInActive = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_INACTIVE", ref lstrResourceDesc);
                strEprolblLoginID = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_LOGINIDWITHSPACE", ref lstrResourceDesc);
                ViewState["strLoginIDWithSpace"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_LOGINIDWITHSPACE", ref lstrResourceDesc);
                ViewState["strFirstName"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RPTFIRSTNAME", ref lstrResourceDesc);
                ViewState["strLastName"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_LASTNAME", ref lstrResourceDesc);
                ViewState["strEmailID"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EMAILID", ref lstrResourceDesc);
                ViewState["strSiteName"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SITENAME", ref lstrResourceDesc);
                ViewState["strStatus"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_STATUS", ref lstrResourceDesc);
                strLoginIDFilter = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ALPHANUMINLOGINIDFIL", ref lstrResourceDesc);
                strFirstNameFilter = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ALPHANUMINFIRSTNAMEFIL", ref lstrResourceDesc);
                strLastNameFilter = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ALPHANUMINLASTNAMEFIL", ref lstrResourceDesc);
                strEmailIDFilter = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ALPHANUMINEMAILIDNAMEFIL", ref lstrResourceDesc);
                strSiteNameFilter = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ALPHANUMINSITENAMEFIL", ref lstrResourceDesc);
                if (!IsPostBack)
                {

                    ViewState["RES_MSG_BLANK"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_BLANK", ref lstrResourceDesc);
                    ViewState["RES_LBL_MODJOBS_ACTIVE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MODJOBS_ACTIVE", ref lstrResourceDesc);
                    ViewState["RES_LBL_INACTIVE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_INACTIVE", ref lstrResourceDesc);
                }
                ViewState["RES_MSG_ERRFETCHINGTRIALDETAILS"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_ERRFETCHINGTRIALDETAILS", ref lstrResourceDesc);
                ViewState["RES_MSG_ERRFETCHINGUSER"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_ERRFETCHINGUSER", ref lstrResourceDesc);
                ViewState["RES_MSG_NODETAILSFOUND"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_NODETAILSFOUND", ref lstrResourceDesc);
                ViewState["RES_MSG_ERRFETCHINGPATIENT"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_ERRFETCHINGPATIENT", ref lstrResourceDesc);
                ViewState["RES_LBL_MODJOBS_ACTIVE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MODJOBS_ACTIVE", ref lstrResourceDesc);
                ViewState["RES_LBL_INACTIVE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_INACTIVE", ref lstrResourceDesc);
                ViewState["RES_MSG_NOCHANGESMADEDOT"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_NOCHANGESMADEDOT", ref lstrResourceDesc);
                ViewState["RES_MSG_ERRUPDATINGPATIENT"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_ERRUPDATINGPATIENT", ref lstrResourceDesc);
                ViewState["RES_MSG_STATUSUPDATEDSUCCESS"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_STATUSUPDATEDSUCCESS", ref lstrResourceDesc);
                ViewState["MsgFilterNoSpecialChars"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_FILTERNOSPECIALCHARS", ref lstrResourceDesc);
                dbgEproList.EmptyDataText = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SEARCHCRITERIANOTFOUND", ref lstrResourceDesc); ;
            }
            catch(Exception ExLocalization)
            {
                AccLogHandler.LogException(Convert.ToString(ViewState["TRIALNAME"]), ExLocalization);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LoadPatientDetails
        Description : This Method is used to get patient detail list
        Author : GOWRISHANKAR S
        Arguments : int pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void LoadPatientDetails(int pIntCurrentPage)
        {
            try
            {
                lblMessage.Text = string.Empty;
                string strError = string.Empty;
                objEProCommon = new EProCommon();
                //string strSortString = ViewState["SORTEXPRESSION"].ToString() + " " + ViewState["SORTDIRECTION"].ToString();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                bool retVal = objEProCommon.GetEproUserList(Convert.ToString(ViewState["TRIALNAME"]), Convert.ToString(ViewState["LOGINID"]), Convert.ToString(ViewState["AdditionalWhereCondition"]), Convert.ToString(ViewState["SortExpression"]), intStartNum, intEndNum, ref intTotalRecords, ref dt, ref strError);
                lblHeader.Text = Convert.ToString(ViewState["RES_LBL_EPROUSERLIST"]) + " (" + intTotalRecords.ToString() + ")";
                if (!retVal)
                {
                    lblMessage.Text = Convert.ToString(ViewState["RES_MSG_ERRFETCHINGUSER"]) + strError;
                }
                else
                {
                    dbgEproList.DataSource = dt;
                    dbgEproList.DataBind();
                    ctlCustomPaging.intTotalRecords = intTotalRecords;
                }
            }
            catch (Exception ExLoadPatientDetails)
            {
                AccLogHandler.LogException(Convert.ToString(ViewState["TRIALNAME"]), ExLoadPatientDetails);
                lblMessage.Text = Convert.ToString(ViewState["RES_MSG_ERRFETCHINGPATIENT"]) + ExLoadPatientDetails.Message;
            }
        }

        protected void dbgEproList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {


                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lkbLoginID = (LinkButton)e.Row.Cells[0].FindControl("lkbLoginID");
                    LinkButton lkbFirstName = (LinkButton)e.Row.Cells[1].FindControl("lkbFirstName");
                    LinkButton lkbLastName = (LinkButton)e.Row.Cells[2].FindControl("lkbLastName");
                    LinkButton lkbEmailID = (LinkButton)e.Row.Cells[3].FindControl("lkbEmailID");
                    //Label lblTimeZoneHeader = (Label)e.Row.Cells[4].FindControl("lblTimeZoneHeader");
                    LinkButton lkbSitename = (LinkButton)e.Row.Cells[5].FindControl("lkbSitename");
                    LinkButton lkbStatus = (LinkButton)e.Row.Cells[6].FindControl("lkbStatus");
                    lkbLoginID.Text = Convert.ToString(ViewState["strLoginIDWithSpace"]);
                    lkbFirstName.Text = Convert.ToString(ViewState["strFirstName"]);
                    lkbLastName.Text = Convert.ToString(ViewState["strLastName"]);
                    lkbEmailID.Text = Convert.ToString(ViewState["strEmailID"]);
                    lkbSitename.Text = Convert.ToString(ViewState["strSiteName"]);
                    lkbStatus.Text = Convert.ToString(ViewState["strStatus"]);

                    TextBox txtLoginID = (TextBox)e.Row.Cells[0].FindControl("txtLoginID");
                    TextBox txtFirstName = (TextBox)e.Row.Cells[1].FindControl("txtFirstName");
                    TextBox txtLastName = (TextBox)e.Row.Cells[2].FindControl("txtLastName");
                    TextBox txtEmailID = (TextBox)e.Row.Cells[3].FindControl("txtEmailID");
                    TextBox txtSitename = (TextBox)e.Row.Cells[5].FindControl("txtSitename");
                    DropDownList ddlStatusHeader = (DropDownList)e.Row.Cells[6].FindControl("ddlStatusHeader");
                    
                    ListItem StatusBlank = new ListItem(ViewState["RES_MSG_BLANK"].ToString(), "0,1");
                    ListItem StatusActive = new ListItem(ViewState["RES_LBL_MODJOBS_ACTIVE"].ToString(), "1");
                    ListItem StatusInActive = new ListItem(ViewState["RES_LBL_INACTIVE"].ToString(), "0");
                    ddlStatusHeader.Items.Clear();
                    ddlStatusHeader.Items.Add(StatusBlank);
                    ddlStatusHeader.Items.Add(StatusActive);
                    ddlStatusHeader.Items.Add(StatusInActive);
                    txtLoginID.Text = Convert.ToString(ViewState["txtLoginID"]);
                    txtFirstName.Text = Convert.ToString(ViewState["txtFirstName"]);
                    txtLastName.Text = Convert.ToString(ViewState["txtLastName"]);
                    txtEmailID.Text = Convert.ToString(ViewState["txtEmailID"]);
                    txtSitename.Text = Convert.ToString(ViewState["txtSitename"]);
                    ddlStatusHeader.SelectedValue = Convert.ToString(ViewState["ddlStatusHeader"]);

                    hinhSortFlag.Value = "0";
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    int intIncrement = 0;  //This variable is used to divide string into no.of substrings
                    System.Text.StringBuilder strBuild = new System.Text.StringBuilder();
                    string[] strarrColumns = new string[] { "FirstName", "Lastname", "EMAILID" };
                    int[] intarrSplitIndex = new int[] { 20, 25, 37 };
                    int[] intarrColumns = new int[] { 1, 2, 3 };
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

                    Label lblLoginID = (Label)e.Row.Cells[0].FindControl("lblLoginID");
                    Label lblSitename = (Label)e.Row.Cells[5].FindControl("lblSitename");
                    lblLoginID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID"));
                    lblSitename.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Sitename"));

                    DropDownList ddlStatus = (DropDownList)e.Row.Cells[6].FindControl("ddlStatus");
                    ListItem StatusActive = new ListItem(Convert.ToString(ViewState["RES_LBL_MODJOBS_ACTIVE"]), "1");
                    StatusActive.Attributes.Add("style", "color:Green");
                    ListItem StatusInActive = new ListItem(Convert.ToString(ViewState["RES_LBL_INACTIVE"]), "0");
                    StatusInActive.Attributes.Add("style", "color:Red");
                    ddlStatus.Items.Add(StatusActive);
                    ddlStatus.Items.Add(StatusInActive);
                    Label lblStatus = (Label)e.Row.Cells[6].FindControl("lblStatus");
                    ImageButton imgBtn = (ImageButton)e.Row.Cells[6].FindControl("imgBtnUpdate");
                    if (lblStatus.Text.Trim() == "1")
                        ddlStatus.SelectedIndex = 0;
                    else if (lblStatus.Text.Trim() == "0")
                        ddlStatus.SelectedIndex = 1;
                    else if (lblStatus.Text.Trim() == string.Empty)
                    {
                        ddlStatus.Visible = false;
                        imgBtn.Visible = false;
                    }
                }
            }
            catch (Exception ExdbgEproListRowDataBound)
            {
                AccLogHandler.LogException(Convert.ToString(ViewState["TRIALNAME"]), ExdbgEproListRowDataBound);
            }
        }

        private void AssignSortImgControl(GridViewRow row, string strSortExp, string strSortDirection)
        {
            Image img = new Image();
            if (hinhSortFlag.Value.ToString() != "")
            {
                if (strSortDirection == "ASC")
                    img.ImageUrl = @"../image/SortUp.png";
                if (strSortDirection == "DESC")
                    img.ImageUrl = @"../image/SortDown.png";

            }
            else
            {
                if (strSortDirection == "DESC")
                    img.ImageUrl = @"../image/SortDown.png";
                if (strSortDirection == "ASC")
                    img.ImageUrl = @"../image/SortUp.png";
            }

            switch (strSortExp.ToUpper())
            {
                case "LOGINID":
                    row.Cells[0].Controls.Add(img);
                    break;
                case "FIRSTNAME":
                    row.Cells[1].Controls.Add(img);
                    break;
                case "LASTNAME":
                    row.Cells[2].Controls.Add(img);
                    break;
                case "EMAILID":
                    row.Cells[3].Controls.Add(img);
                    break;
                case "SITENAME":
                    row.Cells[5].Controls.Add(img);
                    break;
                case "ISACTIVE":
                    row.Cells[6].Controls.Add(img);
                    break;
            }
        }

        protected void dbgEproList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                string strError = string.Empty;
                objEProCommon = new EProCommon();
                if (e.CommandName.Equals("UPDATE"))
                {
                    GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                    DropDownList ddlStatus = (DropDownList)row.Cells[6].FindControl("ddlStatus");
                    Label lblStatus = (Label)row.Cells[6].FindControl("lblStatus");
                    if (Convert.ToInt32(ddlStatus.SelectedValue) == Convert.ToInt32(lblStatus.Text.Trim()))
                    {
                        Response.Write("<script>alert('" + Convert.ToString(ViewState["RES_MSG_NOCHANGESMADEDOT"]) + "');</script>");
                    }
                    else
                    {
                        bool retVal = objEProCommon.UpdateEProUserStatus(ViewState["TRIALNAME"].ToString(), e.CommandArgument.ToString(), Convert.ToInt32(ddlStatus.SelectedValue), ref strError);
                        if (!retVal)
                            lblMessage.Text = Convert.ToString(ViewState["RES_MSG_ERRUPDATINGPATIENT"]) + strError;
                        else
                            Response.Write("<script>alert('" + Convert.ToString(ViewState["RES_MSG_STATUSUPDATEDSUCCESS"]) + "');</script>");
                    }
                    LoadPatientDetails(Convert.ToInt32(ViewState["intCurrentPage"]));
                }
            }
            catch (Exception ExRowCommand)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExRowCommand);
            }
        }

        protected void dbgEproList_RowUpdating(object sender, GridViewUpdateEventArgs e) { }

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            FilterString();
        }

        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : FilterString
      Description : This Method is used to set filter string
      Author : GOWRISHANKAR S
      Arguments : N/A
      Returns : N/A
      --------------------------------------------------------------------------------------------------------------------------------
      */
        private void FilterString()
        {
            string strFilter = string.Empty;
            string strFinal = string.Empty;

            GridViewRow gvRow = dbgEproList.HeaderRow;
            if (gvRow != null)
            {
                TextBox txtLoginID = (TextBox)gvRow.Cells[0].FindControl("txtLoginID");
                TextBox txtFirstName = (TextBox)gvRow.Cells[1].FindControl("txtFirstName");
                TextBox txtLastName = (TextBox)gvRow.Cells[2].FindControl("txtLastName");
                TextBox txtEmailID = (TextBox)gvRow.Cells[3].FindControl("txtEmailID");
                TextBox txtSitename = (TextBox)gvRow.Cells[5].FindControl("txtSitename");
                DropDownList ddlStatusHeader = (DropDownList)gvRow.Cells[6].FindControl("ddlStatusHeader");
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
                if (!txtLoginID.Text.Trim().Equals(""))
                {
                    strFinal = txtLoginID.Text.Trim().ToUpper();
                    if (strFinal.IndexOf("*") > 0)
                    {
                        strFinal = strFinal.Substring(0, (strFinal.Length - 1));
                        strFilter += " UPPER(EP.LOGINID) LIKE '" + strFinal + "%' AND ";
                    }
                    else
                    {
                        strFilter += " UPPER(EP.LOGINID) LIKE '" + strFinal + "' AND ";
                    }
                }
                if (!txtEmailID.Text.Trim().Equals(""))
                {
                    strFinal = txtEmailID.Text.Trim().ToUpper();
                    if (strFinal.IndexOf("*") > 0)
                    {
                        strFinal = strFinal.Substring(0, (strFinal.Length - 1));
                        strFilter += " UPPER(EP.EMAILID) LIKE '" + strFinal + "%' AND ";
                    }
                    else
                    {
                        strFilter += " UPPER(EP.EMAILID) LIKE '" + strFinal + "' AND ";
                    }
                }
                if (ddlStatusHeader.SelectedIndex > 0)
                {
                    strFilter += " EP.ISACTIVE = " + ddlStatusHeader.SelectedValue + " AND ";
                }
                if (!txtSitename.Text.Trim().Equals(""))
                {
                    strFinal = txtSitename.Text.Trim().ToUpper();
                    if (strFinal.IndexOf("*") > 0)
                    {
                        strFinal = strFinal.Substring(0, (strFinal.Length - 1));
                        strFilter += " UPPER(S.SITEIDENTIFIER) LIKE '" + strFinal + "%' AND ";
                    }
                    else
                    {
                        strFilter += " UPPER(S.SITEIDENTIFIER) LIKE '" + strFinal + "' AND ";
                    }
                }
                ViewState["txtLoginID"] = txtLoginID.Text.Trim();
                ViewState["txtFirstName"] = txtFirstName.Text.Trim();
                ViewState["txtLastName"] = txtLastName.Text.Trim();
                ViewState["txtEmailID"] = txtEmailID.Text.Trim();
                ViewState["txtSitename"] = txtSitename.Text.Trim();
                ViewState["ddlStatusHeader"] = ddlStatusHeader.SelectedValue;
            }
            ViewState["AdditionalWhereCondition"] = strFilter;
            LoadPatientDetails(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            ViewState["txtLoginID"]=string.Empty;
            ViewState["txtFirstName"] = string.Empty;
            ViewState["txtLastName"]=string.Empty;
            ViewState["txtEmailID"]=string.Empty;
            ViewState["txtSitename"]=string.Empty;
            ViewState["ddlStatusHeader"] = "0,1";
            ViewState["AdditionalWhereCondition"] = string.Empty;
            LoadPatientDetails(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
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