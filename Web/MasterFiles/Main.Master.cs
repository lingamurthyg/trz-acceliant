/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Main
File Name : Main.Master.cs
Type : Master Page 
Description : Top menu buttons master page.
Author : Satya Bhushana Reddy Alla 
Copyright : Trianz
Current Version : 0.00
Created on : 27-Aug-2012
Last Modified on : 21-Nov-2013
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
Modified for new UI design 
 
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.IO;
using Acceliant.GlobalizationHandler;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;
using System.Text;
using System.Web.Services;

namespace Acceliant.AcceliantMaster
{
    public enum Permission
    {
        Teamsite = 101,
        Subjects = 201,
        Queries = 200,
        Coding = 208,
        Export = 207,
        Spider = 400,
        Reports = 204,
        Docs = 205,
        Sites = 300,
        Users = 303,
        ePRo = 304,
        LMS = 305,
        SDTM = 211,
        DSM = 601
    };

    public abstract partial class AccSortingPage : System.Web.UI.Page
    {
        protected global::System.Web.UI.WebControls.GridView dbgGridDataList;
        protected global::Acceliant.AcceliantMaster.UserControls.ctlCustomPaging ctlCustomPaging;
        protected abstract void GetGridDataList(int pIntCurrentPage);

        #region Sorting the Grid
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description : This Method is used to get sort expression for the list
        Author : PRAKASH NATARAJAN
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected string GetSortExpression(GridView pdbgView, GridViewSortEventArgs e)
        {
            string[] lstrSortColumns = null;
            string lstrSortAttribute = pdbgView.Attributes["SortExpression"];
            if (lstrSortAttribute != String.Empty)
                lstrSortColumns = lstrSortAttribute.Split(",".ToCharArray());
            if (lstrSortAttribute.IndexOf(e.SortExpression) > 0 || lstrSortAttribute.StartsWith(e.SortExpression))
                lstrSortAttribute = ModifySortExpression(lstrSortColumns, e.SortExpression);
            else
                lstrSortAttribute = e.SortExpression + " ASC,";
            pdbgView.Attributes["SortExpression"] = lstrSortAttribute;
            return lstrSortAttribute;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortOrderImages
        Description : This Method is used to show sorted order image
        Author : PRAKASH NATARAJAN
        Arguments : pstrSortExpression, gridviewrow
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void DisplaySortOrderImages(string pstrSortExpression, GridViewRow pdbgRow)
        {
            string[] lstrSortColumns = pstrSortExpression.Split(',');
            string lstrFlag = string.Empty;
            for (int i = 0; i < pdbgRow.Cells.Count; i++)
            {
                int indx = 0;
                lstrFlag = "0";
                foreach (Control ctrl in pdbgRow.Cells[i].Controls)
                {
                    if (ctrl is LinkButton)
                    {
                        lstrFlag = "1";
                        break;
                    }
                    indx++;
                }

                if (lstrFlag == "1")
                {
                    if (pdbgRow.Cells[i].Controls.Count > 0 && pdbgRow.Cells[i].Controls[indx] is LinkButton)
                    {
                        string lstrSortOrder;
                        int lintSortOrderNo;
                        string lstrColumn = ((LinkButton)pdbgRow.Cells[i].Controls[indx]).CommandArgument;
                        ((LinkButton)pdbgRow.Cells[i].Controls[indx]).CssClass = "GridHeaderLink";
                        SearchSortExpression(lstrSortColumns, lstrColumn, out lstrSortOrder, out lintSortOrderNo);
                        if (lintSortOrderNo > 0)
                        {
                            if (lstrSortOrder.Equals("ASC"))
                            {
                                System.Web.UI.WebControls.Image imgUp = new System.Web.UI.WebControls.Image();
                                imgUp.ImageUrl = "~/images/SortUp.png";
                                pdbgRow.Cells[i].Controls.AddAt(indx + 1, imgUp);
                            }
                            else if (lstrSortOrder.Equals("DESC"))
                            {
                                System.Web.UI.WebControls.Image imgDown = new System.Web.UI.WebControls.Image();
                                imgDown.ImageUrl = "~/images/SortDown.png";
                                pdbgRow.Cells[i].Controls.AddAt(indx + 1, imgDown);
                            }
                        }
                    }
                }
            }
        }

        protected void DisplaySortedData(string pstrSortExpression)
        {
            ViewState["SortExpression"] = pstrSortExpression.TrimEnd(',');
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            GetGridDataList(1);
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : ModifySortExpression
       Description : This Method is used to modify sorted expression for the list
       Author : PRAKASH NATARAJAN
       Arguments : string array sortColumns, pstrSortExpressions
       Returns : string
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private string ModifySortExpression(string[] pstrarrsortColumns, string pstrSortExpressions)
        {
            string lstrAscSortExpression = String.Concat(pstrSortExpressions, " ASC");
            string lstrDescSortExpression = String.Concat(pstrSortExpressions, " DESC");
            for (int intLoop = 0; intLoop < pstrarrsortColumns.Length; intLoop++)
            {
                if (lstrAscSortExpression.Equals(pstrarrsortColumns[intLoop]))
                    pstrarrsortColumns[intLoop] = lstrDescSortExpression;
                else if (lstrDescSortExpression.Equals(pstrarrsortColumns[intLoop]))
                    pstrarrsortColumns[intLoop] = lstrAscSortExpression;
            }
            return String.Join(",", pstrarrsortColumns).Replace(",,", ",").TrimStart(",".ToCharArray());
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SearchSortExpression
        Description : This Method is used to Search in the sort expression
        Author : PRAKASH NATARAJAN
        Arguments : string array sortColumns, pstrSortColumn, pstrSortOrder, pintSortOrderNo
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SearchSortExpression(string[] psortColumns, string pstrSortColumn, out string pstrSortOrder, out int pintSortOrderNo)
        {
            pstrSortOrder = "";
            pintSortOrderNo = -1;
            for (int intLoop = 0; intLoop < psortColumns.Length; intLoop++)
            {
                if (psortColumns[intLoop].StartsWith(pstrSortColumn))
                {
                    pintSortOrderNo = intLoop + 1;
                    pstrSortOrder = psortColumns[intLoop].Substring(pstrSortColumn.Length).Trim();
                }
            }
        }

        #endregion Sorting the Grid

        #region Filter the Grid
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : FilterGrid
      Description : To filter the acceliant Grid
      Author : PRAKASH NATARAJAN
      Arguments : lstFilterFlds,pGrdView
      Returns : N/A
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public void FilterGrid(string[,] pstrFilterFlds)
        {
            ViewState["FilterErrorMessage"] = string.Empty;
            string lstrAdditionalWhereCondition = string.Empty;
            string lstrUserSearchText = string.Empty;
            try
            {
                GridViewRow gvRow = dbgGridDataList.HeaderRow;
                if (gvRow != null)
                {
                    int iLen = pstrFilterFlds.GetLength(0);
                    string lstrCtrlName = string.Empty;
                    string lstrDbFilterName = string.Empty;
                    Control pctrlTmpp = null;
                    for (int idx = 0; idx < iLen; idx++)
                    {
                        lstrCtrlName = pstrFilterFlds[idx, 0];
                        lstrDbFilterName = pstrFilterFlds[idx, 1];
                        pctrlTmpp = (Control)gvRow.Cells[1].FindControl(lstrCtrlName);
                        if (pctrlTmpp is TextBox)
                        {
                            TextBox txtFilter = (TextBox)pctrlTmpp;
                            if (txtFilter.Text.Trim() != string.Empty)
                            {
                                lstrUserSearchText = txtFilter.Text.Replace('*', '%');
                                lstrAdditionalWhereCondition = " where upper(" + lstrDbFilterName + ") like upper('" + lstrUserSearchText + "') ";
                            }
                            ViewState[lstrCtrlName] = txtFilter.Text.Trim();
                        }
                        else if (pctrlTmpp is DropDownList)
                        {
                            DropDownList drpdwnFilter = (DropDownList)pctrlTmpp;
                            if (drpdwnFilter.SelectedIndex > 0)
                            {
                                if (lstrAdditionalWhereCondition.Length > 0)
                                    lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " and upper(" + lstrDbFilterName + ") = upper('" + drpdwnFilter.SelectedValue + "') ";
                                else
                                    lstrAdditionalWhereCondition = " where upper(" + lstrDbFilterName + ") = upper('" + drpdwnFilter.SelectedValue + "') ";
                            }
                            ViewState[lstrCtrlName] = drpdwnFilter.SelectedValue;
                        }
                        else
                            ViewState["FilterErrorMessage"] = Convert.ToString("Cannot Implement Filters for this " + pctrlTmpp.GetType().Name);
                    }
                }
                ViewState["AdditionalWhereCondition"] = lstrAdditionalWhereCondition;
                GetGridDataList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException("Exception in Filter:", ex);
            }
        }
        #endregion Filter the Grid

     
        #region Reset the Grid
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : Reset
      Description : This Method is used to reset the selection
      Author : PRAKASH NATARAJAN
      Arguments : N/A
      Returns : N/A
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public void Reset(string[] pstrClearViewSt)
        {
            try
            {
                for (int idx = 0; idx < pstrClearViewSt.Length; idx++)
                {
                    ViewState[pstrClearViewSt[idx]] = string.Empty;
                }
                ViewState["AdditionalWhereCondition"] = string.Empty;
                GetGridDataList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException("Exception in Reset:", ex);
            }
        }
        #endregion  Reset the Grid
    }

    public partial class MainMaster : System.Web.UI.MasterPage
    {
        public string strImgFolder = "";
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        string strLanguage = string.Empty;
        string strUserTimeZone = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strTranID = string.Empty;
        string strActualTimeZone = string.Empty;
        string strTrialType = string.Empty;
        string strFilePath = string.Empty;
        int intUserRoleID = 0;
        string strClientCode = string.Empty;
        public string strColor = string.Empty;

        public string strUserFill = string.Empty;
        public string strUserMouseOutFill = string.Empty;
        public string strSiteFill = string.Empty;
        public string strSiteMouseOutFill = string.Empty;
        public string strTeamsiteFill = string.Empty;
        public string strSubjectsFill = string.Empty;
        public string strQueriesFill = string.Empty;
        public string strCodingFill = string.Empty;
        public string strExportFill = string.Empty;
        public string strSpiderFill = string.Empty;
        public string strReportsFill = string.Empty;
        public string strDocsFill = string.Empty;
        public string strEproFill = string.Empty;
        public string strLMSFill = string.Empty;
        
        public string strHomeFill = string.Empty;
        public string strProtocolFill = string.Empty;
        public string strHelpFill = string.Empty;
        public string strLogoutFill = string.Empty;
        public string strTrialListFill = string.Empty;
        public string strSDTMFill = string.Empty;
        public string strDSMFill = string.Empty;

        public string strURLToBeRedirected = string.Empty;
        public string StrLMSActive = string.Empty;

        public string strSiteMasterFill = string.Empty;
        public string strUsersFill = string.Empty;
        public string strDashBoardFill = string.Empty;
        public string strClientListFill = string.Empty;
        string strClientID = string.Empty;
        protected override void OnPreRender(EventArgs e)
        {
            if (Request["FromPage"] != null)
            {
                ViewState["FromPage"] = Convert.ToString(Request["FromPage"]);
            }
            if (Convert.ToString(ViewState["FromPage"]) == "ADMIN")
            {
                lblTrialName.Visible = false;
                pnlTrial1.Visible = false;
                pnlTrial2.Visible = false;
                pnlTrial3.Visible = false;
                if (hinhSites.Value == "1")
                {
                    pnlTrialList.Visible = true;
                    pnlSiteMaster.Visible = true;
                }
                else
                {
                    pnlTrialList.Visible = false;
                    pnlSiteMaster.Visible = false;
                }
                if (hinhUsers.Value == "1")
                    pnlUserImg.Visible = true;
                base.OnPreRender(e);
            }

        }

        protected void Page_Load(object sender, EventArgs e)
        {
           
            try
            {
                lblDashBoard.CssClass = "NavigateOut";
                lblHome.CssClass = "NavigateOut";
                lblProtocol.CssClass = "NavigateOut";
                lblHelp.CssClass = "NavigateOut";
                lblLogout.CssClass = "NavigateOut";
                strImgFolder = "Images";
                strColor = Session["COLOR"].ToString();
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);
                strLoginID = Convert.ToString(Session["LoginID"]);
                hinhRoleId.Value = Request.QueryString["RoleID"];
                strTranID = Request.Form["hinhTranID"];
                strClientID = Convert.ToString(Session["ClientID"]);
                strURLToBeRedirected = Convert.ToString(Session["LMSURL"]) + "?TrialName=" + Server.UrlEncode(Convert.ToString(Session["TrialName"])) + "&UserID=" + Server.UrlEncode(Convert.ToString(Session["LoginID"])) + "&Login=" + Server.UrlEncode("False");
                StrLMSActive = Convert.ToString(Session["LMSActive"]);
                if (Session["LoginID"] == null && Session["TrialName"] == null)
                {
                    Session["TranID"] = "CTP004";
                    Server.Transfer("../Portal/Login.aspx");
                }
                GetTrialTypeFilePath();
                LoadPageDetailsandValidateSession();
                GetVersionDetails();
                GetPrivacyStatement();
                if (!IsPostBack)
                    GetPermittedActionForResources();
                SetSelectedModule();
                SetPrivilege();
                if (Convert.ToInt32(Session["ROLEID"]) == 12)
                {
                    pnlDashboard.Visible = false;
                    pnlTrial4.Visible = false;
                }
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogException(strTrialName, exPageLoad);               
            }
        }

        #region SetSelectedModule
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : SetSelectedModule
       Description   : Method is used to set the selected module
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        private void SetSelectedModule()
        {
            string lstrModuleName = string.Empty;
            string lstrSelectedModuleName = string.Empty;
            try
            {
                if (Convert.ToString(Request["Module"]) != null)
                    lstrModuleName = Convert.ToString(Request["Module"]);

                if (Convert.ToString(Session["Module"]).ToUpper() != lstrModuleName && lstrModuleName != string.Empty)
                {
                    Session["Module"] = lstrModuleName;
                }
                lstrSelectedModuleName = Convert.ToString(Session["Module"]).ToUpper();
                switch (lstrSelectedModuleName)
                {
                    case "TEAMSITE":
                        strTeamsiteFill = "TEAMSITE";
                        lblTeamSite.Attributes.Remove("onmouseover");
                        lblTeamSite.Attributes.Remove("onmouseout");
                        lblTeamSite.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "SUBJECTS":
                        strSubjectsFill = "SUBJECTS";
                        lblSubject.Attributes.Remove("onmouseover");
                        lblSubject.Attributes.Remove("onmouseout");
                        lblSubject.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "QUERIES":
                        strQueriesFill = "QUERIES";
                        lblQueries.Attributes.Remove("onmouseover");
                        lblQueries.Attributes.Remove("onmouseout");
                        lblQueries.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "CODING":
                        strCodingFill = "CODING";
                        lblCoding.Attributes.Remove("onmouseover");
                        lblCoding.Attributes.Remove("onmouseout");
                        lblCoding.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "EXPORT":
                        strExportFill = "EXPORT";
                        lblExport.Attributes.Remove("onmouseover");
                        lblExport.Attributes.Remove("onmouseout");
                        lblExport.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "SPIDER":
                        strSpiderFill = "SPIDER";
                        lblSpider.Attributes.Remove("onmouseover");
                        lblSpider.Attributes.Remove("onmouseout");
                        lblSpider.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "REPORTS":
                        strReportsFill = "REPORTS";
                        lblReport.Attributes.Remove("onmouseover");
                        lblReport.Attributes.Remove("onmouseout");
                        lblReport.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "DOCS":
                        strDocsFill = "DOCS";
                        lblDocs.Attributes.Remove("onmouseover");
                        lblDocs.Attributes.Remove("onmouseout");
                        lblDocs.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "SITE":
                        strSiteFill = "SITE";
                        lblSites.Attributes.Remove("onmouseover");
                        lblSites.Attributes.Remove("onmouseout");
                        lblSites.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "SITEMASTER":
                        strSiteMasterFill = "SITEMASTER";
                        lblSiteMaster.Attributes.Remove("onmouseover");
                        lblSiteMaster.Attributes.Remove("onmouseout");
                        lblSiteMaster.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "USER":
                        strUserFill = "USER";
                        lblUser.Attributes.Remove("onmouseover");
                        lblUser.Attributes.Remove("onmouseout");
                        lblUser.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "EPRO":
                        strEproFill = "EPRO";
                        lblePRO.Attributes.Remove("onmouseover");
                        lblePRO.Attributes.Remove("onmouseout");
                        lblePRO.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "LMS":
                        strLMSFill = "LMS";
                        lblLMS.Attributes.Remove("onmouseover");
                        lblLMS.Attributes.Remove("onmouseout");
                        lblLMS.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "HOME":
                        strHomeFill = "HOME";
                        imgHome.ImageUrl = "~/images/homeicon2.png";
                        lblHome.CssClass = "NavigateOver";
                        break;
                    case "PROTOCOL":
                        strProtocolFill = "PROTOCOL";
                         imgProtocol.ImageUrl = "~/images/protocolicon2.png";
                         lblProtocol.CssClass = "NavigateOver";
                        break;
                    case "HELP":
                        strHelpFill = "HELP";
                         imgHelp.ImageUrl = "~/images/helpicon2.png";
                         lblHelp.CssClass = "NavigateOver";
                        break;
                    case "LOGOUT":
                        strLogoutFill = "LOGOUT";
                        imgLogout.ImageUrl = "~/images/logouticon2.png";
                        lblLogout.CssClass = "NavigateOver";
                        break;
                    case "TRIALLIST":
                        strTrialListFill = "TRIALLIST";
                        lblTrialList.Attributes.Remove("onmouseover");
                        lblTrialList.Attributes.Remove("onmouseout");
                        lblTrialList.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "USERS":
                        strUsersFill = "USERS";
                        lblUsers.Attributes.Remove("onmouseover");
                        lblUsers.Attributes.Remove("onmouseout");
                        lblUsers.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "DASHBOARD":
                        strDashBoardFill = "DASHBOARD";
                        ImgDashBoard.ImageUrl = "~/images/homeicon2.png";
                        lblDashBoard.CssClass = "NavigateOver";
                        break;
                    case "CLIENTLIST":
                        strClientListFill = "CLIENTLIST";
                        lblClientList.Attributes.Remove("onmouseover");
                        lblClientList.Attributes.Remove("onmouseout");
                        lblClientList.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "SDTM":
                        strSDTMFill = "SDTM";
                        lblSDTM.Attributes.Remove("onmouseover");
                        lblSDTM.Attributes.Remove("onmouseout");
                        lblSDTM.ControlStyle.CssClass = "OnMouseOver";
                        break;
                    case "DSM":
                        strDSMFill = "DSM";
                        lblDSM.Attributes.Remove("onmouseover");
                        lblDSM.Attributes.Remove("onmouseout");
                        lblDSM.ControlStyle.CssClass = "OnMouseOver";
                        break;
                }
         
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }

        }
        #endregion


        #region Used to load the page details and validate session
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : LoadPageDetailsandValidateSession
       Description   : Method is used to load the page details and validate the session
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */

        public void LoadPageDetailsandValidateSession()
        {
            string strQuery = string.Empty;
            string strFlag = "0";
            string strURL = string.Empty;
            CoreLibrary.Login objCommonLogin = null;
            string lstrFileName = string.Empty;
            try
            {
                objCommonLogin = new CoreLibrary.Login();
                lstrFileName = GetDataFromConfig();
                if (lstrFileName == string.Empty)
                    lstrFileName = "protocol.htm";
                hinhProtocolInfoPath.Value = strFilePath + strTrialName + "\\" + "Protocol\\" + lstrFileName;
                if (strTrialType != "No")
                {
                   Session["TrialType"] = "P";
                }
                else
                {
                   Session["TrialType"] = "E";
                }


                Localization();
                GetUserNameAndRoleName();
                strTranID = Request.QueryString["TRANID"];
                if (Session["SESSIONID"].ToString() != null)
                {
                    if (strTrialName == string.Empty)
                        strClientCode = Convert.ToString(Session["ClientCode"]);
                    else
                        strClientCode = strTrialName;
                    if (!objCommonLogin.ValidateSession(strClientCode, strLoginID, Session["SESSIONID"].ToString()))
                    {
                        strFlag = "1";
                        Session["TranID"] = "CTP004";
                        strURL = "../Portal/Login.aspx";
                    }
                }
                else
                {
                    strFlag = "1";
                    Session["TranID"] = "CTP005";
                    strURL = "../Portal/Login.aspx";

                }
            }
            catch (Exception exRoleId)
            {
                AccLogHandler.LogException(strTrialName, exRoleId);
            }
            finally
            {
                if (objCommonLogin != null)
                {
                    objCommonLogin = null;
                }
                if (strFlag == "1")
                   Response.Redirect(strURL, false);
            }
        }
        #endregion

        #region Hiding the top menu based on privilege
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : SetPrivilege
        Description   : Method is used to set the privilege for the user
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void SetPrivilege()
        {
            try
            {
                if (hinhTeamSite.Value == "0")
                {
                    pnlTeamSiteImg.Visible = false;
                }
                if (hinhSubjects.Value == "0")
                {
                    pnlSubjectImg.Visible = false;
                }
                if (hinhQueries.Value == "0")
                {
                    pnlQueriesImg.Visible = false;
                }
                if (hinhCoding.Value == "0")
                {
                    pnlCodingImg.Visible = false;
                }
                if (hinhExport.Value == "0")
                {
                    pnlExportImg.Visible = false;
                }
                if (hinhSpider.Value == "0")
                {
                    pnlSpiderImg.Visible = false;
                }
                if (hinhReport.Value == "0")
                {
                    pnlReportImg.Visible = false;
                }
                if (hinhDocs.Value == "0")
                {
                    pnlDocsImg.Visible = false;
                }
                if (hinhSites.Value == "0")
                {
                    pnlSiteImg.Visible = false;
                }
                if (hinhUsers.Value == "0")
                {
                    pnlUserImg.Visible = false;
                }
                if (hinhePRO.Value == "0")
                {
                    pnlePROImg.Visible = false;
                }
                if (hinhLMS.Value == "0")
                {
                    pnlLMSImg.Visible = false;
                }
                if (hinhLMS.Value == "0")
                {
                    pnlLMSImg.Visible = false;
                }
                if (hinhSDTM.Value == "0")
                {
                    pnlSDTMImg.Visible = false;
                }
                if (hinhDSM.Value == "0")
                {
                    pnlDSM.Visible = false;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }

        }
        #endregion

        #region Get User Name and Role
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetUserNameAndRoleName
        Description   : Method is used to get the User Name and Role
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        private void GetUserNameAndRoleName()
        {
            string strUserName = string.Empty;
            string strUserRole = string.Empty;
            string strQuery = string.Empty;
            string[] strarrDate = new string[2];
            DBHelper objDBHelper = null;
            IDbConnection connection = null;
            IDataReader reader = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName, SchemaName.ADMIN);
                connection = objDBHelper.GetConnObject();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery = "SELECT FIRSTNAME || ' ' || LASTNAME AS USERNAME, ROLENAME, TIMEZONE,USERTYPE, CTUSER.ROLEID,PICTURE FROM CTUSER INNER JOIN CTROLE ON CTUSER.ROLEID = CTROLE.ROLEID AND  CTUSER.CLIENTID = CTROLE.CLIENTID WHERE LOGINID = '" + strLoginID.ToString() + "' AND CTUSER.CLIENTID=" + strClientID + "";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery = "SELECT CAST(FIRSTNAME AS VARCHAR) + ' ' + CAST(LASTNAME AS VARCHAR) AS USERNAME, ROLENAME, TIMEZONE,USERTYPE,CTUSER.ROLEID,PICTURE FROM CTUSER INNER JOIN CTROLE ON CTUSER.ROLEID = CTROLE.ROLEID AND  CTUSER.CLIENTID = CTROLE.CLIENTID WHERE LOGINID = '" + strLoginID.ToString() + "' AND CTUSER.CLIENTID=" + strClientID + "";

                reader = objDBHelper.ExecuteDataReader(strQuery, connection);
                while (reader.Read())
                {
                    Session["USERTYPE"] = reader["USERTYPE"].ToString();
                    Session["ROLEID"] = Convert.ToInt32(reader["ROLEID"].ToString());
                    intUserRoleID = Convert.ToInt32(reader["ROLEID"].ToString());
                    strActualTimeZone = reader["TIMEZONE"].ToString();
                    string strGetTimeZone = CoreLibrary.TimeZoneUtility.GetUserTimeZone(strActualTimeZone);
                    string strAllTimeZoneDetails = CoreLibrary.TimeZoneConversions.fn_GetTimeZone(strGetTimeZone);
                    if (strActualTimeZone.Length > 3)
                    {
                        strActualTimeZone = strActualTimeZone.Substring(0, 3);
                        Session["USERTIMEZONE"] = strActualTimeZone;
                    }
                    strarrDate = strAllTimeZoneDetails.Split('|');
                    lblLogin.Text = reader["USERNAME"].ToString() + " : " + reader["ROLENAME"].ToString() + " (" + strarrDate[0] + " " + strActualTimeZone + ")";
                    Session["TimeDiffGMT"] = strarrDate[1];
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception exTrialID)
            {
                reader.Close();
                connection.Close();
                AccLogHandler.LogException(strTrialName, exTrialID);

            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (connection != null)
                {
                    connection = null;
                }
                if (reader != null)
                {
                    reader = null;
                }
            }
        }
        #endregion

        #region Get the Trial Type EDC/SINGLE/DUALINTERACTIVE/DUALBLINDED and File Path
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetTrialTypeFilePath
        Description   : Method is used to get the trial type and file path
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetTrialTypeFilePath()
        {
            int intTrialID = 0;
            DBHelper objDBHelper = null;
            CTAdmin objCTAdmin = null;

            try
            {
                objDBHelper = new DBHelper(strTrialName, SchemaName.ADMIN);
                objCTAdmin = new CTAdmin();
                intTrialID = objCTAdmin.GetTrialID(strTrialName);
                string strQuery = "SELECT KEYVALUE FROM CTTRIALTERMS WHERE UPPER(KEYNAME) = 'TRIALPAPER' AND TRIALID =" + intTrialID;
                strTrialType = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
                strQuery = "SELECT KEYVALUE FROM CTDOCMGMTSYSTEM WHERE TRIALID =" + intTrialID;
                strFilePath = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
            }
            catch (Exception exTrialID)
            {
                AccLogHandler.LogException(strTrialName, exTrialID);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objCTAdmin != null)
                {
                    objCTAdmin = null;
                }
            }
        }
        #endregion

        #region Localization
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : Method is used to get the localized string for globalization
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            string[] strarrDate = new string[2];
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                string[] strResouces = {"RES_LBL_TEAMSITE",
                                        "RES_LNK_SUBJECTS",
                                        "RES_LNK_QUERIES",
                                        "RES_LBL_CODING",
                                        "RES_LBL_CLINICAL",
                                        "RES_LBL_EXPORT",
                                        "RES_LBL_SPIDER",
                                        "RES_LBL_REPORTS",
                                        "RES_LBL_DATA",
                                        "RES_LBL_DOCS",
                                        "RES_LBL_SITES",
                                        "RES_LBL_USERS",
                                        "RES_LBL_ADMIN",
                                        "RES_LBL_EPRO",
                                        "RES_LBL_LMS",
                                        "RES_LBL_HOME",
                                        "RES_LBL_PROTOCOL",
                                        "RES_LBL_HELP",
                                        "RES_LBL_LOGOUT",
                                        "RES_LBL_VERSION",
                                        "RES_LBL_LOGIN",
                                        "RES_LBL_PRIVACYSECURITY",
                                        "RES_SUBMONTR_PAGE_TITLE_III",
                                        "RES_LBL_RPTCLINICALTRIAL",
                                        "RES_LBL_ROLE",
                                        "RES_LBL_ACCELIANT",
                                       "RES_LBL_TRIAL",
                                       "RES_LBL_TRIALS",
                                       "RES_LBL_DASHBOARD",
                                        "RES_LBL_SDTM",
                                         "RES_LBL_DSM"
                                       };

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strResouces);
                DateTime strGMTDateTime = Convert.ToDateTime(CoreLibrary.TimeZoneUtility.GetUTC());
                lblTeamSite.Text = dtblResources.Rows[0][1].ToString();
                lblSubject.Text = dtblResources.Rows[1][1].ToString();
                lblQueries.Text = dtblResources.Rows[2][1].ToString();
                lblCoding.Text = dtblResources.Rows[3][1].ToString();
                lblExport.Text = dtblResources.Rows[5][1].ToString();
                lblSpider.Text = dtblResources.Rows[6][1].ToString();
                lblReport.Text = dtblResources.Rows[7][1].ToString();
                lblDocs.Text = dtblResources.Rows[9][1].ToString();
                lblSites.Text = dtblResources.Rows[10][1].ToString();
                lblSiteMaster.Text = dtblResources.Rows[10][1].ToString();
                lblUser.Text = dtblResources.Rows[11][1].ToString();
                lblePRO.Text = dtblResources.Rows[13][1].ToString();
                lblLMS.Text = dtblResources.Rows[14][1].ToString();
                string strGetTimeZone = CoreLibrary.TimeZoneUtility.GetUserTimeZone(strUserTimeZone);
                string strAllTimeZoneDetails = CoreLibrary.TimeZoneConversions.fn_GetTimeZone(strGetTimeZone);
                strarrDate = strAllTimeZoneDetails.Split('|');
                this.Page.Title = dtblResources.Rows[22][1].ToString() + " : " + dtblResources.Rows[23][1].ToString();
                lblHome.Text = dtblResources.Rows[15][1].ToString();
                lblProtocol.Text = dtblResources.Rows[16][1].ToString();
                lblHelp.Text = dtblResources.Rows[17][1].ToString();
                lblLogout.Text = dtblResources.Rows[18][1].ToString();
                ViewState["ROLENAME"] = dtblResources.Rows[24][1].ToString();
                ViewState["LOGIN"] = dtblResources.Rows[20][1].ToString();
                ViewState["ACCELIANT"] = dtblResources.Rows[25][1].ToString();
                ViewState["TRIAL"] = dtblResources.Rows[26][1].ToString();
                lblTrialList.Text = dtblResources.Rows[27][1].ToString();
                lblDashBoard.Text = dtblResources.Rows[28][1].ToString();
                lblUsers.Text = dtblResources.Rows[11][1].ToString();
                lblSDTM.Text = dtblResources.Rows[29][1].ToString();
                lblDSM.Text = dtblResources.Rows[30][1].ToString();
            }
            catch (Exception exp)
            {
                AccLogHandler.LogException(hinhTrialName.Value, exp);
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
        #endregion

        #region Get Configuration Information from Version.config
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetVersionDetails
        Description   : Method is used to get the data from Version.config file
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetVersionDetails()
        {
            string defaultConfigFile = string.Empty;
            try
            {
                XmlDocument xmlConfigFile = new XmlDocument();
                if (Request.QueryString["TrialName"] != null)
                    strTrialName = Request.QueryString["TrialName"];
                lblTrialName.Text = Convert.ToString(ViewState["TRIAL"]) + " : " + Convert.ToString(Session["TrialName"]);
                xmlConfigFile.Load(HttpContext.Current.Server.MapPath("~\\Portal\\Version.Config"));
                if (xmlConfigFile.SelectSingleNode("configuration").SelectSingleNode("version") != null)
                {
                    //lblTrialName.ToolTip = Convert.ToString(Session["TrialName"]) + " (" + xmlConfigFile.SelectSingleNode("configuration/version").InnerText + " - " + xmlConfigFile.SelectSingleNode("configuration/releasedate").InnerText + " )";
                    lblVersion.Text = xmlConfigFile.SelectSingleNode("configuration/version").InnerText;
                }
            }
            catch (Exception exLogin)
            {
                AccLogHandler.LogException(strTrialName, exLogin);
            }
        }
        #endregion

        #region Get Configuration Information from Acceliant.config
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetPrivacyStatement
        Description   : Method is used to get the data from Acceliant.config file
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetPrivacyStatement()
        {
            string defaultConfigFile = string.Empty;
            try
            {
                XmlDocument xmlConfigFile = new XmlDocument();
                if (Request.QueryString["TrialName"] != null)
                    strTrialName = Request.QueryString["TrialName"];

                xmlConfigFile.Load(HttpContext.Current.Server.MapPath("~\\Acceliant.Config"));
                if (xmlConfigFile.SelectSingleNode("configuration/copyrights/organization") != null)
                {
                    hinhHelpFileName.Value = xmlConfigFile.SelectSingleNode("configuration/helpfile/name").InnerText;
                }
            }
            catch (Exception exLogin)
            {
                AccLogHandler.LogException(strTrialName, exLogin);
            }
        }
        #endregion

        #region Get the permitted action for resource
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetPermittedActionForResources
        Description   : Method is used to get the permitted action for resource
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetPermittedActionForResources()
        {
            string strUserName = string.Empty;
            string strQuery = string.Empty;
            DataTable dtblPrivilege = null;

            hinhTeamSite.Value = "0";
            hinhSubjects.Value = "0";
            hinhQueries.Value = "0";
            hinhCoding.Value = "0";
            hinhExport.Value = "0";
            hinhSpider.Value = "0";
            hinhReport.Value = "0";
            hinhDocs.Value = "0";
            hinhSites.Value = "0";
            hinhUsers.Value = "0";
            hinhePRO.Value = "0";
            hinhLMS.Value = "0";
            hinhSDTM.Value = "0";
            hinhDSM.Value = "0";
            Role objCommonRole = null;
            try
            {
                dtblPrivilege = new DataTable();
                objCommonRole = new Role();
                // Team Site
                if (intUserRoleID != 12)
                {
                    dtblPrivilege = objCommonRole.GetSubGroupPrivilege(strTrialName, strClientID, Convert.ToInt32(intUserRoleID), Convert.ToInt32(Permission.Teamsite));
                    foreach (DataRow drowPrivilege in dtblPrivilege.Rows)
                    {
                        if (drowPrivilege["PERMISSION"].ToString() == "1")
                            hinhTeamSite.Value = drowPrivilege["PERMISSION"].ToString();
                    }
                }
                else
                    pnlTrial2.Visible = false;
                dtblPrivilege = null;
                // Subjects
                dtblPrivilege = objCommonRole.GetSubGroupPrivilege(strTrialName, strClientID, Convert.ToInt32(intUserRoleID), Convert.ToInt32(Permission.Subjects));
                foreach (DataRow drowPrivilege in dtblPrivilege.Rows)
                {
                    if (drowPrivilege["PERMISSION"].ToString() == "1")
                        hinhSubjects.Value = drowPrivilege["PERMISSION"].ToString();
                }
                dtblPrivilege = null;
                // To hide subject menu when view subject data privilege is uncheked
                using (dtblPrivilege = Acceliant.CoreLibrary.Role.GetGlobalPrivilege(intUserRoleID, strClientID, "2100"))
                if (dtblPrivilege.Rows.Count > 0)
                {
                    if (dtblPrivilege.Rows[0]["PERMISSION"].ToString() == "0")
                        hinhSubjects.Value = dtblPrivilege.Rows[0]["PERMISSION"].ToString();
                }
                dtblPrivilege = null;
                // Queries
                if (intUserRoleID != 12)
                {
                    dtblPrivilege = objCommonRole.GetSubGroupPrivilege(strTrialName, strClientID, Convert.ToInt32(intUserRoleID), Convert.ToInt32(Permission.Queries));
                    foreach (DataRow drowPrivilege in dtblPrivilege.Rows)
                    {
                        if (drowPrivilege["PERMISSION"].ToString() == "1")
                            hinhQueries.Value = drowPrivilege["PERMISSION"].ToString();
                    }
                    dtblPrivilege = null;
                    // Coding
                    dtblPrivilege = objCommonRole.GetSubGroupPrivilege(strTrialName, strClientID, Convert.ToInt32(intUserRoleID), Convert.ToInt32(Permission.Coding));
                    foreach (DataRow drowPrivilege in dtblPrivilege.Rows)
                    {
                        if (drowPrivilege["PERMISSION"].ToString() == "1")
                            hinhCoding.Value = drowPrivilege["PERMISSION"].ToString();
                    }
                    dtblPrivilege = null;
                    // Export
                    dtblPrivilege = objCommonRole.GetSubGroupPrivilege(strTrialName, strClientID, Convert.ToInt32(intUserRoleID), Convert.ToInt32(Permission.Export));
                    foreach (DataRow drowPrivilege in dtblPrivilege.Rows)
                    {
                        if (drowPrivilege["PERMISSION"].ToString() == "1")
                            hinhExport.Value = drowPrivilege["PERMISSION"].ToString();
                    }
                    dtblPrivilege = null;
                    // Spider
                    dtblPrivilege = objCommonRole.GetSubGroupPrivilege(strTrialName, strClientID, Convert.ToInt32(intUserRoleID), Convert.ToInt32(Permission.Spider));
                    foreach (DataRow drowPrivilege in dtblPrivilege.Rows)
                    {
                        if (drowPrivilege["PERMISSION"].ToString() == "1")
                            hinhSpider.Value = drowPrivilege["PERMISSION"].ToString();
                    }
                    dtblPrivilege = null;
                    // Reports
                    dtblPrivilege = objCommonRole.GetSubGroupPrivilege(strTrialName, strClientID, Convert.ToInt32(intUserRoleID), Convert.ToInt32(Permission.Reports));
                    foreach (DataRow drowPrivilege in dtblPrivilege.Rows)
                    {
                        if (drowPrivilege["PERMISSION"].ToString() == "1")
                            hinhReport.Value = drowPrivilege["PERMISSION"].ToString();
                    }
                    dtblPrivilege = null;
                    // Docs
                    dtblPrivilege = objCommonRole.GetSubGroupPrivilege(strTrialName, strClientID, Convert.ToInt32(intUserRoleID), Convert.ToInt32(Permission.Docs));
                    foreach (DataRow drowPrivilege in dtblPrivilege.Rows)
                    {
                        if (drowPrivilege["PERMISSION"].ToString() == "1")
                            hinhDocs.Value = drowPrivilege["PERMISSION"].ToString();
                    }
                    dtblPrivilege = null;
                    // Sites
                    dtblPrivilege = objCommonRole.GetSubGroupPrivilege(strTrialName, strClientID, Convert.ToInt32(intUserRoleID), Convert.ToInt32(Permission.Sites));
                    foreach (DataRow drowPrivilege in dtblPrivilege.Rows)
                    {
                        if (drowPrivilege["PERMISSION"].ToString() == "1")
                            hinhSites.Value = drowPrivilege["PERMISSION"].ToString();
                    }
                    dtblPrivilege = null;
                    // Users
                    dtblPrivilege = objCommonRole.GetSubGroupPrivilege(strTrialName, strClientID, Convert.ToInt32(intUserRoleID), Convert.ToInt32(Permission.Users));
                    foreach (DataRow drowPrivilege in dtblPrivilege.Rows)
                    {
                        if (drowPrivilege["PERMISSION"].ToString() == "1")
                            hinhUsers.Value = drowPrivilege["PERMISSION"].ToString();
                    }
                    dtblPrivilege = null;
                    // ePRO
                    dtblPrivilege = objCommonRole.GetSubGroupPrivilege(strTrialName, strClientID, Convert.ToInt32(intUserRoleID), Convert.ToInt32(Permission.ePRo));
                    foreach (DataRow drowPrivilege in dtblPrivilege.Rows)
                    {
                        if (drowPrivilege["PERMISSION"].ToString() == "1")
                            hinhePRO.Value = drowPrivilege["PERMISSION"].ToString();
                    }
                    dtblPrivilege = null;
                    // LMS
                    dtblPrivilege = objCommonRole.GetSubGroupPrivilege(strTrialName, strClientID, Convert.ToInt32(intUserRoleID), Convert.ToInt32(Permission.LMS));
                    foreach (DataRow drowPrivilege in dtblPrivilege.Rows)
                    {
                        if (drowPrivilege["PERMISSION"].ToString() == "1")
                            hinhLMS.Value = drowPrivilege["PERMISSION"].ToString();
                    }
                    // SDTM
                    dtblPrivilege = objCommonRole.GetSubGroupPrivilege(strTrialName, strClientID, Convert.ToInt32(intUserRoleID), Convert.ToInt32(Permission.SDTM));
                    foreach (DataRow drowPrivilege in dtblPrivilege.Rows)
                    {
                        if (drowPrivilege["PERMISSION"].ToString() == "1")
                            hinhSDTM.Value = drowPrivilege["PERMISSION"].ToString();
                    }
                    // DSM
                    dtblPrivilege = objCommonRole.GetSubGroupPrivilege(strTrialName, strClientID, Convert.ToInt32(intUserRoleID), Convert.ToInt32(Permission.DSM));
                    foreach (DataRow drowPrivilege in dtblPrivilege.Rows)
                    {
                        if (drowPrivilege["PERMISSION"].ToString() == "1")
                            hinhDSM.Value = drowPrivilege["PERMISSION"].ToString();
                    }
                }

            }
            catch (Exception exTrialID)
            {
                AccLogHandler.LogException(strTrialName, exTrialID);
                dtblPrivilege = null;
            }
            finally
            {
                if (objCommonRole != null)
                {
                    objCommonRole = null;
                }
                if (dtblPrivilege != null)
                {
                    dtblPrivilege.Dispose();
                }
            }
        }
        #endregion
        #region GetDataFromConfig
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetDataFromConfig
        Description : This Method is used to Get the config file data
        Author : Vasanth Manoharan
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetDataFromConfig()
        {

            string lstrResult = string.Empty;
            try
            {
                Common objCommon = new Common();
                XmlDocument xmlConfigFile = new XmlDocument();
                objCommon.GetDataFromConfig(strTrialName, ref xmlConfigFile);
                if (xmlConfigFile.SelectSingleNode("configuration/globalization/Language") != null)
                {
                    if (xmlConfigFile.SelectSingleNode("configuration/ProtocolInfo/filename") != null)
                        lstrResult = xmlConfigFile.SelectSingleNode("configuration/ProtocolInfo/filename").InnerText;
                }
                return lstrResult.ToString();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return lstrResult.ToString();
            }
        }
        #endregion GetDataFromConfig
    }
}
