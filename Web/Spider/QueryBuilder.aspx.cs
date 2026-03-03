using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.IO;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;

namespace Acceliant.Spider
{
	/// <summary>
	/// Summary description for QueryBuilder.
	/// </summary>
    public partial class QueryBuilder : content
	{
		protected System.Web.UI.HtmlControls.HtmlInputHidden hidQueryString;
		protected string[] sColArray;
		string sSelectQuery = string.Empty;
        public string strSelectAll = "";
        public string strClearAll = "";
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;

		protected override void OnLoad(EventArgs e)
		{
			try
			{
				base.OnLoad(e);
                strLoginID = Convert.ToString(Session["LoginID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);
                Localization();
                populateListItem();
                if (HinhTableClose.Value.Trim() != "")
                {
                    setSession("delete", HinhTableClose.Value.Trim());
                }
				if (Session["colums_sel"] != null)
				{
	
					if (Session["colums_sel"].ToString() != "")
					{
						sSelectQuery = Session["colums_sel"].ToString();
						getTableColumns(sSelectQuery);
						cmdRun.Enabled = true;
						cmdSave.Enabled = true;
					}
					else
					{
						cmdRun.Enabled = false;
						cmdSave.Enabled = false;
					}
				}
				else
				{
					cmdRun.Enabled = false;
					cmdSave.Enabled = false;
				}
			}
            catch (Exception ExOnLoad)
			{
                AccLogHandler.LogException(strTrialName, ExOnLoad);
			}
		}

 
        private void Localization()
        {
            string lstrResourceDesc = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                lblHeading.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SPIDERQUERYBUILDER", ref lstrResourceDesc);
                lblConditions.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CONDITIONS", ref lstrResourceDesc);
                lblSortColumns.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SORTCOLUMNS", ref lstrResourceDesc); 
                cmdRun.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EXECUTEQUERY", ref lstrResourceDesc);
                cmdLoad.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_LOADQUERY", ref lstrResourceDesc); 
                cmdSave.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SAVEQUERY", ref lstrResourceDesc); 
                testedQueries.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SHAREDQUERIES", ref lstrResourceDesc);
                lblSavedQueries.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SAVEDSQLS", ref lstrResourceDesc); 
                strSelectAll = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SELECTALLLINK", ref lstrResourceDesc); 
                strClearAll = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CLEARALLLINK", ref lstrResourceDesc);
                dgListSQL.Columns[1].HeaderText = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SQLNAME", ref lstrResourceDesc); ;
                dgListSQL.Columns[2].HeaderText = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_LASTMODIFIED", ref lstrResourceDesc); 
                dgListSQL.Columns[3].HeaderText = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SAVEDBY", ref lstrResourceDesc); 
                cmdCancelLoad.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CANCEL", ref lstrResourceDesc); 
                saveTestedBtn.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SAVEASSHAREDQUERIES", ref lstrResourceDesc);
                lblEnterSQLNameUI.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ENTERSQLNAME", ref lstrResourceDesc);
                cmdCancelSave.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CANCEL", ref lstrResourceDesc); 
                btnExport.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EXPORT", ref lstrResourceDesc); 

                ViewState["RES_LBL_EXCEL"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EXCEL", ref lstrResourceDesc);
                ViewState["RES_LBL_PDF"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PDF", ref lstrResourceDesc);
                ViewState["RES_LBL_ERRORHASOCCURED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ERRORHASOCCURED", ref lstrResourceDesc);
                ViewState["RES_LBL_PLEASECHOOSEDATACOLUMNTOQUERY"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PLEASECHOOSEDATACOLUMNTOQUERY", ref lstrResourceDesc);
                ViewState["RES_BTN_SAVE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_BTN_SAVE", ref lstrResourceDesc);
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogMessage(strTrialName, ExLocalization.ToString());
            }
            finally
            {
            }
        }

        private void populateListItem()
        {
            SelExportType.Items[0].Text = Convert.ToString(ViewState["RES_LBL_EXCEL"]);
            SelExportType.Items[1].Text = Convert.ToString(ViewState["RES_LBL_PDF"]);
        }

		#region Web Form Designer generated code
		override protected void OnInit(EventArgs e)
		{
			base.OnInit(e);
		}
		#endregion
		
		protected override void cmdRun_Click(object sender, System.EventArgs e)
		{
            SaveDet.Visible = false;
            SaveBut.Visible = false;
            trLoadSQL.Visible = false;
            ExportList.Visible = true;
            ExportLink.Visible = true;
            Exportbtn.Visible = true;
            
			try
			{
				Session.Remove("oDs");
				string sExecuteQuery = getExecuteQuery();
				if (sExecuteQuery == "")
					return;
				runCommand(sExecuteQuery); 
			}
            catch (Exception ExcmdRunClick)
			{
                AccLogHandler.LogException(strTrialName, ExcmdRunClick);
			}
		}
		private string getExecuteQuery()
		{
			string sChoosenCols = "";
			string sChoosenTable = "";
			getStatementToExecute(ref sChoosenCols, ref sChoosenTable);
			if (sChoosenCols == "")
			{
                txtResult.Text = Convert.ToString(ViewState["RES_LBL_PLEASECHOOSEDATACOLUMNTOQUERY"]);
				showGrid(false,false,false,false,false);	
				return "";
			}
			string sExecuteQuery = "SELECT " + sChoosenCols + " FROM "  + sChoosenTable ;
			if (txtEditor.Text.Trim() != "")
			{
				sExecuteQuery = sExecuteQuery + " WHERE " + txtEditor.Text;
			}
			if (txtOrderBy.Text.Trim() != "")
			{
				sExecuteQuery = sExecuteQuery + " ORDER BY " + txtOrderBy.Text;
			}
			return (sExecuteQuery);
		}
		
		private void getTableColumns(string sSelectStatement)
		{
			
			DataSet oColSet = new DataSet();
			DataLayer oPFD = new DataLayer(strTrialName);
            oColSet = oPFD.getColumnsFromTable(Session["colums_sel"].ToString());
			string strColNames = "";
			
			char[] delimiter = {','};
			bool chkAll = false;
			if (Request.QueryString.ToString().IndexOf("action") >= 0)
			{
				strColNames = HidColNames.Value;
			}	
			sColArray = strColNames.Split(delimiter);	

			Table oMainTable = new Table();
			oMainTable.ID = "tblColumns";
			TableRow oMainRow = new TableRow();
			TableCell oMainCell;

			string sCurTable = "";
			Table oChildTable = new Table();
			bool colChked = false;
            string ibtnClose = "ibtnClose";
			for(int i=0; i < oColSet.Tables[1].Rows.Count; i++)
			{
				CheckBox oCheckBox;
				TableCell oChildCell;
				TableRow oChildRow;

				if (oColSet.Tables[1].Rows[i][0].ToString() != sCurTable)
				{
					oChildTable = new Table();
					oChildRow = new TableRow();
					oChildCell = new TableCell();
                    ibtnClose = "ibtnClose" + i.ToString();
					HtmlGenericControl oCntrl1 = new HtmlGenericControl("font");
					oCntrl1.Attributes.Add("valign","top");
					oCntrl1.Attributes.Add("halign","left");
					oCntrl1.Attributes.Add("class","trheadersmall");
					oCntrl1.InnerText = oColSet.Tables[1].Rows[i][0].ToString();
					oChildCell.Controls.Add(oCntrl1);
					Literal oLiteral = new Literal();
                    string sHeaderText = "&nbsp;&nbsp;<img valign='top' halign='right' align='right' src='../images/closewd.png' onclick=\"sendData('" + oColSet.Tables[1].Rows[i][0].ToString() + "')\"><br></td></tr><tr><td class=trbgcolorfontblue><input type=checkbox ";
					if (strColNames.Trim().Equals("*") || strColNames == "")
					{
						sHeaderText += "checked = true ";
						chkAll = true;
					}
					sHeaderText += "align=left onclick=checkAll(this)>";
					oLiteral.Text  = sHeaderText;
					
					oChildCell.Controls.Add(oLiteral);
                    oChildCell.CssClass = "GridViewHeaderStyle";
					oChildCell.Wrap = true;
					oChildRow.Cells.Add(oChildCell);
					oChildTable.Rows.Add(oChildRow);

				}

				sCurTable = oColSet.Tables[1].Rows[i][0].ToString();

				while(oColSet.Tables[1].Rows[i][0].ToString() == sCurTable)
				{
					oChildRow = new TableRow();
					oChildCell = new TableCell();
					oCheckBox = new CheckBox();
					string sColName = oColSet.Tables[1].Rows[i][1].ToString();
					oCheckBox.ID = sCurTable + "_" + sColName;
					oCheckBox.Text = sColName;
					if (strColNames != "" && (!chkAll))
					{
						colChked = getColChecked(sCurTable.Trim().ToUpper(),sColName.Trim().ToUpper());
					}
					if (chkAll || colChked)
					{
						oCheckBox.Checked = true;
					}
					else
					{
						oCheckBox.Checked = false;
					}
					oChildCell.Controls.Add(oCheckBox);
                    oChildCell.CssClass = "GridViewAlternatingRowStyle";
					oChildCell.Wrap = true;
					oChildRow.Cells.Add(oChildCell);
					oChildTable.Rows.Add(oChildRow);
					i++;
					if (i == oColSet.Tables[1].Rows.Count)
					{
						break;
					}
				}
				oMainCell = new TableCell();
				oMainCell.Controls.Add(oChildTable);
				oMainCell.VerticalAlign = VerticalAlign.Top;
				oMainRow.Cells.Add(oMainCell);
				oMainTable.Rows.Add(oMainRow);
				i--;
			}
			
			spnTable.Controls.Add(oMainTable);
		}
		private bool getColChecked(string sTblName, string sColName)
		{
			string strTemp ="";
			string strTable = "";
			string strColumn = "";
			int index;
			for (int i = 0; i < sColArray.Length ; i++)
			{
				strTemp = sColArray.GetValue(i).ToString().ToUpper().Trim();
				index = strTemp.IndexOf(".");
				if (index < 0)
				{
					if (strTemp.Equals(sColName))
						return true;
				}
				else
				{
					strColumn = strTemp.Substring(index+1);
					strTable = strTemp.Substring(0,index);
					if (strTable.Equals(sTblName))
						if (strColumn.Equals(sColName))
							return true;
				}
			}
			return false;
		}
		private void getTableColumns_old(string sSelectStatement)
		{
			int iStartIndex = 7;
			string sColumnNames;
			Table oTable = new Table();
			oTable.ID = "tblColumns";
			oTable.CellPadding = 5;
			oTable.CellSpacing = 2;
			string[] sColumnArray;
			char[] cSplitByComma = {','};
			char[] cSplitByDot = {'.'};
			int iCloseIndex = sSelectStatement.ToUpper().IndexOf(" FROM");
			sColumnNames = sSelectStatement.Substring(iStartIndex, iCloseIndex-7);
			sColumnArray = sColumnNames.Split(cSplitByComma);
			if (sColumnArray[0] == string.Empty)
			{
                txtResult.Text = Convert.ToString(ViewState["RES_LBL_PLEASECHOOSEDATACOLUMNTOQUERY"]);
				return;
			}
			string sCurTable = "";
			TableCell oCell;
			TableRow oTableRow; 

			oTableRow = new TableRow();
			oCell = new TableCell();
			oCell.Text = "Table Name";
			oCell.CssClass = "listcategory";
			oTableRow.Cells.Add(oCell);

			oCell = new TableCell();
			oCell.Text = "Columns Selected";
			oCell.CssClass = "listcategory";

			oTableRow.Cells.Add(oCell);
			oTable.Rows.Add(oTableRow);


			for(int i=0; i < sColumnArray.Length; i++)
			{
				oTableRow = new TableRow();
				sCurTable = sColumnArray[i].Split(cSplitByDot)[0];
				oCell = new TableCell();
				oCell.Text = sCurTable;
				oCell.CssClass = "listcategory";
				oTableRow.Cells.Add(oCell);

				oCell = new TableCell();
				CheckBox oCheckBox;
				while(sColumnArray[i].Split(cSplitByDot)[0] == sCurTable)
				{
					oCheckBox = new CheckBox();
					oCheckBox.Checked = true;
					oCheckBox.Text = sColumnArray[i].Split(cSplitByDot)[1];
					oCell.Controls.Add(oCheckBox);
					Literal oLiteral = new Literal();
					oLiteral.Text = @"&nbsp;&nbsp;";
					oCell.Controls.Add(oLiteral);
					oCell.CssClass= "dataleft";
					oCell.Wrap = true;
					i++;
					if (i == sColumnArray.Length)
					{
						break;
					}
				}
				oCell.VerticalAlign = VerticalAlign.Top;
				oCell.Attributes.Add("valign","top");
 
				oTableRow.Cells.Add(oCell);
				oTable.Rows.Add(oTableRow);
				i--;
			}
			
			spnTable.Controls.Add(oTable);
		}

		private void cmdSynchronize_Click(object sender, System.EventArgs e)
		{
			string sChoosenCols = "";
			string sChoosenTable = "";
			getStatementToExecute(ref sChoosenCols, ref sChoosenTable);
			Session["colums_sel"] = "SELECT " + sChoosenCols + " FROM "  + sChoosenTable;
			Response.Write("<script language='Javascript'>" + Environment.NewLine); 
			System.Text.StringBuilder oBuilder  = new System.Text.StringBuilder();
			oBuilder.Append("window.parent.frames['tree'].location.reload();" + Environment.NewLine); 
			oBuilder.Append("</script>" + Environment.NewLine); 
			Response.Write(oBuilder.ToString());
		}
		private void getStatementToExecute(ref string sChoosenCols, ref string sChoosenTable)
		{
			if (Session["colums_sel"].ToString() != "")
			{
				string sChildTable = "";
				Table oTable = new Table();
				oTable = (Table)spnTable.FindControl("tblColumns");
				foreach(TableCell oChildCell in oTable.Rows[0].Cells)
				{
					Table oChildTable = (Table) oChildCell.Controls[0];
					sChildTable = ((HtmlGenericControl)oChildTable.Rows[0].Cells[0].Controls[0]).InnerText;
					bool bChoosen = false;
					for(int i=1; i < oChildTable.Rows.Count; i++)
					{
						CheckBox oControl = (CheckBox)oChildTable.Rows[i].Cells[0].Controls[0];
						CheckBox oChk = (CheckBox)oControl;
						if (oChk.Checked == true)
						{
							bChoosen = true;
							sChoosenCols = sChoosenCols + ((sChoosenCols == "")? "" : ", ") + sChildTable + "." + oChk.Text;
						}
					}
					if (bChoosen == true)
					{
						sChoosenTable = sChoosenTable  + ((sChoosenTable == "")? "" : ", ") + sChildTable;					
					}
				}
			}
		}

		protected override void cmdSave_Click(object sender, System.EventArgs e)
		{
			SetFocus(txtSQLName);
			showGrid(false,false,false,false,false);
			trLoadSQL.Visible = false;
			SaveBut.Visible = true;
			SaveDet.Visible = true;
            txtSQLName.Text = "";
            cmdSaveSQL.Text = Convert.ToString(ViewState["RES_BTN_SAVE"]);
		}
		protected override void cmdSaveSQL_Click(object sender, System.EventArgs e)
		{
			string sExecuteQuery = getExecuteQuery();
			saveSQL(sExecuteQuery);
            cmdSaveSQL.Text = "Overwrite";
		}
		protected override void cmdLoad_Click(object sender, System.EventArgs e)
		{
			//txtOrderBy.Text = "";
			//base.cmdLoad_Click(sender,e);
            Response.Redirect("content.aspx?PageSelected=Spider&Module=Spider&PageRequestedBy=LoadQuery");
		}
		private void imgDelete_Command(object sender, CommandEventArgs e)
		{
			if (e.CommandName != "")
			{
                removeTable(Session["colums_sel"].ToString(), e.CommandName);
			}
			this.OnLoad(e);
		}

		protected override void InitializeComponent()
		{
            base.InitializeComponent();
		}
		public void LoadQuery1(object sender, System.Web.UI.WebControls.CommandEventArgs e )
		{
			Session["colums_sel"] = "";
			txtEditor.Text = "";
			txtOrderBy.Text = "";
			string strQuery = getQueryFromDb(e.CommandArgument.ToString());
			int startIndex = strQuery.ToUpper().IndexOf(" WHERE ");
			int endIndex = strQuery.ToUpper().IndexOf(" ORDER BY ");
			if (startIndex < 0)
				txtEditor.Text = "";
			else
			{
				if (endIndex < 0)
				{
					txtEditor.Text = strQuery.Substring(startIndex + 7);
				}
				else
				{
					txtEditor.Text = strQuery.Substring(startIndex + 7, endIndex - startIndex - 6);
				}
			}
			if (endIndex < 0)
				txtOrderBy.Text = "";
			else
				txtOrderBy.Text = strQuery.Substring(endIndex + 10);
			int tableIndex = strQuery.ToUpper().IndexOf(" FROM ");
			string strColNames = strQuery.ToUpper().Substring(7,tableIndex-6);
			string sChosenTables = "";
			if (startIndex < 0 && endIndex < 0)
				sChosenTables = strQuery.Substring(tableIndex+6);
			else
				if (startIndex < 0)
				sChosenTables = strQuery.Substring(tableIndex + 6,endIndex - tableIndex - 5);
			else
				sChosenTables = strQuery.Substring(tableIndex + 6,startIndex - tableIndex - 5);
			
			sChosenTables = sChosenTables.ToUpper();
			sChosenTables = sChosenTables.Replace(" ","");
            HidColNames.Value = strColNames;
            setSession("add",sChosenTables);
		}
        private void setSession(string pstrActionType, string pstrChosenTables)
        {
            string sExistingTables = "";
            string sTable = pstrChosenTables;
            if (Session["colums_sel"] != null)
            {
                sExistingTables = Convert.ToString(Session["colums_sel"]);
            }
            if (pstrActionType == "add")
            {
                Session["colums_sel"] = addTable(sExistingTables, sTable);
            }
            if (pstrActionType == "delete")
            {
                Session["colums_sel"] = removeTable(sExistingTables, sTable);
                HinhTableClose.Value = string.Empty;
            }
            if (pstrActionType == "deleteAll")
            {
                Session["colums_sel"] = "";
            }
        }

        private bool TableExistsAlreadyInSession(string sExistingTables, string sTable)
        {
            string oCheckTables = "," + sExistingTables + ",";
            if (sExistingTables != "")
            {
                if (oCheckTables.IndexOf("," + sTable + ",") == -1)
                {
                    return false;
                }
                return true;
            }
            else
            {
                return false;
            }

        }
        private string addTable(string sExistingTables, string sTable)
        {
            if (!TableExistsAlreadyInSession(sExistingTables, sTable))
            {
                sExistingTables = sExistingTables + ((sExistingTables != "") ? "," : "") + sTable;
            }
            return sExistingTables;
        }
        public string removeTable(string sExistingTables, string sTable)
        {
            if (TableExistsAlreadyInSession(sExistingTables, sTable))
            {
                string oCheckTables = "," + sExistingTables + ",";
                oCheckTables = oCheckTables.Replace("," + sTable + ",", ",");
                if (oCheckTables.Length > 3)
                {
                    sExistingTables = oCheckTables.Substring(1, oCheckTables.Length - 2);
                }
                else
                {
                    sExistingTables = "";
                }
            }
            return sExistingTables;
        }

		protected override void cmdCancelLoad_Click(object sender, System.EventArgs e)
		{
            txtSQLName.Text = "";
			txtOrderBy.Text = "";
            trLoadSQL.Visible = false;
            SaveDet.Visible = false;
            SaveBut.Visible = false;
		}

		protected override void testedQueries_Click(object sender, System.EventArgs e)
		{
           
            ExportList.Visible = false;
            ExportLink.Visible = false;
            Exportbtn.Visible = false;
            base.testedQueries_Click(sender,e);
		}

		protected override void saveTestedBtn_Click(object sender, System.EventArgs e)
		{
		    base.saveTestedBtn_Click(sender,e);
		}
	}
}
