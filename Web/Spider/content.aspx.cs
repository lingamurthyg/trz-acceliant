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
using System.Text;
using System.IO;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Configuration;
using System.Text.RegularExpressions;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using EvoPdf.HtmlToPdf;
using EvoPdf.HtmlToPdf.PdfDocument;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
//using System.Runtime.InteropServices; 
//using System.Reflection;

namespace Acceliant.Spider
{
    public partial class content : System.Web.UI.Page 
	{
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strTypeSql = "";
        string strSavedSql = "";
        public string strSelectAll = "";
        public string strClearAll = "";
        string strEnterSQlName = "";
        bool appLanguage = true;
        
        protected DataLayer DataLayerObject;

        protected IDbDataAdapter Adapter;
        private Hashtable localizationTable = new Hashtable();

		protected void Page_Load(object sender, System.EventArgs e)
		{
            strLoginID = Convert.ToString(Session["LoginID"]);
            strTrialName = Convert.ToString(Session["TrialName"]);
            strLanguage = Convert.ToString(Session["Language"]);
            Localization();
            populateListItem();
            if (!(IsPostBack))
            {
                txtEditor.Text = string.Empty;
                // Selects and Displays the Table on click of the Table in the treeview
				showGrid(false,false,false,false,false);
				if (System.IO.Path.GetFileName(Request.FilePath).ToUpper()  == "CONTENT.ASPX")
				{
					if (Session["QueryContent"] != null)
					{
						txtEditor.Text = Session["QueryContent"].ToString();
					}
                    if (Request["PageRequestedBy"] == "LoadQuery")
                    {
                        txtEditor.Text = string.Empty;
                        SaveDet.Visible = false;
                        SaveBut.Visible = false;
                        trLoadSQL.Visible = true;
                        loadSavedSQLs();			
                    }
				}
				else
				{
					cmdCancelLoad.Attributes.Add ("onclick", "return RemoveAll()");
					cmdLoad.Attributes.Add ("onclick", "return RemoveAll()");
				}
			}
			SetFocus(txtEditor);
		}
		
        //Added by manju p for localization on 1st june, 2011
        public void Localization()
        {
            string lstrResourceDesc = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                this.Page.Title = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CONTENTPAGETITLE", ref lstrResourceDesc);
                try
                {
                    lblHeading.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CUSTOMIZEDQUERYFOREXECUTION", ref lstrResourceDesc);
                    lblTypeSql.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_TYPESQLHERE", ref lstrResourceDesc);
                    lblSavedSql.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SAVEDSQLS", ref lstrResourceDesc);
                    strSelectAll = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SELECTALLLINK", ref lstrResourceDesc);
                    strClearAll = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CLEARALLLINK", ref lstrResourceDesc);
                    lblEnterSQlName.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ENTERSQLNAME", ref lstrResourceDesc);

                    cmdRun.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EXECUTEQUERY", ref lstrResourceDesc);
                    cmdLoad.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_LOADQUERY", ref lstrResourceDesc);
                    cmdSave.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SAVEQUERY", ref lstrResourceDesc);
                    testedQueries.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SHAREDQUERIES", ref lstrResourceDesc);


                    dgListSQL.Columns[1].HeaderText = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SQLNAME", ref lstrResourceDesc);
                    dgListSQL.Columns[2].HeaderText = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_LASTMODIFIED", ref lstrResourceDesc);
                    dgListSQL.Columns[3].HeaderText = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SAVEDBY", ref lstrResourceDesc);

                    cmdCancelLoad.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CANCEL", ref lstrResourceDesc);
                    saveTestedBtn.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SAVEASSHAREDQUERIES", ref lstrResourceDesc);

                    //cmdSaveSQL.Text = LoadResource("RES_BTN_SAVE");
                    cmdCancelSave.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CANCEL", ref lstrResourceDesc);
                    btnExport.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EXPORT", ref lstrResourceDesc);
                }
                catch
                {
                }
                localizationTable.Add("Executed Sucessfully", objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EXECUTEDSUCCESSFULLY", ref lstrResourceDesc));
                localizationTable.Add("Rows are Deleted Sucessfully", objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ROWSDELETEDSUCCESSFULLY", ref lstrResourceDesc));
                localizationTable.Add("Rows are Inserted Sucessfully", objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ROWSINSERTEDSUCCESSFULLY", ref lstrResourceDesc));
                localizationTable.Add("Rows are Updated Sucessfully", objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ROWSUPDATEDSUCCESSFULLY", ref lstrResourceDesc));
                localizationTable.Add("The Number of Rows Affected", objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_NUMBEROFROWSAFFECTED", ref lstrResourceDesc));

                ViewState["RES_LBL_PLZSUPPLYSTATEMENTSTOEXECUTE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PLZSUPPLYSTATEMENTSTOEXECUTE", ref lstrResourceDesc);
                ViewState["RES_LBL_ERRORHASOCCURED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ERRORHASOCCURED", ref lstrResourceDesc);
                ViewState["RES_LBL_EXCEL"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EXCEL", ref lstrResourceDesc);
                ViewState["RES_LBL_PDF"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PDF", ref lstrResourceDesc);
                ViewState["RES_LBL_USERNOPERMISSION"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_USERNOPERMISSION", ref lstrResourceDesc);
                ViewState["RES_LBL_ERROROCCUREDWHILEUPDATING"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ERROROCCUREDWHILEUPDATING", ref lstrResourceDesc);
                ViewState["RES_LBL_ERROROCCUREDWHILEDELETING"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ERROROCCUREDWHILEDELETING", ref lstrResourceDesc);
                ViewState["RES_LBL_ERROROCCUREDWHILENAVIGATING"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ERROROCCUREDWHILENAVIGATING", ref lstrResourceDesc);
                ViewState["RES_LBL_NOSAVEDSQLFORTHISUSER"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_NOSAVEDSQLFORTHISUSER", ref lstrResourceDesc);
                ViewState["RES_LBL_PLZSUPPLYSTATEMENTTOSAVE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PLZSUPPLYSTATEMENTTOSAVE", ref lstrResourceDesc);
                ViewState["RES_BTN_SAVE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_BTN_SAVE", ref lstrResourceDesc);
                ViewState["RES_LBL_AUDITFAILED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_AUDITFAILED", ref lstrResourceDesc);
                ViewState["RES_LBL_ERRORHASOCCURED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ERRORHASOCCURED", ref lstrResourceDesc);
                ViewState["RES_LBL_PLZENTERSQLNAMETOSAVE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PLZENTERSQLNAMETOSAVE", ref lstrResourceDesc);
                ViewState["RES_LBL_PLZENTERVALIDSQLNAMETOSAVE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PLZENTERVALIDSQLNAMETOSAVE", ref lstrResourceDesc);
                ViewState["RES_LBL_NAMEEXISTSWANTTOOVERWRITE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_NAMEEXISTSWANTTOOVERWRITE", ref lstrResourceDesc);
                ViewState["RES_LBL_SAVEFAILED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SAVEFAILED", ref lstrResourceDesc);
                ViewState["RES_LBL_SQLSAVEDSUCCESSFULLY"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SQLSAVEDSUCCESSFULLY", ref lstrResourceDesc);
                ViewState["RES_LBL_NORECORDSTOEXPORT"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_NORECORDSTOEXPORT", ref lstrResourceDesc);
                ViewState["RES_LBL_NOTESTEDSQLFORTHISUSER"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_NOTESTEDSQLFORTHISUSER", ref lstrResourceDesc);
                ViewState["RES_LBL_TESTEDSQLSAVEDSUCCESSFULLY"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_TESTEDSQLSAVEDSUCCESSFULLY", ref lstrResourceDesc);
                ViewState["RES_LBL_PLZSELETATLEASTONEQUERY"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PLZSELETATLEASTONEQUERY", ref lstrResourceDesc);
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
            try
            {
                SelExportType.Items[0].Text = Convert.ToString(ViewState["RES_LBL_EXCEL"]);
                SelExportType.Items[1].Text = Convert.ToString(ViewState["RES_LBL_PDF"]);
            }
            catch (Exception ExpopulateListItem)
            {
                AccLogHandler.LogMessage(strTrialName, ExpopulateListItem.ToString());
            }
        }

		// On Click of the Run button, this executes the command available in the Editor TextArea
		protected virtual void cmdRun_Click(object sender, System.EventArgs e)
		{
			trLoadSQL.Visible = false;
            SaveDet.Visible = false;
            SaveBut.Visible = false;
            Exportbtn.Visible = true;
            ExportList.Visible = true;
            ExportLink.Visible = true;
			try
			{
				string sExecutable;
				sExecutable = txtEditor.Text.Trim();
				if (sExecutable != "")
					
					runCommand(sExecutable);
				else
                    txtResult.Text = Convert.ToString(ViewState["RES_LBL_PLZSUPPLYSTATEMENTSTOEXECUTE"]);
			}
            catch (Exception ExcmdRunClick)
			{
                AccLogHandler.LogException(strTrialName, ExcmdRunClick);
			}
		}


		// This subroutines executes the command in the editor textarea
		public void runCommand(string sExecuteString)
		{
			Session["QueryContent"] = sExecuteString;
			if (Session["oDs"] != null)
			{
				Session["oDs"] = null;
			}
			if (Session["oDsOriginal"] != null)
			{
				Session["oDsOriginal"] = null;
			}
            dgResult.EditItemIndex = -1;
            dgResult.CurrentPageIndex = 0;
            DataLayerObject = new DataLayer(strTrialName);
            DataLayerObject.localizedTable = localizationTable;
			DataSet oDSResult  = new DataSet();
			if (Session["iRoleID"] != null)
			{
				if (!(RolesComp.HasAccessManually(Session["iRoleID"].ToString(),DataLayerObject.getAction(sExecuteString),Server.MapPath("Roles.xml"))))
				{
                    txtResult.Text = Convert.ToString(ViewState["RES_LBL_USERNOPERMISSION"]) + " : " + DataLayerObject.getAction(sExecuteString);
					return;
				}
			}
			oDSResult = Execute(sExecuteString, DataLayerObject);	
            if (DataLayerObject.bEditable == false)
            {
                dgResult.Columns[0].Visible = false;
                dgResult.Columns[1].Visible = false;
            }

			if (Session["iRoleID"] != null)
			{
				//if (ConfigurationSettings.AppSettings["RoleAccess"].ToString() == "1")
				//{
					int iRoleID;
					iRoleID = Convert.ToInt32(Session["iRoleID"]);
//					if (!((iRoleID == 2) || (iRoleID == 4) || (iRoleID == 8)))
//					{
//						dgResult.Columns[0].Visible = false;
//					}
//					if (!((iRoleID == 4) || (iRoleID == 8)))
//					{
//						dgResult.Columns[1].Visible = false;
//					}
                    if (iRoleID == 2)
                    {
                        dgResult.Columns[0].Visible = true;
                        dgResult.Columns[1].Visible = false;
                    }
                    else if ((iRoleID == 4) || (iRoleID == 8))
                    {
                        dgResult.Columns[0].Visible = true;
                        dgResult.Columns[1].Visible = true;
                    }
                    else
                    {
                        dgResult.Columns[0].Visible = false;
                        dgResult.Columns[1].Visible = false;
                    }
				//}
			}

			if (oDSResult.Tables.Count > 0)
			{
				if (Convert.ToBoolean(oDSResult.Tables[0].Rows[0][0]) == true)
				{
					if (oDSResult.Tables.Count > 1)
					{
						//dgResult.Visible = true;
						showGrid(true,true,true,true,true);

						bool bChange = false;
						foreach (DataColumn oCol in oDSResult.Tables[1].Columns)
						{
							if (oCol.DataType == System.Type.GetType("System.Guid"))
							{
								bChange = true;
								break;
							}
						}
						if (bChange == true)
						{
							DataSet oDsNew = new DataSet();
							DataTable oDt = new DataTable();
							Session["oDsOriginal"]  = oDSResult;
							foreach(DataColumn oDC in oDSResult.Tables[1].Columns)
							{
								if (oDC.DataType == System.Type.GetType("System.Guid" ))
								{
									oDt.Columns.Add(oDC.ColumnName, System.Type.GetType("System.String"));
								}
								else
								{
									oDt.Columns.Add(oDC.ColumnName, oDC.DataType);
								}
							}
							foreach(DataRow oDr in oDSResult.Tables[1].Rows)
							{
								DataRow oDrNewTable = oDt.NewRow();

								
								for(int i =0; i < oDr.ItemArray.Length; i++)
								{
									if (oDr.ItemArray[i].GetType() == System.Type.GetType("System.Guid"))
									{
										oDrNewTable[i] = Convert.ToString(oDr.ItemArray[i]);
									}
									else
									{
										oDrNewTable[i] = oDr.ItemArray[i];
									}
								}
								oDt.Rows.Add(oDrNewTable);
							}
							oDsNew.Merge(oDSResult.Tables[0]);
							oDsNew.Merge(oDt);
							Session["oDs"] = oDsNew;
						}
						else
						{
							Session["oDs"] = oDSResult;
						}
                        dgResult.DataSource = ((DataSet)Session["oDs"]).Tables[1];
                        dgResult.DataBind();
						fnChangeVisibility();
					}
					else
					{
						//dgResult.Visible = false;
						showGrid(false,false,false,false,false);
					}
				}
				else
				{
					//dgResult.Visible = false;
					showGrid(false,false,false,false,false);

				}
				
                txtResult.Text = oDSResult.Tables[0].Rows[0][1].ToString();


				//Audlin for Audit Trails
				bool SuccessInd = Convert.ToBoolean(oDSResult.Tables[0].Rows[0][0].ToString());
				string action = "EQ";
				//To escape the quote
				sExecuteString = sExecuteString.Replace("'","''");
				/*string strXMLQuery = xParser.getXMLforStatement(sExecuteString);
				if (strXMLQuery.StartsWith("<error>"))
				{
					txtResult.Text = "Error in converting to XML:";
					txtResult.Text += strXMLQuery.Substring(7,strXMLQuery.Length-13);
					return;
				}*/
				string strSQL = "Insert into SPIDERAUDITTRAIL (DESCRIPTION, OPRFLAG, LOGINID, TIMESTAMP) values ('";
				strSQL += sExecuteString + "','" + action + "','" + Convert.ToString(Session["LoginID"]) + "',";
                if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL += " sysdate ) ";
                else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL += " getdate() ) ";
                auditAction(SuccessInd, strSQL, DataLayerObject);
			}
            dgResult.Dispose();
            dgResult = null;
		}

		#region Web Form Designer generated code
		override protected void OnInit(EventArgs e)
		{
			//
			// CODEGEN: This call is required by the ASP.NET Web Form Designer.
			//
			InitializeComponent();
			base.OnInit(e);
		}
		
		protected virtual void InitializeComponent()
		{
            this.dgResult.CancelCommand += new System.Web.UI.WebControls.DataGridCommandEventHandler(this.dgResult_CancelCommand);
            this.dgResult.EditCommand += new System.Web.UI.WebControls.DataGridCommandEventHandler(this.dgResult_EditCommand);
            this.dgResult.SortCommand += new System.Web.UI.WebControls.DataGridSortCommandEventHandler(this.dgResult_SortCommand);
            this.dgResult.UpdateCommand += new System.Web.UI.WebControls.DataGridCommandEventHandler(this.dgResult_UpdateCommand);
            this.dgResult.DeleteCommand += new System.Web.UI.WebControls.DataGridCommandEventHandler(this.dgResult_DeleteCommand);

		}
		#endregion
		private void dgResult_EditCommand(object source, DataGridCommandEventArgs e)
		{

            dgResult.EditItemIndex = e.Item.ItemIndex;
			if (Session["oDs"] != null)
			{
                dgResult.DataSource = ((DataSet)Session["oDs"]).Tables[1];
                dgResult.DataBind();
				fnChangeVisibility();
			}
			
		}

		private void dgResult_UpdateCommand(object source, DataGridCommandEventArgs e)
		{
			try
			{
				if (e.Item.ItemType == ListItemType.EditItem)
				{
					Adapter = (IDbDataAdapter)Session["mydataadapter"];

					DataSet oDs = new DataSet();
					oDs = (DataSet)Session["oDs"];
					DataSet oDsOriginal = new DataSet();
					bool bOriginal = false;
					if (Session["oDsOriginal"] != null)
					{
						oDsOriginal = (DataSet)Session["oDsOriginal"];
						bOriginal = true;
					}
					int iEIndex = e.Item.ItemIndex;
					int iDeleteExists = 0;
					iDeleteExists = ((e.Item.Cells[1].Controls[0].GetType().ToString() == "System.Web.UI.WebControls.DataGridLinkButton")? 1 : 0);
					int j = 1 + iDeleteExists;
					for(int i=0 ; i < oDs.Tables[1].Rows[iEIndex].ItemArray.Length; i++)
					{
						switch (oDs.Tables[1].Columns[i].DataType.ToString())
						{
							case "System.String" :
							{
								oDs.Tables[1].Rows[iEIndex][i] = ((TextBox)e.Item.Cells[j].Controls[0]).Text;
								j = j+1;
								break;
							}
							case "System.DateTime" :
							{
								oDs.Tables[1].Rows[iEIndex][i] = Convert.ToDateTime(((TextBox)e.Item.Cells[j].Controls[0]).Text);
								j = j+1;
								break;
							}
							case "System.Double" :
							{
								oDs.Tables[1].Rows[iEIndex][i] = Convert.ToDouble(((TextBox)e.Item.Cells[j].Controls[0]).Text);
								j = j+1;
								break;
							}
							case "System.Int32" :
							{
								oDs.Tables[1].Rows[iEIndex][i] = Convert.ToInt32(((TextBox)e.Item.Cells[j].Controls[0]).Text);
								j = j+1;
								break;
							}
							case "System.Guid":
							{
								oDs.Tables[1].Rows[iEIndex][i] = ((TextBox)e.Item.Cells[j].Controls[0]).Text;
								j = j+1;
								break;
							}
							case "System.Boolean" :
							{
								if (((TextBox)e.Item.Cells[j].Controls[0]).Text == "True")
									oDs.Tables[1].Rows[iEIndex][i] = true;
								else
									oDs.Tables[1].Rows[iEIndex][i] = false;
								j = j+1;
								break;
							}
							default:
							{
								oDs.Tables[1].Rows[iEIndex][i] = ((TextBox)e.Item.Cells[j].Controls[0]).Text;
								j = j+1;
								break;
							}
						}
					}


					// Updating the Original DataSet
					if (bOriginal == true)
					{
						j = 1 + iDeleteExists;
						for(int i=0 ; i < oDsOriginal.Tables[1].Rows[iEIndex].ItemArray.Length; i++)
						{
							switch (oDsOriginal.Tables[1].Columns[i].DataType.ToString())
							{
								case "System.String" :
								{
									oDsOriginal.Tables[1].Rows[iEIndex][i] = ((TextBox)e.Item.Cells[j].Controls[0]).Text;
									j = j+1;
									break;
								}
								case "System.DateTime" :
								{
									oDsOriginal.Tables[1].Rows[iEIndex][i] = Convert.ToDateTime(((TextBox)e.Item.Cells[j].Controls[0]).Text);
									j = j+1;
									break;
								}
								case "System.Double" :
								{
									oDsOriginal.Tables[1].Rows[iEIndex][i] = Convert.ToDouble(((TextBox)e.Item.Cells[j].Controls[0]).Text);
									j = j+1;
									break;
								}
								case "System.Int32" :
								{
									oDsOriginal.Tables[1].Rows[iEIndex][i] = Convert.ToInt32(((TextBox)e.Item.Cells[j].Controls[0]).Text);
									j = j+1;
									break;
								}
								case "System.Guid":
								{
									Guid oGuid = new System.Guid(((TextBox)e.Item.Cells[j].Controls[0]).Text);
									oDsOriginal.Tables[1].Rows[iEIndex][i] = oGuid;
									j = j+1;
									break;
								}
								case "System.Boolean" :
								{
									if (((TextBox)e.Item.Cells[j].Controls[0]).Text == "True")
										oDsOriginal.Tables[1].Rows[iEIndex][i] = true;
									else
										oDsOriginal.Tables[1].Rows[iEIndex][i] = false;
									j = j+1;
									break;
								}
								default:
								{
									oDsOriginal.Tables[1].Rows[iEIndex][i] = ((TextBox)e.Item.Cells[j].Controls[0]).Text;
									j = j+1;
									break;
								}
							}
						}
					}


					if (oDs.HasChanges())
					{
						txtResult.Text = "Row Updated.";
						if (bOriginal == true)
						{
							Adapter.Update(oDsOriginal);
						}
						else
						{
							Adapter.Update(oDs);
						}
					}

                    dgResult.EditItemIndex = -1;
					Session["oDs"] = oDs;

					if (bOriginal == true)
					{
						Session["oDsOriginal"] = oDsOriginal;
					}	

					if (Session["oDs"] != null)
					{
                        dgResult.DataSource = ((DataSet)Session["oDs"]).Tables[1];
                        dgResult.DataBind();
						fnChangeVisibility();
						//				BindWithGrid(dgResult, ((DataSet)Session["oDs"]).Tables[1]);
					}
				}
			}
			catch(Exception ex)
			{
				txtResult.Text = Convert.ToString(ViewState["RES_LBL_ERROROCCUREDWHILEUPDATING"]) + " : "  + ex.Message;
			}
		}

		private void dgResult_CancelCommand(object source, DataGridCommandEventArgs e)
		{
            dgResult.EditItemIndex = -1;
			if (Session["oDs"] != null)
			{
                dgResult.DataSource = ((DataSet)Session["oDs"]).Tables[1];
                dgResult.DataBind();
				fnChangeVisibility();
			}
		}

		private void dgResult_DeleteCommand(object source, DataGridCommandEventArgs e)
		{
			try
			{
				Adapter = (IDbDataAdapter)Session["mydataadapter"];
				DataSet oDs = new DataSet();
				oDs = (DataSet)Session["oDs"];
				DataSet oDsOriginal = new DataSet();
				bool bOriginal = false;
				if (Session["oDsOriginal"] != null)
				{
					oDsOriginal = (DataSet)Session["oDsOriginal"];
					bOriginal = true;
				}
				int iEIndex = e.Item.ItemIndex;	
				oDs.Tables[1].Rows[iEIndex].Delete();
				if (bOriginal == true)
				{
					oDsOriginal.Tables[1].Rows[iEIndex].Delete();
				}
				if (oDs.HasChanges())
				{
					txtResult.Text = "Row Deleted.";
					if (bOriginal == true)
					{
						Adapter.Update(oDsOriginal);
					}
					else
					{
						Adapter.Update(oDs);
					}
				}
		
				Session["oDs"] = oDs;
				if (bOriginal == true)
				{
					Session["oDsOriginal"] = oDsOriginal;
				}
				if (Session["oDs"] != null)
				{
                    dgResult.DataSource = ((DataSet)Session["oDs"]).Tables[1];
                    dgResult.DataBind();
					fnChangeVisibility();
				}
			}
			catch(Exception ex)
			{
				txtResult.Text = Convert.ToString(ViewState["RES_LBL_ERROROCCUREDWHILEDELETING"]) + " : "  + ex.Message;
			}
		
		}

		private void dgResult_SortCommand(object source, DataGridSortCommandEventArgs e)
		{
		}
		public void LoadQuery(object sender, System.Web.UI.WebControls.CommandEventArgs e )
		{
			string strQuery = getQueryFromDb(e.CommandArgument.ToString());
			txtEditor.Text = strQuery;
		}
		public void Navigate(object sender , System.Web.UI.WebControls.CommandEventArgs e )
		{
			try
			{
				switch (e.CommandName)
				{
					case "First"  : 
					{
                        dgResult.CurrentPageIndex = 0;
						break;
					}
					case "Previous" : 
					{
                        dgResult.CurrentPageIndex = Math.Max(0, dgResult.CurrentPageIndex - 1);
						break;
					}

					case "Next" : 
					{
                        dgResult.CurrentPageIndex = Math.Min(dgResult.PageCount - 1, dgResult.CurrentPageIndex + 1);
						break;
					}

					case "Last" :
					{
                        dgResult.CurrentPageIndex = dgResult.PageCount - 1;
						break;
					}
				}
				if ( Session["oDs"] != null)
				{
                    dgResult.DataSource = ((DataSet)Session["oDs"]).Tables[1];
                    dgResult.DataBind();
					fnChangeVisibility();
				}
			}
			catch (Exception ExNavigate)
			{
                AccLogHandler.LogMessage(strTrialName, ExNavigate.ToString());
				txtResult.Text = Convert.ToString(ViewState["RES_LBL_ERROROCCUREDWHILENAVIGATING"]) + " : "  + ExNavigate.Message;
			}
		}
		private void fnChangeVisibility()
		{
			showGrid(true,true,true,true,true);
            if (dgResult.Items.Count > 0)
			{

                if (dgResult.CurrentPageIndex == 0)
				{
                    if (dgResult.PageCount == 1)
					{
						lnkFirst.Enabled = false;
						lnkPrevious.Enabled = false;
						lnkNext.Enabled = false;
						lnkLast.Enabled = false;
					}
					else
					{
						lnkFirst.Enabled = false;
						lnkPrevious.Enabled = false;
						lnkNext.Enabled = true;
						lnkLast.Enabled = true;
					}
				}
				else 
				{

                    if (dgResult.CurrentPageIndex == (dgResult.PageCount - 1))
					{
						lnkFirst.Enabled = true;
						lnkPrevious.Enabled = true;
						lnkNext.Enabled = false;
						lnkLast.Enabled = false;
					}
					else
					{
						lnkFirst.Enabled = true;
						lnkPrevious.Enabled = true;
						lnkNext.Enabled = true;
						lnkLast.Enabled = true;
					}
				}
			}
			else
			{
				showGrid(true,false,false,false,false);
				lnkFirst.Enabled = false;
				lnkPrevious.Enabled = false;
				lnkNext.Enabled = false;
				lnkLast.Enabled = false;
			}
		}
		protected void showGrid(bool bGrid, bool bFirst, bool bPrev, bool bNext, bool bLast)
		{
			btnExport.Visible  = bGrid;
			SelExportType.Visible = bGrid;
            dgResult.Visible = bGrid;
			lnkFirst.Visible = bFirst;
			lnkPrevious.Visible= bPrev;
			lnkNext.Visible= bNext;
			lnkLast.Visible = bLast;

		}
		//Execute the SQL Commands based on the Type of the Command
		public DataSet Execute(string sExecuteStatement, DataLayer oDtLayer)
		{
			DataSet oDsResult = new DataSet();
			try
			{
				string sAction;
				sAction = oDtLayer.getAction(sExecuteStatement);
				switch (sAction.ToUpper())
				{
					case "SELECT" : 
					{
						oDsResult = oDtLayer.Select(sExecuteStatement);
						Session["mydataadapter"] = oDtLayer.Adapter;
						break;
					}
					case "DELETE" :
					{
						oDsResult = oDtLayer.Delete(sExecuteStatement);
						break;
					}
					case "INSERT" :
					{
						oDsResult = oDtLayer.Insert(sExecuteStatement);
						break;
					}
					case "UPDATE" :
					{
						oDsResult = oDtLayer.Update(sExecuteStatement);
						break;
					}
					default :
					{
						oDsResult = oDtLayer.Other(sExecuteStatement);
						Session["mydataadapter"] = oDtLayer.Adapter;
						break;
					}
				}
			}
            catch (Exception ExExecute)
			{
                AccLogHandler.LogMessage(strTrialName, ExExecute.ToString());
                oDsResult.Tables.Add(oDtLayer.ErrorDataTable(ExExecute.Message));
			}
			return oDsResult;
		}

		protected virtual void cmdLoad_Click(object sender, System.EventArgs e)
		{
			showGrid(false,false,false,false,false);
			txtEditor.Text = "";
			SaveDet.Visible = false;
			SaveBut.Visible = false;
			trLoadSQL.Visible = true;
			loadSavedSQLs();			
		}
		protected void loadSavedSQLs()
		{
			DataLayerObject = new DataLayer(strTrialName);
			
			string strSQL = "Select sqlid, sqlname, TIMESTAMP, loginid from spiderusersqls";
			if (Convert.ToString(Session["ViewAllQuery"]) != "Y")
                strSQL += " where loginid = '" + Convert.ToString(Session["LoginID"]) + "' and CHECKVALUE='0'";
			else
                strSQL += " where loginid = '" + Convert.ToString(Session["LoginID"]) + "' and CHECKVALUE='0'";
			DataSet DS = new DataSet();
			DS = DataLayerObject.Select(strSQL);
			DataSet newDS = new DataSet();
			newDS.Merge(DS.Tables[1]);
			if (DS.Tables[1].Rows.Count == 0)
			{
                txtResult.Text = Convert.ToString(ViewState["RES_LBL_NOSAVEDSQLFORTHISUSER"]);
				trLoadSQL.Visible=false;
				return;
			}
			//lstSQLs.DataSource = newDS;
			//lstSQLs.DataBind();
			dgListSQL.DataSource = newDS;
			dgListSQL.DataBind();
			trLoadSQL.Visible=true;
			spanLinks.Visible=true;
			spanSaveTested.Visible=true;
		}
		protected virtual void cmdSave_Click(object sender, System.EventArgs e)
		{
			//Session["QueryContent"] = txtEditor.Text;
			//Response.Redirect("ListFiles.aspx?action=save");
			//Audlin if SQL field is empty alert
			SetFocus(txtSQLName);
			showGrid(false,false,false,false,false);
			trLoadSQL.Visible = false;
			if (txtEditor.Text == "")
			{
                txtResult.Text = Convert.ToString(ViewState["RES_LBL_PLZSUPPLYSTATEMENTTOSAVE"]);
				return;
			}
			SaveBut.Visible = true;
			SaveDet.Visible = true;
            txtSQLName.Text = "";
            cmdSaveSQL.Text = Convert.ToString(ViewState["RES_BTN_SAVE"]);
			
		}
		private void fnWriteClientLogonPageScript()
		{
			string sJavascript;
			string sRedirect;
			if (Request.ServerVariables["HTTP_USER_AGENT"].IndexOf("Windows CE") > 0)
				sRedirect = "../Login.asp?TRANID=CTP004&TRIALNAME=" + Server.UrlEncode(Request.QueryString["TrialName"]);
			else
				sRedirect = "../Login.asp?TRANID=CTP003&TRIALNAME=" + Server.UrlEncode(Request.QueryString["TrialName"]);
			sJavascript = "<script language='javascript'>" + Environment.NewLine + 
				"window.parent.location.href = '"+ sRedirect +"';" + Environment.NewLine + 
				"</script>";
			Response.Write(sJavascript);
			Response.End();
		}

		//Audlin for Audit trails
		protected void auditAction(bool successIndicator, string sInsertString, DataLayer DataLayerAuditObject)
		{
			try
			{
				if (successIndicator)
				{
					DataSet oDSResult  = new DataSet();	
					oDSResult = DataLayerAuditObject.Insert(sInsertString);
					bool SuccessInd = Convert.ToBoolean(oDSResult.Tables[0].Rows[0][0]);
					if (SuccessInd)
						return;
					else
					{
                        Response.Write(Convert.ToString(ViewState["RES_LBL_AUDITFAILED"]));
						return;
					}
						
				}
				else
					return;
			}
            catch (Exception ExauditAction)
			{
                AccLogHandler.LogException(strTrialName, ExauditAction);
			}
		}
		//Audlin for Save SQL in Acceliant
		protected virtual void cmdSaveSQL_Click(object sender, System.EventArgs e)
		{
            bool SuccessSql = saveSQL(txtEditor.Text);
            if (SuccessSql)
                cmdSaveSQL.Text = "Overwrite";			
		}
        public bool IsAlphaNumeric(string strToCheck)
        {
            Regex pattern= new Regex("[^a-zA-Z0-9]");    
            return pattern.IsMatch(strToCheck);
        }

        public bool IsAlphaNumericForOtherLanguage(string strToCheck)
        {
            Regex pattern = new Regex("[&?'%<>+()=;]");
            return pattern.IsMatch(strToCheck);
        }

        protected bool saveSQL(string strQuery)
        {
            int sqlId = 1;
            string sqlName = txtSQLName.Text;
            bool blnStatusSql = false;
            if (sqlName == "")
            {
                txtResult.Text = Convert.ToString(ViewState["RES_LBL_PLZENTERSQLNAMETOSAVE"]);
                SetFocus(txtSQLName);
                return blnStatusSql;
            }
            if (appLanguage)
            {
                if (IsAlphaNumeric(sqlName))
                {
                    txtResult.Text = Convert.ToString(ViewState["RES_LBL_PLZENTERVALIDSQLNAMETOSAVE"]);
                    SetFocus(txtSQLName);
                    return blnStatusSql;
                }
            }
            else
            {
                if (IsAlphaNumericForOtherLanguage(sqlName))
                {
                    txtResult.Text = Convert.ToString(ViewState["RES_LBL_PLZENTERVALIDSQLNAMETOSAVE"]);
                    SetFocus(txtSQLName);
                    return blnStatusSql;
                }
            }
            string strSQL = "";
            string strSQLId = "";
            string oprFlag = "SA";
            DataLayerObject = new DataLayer(strTrialName);
            //Check if already present
            strSQL = "Select sqlid from spiderusersqls where sqlname='" + sqlName + "' and loginid = '" + Convert.ToString(Session["LoginID"]) + "'";
            strSQLId = DataLayerObject.fnExecuteScalar(strSQL);
            if (strSQLId.Trim() != "" && cmdSaveSQL.Text != "Overwrite")
            {
                txtSQLName.ReadOnly = true;
                txtResult.Text = Convert.ToString(ViewState["RES_LBL_NAMEEXISTSWANTTOOVERWRITE"]);
                cmdSaveSQL.Text = "Overwrite";
                return blnStatusSql;
            }

            if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                strSQL = "select nvl(max(SQLID),0)+1 from SPIDERUSERSQLS";
            else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                strSQL = "select ISNULL(max(sqlid),0)+1 from spiderusersqls";

            strSQLId = DataLayerObject.fnExecuteScalar(strSQL);
            sqlId = Convert.ToInt32(strSQLId);
            DataSet oDSResult = new DataSet();
            strQuery = strQuery.Replace("'", "''").Replace("\r", "").Replace("\n", "");
            /*string strXMLQuery = xParser.getXMLforStatement(strQuery);
            if (strXMLQuery.StartsWith("<error>"))
            {
                txtResult.Text = "Unable to Save:";
                txtResult.Text += strXMLQuery.Substring(7,strXMLQuery.Length - 13);
                return;
            }*/
            if (cmdSaveSQL.Text == "Overwrite")
            {
                oprFlag = "OW";
                strSQL = "Update SPIDERUSERSQLS set DESCRIPTION = '" + strQuery + "', TIMESTAMP = ";

                if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL += " sysdate";
                else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL += " getdate()";
                strSQL += " where sqlname = '" + sqlName + "' and loginid = '" + Convert.ToString(Session["LoginID"]) + "'";
                sqlId = sqlId - 1;
                oDSResult = DataLayerObject.Update(strSQL);
                cmdSaveSQL.Text = "Save";
                txtSQLName.ReadOnly = false;
            }
            else
            {
                strSQL = "Insert into SPIDERUSERSQLS values(" + sqlId + ",'" + Convert.ToString(Session["LoginID"]) + "','" + sqlName + "','";

                if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL += strQuery + "',sysdate,'0')";
                else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL += strQuery + "', getdate(),'0')";

                oDSResult = DataLayerObject.Insert(strSQL);
            }

            bool SuccessInd = Convert.ToBoolean(oDSResult.Tables[0].Rows[0][0]);
            if (!SuccessInd)
            {
                txtResult.Text = Convert.ToString(ViewState["RES_LBL_SAVEFAILED"]);
                return blnStatusSql;
            }

            strSQL = "Insert into SPIDERAUDITTRAIL (SQLID,SQLNAME, DESCRIPTION, OPRFLAG, LOGINID, TIMESTAMP) values (";
            strSQL += sqlId + ",'" + sqlName + "','" + strQuery + "','" + oprFlag + "','" + Convert.ToString(Session["LoginID"]) + "', ";
            if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                strSQL += " sysdate ) ";
            else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                strSQL += " getdate() ) ";
            oDSResult = DataLayerObject.Insert(strSQL);
            SuccessInd = Convert.ToBoolean(oDSResult.Tables[0].Rows[0][0]);
            if (!SuccessInd)
            {
                Response.Write(Convert.ToString(ViewState["RES_LBL_AUDITFAILED"]));
                return blnStatusSql;
            }
            txtResult.Text = Convert.ToString(ViewState["RES_LBL_SQLSAVEDSUCCESSFULLY"]);
            SaveDet.Visible = false;
            SaveBut.Visible = false;
            blnStatusSql = true;
            return blnStatusSql;
        }

		protected void cmdCancelSave_Click(object sender, System.EventArgs e)
		{
			if (cmdSaveSQL.Text != "Overwrite")
			{
				SaveDet.Visible = false;
				SaveBut.Visible = false;
			}
			cmdSaveSQL.Text = "Save";
			//txtSQLName.ReadOnly = false;
            txtSQLName.Text = "";
		}

		//Audlin for setting focus to web control
		protected void SetFocus( System.Web.UI.Control ctrl )
		{
            //string s = "<SCRIPT language=\"javascript\">" +
            //    "document.getElementById('" + ctrl.ID + "').focus() </SCRIPT>";

            //if (!this.IsStartupScriptRegistered ("focus")) 
            //{
            //    RegisterStartupScript("focus", s );
            //}
		}
		
		//		protected virtual void lstSQLs_SelectedIndexChanged(object sender, System.EventArgs e)
		//		{
		//			string strQuery = getQueryFromDb(lstSQLs.SelectedValue);
		//			txtEditor.Text = strQuery;
		//		}
		
		protected string getQueryFromDb(string sqlId)
		{
			string strSQL = "Select Description from spiderusersqls where sqlid = " + sqlId;
			DataLayerObject = new DataLayer(strTrialName);
			string strQuery = DataLayerObject.fnExecuteScalar(strSQL);
			return strQuery;
		}
		
		protected virtual void cmdCancelLoad_Click(object sender, System.EventArgs e)
		{
			trLoadSQL.Visible = false;
			txtEditor.Text = "";
		}

		protected void btnExport_Click(object sender, System.EventArgs e)
		{
			DataSet dsExport = (DataSet)Session["oDs"];
            if (dsExport.Tables[1].Rows.Count == 0)
            {

                Response.Write("<script>alert('" + Convert.ToString(ViewState["RES_LBL_NORECORDSTOEXPORT"]) + "');</script>");
                return;
            }
			string strFileName = "";
			string action = "";
			if (SelExportType.SelectedIndex == 0)		
			{
                strFileName = "Export" + Convert.ToString(Session["LoginID"]) + ".xlsx";
				action = "EX";
				//Response.ContentType = "application/vnd.ms-excel"; 
			}
			else if (SelExportType.SelectedIndex == 1)
			{
                strFileName = Server.MapPath(".") + "\\Export" + Convert.ToString(Session["LoginID"]) + ".pdf";
				action = "EP";
				//Response.ContentType = "application/pdf"; 
			}
			DataLayerObject = new DataLayer(strTrialName);
	
			string sExecuteString = Session["QueryContent"].ToString().Trim();
			sExecuteString = sExecuteString.Replace("'","''").Replace("\r","").Replace("\n","");
			string strSQL = "Insert into SPIDERAUDITTRAIL (DESCRIPTION, OPRFLAG, LOGINID, TIMESTAMP) values ('";
            strSQL += sExecuteString + "','" + action + "','" + Convert.ToString(Session["LoginID"]) + "',";
            if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                strSQL += " sysdate ) ";
            else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                strSQL += " getdate() ) "; bool SuccessInd = true;
			auditAction(SuccessInd, strSQL, DataLayerObject);

			FileInfo objFileInfo = new FileInfo(strFileName);
			if (objFileInfo.Exists)
			{
				objFileInfo.Delete();
			}
            if (SelExportType.SelectedIndex == 0)
            {
                //ExportUtil.fn_ExcelExport(dsExport, 1, Response, strFileName);
                toexcel(dsExport.Tables[1], strFileName);
            }
            else if (SelExportType.SelectedIndex == 1)
            {
                string urlToConvert = string.Empty;
                urlToConvert = Request.Url.AbsoluteUri;
                urlToConvert = urlToConvert.Remove(urlToConvert.LastIndexOf('/'));
                urlToConvert = urlToConvert + "/ExportToPdf.aspx?TrialName=" + strTrialName + "&LoginID=" + strLoginID;
                ConvertURLToPDF(strFileName, urlToConvert);
                System.IO.FileInfo file = new System.IO.FileInfo(strFileName);
                Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
                Response.AddHeader("Content-Length", file.Length.ToString());
                Response.ContentType = "application/octet-stream";
                Response.WriteFile(file.FullName);
                Response.End();
            }
		}

		private void btnView_Click(object sender, System.EventArgs e)
		{
            string FilePath = Server.MapPath(".") + "\\Export" + Convert.ToString(Session["LoginID"]) + ".xlsx";
			FileInfo objFileInfo = new FileInfo(FilePath);
			if (objFileInfo.Exists)
			{
				Response.ClearContent();
				Response.ClearHeaders();
				Response.ContentEncoding = System.Text.UTF8Encoding.UTF8;
				Response.ContentType = "application/vnd.ms-excel";
                Response.AddHeader("Content-Disposition", "attachment; filename='Export" + Convert.ToString(Session["LoginID"]) + ".xls'");
				/*FileStream fs = objFileInfo.OpenRead();
				byte[] objByte = new byte[fs.Length];
				fs.Read(objByte,0,(int)fs.Length);
				Response.BinaryWrite(objByte);*/
				Response.WriteFile(FilePath);
				Response.Flush();
				Response.Close();
			}
		}

		protected virtual void testedQueries_Click(object sender, System.EventArgs e)
		{
            SaveBut.Visible = false;
            SaveDet.Visible = false;
            Exportbtn.Visible = false;
            ExportLink.Visible = false;
            ExportList.Visible = false;
			DataLayerObject = new DataLayer(strTrialName);
			string strSQL = "Select sqlid, sqlname, TIMESTAMP, loginid from spiderusersqls";
			if (Convert.ToString(Session["ViewAllQuery"]) != "Y")
				//strSQL += " where loginid = '" + Session["LOGIN"] + "' and CHECKVALUE='1'";
				strSQL += " where CHECKVALUE = '1'";
			else
				//strSQL += " where loginid = '" + Session["LOGIN"] + "' and CHECKVALUE='1'";
				strSQL += " where CHECKVALUE = '1'";
			DataSet DS = new DataSet();
			DS = DataLayerObject.Select(strSQL);
			DataSet newDS = new DataSet();
			newDS.Merge(DS.Tables[1]);
			if (DS.Tables[1].Rows.Count == 0)
			{
                txtResult.Text = Convert.ToString(ViewState["RES_LBL_NOTESTEDSQLFORTHISUSER"]);
				trLoadSQL.Visible=false;
				return;
			}
			dgListSQL.DataSource = newDS;
			dgListSQL.DataBind();
			trLoadSQL.Visible=true;
			foreach(DataGridItem item in this.dgListSQL.Items)
			{
				CheckBox chb2 = new CheckBox();
				chb2 = (CheckBox)item.FindControl("Checkbox1");
				chb2.Visible = false;
			}
			spanLinks.Visible = false;
		    spanSaveTested.Visible = false;
		}

		protected virtual void saveTestedBtn_Click(object sender, System.EventArgs e)
		{
		   string hldQuery="";
		   string OPRFLAG1="CA";
		   DataSet oDSResult = new DataSet();
		   DataLayerObject = new DataLayer(strTrialName);
		   bool check;
		   foreach(DataGridItem item in this.dgListSQL.Items)
		   {
				
				//string f = ((TextBox)item.FindControl("MESSAGEID")).Text;
				DataSet oDsResult = new DataSet();
				CheckBox chb1 = new CheckBox();
				chb1 = (CheckBox)item.FindControl("Checkbox1");
				check = chb1.Checked;
				if(check==true)
				{
					hldQuery = ((LinkButton)item.FindControl("lnk")).Text;
					string strSQL;
                    strSQL = "Update SPIDERUSERSQLS set CHECKVALUE = '1' where SQLNAME = '" + hldQuery + "' and loginid = '" + Convert.ToString(Session["LoginID"]) + "'";
					oDsResult = DataLayerObject.Update(strSQL);
					chb1.Enabled = false;
				}
			}
			string strSQL1 = "Insert into SPIDERAUDITTRAIL (SQLNAME,OPRFLAG, LOGINID, TIMESTAMP) values ('";
			strSQL1 += hldQuery + "','" + OPRFLAG1 + "','" + strLoginID + "', ";
            if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                strSQL1 += " sysdate ) ";
            else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                strSQL1 += " getdate() ) ";
			oDSResult = DataLayerObject.Insert(strSQL1);
			bool SuccessInd1 = Convert.ToBoolean(oDSResult.Tables[0].Rows[0][0]);
			if (!SuccessInd1)
			{
                Response.Write(Convert.ToString(ViewState["RES_LBL_AUDITFAILED"]));
				return;
			}
            txtResult.Text = Convert.ToString(ViewState["RES_LBL_TESTEDSQLSAVEDSUCCESSFULLY"]);
			if(hldQuery.Length == 0)
			{
                txtResult.Text = Convert.ToString(ViewState["RES_LBL_PLZSELETATLEASTONEQUERY"]);
			}
		}

        private void ConvertURLToPDF(string strFilePath, string urlToConvert)
        {
            EvoPdf.HtmlToPdf.PdfDocument.Document objDocument = new EvoPdf.HtmlToPdf.PdfDocument.Document();
            objDocument.LicenseKey = "Jg0UBhUVBhURFwYUCBYGFRcIFxQIHx8fHw==";
            objDocument.CompressionLevel = PdfCompressionLevel.Normal;
            objDocument.Margins = new Margins(10, 10, 0, 0);
            objDocument.ViewerPreferences.HideToolbar = false;
            objDocument.JpegCompressionEnabled = true;
            PdfPage page = objDocument.Pages.AddNewPage(PageSize.A4, new Margins(10, 10, 0, 0), PdfPageOrientation.Portrait);
            PdfFont font = objDocument.Fonts.Add(new System.Drawing.Font(new System.Drawing.FontFamily("Times New Roman"), 10, System.Drawing.GraphicsUnit.Point));
            AddElementResult addResult;
            HtmlToPdfElement htmlToPdfElement;
            htmlToPdfElement = new HtmlToPdfElement(0, 0, 0, 0, urlToConvert);
            htmlToPdfElement.FitWidth = true;
            htmlToPdfElement.EmbedFonts = true;
            htmlToPdfElement.LiveUrlsEnabled = true;
            htmlToPdfElement.JavaScriptEnabled = true;
            addResult = page.AddElement(htmlToPdfElement);
            objDocument.Save(strFilePath);
            objDocument.Close();

        }

        public void toexcel(DataTable dt, string Filename)
        {
            MemoryStream ms = DataTableToExcelXlsx(dt, "Sheet1");
            ms.WriteTo(HttpContext.Current.Response.OutputStream);
            HttpContext.Current.Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment;filename=" + Filename);
            HttpContext.Current.Response.StatusCode = 200;
            HttpContext.Current.Response.End();
        }
        public bool IsReusable
        {
            get { return false; }
        }
        public static MemoryStream DataTableToExcelXlsx(DataTable table, string sheetName)
        {
            MemoryStream Result = new MemoryStream();
            ExcelPackage pack = new ExcelPackage();
            ExcelWorksheet ws = pack.Workbook.Worksheets.Add(sheetName);
            int col = 1;
            int row = 1;
            foreach (DataColumn column in table.Columns)
            {
                ws.Cells[row, col].Value = column.ColumnName.ToString();
                col++;
            }
            col = 1;
            row = 2;
            foreach (DataRow rw in table.Rows)
            {
                foreach (DataColumn cl in table.Columns)
                {
                    if (rw[cl.ColumnName] != DBNull.Value)
                        ws.Cells[row, col].Value = rw[cl.ColumnName].ToString();
                    col++;
                }
                row++;
                col = 1;
            }
            pack.SaveAs(Result);
            return Result;
        }
	}
}
 