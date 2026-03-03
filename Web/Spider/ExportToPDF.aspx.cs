using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Acceliant.DataHandler;
namespace Acceliant.Spider
{
    public partial class ExportToPDF : System.Web.UI.Page
    {
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["TrialName"] != null)
                strTrialName = Request.QueryString["TrialName"].ToString();
            if (Request.QueryString["LoginID"] != null)
                strLoginID = Request.QueryString["LoginID"].ToString();

            string strSQL = "select Description FROM SPIDERAUDITTRAIL WHERE LOGINID = '"+strLoginID+"' ORDER BY TIMESTAMP DESC";
            DBHelper objDBHelper = new DBHelper(strTrialName);
            DataTable dtblData = new DataTable();
            string strSQLToExecute = objDBHelper.ExecuteScalar(strSQL).ToString();
            if (strSQLToExecute != string.Empty)
            {
                dtblData = objDBHelper.FillDataTable(strSQLToExecute);
                dbgList.DataSource = dtblData;
                dbgList.DataBind();
            }
        }
    }
}