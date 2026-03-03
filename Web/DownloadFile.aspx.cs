/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant
File Name : DownloadFile.aspx.cs
Type : User Interface
Description : This class is used to download the file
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
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using System.Data;

namespace Acceliant
{
    public partial class DownloadFile : System.Web.UI.Page
    {
        string strLanguage = string.Empty;
        string strFileNotFound = string.Empty;
        string strTrialName = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLanguage = Session["Language"].ToString();
                strTrialName = Session["TrialName"].ToString();
                string strRequest = Request.QueryString["FilePath"];
                Localization();
                if (!string.IsNullOrEmpty(strRequest))
                {
                    string strPath = strRequest;
                    System.IO.FileInfo file = new System.IO.FileInfo(strPath);
                    if (file.Exists)
                    {
                        Response.Clear();
                        Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
                        Response.AddHeader("Content-Length", file.Length.ToString());
                        Response.ContentType = "application/octet-stream";
                        Response.WriteFile(file.FullName);
                        Response.End();
                    }
                    else
                    {
                        Response.Write(strFileNotFound);
                    }
                }
            }
            catch (System.Threading.ThreadAbortException)
            { }
            catch (Exception ex)
            {
                //Response.Write(ex.Message);
                //AccLogHandler.LogPageException(strTrialName, ex);
            }
        }

        #region Localization
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : Method is used to get the localized string for globalization
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblReourceList = null;
            try
            {
                objGlobalization = new GlobalizationManager();
                dtblReourceList = new DataTable();
                string[] arrstrResourceLabel = {"RES_MSG_FILENOTFOUND_ERROR"};
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);

                if (dtblReourceList.Rows.Count > 0)
                {
                    strFileNotFound = dtblReourceList.Rows[0][1].ToString();
                }
            }
            catch (Exception exReource)
            {
                AccLogHandler.LogPageException(strTrialName,exReource);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblReourceList != null)
                {
                    dtblReourceList.Dispose();
                }
            }
        }
        #endregion     
    }
}