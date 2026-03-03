using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using Acceliant;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.CoreLibrary;
namespace Acceliant.Import
{
    public partial class PartialImport : AccPage
    {
        public string mstrColor = string.Empty;
       // private string mstrLoginID = string.Empty;
        private string mstrTrialName = string.Empty;
        private string mstrSelectedItems = string.Empty;
        int mintRecPerPage = 0;
        private ImportData mobjImport = null;
        private DataSet mdsMapList = null;
        private DataTable mdtchkitems = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                mstrColor = Session["COLOR"].ToString();
           //     mstrLoginID = Session["LoginID"].ToString();
                mstrLanguage = Session["Language"].ToString();
                if (!IsPostBack)
                {
                    Initialize();
                    Localization();
                    GetImportMapDetails(ViewState["MapId"].ToString());
                }
                GetFlatfiledetails();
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
             //   mstrClientID = Convert.ToString(Session["ClientID"]);
                mintRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                mstrTrailName = Session["TrialName"].ToString();
                if (Request.QueryString["Filename"] != null)
                    ViewState["FileName"] = Request.QueryString["Filename"].ToString();
                if (Request.QueryString["MapId"] != null)
                    ViewState["MapId"] = Request.QueryString["MapId"].ToString();
                if (Request.QueryString["MapName"] != null)
                    ViewState["MapName"] = Request.QueryString["MapName"].ToString();
                if (Request.QueryString["VisitID"] != null)
                    ViewState["VisitID"] = Request.QueryString["VisitID"].ToString();
                mdtchkitems = new DataTable();
                mdtchkitems.Columns.Add("CheckInItems");
                ViewState["CheckInItems"] = mdtchkitems;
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
                string[] lstrarrResourceId = { "RES_LBL_IMPORTDATA","RES_LBL_RESET","RES_LBL_PARTIALIMPORT" };
                using (DataTable ldtblResources = lobjGlobalization.GetMultipleResourceLabels(mstrLanguage, lstrarrResourceId))
                {
                    lblPartialImportHeading.Text = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    cmdPartialImport.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    cmdReset.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }
        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : GetFlatfiledetails
Description : Method to Get the Import Map Path
Author : Raguvaran
Arguments : N/A
Returns : N/A
--------------------------------------------------------------------------------------------------------------------------------
*/
        private void GetFlatfiledetails()
        {
            string lstrpath = string.Empty;
            try
            {
                mobjImport = new ImportData();
                mobjImport.GetImportMapPath(Session["TrialName"].ToString(), ref lstrpath);
                lstrpath = lstrpath + "\\" + ViewState["FileName"].ToString();
                ViewState["lstrpath"] = lstrpath;
                ViewState["ImportMapData"] = GetDataSourceFromFile(lstrpath);
                dbgImportMapData.DataSource = (DataTable)ViewState["ImportMapData"];
                dbgImportMapData.DataBind();
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }
        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : GetDataSourceFromFile
Description : Method to Get the data from flatfile
Author : Raguvaran
Arguments : N/A
Returns : N/A
--------------------------------------------------------------------------------------------------------------------------------
*/
        public DataTable GetDataSourceFromFile(string fileName)
        {
            try
            {
                DataTable dt = new DataTable();
                string[] columns = null;
                var lines = File.ReadAllLines(fileName);
                // assuming the first row contains the columns information
                if (lines.Count() > 0)
                {
                    columns = lines[0].Split(new char[] { Convert.ToChar(ViewState["Delimiter"].ToString()) });
                    foreach (var column in columns)
                        dt.Columns.Add(column);
                }
                // dt.Columns.Add("Checked");
                // reading rest of the data
                for (int i = 1; i < lines.Count(); i++)
                {
                    DataRow dr = dt.NewRow();
                    string[] values = lines[i].Split(new char[] { Convert.ToChar(ViewState["Delimiter"].ToString()) });

                    for (int j = 0; j < values.Count() && j < columns.Count(); j++)
                        dr[j] = values[j];
                    dt.Rows.Add(dr);
                }
                return dt;
            }
            catch (Exception Ex)
            {
                throw Ex;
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
        protected void cmdPartialImport_Click(object sender, EventArgs e)
        {
            string lstrMultiVisitMap = string.Empty;
            VisitManagement lobjVisits = null;
            DataTable ldtblvisit = new DataTable();
            DataTable ldtblvisitnames = null;
            DataView ldvvisits = null;
            try
            {
                mobjImport = new ImportData();
                mdsMapList = new DataSet();
                lobjVisits = new VisitManagement();
                mdsMapList = (DataSet)ViewState["dsMapList"];
                if (ViewState["SelectMapData"] != null && ((DataTable)ViewState["SelectMapData"]).Rows.Count>0)
                     File.WriteAllText(ViewState["lstrpath"].ToString(), DatatableToFlatfile((DataTable)ViewState["SelectMapData"]));
                else
                    File.WriteAllText(ViewState["lstrpath"].ToString(), DatatableToFlatfile((DataTable)ViewState["ImportMapData"]));
                if (ViewState["VisitID"].ToString() == "-1")
                {
                    lobjVisits.GetAllVisitSection(Session["TrialName"].ToString(), ref ldtblvisit);
                    ldvvisits = new DataView(ldtblvisit);
                    ldtblvisitnames = ldvvisits.ToTable(true, "VISITNAME", "VISITID");
                    // lstrMultiVisitMap = "2;VISIT1#0;VISIT2#1;";
                    lstrMultiVisitMap = ldtblvisitnames.Rows.Count.ToString() + ";";
                    for (int i = 0; i < ldtblvisitnames.Rows.Count; i++)
                    {
                        //lstrMultiVisitMap = "2;VISIT1#0;VISIT2#1;";
                        lstrMultiVisitMap = lstrMultiVisitMap + ldtblvisitnames.Rows[i]["VISITNAME"].ToString() + "#" + i + ";";
                    }
                }
                if ((string)ViewState["ISMRROW"] == "True")
                {
                    mobjImport.ImportDataVerification(Session["TrialName"].ToString(), mdsMapList.Tables[0].Rows[0]["SITEID"].ToString(), mdsMapList.Tables[0].Rows[0]["SUBJECTID"].ToString(), ViewState["VisitID"].ToString(), mdsMapList.Tables[0].Rows[0]["SECTIONID"].ToString(), mdsMapList.Tables[0].Rows[0]["SECTIONNAME"].ToString(), ViewState["FileName"].ToString(), mdsMapList.Tables[0].Rows[0]["DELIMITER"].ToString(), lstrMultiVisitMap, "YES", mdsMapList.Tables[1].Rows.Count, "", ViewState["FormFlow"].ToString(), Session["LoginID"].ToString(), mdsMapList.Tables[1], ViewState["MapName"].ToString(), mdsMapList.Tables[0].Rows[0]["INITIALS"].ToString(), mdsMapList.Tables[0].Rows[0]["SCREENINGDATE"].ToString());
                }
                else
                {
                    mobjImport.ImportDataVerification(Session["TrialName"].ToString(), mdsMapList.Tables[0].Rows[0]["SITEID"].ToString(), mdsMapList.Tables[0].Rows[0]["SUBJECTID"].ToString(), ViewState["VisitID"].ToString(), mdsMapList.Tables[0].Rows[0]["SECTIONID"].ToString(), mdsMapList.Tables[0].Rows[0]["SECTIONNAME"].ToString(), ViewState["FileName"].ToString(), mdsMapList.Tables[0].Rows[0]["DELIMITER"].ToString(), lstrMultiVisitMap, "NO", mdsMapList.Tables[1].Rows.Count, "", ViewState["FormFlow"].ToString(), Session["LoginID"].ToString(), mdsMapList.Tables[1], ViewState["MapName"].ToString(), mdsMapList.Tables[0].Rows[0]["INITIALS"].ToString(), mdsMapList.Tables[0].Rows[0]["SCREENINGDATE"].ToString());
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            GetFlatfiledetails();
        }
        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : DatatableToFlatfile
Description : This Method is used to write text file from datatable
Author : Raguvaran
Arguments : N/A
Returns : N/A
--------------------------------------------------------------------------------------------------------------------------------
*/
        private string DatatableToFlatfile(DataTable pdtbldata)
        {
            string lstrContent = string.Empty;
            try
            {
                foreach (DataColumn column in pdtbldata.Columns)
                {
                    lstrContent += column.ColumnName + ViewState["Delimiter"].ToString();
                }
                lstrContent = lstrContent.TrimEnd(Convert.ToChar(ViewState["Delimiter"].ToString())) + "\r\n";
                foreach (DataRow dr in pdtbldata.Rows)
                {
                    foreach (DataColumn column in pdtbldata.Columns)
                    {
                        //Add the Data rows.
                        lstrContent += dr[column] + ViewState["Delimiter"].ToString();
                    }
                    //Add new line.
                    lstrContent = lstrContent.TrimEnd(Convert.ToChar(ViewState["Delimiter"].ToString())) + "\r\n";
                }
                return lstrContent;
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }
        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : GridToFlatfile
Description : Method to Get the data from grid to flatfile
Author : Raguvaran
Arguments : N/A
Returns : N/A
--------------------------------------------------------------------------------------------------------------------------------
*/
        private string GridToFlatfile()
        {
            string lstrContent = string.Empty;
            try
            {
                foreach (TableCell cell in dbgImportMapData.HeaderRow.Cells)
                {
                    lstrContent += cell.Text + ViewState["Delimiter"].ToString();
                }
                lstrContent = lstrContent.TrimEnd(Convert.ToChar(ViewState["Delimiter"].ToString())) + "\r\n";
                foreach (GridViewRow GVrow in dbgImportMapData.Rows)
                {
                    foreach (TableCell cell in GVrow.Cells)
                    {
                        //Add the Data rows.
                        lstrContent += cell.Text + ViewState["Delimiter"].ToString();
                    }
                    //Add new line.
                    lstrContent = lstrContent.TrimEnd(Convert.ToChar(ViewState["Delimiter"].ToString())) + "\r\n";
                }
                return lstrContent;
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }

        protected void dbgImportMapData_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            DataTable ldtbldata = null;
            try
            {
                ldtbldata = new DataTable();
                if (ViewState["SelectMapData"] != null)
                {
                    ldtbldata = (DataTable)ViewState["SelectMapData"];
                }
                else
                {
                    ldtbldata = (DataTable)ViewState["ImportMapData"];
                }
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    for (int i = 0; i < ldtbldata.Columns.Count; i++)
                    {
                        Button lcmdselect = new Button();
                        lcmdselect.Text = "Submit";
                        lcmdselect.ID = ldtbldata.Columns[i].ColumnName.ToString();
                        lcmdselect.Click += lcmdselect_Click;
                        LinkButton ltxtheader = new LinkButton();
                        ltxtheader.ID = "lnk" + ldtbldata.Columns[i].ColumnName.ToString();
                        ltxtheader.Text = ldtbldata.Columns[i].ColumnName.ToString();
                        ltxtheader.ForeColor = System.Drawing.Color.White;
                        Panel lpane = new Panel();
                        lpane.ID = "pnl" + ldtbldata.Columns[i].ColumnName.ToString();
                        lpane.Style["display"] = "none";
                        CheckBoxList ckclst = new CheckBoxList();
                        ckclst.ID = "chklst" + ldtbldata.Columns[i].ColumnName.ToString();
                        ckclst.DataSource = ldtbldata.AsEnumerable().GroupBy(r => r.Field<string>(((DataTable)ViewState["ImportMapData"]).Columns[i].ColumnName.ToString())).Select(g => g.First()).CopyToDataTable();
                        ckclst.DataTextField = ldtbldata.Columns[i].ColumnName.ToString();
                        ckclst.DataValueField = ldtbldata.Columns[i].ColumnName.ToString();
                        ckclst.DataBind();

                        //   ckclst.SelectedIndexChanged += ckclst_SelectedIndexChanged;
                        // ckclst.AutoPostBack = true;
                        lpane.Controls.Add(ckclst);
                        lpane.Controls.Add(lcmdselect);
                        lpane.Style["position"] = "absolute";
                        lpane.Style["background-color"] = "#ffffff";
                        lpane.Style["BorderStyle"] = "Solid";
                        lpane.Style["BorderColor"] = "Black";
                        ltxtheader.OnClientClick = "ShowPanel('" + lpane.ID + "','" + ltxtheader.ID + "');return false;";
                        e.Row.Cells[i].Controls.Add(ltxtheader);
                        e.Row.Cells[i].Controls.Add(lpane);
                        if (ViewState["CheckInItems"] != null)
                        {
                            for (int j = 0; j < ckclst.Items.Count; j++)
                            {
                                //    string qry = ckclst.ID + "='" + ckclst.Items[j].Text + "'and Checked='" + ckclst.ID + "'";+
                                if (((DataTable)ViewState["CheckInItems"]).Select("CheckInItems='" + ckclst.Items[j].Text + "'").Count() > 0)
                                {
                                    ckclst.Items[j].Selected = true;
                                }
                            }
                        }
                     
                    }
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }
        protected void ckclst_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                CheckBoxList lchkheader = (CheckBoxList)sender;
                GridViewRow gvr = (GridViewRow)lchkheader.NamingContainer;
                string cellvalue = lchkheader.ID;
                if (ViewState["CheckInItems"] != null)
                {
                    mdtchkitems = (DataTable)ViewState["CheckInItems"];
                }
                if (ViewState["Filter"] != null)
                    mstrSelectedItems = ViewState["Filter"].ToString() + " or ";
                foreach (ListItem lst in lchkheader.Items)
                {
                    if (lst.Selected)
                    {
                        mstrSelectedItems = mstrSelectedItems + cellvalue;
                        mstrSelectedItems = mstrSelectedItems + "='" + lst.Text + "' or ";
                        mdtchkitems.Rows.Add(lst.Text);
                        ViewState["CheckInItems"] = mdtchkitems;
                    }
                    else
                    {
                        if (ViewState["SelectMapData"] != null)
                        {
                            dt = (DataTable)ViewState["SelectMapData"];
                            dt.AsEnumerable().Where(r => r.Field<string>(cellvalue) == lst.Text.ToString()).ToList().ForEach(row => row.Delete());
                            dt.AcceptChanges();
                            //  ((DataTable)ViewState["SelectMapData"]).AsEnumerable().Where(r => r.Field<string>(cellvalue) != lst.Text.ToString()).CopyToDataTable(dt,LoadOption.Upsert);
                            mdtchkitems.AsEnumerable().Where(r => r.Field<string>("CheckInItems") == lst.Text.ToString()).ToList().ForEach(row => row.Delete());
                            mdtchkitems.AcceptChanges();
                            //  mdtchkitems = mdtchkitems.AsEnumerable().Where(r => r.Field<string>("CheckInItems") != lst.Text.ToString()).CopyToDataTable();
                            ViewState["CheckInItems"] = mdtchkitems;
                            ViewState["SelectMapData"] = dt;
                        }
                    }
                }
                if (mstrSelectedItems != "")
                    mstrSelectedItems = mstrSelectedItems.Remove(mstrSelectedItems.Length - 3);
                ViewState["Filter"] = mstrSelectedItems;
                //if (ViewState["SelectMapData"] == null)
                //{
                dt = ((DataTable)ViewState["ImportMapData"]).Select(mstrSelectedItems).CopyToDataTable();
                ViewState["SelectMapData"] = dt;
                // }
                //else
                //{
                //    dt = ((DataTable)ViewState["SelectMapData"]).Select(mstrSelectedItems).CopyToDataTable();
                //    ViewState["SelectMapData"] = dt;
                //}
                dbgImportMapData.DataSource = dt;
                dbgImportMapData.DataBind();
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }

        protected void lcmdselect_Click(object sender, EventArgs e)
        {
            DataTable ldtmapdata = null;
            string lstrcellvalue = string.Empty;
            try
            {
                ldtmapdata = new DataTable();
                Button lcmdsubmit = (Button)sender;
                GridViewRow lgvrow = (GridViewRow)lcmdsubmit.NamingContainer;
                GridViewRow lgvheader = dbgImportMapData.HeaderRow;
                CheckBoxList lchkheader = (CheckBoxList)lgvrow.FindControl("chklst" + lcmdsubmit.ID);
                lstrcellvalue = lcmdsubmit.ID;
                if (ViewState["CheckInItems"] != null)
                {
                    mdtchkitems = (DataTable)ViewState["CheckInItems"];
                }
                if (ViewState["Filter"] != null)
                    mstrSelectedItems = ViewState["Filter"].ToString() + " or ";
                foreach (ListItem lst in lchkheader.Items)
                {
                    if (lst.Selected)
                    {
                        if(ViewState["PreferCol"]==null)
                             ViewState["PreferCol"] = lstrcellvalue;
                        mstrSelectedItems = mstrSelectedItems + lstrcellvalue;
                        mstrSelectedItems = mstrSelectedItems + "='" + lst.Text + "' or ";
                        mdtchkitems.Rows.Add(lst.Text);
                        ViewState["CheckInItems"] = mdtchkitems;
                    }
                    else
                    {
                        if (ViewState["SelectMapData"] != null)
                        {
                            //ldtmapdata = (DataTable)ViewState["SelectMapData"];
                            //ldtmapdata.AsEnumerable().Where(r => r.Field<string>(lstrcellvalue) == lst.Text.ToString()).ToList().ForEach(row => row.Delete());
                            //ldtmapdata.AcceptChanges();
                            mdtchkitems.AsEnumerable().Where(r => r.Field<string>("CheckInItems") == lst.Text.ToString()).ToList().ForEach(row => row.Delete());
                            mdtchkitems.AcceptChanges();
                            ViewState["CheckInItems"] = mdtchkitems;
                            //ViewState["SelectMapData"] = ldtmapdata;
                            string tes = lstrcellvalue+"='"+lst.Text.ToString()+"'";
                            int index1 = mstrSelectedItems.IndexOf(tes);
                            if (index1 != -1)
                            {
                               // mstrSelectedItems = mstrSelectedItems.Replace(lstrcellvalue = lst.Text.ToString(), "");
                                mstrSelectedItems = mstrSelectedItems.Remove(index1);
                            }
                        }
                    }
                }
                if (mstrSelectedItems != "")
                    mstrSelectedItems = mstrSelectedItems.Remove(mstrSelectedItems.Length - 3);
                ViewState["Filter"] = mstrSelectedItems;
                if (ViewState["SelectMapData"] != null && ((DataTable)ViewState["SelectMapData"]).Rows.Count > 0)
                {
                    ldtmapdata = ((DataTable)ViewState["SelectMapData"]).Select(mstrSelectedItems).CopyToDataTable();
                }
                else
                {
                    ldtmapdata = ((DataTable)ViewState["ImportMapData"]).Select(mstrSelectedItems).CopyToDataTable();
                }
                ViewState["SelectMapData"] = ldtmapdata;
                dbgImportMapData.DataSource = ldtmapdata;
                dbgImportMapData.DataBind();
              //  NavigateToList();
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }

        private void NavigateToList()
        {
            Response.Redirect("ImportMapData.aspx?PageSelected=ImportMapData&Module=Import", false);
        }
    }
}