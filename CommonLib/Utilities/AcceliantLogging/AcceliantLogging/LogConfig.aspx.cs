using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Win32;
using System.Data;
using Acceliant.ExceptionHandler;

namespace Acceliant.Logging
{
    public partial class LogConfig : System.Web.UI.Page
    {

        private const string strRegPath = "SOFTWARE\\CLINICAL_TRIALS\\Logging\\";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Response.Buffer = true;
                LoadApplications();
                GetLogFilesPath();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void LoadApplications()
        {
            DataTable dtApplications = new DataTable();
            string strAppname = string.Empty;
            try
            {
                //Getting logging information from registry
                RegistryKey objRegKey = Registry.LocalMachine;
                objRegKey = objRegKey.OpenSubKey(strRegPath, true);
                if (objRegKey == null)
                {
                    objRegKey = objRegKey.OpenSubKey("SOFTWARE\\", true);
                    objRegKey = objRegKey.CreateSubKey("CLINICAL_TRIALS\\Logging\\");
                }
                string[] strSubKeyNames = objRegKey.GetSubKeyNames();

                dtApplications.Columns.Add("ApplicationName");
                //Binding checkboxlist with the application names
                foreach (string strTempKeyName in strSubKeyNames )
                {
                    DataRow dr = dtApplications.NewRow();
                    dr[0] = strTempKeyName;
                    dtApplications.Rows.Add(dr);
                }
                gvAppList.DataSource = dtApplications;
                gvAppList.DataBind();

                for (int appIter = 0; appIter < gvAppList.Rows.Count; appIter++)
                {
                    RegistryKey objTempRegKey = Registry.LocalMachine;
                    strAppname = gvAppList.Rows[appIter].Cells[0].Text.Trim();
                    objTempRegKey = objTempRegKey.OpenSubKey(strRegPath + "\\" + strAppname, true);

                    CheckBox cbTemp = (CheckBox)gvAppList.Rows[appIter].Cells[1].FindControl("cbEnable");
                    cbTemp.Checked = Convert.ToBoolean(objTempRegKey.GetValue("ENABLELOGGING"));

                    cbTemp = (CheckBox)gvAppList.Rows[appIter].Cells[2].FindControl("cbExp");
                    cbTemp.Checked = Convert.ToBoolean(objTempRegKey.GetValue("LOGEXCEPTIONS"));

                    cbTemp = (CheckBox)gvAppList.Rows[appIter].Cells[3].FindControl("cbSQL");
                    cbTemp.Checked = Convert.ToBoolean(objTempRegKey.GetValue("LOGSQL"));

                    cbTemp = (CheckBox)gvAppList.Rows[appIter].Cells[4].FindControl("cbCustom");
                    cbTemp.Checked = Convert.ToBoolean(objTempRegKey.GetValue("LOGCUSTOM"));

                    cbTemp = (CheckBox)gvAppList.Rows[appIter].Cells[5].FindControl("cbTimestamp");
                    cbTemp.Checked = Convert.ToBoolean(objTempRegKey.GetValue("LOGTIMESTAMP"));

                    cbTemp = (CheckBox)gvAppList.Rows[appIter].Cells[6].FindControl("cbLinenumbers");
                    cbTemp.Checked = Convert.ToBoolean(objTempRegKey.GetValue("LOGLINENUMBERS"));

                    cbTemp = (CheckBox)gvAppList.Rows[appIter].Cells[7].FindControl("cbFileNames");
                    cbTemp.Checked = Convert.ToBoolean(objTempRegKey.GetValue("LOGFILENAMES"));

                    cbTemp = (CheckBox)gvAppList.Rows[appIter].Cells[8].FindControl("cbClassnames");
                    cbTemp.Checked = Convert.ToBoolean(objTempRegKey.GetValue("LOGCLASSNAMES"));
                }
            }
            catch (Exception objEx)
            {
                string str = AccExceptionHandler.HandleException(objEx);
                Response.Write(str);
            }
        }

        private void GetLogFilesPath()
        {
            try
            {
                RegistryKey objRegKey = Registry.LocalMachine;
                objRegKey = objRegKey.OpenSubKey(strRegPath, true);
                txtLogFilePath.Text = objRegKey.GetValue("LogFilesDirectory").ToString();
            }
            catch (Exception objEx)
            {
                string str = AccExceptionHandler.HandleException(objEx);
                Response.Write(str);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                RegistryKey objRegKey = Registry.LocalMachine;
                objRegKey = objRegKey.OpenSubKey(strRegPath, true);
                int appseq = objRegKey.GetSubKeyNames().Length + 1;

                objRegKey = objRegKey.CreateSubKey("Portal");
                objRegKey.SetValue("dllname", "test");
                objRegKey.SetValue("AppSeq", appseq);
                LoadApplications();
            }
            catch (Exception objEx)
            {
                string str = AccExceptionHandler.HandleException(objEx);
                Response.Write(str);
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string strAppname = string.Empty;
            try
            {
                for (int appIter = 0; appIter < gvAppList.Rows.Count; appIter++)
                {
                    RegistryKey objRegKey = Registry.LocalMachine;
                    strAppname = gvAppList.Rows[appIter].Cells[0].Text.Trim();
                    objRegKey = objRegKey.OpenSubKey(strRegPath + "\\"+strAppname, true);

                    CheckBox cbTemp = (CheckBox)gvAppList.Rows[appIter].Cells[1].FindControl("cbEnable");
                    objRegKey.SetValue("ENABLELOGGING",cbTemp.Checked);

                    cbTemp = (CheckBox)gvAppList.Rows[appIter].Cells[2].FindControl("cbExp");
                    objRegKey.SetValue("LOGEXCEPTIONS", cbTemp.Checked);

                    cbTemp = (CheckBox)gvAppList.Rows[appIter].Cells[3].FindControl("cbSQL");
                    objRegKey.SetValue("LOGSQL", cbTemp.Checked);

                    cbTemp = (CheckBox)gvAppList.Rows[appIter].Cells[4].FindControl("cbCustom");
                    objRegKey.SetValue("LOGCUSTOM", cbTemp.Checked);

                    cbTemp = (CheckBox)gvAppList.Rows[appIter].Cells[5].FindControl("cbTimestamp");
                    objRegKey.SetValue("LOGTIMESTAMP", cbTemp.Checked);

                    cbTemp = (CheckBox)gvAppList.Rows[appIter].Cells[6].FindControl("cbLinenumbers");
                    objRegKey.SetValue("LOGLINENUMBERS", cbTemp.Checked);

                    cbTemp = (CheckBox)gvAppList.Rows[appIter].Cells[7].FindControl("cbFileNames");
                    objRegKey.SetValue("LOGFILENAMES", cbTemp.Checked);

                    cbTemp = (CheckBox)gvAppList.Rows[appIter].Cells[8].FindControl("cbClassnames");
                    objRegKey.SetValue("LOGCLASSNAMES", cbTemp.Checked); 
                }
                Response.Write("<script>alert('Updated successfully.')</script>");
            }
            catch (Exception objEx)
            {
                string str = AccExceptionHandler.HandleException(objEx);
                Response.Write(str);
            }

        }
    }
}
 