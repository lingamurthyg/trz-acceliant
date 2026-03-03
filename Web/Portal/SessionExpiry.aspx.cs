/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Portal
File Name : SessionExpiry.aspx.cs
Type : User Interface
Description : This class is used to Session Expired 
Author : S.Jhansi
Copyright : Trianz
Current Version : 1.0
Created on : 24-Jun-2014
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         24-Jun-2014     Trianz          Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */

using Acceliant.GlobalizationHandler;
using System;
using System.Data;
using System.Web.UI;

namespace Acceliant.Portal
{
    public partial class SessionExpiry : System.Web.UI.Page
    {
        string strLanguage = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            Page.Theme = "Default";
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            string strResourceLabel = string.Empty;
            DataTable dtblResources = null;
            GlobalizationManager objGlobalization = null;
            try
            {
                dtblResources = new DataTable();
                objGlobalization = new GlobalizationManager();                         
                strLanguage = "English";

                string[] strarrResourceId = { "RES_LBL_CLINICALTRIALSOLUTIONPAGETITLE", "RES_MSG_SESSIONEXPIREDLOGIN", "RES_BTN_CLOSE" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                if (dtblResources.Rows.Count > 0)
                {
                    lblAcceliantClinicalTrial.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    lblMessage.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    cmdClose.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString(); 
                }
              
            }
            catch (Exception ex)
            {               
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblResources != null)
                {
                    dtblResources.Dispose();
                }
            }
        
        }

        protected void cmdClose_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }
    }
}