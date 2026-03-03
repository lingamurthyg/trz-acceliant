/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : News
File Name : CreateNews.aspx.cs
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
    public partial class CreateNews : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strTimeZone = string.Empty;
        public string strLanguage = string.Empty;
        char chrMode = 'N';
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strIsEnglish = "true";

        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            if (!IsPostBack)
            {
                Localization();    
            }
            this.txtArticleBody.Attributes.Add("onkeydown", "javascript:return BreakitUp();");
            this.txtHeadLine.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            this.txtArticleBody.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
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
                lblMessage.Visible = false;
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
                string[] strarrResourceId = new string[18];
                strarrResourceId[0] = "RES_LBL_CREATENEWS";
                strarrResourceId[1] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[2] = "RES_LBL_CREATEARTICLEFORSUBMISSION";
                strarrResourceId[3] = "RES_LBL_REQFIELDSMARKEDWITHASTERIK";
                strarrResourceId[4] = "RES_LBL_CREATEARTICLE";
                strarrResourceId[5] = "RES_LBL_HEADLINE";
                strarrResourceId[6] = "RES_LBL_ARTICLEBODY";
                strarrResourceId[7] = "RES_BTN_SUBMIT";
                strarrResourceId[8] = "RES_BTN_SAVEASDRAFT";
                strarrResourceId[9] = "RES_LBL_CANCEL";
                strarrResourceId[10] = "RES_MSG_ARTICLEHEADLINEEMPTY";
                strarrResourceId[11] = "RES_MSG_HEADLINECHARLENGTHLIMIT";
                strarrResourceId[12] = "RES_MSG_ARTICLEBODYEMPTY";
                strarrResourceId[13] = "RES_MSG_ARTICLECHARLENGTHLIMIT";
                strarrResourceId[14] = "RES_MSG_ARTICLESENTTOPUBLISHER";
                strarrResourceId[15] = "RES_MSG_ARTICLEHASBEENSAVED";
                strarrResourceId[16] = "RES_MSG_SUBMITARTICLEFORREVIEW";
                strarrResourceId[17] = "RES_MSG_SAVETHEARTICLE";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                if(dtblResources.Rows.Count>0)
                {
                    this.Page.Title = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    vsumCreateArticle.HeaderText = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    if (chrMode == 'N')
                        lblCreateArticleHeading.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    else
                        lblCreateArticleHeading.Text = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                    lblMsgMandatory.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    lblTableHeading.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    lblHeadLine.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    lblArticleBody.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    cmdSubmit.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    cmdSaveAsDraft.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    cmdCancel.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    hinhHeadLineErrMsg.Value = dtblResources.Rows[10]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                    hinhArticleBodyErrMsg.Value = dtblResources.Rows[12]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    ViewState["Submitted"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                    ViewState["Drafted"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_SUBMITARTICLEFORREVIEW"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_SAVETHEARTICLE"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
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
        Function Name : SaveArticle
        Description : This Method used to submit the article for review and publish
        Author : GOWRISHANKAR S
        Arguments : strArticleType
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool SaveArticle(char pchrStatus)
        {
            bool blnDraft = true;
            string strNewsTitle = txtHeadLine.Text.Trim().Replace("'", "''");
            string strNewsDesc = txtArticleBody.Text.Trim().Replace("'", "''");
            string strSQL = string.Empty;
            int intNewsItemId = 0;
            int intExeucteResult = 0;
            string strUTCDateTime = string.Empty;
            try
            {
                strUTCDateTime = TimeZoneUtility.GetUTC();
                DBHelper objDBHelper = new DBHelper(strTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = "SELECT NEWSITEMID.NEXTVAL FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = "SELECT NEXT VALUE FOR NEWSITEMID";
                intNewsItemId = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                strSQL = "INSERT INTO NEWSPAGEMASTERS (NEWSITEMID,NEWSTITLE,STATUS,LOGINID,NEWSDATE,NEWSDESCRIPTION,ISDELETED)  values ('"+intNewsItemId.ToString()+"', '"+strNewsTitle+"', '"+pchrStatus.ToString()+"','"+strLoginID+"',";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = strSQL + "to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = strSQL +  "convert(datetime,'" + strUTCDateTime + "')";
                strSQL = strSQL + ",'" + strNewsDesc + "',0)";
                intExeucteResult = objDBHelper.ExecuteNonQuery(strSQL);
                txtHeadLine.Text = "";
                txtArticleBody.Text = "";
                return blnDraft;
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
            Response.Redirect("MyDraftNewsList.aspx?PageSelected=News&SORTBY=publishdate&ORDERBY=DESC");
        }

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (SaveArticle('y'))
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = Convert.ToString(ViewState["Submitted"]);
                }
                    //NavigateAway();
            }
            catch (Exception ExcmdSubmit)
            {
                AccLogHandler.LogException(strTrialName, ExcmdSubmit);
            }
        }
        protected void cmdSaveAsDraft_Click(object sender, EventArgs e)
        {
            try
            {
                if (SaveArticle('n'))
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

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateAway();
        }

    }
}