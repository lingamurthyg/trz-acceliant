/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AccePRO
File Name : EProSubjectList.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the subject created in Acceliant
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 13-Feb-2013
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
    public partial class EProSubjectList : System.Web.UI.Page
    {
        string strTrialName = string.Empty;
        string strSessionId = string.Empty;
        string strLoginID = string.Empty;
        string strTranId = string.Empty;
        string strSubjectId = string.Empty;
        string strCrfObjectId = string.Empty;
        string strSiteId = string.Empty;
        string strFormName = string.Empty;
        string strLanguage = string.Empty;
        DataTable dtblSubjectList = new DataTable();
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        private int intTotalRecords = 0;
        int intCurrentPage = 1;
        public string strColor = string.Empty;
        delegate void DelMethodWithParam(int strParam);

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                DelMethodWithParam delParam = new DelMethodWithParam(GetSubjectList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;

                strLanguage = Session["Language"].ToString();
                hinhTrialName.Value = Session["TrialName"].ToString();
                strTrialName = hinhTrialName.Value.ToString();
                hinhSessionId.Value = Session["SESSIONID"].ToString();
                strSessionId = hinhSessionId.Value.ToString();
                hinhLoginId.Value = Session["LoginID"].ToString();
                strLoginID = hinhLoginId.Value.ToString();
                Acceliant.CoreLibrary.Login objLogin = new Acceliant.CoreLibrary.Login();
                bool blnStatus = false;
                blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                if (!blnStatus)
                {
                    Session["TranID"] = "CTP004";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                    return;
                }
                if (Request.QueryString["TRANID"] != null)
                    hinhTranId.Value = Request.QueryString["TRANID"].ToString();
                strTranId = hinhTranId.Value.ToString();
                Localization();
                if (!(Page.IsPostBack))
                {
                    if (Request.QueryString["txtSubjectId"] != null)
                        hinhSubjectId.Value = Request.QueryString["txtSubjectId"].ToString();
                    if (Request.QueryString["hinhCrfObjectId"] != null)
                        hinhCrfObjectId.Value = Request.QueryString["hinhCrfObjectId"].ToString();
                    if (Request.QueryString["hinhSiteID"] != null)
                        hinhSiteID.Value = Request.QueryString["hinhSiteID"].ToString();
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    GetSubjectList(1);
                }
                GridViewRow gvRow = dbgSubjectList.HeaderRow;
                string lstrtxtSearchSubjectClientID = "txtSearchSubject";
                if (gvRow != null)
                {
                    TextBox txtSearchSubject = (TextBox)gvRow.Cells[0].FindControl("txtSearchSubject");
                    lstrtxtSearchSubjectClientID = txtSearchSubject.ClientID;
                }
                lnkAButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='A*';");
                lnkBButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='B*';");
                lnkCButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='C*';");
                lnkDButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='D*';");
                lnkEButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='E*';");
                lnkFButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='F*';");
                lnkGButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='G*';");
                lnkHButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='H*';");
                lnkIButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='I*';");
                lnkJButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='J*';");
                lnkKButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='K*';");
                lnkLButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='L*';");
                lnkMButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='M*';");
                lnkNButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='N*';");
                lnkOButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='O*';");
                lnkPButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='P*';");
                lnkQButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='Q*';");
                lnkRButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='R*';");
                lnkSButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='S*';");
                lnkTButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='T*';");
                lnkUButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='U*';");
                lnkVButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='V*';");
                lnkWButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='W*';");
                lnkXButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='X*';");
                lnkYButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='Y*';");
                lnkZButton.Attributes.Add("onclick", "document.getElementById('" + lstrtxtSearchSubjectClientID + "').value='Z*';");
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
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
                this.Page.Title = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTLIST", ref lstrResourceDesc);
                ViewState["lblHeading"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LNK_SUBJECTS", ref lstrResourceDesc);
                //ViewState["lblHeading"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SUBIDSUBLIST", ref lstrResourceDesc);
                lblEproSubjectAddToCopy.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ADDTOCOPYSUBLIST", ref lstrResourceDesc);
                lblEproSubjects.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTS", ref lstrResourceDesc); 
                lblWildcardSearch.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_WILDCARDSEARCHRETURNS", ref lstrResourceDesc);
                cmdShowUp.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LNK_SHOW", ref lstrResourceDesc); 
                cmdShowUp.ToolTip = cmdShowUp.Text;
                cmdReset.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RESET", ref lstrResourceDesc); 
                ViewState["RES_BTN_ADD"] = objGlobalization.GetResourceLabel(strLanguage, "RES_BTN_ADD", ref lstrResourceDesc);
                lnkAButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSA", ref lstrResourceDesc);
                lnkBButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSB", ref lstrResourceDesc);
                lnkCButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSC", ref lstrResourceDesc);
                lnkDButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSD", ref lstrResourceDesc);
                lnkEButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSE", ref lstrResourceDesc);
                lnkFButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSF", ref lstrResourceDesc);
                lnkGButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSG", ref lstrResourceDesc);
                lnkHButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSH", ref lstrResourceDesc);
                lnkIButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSI", ref lstrResourceDesc);
                lnkJButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSJ", ref lstrResourceDesc);
                lnkKButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSK", ref lstrResourceDesc);
                lnkLButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSL", ref lstrResourceDesc);
                lnkMButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSM", ref lstrResourceDesc);
                lnkNButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSN", ref lstrResourceDesc);
                lnkOButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSO", ref lstrResourceDesc);
                lnkPButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSP", ref lstrResourceDesc);
                lnkQButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSQ", ref lstrResourceDesc);
                lnkRButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSR", ref lstrResourceDesc);
                lnkSButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSS", ref lstrResourceDesc);
                lnkTButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTST", ref lstrResourceDesc);
                lnkUButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSU", ref lstrResourceDesc);
                lnkVButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSV", ref lstrResourceDesc);
                lnkWButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSW", ref lstrResourceDesc);
                lnkXButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSX", ref lstrResourceDesc);
                lnkYButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSY", ref lstrResourceDesc);
                lnkZButton.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSUBJECTSZ", ref lstrResourceDesc);
                ViewState["RES_CRFTRCKPGDTLS_SUBID"] = objGlobalization.GetResourceLabel(strLanguage, "RES_CRFTRCKPGDTLS_SUBID", ref lstrResourceDesc);
                ViewState["RES_LBL_SITE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SITE", ref lstrResourceDesc);
                ViewState["RES_LBL_ERROR"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ERROR", ref lstrResourceDesc);
                ViewState["RES_MSG_NOSUBJECTSAVAILABLE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_NOSUBJECTSAVAILABLE", ref lstrResourceDesc);
            }
            catch (Exception ExLocalilzation)
            {
                AccLogHandler.LogException(strTrialName, ExLocalilzation);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSubjectList
        Description : This Method is used to get the subject list
        Author : GOWRISHANKAR S
        Arguments : int pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetSubjectList(int pIntCurrentPage)
        {
            string strError = string.Empty;
            string strFilter = string.Empty;
            string strFilterScreen = string.Empty;
            string strFinal = string.Empty;
            try
            {
                EProCommon objEproCommon = new EProCommon();
                GridViewRow gvRow = dbgSubjectList.HeaderRow;
                if (gvRow != null)
                {
                    TextBox txtSearchSubject = (TextBox)gvRow.Cells[0].FindControl("txtSearchSubject");
                    //if (Convert.ToString(ViewState["txtSearchSubject"]) != string.Empty)
                    //{
                    //    txtSearchSubject.Text = Convert.ToString(ViewState["txtSearchSubject"]);
                    //}
                    strFinal = txtSearchSubject.Text.Trim().ToUpper();

                    if (!txtSearchSubject.Text.Trim().Equals(""))
                    {
                        if (strFinal.IndexOf("*") > 0)
                        {
                            strFinal = strFinal.Substring(0, (strFinal.Length - 1));
                            strFilter = " UPPER(CRFD.SUBJECTID) LIKE '" + strFinal + "%' AND ";
                            strFilterScreen = " UPPER(CRFD.SCREENINGID) LIKE '" + strFinal + "%' AND ";
                        }
                        else
                        {
                            strFilter = " UPPER(CRFD.SUBJECTID) LIKE '" + strFinal + "' AND ";
                            strFilterScreen = " UPPER(CRFD.SCREENINGID) LIKE '" + strFinal + "' AND ";
                        }
                    }
                    ViewState["txtSearchSubject"] = txtSearchSubject.Text.Trim();
                }
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                bool retVal = objEproCommon.GetSubjectList(strTrialName, strFilter, strFilterScreen, ref dtblSubjectList, ref strError, intStartNum, intEndNum, ref intTotalRecords);
                lblHeading.Text = Convert.ToString(ViewState["lblHeading"]) + " (" + intTotalRecords.ToString() + ")";
                //lblFound.Text = intTotalRecords.ToString();
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                DataView dviw = dtblSubjectList.DefaultView;
                dbgSubjectList.DataSource = dviw;
                dbgSubjectList.DataBind();
                if (dtblSubjectList.Rows.Count == 0)
                    lblEproMessage.Text = Convert.ToString(ViewState["RES_MSG_NOSUBJECTSAVAILABLE"]);
                else
                    lblEproMessage.Text = "";
            }
            catch (Exception ExGetSubjectList)
            {
                AccLogHandler.LogMessage(strTrialName, ExGetSubjectList.ToString());
                MessageBox.Show(Convert.ToString(ViewState["RES_LBL_ERROR"]) + ExGetSubjectList.ToString());
            }

        }

        protected void dbgSubjectList_ItemCreated(object sender, DataGridItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                strSubjectId = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "SUBJECTID"));
                strCrfObjectId = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "CRFOBJECTID"));
                strSiteId = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "SITEID"));
                Button myBtn = (Button)e.Item.FindControl("btnAdd");
                string strFng = "javascript:return SelectSubjectID('" + strSubjectId + "', '" + strCrfObjectId + "',  '" + strSiteId + "')";
                myBtn.Attributes.Add("onClick", strFng);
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
            ViewState["txtSearchSubject"] = string.Empty;
            GridViewRow gvRow = dbgSubjectList.HeaderRow;
            if (gvRow != null)
            {
                TextBox txtSearchSubject = (TextBox)gvRow.Cells[0].FindControl("txtSearchSubject");
                txtSearchSubject.Text = string.Empty;
            }
            GetSubjectList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void cmdShowUp_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkAButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkBButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkCButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkDButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkEButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkFButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkGButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkHButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkIButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkJButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkKButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkLButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkMButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkNButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkOButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkPButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkQButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkRButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkSButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkTButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkUButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkVButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkWButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkXButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkYButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void lnkZButton_Click(object sender, EventArgs e)
        {
            GetSubjectList(1);
            ctlCustomPaging.FillPagination();
        }

        protected void dbgSubjectList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblSubjectHeader = (Label)e.Row.Cells[0].FindControl("lblSubjectHeader");
                    Label lblSiteHeader = (Label)e.Row.Cells[1].FindControl("lblSiteHeader");
                    TextBox txtSearchSubject = (TextBox)e.Row.Cells[0].FindControl("txtSearchSubject");
                    txtSearchSubject.Text = Convert.ToString(ViewState["txtSearchSubject"]);
                    lblSubjectHeader.Text = Convert.ToString(ViewState["RES_CRFTRCKPGDTLS_SUBID"]);
                    lblSiteHeader.Text = Convert.ToString(ViewState["RES_LBL_SITE"]);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblSubjectID = (Label)e.Row.Cells[0].FindControl("lblSubjectID");
                    Label lblSiteID = (Label)e.Row.Cells[0].FindControl("lblSiteID");
                    lblSubjectID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTID"));
                    lblSiteID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    Button cmdAdd = (Button)e.Row.Cells[2].FindControl("cmdAdd");
                    cmdAdd.Text = Convert.ToString(ViewState["RES_BTN_ADD"]);
                    strSubjectId = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTID"));
                    strCrfObjectId = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CRFOBJECTID"));
                    strSiteId = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                    string strFng = "javascript:return SelectSubjectID('" + strSubjectId + "', '" + strCrfObjectId + "',  '" + strSiteId + "')";
                    cmdAdd.Attributes.Add("onClick", strFng);
                }
            }
            catch(Exception ExdbgSubjectListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgSubjectListRowDataBound);
            }
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }
    }
}