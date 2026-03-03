/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Fields.cs
Type : Business Object 
Description : This class is helps to do operations related to CRF fields.
Author : Prabhakaran.K 
Copyright : Trianz
Current Version : 0.00
Created on : 11-Jul-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.EventHandler;
using Acceliant.GlobalizationHandler;

namespace Acceliant.CoreLibrary
{
    public class FieldManagement
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFieldInfo
        Description : To Get SRE Field Info
        Author : Prabhakaran.K
        Arguments : 
        Returns : 
        --------------------------------------------------------------------------------------------------------------------------------
        */
        //public void GetFieldInfo(string pstrTrialName, string pstrSectionID,string pstrVersionID, ref DataTable dtFieldList)
        //{

        //    try
        //    {
        //        DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
        //        dtFieldList = objDBHelper.FillDataTable("SELECT FIELDID, FIELDNAME, FIELDLABEL,DATATYPE,COLUMNNAME FROM ALLFIELDLIST WHERE SECTIONID = " + pstrSectionID+
        //                                                 " AND VERSIONID="+pstrVersionID);
        //    }
        //    catch (Exception exGetFieldInfo)
        //    {
        //        AccLogHandler.LogException(pstrTrialName, exGetFieldInfo);
        //    }
        //}

        public void GetFieldInfo(string pstrTrialName, string pstrSectionID, string pstrVersionID, ref DataTable dtFieldList, DBHelper pobjDBHelper)
        {
            bool lblnLocalDBHelper = false;
            if (pobjDBHelper == null)
            {
                pobjDBHelper = new DBHelper(pstrTrialName);
                lblnLocalDBHelper = true;
            }
            try
            {
                dtFieldList = pobjDBHelper.FillDataTable("SELECT FIELDID, FIELDNAME, FIELDLABEL,DATATYPE,COLUMNNAME FROM ALLFIELDLIST WHERE SECTIONID = " + pstrSectionID +
                                                         " AND VERSIONID=" + pstrVersionID);
            }
            catch (Exception exGetFieldInfo)
            {
                AccLogHandler.LogException(pstrTrialName, exGetFieldInfo);
            }
            finally
            {
                if (lblnLocalDBHelper)
                {
                    if (pobjDBHelper != null)
                        pobjDBHelper = null;
                }
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFieldInfo
        Description : To Get SRE Field Info for FieldID
        Author : Prabhakaran.K
        Arguments : 
        Returns : 
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetFieldInfoForFieldID(string pstrTrialName, string pstrSectionID, string pstrVersionID, string pstrFieldID, ref DataTable dtFieldList)
        {

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                dtFieldList = objDBHelper.FillDataTable("SELECT FIELDID, FIELDNAME, FIELDLABEL,DATATYPE,COLUMNNAME FROM ALLFIELDLIST WHERE SECTIONID = " + pstrSectionID +
                                                         " AND VERSIONID=" + pstrVersionID + " AND FIELDID=" + pstrFieldID);
            }
            catch (Exception exGetFieldInfo)
            {
                AccLogHandler.LogException(pstrTrialName, exGetFieldInfo);
            }
        }

        public void GetFieldInfoForFieldID(string pstrTrialName, string pstrSectionID, string pstrVersionID, string pstrFieldID, ref DataTable dtFieldList, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {

            try
            {
                string lstrQuery = "SELECT FIELDID, FIELDNAME, FIELDLABEL,DATATYPE,COLUMNNAME FROM ALLFIELDLIST WHERE SECTIONID = " + pstrSectionID +
                                                         " AND VERSIONID=" + pstrVersionID + " AND FIELDID=" + pstrFieldID;


                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(lstrQuery, objDBParam, pobjTrans);
                dtFieldList.Load(objIDReader);
                objIDReader.Close();
            }
            catch (Exception exGetFieldInfo)
            {
                AccLogHandler.LogException(pstrTrialName, exGetFieldInfo);
            }
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetImageFieldInfo
        Description : To Get Image Field Info for FieldID
        Author : Gowrishankar S
        Arguments : 
        Returns : 
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetImageFieldInfo(string pstrTrialName, string pstrSectionID, string pstrVersionID, ref DataTable dtFieldList)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                dtFieldList = objDBHelper.FillDataTable("SELECT FIELDID, FIELDNAME, FIELDLABEL,DATATYPE,COLUMNNAME FROM ALLFIELDLIST WHERE SECTIONID = " + pstrSectionID +
                                                         " AND VERSIONID=" + pstrVersionID + " AND CONTROLTYPE = 'ImageMap'");
            }
            catch (Exception exGetFieldInfo)
            {
                AccLogHandler.LogException(pstrTrialName, exGetFieldInfo);
            }
        }

        public void GetDecodedQueryValueForImageFields(string pstrTrialName, string pstrCRFOBjectID, string pstrSectionID, int pintQueryID, string pstrVersionID, ref string pstrOriginalValueDecoded, ref string pstrNewlValueDecoded)
        {
            string lstrSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,GETDECODEVALUE(QUERYDETAILS.CRFOBJECTID,QUERYDETAILS.VISITID,QUERYDETAILS.SECTIONID,QUERYDETAILS.FIELDID, QUERYDETAILS.ORIGINALVALUE) || ',')).EXTRACT('//text()').GetClobVal() ORIGINALVALUETODISP ";
                    lstrSelectQuery = lstrSelectQuery + "FROM ALLFIELDLIST ";
                    lstrSelectQuery = lstrSelectQuery + "INNER JOIN QUERYDETAILS ON ALLFIELDLIST.FIELDID = QUERYDETAILS.FIELDID ";
                    lstrSelectQuery = lstrSelectQuery + "WHERE ALLFIELDLIST.SECTIONID = " + pstrSectionID + " AND QUERYDETAILS.QUERYID = " + pintQueryID.ToString() + " AND QUERYDETAILS.CRFOBJECTID = " + pstrCRFOBjectID;
                    lstrSelectQuery = lstrSelectQuery + "AND ALLFIELDLIST.VERSIONID= " + pstrVersionID + " AND ALLFIELDLIST.CONTROLTYPE = 'ImageMap' ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(dbo.GETDECODEVALUE(QUERYDETAILS.CRFOBJECTID,QUERYDETAILS.VISITID,QUERYDETAILS.SECTIONID,QUERYDETAILS.FIELDID, QUERYDETAILS.ORIGINALVALUE) AS nvarchar)  ";
                    lstrSelectQuery = lstrSelectQuery + "FROM ALLFIELDLIST ";
                    lstrSelectQuery = lstrSelectQuery + "INNER JOIN QUERYDETAILS ON ALLFIELDLIST.FIELDID = QUERYDETAILS.FIELDID ";
                    lstrSelectQuery = lstrSelectQuery + "WHERE ALLFIELDLIST.SECTIONID = " + pstrSectionID + " AND QUERYDETAILS.QUERYID = " + pintQueryID.ToString() + " AND QUERYDETAILS.CRFOBJECTID = " + pstrCRFOBjectID;
                    lstrSelectQuery = lstrSelectQuery + "AND ALLFIELDLIST.VERSIONID= " + pstrVersionID + " AND ALLFIELDLIST.CONTROLTYPE = 'ImageMap' ";
                    lstrSelectQuery = lstrSelectQuery + "FOR XML PATH('')),2,200000) AS SingleCol ";
                }
                pstrOriginalValueDecoded = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                string[] lstrarrOriginalvalue = pstrOriginalValueDecoded.Split(',');
                string lstrOriginalvalue = string.Empty;
                int lintLoop = 0;
                for (lintLoop = 0; lintLoop < lstrarrOriginalvalue.Length; lintLoop++)
                {
                    if (Convert.ToString(lstrarrOriginalvalue[lintLoop])!=string.Empty)
                        lstrOriginalvalue = lstrOriginalvalue + Convert.ToString(lstrarrOriginalvalue[lintLoop]) + ",";
                }
                lstrOriginalvalue = lstrOriginalvalue.Trim().TrimEnd(',');
                pstrOriginalValueDecoded = lstrOriginalvalue;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,GETDECODEVALUE(QUERYDETAILS.CRFOBJECTID,QUERYDETAILS.VISITID,QUERYDETAILS.SECTIONID,QUERYDETAILS.FIELDID, QUERYDETAILS.NEWVALUE) || ',')).EXTRACT('//text()').GetClobVal() ORIGINALVALUETODISP ";
                    lstrSelectQuery = lstrSelectQuery + "FROM ALLFIELDLIST ";
                    lstrSelectQuery = lstrSelectQuery + "INNER JOIN QUERYDETAILS ON ALLFIELDLIST.FIELDID = QUERYDETAILS.FIELDID ";
                    lstrSelectQuery = lstrSelectQuery + "WHERE ALLFIELDLIST.SECTIONID = " + pstrSectionID + " AND QUERYDETAILS.QUERYID = " + pintQueryID.ToString() + " AND QUERYDETAILS.CRFOBJECTID = " + pstrCRFOBjectID;
                    lstrSelectQuery = lstrSelectQuery + "AND NVL(QUERYDETAILS.NEWVALUE, ' ') <> ' ' ";
                    lstrSelectQuery = lstrSelectQuery + "AND ALLFIELDLIST.VERSIONID= " + pstrVersionID + " AND ALLFIELDLIST.CONTROLTYPE = 'ImageMap' ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(dbo.GETDECODEVALUE(QUERYDETAILS.CRFOBJECTID,QUERYDETAILS.VISITID,QUERYDETAILS.SECTIONID,QUERYDETAILS.FIELDID, QUERYDETAILS.NEWVALUE) AS nvarchar)  ";
                    lstrSelectQuery = lstrSelectQuery + "FROM ALLFIELDLIST ";
                    lstrSelectQuery = lstrSelectQuery + "INNER JOIN QUERYDETAILS ON ALLFIELDLIST.FIELDID = QUERYDETAILS.FIELDID ";
                    lstrSelectQuery = lstrSelectQuery + "WHERE ALLFIELDLIST.SECTIONID = " + pstrSectionID + " AND QUERYDETAILS.QUERYID = " + pintQueryID.ToString() + " AND QUERYDETAILS.CRFOBJECTID = " + pstrCRFOBjectID;
                    lstrSelectQuery = lstrSelectQuery + "AND ISNULL(QUERYDETAILS.NEWVALUE, ' ') <> ' ' ";
                    lstrSelectQuery = lstrSelectQuery + "AND ALLFIELDLIST.VERSIONID= " + pstrVersionID + " AND ALLFIELDLIST.CONTROLTYPE = 'ImageMap'";
                    lstrSelectQuery = lstrSelectQuery + "FOR XML PATH('')),2,200000) AS SingleCol ";
                }
                pstrNewlValueDecoded = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                string[] lstrarrNewvalue = pstrNewlValueDecoded.Split(',');
                string lstrNewvalue = string.Empty;
                for (lintLoop = 0; lintLoop < lstrarrNewvalue.Length; lintLoop++)
                {
                    if (Convert.ToString(lstrarrNewvalue[lintLoop]) != string.Empty)
                        lstrNewvalue = lstrNewvalue + Convert.ToString(lstrarrNewvalue[lintLoop]) + ",";
                }
                lstrNewvalue = lstrNewvalue.Trim().TrimEnd(',');
                pstrNewlValueDecoded = lstrNewvalue;
            }
            catch (Exception exGetFieldInfo)
            {
                AccLogHandler.LogException(pstrTrialName, exGetFieldInfo);
            }
        }

        public void GetQueryNewValueForImageField(string pstrTrialName, int pintCRFObjectID, int pintVisitID, int pintSectionID, int pintFieldID, int pintQueryID, int pintVersionID, ref string pstrNewlValue, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrSelectQuery = string.Empty;
            try
            {
                lstrSelectQuery = "SELECT NEWVALUE FROM QUERYDETAILS WHERE QUERYID = " + pintQueryID.ToString() + " AND CRFOBJECTID = " + pintCRFObjectID.ToString() + " AND VISITID = " + pintVisitID.ToString() + " AND SECTIONID = "+pintSectionID.ToString()+" AND FIELDID = "+pintFieldID.ToString();
                pstrNewlValue = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));
            }
            catch (Exception exGetFieldInfo)
            {
                AccLogHandler.LogException(pstrTrialName, exGetFieldInfo);
            }
        }

        public void GetCRFValueForField(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldName, string pstrVersionID, ref string pstrOriginalValue, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrSelectQuery = string.Empty;
            string strTableName = string.Empty;
            try
            {
                lstrSelectQuery= "SELECT SECTIONNAME FROM ALLSECTIONLIST WHERE SECTIONID =" + pstrSectionID + " AND VERSIONID=" + pstrVersionID;
                strTableName = "CRF_" + Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));
                lstrSelectQuery = " SELECT " + pstrFieldName + " FROM " + strTableName + " WHERE CRFOBJECTID = " + pstrCRFObjectID +
                               " AND VISITID= " + pstrVisitID;
                pstrOriginalValue = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery, pobjTrans));

            }
            catch (Exception exGetOriginalValueForImageField)
            {
                throw exGetOriginalValueForImageField;
            }
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetControlTypeForFieldID
        Description : To Get SRE Field label for fieldid
        Author : Prabhakaran.K
        Arguments : 
        Returns : 
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetControlTypeForFieldID(string pstrTrialName, int pintSectionID, string pstrFieldID, int pintVersionID)
        {
            string strFieldLabel = string.Empty;
            string strSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                strSQL = "SELECT CONTROLTYPE FROM ALLFIELDLIST WHERE SECTIONID='" + pintSectionID + "' AND FIELDID IN (" + pstrFieldID + ") AND VERSIONID='" + pintVersionID + "'";
                strFieldLabel = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                return strFieldLabel;
            }
            catch (Exception ExGetFieldLabelForFieldID)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetFieldLabelForFieldID);
                return null;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFieldInfo
        Description : To Get MRE Field Info
        Author : Prabhakaran.K
        Arguments : 
        Returns : 
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetMREFieldInfo(string pstrTrialName, string pstrSectionID, string pstrVersionID, ref DataTable dtFieldList)
        {

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                dtFieldList = objDBHelper.FillDataTable("SELECT COLUMNID, COLUMNNAME, COLUMNLABEL,COLUMNDATATYPE,COLUMNCODELISTNAME FROM ALLMRTABLEDETAILS A, "+
                        " ALLMRTABLECOLUMNDETAILS B WHERE A.SECTIONID = " + pstrSectionID + " AND  A.TABLEID = B.TABLEID  "+
                        " AND A.VERSIONID=" + pstrVersionID + " AND B.VERSIONID=" + pstrVersionID + " ORDER BY COLUMNID ASC");
            }
            catch (Exception exGetFieldInfo)
            {
                AccLogHandler.LogException(pstrTrialName, exGetFieldInfo);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFieldInfo
        Description : To Get SRE Field label for fieldid
        Author : Prabhakaran.K
        Arguments : 
        Returns : 
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetFieldLabelForFieldID(string pstrTrialName, string pstrSectionID, string pstrFieldID, string pstrVersionID)
        {
            string strFieldLabel = string.Empty;
            string strSQL =string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                int intFieldID = Convert.ToInt32(pstrFieldID);
                if(intFieldID > 200)
                {
                    strSQL = "SELECT FIELDLABEL FROM ALLFIELDLIST WHERE SECTIONID='"+pstrSectionID+"' AND FIELDID='"+pstrFieldID+"' AND VERSIONID='"+pstrVersionID+"'";
                }
                else
                {
                    strSQL = " SELECT COLUMNLABEL FROM ALLMRTABLEDETAILS A, ALLMRTABLECOLUMNDETAILS B WHERE "+
                             " A.SECTIONID='" + pstrSectionID + "' AND COLUMNID='" + pstrFieldID + "' AND A.VERSIONID='" + pstrVersionID + "' AND B.VERSIONID='" + pstrVersionID + "' AND A.TABLEID=B.TABLEID";
                }
                strFieldLabel = objDBHelper.ExecuteScalar(strSQL).ToString();
                return strFieldLabel;
            }
            catch(Exception ExGetFieldLabelForFieldID)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetFieldLabelForFieldID);
                return null;
            }
        }

        public void GetDecodedValue(string pstrTrialName, string pstrCodelistName, ref string pstrDecodeValue)
        {

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                object objDecodeValue = objDBHelper.ExecuteScalar("SELECT CODEVALUE FROM CODELISTS WHERE CODELISTNAME ='"+pstrCodelistName+"' AND CODENAME LIKE '"+pstrDecodeValue+"%'");
                if (objDecodeValue != null)
                    pstrDecodeValue = objDecodeValue.ToString();
            }
            catch(Exception exGetDecodedValue)
            {
                AccLogHandler.LogException(pstrTrialName, exGetDecodedValue);
            }
        }

        //public void GetFieldInfoForTransformSRE(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref DataTable pdtblFieldInfo,
        //                                        ref DataTable pdtblLockInfo, ref DataTable pdtblMonitorInfo, ref DataTable pdtblNotesInfo, ref DataTable pdtblAttachInfo, ref int pintESignCount)
        //{

        //    try
        //    {
        //        DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
        //        string strSQL = " SELECT FIELDID, COUNT(*) NOTESCOUNT FROM FIELDNOTES WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' GROUP BY FIELDID";
        //        pdtblNotesInfo = objDBHelper.FillDataTable(strSQL);

        //        strSQL = " SELECT FIELDID, COUNT(*) ATTACHCOUNT FROM FIELDATTACHMENTS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' GROUP BY FIELDID";
        //        pdtblAttachInfo = objDBHelper.FillDataTable(strSQL);

        //        strSQL = " SELECT FIELDID, STATUS FROM CRFVISITFIELDS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
        //        pdtblFieldInfo = objDBHelper.FillDataTable(strSQL);

        //        strSQL = " SELECT FIELDID, LOCKSTATUS FROM FIELDLOCK WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
        //        pdtblLockInfo = objDBHelper.FillDataTable(strSQL);

        //        strSQL = " SELECT FIELDID, MONITORSTATUS FROM FIELDMONITOR WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
        //        pdtblMonitorInfo = objDBHelper.FillDataTable(strSQL);

        //        strSQL = "";
        //        strSQL = " SELECT COUNT(ESIGSTATUS) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ESIGSTATUS='RQ' OR ESIGSTATUS='IV'";
        //        pintESignCount = Convert.ToInt16(objDBHelper.ExecuteScalar(strSQL));
        //    }
        //    catch (Exception ExGetFieldInfoForTransformSRE)
        //    {
        //        throw ExGetFieldInfoForTransformSRE;
        //    }
        //}

        public void GetFieldInfoForTransformSRE(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref DataTable pdtblFieldInfo, ref DataTable pdtblLockInfo,
                                        ref DataTable pdtblFreezeInfo,  ref DataTable pdtblMonitorInfo, ref DataTable pdtblNotesInfo, ref DataTable pdtblAttachInfo, ref int pintESignCount, DBHelper pobjDBHelper)
        {

            try
            {
                //DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT FIELDID, COUNT(*) NOTESCOUNT FROM FIELDNOTES WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' GROUP BY FIELDID";
                pdtblNotesInfo = pobjDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT FIELDID, COUNT(*) ATTACHCOUNT FROM FIELDATTACHMENTS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' GROUP BY FIELDID";
                pdtblAttachInfo = pobjDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT FIELDID, STATUS FROM CRFVISITFIELDS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                pdtblFieldInfo = pobjDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT FIELDID, LOCKSTATUS FROM FIELDLOCK WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                pdtblLockInfo = pobjDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT FIELDID, FREEZESTATUS FROM FIELDFREEZE WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                pdtblFreezeInfo = pobjDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT FIELDID, MONITORSTATUS FROM FIELDMONITOR WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                pdtblMonitorInfo = pobjDBHelper.FillDataTable(strSQL);

                strSQL = "";
                strSQL = " SELECT COUNT(ESIGSTATUS) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND (ESIGSTATUS='RQ' OR ESIGSTATUS='IV')";
                pintESignCount = Convert.ToInt16(pobjDBHelper.ExecuteScalar(strSQL));
            }
            catch (Exception ExGetFieldInfoForTransformSRE)
            {
                throw ExGetFieldInfoForTransformSRE;
            }
        }


        public bool IsFieldLockedInSection(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID)
        {

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT COUNT(*) LOCKSTATUS FROM FIELDLOCK WHERE LOCKSTATUS = 'L' AND CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                return Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL)) > 0 ? true : false;

            }
            catch (Exception ExGetFieldInfoForTransformSRE)
            {
                throw ExGetFieldInfoForTransformSRE;
            }
        }

        public bool IsFieldFreezeInSection(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT COUNT(*) FREEZESTATUS FROM FIELDFREEZE WHERE FREEZESTATUS = 'Z' AND CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                return Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL)) > 0 ? true : false;
            }
            catch (Exception ExIsFieldFreezeInSection)
            {
                throw ExIsFieldFreezeInSection;
            }
        }

        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : CheckOpenQueries
      Description : This method used to check monitor Status both section level and field level
      Author : Venkatesan k
      Arguments : pstrTrialName, pstrCRFObjectID,pstrVisitID,pstrSectionID,pstrFieldID,pstrQuerylevel
      Returns : string
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public string CheckMonitorStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, ref string pstrSectionMonitored, ref string pstrFieldMonitored)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                strQuery.Append("SELECT  COUNT(MONITORSTATUS) AS MONITORCNT FROM CRFVISITSECTIONS WHERE MONITORSTATUS = 'M' AND VISITID ='" + pstrVisitID + "' ");
                strQuery.Append("AND SECTIONID ='" + pstrSectionID + "' AND CRFOBJECTID ='" + pstrCRFObjectID + "' ");
                int intResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (intResult == 0)
                {
                    pstrSectionMonitored = "false";
                    if (pstrFieldID != "")
                    {
                        strQuery.Length = 0;
                        strQuery.Append("SELECT  COUNT(MONITORSTATUS) AS MONITORCNT FROM FIELDMONITOR WHERE MONITORSTATUS = 'M' AND VISITID ='" + pstrVisitID + "' ");
                        strQuery.Append("AND SECTIONID ='" + pstrSectionID + "' AND CRFOBJECTID ='" + pstrCRFObjectID + "'AND FIELDID ='" + pstrFieldID + "' ");
                        intResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                        if (intResult == 0)
                        {
                            pstrFieldMonitored = "false";
                        }
                        else
                        {
                            pstrFieldMonitored = "true";
                        }
                    }
                    else
                    {
                        pstrFieldMonitored = "false";
                    }
                }
                else
                {
                    pstrSectionMonitored = "true";
                    pstrFieldMonitored = "false";
                }
            }
            catch (Exception ExCheckMonitorStatus)
            {
                throw ExCheckMonitorStatus;
            }
            finally
            {
                objDBHelper = null;
            }
            return "Success";
        }

        /*
    --------------------------------------------------------------------------------------------------------------------------------
    Function Name : UnMonitor
    Description : This method used to  change to Unmonitor Status, both section level and field level
    Author : Venkatesan k
    Arguments : pstrTrialName, pstrCRFObjectID,pstrVisitID,pstrSectionID,pstrFieldID,pstrloginid,pstrlanguage,pstrFieldSec
    Returns : void
    --------------------------------------------------------------------------------------------------------------------------------
    */
        public void UnMonitor(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrloginid, string pstrlanguage, string pstrFieldSec, string pstrUnMonNotes, string pstrversionid, string pstrDescription, IDbTransaction pobjTrans)
        {
            string strDescription = "RES_LBL_UNMONITORED";
            StringBuilder strQuery = new StringBuilder();
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            AuditTrails objAuditTrial = new AuditTrails();
            NotifyGroup objNotifyGroup = new NotifyGroup();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            dconUpdate = objDBHelper.GetConnObject();
            if (pobjTrans == null)
            {
                dtrUpdate = dconUpdate.BeginTransaction();
            }
            else
            {
                dtrUpdate = pobjTrans;
            }
            try
            {
                switch (pstrFieldSec)
                {
                    case "SECTION":
                        strQuery.Append("UPDATE CRFVISITSECTIONS SET MONITORSTATUS = 'N' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'");
                        strQuery.Append(" AND VISITID='" + pstrVisitID + "'");
                        strQuery.Append(" AND SECTIONID='" + pstrSectionID + "'");
                        int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO SECTIONNOTES(CRFOBJECTID,VISITID,SECTIONID,TIMESTAMP,NOTES,PRIORITY,LOGINID) VALUES(");
                        strQuery.Append(" '" + pstrCRFObjectID + "',");
                        strQuery.Append(" '" + pstrVisitID + "',");
                        strQuery.Append(" '" + pstrSectionID + "',");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("convert(datetime,'" + strUTCDateTime + "')");
                        strQuery.Append(" ,'" + pstrUnMonNotes + "',");
                        strQuery.Append(" 'N','" + pstrloginid + "'");
                        strQuery.Append(" )");
                        int intResult1 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                        objAuditTrial.LogCRFAuditTrails(pstrTrialName, pstrlanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, "", "", pstrversionid, pstrloginid, "N", "DeskTop", "", "", strDescription, pstrDescription, objDBHelper, dtrUpdate);
                        //For field
                        strQuery.Length = 0;
                        strQuery.Append("SELECT COUNT(*) FROM FIELDMONITOR WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + pstrFieldID + "'");
                        int intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                        if (intCount > 0)
                        {
                            strQuery.Length = 0;
                            strQuery.Append("UPDATE FIELDMONITOR SET MONITORSTATUS = 'N' WHERE ");
                            strQuery.Append("CRFOBJECTID ='" + pstrCRFObjectID + "' AND ");
                            strQuery.Append("VISITID ='" + pstrVisitID + "' AND ");
                            strQuery.Append("SECTIONID ='" + pstrSectionID + "' AND ");
                            strQuery.Append("FIELDID ='" + pstrFieldID + "'");                   
                        
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);


                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO FIELDNOTES(CRFOBJECTID, VISITID, SECTIONID, FIELDID, NOTES,LOGINID,TIMESTAMP,PRIORITY) VALUES(");
                        strQuery.Append("'" + pstrCRFObjectID + "',");
                        strQuery.Append("'" + pstrVisitID + "',");
                        strQuery.Append("'" + pstrSectionID + "',");
                        strQuery.Append("'" + pstrFieldID + "',");
                        strQuery.Append("'" + pstrUnMonNotes + "',");
                        strQuery.Append("'" + pstrloginid + "',");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("convert(datetime,'" + strUTCDateTime + "') ");
                        strQuery.Append(",'N' )");
                        int intResult2 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                        objAuditTrial.LogCRFAuditTrails(pstrTrialName, pstrlanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, "0", pstrversionid, pstrloginid, "N", "DeskTop", "", "", strDescription, pstrDescription, objDBHelper, dtrUpdate);
                       }
                        break;
                    case "FIELD":
                        strQuery.Length = 0;
                        strQuery.Append("SELECT COUNT(*) FROM FIELDMONITOR WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + pstrFieldID + "'");
                        int intCount1 = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                        if (intCount1 > 0)
                        {
                            strQuery.Length = 0;
                            strQuery.Append("UPDATE FIELDMONITOR SET MONITORSTATUS = 'N' WHERE ");
                            strQuery.Append("CRFOBJECTID ='" + pstrCRFObjectID + "' AND ");
                            strQuery.Append("VISITID ='" + pstrVisitID + "' AND ");
                            strQuery.Append("SECTIONID ='" + pstrSectionID + "' AND ");
                            strQuery.Append("FIELDID ='" + pstrFieldID + "'");
                        }
                        else
                        {
                            strQuery.Length = 0;
                            strQuery.Append("INSERT INTO FIELDMONITOR(CRFOBJECTID,VISITID,SECTIONID,FIELDID,MONITORSTATUS)VALUES(");
                            strQuery.Append("'" + pstrCRFObjectID + "',");
                            strQuery.Append("'" + pstrVisitID + "',");
                            strQuery.Append("'" + pstrSectionID + "',");
                            strQuery.Append("'" + pstrFieldID + "',");
                            strQuery.Append("'N')");
                        }
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO FIELDNOTES(CRFOBJECTID, VISITID, SECTIONID, FIELDID, NOTES,LOGINID,TIMESTAMP,PRIORITY) VALUES(");
                        strQuery.Append("'" + pstrCRFObjectID + "',");
                        strQuery.Append("'" + pstrVisitID + "',");
                        strQuery.Append("'" + pstrSectionID + "',");
                        strQuery.Append("'" + pstrFieldID + "',");
                        strQuery.Append("'" + pstrUnMonNotes + "',");
                        strQuery.Append("'" + pstrloginid + "',");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("convert(datetime,'" + strUTCDateTime + "') ");
                        strQuery.Append(",'N' )");
                        int intResult3 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                        objAuditTrial.LogCRFAuditTrails(pstrTrialName, pstrlanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, "0", pstrversionid, pstrloginid, "N", "DeskTop", "", "", strDescription, pstrDescription, objDBHelper, dtrUpdate);
                        break;
                }

                if (pobjTrans == null)
                {
                    dtrUpdate.Commit();
                }
            }
            catch (Exception ExUnMonitor)
            {
                throw ExUnMonitor;
            }

        }

        public void GetRowInfoForTransformMRE(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string strMRTableName, ref DataTable pdtblFieldInfo,
                                             ref DataTable pdtblFreezeInfo, ref DataTable pdtblLockInfo, ref DataTable pdtblMonitorInfo, ref DataTable pdtblNotesInfo, ref DataTable pdtblAttachInfo, ref int pintESignCount)
        {

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT MR_ROWID ROW_ID, COUNT(*) NOTESCOUNT FROM MRROWNOTES WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' GROUP BY MR_ROWID";
                pdtblNotesInfo = objDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT MR_ROWID ROW_ID, COUNT(*) ATTACHCOUNT FROM MRROWATTACHMENTS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' GROUP BY MR_ROWID";
                pdtblAttachInfo = objDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT FIELDID, ROW_ID, STATUS FROM CRFVISITFIELDS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID > 0";
                pdtblFieldInfo = objDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT ROW_ID, LOCKSTATUS FROM " + strMRTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                pdtblLockInfo = objDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT ROW_ID, FREEZESTATUS FROM " + strMRTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                pdtblFreezeInfo = objDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT ROW_ID, MONITORSTATUS FROM " + strMRTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                pdtblMonitorInfo = objDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT COUNT(ESIGSTATUS) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND (ESIGSTATUS='RQ' OR ESIGSTATUS='IV')";
                pintESignCount = Convert.ToInt16(objDBHelper.ExecuteScalar(strSQL));
            }
            catch (Exception ExGetFieldInfoForTransformSRE)
            {
                throw ExGetFieldInfoForTransformSRE;
            }
        }

        public void GetRowInfoForMissingMRE(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref DataTable pdtblMissing)
        {

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT ROW_ID,MISSINGVALUE,MISSINGREASON,FIELDID FROM CRFMISSINGFIELDS WHERE CRFOBJECTID = " + pstrCRFObjectID +
                               " AND VISITID= " + pstrVisitID + " AND SECTIONID = " + pstrSectionID;

                pdtblMissing = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetMissingValue)
            {
                throw exGetMissingValue;
            }
        }

        public void GetMissingValueforRowMRE(string pstrTrialName, string pstrCRFObjectID,string pstrVisitID, string pstrSectionID,int pintRowId, ref DataTable pdtblMissingValue)
        {

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = "SELECT MISSINGVALUE,MISSINGREASON FROM CRFMISSINGFIELDS WHERE CRFOBJECTID = " + pstrCRFObjectID +
                               " AND VISITID= " + pstrVisitID + " AND SECTIONID = " + pstrSectionID + " AND ROW_ID = " +pintRowId;

                pdtblMissingValue = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetMissingValue)
            {
                throw exGetMissingValue;
            }
        }


        //public void GetFieldInfoForTransformMRESRE(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrMRRowID, ref DataTable pdtblFieldInfo,
        //                                     ref DataTable pdtblLockInfo, ref DataTable pdtblMonitorInfo, ref DataTable pdtblNotesInfo, ref DataTable pdtblAttachInfo, ref int pintESignCount)
        //{

        //    try
        //    {
        //        DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
        //        string strSQL = " SELECT FIELDID, COUNT(*) NOTESCOUNT FROM MRFIELDNOTES WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND MR_ROWID="+pstrMRRowID+" GROUP BY FIELDID";
        //        pdtblNotesInfo = objDBHelper.FillDataTable(strSQL);

        //        strSQL = " SELECT FIELDID,COUNT(*) ATTACHCOUNT FROM MRFIELDATTACHMENTS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND MR_ROWID=" + pstrMRRowID + " GROUP BY FIELDID";
        //        pdtblAttachInfo = objDBHelper.FillDataTable(strSQL);

        //        strSQL = " SELECT FIELDID, STATUS FROM CRFVISITFIELDS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID=" + pstrMRRowID;
        //        pdtblFieldInfo = objDBHelper.FillDataTable(strSQL);

        //        strSQL = " SELECT FIELDID, LOCKSTATUS FROM MRFIELDLOCK WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND MR_ROWID=" + pstrMRRowID;
        //        pdtblLockInfo = objDBHelper.FillDataTable(strSQL);

        //        strSQL = " SELECT FIELDID, MONITORSTATUS FROM MRFIELDMONITOR WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND MR_ROWID=" + pstrMRRowID;
        //        pdtblMonitorInfo = objDBHelper.FillDataTable(strSQL);

        //        strSQL = " SELECT COUNT(ESIGSTATUS) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ESIGSTATUS='RQ' OR ESIGSTATUS='IV'";
        //        pintESignCount = Convert.ToInt16(objDBHelper.ExecuteScalar(strSQL));
        //    }
        //    catch (Exception ExGetFieldInfoForTransformSRE)
        //    {
        //        throw ExGetFieldInfoForTransformSRE;
        //    }
        //}

        public void GetFieldInfoForTransformMRESRE(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrMRRowID, ref DataTable pdtblFieldInfo, ref DataTable pdtblFreezeInfo,
                                     ref DataTable pdtblLockInfo, ref DataTable pdtblMonitorInfo, ref DataTable pdtblNotesInfo, ref DataTable pdtblAttachInfo, ref DataTable pdtblMissingInfo, ref int pintESignCount, DBHelper pobjDBHelper)
        {

            try
            {
                //DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT FIELDID, COUNT(*) NOTESCOUNT FROM MRFIELDNOTES WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND MR_ROWID=" + pstrMRRowID + " GROUP BY FIELDID";
                pdtblNotesInfo = pobjDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT FIELDID,COUNT(*) ATTACHCOUNT FROM MRFIELDATTACHMENTS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND MR_ROWID=" + pstrMRRowID + " GROUP BY FIELDID";
                pdtblAttachInfo = pobjDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT FIELDID, STATUS FROM CRFVISITFIELDS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID=" + pstrMRRowID;
                pdtblFieldInfo = pobjDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT FIELDID, FREEZESTATUS FROM MRFIELDFREEZE WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND MR_ROWID=" + pstrMRRowID;
                pdtblFreezeInfo = pobjDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT FIELDID, LOCKSTATUS FROM MRFIELDLOCK WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND MR_ROWID=" + pstrMRRowID;
                pdtblLockInfo = pobjDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT FIELDID, MONITORSTATUS FROM MRFIELDMONITOR WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND MR_ROWID=" + pstrMRRowID;
                pdtblMonitorInfo = pobjDBHelper.FillDataTable(strSQL);

                strSQL = "SELECT ROW_ID,MISSINGVALUE,MISSINGREASON,FIELDID FROM CRFMISSINGFIELDS WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID= " + pstrVisitID + " AND SECTIONID = " + pstrSectionID + " AND ROW_ID=" + pstrMRRowID;
                pdtblMissingInfo = pobjDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT COUNT(ESIGSTATUS) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND (ESIGSTATUS='RQ' OR ESIGSTATUS='IV')";
                pintESignCount = Convert.ToInt16(pobjDBHelper.ExecuteScalar(strSQL));


            }
            catch (Exception ExGetFieldInfoForTransformSRE)
            {
                throw ExGetFieldInfoForTransformSRE;
            }
        }

        public void GetSREFieldDetailsForFieldID(string pstrTrialName, string pstrSectionID, string pstrFieldID, string pstrVersionID, ref DataTable pdtblFieldDet)
        {

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                pdtblFieldDet = objDBHelper.FillDataTable("SELECT FIELDID, FIELDNAME, FIELDLABEL FROM ALLFIELDLIST WHERE VERSIONID = "+ pstrVersionID+" "+
                                                          " AND FIELDID = "+pstrFieldID +" AND SECTIONID = " + pstrSectionID);
            }
            catch (Exception exGetFieldInfo)
            {
                AccLogHandler.LogException(pstrTrialName, exGetFieldInfo);
            }
        }

        public void GetMREFieldDetailsForFieldIDs(string pstrTrialName, string pstrSectionID, string pstrFieldIDs, string pstrVersionID, ref DataTable pdtblFieldDet)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                pdtblFieldDet = objDBHelper.FillDataTable("SELECT COLUMNID, COLUMNNAME, COLUMNLABEL FROM ALLMRTABLEDETAILS A, ALLMRTABLECOLUMNDETAILS B "+
                                                          " WHERE A.SECTIONID = " + pstrSectionID + " AND COLUMNID IN ("+pstrFieldIDs +") AND "+
                                                          " A.TABLEID=B.TABLEID AND A.VERSIONID=" + pstrVersionID + " AND B.VERSIONID=" + pstrVersionID);
            }
            catch (Exception exGetFieldInfo)
            {
                AccLogHandler.LogException(pstrTrialName, exGetFieldInfo);
            }
        }

        /*
        -------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGroupingSliderCodeValue
        Description : To Submit CRF Data
        Author : Gowrishankar S
        Arguments : 
        Returns : 
        -------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetGroupingSliderCodeValue(string pstrTrialName, string pstrFieldID, string pstrSectionID, string pstrVersionID, ref string pstrFieldValue, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            string lstrSQL = string.Empty;
            string lstrCodeValue = string.Empty;
            string lstrCodeListName = string.Empty;
            DBHelper objDBHelper;
            if (pobjDBHelper == null)
                objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
            else
                objDBHelper = pobjDBHelper;

            try
            {
                lstrSQL = "SELECT CODEVALUE, CODELISTNAME FROM GROUPSLIDERDETAILS WHERE FIELDID = '" + pstrFieldID + "' AND SECTIONID = '" + pstrSectionID + "' AND VERSIONID = '" + pstrVersionID + "' AND '" + pstrFieldValue + "' BETWEEN STARTRANGE  AND ENDRANGE";
                if (pobjTrans == null)
                    pstrFieldValue = Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL));
                else
                    pstrFieldValue = Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL,pobjTrans));
            }
            catch (Exception ExGetGroupingSliderCodeValue)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetGroupingSliderCodeValue);
            }
        }

        /*
-------------------------------------------------------------------------------------------------------------------------------------------------
Function Name : UpdateSliderFieldValue
Description : To Submit CRF Data
Author : Gowrishankar S
Arguments : 
Returns : 
-------------------------------------------------------------------------------------------------------------------------------------------------
*/
        public void UpdateSliderFieldValue(string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string pstrColumnName, bool pblnSecondPass, ref string pstrFieldValue, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                string lstrGroupSliderSQL = string.Empty;
                if (!pstrFieldValue.Equals(""))
                {
                    int lintFieldID = 0;
                    string lstrControlType = string.Empty;
                    string lstrCodeValue = string.Empty;
                    string lstrCodeListName = string.Empty;

                    lstrGroupSliderSQL = "SELECT FIELDID, CONTROLTYPE FROM ALLFIELDLIST WHERE SECTIONID = '" + pstrSectionID + "' AND FIELDNAME = '" + pstrColumnName + "' AND VERSIONID = " + pstrVersionID;
                    IDataReader drdrField = pobjDBHelper.ExecuteDataReader(lstrGroupSliderSQL, new DBParameterCollection(), pobjTrans);
                    while (drdrField.Read())
                    {
                        lintFieldID = Convert.ToInt32(drdrField["FIELDID"]);
                        lstrControlType = Convert.ToString(drdrField["CONTROLTYPE"]);
                    }
                    drdrField.Dispose();
                    drdrField = null;
                    if (lstrControlType.Trim().ToUpper() == "GROUPING SLIDER")
                    {
                        lstrGroupSliderSQL = "SELECT CODEVALUE, CODELISTNAME FROM GROUPSLIDERDETAILS WHERE FIELDID = '" + lintFieldID + "' AND SECTIONID = '" + pstrSectionID + "' AND VERSIONID = '" + pstrVersionID + "' AND '" + pstrFieldValue + "' BETWEEN STARTRANGE  AND ENDRANGE";
                        IDataReader drdrFieldCode = pobjDBHelper.ExecuteDataReader(lstrGroupSliderSQL, new DBParameterCollection(), pobjTrans);
                        while (drdrFieldCode.Read())
                        {
                            lstrCodeValue = Convert.ToString(drdrFieldCode["CODEVALUE"]);
                            lstrCodeListName = Convert.ToString(drdrFieldCode["CODELISTNAME"]);
                        }
                        drdrFieldCode.Dispose();
                        drdrFieldCode = null;
                        lstrGroupSliderSQL = "SELECT COUNT(*) FROM GROUPSLIDERFIELDVALUE WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID + " AND FIELDID = " + lintFieldID + " AND VERSIONID = " + pstrVersionID;
                        int lintExist = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrGroupSliderSQL, pobjTrans));
                        if (lintExist > 0)
                        {
                            lstrGroupSliderSQL = "UPDATE GROUPSLIDERFIELDVALUE SET ";
                            if (pblnSecondPass)
                                lstrGroupSliderSQL = lstrGroupSliderSQL + " SECONDPASSENTRY ";
                            else
                                lstrGroupSliderSQL = lstrGroupSliderSQL + " SELECTEDFIELDVALUE ";
                            lstrGroupSliderSQL = lstrGroupSliderSQL + " = '" + pstrFieldValue + "' WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID=" + pstrSectionID + " AND FIELDID=" + lintFieldID + " AND VERSIONID='" + pstrVersionID + "' AND CODELISTNAME='" + lstrCodeListName + "'";
                        }
                        else
                        {
                            lstrGroupSliderSQL = "INSERT INTO GROUPSLIDERFIELDVALUE(CRFOBJECTID,VISITID,SECTIONID,FIELDID,VERSIONID,CODELISTNAME,SELECTEDFIELDVALUE) ";
                            lstrGroupSliderSQL = lstrGroupSliderSQL + " VALUES(" + pstrCRFObjectID + "," + pstrVisitID + "," + pstrSectionID + "," + lintFieldID + ",'" + pstrVersionID + "','" + lstrCodeListName + "','" + pstrFieldValue + "')";

                        }
                        pobjDBHelper.ExecuteNonQuery(lstrGroupSliderSQL, pobjTrans);
                        pstrFieldValue = lstrCodeValue;
                    }
                }
            }
            catch (Exception exUpdateSliderFieldValue)
            {
                throw exUpdateSliderFieldValue;
            }
        }

        public void UpdateGroupingSliderFieldValue(string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string pstrColumnName, ref string pstrFieldValue, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                string lstrGroupSliderSQL = string.Empty;
                if (!pstrFieldValue.Equals(""))
                {
                    int lintFieldID = 0;
                    string lstrControlType = string.Empty;
                    string lstrCodeValue = string.Empty;
                    string lstrCodeListName = string.Empty;

                    lstrGroupSliderSQL = "SELECT FIELDID, CONTROLTYPE FROM ALLFIELDLIST WHERE SECTIONID = '" + pstrSectionID + "' AND FIELDNAME = '" + pstrColumnName + "' AND VERSIONID = " + pstrVersionID;
                    IDataReader drdrField = pobjDBHelper.ExecuteDataReader(lstrGroupSliderSQL, new DBParameterCollection(), pobjTrans);
                    while (drdrField.Read())
                    {
                        lintFieldID = Convert.ToInt32(drdrField["FIELDID"]);
                        lstrControlType = Convert.ToString(drdrField["CONTROLTYPE"]);
                    }
                    drdrField.Dispose();
                    drdrField = null;

                    lstrGroupSliderSQL = "SELECT CODEVALUE, CODELISTNAME FROM GROUPSLIDERDETAILS WHERE FIELDID = '" + lintFieldID + "' AND SECTIONID = '" + pstrSectionID + "' AND VERSIONID = '" + pstrVersionID + "' AND '" + pstrFieldValue + "' BETWEEN STARTRANGE  AND ENDRANGE";
                    IDataReader drdrFieldCode = pobjDBHelper.ExecuteDataReader(lstrGroupSliderSQL, new DBParameterCollection(), pobjTrans);
                    while (drdrFieldCode.Read())
                    {
                        lstrCodeValue = Convert.ToString(drdrFieldCode["CODEVALUE"]);
                        lstrCodeListName = Convert.ToString(drdrFieldCode["CODELISTNAME"]);
                    }
                    drdrFieldCode.Dispose();
                    drdrFieldCode = null;
                    lstrGroupSliderSQL = "SELECT COUNT(*) FROM GROUPSLIDERFIELDVALUE WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID + " AND FIELDID = " + lintFieldID + " AND VERSIONID = " + pstrVersionID;
                    int lintExist = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrGroupSliderSQL, pobjTrans));
                    if (lintExist > 0)
                    {
                        lstrGroupSliderSQL = "UPDATE GROUPSLIDERFIELDVALUE SET GLOBALUPDATEENTRY ";
                        lstrGroupSliderSQL = lstrGroupSliderSQL + " = '" + pstrFieldValue + "' WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID=" + pstrSectionID + " AND FIELDID=" + lintFieldID + " AND VERSIONID='" + pstrVersionID + "' AND CODELISTNAME='" + lstrCodeListName + "'";
                    }
                    else
                    {
                        lstrGroupSliderSQL = "INSERT INTO GROUPSLIDERFIELDVALUE(CRFOBJECTID,VISITID,SECTIONID,FIELDID,VERSIONID,CODELISTNAME,SELECTEDFIELDVALUE, SECONDPASSENTRY, GLOBALUPDATEENTRY) ";
                        lstrGroupSliderSQL = lstrGroupSliderSQL + " VALUES(" + pstrCRFObjectID + "," + pstrVisitID + "," + pstrSectionID + "," + lintFieldID + ",'" + pstrVersionID + "','" + lstrCodeListName + "','','','" + pstrFieldValue + "')";

                    }
                    pobjDBHelper.ExecuteNonQuery(lstrGroupSliderSQL, pobjTrans);
                    pstrFieldValue = lstrCodeValue;
                }
            }
            catch (Exception ExUpdateGroupingSliderFieldValue)
            {
                throw ExUpdateGroupingSliderFieldValue;
            }
        }

        public void UpdateGUGroupingSliderFieldValue(string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string pstrColumnName, ref string pstrFieldValue, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                string lstrGroupSliderSQL = string.Empty;
                if (!pstrFieldValue.Equals(""))
                {
                    int lintFieldID = 0;
                    string lstrControlType = string.Empty;
                    string lstrCodeValue = string.Empty;
                    string lstrCodeListName = string.Empty;

                    lstrGroupSliderSQL = "SELECT FIELDID, CONTROLTYPE FROM ALLFIELDLIST WHERE SECTIONID = '" + pstrSectionID + "' AND FIELDNAME = '" + pstrColumnName + "' AND VERSIONID = " + pstrVersionID;
                    IDataReader drdrField = pobjDBHelper.ExecuteDataReader(lstrGroupSliderSQL, new DBParameterCollection(), pobjTrans);
                    while (drdrField.Read())
                    {
                        lintFieldID = Convert.ToInt32(drdrField["FIELDID"]);
                        lstrControlType = Convert.ToString(drdrField["CONTROLTYPE"]);
                    }
                    drdrField.Dispose();
                    drdrField = null;

                    lstrGroupSliderSQL = "SELECT CODEVALUE, CODELISTNAME FROM GROUPSLIDERDETAILS WHERE FIELDID = '" + lintFieldID + "' AND SECTIONID = '" + pstrSectionID + "' AND VERSIONID = '" + pstrVersionID + "' AND '" + pstrFieldValue + "' BETWEEN STARTRANGE  AND ENDRANGE";
                    IDataReader drdrFieldCode = pobjDBHelper.ExecuteDataReader(lstrGroupSliderSQL, new DBParameterCollection(), pobjTrans);
                    while (drdrFieldCode.Read())
                    {
                        lstrCodeValue = Convert.ToString(drdrFieldCode["CODEVALUE"]);
                        lstrCodeListName = Convert.ToString(drdrFieldCode["CODELISTNAME"]);
                    }
                    drdrFieldCode.Dispose();
                    drdrFieldCode = null;
                    lstrGroupSliderSQL = "SELECT COUNT(*) FROM GROUPSLIDERFIELDVALUE WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID + " AND FIELDID = " + lintFieldID + " AND VERSIONID = " + pstrVersionID;
                    int lintExist = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrGroupSliderSQL, pobjTrans));
                    if (lintExist > 0)
                    {
                        lstrGroupSliderSQL = "UPDATE GROUPSLIDERFIELDVALUE SET SELECTEDFIELDVALUE = GLOBALUPDATEENTRY ";
                        lstrGroupSliderSQL = lstrGroupSliderSQL + " WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID=" + pstrSectionID + " AND FIELDID=" + lintFieldID + " AND VERSIONID='" + pstrVersionID + "' AND CODELISTNAME='" + lstrCodeListName + "'";
                    }
                    else
                    {
                        lstrGroupSliderSQL = "INSERT INTO GROUPSLIDERFIELDVALUE(CRFOBJECTID,VISITID,SECTIONID,FIELDID,VERSIONID,CODELISTNAME,SELECTEDFIELDVALUE, SECONDPASSENTRY, GLOBALUPDATEENTRY) ";
                        lstrGroupSliderSQL = lstrGroupSliderSQL + " VALUES(" + pstrCRFObjectID + "," + pstrVisitID + "," + pstrSectionID + "," + lintFieldID + ",'" + pstrVersionID + "','" + lstrCodeListName + "','','','" + pstrFieldValue + "')";

                    }
                    pobjDBHelper.ExecuteNonQuery(lstrGroupSliderSQL, pobjTrans);
                    //pstrFieldValue = lstrCodeValue;
                }
            }
            catch (Exception ExUpdateGroupingSliderFieldValue)
            {
                throw ExUpdateGroupingSliderFieldValue;
            }
        }

        /*
        -------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateAdjudicationSliderValue
        Description : To update adjudication  Data
        Author : Gowrishankar S
        Arguments : 
        Returns : 
        -------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public void UpdateAdjudicationSliderValue(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string pintFieldID, int pintSelectedOption, string pstrFieldValue, string pstrSliderValue)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                string lstrGroupSliderSQL = string.Empty;
                string lstrControlType = string.Empty;
                string lstrCodeValue = string.Empty;
                string lstrCodeListName = string.Empty;

                lstrGroupSliderSQL = "SELECT COUNT(*) FROM GROUPSLIDERFIELDVALUE WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID + " AND FIELDID = " + pintFieldID + " AND VERSIONID = " + pstrVersionID;
                int lintExist = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrGroupSliderSQL));
                if (lintExist > 0)
                {
                    lstrGroupSliderSQL = "UPDATE GROUPSLIDERFIELDVALUE SET ";
                    if (pintSelectedOption == 1)
                    {
                        lstrGroupSliderSQL = lstrGroupSliderSQL + " SECONDPASSENTRY  = SELECTEDFIELDVALUE ";
                    }
                    else if (pintSelectedOption == 2)
                    {
                        lstrGroupSliderSQL = lstrGroupSliderSQL + " SELECTEDFIELDVALUE = SECONDPASSENTRY ";
                    }
                    else if (pintSelectedOption == 3)
                    {
                        lstrGroupSliderSQL = lstrGroupSliderSQL + " SELECTEDFIELDVALUE = '" + pstrSliderValue + "', SECONDPASSENTRY = '" + pstrSliderValue + "' ";
                    }
                    lstrGroupSliderSQL = lstrGroupSliderSQL + " WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID=" + pstrSectionID + " AND FIELDID=" + pintFieldID + " AND VERSIONID='" + pstrVersionID + "'";
                }
                objDBHelper.ExecuteNonQuery(lstrGroupSliderSQL);
            }
            catch (Exception ExUpdateAdjudicationSliderValue)
            {
                throw ExUpdateAdjudicationSliderValue;
            }
        }

        public void UpdateFieldValue(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrDeviceType, string pstrCRFObjectID,
                                     string pstrVisitID, string pstrSectionID, string pstrFieldID,
                                     string pstrFieldName, string pstrMRRowID, string pstrVersionID, string pstrValue, string pstrComments,
                                     string pstrStatus, string pstrAuditTrailResource, string pstrMissingValue, string pstrMissingReason,
                                     DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                AuditTrails objAudit = new AuditTrails();
                string strSQL = string.Empty;
                string strMRTableName = string.Empty;
                string strMRTableID = string.Empty;
                string strOldValue = string.Empty;
                DataTable dtblOldValue = new DataTable();
                DataTable dtblOldMissingValue = new DataTable();
                string strSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, pstrSectionID, pstrVersionID);
                string strHeaderSectionName = string.Empty;
                string[] strarrFieldNames = pstrFieldName.Split(',');
                string[] strarrFieldIDs = pstrFieldID.Split(',');
                DerivedField objDerivedField = new DerivedField();
                CRFHandler objCRFHandler = new CRFHandler();
                CFRules objCFRules = new CFRules();
                bool blnCommitFlag = false;
                EventNotifier objEventNotify = new EventNotifier();
                string strDBColumnName = string.Empty;
                DataTable dtblSREField = new DataTable();
                string strTempSectionID = string.Empty;
                bool blnStatus = true;
                string strSiteType = string.Empty;
                Query objQuery = new Query();
                if (pobjDBHelper == null)
                {
                    blnCommitFlag = true;
                    pobjDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                }
                if (pobjTrans == null)
                {
                    IDbConnection objConn = pobjDBHelper.GetConnObject();
                    pobjTrans = objConn.BeginTransaction();
                }
                strSiteType = GetSiteType(pobjDBHelper, pstrCRFObjectID);
                if (Convert.ToInt32(pstrMRRowID) == 0)
                {
                    strTempSectionID = pstrSectionID;
                    if (Convert.ToInt32(pstrFieldID) > 700)
                    {
                        strTempSectionID = "0";
                    }
                    GetFieldInfoForFieldID(pstrTrialName, strTempSectionID, pstrVersionID, pstrFieldID, ref dtblSREField, pobjDBHelper, pobjTrans);
                    strDBColumnName = dtblSREField.Rows[0]["COLUMNNAME"].ToString();
                    if (Convert.ToInt32(pstrFieldID) > 700)
                    {
                        strHeaderSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, "0", pstrVersionID);
                        strSQL = "SELECT " + strDBColumnName + " FROM CRF_" + strHeaderSectionName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'" +
                                 " AND SECTIONID = " + pstrSectionID;
                    }
                    else
                        strSQL = "SELECT " + strDBColumnName + " FROM CRF_" + strSectionName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'";
                }
                else
                {
                    objSecMgmt.GetMRTableNameAndID(pstrTrialName, pstrSectionID, pstrVersionID, ref strMRTableName, ref strMRTableID);

                    //If Row not exist
                    strSQL = "SELECT COUNT(*) FROM " + strMRTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'  AND ROW_ID = " + pstrMRRowID;
                    int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                    if (intCount == 0)
                    {
                        strSQL = "INSERT INTO " + strMRTableName + " (CRFOBJECTID,VISITID,SECTIONID, DELETED,ROW_ID) VALUES (" + pstrCRFObjectID + "," + pstrVisitID + ", " + pstrSectionID + ",'N'," + pstrMRRowID + ") ";
                        pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                    }

                    strSQL = "SELECT " + pstrFieldName + " FROM " + strMRTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " +
                             " AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID='" + pstrMRRowID + "'";
                }


                IDataReader objIDataReader = pobjDBHelper.ExecuteDataReader(strSQL, new DBParameterCollection(), pobjTrans);
                dtblOldValue.Load(objIDataReader);
                objIDataReader.Close();
                
                if (Convert.ToInt32(pstrMRRowID) == 0)
                {
                    strDBColumnName = dtblSREField.Rows[0]["COLUMNNAME"].ToString();
                    string strTempValue = pstrValue == string.Empty ? "NULL" : "'" + pstrValue + "'";

                    //Update field level queries for change data without query page called
                    if (pstrAuditTrailResource == "RES_LBL_DATACHANGEWITHOUTQRY")
                    {
                        if (dtblOldValue.Rows.Count > 0)
                            if (Convert.ToString(dtblOldValue.Rows[0][strDBColumnName]) != strTempValue)
                                objQuery.UpdateFieldLevelQuery(pstrTrialName, pstrLanguage, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, "RES_MSG_QUERYCLOSEDDURINGDRESUBMIT", pstrComments, strSiteType, "RESUBMIT", pobjDBHelper, pobjTrans, ref blnStatus);
                    }
                    if (Convert.ToInt32(pstrFieldID) > 700)
                    {
                        WriteToLog("update 1");
                        strSQL = " UPDATE CRF_" + strHeaderSectionName + " SET " + strDBColumnName + "= " + strTempValue + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'" +
                                 " AND SECTIONID = " + pstrSectionID;
                        WriteToLog("update 1 execution :" + strSQL);
                        pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                    }
                    else
                    {
                        bool lblnSecondPass = false;
                        if (strSectionName.Contains("_PASS"))
                        {
                            lblnSecondPass = true;
                        }
                        if(pstrStatus!="A")
                            UpdateSliderFieldValue(pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, strDBColumnName, lblnSecondPass, ref pstrValue, pobjDBHelper, pobjTrans);
                        strTempValue = pstrValue == string.Empty ? "NULL" : "'" + pstrValue + "'";
                        string lstrTremFieldData = strDBColumnName + " = " + strTempValue.Replace("'","");
                        //Update change status in termvalue table - coding
                        objCRFHandler.UpdateChangeStatus(pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, "0", pobjDBHelper, pobjTrans, lstrTremFieldData);
                        WriteToLog("update 2 ");
                        strSQL = "UPDATE CRF_" + strSectionName + " SET " + strDBColumnName + "=  " + strTempValue + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'";
                        WriteToLog("update 2 execution :" + strSQL);
                        pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                        WriteToLog("update 3");
                        strSQL = "UPDATE CRF_" + strSectionName + "_PASS SET " + strDBColumnName + "=  " + strTempValue + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'";
                        WriteToLog("update 3 execution :" + strSQL);
                        pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);


                        //Check derived fields
                        bool blnIsDerived = objDerivedField.IsDerivedFieldFormulaSourceField(pstrTrialName, pstrFieldID, pstrSectionID, pstrVisitID, Convert.ToInt32(pstrMRRowID), pstrVersionID,
                                                                         pobjDBHelper, pobjTrans);
                        if (blnIsDerived)
                        {
                            objDerivedField.UpdateDerivedFieldValue(pstrTrialName, pstrFieldID, pstrSectionID, pstrVisitID, pstrVersionID, strSectionName, pstrValue, pstrLoginID, pstrCRFObjectID,
                                                                    Convert.ToInt32(pstrMRRowID), true, pstrLanguage, pobjDBHelper, pobjTrans);
                        }

                        //Check Conditional fields
                        bool lblnCFRules = objCFRules.ExecuteCFRules(pstrTrialName, pstrLoginID, pstrLanguage, Convert.ToInt32(pstrCRFObjectID), Convert.ToInt32(pstrVisitID),
                                                            Convert.ToInt32(pstrSectionID), Convert.ToInt32(pstrFieldID), Convert.ToInt32(pstrMRRowID),
                                                            strSectionName, Convert.ToInt32(pstrVersionID), pstrComments, string.Empty, pobjDBHelper, pobjTrans);
                        if (pstrMissingValue != string.Empty)
                        {
                            //Missing table
                            DataTable dtblSREMissingData = new DataTable();
                            dtblSREMissingData.Columns.Add("FIELDNAME");
                            dtblSREMissingData.Columns.Add("MISSINGVALUE");
                            dtblSREMissingData.Columns.Add("MISSINGREASON");
                            DataRow drow = dtblSREMissingData.NewRow();
                            drow[0] = pstrFieldName;
                            drow[1] = pstrMissingValue;
                            drow[2] = pstrMissingReason;
                            dtblSREMissingData.Rows.Add(drow);

                            //objCRFHandler.CreateMissingDataEntries(pstrCRFObjectID, pstrVisitID, pstrSectionID, dtblSREMissingData, null, dtblSREField, pobjDBHelper, pobjTrans);
                            objCRFHandler.CreateMissingDataEntries(pstrCRFObjectID, pstrVisitID, pstrSectionID, dtblSREMissingData, null, dtblSREField, "", pobjDBHelper, pobjTrans);
                        }
                    }
                }
                else
                {
                    for (int iter = 0; iter < strarrFieldNames.Length; iter++)
                    {
                        string strTempValue = pstrValue.Split('|')[iter] == string.Empty ? "NULL" : "'" + pstrValue.Split('|')[iter] + "'";

                       //Update field level queries for change data without query page called
                        if (pstrAuditTrailResource == "RES_LBL_DATACHANGEWITHOUTQRY")
                        {
                            if (dtblOldValue.Rows.Count > 0)
                                if (Convert.ToString(dtblOldValue.Rows[0][strarrFieldNames[iter]]) != strTempValue)
                                    objQuery.UpdateRowFieldLevelQuery(pstrTrialName, pstrLanguage, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrMRRowID, pstrFieldID, "RES_MSG_QUERYCLOSEDDURINGDRESUBMIT", pstrComments, strSiteType, pobjDBHelper, pobjTrans, ref blnStatus, 'F');

                        }
                        string lstrTremFieldData = strarrFieldNames[iter] + " = " + strTempValue.Replace("'","");
                        //Update change status in termvalue table - coding
                        objCRFHandler.UpdateChangeStatus(pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, pstrMRRowID, pobjDBHelper, pobjTrans, lstrTremFieldData);
                        strSQL = "UPDATE " + strMRTableName + " SET " + strarrFieldNames[iter] + "= " + strTempValue + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " +
                                 " AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID='" + pstrMRRowID + "'";
                        pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);

                        strSQL = "UPDATE " + strMRTableName + "_PASS SET " + strarrFieldNames[iter] + "= " + strTempValue + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " +
                                 " AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID='" + pstrMRRowID + "'";
                        pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);

                        //Check derived fields
                        bool blnIsDerived = objDerivedField.IsDerivedFieldFormulaSourceField(pstrTrialName, strarrFieldIDs[iter], pstrSectionID, pstrVisitID, Convert.ToInt32(pstrMRRowID), pstrVersionID,
                                                                    pobjDBHelper, pobjTrans);
                        if (blnIsDerived)
                        {
                            objDerivedField.UpdateDerivedFieldValue(pstrTrialName, strarrFieldIDs[iter], pstrSectionID, pstrVisitID, pstrVersionID, strSectionName, pstrValue, pstrLoginID, pstrCRFObjectID,
                                                                    Convert.ToInt32(pstrMRRowID), true, pstrLanguage, pobjDBHelper, pobjTrans);
                        }

                        //Check Conditional fields
                        bool lblnCFRules = objCFRules.ExecuteCFRules(pstrTrialName, pstrLoginID, pstrLanguage, Convert.ToInt32(pstrCRFObjectID), Convert.ToInt32(pstrVisitID),
                                                            Convert.ToInt32(pstrSectionID), Convert.ToInt32(strarrFieldIDs[iter]), Convert.ToInt32(pstrMRRowID),
                                                            strSectionName, Convert.ToInt32(pstrVersionID), pstrComments, string.Empty, pobjDBHelper, pobjTrans);

                        if (pstrMissingValue != string.Empty)
                        {
                            //Missing table
                            DataTable dtblMRSREMissingData = new DataTable();
                            dtblMRSREMissingData.Columns.Add("ROW_ID");
                            dtblMRSREMissingData.Columns.Add("FIELDID");
                            dtblMRSREMissingData.Columns.Add("FIELDNAME");
                            dtblMRSREMissingData.Columns.Add("MISSINGVALUE");
                            dtblMRSREMissingData.Columns.Add("MISSINGREASON");
                            DataRow drow = dtblMRSREMissingData.NewRow();
                            drow[0] = pstrMRRowID;
                            drow[1] = strarrFieldIDs[iter];                          
                            drow[2] = pstrFieldName;
                            drow[3] = pstrMissingValue;
                            drow[4] = pstrMissingReason;
                            dtblMRSREMissingData.Rows.Add(drow);

                            //objCRFHandler.CreateMissingDataEntries(pstrCRFObjectID, pstrVisitID, pstrSectionID, dtblSREMissingData, null, dtblSREField, pobjDBHelper, pobjTrans);
                            if (CRFHandler.GetMREASSREConfigurationData(pstrTrialName) == "YES" && pstrMRRowID !="0")
                                objCRFHandler.CreateMissingDataEntriesMRASSRE(pstrCRFObjectID, pstrVisitID, pstrSectionID, null, dtblMRSREMissingData, dtblSREField,pstrMRRowID, "", pobjDBHelper, pobjTrans);
                            else
                                objCRFHandler.CreateMissingDataEntries(pstrCRFObjectID, pstrVisitID, pstrSectionID, null, dtblMRSREMissingData, dtblSREField, "", pobjDBHelper, pobjTrans);
                        }
                    }
                }

                for(int iter=0;iter< strarrFieldIDs.Length;iter++)
                {
                    //Update CRFVisitFields status
                    strSQL = "UPDATE CRFVISITFIELDS SET STATUS='" + pstrStatus + "' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " +
                                 " AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + strarrFieldIDs[iter] + "' AND ROW_ID='" + pstrMRRowID + "'";
                    pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);

                    //if (Convert.ToInt32(pstrMRRowID) > 0)
                    //{
                    //    strOldValue = dtblOldValue.Rows[0][strarrFieldNames[iter]].ToString();
                    //}
                    string lstrTempOldValue = string.Empty;
                    if (dtblOldValue.Rows.Count>0)
                        lstrTempOldValue = Convert.ToString(dtblOldValue.Rows[0][strarrFieldNames[iter]]);
                    strOldValue = lstrTempOldValue == string.Empty ? "NULL" : lstrTempOldValue;

                    string lstrNewvalue = string.Empty;
                    if (pstrMissingValue != string.Empty)
                    {
                        lstrNewvalue = pstrMissingValue;
                    }
                     else
                    {
                        lstrNewvalue = pstrValue.Split('|')[iter];
                    }

                    objAudit.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, strarrFieldIDs[iter].ToString(), pstrMRRowID, pstrVersionID, pstrLoginID, "U", pstrDeviceType,
                                              lstrNewvalue, strOldValue, pstrAuditTrailResource, pstrComments, pobjDBHelper, pobjTrans);
                }

                if(blnCommitFlag)
                    pobjTrans.Commit();

                if (pstrStatus == "C") //Change data without query
                {
                    int intFlag = -1;
                    string strFieldID = string.Empty;
                    if (pstrMRRowID == string.Empty)
                    {
                        intFlag = 1;
                        strFieldID = pstrFieldID;
                    }
                    else
                    {
                        intFlag = 2;
                        strFieldID = pstrMRRowID;
                    }
                    //1000;EDITCHECKS;CRFOBJECTID;TRIALNAME;VISITID;SECTIONID;FIELDID;FLAG
                    string strQueueMessage = "1000;EDITCHECKS;" + pstrCRFObjectID + ";" + pstrTrialName + ";" + pstrVisitID + ";" + pstrSectionID + ";" + strFieldID + ";" + intFlag;
                    objEventNotify.PostMessage(pstrTrialName, QueueName.EventQueue, strQueueMessage);
                }

            }
            catch (Exception ExUpdateFieldValue)
            {
                throw ExUpdateFieldValue;
            }
        }
        private void WriteToLog(string logMessage)
        {

            StreamWriter logStreamWriter = null;
            try
            {
                logStreamWriter = File.AppendText("C:\\AccLog\\ResourceMgr.txt");
                logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), logMessage);
                logStreamWriter.Close();
            }
            catch (Exception)
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
            }

        }

        public void GetFieldNotes(string pstrTrialName, string pstrSectionID,string pstrCRFObjectID, ref DataTable dtFieldList)
        {

            string strSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                strSQL = @"SELECT DISTINCT A.FIELDID,A.SECTIONID,A.FIELDLABEL,A.FIELDNAME,A.COLUMNNAME,REPLACE(FIELDNOTES.NOTES,'$#%$',' ; ')  AS NOTES FROM ALLFIELDLIST A
                           LEFT OUTER JOIN FIELDNOTES ON FIELDNOTES.FIELDID = A.FIELDID
                           AND A.SECTIONID = FIELDNOTES.SECTIONID WHERE A.SECTIONID = " + pstrSectionID + " AND FIELDNOTES.CRFOBJECTID = " + pstrCRFObjectID;
                dtFieldList = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetFieldInfo)
            {
                AccLogHandler.LogException(pstrTrialName, exGetFieldInfo);
            }
        }

        public int GetHeaderStatus(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrPassEntered, string pstrVersionID)
        {
            int lintCount = 0;
            string lstrQuery = string.Empty;
            try
            {
                string lstrHeaderTableName = string.Empty;
                SectionManagement objSection = new SectionManagement();
                lstrHeaderTableName = objSection.GetSectionNameForSectionID(pstrTrialName, "0", pstrVersionID);
                if (pstrPassEntered.Trim() == "O" || pstrPassEntered.Trim() == "T")
                {
                    lstrHeaderTableName = lstrHeaderTableName + "_PASS";
                }
                lstrHeaderTableName = "CRF_" + lstrHeaderTableName;

                lstrQuery = "SELECT count(*) FROM " + lstrHeaderTableName + " WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
            }
            catch (Exception exGetFieldInfo)
            {
                AccLogHandler.LogException(pstrTrialName, exGetFieldInfo);

            }
            return lintCount;
        }


        public string GetSiteType(DBHelper pobjDBHelper, string pstrCRFObjectID)
        {
            string lstrSiteType = string.Empty;
            try
            {
                lstrSiteType = Convert.ToString(pobjDBHelper.ExecuteScalar("SELECT SITETYPE FROM CRFDATA JOIN SITE ON CRFDATA.SITEID=SITE.SITEID WHERE CRFOBJECTID=" + pstrCRFObjectID));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lstrSiteType;        
        }
    }
}
