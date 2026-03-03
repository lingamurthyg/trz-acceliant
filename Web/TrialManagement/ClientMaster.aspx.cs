/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Trial Creation
File Name : ClientMaster.aspx.cs
Type : Site Interface 
Description : This page is used to get Client Information
Author : venkatesan k
Copyright : Trianz
Current Version : 0.00
Created on :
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
using System.Text;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using System.Data;
using Acceliant.TrialManagement;
using System.IO;
using Acceliant.CoreLibrary;
namespace TrialManagement
{
    public partial class ClientMaster : System.Web.UI.Page
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        public string strLanguage = string.Empty;
        public string strMode = string.Empty;
        public string strAccDataPath = System.Configuration.ConfigurationManager.AppSettings["DataFolderPath"].Trim();
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Blue";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            strLanguage = Session["Language"].ToString();
            this.txtClientName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            this.txtClientCode.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            this.txtusername.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            this.txtpassword.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            this.txtconfpassword.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            if (!string.IsNullOrEmpty(Request.QueryString["ClientName"]))
            {
                ViewState["ClientName"] = Request.QueryString["ClientName"].ToString().Trim();
                strMode = Convert.ToString(ViewState["ClientName"]);
            }
            else
            {
                strMode = string.Empty;
            }
            if (!string.IsNullOrEmpty(Request.QueryString["PageSelected"]))           
                ViewState["FromPage"] = Request.QueryString["PageSelected"].ToString();
                          
            pnlClientLogo.Style["display"] = "none";
            imgPicture.Visible = false;
            if (!IsPostBack)
            {
                if (Convert.ToString(ViewState["FromPage"]) == "ClientList")
                {
                    //cmdCreate.Text = "Save";
                    GetClientInfo();
                }
                Localization();
            }
        }
        private void GetClientInfo()
        {
            DataTable dtblClient = null;
            Acceliant.CoreLibrary.TrialManagement objClientList = new Acceliant.CoreLibrary.TrialManagement(); 
            try
            {
                txtusername.ReadOnly = true;
                dtblClient = objClientList.GetClientInfo(Convert.ToString(ViewState["ClientName"]));
                txtClientName.Text = dtblClient.Rows[0]["CLIENTNAME"].ToString().Trim();
                ViewState["ClientName"] = dtblClient.Rows[0]["CLIENTNAME"].ToString().Trim();
                txtClientCode.Text = dtblClient.Rows[0]["CLIENTCODE"].ToString();
                ViewState["ClientCode"] = dtblClient.Rows[0]["CLIENTCODE"].ToString();
                txtContactPerson.Text = dtblClient.Rows[0]["CONTACTPERSON"].ToString();
                ViewState["ContactPerson"] = dtblClient.Rows[0]["CONTACTPERSON"].ToString();
                txtusername.Text = dtblClient.Rows[0]["LOGINID"].ToString();
                ViewState["LoginID"] = dtblClient.Rows[0]["LOGINID"].ToString();
                ViewState["ClientID"] = objClientList.GetClientID(ViewState["ClientCode"].ToString());
                if (dtblClient.Rows[0]["STATUS"].ToString() == "InActive")
                {
                    ddlStatus.Items.Remove("Active");
                    ddlStatus.Items.Remove("InActive");
                    ddlStatus.Items.Insert(0, new ListItem("InActive"));
                    ddlStatus.Items.Insert(1, new ListItem("Active"));

                }
                ViewState["Status"] = dtblClient.Rows[0]["STATUS"].ToString();
                if (dtblClient.Rows[0]["LOGONAME"].ToString() != "")
                {

                    //imgPicture.ImageUrl = "~/viewfile.aspx?FilePath=" + strAccDataPath + "/datafiles/DefaultTrial/" + "UserImages/" + dtblClient.Rows[0]["LOGONAME"].ToString();
                    imgPicture.ImageUrl = "../Images/venkat.jpg";
                    pnlClientLogo.Style["display"] = "block";
                    imgPicture.Visible = true;
                }
            }
            catch (Exception ExGetClientInfo)
            {
                AccLogHandler.LogException("", ExGetClientInfo);
            }
            finally
            {
            }

        }
        private void Localization()
        {
            DataTable dtblResources = new DataTable();
            GlobalizationManager objGlobalization = new GlobalizationManager();
            try
            {
                string[] strarrResourceId = new string[25];
                strarrResourceId[0] = "RES_LBL_CREATE";
                //strarrResourceId[0] = "RES_LBL_SAVE";
                strarrResourceId[1] = "RES_LBL_CANCEL";
                strarrResourceId[2] = "RES_MSG_PASSWORDCANNOTBEEMPTY";
                strarrResourceId[3] = "RES_MSG_PWDNOSPECIALCHARS";
                strarrResourceId[4] = "RES_MSG_PWDSHLDCONTAINATLEASTONENUM";
                strarrResourceId[5] = "RES_MSG_PWDCHARRANGE6TO50";
                strarrResourceId[6] = "RES_MSG_NEWPWDNOTCORRECTLYCONFIRMED";
                strarrResourceId[7] = "RES_MSG_ONLYJPEGGIFBMPALLOWED";
                strarrResourceId[8] = "RES_MSG_PICFILEPATHEXCEEDS256CHARS";
                strarrResourceId[9] = "RES_LBL_CLIENT";
                strarrResourceId[10] = "RES_LBL_CLIENTCODE";
                strarrResourceId[11] = "RES_LBL_CONTACTPERSON";
                strarrResourceId[12] ="RES_LBL_ESIGN_PASWD";
                strarrResourceId[13] ="RES_LBL_CONFIRMPASSWORD";
                strarrResourceId[14] ="RES_LBL_RPTSTATUS";
                strarrResourceId[16] = "RES_MSG_PLZENTERCLIENTCODE";
                strarrResourceId[17] = "RES_MSG_CLIENTNAMENOEMTPY";
                strarrResourceId[18] = "RES_MSG_ADMINIDNOEMTPY";
                strarrResourceId[19] = "RES_MSG_CLIENTDET";
                strarrResourceId[20] = "RES_MSG_ADMINID";
                strarrResourceId[21] = "RES_MSG_LOGO";
                strarrResourceId[22] = "RES_LBL_SAVE";
                strarrResourceId[23] = "RES_LBL_CRCLIENT";
                strarrResourceId[24] = "RES_LBL_UPCLIENT";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                cmdCreate.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                hinhclientnameErrmsg.Value = dtblResources.Rows[17]["RESOURCEVALUE"].ToString(); 
                hinhclientCode.Value = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                hinusername.Value = dtblResources.Rows[18]["RESOURCEVALUE"].ToString(); 
                hinpassword.Value = dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                hinconpassword.Value = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                hinhPhotoErrMsg.Value = dtblResources.Rows[7]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                if (Convert.ToString(ViewState["FromPage"]) != "ClientList")
                {
                    lblTitle.Text = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                }
                else
                {
                    lblTitle.Text = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                    cmdCreate.Text = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                }
                lblClientdetails.Text = dtblResources.Rows[19]["RESOURCEVALUE"].ToString(); 
                lblClientName.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                lblClientcode.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                lblContact.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lblusername.Text = dtblResources.Rows[20]["RESOURCEVALUE"].ToString(); 
                lblPassword.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                lblconpassword.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lblStatus.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                lbllogo.Text = dtblResources.Rows[21]["RESOURCEVALUE"].ToString(); 

            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException("", ExLocalization);
            }
            finally
            {
                objGlobalization = null;
                dtblResources.Dispose();
            }
        }
        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            string strError = string.Empty;
            string pstrmsg = string.Empty;
            string strFileName = string.Empty;
            string strclientname = string.Empty;
            string strclientCode = string.Empty;
            Acceliant.CoreLibrary.TrialManagement objClient = new Acceliant.CoreLibrary.TrialManagement(); 
            bool retVal = true;
            if (Convert.ToString(ViewState["FromPage"]) != "ClientList")
            {
                strFileName = FileExist();
                retVal = objClient.SaveClientMaster(txtClientName.Text, txtContactPerson.Text, txtusername.Text, txtpassword.Text, txtClientCode.Text, strFileName, ref pstrmsg);
                if (retVal == false)
                {
                    lblStatusMsg.Text = pstrmsg;
                }
                else if (retVal == true)
                {
                    UploadFileToDisk();
                    Response.Redirect("ClientList.aspx?PageSelected=TrialList&Module=ClientList");
                }
            }
            else
            {

                if (Convert.ToString(ViewState["ClientName"]) == txtClientName.Text.ToString())
                {
                     strclientname = "";
                }
                else
                {
                    strclientname = txtClientName.Text.ToString();
                }                   
                if(Convert.ToString(ViewState["ClientCode"]) == txtClientCode.Text.ToString())
                {
                    strclientCode = "";
                }
                else
                {
                    strclientCode = txtClientCode.Text.ToString();
                }
                if (Convert.ToString(ViewState["ContactPerson"]) == txtContactPerson.Text.ToString())
                    ViewState["ContactPerson"] = "";               
                if (fuPicture.FileName == "")
                {
                    strFileName = "";
                }
                else
                {
                    strFileName = FileExist();
                }
                if (Convert.ToString(ViewState["ClientName"]) != "" || (Convert.ToString(ViewState["ClientCode"]) != "") || (Convert.ToString(ViewState["ContactPerson"]) != "")  || (strFileName != "") ||(txtpassword.Text != "")|| (Convert.ToString(ViewState["Status"]) != ddlStatus.SelectedValue.ToString()))
                {
                    retVal = objClient.UpdateClientMaster(strclientname, txtContactPerson.Text.ToString(), txtusername.Text.ToString().Trim(), txtpassword.Text.ToString(), strclientCode, strFileName, ddlStatus.SelectedValue.ToString(), Convert.ToInt16(ViewState["ClientID"]), ref pstrmsg);
                    if (retVal == false)
                    {
                        lblStatusMsg.Text = pstrmsg;
                    }
                    else if (retVal == true)
                    {
                        UploadFileToDisk();
                        Response.Redirect("ClientList.aspx?PageSelected=TrialList&Module=ClientList");
                    }
                }
                else
                {
                    Response.Redirect("ClientList.aspx?PageSelected=TrialList&Module=ClientList");
                }

            }
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("ClientList.aspx?PageSelected=TrialList&Module=ClientList");
        }
        private string FileExist()
        {
            string strNewFileName = fuPicture.FileName;
            int count = 1;
            string fileNameOnly = Path.GetFileNameWithoutExtension(strAccDataPath + "/datafiles/DefaultTrial/" + "UserImages/" + fuPicture.FileName);
            string extension = Path.GetExtension(strAccDataPath + "/datafiles/DefaultTrial/" + "UserImages/" + fuPicture.FileName);
            string path = Path.GetDirectoryName(strAccDataPath + "/datafiles/DefaultTrial/" + "UserImages/" + fuPicture.FileName);
            string newFullPath = strAccDataPath + "/datafiles/DefaultTrial/" + "UserImages/" + fuPicture.FileName;
            while (File.Exists(newFullPath))
            {
                string tempFileName = string.Format("{0}({1})", fileNameOnly, count++);
                newFullPath = Path.Combine(path, tempFileName + extension);
                strNewFileName = tempFileName + extension;
            }
            return strNewFileName;
        }
        private bool UploadFileToDisk()
        {
            string strImage = string.Empty;
            string strUploadPath = string.Empty;
            try
            {
                if (fuPicture.PostedFile.ContentLength > 0)
                {
                    strImage = FileExist();
                    strUploadPath = strAccDataPath + "/datafiles/DefaultTrial/" + "UserImages/" + strImage;
                    fuPicture.SaveAs(strUploadPath);
                    return true;
                }
                return true;

            }
            catch (Exception exUploadFileToDisk)
            {
                AccLogHandler.LogException("CTADMIN", exUploadFileToDisk);
                return false;
            }
            finally
            {

            }

        }
    }
}