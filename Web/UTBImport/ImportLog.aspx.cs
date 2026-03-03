using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;
using Acceliant.DataHandler;

namespace Acceliant.UTBImport
{
    public partial class ImportLog : System.Web.UI.Page
    {
        private string strTrialName = string.Empty;
        private string strLoginID = string.Empty;
        string strImportID = string.Empty;  
        string strFileName = string.Empty;
        string strCTID = string.Empty;
        string strCTVersion = string.Empty;
        string strMapName = string.Empty;
        string strCreatedBy = string.Empty;
        string strCreationDate = string.Empty;
        string strSubmittedBy = string.Empty;
        string strStatus = string.Empty;
        string strComments = string.Empty;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            #region Requested string strings got from UTB
                strTrialName = Request["TRIALNAME"];
                strImportID = Request["IMPORTID"];
                strFileName = Request["FILENAME"];
                strCTID = Request["CTID"];
                strCTVersion = Request["VERSION"];
                strMapName = Request["MAPNAME"];
                strCreatedBy = Request["CREATE"];
                strCreationDate = Request["DATE"];
                strSubmittedBy = Request["SUBMIT"];
                strStatus = Request["STATUS"];
                strComments = Request["COMM"];
                string strRet = InsertJobMaster();
                if (strRet.CompareTo("SUCCESS") == 0)
                {
                    Response.Write("InsertedZYX");
                }
                else
                {
                    Response.Write("FailureZYX");
                }
            #endregion
        }
        private string InsertJobMaster()
        {
            string lstrInsertQuery = string.Empty;
            string o_Error = string.Empty;
            try
            {
                strCreationDate = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
                DBHelper objDBHelper = new DBHelper(strTrialName, SchemaName.TRIAL);
                lstrInsertQuery = "INSERT INTO IMPORTJOBLOG ( IMPORTID, FILENAME, CTID, CTVERSION, MAPNAME, CREATEDBY, ";
                lstrInsertQuery = lstrInsertQuery + "CREATIONDATE, SUBMITTEDBY, STATUS, COMMENTS) ";
                lstrInsertQuery = lstrInsertQuery + "VALUES (";
                lstrInsertQuery = lstrInsertQuery + "'" + strImportID + "', ";
                lstrInsertQuery = lstrInsertQuery + "'" + strFileName + "', ";
                lstrInsertQuery = lstrInsertQuery + "'" + strCTID + "', ";
                lstrInsertQuery = lstrInsertQuery + "'" + strCTVersion + "', ";
                lstrInsertQuery = lstrInsertQuery + "'" + strMapName + "', ";
                lstrInsertQuery = lstrInsertQuery + "'" + strCreatedBy + "', ";
                if (Configuration.DefaultConnection.ToUpper() == "ORACLE")
                    lstrInsertQuery = lstrInsertQuery +"to_date('" + strCreationDate + "','mm-dd-yyyy HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == "SQLSERVER")
                    lstrInsertQuery = lstrInsertQuery +"convert(datetime,'" + strCreationDate + "')";
                lstrInsertQuery = lstrInsertQuery + ",'" + strSubmittedBy + "', ";
                lstrInsertQuery = lstrInsertQuery + "'" + strStatus + "', ";
                lstrInsertQuery = lstrInsertQuery + "'" + strComments + "' ";
                lstrInsertQuery = lstrInsertQuery + ")";
                objDBHelper.ExecuteNonQuery(lstrInsertQuery);
                return "SUCCESS";
            }
            catch (Exception excp)
            {
                o_Error = "Exception in InsertJobMaster - " + excp.ToString();
                AccLogHandler.LogException(strTrialName, excp);
                return o_Error;
            }
        }
    }
}