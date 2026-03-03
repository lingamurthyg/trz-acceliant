using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.CoreLibrary;
using System.Web.Services;
using System.Xml;
namespace Acceliant.Import
{
    public class AccPage : System.Web.UI.Page
    {
        public string mstrTrailName = string.Empty;
        public string mstrLanguage = string.Empty;
    }

    public partial class CreateImportMap : AccPage
    {

        // private string mstrClientID = string.Empty;

        private string mstrpath = string.Empty;
        private static string mstrIsMrRow;
        private string mstrInitials = string.Empty;
        private string mstrScreeningdate = string.Empty;
        private ImportData mobjImport = null;
        private DataTable mdtblsection = new DataTable();
        private DataTable mdtblFieldlist = null;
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
                    LoadFieldlist();
                    GetAllSection(Session["TrialName"].ToString());
                    GetDelimiters("");
                    if (ViewState["MapID"] != null)
                        GetMapList();
                }
                if (IsPostBack && fuFlatfile.PostedFile != null)
                {
                    if (fuFlatfile.PostedFile.FileName.Length > 0)
                    {
                        DataTable ldtblSections = new DataTable();
                        DataColumn ldcolHeaderid = new DataColumn("HEADERID", typeof(string));
                        ldtblSections.Columns.Add(ldcolHeaderid);
                        DataColumn ldcolHeadername = new DataColumn("HEADERNAME", typeof(string));
                        ldtblSections.Columns.Add(ldcolHeadername);
                        DataRow ldrSec;
                        mobjImport = new ImportData();
                        mobjImport.GetImportMapPath(Session["TrialName"].ToString(), ref mstrpath);
                        ViewState["FileName"] = fuFlatfile.FileName;
                        fuFlatfile.SaveAs(mstrpath + "\\" + Path.GetFileName(fuFlatfile.PostedFile.FileName));
                        //  var lines = File.ReadAllLines(fuFlatfile.PostedFile.FileName);
                        var lines = File.ReadAllLines(mstrpath + "\\" + fuFlatfile.PostedFile.FileName);
                        foreach (var line in lines)
                        {
                            string[] lstrFieldname = line.Split(Convert.ToChar(cboDelimiters.SelectedItem.Text));
                            if (lstrFieldname.Length > 3)
                            {
                                if (ldtblSections.Rows.Count == 0)
                                {
                                    for (int i = 0; i < lstrFieldname.Length; i++)
                                    {
                                        ldrSec = ldtblSections.NewRow();
                                        ldrSec["HEADERID"] = i;
                                        ldrSec["HEADERNAME"] = Convert.ToString(lstrFieldname[i]);
                                        ldtblSections.Rows.Add(ldrSec);
                                    }
                                    ViewState["Fieldlabels"] = ldtblSections;
                                    lstFileheader.DataSource = ldtblSections;
                                    lstFileheader.DataTextField = "HEADERNAME";
                                    lstFileheader.DataValueField = "HEADERID";
                                    lstFileheader.DataBind();
                                    cboSection.Enabled = true;
                                    fuFlatfile.Enabled = true;
                                    cboDelimiters.Enabled = true;
                                }
                            }
                            else
                            {
                                fuFlatfile.Enabled = true;
                                return;
                            }
                        }
                        LoadFieldlist();
                        if (cboSection.SelectedItem.Value != "")
                            GetAllFieldlist(cboSection.SelectedItem.Value);
                    }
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
                // mstrClientID = Convert.ToString(Session["ClientID"]);
                mstrLanguage = Session["Language"].ToString();
                mstrTrailName = Session["TrialName"].ToString();
                mstrInitials = "-1";
                mstrScreeningdate = "-1";
                if (Request.QueryString["MapID"] != null)
                    ViewState["MapID"] = Request.QueryString["MapID"].ToString();
                if (!string.IsNullOrEmpty(Request.QueryString["PageSelected"]))
                    ViewState["FromPage"] = Request.QueryString["PageSelected"].ToString();
                cboDelimiters.Enabled = false;
                cboSection.Enabled = false;
                fuFlatfile.Enabled = false;
                chkCreatesubjecID.Enabled = false;
                chkMultivisit.Enabled = false;
                #region "ValidationSummaryOnSubmit"
                this.fuFlatfile.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtMapName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                #endregion "ValidationSummaryOnSubmit"
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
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
                string[] lstrarrResourceId = { "RES_LBL_CREATEIMPORT",
                                              "RES_LBL_INDICATESMANDATORY",
                                              "RES_MSG_SUMMARYHEADING",
                                              "RES_LBL_MAPDET",
                                              "RES_LBL_MAPNAME",
                                              "RES_LBL_DELIMITERS",
                                              "RES_LBL_FLATFILE",
                                              "RES_LBL_SITEID",
                                              "RES_LBL_SUBJECTID",
                                              "RES_LBL_CREATESUBJECTID",
                                              "RES_LBL_INITIALS",
                                              "RES_LBL_SCREENINGDATE",
                                              "RES_LBL_VISITNAME",
                                              "RES_LBL_SECTIONNAME",
                                              "RES_LBL_FILEHEADER",
                                              "RES_LBL_ACCELIANTLBL",
                                              "RES_BTN_ADD",
                                              "RES_BTN_REMOVE",
                                              "RES_LBL_DATEFORMAT",
                                              "RES_LBL_IMPOTMAP",
                                              "RES_LBL_MAPLIST",
                                               "RES_LBL_MAPDESCRIPTION",
                                               "RES_MSG_ONLYTXTCSVALLOWED",
                                               "RES_MSG_MAPNAMENOSPECIALCHARS",
                                               "RES_MSG_MAPNAMEEMPTY","RES_LBL_MULTIVISIT","RES_LBL_UPDATEIMPORT","RES_LBL_CREATEIMPORT","RES_LBL_CANCEL","RES_LBL_ACCFIELDNAME","RES_LBL_FILECOLUMNNAME","RES_LBL_ALLOWMISSING","RES_LBL_KEYFIELDS","RES_LBL_REMOVE","RES_MSG_MANDATORYFIELDS"
                                            };
                using (DataTable ldtblResources = lobjGlobalization.GetMultipleResourceLabels(mstrLanguage, lstrarrResourceId))
                {
                    lblTitle.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    lblMsgMandatory.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    vsumimport.HeaderText = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    lblImportmapDetails.Text = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    lblMapName.Text = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    lblFlatfile.Text = ldtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    lblCreatesubjectID.Text = ldtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    lblSection.Text = ldtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    lblFileheader.Text = ldtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                    lblAcceliantlbl.Text = ldtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                    cmdAdd.Text = ldtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                    lblMultivisit.Text = ldtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                    lblImportmap.Text = ldtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                    lblMaplist.Text = ldtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                    lblDescription.Text = ldtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                    hinhflatfile.Value = ldtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                    hinhmapname.Value = ldtblResources.Rows[24]["RESOURCEVALUE"].ToString() + "|" + ldtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                    ViewState["btnupdate"] = ldtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                    cmdCreateImport.Text = ldtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                    cmdCancel.Text = ldtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                    ViewState["AccFieldName"] = ldtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                    ViewState["FileColumnName"] = ldtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                    ViewState["Allow Missing"] = ldtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                    ViewState["Key Fields"] = ldtblResources.Rows[32]["RESOURCEVALUE"].ToString();
                    ViewState["Remove"] = ldtblResources.Rows[33]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_MANDATORYFIELDS"] = ldtblResources.Rows[34]["RESOURCEVALUE"].ToString();
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetAllSectionlist
       Description : This Method is used to get Section list
       Author : Raguvaran
       Arguments : pstrVisitid
       Returns : void
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void GetAllSection(string pstrVisitid)
        {
            // VisitManagement lobjVisits = null;
            Export lobjExport = null;
            try
            {
                lobjExport = new Export();
                mdtblsection = lobjExport.GetAllSections(mstrTrailName, true);
                cboSection.DataSource = mdtblsection;
                cboSection.DataTextField = "SECTIONNAME";
                cboSection.DataValueField = "SECTIONID";
                cboSection.DataBind();
                ListItem li = new ListItem("", "");
                cboSection.Items.Insert(0, li);
                mdtblsection = (DataTable)ViewState["dtblsection"];
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
            }
        }

        /*
     --------------------------------------------------------------------------------------------------------------------------------
     Function Name : GetFieldlist
     Description : This Method is used to get Field list
     Author : Raguvaran
     Arguments : N/A
     Returns : N/A
     --------------------------------------------------------------------------------------------------------------------------------
     */
        private void GetAllFieldlist(string pstrSectionid)
        {
            CRFHandler lobjCRFhandler = null;
            string lstrMRtblName = string.Empty;
            DataTable ldtblmrefields = new DataTable();
            DataRow ldrsection;
            try
            {
                mobjImport = new ImportData();
                lobjCRFhandler = new CRFHandler();
                mstrTrailName = Session["TrialName"].ToString();
                mobjImport.GetSectionFieldlist(mstrTrailName, pstrSectionid, ref mdtblsection);
                lobjCRFhandler.GetMRETableDetails(mstrTrailName, "", "", pstrSectionid, "1", ref lstrMRtblName, ref ldtblmrefields);
                mstrIsMrRow = "0";
                if (ldtblmrefields.Rows.Count > 0)
                {
                    mstrIsMrRow = "1";
                    for (int i = 0; i < ldtblmrefields.Rows.Count; i++)
                    {
                        mdtblsection.Rows.Add(ldtblmrefields.Rows[i]["COLUMNID"].ToString(), pstrSectionid, "MRE", ldtblmrefields.Rows[i]["COLUMNNAME"].ToString(), ldtblmrefields.Rows[i]["COLUMNLABEL"].ToString());
                    }
                }
                ldrsection = mdtblsection.NewRow();
                ldrsection["FIELDNAME"] = "SITEID";
                ldrsection["Columnname"] = "SITEID";
                ldrsection["FIELDID"] = "0";
                mdtblsection.Rows.InsertAt(ldrsection, 0);
                ldrsection = mdtblsection.NewRow();
                ldrsection["FIELDNAME"] = "SUBJECTID";
                ldrsection["Columnname"] = "SUBJECTID";
                ldrsection["FIELDID"] = "1";
                mdtblsection.Rows.InsertAt(ldrsection, 1);
                ViewState["Acceliantfields"] = mdtblsection;
                lstAcceliantlbl.DataSource = mdtblsection;
                lstAcceliantlbl.DataTextField = "FIELDNAME";
                lstAcceliantlbl.DataValueField = "FIELDID";
                lstAcceliantlbl.DataBind();
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
            }
        }
        /*
          --------------------------------------------------------------------------------------------------------------------------------
          Function Name : LoadFieldlist
          Description : This Method is used to Load Field list columns in Datatable
          Author : Raguvaran
          Arguments : N/A
          Returns : N/A
          --------------------------------------------------------------------------------------------------------------------------------
          */
        private void LoadFieldlist()
        {
            try
            {
                mdtblFieldlist = new DataTable();
                mdtblFieldlist.Columns.Add("AccLabel");
                mdtblFieldlist.Columns.Add("Columnname");
                mdtblFieldlist.Columns.Add("ColumnID");
                mdtblFieldlist.Columns.Add("AllowMissin");
                mdtblFieldlist.Columns.Add("KeyFields");
                mdtblFieldlist.Columns.Add("MRColumn");
                ViewState["Fieldlist"] = mdtblFieldlist;
                dbgFieldList.DataSource = mdtblFieldlist;
                dbgFieldList.DataBind();
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
            }
        }
        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : LoadFieldHeader
         Description : This Method is used to Load Field headers in listbox
         Author : Raguvaran
         Arguments : N/A
         Returns : N/A
         --------------------------------------------------------------------------------------------------------------------------------
         */
        private void LoadFieldheader()
        {
            DataTable ldtblAcceliantfields = null;
            DataTable ldtblFieldlabel = null;
            try
            {
                mdtblFieldlist = (DataTable)ViewState["Fieldlist"];
                ldtblAcceliantfields = new DataTable();
                ldtblAcceliantfields = ((DataTable)ViewState["Acceliantfields"]).Clone();
                //Load un mapped acceliant fields in the listbox
                var Acceliantlabel = (from r in ((DataTable)ViewState["Acceliantfields"]).AsEnumerable()
                                      where !mdtblFieldlist.AsEnumerable().Any(r2 => r["FIELDNAME"].ToString().Trim().ToLower() == r2["AccLabel"].ToString().Trim().ToLower()
                                     )
                                      select r);
                if (Acceliantlabel != null && Acceliantlabel.Count() > 0)
                    ldtblAcceliantfields = Acceliantlabel.CopyToDataTable();
                ldtblFieldlabel = new DataTable();
                ldtblFieldlabel = ((DataTable)ViewState["Fieldlabels"]).Clone();
                //Load un mapped Flat file fields in the listbox
                var fieldlabels = (from r in ((DataTable)ViewState["Fieldlabels"]).AsEnumerable()
                                   where !mdtblFieldlist.AsEnumerable().Any(r2 => r["HEADERNAME"].ToString().Trim().ToLower() == r2["Columnname"].ToString().Trim().ToLower()
                                  )
                                   select r);
                if (fieldlabels != null && fieldlabels.Count() > 0)
                    ldtblFieldlabel = fieldlabels.CopyToDataTable();
                lstFileheader.DataSource = ldtblFieldlabel;
                lstFileheader.DataTextField = "HEADERNAME";
                lstFileheader.DataValueField = "HEADERID";
                lstFileheader.DataBind();
                lstAcceliantlbl.DataSource = ldtblAcceliantfields;
                lstAcceliantlbl.DataTextField = "FIELDNAME";
                lstAcceliantlbl.DataValueField = "FIELDID";
                lstAcceliantlbl.DataBind();
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
            }
        }
        /*
 --------------------------------------------------------------------------------------------------------------------------------
 Function Name : LoadGridHiddenvalues
 Description : This Method is used to Load Gridview Hiddenfield values into datatable
 Author : Raguvaran
 Arguments : N/A
 Returns : N/A
 --------------------------------------------------------------------------------------------------------------------------------
 */
        private void LoadGridHiddenvalues()
        {
            try
            {
                foreach (GridViewRow Gvrow in dbgFieldList.Rows)
                {
                    if (Gvrow.RowType == DataControlRowType.DataRow)
                    {
                        HiddenField hinhAllowmission = (HiddenField)Gvrow.FindControl("hinhAllowmission");
                        HiddenField hinhKeyfields = (HiddenField)Gvrow.FindControl("hinhKeyfields");
                        mdtblFieldlist = (DataTable)ViewState["Fieldlist"];
                        mdtblFieldlist.Select(string.Format("[AccLabel] = '{0}'", ((Label)Gvrow.FindControl("lblFieldID")).Text)).ToList<DataRow>().ForEach(r => { r["AllowMissin"] = hinhAllowmission.Value.ToString(); r["KeyFields"] = hinhKeyfields.Value.ToString(); });
                        ViewState["Fieldlist"] = mdtblFieldlist;
                    }
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
            }
        }
        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : GetMapList
Description : This Method is used to Load Map list
Author : Raguvaran
Arguments : N/A
Returns : N/A
--------------------------------------------------------------------------------------------------------------------------------
*/
        private void GetMapList()
        {
            DataSet ldsMapList = null;
            string lstrDelimiter = string.Empty;
            string lstrSection = string.Empty;
            try
            {
                mobjImport = new ImportData();
                mobjImport.GetMapList(Session["TrialName"].ToString(), ViewState["MapID"].ToString(), ref ldsMapList);
                txtMapName.Text = ldsMapList.Tables[0].Rows[0]["MAPNAME"].ToString();
                txtDescription.Text = ldsMapList.Tables[0].Rows[0]["MAPDESCRIPTION"].ToString();
                lstrDelimiter = ldsMapList.Tables[0].Rows[0]["DELIMITER"].ToString();
                lstrSection = ldsMapList.Tables[0].Rows[0]["SECTIONID"].ToString();
                if (lstrDelimiter != "")
                {
                    cboDelimiters.SelectedItem.Text = lstrDelimiter;
                    cboDelimiters.Enabled = false;
                    rblDelimiters.SelectedValue = "0";
                    rblDelimiters.Enabled = false;
                    cboSection.SelectedIndex = cboSection.Items.IndexOf(cboSection.Items.FindByValue(lstrSection));
                    GetAllFieldlist(lstrSection);
                }
                mdtblFieldlist = (DataTable)ViewState["Fieldlist"];
                ldsMapList.Tables[1].Select().CopyToDataTable(mdtblFieldlist, LoadOption.Upsert);
                ViewState["Fieldlist"] = mdtblFieldlist;
                dbgFieldList.DataSource = mdtblFieldlist;
                dbgFieldList.DataBind();
                ViewState["Fieldlabels"] = ldsMapList.Tables[2];
                LoadFieldheader();
                cmdCreateImport.Text = ViewState["btnupdate"].ToString();
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
            }
        }
        private void NavigateToList()
        {
            Response.Redirect("ImportMapList.aspx?PageSelected=ImportMapList&Module=Import", false);
        }
        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : GetDelimiters
Description : This Method is used to Delimiters from config file
Author : Raguvaran
Arguments : N/A
Returns : N/A
--------------------------------------------------------------------------------------------------------------------------------
*/
        private void GetDelimiters(string pstrTrialName)
        {
            try
            {
                Common lobjCommon = new Common();
                XmlDocument lobjXMLDoc = new XmlDocument();
                lobjCommon.GetDataFromConfig(pstrTrialName, ref lobjXMLDoc);
                XmlNodeReader lxmlReader = new XmlNodeReader(lobjXMLDoc);
                DataSet ldsDelimiter = new DataSet();
                ldsDelimiter.ReadXml(lxmlReader);
                cboDelimiters.DataSource = ldsDelimiter.Tables["Delimiter"];
                cboDelimiters.DataTextField = "Delimiter_text";
                cboDelimiters.DataValueField = "Value";
                cboDelimiters.DataBind();
                ListItem li = new ListItem("", "");
                cboDelimiters.Items.Insert(0, li);
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
            }
        }
        protected void cmdAdd_Click(object sender, EventArgs e)
        {
            string lstrMrvalue = string.Empty;
            bool lblnMREcolumn = false;
            try
            {
                LoadGridHiddenvalues();
                lblnMREcolumn = ((DataTable)ViewState["Acceliantfields"]).AsEnumerable().Any(row => lstAcceliantlbl.SelectedItem.Text == row.Field<String>("FIELDNAME") && row.Field<String>("FIELDLABEL") == "MRE");
                mdtblFieldlist = (DataTable)ViewState["Fieldlist"];
                mdtblFieldlist.Rows.Add(lstAcceliantlbl.SelectedItem.Text, lstFileheader.SelectedItem.Text, lstFileheader.SelectedItem.Value, "0", "0", lblnMREcolumn);
                dbgFieldList.DataSource = mdtblFieldlist;
                dbgFieldList.DataBind();
                ViewState["Fieldlist"] = mdtblFieldlist;
                LoadFieldheader();
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
            }
        }
        protected void cmdCreateImport_Click(object sender, EventArgs e)
        {
            try
            {
                LoadGridHiddenvalues();
                mobjImport = new ImportData();
                // if (chkCreatesubjecID.Checked && ((DataTable)ViewState["Fieldlist"]).AsEnumerable().Where(r => (r.Field<string>("AccLabel") == "INITIALS") && (r.Field<string>("AccLabel") == "SCREENING DATE")).ToList().Count == 0)
                if (chkCreatesubjecID.Checked && ((from row in ((DataTable)ViewState["Fieldlist"]).AsEnumerable()
                                                   where (row.Field<string>("AccLabel") == "INITIALS") || (row.Field<string>("AccLabel") == "SCREENING DATE")
                                                   select row).Count() < 2))
                {
                    MessageBox.Show(Convert.ToString(ViewState["RES_MSG_MANDATORYFIELDS"]));
                    return;
                }
                if ((from row in ((DataTable)ViewState["Fieldlist"]).AsEnumerable()
                     where ((row.Field<string>("AccLabel").ToUpper().Equals("SITEID")) || (row.Field<string>("AccLabel").ToUpper().Equals("SUBJECTID")))
                     select row).Count() < 2)
                {
                    MessageBox.Show(Convert.ToString(ViewState["RES_MSG_MANDATORYFIELDS"]));
                    return;
                }
                if (((DataTable)ViewState["Fieldlist"]).Rows.Count > 0)
                {
                    if (Convert.ToString(ViewState["FromPage"]) != "ImportMapList")
                    {
                        mobjImport.InsertImportMap(Session["TrialName"].ToString(), txtMapName.Text, txtDescription.Text, DateTime.Now.ToString(), "OnDemand", cboDelimiters.SelectedItem.Text, "", "1", "0", "1", "-1", cboSection.SelectedItem.Value.ToString(), mstrInitials, mstrScreeningdate, "TabValue", (DataTable)ViewState["Fieldlabels"], (DataTable)ViewState["Fieldlist"], mstrIsMrRow, ViewState["FileName"].ToString());
                    }
                    else
                    {
                        mobjImport.UpdateImportMap(Session["TrialName"].ToString(), txtMapName.Text, txtDescription.Text, DateTime.Now.ToString(), "1", "0", "1", "-1", cboSection.SelectedItem.Value.ToString(), mstrInitials, mstrScreeningdate, ViewState["MapID"].ToString(), (DataTable)ViewState["Fieldlist"]);
                    }
                    NavigateToList();
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
            }
        }
        protected void dbgFieldList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblFieldIDHeader = (Label)e.Row.FindControl("lblFieldIDHeader");
                    Label lblColumnHeader = (Label)e.Row.FindControl("lblColumnHeader");
                    Label lblAllowmissionHeader = (Label)e.Row.FindControl("lblAllowmissionHeader");
                    Label lblKeyfieldsHeader = (Label)e.Row.FindControl("lblKeyfieldsHeader");
                    Label lblRemoveHeader = (Label)e.Row.FindControl("lblRemoveHeader");
                    lblFieldIDHeader.Text = ViewState["AccFieldName"].ToString();
                    lblColumnHeader.Text = ViewState["FileColumnName"].ToString();
                    lblAllowmissionHeader.Text = ViewState["Allow Missing"].ToString();
                    lblKeyfieldsHeader.Text = ViewState["Key Fields"].ToString();
                    lblRemoveHeader.Text = ViewState["Remove"].ToString();
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblFieldid = (Label)e.Row.FindControl("lblFieldID");
                    Label lblColumnname = (Label)e.Row.FindControl("lblColumnname");
                    CheckBox chkAllowmission = (CheckBox)e.Row.FindControl("chkAllowmission");
                    CheckBox chkKeyfields = (CheckBox)e.Row.FindControl("chkKeyfields");
                    HiddenField hinhAllowmission = (HiddenField)e.Row.FindControl("hinhAllowmission");
                    HiddenField hinhKeyfields = (HiddenField)e.Row.FindControl("hinhKeyfields");
                    lblFieldid.Text = (string)DataBinder.Eval(e.Row.DataItem, "AccLabel");
                    lblColumnname.Text = (string)DataBinder.Eval(e.Row.DataItem, "Columnname");
                    hinhAllowmission.Value = (string)DataBinder.Eval(e.Row.DataItem, "AllowMissin");
                    hinhKeyfields.Value = (string)DataBinder.Eval(e.Row.DataItem, "KeyFields");
                    if ((string)DataBinder.Eval(e.Row.DataItem, "AllowMissin") == "1")
                    {
                        chkAllowmission.Checked = true;
                    }
                    else
                    {
                        chkAllowmission.Checked = false;
                    }
                    if ((string)DataBinder.Eval(e.Row.DataItem, "KeyFields") == "1")
                    {
                        chkKeyfields.Checked = true;
                    }
                    else
                    {
                        chkKeyfields.Checked = false;
                    }
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
            }
        }
        protected void dbgFieldList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("DELETEMAPLIST"))
                {
                    mdtblFieldlist = (DataTable)ViewState["Fieldlist"];
                    mdtblFieldlist.AsEnumerable().Where(r => r.Field<string>("AccLabel") == e.CommandArgument.ToString()).ToList().ForEach(row => row.Delete());
                    dbgFieldList.DataSource = mdtblFieldlist;
                    dbgFieldList.DataBind();
                    ViewState["Fieldlist"] = mdtblFieldlist;
                    LoadFieldheader();
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
            }
        }
        protected void cboSection_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GetAllFieldlist(cboSection.SelectedItem.Value);
                LoadFieldlist();
                LoadFieldheader();
                chkCreatesubjecID.Enabled = true;
                chkMultivisit.Enabled = true;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToList();
        }

        protected void chkCreatesubjecID_CheckedChanged(object sender, EventArgs e)
        {
            DataRow ldrsection;
            try
            {

                mdtblsection = (DataTable)ViewState["Acceliantfields"];
                if (chkCreatesubjecID.Checked)
                {
                    ldrsection = mdtblsection.NewRow();
                    ldrsection["FIELDNAME"] = "INITIALS";
                    ldrsection["Columnname"] = "INITIALS";
                    ldrsection["FIELDID"] = "2";
                    mdtblsection.Rows.InsertAt(ldrsection, 2);
                    ldrsection = mdtblsection.NewRow();
                    ldrsection["FIELDNAME"] = "SCREENING DATE";
                    ldrsection["Columnname"] = "SCREENING DATE";
                    ldrsection["FIELDID"] = "3";
                    mdtblsection.Rows.InsertAt(ldrsection, 3);
                    mstrInitials = "2";
                    mstrScreeningdate = "3";
                }
                else
                {
                    mdtblsection.AsEnumerable().Where(r => (r.Field<string>("FIELDNAME") == "INITIALS") || (r.Field<string>("FIELDNAME") == "SCREENING DATE")).ToList().ForEach(row => row.Delete());
                    //mdtblFieldlist = (DataTable)ViewState["Fieldlist"];
                    //mdtblFieldlist.AsEnumerable().Where(r => (r.Field<string>("FIELDNAME") == "INITIALS") || (r.Field<string>("FIELDNAME") == "SCREENING DATE")).ToList().ForEach(row => row.Delete());
                    //dbgFieldList.DataSource = mdtblFieldlist;
                    //dbgFieldList.DataBind();
                    //ViewState["Fieldlist"] = mdtblFieldlist;
                    mstrInitials = "-1";
                    mstrScreeningdate = "-1";
                    LoadFieldlist();
                }
                ViewState["Acceliantfields"] = mdtblsection;
                LoadFieldheader();
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
            }
        }

    }
}