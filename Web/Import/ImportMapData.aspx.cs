using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;
using Acceliant;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.CoreLibrary;
namespace Acceliant.Import
{
    public partial class ImportMapData : AccPage
    {
        private ImportData mobjImport = null;
        private DataSet mdsMapList = null;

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
                    GetImportMapList();
                    GetAllVisitSection();
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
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
                //mstrClientID = Convert.ToString(Session["ClientID"]);
                mstrLanguage = Session["Language"].ToString();
                //  mstrTrailName = Session["TrialName"].ToString();
                fuFlatfile.Enabled = false;
                cmdPartialImport.Style["display"] = "none";
                rblPartialImport.Style["display"] = "none";
                txtRowFrom.Style["display"] = "none";
                txtRowTo.Style["display"] = "none";
                lblRowFrom.Style["display"] = "none";
                lblRowTo.Style["display"] = "none";
                // cmdSubmit.Enabled = false;
                // cmdImportMap.Attributes.Add("OnClick", "javascript:return PartialImport('1_1_PartialImport1.txt','1','Demography','1');");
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
                string[] lstrarrResourceId = { "RES_LBL_MAPNAME", "RES_LBL_DELIMITERS", "RES_LBL_FLATFILE", "RES_LBL_IMPORTDATA", "RES_LBL_INDICATESMANDATORY", "RES_MSG_SUMMARYHEADING", "RES_LBL_VISITNAME", "RES_MSG_MAPNAMENOSPECIALCHARS", "RES_MSG_MAPNAMEEMPTY", "RES_LBL_CANCEL", "RES_MSG_ONLYTXTCSVALLOWED", "RES_MSG_FLATFILEEMPTY", "RES_LBL_IMPORTDATA","RES_LBL_PARTIALIMPORT" };
                using (DataTable ldtblResources = lobjGlobalization.GetMultipleResourceLabels(mstrLanguage, lstrarrResourceId))
                {
                    lblTitle.Text = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    lblMsgMandatory.Text = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    vsumimport.HeaderText = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    lblimportData.Text = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    lblMapName.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    lblDelimiter.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    lblFlatfile.Text = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    lblVisitName.Text = ldtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    hinhmapname.Value = ldtblResources.Rows[8]["RESOURCEVALUE"].ToString() + "|" + ldtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    hinhflatfile.Value = ldtblResources.Rows[10]["RESOURCEVALUE"].ToString() + "|" + ldtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                    cmdCancel.Text = ldtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    cmdImportData.Text = ldtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                    // cmdImportMap.Text = ldtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    cmdPartialImport.Text = ldtblResources.Rows[13]["RESOURCEVALUE"].ToString();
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
Description : This Method is used to Get ImportMapList
Author : Raguvaran
Arguments : N/A
Returns : N/A
--------------------------------------------------------------------------------------------------------------------------------
*/
        private void GetImportMapList()
        {
            mobjImport = new ImportData();
            int lintTotalRecords = 0;
            DataTable ldtblsection = new DataTable();
            try
            {
                mobjImport.GetAllImportMaplist(Session["TrialName"].ToString(), 0, 0, ref ldtblsection, ref lintTotalRecords);
                cboMapname.DataSource = ldtblsection;
                cboMapname.DataTextField = "MAPNAME";
                cboMapname.DataValueField = "MAPID";
                cboMapname.DataBind();
                ListItem li = new ListItem("", "");
                cboMapname.Items.Insert(0, li);
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }
        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : GetImportMapDetails
Description : This Method is used to Get ImportMapDetails
Author : Raguvaran
Arguments : N/A
Returns : N/A
--------------------------------------------------------------------------------------------------------------------------------
*/
        private void GetImportMapDetails(string MapID)
        {
            DataSet ldsMapList = null;
            try
            {
                mobjImport = new ImportData();
                mobjImport.GetMapList(Session["TrialName"].ToString(), MapID, ref ldsMapList);
                txtDelimiters.Text = ldsMapList.Tables[0].Rows[0]["DELIMITER"].ToString();
                txtDelimiters.Enabled = false;
                ViewState["dsMapList"] = ldsMapList;
                ViewState["Delimiter"] = ldsMapList.Tables[0].Rows[0]["DELIMITER"].ToString();
                ViewState["FormFlow"] = ldsMapList.Tables[0].Rows[0]["FORMFLOWAPPLICABLE"].ToString();
                ViewState["ISMRROW"] = ldsMapList.Tables[0].Rows[0]["ISMRROW"].ToString();
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetAllVisitSection
       Description : This Method is used to get all visit list
       Author : Raguvaran
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void GetAllVisitSection()
        {
            VisitManagement lobjVisits = null;
            DataView ldvvisits = null;
            DataTable ldtblvisits = null;
            DataTable ldtblsection = new DataTable();
            try
            {
                lobjVisits = new VisitManagement();
                lobjVisits.GetAllVisitSection(Session["TrialName"].ToString(), ref ldtblsection);
                ldvvisits = new DataView(ldtblsection);
                ldtblvisits = ldvvisits.ToTable(true, "VISITNAME", "VISITID");
                ViewState["dtblsection"] = ldtblvisits;
                cboVisitName.DataSource = ldtblvisits;
                cboVisitName.DataTextField = "VISITNAME";
                cboVisitName.DataValueField = "VISITID";
                cboVisitName.DataBind();
                ListItem li = new ListItem("All", "-1");
                cboVisitName.Items.Insert(0, li);
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }
        protected void cboMapname_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cboMapname.SelectedItem.Value != "")
                {
                    GetImportMapDetails(cboMapname.SelectedItem.Value.ToString());
                    fuFlatfile.Enabled = true;
                }
                else
                {
                    fuFlatfile.Enabled = false;
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
            finally
            {
                ViewState["ldtblMapData"] = null;
            }
        }

        private void NavigateToList()
        {
            Response.Redirect("ImportMapData.aspx?PageSelected=ImportMapData&Module=Import", false);
        }

        protected void cmdImport_Click(object sender, EventArgs e)
        {
            ImportData lobjimport = null;
            string lstrpath = string.Empty;
            string lstrFilename = string.Empty;
            string lstrMultiVisitMap = string.Empty;
            string lheadername = string.Empty;
            try
            {
                if (fuFlatfile.PostedFile.FileName.Length > 0)
                {
                    lobjimport = new ImportData();
                    lobjimport.GetImportMapPath(Session["TrialName"].ToString(), ref lstrpath);
                    lstrFilename = Path.GetFileName(fuFlatfile.PostedFile.FileName);
                    int lintfileCount = (from file in Directory.EnumerateFiles(lstrpath, lstrFilename + "*", SearchOption.AllDirectories)
                                         select file).Count();
                    if (lintfileCount > 0)
                    {
                        lstrFilename = lstrFilename.Replace(".txt", (lintfileCount + 1) + ".txt");
                    }
                    lstrpath = lstrpath + "\\" + lstrFilename;
                    fuFlatfile.SaveAs(lstrpath);
                    if (chkPartialImport.Checked && rblPartialImport.Items[0].Selected == true)
                    {
                        lheadername = File.ReadLines(lstrpath).First();
                        File.WriteAllLines(lstrpath, File.ReadAllLines(lstrpath).Skip(Convert.ToInt16(txtRowFrom.Text) - 1).Take(Convert.ToInt16(txtRowTo.Text) - Convert.ToInt16(txtRowFrom.Text)));
                        File.WriteAllText(lstrpath, lheadername + "\r\n" + File.ReadAllText(lstrpath));
                    }
                    mdsMapList = new DataSet();
                    mdsMapList = (DataSet)ViewState["dsMapList"];
                    ViewState["FileName"] = lstrFilename;
                    if (cboVisitName.SelectedItem.Value == "-1")
                    {
                     //   lobjVisits.GetAllVisitSection(Session["TrialName"].ToString(),ref ldtblvisit);
                        lstrMultiVisitMap = ((DataTable)ViewState["dtblsection"]).Rows.Count.ToString() + ";";
                        for (int i = 0; i < ((DataTable)ViewState["dtblsection"]).Rows.Count; i++)
                        {
                            //lstrMultiVisitMap = "2;VISIT1#0;VISIT2#1;";
                            lstrMultiVisitMap = lstrMultiVisitMap + ((DataTable)ViewState["dtblsection"]).Rows[i]["VISITNAME"].ToString() + "#" + i + ";";
                        }
                    }
                    if ((string)ViewState["ISMRROW"] == "True")
                    {
                        lobjimport.ImportDataVerification(Session["TrialName"].ToString(), mdsMapList.Tables[0].Rows[0]["SITEID"].ToString(), mdsMapList.Tables[0].Rows[0]["SUBJECTID"].ToString(), cboVisitName.SelectedItem.Value.ToString(), mdsMapList.Tables[0].Rows[0]["SECTIONID"].ToString(), mdsMapList.Tables[0].Rows[0]["SECTIONNAME"].ToString(), lstrFilename, mdsMapList.Tables[0].Rows[0]["DELIMITER"].ToString(), lstrMultiVisitMap, "YES", mdsMapList.Tables[1].Rows.Count, "", ViewState["FormFlow"].ToString(), Session["LoginID"].ToString(), mdsMapList.Tables[1], cboMapname.SelectedItem.Text, mdsMapList.Tables[0].Rows[0]["INITIALS"].ToString(), mdsMapList.Tables[0].Rows[0]["SCREENINGDATE"].ToString());
                    }
                    else
                    {
                        lobjimport.ImportDataVerification(Session["TrialName"].ToString(), mdsMapList.Tables[0].Rows[0]["SITEID"].ToString(), mdsMapList.Tables[0].Rows[0]["SUBJECTID"].ToString(), cboVisitName.SelectedItem.Value.ToString(), mdsMapList.Tables[0].Rows[0]["SECTIONID"].ToString(), mdsMapList.Tables[0].Rows[0]["SECTIONNAME"].ToString(), lstrFilename, mdsMapList.Tables[0].Rows[0]["DELIMITER"].ToString(), lstrMultiVisitMap, "NO", mdsMapList.Tables[1].Rows.Count, "", ViewState["FormFlow"].ToString(), Session["LoginID"].ToString(), mdsMapList.Tables[1], cboMapname.SelectedItem.Text, mdsMapList.Tables[0].Rows[0]["INITIALS"].ToString(), mdsMapList.Tables[0].Rows[0]["SCREENINGDATE"].ToString());
                    }
                    NavigateToList();
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToList();
        }

        protected void cmdPartialImport_Click(object sender, EventArgs e)
        {
            ImportData lobjimport = null;
            string lstrpath = string.Empty;
            string lstrFilename = string.Empty;
            try
            {
                if (fuFlatfile.PostedFile.FileName.Length > 0)
                {
                    cmdPartialImport.Style["display"] = "inherit";
                    cmdImportData.Style["display"] = "none";
                    rblPartialImport.Style["display"] = "inherit";
                    lobjimport = new ImportData();
                    lobjimport.GetImportMapPath(Session["TrialName"].ToString(), ref lstrpath);
                    lstrFilename = Path.GetFileName(fuFlatfile.PostedFile.FileName);
                    int lintfileCount = (from file in Directory.EnumerateFiles(lstrpath, Path.GetFileNameWithoutExtension(fuFlatfile.PostedFile.FileName) + "*", SearchOption.AllDirectories)
                                         select file).Count();
                    if (lintfileCount > 0)
                    {
                        lstrFilename = lstrFilename.Replace(".txt", (lintfileCount + 1) + ".txt");
                    }
                    lstrpath = lstrpath + "\\" + lstrFilename;
                    fuFlatfile.SaveAs(lstrpath);
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "Partial", "PartialImport('" + lstrFilename + "','" + cboMapname.SelectedItem.Value.ToString() + "','" + cboMapname.SelectedItem.Text.ToString() + "','" + cboVisitName.SelectedItem.Value.ToString() + "');", true);
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }
    }
}