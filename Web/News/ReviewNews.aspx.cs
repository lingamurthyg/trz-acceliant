/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : News
File Name : ReviewNews.aspx.cs
Type : User Interface 
Description : This class is used to add/update News Article
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 17-Oct-2012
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
namespace Acceliant.News
{
    public partial class ReviewNews : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        public string strLanguage = string.Empty;
        char chrMode = 'N';
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        public string strIsEnglish = "true";
        string strEditPermission = string.Empty;
        string strDeletePermission = string.Empty;
        string strPublishPermission = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            if (!IsPostBack)
            {
                Localization();
                #region "Get News Info"
                GetNewsInfo();
                #endregion "Get News Info" 

            }
            this.txtHeadLine.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            this.txtArticleBody.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            if (strDeletePermission == "1")
                cmdDelete.Visible = true;
            else
                cmdDelete.Visible = false;
            if (strPublishPermission == "1")
                cmdSubmit.Visible = true;
            else
                cmdSubmit.Visible = false;
            if (strEditPermission == "1")
                cmdSaveAsDraft.Visible = true;
            else
                cmdSaveAsDraft.Visible = false;
            cmdDelete.Attributes.Add("onclick", "return confirm('" + ViewState["RES_MSG_DELETEARTICLEPERMANENTLY"].ToString() + "')");
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetNewsInfo
        Description : This Method is used to get news info
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetNewsInfo()
        {
            IDataReader ldrdrNews = null;
            string lstrSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                IDbConnection ldconNews = objDBHelper.GetConnObject();
                lstrSelectQuery = "SELECT NEWSTITLE, NEWSDESCRIPTION FROM NEWSPAGEMASTERS WHERE ISDELETED = '0' AND NEWSITEMID = '" + Convert.ToString(ViewState["NewsId"]) + "'";
                ldrdrNews = objDBHelper.ExecuteDataReader(lstrSelectQuery, ldconNews);
                while (ldrdrNews.Read())
                {
                    txtHeadLine.Text = Convert.ToString(ldrdrNews["NEWSTITLE"]);
                    txtArticleBody.Text = Convert.ToString(ldrdrNews["NEWSDESCRIPTION"]);
                }
            }
            catch (Exception ExGetGroupInfo)
            {
                AccLogHandler.LogException(strTrialName, ExGetGroupInfo);
            }
            finally
            {
                if (ldrdrNews != null)
                {
                    ldrdrNews.Dispose();
                    ldrdrNews = null;
                }
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description : This Method is used to get permission for the users
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {
            DataTable dtblRole = new DataTable();
            int intRoleId = 0;
            try
            {
                Role objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "1202,1203,1201");
                if (dtblRole.Rows.Count > 0)
                {
                    strEditPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    strDeletePermission = dtblRole.Rows[1]["PERMISSION"].ToString();
                    strPublishPermission = dtblRole.Rows[2]["PERMISSION"].ToString();
                    ViewState["strEditPermission"] = strEditPermission;
                    ViewState["strDeletePermission"] = strDeletePermission;
                    ViewState["strPublishPermission"] = strPublishPermission;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                dtblRole.Dispose();
            }
        }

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
                if (!strLanguage.ToUpper().Equals("ENGLISH"))
                    strIsEnglish = "false";
                if (Request.QueryString["Mode"] != null)
                    ViewState["Mode"] = Request.QueryString["Mode"].ToString();
                if (ViewState["Mode"] != null)
                    chrMode = Convert.ToChar(ViewState["Mode"]);
                if (Request.QueryString["NewsId"] != null)
                    ViewState["NewsId"] = Request.QueryString["NewsId"].ToString();
                lblMessage.Visible = false;
                if (Convert.ToString(ViewState["strEditPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strEditPermission = ViewState["strEditPermission"].ToString();
                    strDeletePermission = ViewState["strDeletePermission"].ToString();
                    strPublishPermission = ViewState["strPublishPermission"].ToString();
                }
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
        Description : This Method used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            DataTable dtblResources = new DataTable();
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[21];
                strarrResourceId[0] = "RES_LBL_DISPLAYUNPUBNEWSDETAILSPAGETITLE";
                strarrResourceId[1] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[2] = "RES_LBL_EDITUNPUBLISHEDARTICLE";
                strarrResourceId[3] = "RES_LBL_REQFIELDSMARKEDWITHASTERIK";
                strarrResourceId[4] = "RES_LBL_EDITUNPUBLISHEDARTICLE";
                strarrResourceId[5] = "RES_LBL_HEADLINE";
                strarrResourceId[6] = "RES_LBL_ARTICLEBODY";
                strarrResourceId[7] = "RES_BTN_PUBLISH";
                strarrResourceId[8] = "RES_BTN_SAVECHANGES";
                strarrResourceId[9] = "RES_LBL_CANCEL";
                strarrResourceId[10] = "RES_MSG_ARTICLEHEADLINEEMPTY";
                strarrResourceId[11] = "RES_MSG_HEADLINECHARLENGTHLIMIT";
                strarrResourceId[12] = "RES_MSG_ARTICLEBODYEMPTY";
                strarrResourceId[13] = "RES_MSG_ARTICLECHARLENGTHLIMIT";
                strarrResourceId[14] = "RES_MSG_SUBMITARTICLEFORPUBLISHING";
                strarrResourceId[15] = "RES_MSG_SAVETHEARTICLE";
                strarrResourceId[16] = "RES_BTN_DELETE";
                strarrResourceId[17] = "RES_LBL_SUBMITTEDBY";
                strarrResourceId[18] = "RES_MSG_ARTICLEHASBEENSAVED";
                strarrResourceId[19] = "RES_MSG_ARTICLESENTTOPUBLISHER";
                strarrResourceId[20] = "RES_MSG_DELETEARTICLEPERMANENTLY";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                if(dtblResources.Rows.Count>0)
                {
                    this.Page.Title = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    vsumCreateArticle.HeaderText = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    lblCreateArticleHeading.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    lblMsgMandatory.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    lblTableHeading.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    lblHeadLine.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    lblArticleBody.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    cmdSubmit.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    cmdSaveAsDraft.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    cmdCancel.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    cmdDelete.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                    hinhHeadLineErrMsg.Value = dtblResources.Rows[10]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                    hinhHeadLineErrMsg.Value = dtblResources.Rows[12]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_SUBMITARTICLEFORPUBLISHING"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                    ViewState["Drafted"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_SAVETHEARTICLE"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                    lblSubmittedBy.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                    ViewState["Submitted"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_DELETEARTICLEPERMANENTLY"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                }
                
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FuncDraft
        Description : This Method used to submit the article for review and publish
        Author : GOWRISHANKAR S
        Arguments : strArticleType
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool FuncDraft()
        {
            string strNewsTitle = txtHeadLine.Text.Trim().Replace("'", "''");
            string strNewsDesc = txtArticleBody.Text.Trim().Replace("'", "''");
            string strSQL = string.Empty;
            int intExeucteResult = 0;
            string strUTCDateTime = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strUTCDateTime = TimeZoneUtility.GetUTC();
                strSQL = "UPDATE NEWSPAGEMASTERS SET NEWSTITLE = '" + strNewsTitle + "' , NEWSDESCRIPTION = '" + strNewsDesc + "', STATUS = 'y'  WHERE NEWSITEMID = '" + ViewState["NewsId"].ToString() + "'";
                intExeucteResult = objDBHelper.ExecuteNonQuery(strSQL);
                return true;
            }
            catch (Exception ExSaveArticle)
            {
                AccLogHandler.LogException(strTrialName, ExSaveArticle);
                return false;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FuncSubmit
        Description : This Method used to publish the article
        Author : GOWRISHANKAR S
        Arguments : strArticleType
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool FuncSubmit()
        {
            string strNewsTitle = txtHeadLine.Text.Trim().Replace("'", "''");
            string strNewsDesc = txtArticleBody.Text.Trim().Replace("'", "''");
            string strSQL = string.Empty;
            int intExeucteResult = 0;
            string strUTCDateTime = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strUTCDateTime = TimeZoneUtility.GetUTC();
                strSQL = "INSERT INTO NEWSPAGEPUBLISHED (NEWSITEMID,NEWSTITLE,LOGINID,PUBLISHDATE,NEWSDESCRIPTION,ISDELETED)  values ('" + Convert.ToString(ViewState["NewsId"]) + "', '" + strNewsTitle + "', '" + strLoginID + "',";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = strSQL + "to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = strSQL + "convert(datetime,'" + strUTCDateTime + "')";
                strSQL = strSQL + ",'" + strNewsDesc + "',0)";
                intExeucteResult = objDBHelper.ExecuteNonQuery(strSQL);
                return true;
            }
            catch (Exception ExSaveArticle)
            {
                AccLogHandler.LogException(strTrialName, ExSaveArticle);
                return false;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : NavigateAway
        Description : This Method is used to Navigate away from the current page
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void NavigateAway()
        {
            //Server.Transfer("DraftArticles.aspx");
            Server.Transfer("ReviewNewsList.aspx?PageSelected=News&SORTBY=NewsDate&ORDERBY=DESC");
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FuncDelete
        Description : This Method is used to delete the selected draft article
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void FuncDelete()
        {
            if (ViewState["NewsId"] != null)
            {
                int intExeucteResult = 0;
                try
                {
                    DBHelper objDBHelper = new DBHelper(strTrialName);
                    intExeucteResult = objDBHelper.ExecuteNonQuery("UPDATE NEWSPAGEMASTERS SET ISDELETED = '1' WHERE NEWSITEMID = '" + ViewState["NewsId"].ToString() + "'");
                }
                catch (Exception exFuncDelete)
                {
                    AccLogHandler.LogException(strTrialName, exFuncDelete);
                }
                finally
                {
                }
            }
        }
        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            bool lblnStatus = true;
            try
            {
                lblnStatus = FuncSubmit();
            }
            catch (Exception ExcmdSubmit)
            {
                AccLogHandler.LogException(strTrialName, ExcmdSubmit);
            }
            NavigateAway();
        }
        protected void cmdSaveAsDraft_Click(object sender, EventArgs e)
        {
            try
            {
                if (FuncDraft())
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = Convert.ToString(ViewState["Drafted"]);
                }
                    //NavigateAway();
            }
            catch (Exception ExcmdSaveAsDraft)
            {
                AccLogHandler.LogException(strTrialName, ExcmdSaveAsDraft);
            }
        }

        protected void cmdDelete_Click(object sender, EventArgs e)
        {
            FuncDelete();
            NavigateAway();
        }


        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateAway();
        }

    }
}