/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TrialManagement
File Name : Client.aspx.cs
Type : Trial Interface 
Description : This page is used to list the Client
Author : Venkatesan.k 
Copyright : Trianz
Current Version : 0.00
Created on : 8-June-2016
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author            ChangeDescription
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
using System.Text;
using Acceliant.CoreLibrary;

namespace Acceliant.TrialManagement
{
    public partial class ClientList : AcceliantMaster.AccSortingPage
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        public string strLanguage = string.Empty;
        int intRecPerPage = 0;
        int intStartNum = 0;
        int intEndNum = 0;
        int intTotalRecords = 0;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        public string strMsgUserSearchNoSpecialChars = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        string strSiteList = string.Empty;
        string strUserList = string.Empty;
        public string strCreateTrialPermission = string.Empty;
        public string strModifyTrialPermission = string.Empty;
        public string strSiteAllocationPermission = string.Empty;
        public string strUserAllocationPermission = string.Empty;
        public string strClientID = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Default";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Session["TrialName"] = string.Empty;
            intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
            Initialize();
            try
            {
                strLoginID = Convert.ToString(Session["LoginID"]);
                if (!IsPostBack)
                {
                    GetPermissions();
                    if (Session["CurrentPage"] == null)
                        Session["CurrentPage"] = 1;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    ViewState["SortExpression"] = "CLIENTNAME ASC";
                    GetGridDataList(1);
                    dbgGridDataList.Attributes["SortExpression"] = "CLIENTNAME ASC,";
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }

        }

         /*
          --------------------------------------------------------------------------------------------------------------------------------
          Function Name : Localization
          Description : This Method is used to assign localized text for controls and alerts
          Author : Venkatesan k
          Arguments : N/A
          Returns : N/A
         --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[2];
                strarrResourceId[0] = "RES_LBL_FILTER";
                strarrResourceId[1] = "RES_LBL_RESET";
                using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId))
                {
                    cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetPermissions
         Description : This Method is used to get permission for the Sites
         Author : Venkatesan k
         Arguments : N/A
         Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
      */
        private void GetPermissions()
        {
            int intRoleId = 0;
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                using (DataTable dtblTrials = Role.GetGlobalPrivilege(intRoleId, strClientID, "3700,3701,3702,3703,3704,3706"))
                    if (dtblTrials.Rows.Count > 0)
                    {
                        strCreateTrialPermission = dtblTrials.Rows[0]["PERMISSION"].ToString();
                        strModifyTrialPermission = dtblTrials.Rows[1]["PERMISSION"].ToString();
                        strSiteAllocationPermission = dtblTrials.Rows[2]["PERMISSION"].ToString();
                        strUserAllocationPermission = dtblTrials.Rows[3]["PERMISSION"].ToString();

                        ViewState["CreateTrialPermission"] = strCreateTrialPermission;
                        ViewState["ModifyTrialPermission"] = strModifyTrialPermission;
                        ViewState["SiteAllocationPermission"] = strSiteAllocationPermission;
                        ViewState["UserAllocationPermission"] = strUserAllocationPermission;
                    }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strClientID, ExGetPermissions);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGridDataList
        Description : To List selected type trials
        Author : Venkatesan k
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected override void GetGridDataList(int pIntCurrentPage)
        {
            DataTable dtblTrials = null;
            string strResourceDesc = string.Empty;
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            intStartNum = 0;
            intEndNum = 0;
            try
            {
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                Acceliant.CoreLibrary.TrialManagement objDBTrials = new Acceliant.CoreLibrary.TrialManagement();
                dtblTrials = objDBTrials.GetAllClientList(ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                lblClientListHeading.Text = "Client List" + " (" + intTotalRecords + ")";
                dbgGridDataList.DataSource = dtblTrials;
                dbgGridDataList.DataBind();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the list
        Author : Venkatesan k
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgGridDataList, e));
        }


        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            try
            {

                FilterGrid(new string[,] { { "txtClientName", "CLIENTNAME" }, { "txtClientCode", "CLIENTCODE" }});
                if (Convert.ToString(ViewState["FilterErrorMessage"]) != string.Empty)
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["FilterErrorMessage"]) + "');</script>", false);                   
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset(new string[] { "txtClientName", "txtClientCode"});
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
           Function Name : Initialize
           Description : This method is used to Initialize all the entry level variables and controls
           Author : Venkatesan k
           Arguments : N/A
           Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void Initialize()
        {
            try
            {
                strClientID = Convert.ToString(Session["ClientID"]);
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                DelMethodWithParam delParam = new DelMethodWithParam(GetGridDataList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }


        protected void dbgGridDataList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkClientNameHeader = (LinkButton)e.Row.Cells[0].FindControl("lnkClientNameHeader");
                    LinkButton lnkClientCodeHeader = (LinkButton)e.Row.Cells[1].FindControl("lnkClientCodeHeader");
                    Label lblContactDetailsHeader = (Label)e.Row.Cells[2].FindControl("lblContactDetailsHeader");
                    Label lblUserIDHeader = (Label)e.Row.Cells[3].FindControl("lblUserIDHeader");
                    Label lblStatusHeader = (Label)e.Row.Cells[3].FindControl("lblStatusHeader");

                    lnkClientCodeHeader.Text = "Client Code";
                    lnkClientNameHeader.Text = "Client Name";
                    lblContactDetailsHeader.Text = "Contact Details";
                    lblUserIDHeader.Text = "Login ID";
                    lblStatusHeader.Text = "Staus";


                    TextBox txtClientName = (TextBox)e.Row.Cells[0].FindControl("txtClientName");
                    TextBox txtClientCode = (TextBox)e.Row.Cells[1].FindControl("txtClientCode");

                    txtClientName.Text = Convert.ToString(ViewState["txtClientName"]);
                    txtClientCode.Text = Convert.ToString(ViewState["txtClientCode"]);

                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    LinkButton lnkClientName = (LinkButton)e.Row.Cells[0].FindControl("lnkClientName");
                    Label lblClientCode = (Label)e.Row.Cells[1].FindControl("lblClientCode");
                    Label lblContactDetails = (Label)e.Row.Cells[2].FindControl("lblContactDetails");
                    Label lblUserID = (Label)e.Row.Cells[3].FindControl("lblUserID");
                    Label lblStatus = (Label)e.Row.Cells[3].FindControl("lblStatus");

                    lnkClientName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CLIENTNAME"));
                    lblClientCode.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CLIENTCODE"));
                    lblContactDetails.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CONTACTPERSON"));
                    lblUserID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID"));
                    lblStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS"));
                    lnkClientName.PostBackUrl = "CreateUpdateClient.aspx?FromPage=ClientList&PageSelected=CreateClient&ClientName=" + lnkClientName.Text + " &Module=ClientList";
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }
    }
}