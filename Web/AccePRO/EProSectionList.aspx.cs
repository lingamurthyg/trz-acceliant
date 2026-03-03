/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AccePRO
File Name : EProSectionList.aspx.cs
Type : User Interface 
Description : This class is used to assign epro sections
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 12-Feb-2013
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
using EProCommonLib;
namespace Acceliant.AccePRO
{
    public partial class EProSectionList : System.Web.UI.Page
    {
        EProCommon objePro = new EProCommon();
        string strErrorMsg = string.Empty;
        bool strBool, strBool1;
        DataTable dtSL = new DataTable();
        DataTable dtESL = new DataTable();
        string strLanguage = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            strLanguage =Session["Language"].ToString();
            Localization();
            if (!(Page.IsPostBack))
            {
                ViewState["TRIALNAME"] = Session["TrialName"].ToString();
                FillGrids();
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void Localization()
        {
            string lstrResourceDesc = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                this.Page.Title = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_TITSECTIONLIST", ref lstrResourceDesc);
                lblHeading.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SECTIONLIST", ref lstrResourceDesc);
                lblAvailableSections.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_AVAILABLESECTIONS", ref lstrResourceDesc);
                lblEproSections.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSECTIONS", ref lstrResourceDesc);
                cmdSubmit.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_BTN_SUBMIT", ref lstrResourceDesc);
                cmdReset.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RESET", ref lstrResourceDesc);
                ViewState["RES_LBL_RPTSECTIONNAMESMALL"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RPTSECTIONNAMESMALL", ref lstrResourceDesc);
                ViewState["RES_CBO_SUBCHANGEDATA_SELECT"] = objGlobalization.GetResourceLabel(strLanguage, "RES_CBO_SUBCHANGEDATA_SELECT", ref lstrResourceDesc);
                ViewState["RES_MSG_NOSECTIONAVAILABLE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_NOSECTIONAVAILABLE", ref lstrResourceDesc);
                ViewState["RES_MSG_SECTIONALREADYSUBMIITED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SECTIONALREADYSUBMIITED", ref lstrResourceDesc);
                ViewState["RES_MSG_SELECTATLEASTONESECTIONREMOVE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SELECTATLEASTONESECTIONREMOVE", ref lstrResourceDesc);
                ViewState["RES_MSG_SELECTATLEASTONESECTIONASSIGN"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SELECTATLEASTONESECTIONASSIGN", ref lstrResourceDesc);
                ViewState["RES_MSG_ERRUPDATINGEPROSECDET"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_ERRUPDATINGEPROSECDET", ref lstrResourceDesc);
                ViewState["RES_MSG_SUBMITTEDSUCCESSFULLY"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SUBMITTEDSUCCESSFULLY", ref lstrResourceDesc);
                ViewState["RES_MSG_NOCHANGESMADEDOT"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_NOCHANGESMADEDOT", ref lstrResourceDesc);
                ViewState["RES_MSG_ERRORSUBMITTING"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_ERRORSUBMITTING", ref lstrResourceDesc);
                lblMsgMandatory.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_EXCLUDEHIDDENSECTION", ref lstrResourceDesc);
            }
            catch(Exception ExLocalization)
            {
                AccLogHandler.LogException(Convert.ToString(ViewState["TRIALNAME"]), ExLocalization);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FillGrids
        Description : This Method is used to fill all sections grid and epro sections grid
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FillGrids()
        {
            try
            {
                strBool = objePro.GetNonHiddenSectionList(Convert.ToString(ViewState["TRIALNAME"]), ref dtSL, ref strErrorMsg);

                if (strBool)
                {
                    DataView dv = dtSL.DefaultView;
                    
                    dbgSectionList.DataSource = dv;
                    dbgSectionList.DataBind();
                    cmdAssign.Enabled = true;
                    if (dtSL.Rows.Count == 0) // Uncommented - Modified for CR#1435 by SPerumal
                    {
                        lblSecMessage.Visible = true;
                        lblSecMessage.Text = Convert.ToString(ViewState["RES_MSG_NOSECTIONAVAILABLE"]);
                        cmdAssign.Enabled = false;
                    }
                }


                strBool1 = objePro.GetEProSectionList(Convert.ToString(ViewState["TRIALNAME"]), ref dtESL, ref strErrorMsg);
                if (strBool1)
                {
                    DataView dv1 = dtESL.DefaultView;
                    ViewState["EPROSECTIONS"] = dtESL;
                    dbgEPROSection.DataSource = dv1;
                    dbgEPROSection.DataBind();
                    cmdRemove.Enabled = true;
                    if (dtESL.Rows.Count == 0)
                    {
                        lblEproMessage.Visible = true;
                        lblEproMessage.Text = Convert.ToString(ViewState["RES_MSG_NOSECTIONAVAILABLE"]);
                        cmdRemove.Enabled = false;
                    }
                }
            }
            catch (Exception ExFillGrids)
            {
                AccLogHandler.LogException(Convert.ToString(ViewState["TRIALNAME"]), ExFillGrids);
            }
        }
        protected void cmdAssign_Click(object sender, EventArgs e)
        {
            string strSectionId = string.Empty;
            bool blAssign = false;
            CheckBox chkSelect;
            DataRow drAcc;
            DataRow drEPro;
            dtSL.Columns.Add("SECTION_ID");
            dtSL.Columns.Add("SECTION_NAME");
            dtSL.Rows.Clear();
            dtESL.Columns.Add("SECTION_ID");
            dtESL.Columns.Add("SECTION_NAME");
            dtESL.Rows.Clear();
            try
            {
                for (int i = 0; i < dbgSectionList.Rows.Count; i++)
                {
                    chkSelect = (CheckBox)(dbgSectionList.Rows[i].FindControl("chkSelect"));
                    if (chkSelect.Checked)
                    {
                        blAssign = true;
                        drEPro = dtESL.NewRow();
                        strSectionId = ((HiddenField)dbgSectionList.Rows[i].Cells[1].FindControl("hdSectionId")).Value;
                        drEPro["SECTION_ID"] = strSectionId;
                        drEPro["SECTION_NAME"] = ((Label)dbgSectionList.Rows[i].Cells[0].FindControl("lblSectionName")).Text.Trim();
                        dtESL.Rows.Add(drEPro);
                    }
                    else
                    {
                        drAcc = dtSL.NewRow();
                        strSectionId = ((HiddenField)dbgSectionList.Rows[i].Cells[1].FindControl("hdSectionId")).Value;
                        drAcc["SECTION_ID"] = strSectionId;
                        drAcc["SECTION_NAME"] = ((Label)dbgSectionList.Rows[i].Cells[0].FindControl("lblSectionName")).Text.Trim();
                        dtSL.Rows.Add(drAcc);
                    }
                }
                for (int i = 0; i < dbgEPROSection.Rows.Count; i++)
                {
                    drEPro = dtESL.NewRow();
                    strSectionId = ((HiddenField)dbgEPROSection.Rows[i].Cells[1].FindControl("hdSectionId")).Value;
                    drEPro["SECTION_ID"] = strSectionId;
                    drEPro["SECTION_NAME"] = ((Label)dbgEPROSection.Rows[i].Cells[0].FindControl("lblSectionName")).Text.Trim();
                    dtESL.Rows.Add(drEPro);
                }
                dtESL.AcceptChanges();
                dtSL.AcceptChanges();
                dbgEPROSection.DataSource = dtESL;
                dbgEPROSection.DataBind();
                dbgSectionList.DataSource = dtSL;
                dbgSectionList.DataBind();
                lblSecMessage.Text = "";
                lblEproMessage.Text = "";
                if (dtSL.Rows.Count <= 0)
                {
                    cmdAssign.Enabled = false;
                    lblSecMessage.Visible = true;
                    lblSecMessage.Text = Convert.ToString(ViewState["RES_MSG_NOSECTIONAVAILABLE"]);
                }
                else
                {
                    cmdAssign.Enabled = true;
                    lblSecMessage.Visible = false;
                }
                if (dtESL.Rows.Count <= 0)
                {
                    cmdRemove.Enabled = false;
                    lblEproMessage.Visible = true;
                    lblEproMessage.Text = Convert.ToString(ViewState["RES_MSG_NOSECTIONAVAILABLE"]);
                }
                else
                {
                    cmdRemove.Enabled = true;
                    lblEproMessage.Visible = false;
                }
                if (!blAssign)
                    MessageBox.Show(Convert.ToString(ViewState["RES_MSG_SELECTATLEASTONESECTIONASSIGN"]));
            }
            catch (Exception ExcmdAssign)
            {
                AccLogHandler.LogException(Convert.ToString(ViewState["TRIALNAME"]), ExcmdAssign);
            }
        }

        protected void cmdRemove_Click(object sender, EventArgs e)
        {
            bool blAssign = false;
            string strSectionId = string.Empty;
            CheckBox chkSelect;
            DataRow drAcc;
            DataRow drEPro;
            dtSL.Columns.Add("SECTION_ID");
            dtSL.Columns.Add("SECTION_NAME");
            dtSL.Rows.Clear();
            dtESL.Columns.Add("SECTION_ID");
            dtESL.Columns.Add("SECTION_NAME");
            dtESL.Rows.Clear();
            int intCheckFlag;
            string strSectionList;
            strSectionList = "";
            string lstrSubmittedSections = string.Empty;
            intCheckFlag = 0;
            DBHelper objDBHelper = new DBHelper(Convert.ToString(ViewState["TRIALNAME"]));
            // Added to check if the section is submitted atleast once
            try
            {
                for (int i = 0; i < dbgEPROSection.Rows.Count; i++)
                {
                    chkSelect = (CheckBox)(dbgEPROSection.Rows[i].FindControl("chkSelect"));
                    if (chkSelect.Checked)
                    {
                        blAssign = true;
                        drAcc = dtSL.NewRow();
                        strSectionId = ((HiddenField)dbgEPROSection.Rows[i].Cells[1].FindControl("hdSectionId")).Value;
                        //objePro.UpdateEproSection(ViewState["TRIALNAME"].ToString(), 0, "3", ref strErrorMsg);
                        string strQuery = string.Empty;
                        string strConnection = string.Empty;
                        string strResult = string.Empty;
                        int intCount = 0;
                        try
                        {

                            strQuery = "SELECT COUNT(*) FROM CRFAUDITTRAILS WHERE SECTIONID = " + strSectionId + " AND UPPER(DEVICETYPE) LIKE ('EPRO%')";
                            intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                            if (intCount > 0)
                            {
                                intCheckFlag = 1;
                                strQuery = "";
                                strQuery = " SELECT SECTIONNAME FROM ALLSECTIONLIST WHERE SECTIONID = " + strSectionId;
                                strSectionList = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
                                lstrSubmittedSections = lstrSubmittedSections +  strSectionList + ",";
                            }
                            //objDBHelper = null;
                        }
                        catch (Exception ex)
                        {
                            objDBHelper = null;
                            LogManager.WriteErrorLog(ex);
                            strErrorMsg = ex.Message.ToString();
                        }
                    }
                }

                if (intCheckFlag == 1)
                {
                    lstrSubmittedSections = lstrSubmittedSections.Trim().TrimEnd(',');
                    MessageBox.Show(lstrSubmittedSections + Convert.ToString(ViewState["RES_MSG_SECTIONALREADYSUBMIITED"]));
                    return;
                }

                // Added to check if the section is submitted atleast once

                for (int i = 0; i < dbgEPROSection.Rows.Count; i++)
                {
                    chkSelect = (CheckBox)(dbgEPROSection.Rows[i].FindControl("chkSelect"));
                    if (chkSelect.Checked)
                    {
                        blAssign = true;
                        drAcc = dtSL.NewRow();
                        strSectionId = ((HiddenField)dbgEPROSection.Rows[i].Cells[1].FindControl("hdSectionId")).Value;
                        drAcc["SECTION_ID"] = strSectionId;
                        drAcc["SECTION_NAME"] = ((Label)dbgEPROSection.Rows[i].Cells[0].FindControl("lblSectionName")).Text.Trim();
                        dtSL.Rows.Add(drAcc);
                    }
                    else
                    {
                        drEPro = dtESL.NewRow();
                        strSectionId = ((HiddenField)dbgEPROSection.Rows[i].Cells[1].FindControl("hdSectionId")).Value;
                        drEPro["SECTION_ID"] = strSectionId;
                        drEPro["SECTION_NAME"] = ((Label)dbgEPROSection.Rows[i].Cells[0].FindControl("lblSectionName")).Text.Trim();
                        dtESL.Rows.Add(drEPro);
                    }
                }
                for (int i = 0; i < dbgSectionList.Rows.Count; i++)
                {
                    drAcc = dtSL.NewRow();
                    strSectionId = ((HiddenField)dbgSectionList.Rows[i].Cells[1].FindControl("hdSectionId")).Value;
                    drAcc["SECTION_ID"] = strSectionId;
                    drAcc["SECTION_NAME"] = ((Label)dbgSectionList.Rows[i].Cells[0].FindControl("lblSectionName")).Text.Trim();
                    dtSL.Rows.Add(drAcc);
                }
                dtESL.AcceptChanges();
                dtSL.AcceptChanges();
                dbgEPROSection.DataSource = dtESL;
                dbgEPROSection.DataBind();
                dbgSectionList.DataSource = dtSL;
                dbgSectionList.DataBind();
                lblSecMessage.Text = "";
                lblEproMessage.Text = "";
                if (dtSL.Rows.Count <= 0)
                {
                    cmdAssign.Enabled = false;
                    lblSecMessage.Visible = true;
                    lblSecMessage.Text = Convert.ToString(ViewState["RES_MSG_NOSECTIONAVAILABLE"]);
                }
                else
                {
                    cmdAssign.Enabled = true;
                    lblSecMessage.Visible = false;
                }
                if (dtESL.Rows.Count <= 0)
                {
                    cmdRemove.Enabled = false;
                    lblEproMessage.Visible = true;
                    lblEproMessage.Text = Convert.ToString(ViewState["RES_MSG_NOSECTIONAVAILABLE"]);
                }
                else
                {
                    cmdRemove.Enabled = true;
                    lblEproMessage.Visible = false;
                }
                if (!blAssign)
                    MessageBox.Show(Convert.ToString(ViewState["RES_MSG_SELECTATLEASTONESECTIONREMOVE"]));
            }
            catch(Exception ExcmdRemove)
            {
                AccLogHandler.LogException(Convert.ToString(ViewState["TRIALNAME"]), ExcmdRemove);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ValidateGrid
        Description : This Method is used to validate section assignment
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool ValidateGrid(string strFlag)
        {
            CheckBox chkSelect;
            string strCheck = "0";
            try
            {
                if (strFlag == "1")
                {
                    for (int i = 0; i < dbgEPROSection.Rows.Count; i++)
                    {
                        chkSelect = (CheckBox)(dbgEPROSection.Rows[i].FindControl("chkSelect"));
                        if (chkSelect.Checked)
                            strCheck = "1";
                        else
                            strCheck = "0";
                    }
                }
                else
                {
                    for (int i = 0; i < dbgSectionList.Rows.Count; i++)
                    {
                        chkSelect = (CheckBox)(dbgSectionList.Rows[i].FindControl("chkSelect"));
                        if (chkSelect.Checked)
                            strCheck = "1";
                        else
                            strCheck = "0";
                    }
                }
                if (strCheck == "1")
                    return true;
                else
                    return false;
            }
            catch (Exception ExValidateGrid)
            {
                AccLogHandler.LogMessage(Convert.ToString(ViewState["TRIALNAME"]), ExValidateGrid.ToString());
                return false;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : AssignSection
        Description : This Method is used to assign section to epro
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool AssignSection()
        {
            try
            {
                int intSectionID;
                string strErrorMsg = "";
                string strCount = "";
                CheckBox chkSelect;

                objePro.UpdateEproSection(ViewState["TRIALNAME"].ToString(), 0, "3", ref strErrorMsg);
                for (int i = 0; i < dbgEPROSection.Rows.Count; i++)
                {
                    chkSelect = (CheckBox)(dbgEPROSection.Rows[i].FindControl("chkSelect"));

                    intSectionID = Convert.ToInt32(((HiddenField)dbgEPROSection.Rows[i].Cells[1].FindControl("hdSectionId")).Value);
                    if (objePro.CheckAlreadyExist(ViewState["TRIALNAME"].ToString(), intSectionID, ref strCount, ref strErrorMsg))
                    {
                        if (Convert.ToInt32(strCount) >= 1)
                            objePro.UpdateEproSection(ViewState["TRIALNAME"].ToString(), intSectionID, "1", ref strErrorMsg);
                        else
                            objePro.UpdateEproSection(ViewState["TRIALNAME"].ToString(), intSectionID, "2", ref strErrorMsg);
                    }

                }

                return true;
            }
            catch (Exception ExAssignSection)
            {
                AccLogHandler.LogMessage(Convert.ToString(ViewState["TRIALNAME"]), ExAssignSection.ToString());
                return false;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : RemoveSection
        Description : This Method is used to remove section from epro
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool RemoveSection()
        {
            try
            {
                int intSectionID;
                CheckBox chkSelect;
                for (int i = 0; i < dbgEPROSection.Rows.Count; i++)
                {
                    chkSelect = (CheckBox)(dbgEPROSection.Rows[i].FindControl("chkSelect"));
                    intSectionID = Convert.ToInt32(dbgEPROSection.Rows[i].Cells[1].Text.Trim());

                    if (chkSelect.Checked)
                        objePro.UpdateEproSection(ViewState["TRIALNAME"].ToString(), intSectionID, "3", ref strErrorMsg);
                }
                return true;
            }
            catch (Exception EexRemoveSection)
            {
                AccLogHandler.LogMessage(Convert.ToString(ViewState["TRIALNAME"]), EexRemoveSection.ToString());
                lblMessage.Text = Convert.ToString(ViewState["RES_MSG_ERRUPDATINGEPROSECDET"]) + EexRemoveSection.Message;
                return false;
            }

        }

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            SubmitEProSections();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SubmitEProSections
        Description : This Method is used to confirm the section assignment to epro
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SubmitEProSections()
        {
            string strSectionId = string.Empty;
            DataRow drEPro;
            dtESL.Columns.Add("SECTION_ID");
            dtESL.Columns.Add("SECTION_NAME");
            dtESL.Rows.Clear();
            try
            {
                for (int i = 0; i < dbgEPROSection.Rows.Count; i++)
                {
                    drEPro = dtESL.NewRow();
                    strSectionId = ((HiddenField)dbgEPROSection.Rows[i].Cells[1].FindControl("hdSectionId")).Value;
                    drEPro["SECTION_ID"] = strSectionId;
                    drEPro["SECTION_NAME"] = dbgEPROSection.Rows[i].Cells[1].Text.Trim();
                    dtESL.Rows.Add(drEPro);
                }
                dtESL.AcceptChanges();
                lblSecMessage.Text = "";
                lblEproMessage.Text = "";
                bool bl = AssignSection();
                if (ViewState["EPROSECTIONS"] != null)
                {
                    DataTable dtTemp = (DataTable)ViewState["EPROSECTIONS"];
                    if (dtTemp.Rows.Count != dtESL.Rows.Count)
                        MessageBox.Show(Convert.ToString(ViewState["RES_MSG_SUBMITTEDSUCCESSFULLY"]));
                    else
                    {
                        bool flag = false;
                        for (int count = 0; count < dtTemp.Rows.Count; count++)
                        {
                            if (dtTemp.Rows[count][0].ToString() != dtESL.Rows[count][0].ToString())
                            {
                                flag = true;
                                break;
                            }
                        }

                        if (flag)
                        {
                            MessageBox.Show(Convert.ToString(ViewState["RES_MSG_SUBMITTEDSUCCESSFULLY"]));
                        }
                        else
                            MessageBox.Show(Convert.ToString(ViewState["RES_MSG_NOCHANGESMADEDOT"]));
                    }
                    ViewState["EPROSECTIONS"] = dtESL;
                    return;
                }

            }
            catch (Exception ExSubmitEProSections)
            {
                lblMessage.Text = Convert.ToString(ViewState["RES_MSG_ERRORSUBMITTING"]) + ExSubmitEProSections.Message;
                AccLogHandler.LogMessage(Convert.ToString(ViewState["TRIALNAME"]), ExSubmitEProSections.ToString());
            }
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            FillGrids();
        }

        protected void dbgSectionList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {

                Label lblSectionHeader = (Label)e.Row.Cells[0].FindControl("lblSectionHeader");
                Label lblSelect = (Label)e.Row.Cells[1].FindControl("lblSelect");
                lblSectionHeader.Text = Convert.ToString(ViewState["RES_LBL_RPTSECTIONNAMESMALL"]);
                lblSelect.Text = Convert.ToString(ViewState["RES_CBO_SUBCHANGEDATA_SELECT"]);
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblSectionName = (Label)e.Row.Cells[0].FindControl("lblSectionName");
                lblSectionName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTION_NAME"));
            }
        }
        protected void dbgEPROSection_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                Label lblSectionHeader = (Label)e.Row.Cells[0].FindControl("lblSectionHeader");
                Label lblSelect = (Label)e.Row.Cells[1].FindControl("lblSelect");
                lblSectionHeader.Text = Convert.ToString(ViewState["RES_LBL_RPTSECTIONNAMESMALL"]);
                lblSelect.Text = Convert.ToString(ViewState["RES_CBO_SUBCHANGEDATA_SELECT"]);
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblSectionName = (Label)e.Row.Cells[0].FindControl("lblSectionName");
                lblSectionName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTION_NAME"));
            }

        }
    }
}