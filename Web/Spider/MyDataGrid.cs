using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

/* Name			: Enhanced DataGrid Component
 * FileName		: MyDataGrid.cs
 * Description	: This extends the existing functionality and few new functionality in the 
 *				  Datagrid. 
 * History		: Created  by JOSEPH.A.MORAES on 21-JUL-2004
 */
namespace Acceliant.Spider 
{
	public class MyDataGrid : DataGrid, INamingContainer
	{
		
		protected LinkButton HypSizeLinkBtn;
		protected LinkButton HypFirstBtn;
		protected LinkButton HypPrevBtn;
		protected LinkButton HypNextBtn;
		protected LinkButton HypLastBtn;
		protected LinkButton HypPageBtn;
		protected LinkButton HypFilterBtn;
		protected TextBox txtSize;
		protected TextBox txtPage;
		protected TextBox txtFilter;
		protected Label oLabel;
		public Table oTable;
		
		private bool bFilter;
		private string sFilterColumn;
		private string sSortColumn;

		// Filter String Property
		public bool AllowFiltering
		{
			get
			{
				return bFilter;
			}
			set
			{
				bFilter = value;
			}
		}

		// Filter Column property equivalent to 
		// FilterTemplate of RedRiver Enhanced DataGrid
		public string FilterColumn
		{
			set
			{
				sFilterColumn = value;
			}
		}

		//Sort Column Property
		public string SortColumn
		{
			set
			{
				sSortColumn = value;
			}
		}

		private Table fnTable()
		{
			return oTable;
		}

		protected override void OnInit(EventArgs e)
		{
			try
			{
				HypSizeLinkBtn = new LinkButton();
				HypFirstBtn = new LinkButton();
				HypPrevBtn = new LinkButton();
				HypNextBtn = new LinkButton();
				HypLastBtn = new LinkButton();
				HypPageBtn = new LinkButton();
				HypFilterBtn = new LinkButton();
				txtPage = new TextBox();
				txtSize = new TextBox();
				txtFilter = new TextBox();
				oLabel = new Label();
				HypSizeLinkBtn.Command +=new CommandEventHandler(this.MyCommand);
				HypFirstBtn.Command +=new CommandEventHandler(this.MyCommand);
				HypPrevBtn.Command +=new CommandEventHandler(this.MyCommand);
				HypNextBtn.Command +=new CommandEventHandler(this.MyCommand);
				HypLastBtn.Command +=new CommandEventHandler(this.MyCommand);
				HypPageBtn.Command +=new CommandEventHandler(this.MyCommand);
				HypFilterBtn.Command +=new CommandEventHandler(this.MyCommand);
				base.OnInit(e);
				this.ShowFooter = true;
				this.AllowSorting = true;
				this.AllowPaging = true;
				this.PagerStyle.Visible = false;
				pageLoad();
			}
			catch(Exception ex)
			{
				Page.Response.Write(ex.Message);
			}
		}

		private void pageLoad()
		{

			// Building the complete set of new controls for Sizing, Pagination and Filtering
			try
			{
				oTable = NewTable();
				oTable.CssClass = "EnhancedDataGridPager";
				TableRow oRow = NewRow();
				oRow.Width = Unit.Percentage(100);

				// Add Size TextBox
				TableCell oSizeTextCell = NewCell();
				txtSize.Columns = 3;
				txtSize.ControlStyle.CopyFrom(this.PagerStyle);
				txtSize.BackColor = System.Drawing.Color.White;
				txtSize.ID = "txtSize";
				oSizeTextCell.Controls.Add(txtSize);
				oRow.Controls.Add(oSizeTextCell);

				// Add Size Link Button
				TableCell oSizeLinkCell = NewCell();
				HypSizeLinkBtn.Text= "Size";
				HypSizeLinkBtn.CssClass = "EnhancedDataGridPager";
				HypSizeLinkBtn.CommandName = "Size";
				oSizeLinkCell.Controls.Add(HypSizeLinkBtn);
				oRow.Controls.Add(oSizeLinkCell);

				//Add Space In Between
				oRow.Controls.Add(CellSpace());	

				// Add First Navigation Link Button
				TableCell oNaviFirstCell = NewCell();
				HypFirstBtn.Text = "First";
				HypFirstBtn.CssClass = "EnhancedDataGridPager";
				HypFirstBtn.CommandName = "First";
				oNaviFirstCell.Controls.Add(HypFirstBtn);
				oRow.Controls.Add(oNaviFirstCell);

				// Add Previous Navigation Link Button
				TableCell oNaviPrevCell = NewCell();
				HypPrevBtn.Text = "Previous";
				HypPrevBtn.CssClass = "EnhancedDataGridPager";
				HypPrevBtn.CommandName = "Prev";
				oNaviPrevCell.Controls.Add(HypPrevBtn);
				oRow.Controls.Add(oNaviPrevCell);

				oRow.Controls.Add(CellSpace());	

				// Add Page Link Button
				TableCell oNaviPageCell = NewCell();
				HypPageBtn.Text = "Page";
				HypPageBtn.CssClass = "EnhancedDataGridPager";
				HypPageBtn.CommandName = "MyPage";
				oNaviPageCell.Controls.Add(HypPageBtn);
				oRow.Controls.Add(oNaviPageCell);

				TableCell oPageCell = NewCell();

				// Add Page Textbox
				txtPage.Columns = 3;
				txtPage.ControlStyle.CopyFrom(this.PagerStyle);
				txtPage.BackColor = System.Drawing.Color.White;
				txtPage.ID = "txtPage";
				oPageCell.Controls.Add(txtPage);
				oRow.Controls.Add(oPageCell);

			
				TableCell oNaviPgCntCell = NewCell();
				oNaviPgCntCell.Controls.Add(oLabel);
				oRow.Controls.Add(oNaviPgCntCell);

				oRow.Controls.Add(CellSpace());	
				
				// Add Next Navigation Link Button
				TableCell oNaviNextCell = NewCell();
				HypNextBtn.Text = "Next";
				HypNextBtn.CssClass = "EnhancedDataGridPager";
				HypNextBtn.CommandName = "Next";
				oNaviNextCell.Controls.Add(HypNextBtn);
				oRow.Controls.Add(oNaviNextCell);

				// Add Last Navigation Link Button
				TableCell oNaviLastCell = NewCell();
				HypLastBtn.Text = "Last";
				HypLastBtn.CssClass = "EnhancedDataGridPager";
				HypLastBtn.CommandName = "Last";
				oNaviLastCell.Controls.Add(HypLastBtn);
				oRow.Controls.Add(oNaviLastCell);

				oRow.Controls.Add(CellSpace());	

				if (sFilterColumn != null)
				{
					// Add Filter Link Button
					TableCell oFilterCell = NewCell();
					HypFilterBtn.Text = "Filter";
					HypFilterBtn.CssClass = "EnhancedDataGridPager";
					HypFilterBtn.CommandName = "Filter";
					oFilterCell.Controls.Add(HypFilterBtn);
					oRow.Controls.Add(oFilterCell);
				
					// Add Filter Textbox 
					txtFilter.ControlStyle.CopyFrom(this.PagerStyle);
					txtFilter.BackColor = System.Drawing.Color.White;
					txtFilter.ID = "txtFilter";
					oFilterCell.Controls.Add(txtFilter);
					oRow.Controls.Add(oFilterCell);

				}
				oTable.Rows.Add(oRow);
			}
			catch(Exception ex)
			{
				Page.Response.Write(ex.Message);
			}	
		}

		private Table NewTable()
		{
			return new Table();
		}
		private TableRow NewRow()
		{
			return new TableRow();
		}
		private TableCell NewCell()
		{
			return new TableCell();
		}
	
		protected override void OnItemDataBound(DataGridItemEventArgs e)
		{
			try
			{
				base.OnItemDataBound (e);
				// If the DataSource No. of Rows are greater than the PageSize, 
				// Only then Pagination Links are shown.
				if (e.Item.ItemType == ListItemType.Footer)
				{
					if (txtSize.Text.Trim() != "")
					{
							int iSize = Convert.ToInt32(txtSize.Text.ToString());
							if (((DataTable)this.DataSource).Rows.Count > iSize)
							{
								showNaviButtons(true);
							}
					}
					else
					{
						if (((DataTable)this.DataSource).Rows.Count > 10)
						{
							showNaviButtons(true);
						}	
					}
				}
			}
			catch(Exception ex)
			{
				Page.Response.Write(ex.Message);
			}
		}
		
		public override object DataSource
		{
			get
			{
				return base.DataSource;
			}
			set
			{
				base.DataSource = value;
				// The Datasource is been stored in the ViewState
				ViewState["DS"] = (object)value;
			}
		}

		public override void DataBind()
		{
			BindVisibility();
		}
		
		protected override void OnItemCreated(DataGridItemEventArgs e)
		{
			try
			{
				base.OnItemCreated (e);
				// Styles are appended to the Header Link Button Controls
				if (e.Item.ItemType == ListItemType.Header)
				{
					foreach (TableCell oHeaderCell in e.Item.Cells)
					{
						oHeaderCell.CssClass =  "EnhancedDataGridHeader";
					
						foreach(Control oControl in oHeaderCell.Controls )
						{
							if(oControl.GetType().ToString() == "System.Web.UI.WebControls.DataGridLinkButton")
							{
								((System.Web.UI.WebControls.LinkButton)oControl).CssClass = "EnhancedDataGridHeader";
							}
						}
					}
				}

				// The Table Controls with all Pagingation, PageSize and Filter Controls are added here
				if (e.Item.ItemType == ListItemType.Footer)
				{
					e.Item.Visible = true;
					e.Item.Controls.Clear(); 
					TableCell oCell = new TableCell();
					oCell.ColumnSpan = this.Columns.Count;
					this.fnTable().Rows[0].Cells[0].ColumnSpan = this.Columns.Count;
					oCell.Controls.Add(this.fnTable());
					//oCell.ColumnSpan = 3;
					e.Item.Controls.Add(oCell);
					showNaviButtons(false);
				}
			}
			catch(Exception ex)
			{
				Page.Response.Write(ex.Message);
			}
		}


		// All the Link Button Events are been Handled here
		protected void MyCommand(object sender, CommandEventArgs e)
		{
			object objDS = new object();
			objDS = ViewState["DS"];
			try
			{
				if (e.CommandName == "Size")
				{
					int iPageSize;
					if (txtSize.Text != "") 
					{
						iPageSize = Convert.ToInt32(txtSize.Text.ToString());
						if (iPageSize > 100)
						{
							this.CurrentPageIndex = 0;
							this.PageSize = iPageSize;
						}
						else
						{
							this.CurrentPageIndex = 0;
							this.PageSize = iPageSize;
						}
					}
				}
 
				
				if (e.CommandName == "First")
				{
					this.CurrentPageIndex = 0;
				}
				if (e.CommandName == "Prev")
				{
					this.CurrentPageIndex = Math.Max(0, this.CurrentPageIndex - 1);	
				}
				if (e.CommandName == "Next")
				{
					this.CurrentPageIndex = Math.Min(this.PageCount - 1, this.CurrentPageIndex + 1);
				}
				if (e.CommandName == "Last")
				{
					this.CurrentPageIndex = this.PageCount - 1;
				}
				if (e.CommandName == "MyPage")
				{
					int iPageRequired;
					iPageRequired = Convert.ToInt32(txtPage.Text.ToString());
					if ((iPageRequired  <= this.PageCount) && (iPageRequired > 0))
					{
						this.CurrentPageIndex = iPageRequired  - 1;
					}				
				}
				if (e.CommandName == "Filter")
				{
					this.CurrentPageIndex = 0;
					DataView oView = new DataView();
					ViewState["RowFilter"] = sFilterColumn + " LIKE "  + "'%" + txtFilter.Text + "%'";
				}
				BindVisibility();
			}
			catch(Exception ex)
			{
				Page.Response.Write(ex.Message);
			}
		}

		// This function adds Space in between Cells
		private TableCell CellSpace()
		{
			TableCell oCellSpace = new TableCell();
			Literal oLit = new Literal();
			oLit.Text = @"&nbsp;&nbsp;";
			oCellSpace.Controls.Add(oLit);
			return oCellSpace;
		}

		// This hides/ shows the Pagination Link Buttons
		private void showNaviButtons(bool bshow)
		{
			HypFirstBtn.Visible = bshow;	
			HypPrevBtn.Visible = bshow;
			HypNextBtn.Visible = bshow;
			HypLastBtn.Visible = bshow;
		}

		// This enables/ disables the Pagination Link Buttons
		private void EnableNaviButtons(bool bFirst, bool bPrev, bool bNext, bool bLast)
		{
			HypFirstBtn.Enabled = bFirst;	
			HypPrevBtn.Enabled= bPrev;
			HypNextBtn.Enabled = bNext;
			HypLastBtn.Enabled = bLast;
		}

		// This Binds the Datasouce to the DataGrid and also has logic to control
		// the Visiblity of the Pagination Link Buttons
		private void BindVisibility()
		{
			try
			{
				if (ViewState["DS"] != null)
				{
					if (ViewState["RowFilter"] != null)
					{
						if (ViewState["DS"].GetType().ToString()  == "System.Data.DataSet")
						{
							((DataSet)ViewState["DS"]).Tables[0].DefaultView.RowFilter = ViewState["RowFilter"].ToString();
						}
						else if(ViewState["DS"].GetType().ToString()  ==  "System.Data.DataTable")
						{
							((DataTable)ViewState["DS"]).DefaultView.RowFilter = ViewState["RowFilter"].ToString();
						}
					}
					if (ViewState["SortExpression"] != null)
					{
						if (ViewState["DS"].GetType().ToString()  == "System.Data.DataSet")
						{
							((DataSet)ViewState["DS"]).Tables[0].DefaultView.Sort = ViewState["SortExpression"].ToString();
						}
						else if(ViewState["DS"].GetType().ToString()  ==  "System.Data.DataTable")
						{
							((DataTable)ViewState["DS"]).DefaultView.Sort = ViewState["SortExpression"].ToString();
						}

					}
				
					base.DataSource = ViewState["DS"];
					base.DataBind();
					int iCurrentPage  = this.CurrentPageIndex + 1;
					txtPage.Text = Convert.ToString(iCurrentPage);
					oLabel.Text = " of " + Convert.ToString(this.PageCount);
					if ((this.CurrentPageIndex == 0) && (this.PageCount > 1))
					{
						EnableNaviButtons(false,false,true,true);
					}
					else if (this.CurrentPageIndex == (this.PageCount - 1))
					{
						if (this.CurrentPageIndex != 0)
							EnableNaviButtons(true,true,false,false);
						else
							EnableNaviButtons(false,false,false,false);
					}
					else
					{
						EnableNaviButtons(true,true,true,true);
					}
				}
			}
			catch(Exception ex)
			{
				Page.Response.Write(ex.Message);
			}
		}

		// The Sort Event Method is been overrode to enhance the Sort functionality

		protected override void OnSortCommand(DataGridSortCommandEventArgs e)
		{
			base.OnSortCommand (e);
			if (e.SortExpression != "")
			{
				try
				{
					if (ViewState["SortExpression"]  != null)
					{
						if (ViewState["SortExpression"].ToString()  == e.SortExpression)
						{
							ViewState["SortExpression"]  = e.SortExpression + " DESC"; 
						}
						else
						{
							ViewState["SortExpression"]  = e.SortExpression;
						}
					}
					else
					{
						ViewState["SortExpression"]  = e.SortExpression;
					}
					BindVisibility();
				}
				catch(Exception ex)
				{
					Page.Response.Write(ex.Message);
				}
			}
		}
		

	}
}
