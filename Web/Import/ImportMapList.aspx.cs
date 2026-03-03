using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.CoreLibrary;
namespace Acceliant.Import
{
    public partial class ImportMapList : System.Web.UI.Page
    {
        private string mstrLanguage = string.Empty;
        private string mstrClientID = string.Empty;
        private string mstrTrailName = string.Empty;
        private int mintTotalRecords = 0;
        DataTable mdtblsection = new DataTable();
        delegate void DelMethodWithParam(int strParam);
        int intRecPerPage = 0;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Default";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Initialize();
                    Localization();
                    GetImportMapList(1);
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
            }
        }
        /*
     --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author : Raguvaran
        Arguments : N/A
        Returns : N/A
    --------------------------------------------------------------------------------------------------------------------------------
    */
        private void Initialize()
        {
            try
            {
                mstrClientID = Convert.ToString(Session["ClientID"]);
                mstrLanguage = Session["Language"].ToString();
                mstrTrailName = Session["TrialName"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                DelMethodWithParam delParam = new DelMethodWithParam(GetImportMapList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }
        /*
    --------------------------------------------------------------------------------------------------------------------------------
    Function Name : Localization
    Description : This Method is used to assign localized text for controls and alerts
    Author : Raguvaran
    Arguments : N/A
    Returns : N/A
    --------------------------------------------------------------------------------------------------------------------------------
    */
        private void Localization()
        {
            try
            {
                GlobalizationManager lobjGlobalization = new GlobalizationManager();
                string[] lstrarrResourceId = { "RES_LBL_INDICATESMANDATORY", "RES_MSG_SUMMARYHEADING", "RES_LBL_IMPORTMAPLIST", "RES_LBL_MAPLIST", "RES_LBL_MAPNAME", "RES_LBL_MAPDESCRIPTION", "RES_LBL_CREATTIONDATE", "RES_LBL_DELIMITERTYPE", "RES_LBL_REMOVE" };
                using (DataTable ldtblResources = lobjGlobalization.GetMultipleResourceLabels(mstrLanguage, lstrarrResourceId))
                {
                    lblTitle.Text = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                  //  lblMsgMandatory.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    vsumimport.HeaderText = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    lblMaplist.Text = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    ViewState["MapName"] = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    ViewState["MapDescription"] = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    ViewState["CreationDate"] = ldtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    ViewState["DelimiterType"] = ldtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    ViewState["Remove"] = ldtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                }

            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }
        /*
 --------------------------------------------------------------------------------------------------------------------------------
 Function Name : GetImportMapList
 Description : This Method is used to Get all Import MapList
 Author : Raguvaran
 Arguments : N/A
 Returns : N/A
 --------------------------------------------------------------------------------------------------------------------------------
 */
        private void GetImportMapList(int pIntCurrentPage)
        {
            ImportData lobjImport = null;
            lobjImport = new ImportData();
            int lintStartNum = 0;
            int lintEndNum = 0;
            try
            {
                lintStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                lintEndNum = lintStartNum + intRecPerPage - 1;
                lobjImport.GetAllImportMaplist(Session["TrialName"].ToString(),lintStartNum,lintEndNum, ref mdtblsection,ref mintTotalRecords);
                ctlCustomPaging.intTotalRecords = mintTotalRecords;
                dbgImportMapList.DataSource = mdtblsection;
                dbgImportMapList.DataBind();

            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }

        protected void dbgImportMapList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblHMapName = (Label)e.Row.FindControl("lblHMapName");
                    Label lblHMapDescription = (Label)e.Row.FindControl("lblHMapDescription");
                    Label lblHCreationdate = (Label)e.Row.FindControl("lblHCreationdate");
                    Label lblHDelimiter = (Label)e.Row.FindControl("lblHDelimiter");
                    Label lblHeaderDelete = (Label)e.Row.FindControl("lblHeaderDelete");
                    lblHMapName.Text = ViewState["MapName"].ToString();
                    lblHMapDescription.Text = ViewState["MapDescription"].ToString();
                    lblHCreationdate.Text = ViewState["CreationDate"].ToString();
                    lblHDelimiter.Text = ViewState["DelimiterType"].ToString();
                    lblHeaderDelete.Text = ViewState["Remove"].ToString();
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink lnkMapName = (HyperLink)e.Row.FindControl("lnkMapName");
                    Label lblCreationdate = (Label)e.Row.FindControl("lblCreationdate");
                    Label lblDelimiter = (Label)e.Row.FindControl("lblDelimiter");
                    Label lblMapDescription = (Label)e.Row.FindControl("lblMapDescription");
                    lnkMapName.Text = (string)DataBinder.Eval(e.Row.DataItem, "MAPNAME");
                    lnkMapName.NavigateUrl = "CreateImportMap.aspx?PageSelected=ImportMapList&Type=D&Module=Import&MapID=" + (Int32)DataBinder.Eval(e.Row.DataItem, "MAPID");
                    lblCreationdate.Text = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "CREATIONDATE")).ToString();
                    lblDelimiter.Text = (string)DataBinder.Eval(e.Row.DataItem, "DELIMITER");
                    lblMapDescription.Text = (string)DataBinder.Eval(e.Row.DataItem, "MAPDESCRIPTION");
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }

        protected void dbgImportMapList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            ImportData lobjImport = null;
            try
            {
                lobjImport = new ImportData();
                if (e.CommandName.Equals("DELETEMAPLIST"))
                {
                    lobjImport.DeleteImportMap(Session["TrialName"].ToString(), e.CommandArgument.ToString());
                    GetImportMapList(1);
                }

            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }

        }
    }
}