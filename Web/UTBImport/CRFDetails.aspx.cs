/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : UTBImport
File Name : CRFDetails.aspx.cs
Type : Business Object 
Description : This class is used to get Initial Required Values from Acceliant and give to UTB for Processing Import.
Author : Balamurugan Velu
Copyright : Trianz
Current Version : 0.00
Created on : 10-Oct-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using Acceliant;
using Acceliant.LogHandler;

namespace Acceliant.UTBImport
{
    public partial class CRFDetails : System.Web.UI.Page
    {
        private string strLoginID = string.Empty;
        private string strTrialName = string.Empty;

        private ImportHelper objImp = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Request.QueryString["TRIALNAME"] != null)
                    strTrialName = Request.QueryString["TRIALNAME"].ToString();
                if (Request.QueryString["LOGINID"] != null)
                    strLoginID = Request.QueryString["LOGINID"].ToString();

                string strImportMapPath = string.Empty;
                objImp = new ImportHelper(strTrialName, strLoginID);
                objImp.GetImportMapPath(strTrialName, ref strImportMapPath);
                if (strImportMapPath != "")
                {
                    Response.Write(strImportMapPath + "ZYX");
                }
                else
                {
                    Response.Write("FAILED;ZYX");
                }
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogMessage(strTrialName, exPageLoad.Message.ToString());
                Response.Write(strTrialName + "-" + exPageLoad.Message.ToString() + ";" + "ZYX");
            }
        }
    }
}