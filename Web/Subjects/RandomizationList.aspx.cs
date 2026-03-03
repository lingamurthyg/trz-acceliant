/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : RandimizationList.aspx.cs
Type : Trial Interface 
Description : This page is used to display randomized subject details and modify
Author : Venkatesan.k 
Copyright : Trianz
Current Version : 0.00
Created on : 4-October-2016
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

namespace Acceliant.Subjects
{
    public partial class RandomizationList : AcceliantMaster.AccSortingPage
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        public string strLanguage = string.Empty;
        public string strClientID = string.Empty;
        public string strViewRanSubjects = string.Empty;
        public string strRejectRanSubjects = string.Empty;    
        int intRecPerPage = 0;
        int intStartNum = 0;
        int intEndNum = 0;
        int intTotalRecords = 0;
        delegate void DelMethodWithParam(int strParam);
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                if (!IsPostBack)
                {
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    ViewState["SortExpression"] = "RNDMSUBJECTLIST.CRFOBJECTID ASC";
                    Localization();
                    GetGridDataList(1);
                    dbgGridDataList.Attributes["SortExpression"] = "RNDMSUBJECTLIST.CRFOBJECTID ASC,";
                }
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogException(strTrialName, exPageLoad);
            } 
        }
        private void Localization()
        {
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string[] strarrResourceId = new string[12];
            strarrResourceId[0] = "RES_LBL_FILTER";
            strarrResourceId[1] = "RES_LBL_RESET";
            strarrResourceId[2] = "RES_LBL_RPTSITEIDENTIFIER";
            strarrResourceId[3] = "RES_LBL_RPTSUBJECTIDSMALL";
            strarrResourceId[4] = "RES_LBL_GRTRTNAME";
            strarrResourceId[5] = "RES_LBL_DATE";
            strarrResourceId[6] = "RES_LBL_STATUS";
            strarrResourceId[7] = "RES_LBL_COMMENTS";
            strarrResourceId[8] = "RES_LBL_REJ";
            strarrResourceId[9] = "RES_MSG_CMTREJECT";
            strarrResourceId[10] = "RES_LBL_RANNUMLIST";
            strarrResourceId[11] = "RES_MSG_NORANSUB";
            using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId))
            {
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["SiteIdentifier"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["SubID"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["TrtName"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["Date"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["Status"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["Comments"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["Reject"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["CmtToReject"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["RanNumber"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["NoRanSub"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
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
                using (DataTable dtblTrials = Acceliant.CoreLibrary.Role.GetGlobalPrivilege(intRoleId, strClientID, "21003,21004"))
                    if (dtblTrials.Rows.Count > 0)
                    {
                        strViewRanSubjects = dtblTrials.Rows[0]["PERMISSION"].ToString();
                        strRejectRanSubjects = dtblTrials.Rows[1]["PERMISSION"].ToString();
                        ViewState["ViewRanSubjects"] = strViewRanSubjects;
                        ViewState["RejectRanSubjects"] = strRejectRanSubjects;
                    }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strClientID, ExGetPermissions);
            }
            
        }
        private void Initialize()
        {
            strLanguage = Session["Language"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLoginID = Session["LoginID"].ToString();
            strClientID = Convert.ToString(Session["ClientID"]);
            intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
            DelMethodWithParam delParam = new DelMethodWithParam(GetGridDataList);
            //Set method reference to a user control delegate
            this.ctlCustomPaging.PageMethodWithParamRef = delParam;
            ctlCustomPaging.intRecPerPage = intRecPerPage;

            GetPermissions();
            #region "Page Permissions"
            if (strRejectRanSubjects == "1")
                ViewState["RejectPermission"] = "Can Reject";
            else
                ViewState["RejectPermission"] = "Cannot Reject";
            #endregion "Page Permissions"
        }


        protected void dbgGridDataList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string pstrcomments = string.Empty;
            try
            {
                if (e.CommandName.Equals("REJECT"))
                {
                    GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                    TextBox txtComments = (TextBox)row.Cells[6].FindControl("txtcomments");
                    Label lblComments = (Label)row.Cells[6].FindControl("lblComment");
                    Label lblRandomNumber = (Label)row.Cells[0].FindControl("lblRandomNumber");
                    Label lblSubjectID = (Label)row.Cells[2].FindControl("lblSubjectID");
                    int iRandomId = Convert.ToInt32(e.CommandArgument);
                    if (txtComments.Text == "")
                    {
                        lblStatusMsg.Text = ViewState["CmtToReject"].ToString();
                    }
                    else
                    {
                        Acceliant.CoreLibrary.Randomization objRandom = new Acceliant.CoreLibrary.Randomization();
                        bool lblblnRetVal = objRandom.RejectRandomization(strTrialName, Convert.ToString(iRandomId), txtComments.Text, Convert.ToString(lblSubjectID.Text), Convert.ToString(Session["DEVICETYPE"]), Convert.ToString(ViewState["VERSIONID"]), strLanguage, strLoginID);
                        if(lblblnRetVal == true)
                            GetGridDataList(1);
                    }
                    
                }
            }
            catch (Exception exdbgRandomizationList_RowCommand)
            {
                AccLogHandler.LogException(strTrialName, exdbgRandomizationList_RowCommand);
            }
        }

        protected void dbgGridDataList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkRandomNumberHeader = (LinkButton)e.Row.Cells[0].FindControl("lnkRandomNumberHeader");
                    LinkButton lnkSiteIdentifierHeader = (LinkButton)e.Row.Cells[1].FindControl("lnkSiteIdentifierHeader");
                    LinkButton lnksubjectIDHeader = (LinkButton)e.Row.Cells[2].FindControl("lnksubjectIDHeader");
                    Label lbltrtnameHeader = (Label)e.Row.Cells[3].FindControl("lbltrtnameHeader");
                    Label lblDateHeader = (Label)e.Row.Cells[4].FindControl("lblDateHeader");
                    Label lblstatusHeader = (Label)e.Row.Cells[5].FindControl("lblstatusHeader");
                    Label lblCommentHeader = (Label)e.Row.Cells[6].FindControl("lblCommentHeader");
                    Label lblHeaderSave = (Label)e.Row.Cells[8].FindControl("lblHeaderSave");
                    Label lblContainerHeader = (Label)e.Row.Cells[7].FindControl("lblContainerID");

                    lnkRandomNumberHeader.Text = ViewState["RanNumber"].ToString();
                    lnkSiteIdentifierHeader.Text = ViewState["SiteIdentifier"].ToString();
                    lnksubjectIDHeader.Text = ViewState["SubID"].ToString();
                    lbltrtnameHeader.Text = ViewState["TrtName"].ToString();
                    lblDateHeader.Text = ViewState["Date"].ToString();
                    lblstatusHeader.Text = ViewState["Status"].ToString();
                    lblCommentHeader.Text = ViewState["Comments"].ToString();
                    lblHeaderSave.Text = ViewState["Reject"].ToString();
                    //lblContainerHeader.Text = "Container ID";


                    TextBox txtRandomNumber = (TextBox)e.Row.Cells[0].FindControl("txtRandomNumber");
                    TextBox txtSiteIdentifier = (TextBox)e.Row.Cells[1].FindControl("txtSiteIdentifier");
                    TextBox TextSubjectID = (TextBox)e.Row.Cells[2].FindControl("TextSubjectID");
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                    txtRandomNumber.Text = Convert.ToString(ViewState["txtRandomNumber"]);
                    txtSiteIdentifier.Text = Convert.ToString(ViewState["txtSiteIdentifier"]);
                    TextSubjectID.Text = Convert.ToString(ViewState["TextSubjectID"]);

                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblRandomNumber = (Label)e.Row.Cells[0].FindControl("lblRandomNumber");
                    Label lblsiteidentifier = (Label)e.Row.Cells[1].FindControl("lblsiteidentifier");
                    Label lblSubjectID = (Label)e.Row.Cells[2].FindControl("lblSubjectID");
                    Label lbltrtname = (Label)e.Row.Cells[3].FindControl("lbltrtname");
                    Label lblDate = (Label)e.Row.Cells[4].FindControl("lblDate");
                    Label lblSatus = (Label)e.Row.Cells[5].FindControl("lblSatus");
                    Label lblComment = (Label)e.Row.Cells[6].FindControl("lblComment");
                    Label lblContainer = (Label)e.Row.Cells[6].FindControl("lblcontainer");
                    TextBox txtComments = (TextBox)e.Row.Cells[6].FindControl("txtcomments");
                    ImageButton imgBtnEdit = (ImageButton)e.Row.Cells[7].FindControl("imgBtnEdit");
                    ImageButton imgBtnCancel = (ImageButton)e.Row.Cells[7].FindControl("imgBtnCancel");
                    ImageButton imgBtnSave = (ImageButton)e.Row.Cells[7].FindControl("imgBtnSave");
                    //lblRandomNumber.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RNDMID"));
                    lblRandomNumber.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RNDMNUM"));
                    lblsiteidentifier.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    lblSubjectID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTID"));
                    lbltrtname.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TREATMENTNAME"));
                    lblDate.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "MODIFIEDDATE"));
                    lblSatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS"));
                    lblComment.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "COMMENT"));
                    txtComments.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "COMMENT"));
                   // lblContainer.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CONTAINERID"));
                    if (lblSatus.Text == "Rejected")
                    {
                        imgBtnEdit.Visible = false;
                    }
                    if (Convert.ToString(ViewState["RejectPermission"]) == "Cannot Reject")
                    {
                        imgBtnEdit.Visible = false;
                    }
                    imgBtnEdit.Attributes.Add("onclick", "javascript:return btnEditShow('" + lblComment.ClientID + "','" + txtComments.ClientID + "','" + imgBtnEdit.ClientID + "','" + imgBtnSave.ClientID + "','" + imgBtnCancel.ClientID + "');");
                    imgBtnCancel.Attributes.Add("onclick", "javascript:return btnCancel('" + lblComment.ClientID + "','" + txtComments.ClientID + "','" + imgBtnEdit.ClientID + "','" + imgBtnSave.ClientID + "','" + imgBtnCancel.ClientID + "');");
                }
            }
            catch (Exception exdbgRandomizationList_RowDataBound)
            {
                AccLogHandler.LogException(strTrialName, exdbgRandomizationList_RowDataBound);
            }
        }

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            try
            {

                FilterGrid(new string[,] { { "txtRandomNumber", "RNDMNUM" }, { "txtSiteIdentifier", "SITEIDENTIFIER" }, { "TextSubjectID", "SUBJECTID" } });
                if (Convert.ToString(ViewState["FilterErrorMessage"]) != string.Empty)
                    Response.Write("<script>alert('" + Convert.ToString(ViewState["FilterErrorMessage"]) + "'  );</script>");
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset(new string[] { "txtRandomNumber", "txtSiteIdentifier", "TextSubjectID" });
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetGridDataList
       Description : To List Randomized subjects
       Author : Venkatesan k
       Arguments : pIntCurrentPage
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        protected override void  GetGridDataList(int pIntCurrentPage)
        {
            DataTable dtblTrials = null;
            string strResourceDesc = string.Empty;
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            intStartNum = 0;
            intEndNum = 0;
            string lstrTrtName = string.Empty;
            try
            {
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                Acceliant.CoreLibrary.Randomization objRandom = new Acceliant.CoreLibrary.Randomization();

                dtblTrials = objRandom.GetRandomizedSubjects(strTrialName,ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                if (dtblTrials.Rows.Count >= 1)
                {
                    DBHelper objDBHelper = new DBHelper(strTrialName);
                    Dictionary<int, string> dicTIDNm = new Dictionary<int, string>();

                    using (DataTable dtTIdNm = objDBHelper.FillDataTable("select TREATMENTID, TREATMENTNAME from RNDMTREATMENTS"))
                    {

                        if (dtTIdNm != null && dtTIdNm.Rows != null && dtTIdNm.Rows.Count > 0)
                        {
                            foreach (DataRow r in dtTIdNm.Rows)
                                dicTIDNm.Add(Convert.ToInt32(r["TREATMENTID"]), r["TREATMENTNAME"].ToString());
                        }
                    }

                    dtblTrials.Columns.Add("TREATMENTNAME");
                    string strTmp = string.Empty;
                    foreach (DataRow row in dtblTrials.Rows)
                    {
                        strTmp = row["TREATMENTID"].ToString();
                        Acceliant.CoreLibrary.Randomization.DecryptString(strTrialName, row["RNDMID"].ToString(), ref strTmp);
                        if(dicTIDNm.TryGetValue(Convert.ToInt32(strTmp), out strTmp)==true)
                            row["TREATMENTNAME"] = strTmp;
                    }
                }
                dbgGridDataList.EmptyDataText = ViewState["NoRanSub"].ToString();
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                lblTitle.Text = "Randomized Subject List" + " (" + intTotalRecords + ")";
                
                    dbgGridDataList.DataSource = dtblTrials;
                    dbgGridDataList.DataBind();
                   
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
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

    }
}