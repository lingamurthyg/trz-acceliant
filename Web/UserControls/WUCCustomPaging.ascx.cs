/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : UserControls
File Name : WUCCustomPaging.ascx.cs
Type : User Interface 
Description : This class is used to set the pagination for grid list
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 23-Aug-2012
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
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;

namespace Acceliant.AcceliantMaster.UserControls
{
    public partial class ctlCustomPaging : System.Web.UI.UserControl
    {
        public int intTotalRecords = 0;
        public int intStartPos = 0;
        public int intEndPos = 0;
        public int intRecPerPage = 0;
        public int intNumPages = 0;
        public int intPageIndex = 1;
        public int intPageControls = 0;
        public int intPageNumToDisplay = 0;
        public int intCurrentPage = 1;
        string strLanguage = string.Empty;
        private System.Delegate _delWithParam;

        public Delegate PageMethodWithParamRef
        {
            set { _delWithParam = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLanguage = Session["Language"].ToString();
                if (!IsPostBack)
                {
                    //&& HttpContext.Current.Request.Url.AbsolutePath.ToUpper().Contains("/CRF/SECTIONCRF.ASPX")
                    if (Session["CRFCURRENTPAGE"] != null )
                    {
                        if (!Int32.TryParse(Convert.ToString(Session["CRFCURRENTPAGE"]), out intCurrentPage))
                        {
                            Session.Remove("CRFCURRENTPAGE");
                            FillPagination();
                        }
                        else
                        {
                            Session.Remove("CRFCURRENTPAGE");
                            ViewState["intTotalRecords"] = intTotalRecords;
                            ViewState["intRecPerPage"] = intRecPerPage;
                            DisablePageControl();
                            SetPageIndex();
                            FillPagingControl();
                            FillCurrentPage();
                            //FillGrid();
                            //object[] obj = new object[1];
                            //obj[0] = intCurrentPage;
                            //_delWithParam.DynamicInvoke(obj);
                        }
                    }
                    else
                    {
                        FillPagination();
                    }
                    //FillGrid();
                }
                else
                {
                    intTotalRecords = Convert.ToInt32(ViewState["intTotalRecords"]);
                    intRecPerPage = Convert.ToInt32(ViewState["intRecPerPage"]);
                }
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogException(Convert.ToString(Session["TrialName"]), exPageLoad);
            }

        }
        public void FillPagination()
        {
            ViewState["intTotalRecords"] = intTotalRecords;
            ViewState["intRecPerPage"] = intRecPerPage;
            DisablePageControl();
            FillPageIndex();
            FillPagingControl();
            intCurrentPage = Convert.ToInt32(ddlPageSet.SelectedValue);
            ViewState["intCurrentPage"] = intCurrentPage;
            FillCurrentPage();
        }
        public void FillPageIndex()
        {
            try
            {
                intNumPages = Convert.ToInt32(Math.Ceiling((decimal)intTotalRecords / (decimal)intRecPerPage));
                if (intTotalRecords < intRecPerPage)
                    intNumPages = 1;
                intPageControls = 10;
                ddlPageSet.Items.Clear();
                for (intPageIndex = 1; intPageIndex <= intNumPages; intPageIndex += 10)
                {
                    ListItem liPageIndex = new ListItem(intPageIndex.ToString() + "-" + (intPageIndex + 9).ToString(), intPageIndex.ToString());
                    ddlPageSet.Items.Add(liPageIndex);
                }
            }
            catch (Exception exFillPageIndex)
            {
                AccLogHandler.LogException(Convert.ToString(Session["TrialName"]), exFillPageIndex);
            }
        }

        public void SetPageIndex()
        {
            try
            {
                intNumPages = Convert.ToInt32(Math.Ceiling((decimal)intTotalRecords / (decimal)intRecPerPage));
                if (intTotalRecords < intRecPerPage)
                    intNumPages = 1;
                intPageControls = 10;
                ddlPageSet.Items.Clear();
                for (intPageIndex = 1; intPageIndex <= intNumPages; intPageIndex += 10)
                {
                    ListItem liPageIndex = new ListItem(intPageIndex.ToString() + "-" + (intPageIndex + 9).ToString(), intPageIndex.ToString());
                    ddlPageSet.Items.Add(liPageIndex);
                }
                if (intCurrentPage % intRecPerPage == 0)
                {
                    ddlPageSet.SelectedIndex = (Convert.ToInt32(intCurrentPage / intRecPerPage)) - 1;
                }
                else
                {
                    ddlPageSet.SelectedIndex = Convert.ToInt32(intCurrentPage / intRecPerPage);
                }

            }
            catch (Exception)
            {
                //AccLogHandler.LogException(Convert.ToString(Session["TrialName"]), ex);
                throw;
            }
        }

        public void FillPagingControl()
        {
            try
            {
                DisablePageControl();
                intNumPages = Convert.ToInt32(Math.Ceiling((decimal)intTotalRecords / (decimal)intRecPerPage));
                if (intTotalRecords < intRecPerPage)
                    intNumPages = 1;
                intPageControls = 10;
                string strBtnName = string.Empty;
                intPageNumToDisplay = Convert.ToInt32(ddlPageSet.SelectedValue);
                if (intNumPages < (intPageNumToDisplay + 9))
                    intPageControls = intNumPages % 10;
                if (intPageControls > 1)
                {
                    lbtnNext.Visible = true;
                }
                for (int i = 1; i <= intPageControls; i++)
                {
                    strBtnName = "lbtn" + i.ToString();
                    LinkButton lbtn = (LinkButton)this.FindControl(strBtnName);
                    lbtn.Visible = true;
                    lbtn.Text = intPageNumToDisplay.ToString();
                    intPageNumToDisplay++;
                }
                ViewState["intPageNumToDisplay"] = intPageNumToDisplay - 1;
                //lbtnPrev.Visible = true;
                lbtnNext.Visible = true;
            }
            catch (Exception exFillPagingControl)
            {
                AccLogHandler.LogException(Convert.ToString(Session["TrialName"]), exFillPagingControl);
            }
        }

        public void DisablePageControl()
        {
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string strResourceDesc = string.Empty;
                lblPages.Visible = true;
                lblPages.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PAGESCOLON", ref strResourceDesc);


                string strBtnName = string.Empty;
                for (int i = 1; i <= 10; i++)
                {
                    strBtnName = "lbtn" + i.ToString();
                    LinkButton lbtn = (LinkButton)this.FindControl(strBtnName);
                    lbtn.Visible = false;
                    lbtn.Text = "";
                }
                lbtnPrev.Visible = false;
                lbtnPrev.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PREV", ref strResourceDesc);
                lblSep.Visible = false;
                lblSep.Text = "|";
                lbtnNext.Visible = false;
                lbtnNext.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_NEXT", ref strResourceDesc);
            }
            catch (Exception exDisablePageControl)
            {
                AccLogHandler.LogException(Convert.ToString(Session["TrialName"]), exDisablePageControl);
            }
        }

        protected void ddlPageSet_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                intCurrentPage = Convert.ToInt32(ddlPageSet.SelectedValue);
                FillPagingControl();
                FillCurrentPage();
                //FillGrid();
                object[] obj = new object[1];
                obj[0] = intCurrentPage;
                _delWithParam.DynamicInvoke(obj);

            }
            catch (Exception exddlPageSetSelectedIndexChanged)
            {
                AccLogHandler.LogException(Convert.ToString(Session["TrialName"]), exddlPageSetSelectedIndexChanged);
            }
        }

        public void FillCurrentPage()
        {
            try
            {

                intNumPages = Convert.ToInt32(Math.Ceiling((decimal)intTotalRecords / (decimal)intRecPerPage));
                intPageControls = 10;
                string strBtnName = string.Empty;
                intPageNumToDisplay = Convert.ToInt32(ddlPageSet.SelectedValue);
                if (intNumPages < (intPageNumToDisplay + 9))
                    intPageControls = intNumPages % 10;
                for (int i = 1; i <= intPageControls; i++)
                {
                    strBtnName = "lbtn" + i.ToString();
                    LinkButton lbtn = (LinkButton)this.FindControl(strBtnName);
                    if (lbtn.Text.Trim() == intCurrentPage.ToString())
                    {
                        lbtn.Text = "(" + intCurrentPage.ToString() + ")";
                        lbtn.Enabled = false;
                    }
                    else
                    {
                        lbtn.Text = intPageNumToDisplay.ToString();
                        lbtn.Enabled = true;
                    }
                    intPageNumToDisplay++;
                }

                ViewState["intCurrentPage"] = intCurrentPage;
                if (intCurrentPage > Convert.ToInt32(ddlPageSet.SelectedValue))
                {
                    lbtnPrev.Visible = true;
                    lblSep.Visible = true;
                }
                else
                {
                    lbtnPrev.Visible = false;
                    lblSep.Visible = false;
                }
                if (intCurrentPage == Convert.ToInt32(ViewState["intPageNumToDisplay"]))
                    lbtnNext.Visible = false;
                else
                    lbtnNext.Visible = true;
            }
            catch (Exception exFillCurrentPage)
            {
                AccLogHandler.LogException(Convert.ToString(Session["TrialName"]), exFillCurrentPage);
            }
        }

        protected void lbtn_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton lbtn = (LinkButton)sender;
                intCurrentPage = Convert.ToInt32(lbtn.Text);
                FillCurrentPage();
                //FillGrid();
                object[] obj = new object[1];
                obj[0] = intCurrentPage;
                _delWithParam.DynamicInvoke(obj);
            }
            catch (Exception exlbtnClick)
            {
                AccLogHandler.LogException(Convert.ToString(Session["TrialName"]), exlbtnClick);
            }
        }

        protected void lbtnPrev_Click(object sender, EventArgs e)
        {
            intCurrentPage = Convert.ToInt32(ViewState["intCurrentPage"]) - 1;
            FillCurrentPage();
            //FillGrid();
            object[] obj = new object[1];
            obj[0] = intCurrentPage;
            _delWithParam.DynamicInvoke(obj);
        }

        protected void lbtnNext_Click(object sender, EventArgs e)
        {
            intCurrentPage = Convert.ToInt32(ViewState["intCurrentPage"]) + 1;
            FillCurrentPage();
            //FillGrid();
            object[] obj = new object[1];
            obj[0] = intCurrentPage;
            _delWithParam.DynamicInvoke(obj);
        }

    }
}