/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant
File Name : ViewFile.aspx.cs
Type : User Interface
Description : This class is used to view the file
Author : R.SaravanaPerumal
Copyright : Trianz
Current Version : 1.0
Created on : 05-Nov-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         05-Nov-2012     Trianz          Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
using System.IO;

namespace Acceliant
{
    public partial class ViewFile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string strTrialName = string.Empty;
            string strLanguage = string.Empty;
            string strResourceDesc = string.Empty;
            string strResourceValue = string.Empty;

            try
            {
                string strPath = string.Empty;
                string strFromPage = string.Empty;
                strLanguage = Session["Language"].ToString();
                strTrialName = Session["TrialName"].ToString();

                strPath = Request.QueryString["FilePath"];
                strFromPage = Request.QueryString["FromPage"];
                CoreLibrary.CTAdmin objCTAdmin = new CoreLibrary.CTAdmin();
                if (strPath.Trim() != string.Empty)
                {
                    if (strFromPage == "Reports")
                    {
                        Response.ContentType = "Application/pdf";
                        Response.WriteFile(strPath);
                        Response.End();
                    }
                    else if (strFromPage == "CRF")
                    {
                        if (Request.QueryString["FROMPAGE"] != null)
                        {
                            strPath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir") + strTrialName +
                                            "\\DeployedForms\\HelpFiles\\" + strPath;                            
                            Response.Clear();
                            FileInfo filename = new FileInfo(strPath);
                            if(filename.Extension.ToUpper()==".PDF")
                                Response.ContentType = "application/pdf";
                            Response.WriteFile(strPath);
                            Response.End();
                        }
                    }
                    else
                    {
                        Response.ContentType = "image/png";
                        Response.WriteFile(strPath);

                    }
                }
                else
                {
                    if (strFromPage == "CRF")
                    {
                        GlobalizationManager objGlobalization = new GlobalizationManager();
                        strResourceValue = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_HELPFILENOTASSOCIATED", ref strResourceDesc);
                        Response.Write(strResourceValue);
                    }
                }
            }
            catch (Exception exPageLoad)
            {
                //Response.Write(exPageLoad.Message);
                //Response.End();
               // AccLogHandler.LogPageException(strTrialName, exPageLoad);
            }
        }
    }
}