/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : UTBImport
File Name : SubmitHelper.cs
Type : Helper Class 
Description : This class is used to Help the SubmitData functionalities.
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
using System.Data;
using System.IO;
using System.Text;
using Acceliant;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;
using Acceliant.DataHandler;
using Acceliant.EventHandler;
namespace Acceliant.CoreLibrary
{
    public class SubmitHelper
    {
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        string strConnection = string.Empty;
        const string strOracle = "ORACLE";
        const string strSqlServer = "SQLSERVER";
        DBHelper objDBHelper = null;
        DataTable dtblSubmitTable = null;
        public SubmitHelper(string pstrTrialName, string pstrLoginID)
        {
            strTrialName = pstrTrialName;
            strLoginID = pstrLoginID;
            objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
            dtblSubmitTable = new DataTable();
            strConnection = DataHandler.Configuration.DefaultConnection;
        }

        /*
        --------------------------------------------------------------------
        Function Name   : GetCRFSeqID
        Description     : This method used to Get the CRF Sequence ID
        Author : Balamurugan Velu
        Arguments : pstrTrialName
        Returns : string
        --------------------------------------------------------------------
        */
        public string GetCRFSeqID(string pstrTrialName)
        {
            try
            {
                string query = string.Empty;
                if(strConnection.Equals(strOracle))
                    query= "SELECT CRFOBJECTID_SEQ.NEXTVAL FROM DUAL";
                else if(strConnection.Equals(strSqlServer))
                    query = "SELECT NEXT VALUE FOR CRFOBJECTID_SEQ";

                string strCRFObjectID = objDBHelper.ExecuteScalar(query).ToString();
                return strCRFObjectID;
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException(strTrialName, excp);
                return string.Empty;
            }
        }

        /*
        --------------------------------------------------------------------
        Function Name   : CheckDataType
        Description     : This method used to check Data Type
        Author : Balamurugan Velu
        Arguments : pstrFieldName, plSectionCol,pstrFldDataType,pstrCodeListName,strError
        Returns : string
        --------------------------------------------------------------------
        */
        public bool CheckDataType(string pstrFieldName, long plSectionCol,ref string pstrFldDataType,ref string pstrCodeListName,ref string strError)
        {
            try
            {
                //select DATATYPE, CODELIST from ALLFIELDLIST where sectionid = '3' and fieldname = 'PAGESTATUS1'
                string strquery = "SELECT DATATYPE, CODELIST FROM ALLFIELDLIST WHERE SECTIONID = '" + plSectionCol.ToString() + "' AND FIELDNAME = '" + pstrFieldName + "'";
                dtblSubmitTable = objDBHelper.FillDataTable(strquery);
                if (dtblSubmitTable.Rows.Count <= 0)
                {
                    strError = "Error in CheckDataType";
                    return false;
                }
                pstrFldDataType = dtblSubmitTable.Rows[0]["DATATYPE"].ToString();
                pstrCodeListName = dtblSubmitTable.Rows[0]["CODELIST"].ToString();
            }
            catch (Exception excp)
            {
                strError = "Exception";
                AccLogHandler.LogException(strTrialName, excp);
                return false;
            }
            return true;
        }

        /*
        --------------------------------------------------------------------
        Function Name   : CheckDataType
        Description     : This method used to Get Field Length
        Author : Balamurugan Velu
        Arguments : pstrFieldName, plSectionCol, plFldLength, strError
        Returns : string
        --------------------------------------------------------------------
        */

        public bool GetFieldLength(string pstrFieldName, long plSectionCol, ref long plFldLength, ref string strError)
        {
            try
            {
                string strquery = "SELECT MAXLEN FROM ALLFIELDLIST WHERE SECTIONID = '" + plSectionCol.ToString() + "' AND FIELDNAME = '" + pstrFieldName + "'";
                dtblSubmitTable = objDBHelper.FillDataTable(strquery);
                if (dtblSubmitTable.Rows.Count <= 0)
                {
                    strError = "Error in GetFieldLength";
                    return false;
                }
                plFldLength = Convert.ToInt64(dtblSubmitTable.Rows[0]["MAXLEN"]);
            }
            catch (Exception excp)
            {
                strError = "Exception";
                AccLogHandler.LogException(strTrialName, excp);
                return false;
            }
            return true;
        }

        /*
        --------------------------------------------------------------------
        Function Name   : GetCodeName
        Description     : This method used to Get the Code Name
        Author : Balamurugan Velu
        Arguments : string pstrCodeListName, long plcodevalue, ref string pstrCodeName, ref string pstrError
        Returns : bool
        --------------------------------------------------------------------
        */
        public bool GetCodeName(string pstrCodeListName, long plcodevalue, ref string pstrCodeName, ref string pstrError)
        {
            try
            {
                //Select CODENAME From Codelists where codelistname = 'CONDITION' and codevalue = 2
                string strquery = "SELECT CODENAME FROM CODELISTS WHERE CODELISTNAME = '" + pstrCodeListName.ToUpper() + "' AND CODEVALUE = " + plcodevalue.ToString() + "";
                dtblSubmitTable = objDBHelper.FillDataTable(strquery);
                if (dtblSubmitTable.Rows.Count <= 0)
                {
                    pstrError = "Error in GetCodeName";
                    return false;
                }
                pstrCodeName = dtblSubmitTable.Rows[0]["CODENAME"].ToString();
            }
            catch (Exception excp)
            {
                pstrError = "Exception";
                AccLogHandler.LogException(strTrialName, excp);
                return false;
            }
            return true;
        }

        /*
        --------------------------------------------------------------------
        Function Name   : GetMRTableColumnDetails
        Description     : This method used to Get the MR Table Column Details
        Author : Balamurugan Velu
        Arguments : pstrFieldName, plSectionCol,pstrVersionID, strError
        Returns : DataRow
        --------------------------------------------------------------------
        */
        public DataRow GetMRTableColumnDetails(string pstrFieldName, long plSectionCol,string pstrVersionID, ref string strError)
        {
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                string MR_TABLEID = "";
                string MR_TABLENAME = "";
                objSecMgmt.GetMRTableNameAndID(strTrialName, plSectionCol.ToString(), pstrVersionID, ref MR_TABLENAME, ref MR_TABLEID);

                //Select COLUMNDATATYPE, COLUMNMAXLENGTH, COLUMNFIELDDATATYPE,COLUMNCODELISTNAME From ALLMRTABLECOLUMNDETAILS Where Tableid = 3 and COLUMNNAME = 'DRUGNAME'
                string strquery = "SELECT COLUMNDATATYPE, COLUMNMAXLENGTH, COLUMNFIELDDATATYPE,COLUMNCODELISTNAME FROM ALLMRTABLECOLUMNDETAILS WHERE TABLEID = " + MR_TABLEID + " and COLUMNNAME = '" + pstrFieldName + "'";
                dtblSubmitTable = objDBHelper.FillDataTable(strquery);
                if (dtblSubmitTable.Rows.Count <= 0)
                {
                    strError = "Error in GetMRFldDataTypeAndLength";
                    return null;
                }
                DataRow dtRow = dtblSubmitTable.Rows[0];
                strError = "SUCCESS";
                return dtRow;
            }
            catch (Exception excp)
            {
                strError = "Exception";
                AccLogHandler.LogException(strTrialName, excp);
                return null;
            }
        }

        /*
        --------------------------------------------------------------------
        Function Name   : CheckOptionalSection
        Description     : This method used to Check Optional Section
        Author : Balamurugan Velu
        Arguments : pstrCRFObjectID, pstrVisitID,pstrSectionID
        Returns : bool
        --------------------------------------------------------------------
        */
        public bool CheckOptionalSection(string pstrCRFObjectID, string pstrVisitID, string pstrSectionID)
        {
            bool blnreturn = false;
            StringBuilder StrQuery = new StringBuilder();
            StrQuery.Append("SELECT COUNT(*) FROM CRFVISITSECTIONS WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID);
            StrQuery.Append(" AND STATUS = 'O'");

            try
            {
                int aff = Convert.ToInt32(objDBHelper.ExecuteScalar(StrQuery.ToString()));
                if (aff > 0)
                    blnreturn = true;
                return blnreturn;
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException(strTrialName, excp);
                return false;
            }
        }

        /*
        --------------------------------------------------------------------
        Function Name   : CheckHiddenSection
        Description     : This method used to Check Hidden Section
        Author : Balamurugan Velu
        Arguments : pstrCRFObjectID, pstrVisitID,pstrSectionID
        Returns : bool
        --------------------------------------------------------------------
        */
        public bool CheckHiddenSection(string pstrCRFObjectID,string pstrVisitID,string pstrSectionID)
        {
            bool blnreturn = false;
            //string strQuery;
            string StrSections = string.Empty;
            StringBuilder StrQuery = new StringBuilder();
            StrQuery.Append("SELECT COUNT(*) FROM CRFVISITSECTIONS WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID);
            StrQuery.Append(" AND STATUS = 'K'");
            try
            {
                int aff = Convert.ToInt32(objDBHelper.ExecuteScalar(StrQuery.ToString()));
                if (aff > 0)
                    blnreturn = true;
                return blnreturn;

            }
            catch (Exception excp)
            {
                AccLogHandler.LogException(strTrialName, excp);
                return false;
            }
        }

        /*
        --------------------------------------------------------------------
        Function Name   : DeleteImportedLogs
        Description     : This method used to delete the Imported Logs
        Author : Balamurugan Velu
        Arguments : p_lImportJobID
        Returns : string
        --------------------------------------------------------------------
        */
        public string DeleteImportedLogs(long p_lImportJobID)
        {
            string strquery = string.Empty;
            string o_Error = "";
            try
            {
                bool blnreturn;

                strquery = "SELECT CRFOBJECTID,VISITID,SECTIONID,TRIALNAME " +
                    "FROM CRFIMPORTLOG WHERE IMPORTJOBID=" + p_lImportJobID.ToString() + " ORDER BY CRFOBJECTID,VISITID,SECTIONID";

                DataTable DT = objDBHelper.FillDataTable(strquery);
                if (DT == null)
                {
                    o_Error = "No dat found while fetch records from CRFIMPORTLOG.";
                    return o_Error;
                }

                if (DT != null)
                {
                    for (int i = 0; i <= DT.Rows.Count - 1; i++)
                    {
                        blnreturn = RunEditChecks(DT.Rows[i]["TRIALNAME"].ToString(), DT.Rows[i]["CRFOBJECTID"].ToString(), DT.Rows[i]["VISITID"].ToString(), DT.Rows[i]["SECTIONID"].ToString(), out o_Error);
                    }
                    strquery = "DELETE FROM CRFIMPORTLOG";
                    long l_visitSec = objDBHelper.ExecuteNonQuery(strquery);
                }
                return "SUCCESS";
            }
            catch (Exception excp)
            {
                o_Error = "Exception in DeletedImportedSubjects - " + excp.Message.ToString();
                return o_Error;
            }
        }

        /*
       --------------------------------------------------------------------
       Function Name    : RunEditChecks
       Description      : This method used to post the message to EditCheck Message Queue
       Author           : Balamurugan Velu
       Arguments        : p_TrialName, p_CRFObjectID, p_VisitID, p_SectionID
       Returns          : bool
       --------------------------------------------------------------------
       */
        public bool RunEditChecks(string p_TrialName, string p_CRFObjectID, string p_VisitID, string p_SectionID, out string err)
        {
            string strQueueMessage = "1000;EDITCHECKS;" + p_CRFObjectID + ";" + p_TrialName + ";" + p_VisitID + ";" + p_SectionID + ";0;0";
            EventNotifier objEventNotify = new EventNotifier();
            try
            {
                objEventNotify.PostMessage(p_TrialName, QueueName.EventQueue, strQueueMessage);
                err = "Success";
                return true;
            }
            catch (Exception excp)
            {
                err = "Exception in RunEditChecks - " + excp.Message.ToString();
                return false;
            }
        }
    }
}
