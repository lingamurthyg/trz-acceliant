using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.EventHandler;
using System.Xml;
using System.IO;
namespace Acceliant.CoreLibrary
{
    public class ImportData
    {
        private string mstrFrom = string.Empty;
        // string strTrialName = string.Empty;
        private long mlVersionId = -1;
        private long mlImportJobID = -1;
        DBHelper mobjDBHelper = null;
        private string mstrError = string.Empty;
        private long mldateStatus = 0;
        private long mllineNumber = -1;
        private string mstrMRFieldName = string.Empty;
        private string mstrMRTableName = string.Empty;
        private string mstrrowlabel = string.Empty;
        private string mstrHeaderFields = string.Empty;
        private string mstrSiteIDValue = string.Empty;
        private string mstrSiteTypeValue = string.Empty;
        private string mstrFormFlow = string.Empty;
        private bool mbSubmit = true;
        ImportHelper mobjImp = null;
        SubmitHelper mobjSubmit = null;
        private long mlColId = -1;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        #region InsertImportMap
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : InsertImportMap
       Description : Method used to insert import map details
       Author : Raguvaran
       Arguments : pstrTrialName,pstrMapname,pstrMapDescription,pstrCreationDate,pstrFileType,pstrDelimiter,pstrStartrow,pstrVersionId,pstrSiteID,pstrSubjectID,pstrVisitID,pstrSectionID,pstrIntials,pstrScreenDate,pstrTaborSql
       Returns : boolean
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public bool InsertImportMap(string pstrTrialName, string pstrMapname, string pstrMapDescription, string pstrCreationDate, string pstrFileType, string pstrDelimiter, string pstrStartrow,
               string pstrVersionId, string pstrSiteID, string pstrSubjectID, string pstrVisitID, string pstrSectionID, string pstrIntials, string pstrScreenDate, string pstrTaborSql, DataTable pdtblSections, DataTable pdtblFieldlist, string pstrIsMrRow, string pstrFilename)
        {
            StringBuilder lstrQuery = new StringBuilder();
            mobjDBHelper = new DBHelper(pstrTrialName);
            IDbConnection ldconInsert = null;
            IDbTransaction ldtrInsert = null;
            int lintExeucteResult = 0;
            string lstridentity;
            string lstrVersionID = string.Empty;
            try
            {
                ldconInsert = mobjDBHelper.GetConnObject();
                ldtrInsert = ldconInsert.BeginTransaction();
                lstrVersionID = Convert.ToString(mobjDBHelper.ExecuteScalar("SELECT VERSIONID FROM DEPLOYEDFORMDTLS"));
                lstrQuery.Clear();
                lstrQuery.Length = 0;
                lstrQuery.Append("INSERT INTO IMPORTMAP(MAPNAME,MAPDESCRIPTION,CREATIONDATE,FILETYPE,DELIMITER,VERSIONID,SITEID,SUBJECTID,VISITID,SECTIONID,INITIALS,SCREENINGDATE,TABORSQL,ISMRROW,FILENAME) VALUES('");
                lstrQuery.Append(pstrMapname + "','");
                lstrQuery.Append(pstrMapDescription.Replace("'","''") + "','");
                lstrQuery.Append(pstrCreationDate + "','");
                lstrQuery.Append(pstrFileType + "','");
                lstrQuery.Append(pstrDelimiter + "','");
                lstrQuery.Append(pstrVersionId + "','");
                lstrQuery.Append(pstrSiteID + "','");
                lstrQuery.Append(pstrSubjectID + "','");
                lstrQuery.Append(pstrVisitID + "','");
                lstrQuery.Append(pstrSectionID + "','");
                lstrQuery.Append(pstrIntials + "','");
                lstrQuery.Append(pstrScreenDate + "','");
                lstrQuery.Append(pstrTaborSql + "','");
                lstrQuery.Append(pstrIsMrRow + "','");
                lstrQuery.Append(pstrFilename + "') SELECT SCOPE_IDENTITY()");
                lstridentity = mobjDBHelper.ExecuteScalar(lstrQuery.ToString(), ldtrInsert).ToString();
                for (int i = 0; i < pdtblSections.Rows.Count; i++)
                {
                    lstrQuery.Clear();
                    lstrQuery.Length = 0;
                    lstrQuery.Append("INSERT INTO IMPORTCOLUMNDETAILS(MAPID,VERSIONID,COLUMNID,COLUMNNAME,COULMNSTART,COLUMNEND) VALUES('");
                    lstrQuery.Append(lstridentity + "','");
                    lstrQuery.Append(pstrVersionId + "','");
                    lstrQuery.Append(pdtblSections.Rows[i]["HEADERID"].ToString() + "','");
                    lstrQuery.Append(pdtblSections.Rows[i]["HEADERNAME"].ToString() + "','");
                    lstrQuery.Append("0','0')");
                    lintExeucteResult = mobjDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrInsert);
                }
                for (int j = 0; j < pdtblFieldlist.Rows.Count; j++)
                {
                    lstrQuery.Clear();
                    lstrQuery.Length = 0;
                    lstrQuery.Append(" INSERT INTO IMPORTACCMAPFIELDS(MAPID,VERSIONID,ACCCOLUMN,COLUMNID,KEYFIELD,ALLOWMISSING,HEADER,ISMRCOLUMN) VALUES('");
                    lstrQuery.Append(lstridentity + "','");
                    lstrQuery.Append(pstrVersionId + "','");
                    //strQuery.Append("Table','");
                    lstrQuery.Append(pdtblFieldlist.Rows[j]["AccLabel"].ToString() + "','");
                    lstrQuery.Append(pdtblFieldlist.Rows[j]["ColumnID"].ToString() + "','");
                    lstrQuery.Append(pdtblFieldlist.Rows[j]["KeyFields"].ToString() + "','");
                    lstrQuery.Append(pdtblFieldlist.Rows[j]["AllowMissin"].ToString() + "','");
                    lstrQuery.Append("1','");
                    lstrQuery.Append(pdtblFieldlist.Rows[j]["MRColumn"].ToString() + "')");
                    lintExeucteResult = mobjDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrInsert);
                }
                ldtrInsert.Commit();
                ldtrInsert.Dispose();
                return true;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrTrialName, Ex);
                ldtrInsert.Rollback();
                return false;
            }
        }
        #endregion InsertImportMap
      
        #region GetImportMapList
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllImportMaplist
        Description : Method to Get All Import Map list Details
        Author : Raguvaran
        Arguments : pstrTrialName,ref pdtblMaplist
        Returns : Datatable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetAllImportMaplist(string pstrTrialName, int pintStartNum, int pintEndNum, ref DataTable pdtblMaplist, ref int intTotalRecords)
        {
            string lstrSQL = string.Empty;
            string lstrFlowSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
               // lstrSQL = "SELECT MAPID,MAPNAME,MAPDESCRIPTION,CREATIONDATE,FILETYPE,DELIMITER,STARTROW FROM IMPORTMAP";
                lstrSQL = "SELECT MAPID,MAPNAME,MAPDESCRIPTION,CREATIONDATE,FILETYPE,DELIMITER,STARTROW,Rank From (SELECT MAPID,MAPNAME,MAPDESCRIPTION,CREATIONDATE,FILETYPE,DELIMITER,STARTROW, row_number() over(Order BY MAPID ASC) as Rank FROM IMPORTMAP ) A ";
               if(pintStartNum!=0 && pintEndNum!=0)
                    lstrSQL=lstrSQL + "WHERE RANK BETWEEN " + pintStartNum + " AND "+pintEndNum+" Order By Rank ASC";
                   pdtblMaplist = objDBHelper.FillDataTable(lstrSQL);
                   lstrSQL = string.Empty;
                   lstrSQL = "SELECT Count(MAPID) FROM IMPORTMAP";
                   intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }
        #endregion GetImportMapList
      
        #region GetMapList
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetMapList
        Description :Method to Get Import Map list Details using MapID
        Author : Raguvaran
        Arguments : pstrTrialName,pstrMapID,ref pdtblMaplist
        Returns : Dataset
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetMapList(string pstrTrialName, string pstrMapID, ref DataSet pdtblMaplist)
        {
            string lstrSQL = string.Empty;
            string lstrFlowSQL = string.Empty;
            try
            {
                mobjDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                lstrSQL = "SELECT MAPID,MAPNAME,MAPDESCRIPTION,CREATIONDATE,FILETYPE,DELIMITER,STARTROW,IM.VERSIONID,SITEID,SUBJECTID,VISITID,IM.SECTIONID,INITIALS,SCREENINGDATE,TABORSQL,SL.SECTIONNAME,ISMRROW,FILENAME,DF.FORMFLOWAPPLICABLE FROM IMPORTMAP IM left join ALLSECTIONLIST SL on IM.SECTIONID=SL.SECTIONID,DeployedFormDtls DF WHERE MAPID='" + pstrMapID + "'; ";
                //  strSQL = "SELECT MAPID,MAPNAME,MAPDESCRIPTION,CREATIONDATE,FILETYPE,DELIMITER,STARTROW,VERSIONID,SITEID,SUBJECTID,VISITID,SECTIONID,INITIALS,SCREENINGDATE,TABORSQL FROM IMPORTMAP WHERE MAPID='" + pstrMapID + "'; ";
                lstrSQL = lstrSQL + "SELECT ACCCOLUMN as AccLabel,COLUMNNAME,IC.COLUMNID as ColumnID,ALLOWMISSING as AllowMissin,KEYFIELD as KeyFields,ISMRCOLUMN FROM IMPORTACCMAPFIELDS IM left join IMPORTCOLUMNDETAILS IC on IM.ColumnID=IC.ColumnID WHERE IM.MAPID='" + pstrMapID + "' and IM.MAPID=IC.MAPID; ";
                lstrSQL = lstrSQL + "SELECT COLUMNID as HEADERID,COLUMNNAME as HEADERNAME FROM IMPORTCOLUMNDETAILS WHERE MAPID='" + pstrMapID + "'; ";
                pdtblMaplist = mobjDBHelper.FillDataSet(lstrSQL);
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }
        #endregion GetMapList
        #region GetScheduleMapList
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetScheduleMapList
        Description :Method to Get scheduled Map list Details
        Author : Raguvaran
        Arguments : pstrTrialName,ref pdtblMaplist
        Returns : Dataset
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetScheduleMapList(string pstrTrialName, ref DataSet pdtblMaplist)
        {
            string lstrSQL = string.Empty;
            try
            {
                mobjDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                lstrSQL = "SELECT ImportID,MAPID,FileName,StartDate,SUBSTRING(CONVERT(VARCHAR,TimeStamp,108),1,5)IMPORTRUNTIME,ScheduleFreq,ScheduleMode,ScheduleDays,ScheduleDateCount,LoginID,Language From ImportSchedulesInfo";
                pdtblMaplist = mobjDBHelper.FillDataSet(lstrSQL);
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }
        #endregion
        #region UpdateImportMap
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateImportMap
        Description :Method to update import map list details.
        Author : Raguvaran
        Arguments : pstrTrialName,pstrMapname,pstrMapDescription,pstrCreationDate,pstrVersionId,pstrSiteID,pstrSubjectID,pstrVisitID,pstrSectionID,pstrIntials,pstrScreenDate,pstrMapID,ref pdtblFieldlist
        Returns : Boolean
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateImportMap(string pstrTrialName, string pstrMapname, string pstrMapDescription, string pstrCreationDate, string pstrVersionId, string pstrSiteID, string pstrSubjectID, string pstrVisitID, string pstrSectionID, string pstrIntials, string pstrScreenDate, string pstrMapID, DataTable pdtblFieldlist)
        {
            string lstrSQL = string.Empty;
            StringBuilder lstrQuery = new StringBuilder();
            DBHelper lobjDBHelper = new DBHelper(pstrTrialName);
            IDbConnection ldconInsert = null;
            IDbTransaction ldtrInsert = null;
            int lintExeucteResult = 0;
            try
            {
                ldconInsert = lobjDBHelper.GetConnObject();
                ldtrInsert = ldconInsert.BeginTransaction();
                lstrSQL = "UPDATE IMPORTMAP SET MAPNAME='" + pstrMapname + "',MAPDESCRIPTION='" + pstrMapDescription + "',CREATIONDATE='" + pstrCreationDate + "',SITEID='" + pstrSiteID + "',SUBJECTID='" + pstrSubjectID + "',SECTIONID='" + pstrSectionID + "',INITIALS='" + pstrIntials + "',SCREENINGDATE='" + pstrScreenDate + "' WHERE MAPID='" + pstrMapID + "'";
                lintExeucteResult = lobjDBHelper.ExecuteNonQuery(lstrSQL, ldtrInsert);
                lstrSQL = "DELETE FROM IMPORTACCMAPFIELDS WHERE MAPID='" + pstrMapID + "'";
                lintExeucteResult = lobjDBHelper.ExecuteNonQuery(lstrSQL, ldtrInsert);
                for (int j = 0; j < pdtblFieldlist.Rows.Count; j++)
                {
                    lstrQuery.Clear();
                    lstrQuery.Length = 0;
                    lstrQuery.Append("INSERT INTO IMPORTACCMAPFIELDS(MAPID,VERSIONID,ACCCOLUMN,COLUMNID,KEYFIELD,ALLOWMISSING,HEADER,ISMRCOLUMN) VALUES('");
                    lstrQuery.Append(pstrMapID + "','");
                    lstrQuery.Append(pstrVersionId + "','");
                    //strQuery.Append("Table','");
                    lstrQuery.Append(pdtblFieldlist.Rows[j]["AccLabel"].ToString() + "','");
                    lstrQuery.Append(pdtblFieldlist.Rows[j]["ColumnID"].ToString() + "','");
                    lstrQuery.Append(pdtblFieldlist.Rows[j]["KeyFields"].ToString() + "','");
                    lstrQuery.Append(pdtblFieldlist.Rows[j]["AllowMissin"].ToString() + "','");
                    lstrQuery.Append("1','");
                    lstrQuery.Append(pdtblFieldlist.Rows[j]["MRColumn"].ToString() + "')");
                    lintExeucteResult = lobjDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrInsert);
                }
                ldtrInsert.Commit();
                ldtrInsert.Dispose();
                return true;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrTrialName, Ex);
                ldtrInsert.Rollback();
                return false;
            }

        }
        #endregion

        #region DeleteImportMap
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteImportMap
        Description :Method to Delete import map list details.
        Author : Raguvaran
        Arguments : pstrTrialName,pstrMapID
        Returns : Boolean
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool DeleteImportMap(string pstrTrialName, string pstrMapID)
        {
            string lstrSQL = string.Empty;
            DBHelper lobjDBHelper = new DBHelper(pstrTrialName);
            IDbConnection ldconInsert = null;
            IDbTransaction ldtrInsert = null;
            int lintExeucteResult = 0;
            try
            {
                ldconInsert = lobjDBHelper.GetConnObject();
                ldtrInsert = ldconInsert.BeginTransaction();
                lstrSQL = "DELETE FROM IMPORTMAP WHERE MAPID='" + pstrMapID + "';DELETE FROM IMPORTACCMAPFIELDS WHERE MAPID='" + pstrMapID + "';DELETE FROM IMPORTCOLUMNDETAILS WHERE MAPID='" + pstrMapID + "'";
                lintExeucteResult = lobjDBHelper.ExecuteNonQuery(lstrSQL, ldtrInsert);
                ldtrInsert.Commit();
                ldtrInsert.Dispose();
                return true;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrTrialName, Ex);
                ldtrInsert.Rollback();
                return false;
            }
        }
        #endregion
        #region DeleteImportSchedule
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteImportMapSchedule
        Description :Method to Delete import map Schedule details.
        Author : Raguvaran
        Arguments : pstrTrialName,pstrImportID
        Returns : Boolean
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool DeleteImportMapSchedule(string pstrTrialName, string pstrImportID)
        {
            string lstrSQL = string.Empty;
            DBHelper lobjDBHelper = new DBHelper(pstrTrialName);
            IDbConnection ldconInsert = null;
            IDbTransaction ldtrInsert = null;
            int lintExeucteResult = 0;
            try
            {
                ldconInsert = lobjDBHelper.GetConnObject();
                ldtrInsert = ldconInsert.BeginTransaction();
                lstrSQL = "DELETE FROM ImportSchedulesInfo WHERE ImportID='" + pstrImportID + "'";
                lintExeucteResult = lobjDBHelper.ExecuteNonQuery(lstrSQL, ldtrInsert);
                ldtrInsert.Commit();
                ldtrInsert.Dispose();
                return true;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrTrialName, Ex);
                ldtrInsert.Rollback();
                return false;
            }
        }
        #endregion
        #region GetImportMapPath
        /*
        --------------------------------------------------------------------
        Function Name    : GetImportMapPath
        Description      : Method to Get the Import Map Path
        Author           : Raguvaran
        Arguments        : pstrTrialName,ref pstrImportMapPath
        Returns          : void
        --------------------------------------------------------------------
        */
        public void GetImportMapPath(string pstrTrialName, ref string pstrImportMapPath)
        {
            string lstrBasePath = string.Empty;
            try
            {
                CTAdmin lobjAdmin = new CTAdmin();
                lstrBasePath = lobjAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                lstrBasePath = lstrBasePath + pstrTrialName + "\\ImportData";
                pstrImportMapPath = lstrBasePath;
            }
            catch (Exception ExGetXMLDeploymentPath)
            {
                pstrImportMapPath = "";
                AccLogHandler.LogException(pstrTrialName, ExGetXMLDeploymentPath);
            }
         }
        #endregion
        #region CreateSchedule
        /*
        --------------------------------------------------------------------
        Function Name    : InsertImportSchedule
        Description      : Method to insert import schedule details
        Author           : Raguvaran
        Arguments        : pstrTrialName,pstrMapID,pstrFilename,pstrStartDate,pstrTimestamp,pstrScheduleFreq,pstrScheduleMode,pstrScheduleDays,pstrScheduleDateCount,pstrLanguage
        Returns          : Boolean
        --------------------------------------------------------------------
        */
        public bool InsertImportSchedule(string pstrTrialName, string pstrMapID, string pstrFilename, string pstrStartDate, string pstrTimestamp, string pstrScheduleFreq, string pstrScheduleMode, string pstrScheduleDays, string pstrScheduleDateCount, string pstrLoginid, string pstrLanguage)
        {
            StringBuilder lstrQuery = new StringBuilder();
            DBHelper lobjDBHelper = new DBHelper(pstrTrialName);
            IDbConnection ldconInsert = null;
            IDbTransaction ldtrInsert = null;
            int lintExeucteResult = 0;
            try
            {
                ldconInsert = lobjDBHelper.GetConnObject();
                ldtrInsert = ldconInsert.BeginTransaction();
                lstrQuery.Clear();
                lstrQuery.Length = 0;
                lstrQuery.Append("INSERT INTO ImportSchedulesInfo (MAPID,FileName,StartDate,TimeStamp,ScheduleFreq,ScheduleMode,ScheduleDays,ScheduleDateCount,LoginID,Language,IsDeleted) VALUES('");
                lstrQuery.Append(pstrMapID + "','");
                lstrQuery.Append(pstrFilename + "',");
                //  strQuery.Append(pstrStartDate + "','");
                lstrQuery.Append("CONVERT(datetime,'" + pstrStartDate + "'),");
                // strQuery.Append(pstrTimestamp + "','");
                //  strQuery.Append("CONVERT(datetime,'" + pstrTimestamp + "'),'");
                lstrQuery.Append("CONVERT(VarChar(10), '" + pstrTimestamp + "', 114 ),'");
                lstrQuery.Append(pstrScheduleFreq + "','");
                lstrQuery.Append(pstrScheduleMode + "','");
                lstrQuery.Append(pstrScheduleDays + "','");
                lstrQuery.Append(pstrScheduleDateCount + "','");
                lstrQuery.Append(pstrLoginid + "','");
                lstrQuery.Append(pstrLanguage + "','");
                lstrQuery.Append("0')");
                lintExeucteResult = lobjDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrInsert);
                ldtrInsert.Commit();
                ldtrInsert.Dispose();
                return true;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrTrialName, Ex);
                ldtrInsert.Rollback();
                return false;
            }
        }
        #endregion
        #region EditSchedule
        /*
        --------------------------------------------------------------------
        Function Name    : UpdateImportSchedule
        Description      : Method to update import schedule details
        Author           : Raguvaran
        Arguments        : pstrTrialName,pstrMapID,pstrFilename,pstrStartDate,pstrTimestamp,pstrScheduleFreq,pstrScheduleMode,pstrScheduleDays,pstrScheduleDateCount,pstrLanguage
        Returns          : Boolean
        --------------------------------------------------------------------
        */
        public bool UpdateImportSchedule(string pstrTrialName, string pstrMapID, string pstrFilename, string pstrStartDate, string pstrTimestamp, string pstrScheduleFreq, string pstrScheduleMode, string pstrScheduleDays, string pstrScheduleDateCount, string pstrLoginid, string pstrLanguage, string pstrImportID)
        {
            StringBuilder lstrQuery = new StringBuilder();
            DBHelper lobjDBHelper = new DBHelper(pstrTrialName);
            IDbConnection ldconInsert = null;
            IDbTransaction ldtrInsert = null;
            int lintExeucteResult = 0;
            try
            {
                ldconInsert = lobjDBHelper.GetConnObject();
                ldtrInsert = ldconInsert.BeginTransaction();
                lstrQuery.Clear();
                lstrQuery.Length = 0;
                lstrQuery.Append("UPDATE ImportSchedulesInfo SET MAPID='" + pstrMapID + "',FileName='" + pstrFilename + "',StartDate='" + pstrStartDate + "',TimeStamp=CONVERT(VarChar(10), '" + pstrTimestamp + "', 114 ),ScheduleFreq='" + pstrScheduleFreq + "',ScheduleMode='" + pstrScheduleMode + "',ScheduleDays='" + pstrScheduleDays + "',ScheduleDateCount='" + pstrScheduleDateCount + "',LoginID='" + pstrLoginid + "',Language='" + pstrLanguage + "' WHERE ImportID='" + pstrImportID + "'");
                lintExeucteResult = lobjDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrInsert);
                ldtrInsert.Commit();
                ldtrInsert.Dispose();
                return true;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrTrialName, Ex);
                ldtrInsert.Rollback();
                return false;
            }
        }
        #endregion
        #region GetImportSchedule
        /*
        --------------------------------------------------------------------
        Function Name    : GetImportProcessSchedule
        Description      : Method to get import schedule details
        Author           : Raguvaran
        Arguments        : pstrTrialName
        Returns          : Void
        --------------------------------------------------------------------
        */
        public void GetImportProcessSchedule(string pstrTrialName)
        {
            string lstrSelectQuery = string.Empty;
            DataTable ldtblScheduleList = null;
            DBHelper lobjDBHelper = null;
            DataSet ldtblMaplist = null;
            string lstrMultiVisitMap = string.Empty;
            string lstrCurrentDay = string.Empty;
            string lstrcurrentDate = string.Empty;
            string lstrDataCount = string.Empty;
            bool lblnDayMatch = false;
            string lstrReportFreq = string.Empty;
            string lstrDate = DateTime.Now.ToString();
            DateTime ldteValue = (Convert.ToDateTime(lstrDate.ToString()));
            lstrCurrentDay = ldteValue.DayOfWeek.ToString();
            lstrcurrentDate = ldteValue.Day.ToString();
            VisitManagement lobjVisits = null;
            DataTable ldtblvisit = new DataTable();
            DataTable ldtblvisitnames = null;
            DataView ldvvisits = null;
            try
            {
                lobjDBHelper = new DBHelper(pstrTrialName);
                ldtblMaplist = new DataSet();
                lobjVisits = new VisitManagement();
                lstrSelectQuery = "SELECT ImportID,MAPID,FileName,StartDate,SUBSTRING(CONVERT(VARCHAR,TimeStamp,108),1,5)IMPORTRUNTIME,ScheduleFreq,ScheduleMode,ScheduleDays,ScheduleDateCount,LoginID,Language From ImportSchedulesInfo where TimeStamp<= CONVERT(DATETIME,'" + DateTime.UtcNow + "')";
                ldtblScheduleList = lobjDBHelper.FillDataTable(lstrSelectQuery);
                if (ldtblScheduleList.Rows.Count > 0)
                {
                    foreach (DataRow drow in ldtblScheduleList.Rows)
                    {
                        if (GetTimeForImportSchedule(pstrTrialName, drow["IMPORTRUNTIME"].ToString()))
                        {
                            lstrReportFreq = drow["IMPORTRUNTIME"].ToString();
                            lstrDataCount = drow["ScheduleDateCount"].ToString();
                            if (lstrReportFreq == "0")
                            {
                                lblnDayMatch = true;
                            }
                            else if (lstrReportFreq == "1")
                            {
                                string[] lstrWeekDays = drow["ScheduleDays"].ToString().Split(',');
                                string[] lstrarrWeekDay = { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };

                                for (int i = 0; i < lstrWeekDays.Length; i++)
                                {
                                    if (lstrarrWeekDay[Convert.ToInt32(lstrWeekDays[i])] == lstrCurrentDay)
                                    {
                                        lblnDayMatch = true;
                                        break;
                                    }
                                }
                            }
                            else if (lstrReportFreq == "2")
                            {
                                if (lstrDataCount == lstrcurrentDate)
                                    lblnDayMatch = true;
                            }
                            if (lblnDayMatch == true)
                            {
                                GetMapList(pstrTrialName, drow["MAPID"].ToString(), ref ldtblMaplist);
                                lobjVisits.GetAllVisitSection(pstrTrialName, ref ldtblvisit);
                                ldvvisits = new DataView(ldtblvisit);
                                ldtblvisitnames = ldvvisits.ToTable(true, "VISITNAME", "VISITID");
                               // lstrMultiVisitMap = "2;VISIT1#0;VISIT2#1;";
                                lstrMultiVisitMap = ldtblvisitnames.Rows.Count.ToString() + ";";
                                for (int i = 0; i < ldtblvisitnames.Rows.Count; i++)
                                {
                                    //lstrMultiVisitMap = "2;VISIT1#0;VISIT2#1;";
                                    lstrMultiVisitMap = lstrMultiVisitMap + ldtblvisitnames.Rows[i]["VISITNAME"].ToString() + "#" + i + ";";
                                }
                                if (ldtblMaplist.Tables[0].Rows.Count > 0)
                                {
                                    if (ldtblMaplist.Tables[0].Rows[0]["ISMRROW"].ToString() == "True")
                                    {
                                        ImportDataVerification(pstrTrialName, ldtblMaplist.Tables[0].Rows[0]["SITEID"].ToString(), ldtblMaplist.Tables[0].Rows[0]["SUBJECTID"].ToString(), ldtblMaplist.Tables[0].Rows[0]["VISITID"].ToString(), ldtblMaplist.Tables[0].Rows[0]["SECTIONID"].ToString(), ldtblMaplist.Tables[0].Rows[0]["SECTIONNAME"].ToString(), drow["FileName"].ToString(), ldtblMaplist.Tables[0].Rows[0]["DELIMITER"].ToString(), lstrMultiVisitMap, "YES", ldtblMaplist.Tables[1].Rows.Count, "", ldtblMaplist.Tables[0].Rows[0]["FORMFLOWAPPLICABLE"].ToString(), drow["LoginID"].ToString(), ldtblMaplist.Tables[1], ldtblMaplist.Tables[0].Rows[0]["MAPNAME"].ToString(), ldtblMaplist.Tables[0].Rows[0]["INITIALS"].ToString(), ldtblMaplist.Tables[0].Rows[0]["SCREENINGDATE"].ToString());
                                    }
                                    else
                                    {
                                        ImportDataVerification(pstrTrialName, ldtblMaplist.Tables[0].Rows[0]["SITEID"].ToString(), ldtblMaplist.Tables[0].Rows[0]["SUBJECTID"].ToString(), ldtblMaplist.Tables[0].Rows[0]["VISITID"].ToString(), ldtblMaplist.Tables[0].Rows[0]["SECTIONID"].ToString(), ldtblMaplist.Tables[0].Rows[0]["SECTIONNAME"].ToString(), drow["FileName"].ToString(), ldtblMaplist.Tables[0].Rows[0]["DELIMITER"].ToString(), lstrMultiVisitMap, "NO", -1, "", ldtblMaplist.Tables[0].Rows[0]["FORMFLOWAPPLICABLE"].ToString(), drow["LoginID"].ToString(), ldtblMaplist.Tables[1], ldtblMaplist.Tables[0].Rows[0]["MAPNAME"].ToString(), ldtblMaplist.Tables[0].Rows[0]["INITIALS"].ToString(), ldtblMaplist.Tables[0].Rows[0]["SCREENINGDATE"].ToString());
                                    }
                                }
                            }

                        }
                        lblnDayMatch = false;
                    }
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrTrialName, Ex);
            }
        }
        #endregion

        #region GetTimeForImportSchedule
        /*
         -----------------------------------------------------------------------------
         Function Name : GetTimeForImportSchedule() 
         Description   : Checks the time for Import Schedule
         Author        : Ragu
         Arguments     : pstrTrialName,pstrRuntime
         Returns       : bool
         -----------------------------------------------------------------------------
         */

        private bool GetTimeForImportSchedule(string pstrTrialName, string pstrRuntime)
        {
            string[] lstrSplitReportTime = null;
            string[] lstrSplitCurrentTime = null;
            string lstrCurrentTime = string.Empty;
            int lintHour = 0;
            int lintMin = 0;
            int lintActualHour = 0;
            int lintActualMin = 0;
            double ldblDifftime = 0.0;
            DateTime ldteGetTodayDate;
            try
            {
                string lstrUTCDateTime = TimeZoneUtility.GetUTC();
                ldteGetTodayDate = Convert.ToDateTime(lstrUTCDateTime);

                lstrCurrentTime = ldteGetTodayDate.ToString("HH:mm");
                lstrSplitCurrentTime = lstrCurrentTime.Split(':');
                lintActualHour = Convert.ToInt32(lstrSplitCurrentTime[0]);
                lintActualMin = Convert.ToInt32(lstrSplitCurrentTime[1]);

                lstrSplitReportTime = pstrRuntime.Split(':');
                lintHour = Convert.ToInt32(lstrSplitReportTime[0]);
                lintMin = Convert.ToInt32(lstrSplitReportTime[1]);

                ldblDifftime = ((lintActualHour * 60) + lintActualMin) - ((lintHour * 60) + lintMin);
                if (Math.Abs(ldblDifftime) <= 5)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
                throw ex;
            }
        }

        #endregion

        #region Verification of Import data
        /*
         -----------------------------------------------------------------------------
         Function Name : ImportDataVerification 
         Description   : Method to process the import data verfication and submit
         Author        : Ragu
         Arguments     : pstrTrialName,pstrSiteID,pstrSubjectID,pstrVisitname,pstrSectionID,pstrSectionname,pstrfilename,pstrDelimiter,pstrMultivisitMap,pstrIsMR,pMRROW,pstrHeaderName,pstrFormFlow,pdtblMaplist,pstrMapname
         Returns       : void
         -----------------------------------------------------------------------------
         */
        public void ImportDataVerification(string pstrTrialname, string pstrSiteID, string pstrSubjectID, string pstrVisitname, string pstrSectionID, string pstrSectionname, string pstrfilename, string pstrDelimiter, string pstrMultivisitMap, string pstrIsMR, int pMRROW, string pstrHeaderName, string pstrFormFlow, string pstrloginID, DataTable pdtblMaplist, string pstrMapname,string pstrInitials,string pstrScreeningdate)
        {
            string lstrMRMapfields = string.Empty;
          //  string lstrMultiVisitMap = string.Empty;
            string lstrMapFields = string.Empty;
           
            try
            {
            
                VerifyImportData(pstrTrialname, pstrSiteID, pstrSubjectID, pstrVisitname, pstrSectionID, pstrSectionname, pstrfilename, pstrDelimiter, pstrMultivisitMap, pstrIsMR, pMRROW, pstrHeaderName, pstrFormFlow, pstrloginID);
                lstrMapFields = pstrMapname + ";";
                
         //       lstrMultiVisitMap = "2;VISIT1#0;VISIT2#1;";
                if (pstrIsMR == "YES")
                {
                    for (int i = 2; i < pdtblMaplist.Rows.Count; i++)
                    {
                        if (pdtblMaplist.Rows[i]["ISMRCOLUMN"].ToString() != "True")
                        {
                            lstrMapFields = lstrMapFields + pdtblMaplist.Rows[i]["ColumnID"].ToString() + "#" + pdtblMaplist.Rows[i]["AccLabel"].ToString() + "#1;";
                        }
                    }
                    for (int i = 0; i < pdtblMaplist.Rows.Count; i++)
                    {
                        if (pdtblMaplist.Rows[i]["ISMRCOLUMN"].ToString() == "True")
                        {
                            //  strMRMapfields = "3#MRETABLE1#1#DRUGNAME#22;8#MRETABLE1#1#RACE#22;9#MRETABLE1#1#TRIALTYPE#22;7#MRETABLE1#1#GENDER#22;";
                            lstrMRMapfields = lstrMRMapfields + pdtblMaplist.Rows[i]["ColumnID"].ToString() + "#MRETABLE1#1#" + pdtblMaplist.Rows[i]["AccLabel"].ToString() + "#" + pdtblMaplist.Rows.Count + ";";
                        }
                    }
                    SubmitImportData(pstrTrialname, pstrSiteID, pstrSubjectID, pstrVisitname, pstrSectionID, pstrSectionname, pstrfilename, pstrDelimiter, pstrMultivisitMap, pstrIsMR, pMRROW, lstrMapFields, lstrMRMapfields, pstrHeaderName, pstrFormFlow,Convert.ToInt64(pstrInitials),Convert.ToInt64(pstrScreeningdate), pstrloginID);
                }
                else
                {
                    for (int i = 0; i < pdtblMaplist.Rows.Count; i++)
                    {
                        if (pdtblMaplist.Rows[i]["ISMRCOLUMN"].ToString() != "True")
                        {
                            lstrMapFields = lstrMapFields + pdtblMaplist.Rows[i]["ColumnID"].ToString() + "#" + pdtblMaplist.Rows[i]["AccLabel"].ToString() + "#1;";
                        }
                    }
                    SubmitImportData(pstrTrialname, pstrSiteID, pstrSubjectID, pstrVisitname, pstrSectionID, pstrSectionname, pstrfilename, pstrDelimiter, pstrMultivisitMap, pstrIsMR, -1, lstrMapFields, lstrMRMapfields, pstrHeaderName, pstrFormFlow, Convert.ToInt64(pstrInitials), Convert.ToInt64(pstrScreeningdate), pstrloginID);
                }

            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrTrialname, Ex);
            }
        }
        /*
       ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------
       Function Name    : VerifyImportData
       Description      : This method used to Verify the Importing Flat File Content
       Author           : Balamurugan Velu
       Arguments        : pstrTrialName, pstrSiteID, pstrSubjectCol, pstrVisitCol,pstrSectionCol,pstrSectionName,pstrFileName,pstrDelimiter,pstrMultiVisitMap, pstrIsMR,pstrMRROW, pstrHeaderName, pstrFormFlow
       Returns          : bool
       ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------
       */
        public void VerifyImportData(string pstrTrialName, string pstrSiteID, string pstrSubjectCol, string pstrVisitCol, string pstrSectionCol, string pstrSectionName, string pstrFileName, string pstrDelimiter, string pstrMultiVisitMap, string pstrIsMR, int pstrMRROW, string pstrHeaderName, string pstrFormFlow, string pstrloginID)
        {

            string lstrImportMapPath = string.Empty;
            StringHelper lobjStr = new StringHelper();
            try
            {
                mobjImp = new ImportHelper(pstrTrialName, pstrloginID);
                bool lbMultiVisit = false;
                long lVisitIndex = -1;
                if (pstrMultiVisitMap != "")
                {
                    lbMultiVisit = true;
                    string lstrVisitIndex = lobjStr.GetSubStrByToken(ref pstrMultiVisitMap, ";");
                    if (lstrVisitIndex != "")
                        lVisitIndex = Convert.ToInt64(lstrVisitIndex);
                }
                long llLineCount = 0;
                mobjImp.GetImportMapPath(pstrTrialName, ref lstrImportMapPath);
                string strFilePath = lstrImportMapPath + "\\" + pstrFileName;
                mlVersionId = Convert.ToInt64(lobjStr.GetSubstrBWChars(pstrFileName, "", "_"));
                mlImportJobID = Convert.ToInt64(lobjStr.GetSubstrBWChars(pstrFileName, "_", "_"));
                //mlVersionId = 1;
                //mlImportJobID = 1;
                SortedList<string, int> lsortedMultiVisit = new SortedList<string, int>();
                bool lbMulti = lobjStr.PairSortedList(ref lsortedMultiVisit, pstrMultiVisitMap, ";");
                string lstrVerifypath = lstrImportMapPath + "\\" + pstrFileName.Replace(".", "_VerifyLog.");
                string lstrVerifyfailpath = lstrImportMapPath + "\\" + pstrFileName.Replace(".", "_VerifyLog_FAILED.");
                File.Create(lstrVerifypath).Dispose();
                File.Create(lstrVerifyfailpath).Dispose();
                string lstrResponse = "";
                #region Parsing the Flat File
                foreach (string line in File.ReadAllLines(strFilePath).Skip(1))
                {
                    string lstrFollowupVisit = string.Empty;
                    long lTempColIndex = 0;
                    int lFileIndex;
                    int llRowIndex = 0;
                    long llColValueCount = 0;
                    if (lbMultiVisit)
                        lTempColIndex++;
                    string lstrSecIDValue = string.Empty;
                    string lstrSubIDValue = string.Empty;
                    string lstrVisitIDValue = string.Empty;
                    string lstrSiteNameValue = string.Empty;
                    string lstrRowIDValue = string.Empty;
                    if (pstrMRROW != -1)
                    {
                        lTempColIndex++;
                        lstrRowIDValue = pstrMRROW.ToString();
                    }
                    lstrSecIDValue = pstrSectionCol.ToString();
                    lstrVisitIDValue = pstrVisitCol.ToString();
                    llLineCount++;
                    string lstrFileHeader = line;
                    while (true)
                    {
                        if (lstrFileHeader.CompareTo("") == 0)
                            break;
                        string lstrRestOfLine, lstrFlatFileValue;
                        //to find delimiter index
                        lFileIndex = lstrFileHeader.IndexOf(pstrDelimiter);
                        if (lFileIndex != -1)
                        {
                            lstrFlatFileValue = lstrFileHeader.Substring(0, lFileIndex).Trim();
                            lstrRestOfLine = lstrFileHeader.Substring(lFileIndex + 1);
                        }
                        else//for last column in file
                        {
                            lstrFlatFileValue = lstrFileHeader.Trim();
                            lstrRestOfLine = "";
                        }
                        if (llRowIndex == Convert.ToInt16(pstrSiteID))
                        {
                            lstrSiteNameValue = lstrFlatFileValue;
                            llColValueCount++;
                        }
                        //for subject
                        if (llRowIndex == Convert.ToInt16(pstrSubjectCol))
                        {
                            lstrSubIDValue = lstrFlatFileValue;
                            llColValueCount++;
                        }
                        //for mr row id
                        if (llRowIndex == pstrMRROW - 1)
                        {
                            // lstrRowIDValue = strFlatFileValue;
                            llColValueCount++;
                        }

                        //for Multi Visit
                        if (lbMultiVisit)
                        {
                            if (llRowIndex == lVisitIndex)
                            {
                                //TempColIndex = 1;
                                int lVisitId = 0;
                                bool lbFind = lsortedMultiVisit.ContainsKey(lstrFlatFileValue);
                                if (lbFind)
                                {
                                    lsortedMultiVisit.TryGetValue(lstrFlatFileValue, out lVisitId);
                                    lstrVisitIDValue = lVisitId.ToString();
                                }
                                else
                                {
                                    lstrFollowupVisit = lstrFlatFileValue;
                                }
                                llColValueCount++;
                            }
                        }
                        if (llColValueCount == 2 + lTempColIndex)
                        {
                            string lstrErrorMsg = string.Empty;
                            bool lbVerifyRes = VerifyImport(lstrSiteNameValue, lstrSubIDValue, lstrVisitIDValue, lstrFollowupVisit, lstrSecIDValue, pstrSectionName, pstrIsMR, lstrRowIDValue, pstrHeaderName, pstrFormFlow, ref lstrErrorMsg, pstrTrialName, pstrloginID);
                            lstrResponse += lstrErrorMsg + ";";
                            if (lbVerifyRes == true)
                            {
                                // string path = strImportMapPath + "\\" + FileName.Replace(".", "_VerifyLog.");
                                if (!File.Exists(lstrVerifypath))
                                {
                                    File.Create(lstrVerifypath).Dispose();
                                    File.AppendAllText(lstrVerifypath, "[" + llLineCount.ToString() + "]  " + lstrErrorMsg + "\n");
                                }
                                else
                                {
                                    File.AppendAllText(lstrVerifypath, "[" + llLineCount.ToString() + "]  " + lstrErrorMsg + "\n");
                                }
                            }
                            else
                            {
                                //string path = strImportMapPath + "\\" + FileName.Replace(".", "_VerifyLog_FAILED.");
                                if (!File.Exists(lstrVerifyfailpath))
                                {
                                    File.Create(lstrVerifyfailpath).Dispose();
                                    File.AppendAllText(lstrVerifyfailpath, "[" + llLineCount.ToString() + "]  " + lstrErrorMsg);
                                }
                                else
                                {
                                    File.AppendAllText(lstrVerifyfailpath, "[" + llLineCount.ToString() + "]  " + lstrErrorMsg);
                                }
                            }
                            break;
                        }
                        lstrFileHeader = lstrRestOfLine;
                        llRowIndex++;
                    }   //End of While Loop
                }
                #endregion
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrTrialName, Ex);
            }
        }
        /*
         ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         Function Name    : VerifyImport
         Description      : This method used to Verify the Importing Flat File Content
         Author           : Balamurugan Velu
         Arguments        : pstrSite, pstrSub, pstrVisitID, pstrFollowupVisit, pstrSecID, pstrSectionName, pstrIsMR, pstrRowID, pstrHeaderName, pstrCheckMessage
         Returns          : bool
         ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------
         */
        private bool VerifyImport(string pstrSite, string pstrSub, string pstrVisitID, string pstrFollowupVisit, string pstrSecID, string pstrSectionName, string pstrIsMR, string pstrRowID, string pstrHeaderName, string pstrFormFlow, ref string pstrCheckMessage, string pstrTrialName, string pstrloginID)
        {
            string lstrSiteIDValue = string.Empty;
            string lstrCRFObjectIDValue = "";
            string lstrSiteTypeValue = "";
            string lstrError = "";
            long llRowID = -1;
            SectionManagement lobjSecMgmt = new SectionManagement();
            mobjImp = new ImportHelper(pstrTrialName, pstrloginID);
            if (pstrIsMR == "YES")
                llRowID = Convert.ToInt64(string.IsNullOrEmpty(pstrRowID) ? "0" : pstrRowID);

            #region Site Validation
            //Verify the Given Site is deleted, closed, or Site Enrollment is closed.
            DataRow ldrSite = mobjImp.GetSiteDetails(pstrSite, ref lstrError);
            if (ldrSite == null)
            {
                pstrCheckMessage = lstrError.ToString();
                return false;
            }
            string lstrSiteCRFVersion = ldrSite["SITECRFVERSION"].ToString();
            if (lstrSiteCRFVersion == null || lstrSiteCRFVersion == "")
            {
                pstrCheckMessage = "Site is not Configured";
                return false;
            }
            string lstrSiteIdentifier = ldrSite["SITEIDENTIFIER"].ToString();
            string lstrSiteStatus = ldrSite["STATUS"].ToString();
            if (lstrSiteStatus == "Y")
                pstrCheckMessage = "Site is deleted";
            else if (lstrSiteStatus == "C")
                pstrCheckMessage = "Site is closed";
            else if (lstrSiteStatus == "E")
                pstrCheckMessage = "Site enrollment is closed";
            if (pstrCheckMessage != "")
            {
                return false;
            }
            #endregion
            //No Site Validation Error, go with Subjects
            lstrSiteIDValue = ldrSite["SITEID"].ToString();
            lstrSiteTypeValue = ldrSite["SITETYPE"].ToString();
            #region Subject Validation
            //Verify the Given Subject is deleted, locked, disqualified or signed.
            DataRow ldrSubject = mobjImp.GetSubjectDetails(lstrSiteIDValue, pstrSub, pstrFormFlow, ref lstrError);
            if (ldrSubject == null)
            {
                pstrCheckMessage = lstrError.ToString();
                return false;
            }
            string lstrSubStatus = ldrSubject["STATUS"].ToString();
            string lstrLockStatus = ldrSubject["LOCKSTATUS"].ToString();
            string lstrESigStatus = ldrSubject["ESIGSTATUS"].ToString();
            if (lstrSubStatus == "H")
                pstrCheckMessage = "Subject is deleted";
            else if (lstrLockStatus == "L")
                pstrCheckMessage = "Subject is locked";
            else if (lstrLockStatus == "T")
                pstrCheckMessage = "Subject is disqualified";
            else if (lstrESigStatus == "SD")
                pstrCheckMessage = "Subject is signed";
            if (pstrCheckMessage != "")
            {
                return false;
            }
            #endregion
            //No Validation Error on Subject, go with Visit Validation
            lstrCRFObjectIDValue = ldrSubject["CRFOBJECTID"].ToString();
            #region Visit Validation
            //Verify if it is folllowup Visit, Get Visit ID from Follow up Visit Name
            if (pstrFollowupVisit != "")
            {
                mobjImp.GetFollowupVisitID(lstrCRFObjectIDValue, pstrFollowupVisit, ref pstrVisitID);
            }
            if (pstrVisitID == "")
            {
                pstrCheckMessage = "Visit does not exist";
                return false;
            }
            //Verify the Visit Locked or Cancelled
            DataRow ldrVisit = mobjImp.GetVisitDetails(lstrCRFObjectIDValue, pstrVisitID, ref lstrError);
            string lstrVisitStatus = ldrSubject["STATUS"].ToString();
            string lstrVisitLock = ldrSubject["LOCKSTATUS"].ToString();
            if (lstrVisitStatus == "A")
                pstrCheckMessage = "Visit is cancelled";
            else if (lstrVisitLock == "L")
                pstrCheckMessage = "Visit is locked";
            else if (lstrVisitLock == "H")
                pstrCheckMessage = "Visit is deleted";

            if (pstrCheckMessage != "")
            {
                return false;
            }
            #endregion

            //Visit Validation also success, go with Section Level Validation,
            //Verify Import section
            string lstrMRTABLENAME = "";

            bool lbMultiRec = false;
            if (pstrIsMR.ToUpper() == "YES")
            {
                lbMultiRec = true;
            }
            if (lbMultiRec == true)
            {
                string lstrMRTABLEID = "";
                lobjSecMgmt.GetMRTableNameAndID(pstrTrialName, pstrSecID, mlVersionId.ToString(), ref lstrMRTABLENAME, ref lstrMRTABLEID);
                if (mobjImp.CheckMRRowCount(lstrMRTABLENAME, lstrCRFObjectIDValue))
                {
                    pstrCheckMessage = "MR Rows cannot exceed more than 1000." + ";";
                    return false;
                }
                //MR_TABLENAME = "CRF_" + pstrMRFieldName.Trim();
            }
            string lstrSectionStatus = "";
            long lnumSiteID = 0;
            lnumSiteID = long.Parse(lstrSiteIDValue);
            //Section Validation
            if (llRowID == -1 || llRowID == 0)
            {
                //For SRE Verification
                string strRetImport = mobjImp.VerifyImportSection(lstrSiteTypeValue, lstrCRFObjectIDValue, pstrVisitID, pstrSecID, pstrSectionName, pstrHeaderName, pstrFormFlow, ref lstrSectionStatus);
                if (strRetImport == "SUCCESS")
                {
                    pstrCheckMessage = lstrSectionStatus.Trim();
                    return true;
                }
                else
                {
                    pstrCheckMessage = lstrSectionStatus.Trim();
                    return false;
                }
            }
            else
            {
                //For MRE Section Verification
                string lstrRetImport = mobjImp.VerifyImportSection(lstrSiteTypeValue, lstrCRFObjectIDValue, pstrVisitID, pstrSecID, pstrSectionName, pstrHeaderName, pstrFormFlow, ref lstrSectionStatus);
                if (lstrRetImport == "SUCCESS")
                {
                    pstrCheckMessage = lstrSectionStatus.Trim();
                    if (pstrIsMR.ToUpper() == "YES")
                    {
                        //MR_TABLENAME = "CRF_" + pstrSectionName.Trim();
                        string lstrRowIDStatus = "";
                        string lstrReturnMsg = mobjImp.GetRowIDStatus(lstrMRTABLENAME, lnumSiteID.ToString(), lstrCRFObjectIDValue, pstrVisitID, pstrSecID, pstrRowID, ref lstrRowIDStatus);
                        if (lstrReturnMsg == "SUCCESS")
                        {
                            if (llRowID != -1)
                            {
                                if (lstrSectionStatus == "Data does not exist for section" ||
                                    lstrSectionStatus == "Data exist for section")
                                {
                                    lstrSectionStatus = "#" + lstrRowIDStatus;
                                    pstrCheckMessage = lstrSectionStatus;
                                }
                            }
                            else
                            {
                                lstrSectionStatus = "#" + lstrRowIDStatus;
                                pstrCheckMessage = lstrSectionStatus;
                            }
                            return true;
                        }
                        else
                        {
                            pstrCheckMessage = lstrSectionStatus;
                            return false;
                        }
                    }
                }
                else
                {
                    pstrCheckMessage = lstrSectionStatus;
                    return false;
                }

            }
            return true;
            //End of Verify Import section
        }
        #endregion

        #region GetSectionFieldlist
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : GetSectionFieldlist
      Description : Method to Get Field list for section 
      Author : Raguvaran
      Arguments : pstrTrialName
      Returns : Datatable
      --------------------------------------------------------------------------------------------------------------------------------
      */

        public void GetSectionFieldlist(string pstrTrialName, string pstrSectionID, ref DataTable dtblFieldlist)
        {
            DBHelper objDBHelper = null;
            string strQuery = string.Empty;

            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strQuery = " SELECT FIELDID,SECTIONID,FIELDLABEL,FIELDNAME,COLUMNNAME From ALLFIELDLIST WHERE SECTIONID='" + pstrSectionID + "'";
                dtblFieldlist = objDBHelper.FillDataTable(strQuery);

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        #endregion

        #region SubmitImportData
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name   : SubmitImportData
        Description     : This method used to validate the fields values before submitting into CRF Page
        Author : Balamurugan Velu
        Arguments :pstrTrialName,pstrSiteID, pstrSubjectCol,pstrVisitCol, pstrSectionCol, pstrSectionName, pstrFileName, pstrDelimiter, pstrMultiVisitMap, pstrIsMR,pstrMRROW, pstrMapFields,pstrMRMapDetails, pstrHeaderName,pstrFormFlow, pInitialCol,pScreeningDateCol
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void SubmitImportData(string pstrTrialName, string pstrSiteID, string pstrSubjectCol, string pstrVisitCol, string pstrSectionCol, string pstrSectionName, string pstrFileName, string pstrDelimiter, string pstrMultiVisitMap, string pstrIsMR, int pstrMRROW, string pstrMapFields, string pstrMRMapDetails, string pstrHeaderName, string pstrFormFlow, Int64 pInitialCol, Int64 pScreeningDateCol, string pstrloginID)
        {
            string lstrImportMapPath = string.Empty;
            StringHelper lobjStr = new StringHelper();
            try
            {
                mobjSubmit = new SubmitHelper(pstrTrialName, pstrloginID);
                mobjImp = new ImportHelper(pstrTrialName, pstrloginID);
                mobjImp.GetImportMapPath(pstrTrialName, ref lstrImportMapPath);
                string strFilePath = lstrImportMapPath + "\\" + pstrFileName;
                mlVersionId = Convert.ToInt64(lobjStr.GetSubstrBWChars(pstrFileName, "", "_"));
                mlImportJobID = Convert.ToInt64(lobjStr.GetSubstrBWChars(pstrFileName, "_", "_"));
                //mlVersionId = 1;
                //mlImportJobID = 1;
                int l_lLineCount = 0;
                int Counter = 0;
                string lstrSubmitFile = string.Empty;
                string lstrSubmitFileFailed = string.Empty;
                string lstrVerifyLogDataRow = string.Empty;
                string lstrVerifyLogDataRowFAILED = string.Empty;
                string[] larrVerifyLogDataRow = File.ReadAllLines(lstrImportMapPath + "\\" + pstrFileName.Replace(".", "_VerifyLog."));
                string[] larrVerifyLogDataRowFAILED = File.ReadAllLines(lstrImportMapPath + "\\" + pstrFileName.Replace(".", "_VerifyLog_FAILED."));
                int lnRowIndexFAILED = -1;
                int lnRowIndex = -1;
                Dictionary<int, string> dicVerifyLog = new Dictionary<int, string>();
                foreach (string strVerifyLog in larrVerifyLogDataRow)
                {
                    lnRowIndex = GetDataRowIndexFromString(strVerifyLog);
                    dicVerifyLog.Add(lnRowIndex, strVerifyLog);
                }
                Dictionary<int, string> dicVerifyLogFail = new Dictionary<int, string>();
                foreach (string strVerifyLogFail in larrVerifyLogDataRowFAILED)
                {
                    lnRowIndexFAILED = GetDataRowIndexFromString(strVerifyLogFail);
                    dicVerifyLogFail.Add(lnRowIndexFAILED, strVerifyLogFail);
                }
                long llFieldCount = -1;
                bool lbMultiVisit = false;
                long lVisitIndex = -1;
                if (pstrMultiVisitMap != "")
                {
                    lbMultiVisit = true;
                    string strVisitIndex = lobjStr.GetSubStrByToken(ref pstrMultiVisitMap, ";");
                    if (strVisitIndex != "")
                        lVisitIndex = Convert.ToInt64(strVisitIndex);
                }
                SortedList<string, int> sortedMultiVisit = new SortedList<string, int>();
                bool lbMulti = lobjStr.PairSortedList(ref sortedMultiVisit, pstrMultiVisitMap, ";");
                string lstrFileHeader = "";
                SortedList<int, string> sortedMapFields = new SortedList<int, string>();
                SortedList<int, string> sortedMRMap = new SortedList<int, string>();
                string lstrMapName = lobjStr.GetSubStrByToken(ref pstrMapFields, ";");
                bool lbMapFieldsSuccess = lobjStr.PairSortedList(ref sortedMapFields, pstrMapFields, ";");
                bool lbMRMapSuccess = lobjStr.PairSortedList(ref sortedMRMap, pstrMRMapDetails, ";");
                long llHeaderCount = 0;
                foreach (int key in sortedMapFields.Keys)
                {
                    if (sortedMapFields[key].Contains("#2") == true)
                        llHeaderCount++;
                }
                long llSREFieldCount = mobjImp.GetSRECountForSection(Convert.ToInt64(pstrSectionCol), mlVersionId);
                bool IsPureMREWithPaper = false;
                if (llHeaderCount != 0 && llSREFieldCount == 0)
                    IsPureMREWithPaper = true;
                if (sortedMRMap.Count != 0)
                    llFieldCount = sortedMRMap.Count + llHeaderCount;
                else
                    llFieldCount = sortedMapFields.Count;

                //Added Dictionaries for getting DB Data only one time and matching by looking up.
                Dictionary<long, string> dictFldDataType = new Dictionary<long, string>();
                Dictionary<long, string> dictFldCodeListName = new Dictionary<long, string>();
                Dictionary<long, long> dictFldLength = new Dictionary<long, long>();
                Dictionary<long, long> dictDateFormat = new Dictionary<long, long>();
                Dictionary<long, string> dictFldDataTypeMRE = new Dictionary<long, string>();
                Dictionary<long, string> dictFldCtrlTypeMRE = new Dictionary<long, string>();
                Dictionary<long, string> dictFldCodeListNameMRE = new Dictionary<long, string>();
                Dictionary<long, long> dictFldLengthMRE = new Dictionary<long, long>();
                Dictionary<long, long> dictDateFormatMRE = new Dictionary<long, long>();
                bool lbSRESet = false;
                #region Parsing the Flat File got from UTB
                foreach (string line in File.ReadAllLines(strFilePath).Skip(1))
                {
                    string strFollowupVisit = string.Empty;
                    l_lLineCount++;
                    if (dicVerifyLog.TryGetValue(l_lLineCount, out lstrVerifyLogDataRow) == false)
                    {
                        if (dicVerifyLogFail.TryGetValue(l_lLineCount, out lstrVerifyLogDataRowFAILED))
                        {
                            lstrSubmitFileFailed += lstrVerifyLogDataRowFAILED + ";\n";
                            continue; // PARSE THE NEXT LINE
                        }
                        else
                        {
                            continue; // VerifyLog and VerifyLogFailed both not having the data for this row. PARSE THE NEXT LINE, 
                        }
                    }
                    Counter++;
                    int lFileIndex = 0;
                    string lstrTemp = "";
                    string lstrFieldNames = "";
                    mstrError = "Data errors found ";
                    mstrHeaderFields = "";
                    int llRowIndex = 0;
                    long llColValueCount = 0;
                    long count = 0;
                    string lstrSite = "";
                    string lstrSub = "";
                    string lstrVisit = pstrVisitCol.ToString();
                    string lstrMRRowID = "";
                    string lstrInitials = "";
                    string lstrScreeningDate = "";
                    long lTempFieldCount = 0;
                    if (pInitialCol != -1 && pScreeningDateCol != -1)
                    {
                        lTempFieldCount = 4;
                    }
                    else
                    {
                        lTempFieldCount = 2;
                    }
                    if (pstrMRROW != -1)
                    {
                        lTempFieldCount++;
                        // l_strMRRowID = MRROW.ToString();
                        //l_strMRRowID = "1";
                    }
                    if (lbMultiVisit)
                        lTempFieldCount++;
                    lstrFileHeader = line.ToString();  //Assigning for processing l_strFileHeader
                    while (true)
                    {
                        int checkBoxValue = 0;
                        string lstrRest = "";
                        string str = "";
                        //Iterating thro Row and parse the details and compare them with Map Details got.
                        if (lstrFileHeader == "")
                            break;
                        //to find delimiter index
                        lFileIndex = lstrFileHeader.IndexOf(pstrDelimiter);
                        if (lFileIndex != -1)
                        {
                            str = lstrFileHeader.Substring(0, lFileIndex).Trim();
                            lstrRest = lstrFileHeader.Substring(lFileIndex + 1);
                            if (mlColId == count)
                            {
                                mstrrowlabel = "$/$ROW_LABEL#/@" + str;
                            }
                        }
                        else//for last column in file
                        {
                            str = lstrFileHeader.Trim();
                            lstrRest = "";
                        }

                        //checking column id
                        string lstrMappedRow = "";
                        long llHeader = -1;
                        #region SRE Validation
                        bool lbGetvalue = sortedMapFields.TryGetValue(llRowIndex, out lstrMappedRow);
                        if (lbGetvalue)
                        {
                            string lstrError = "";
                            //string strMapFields = "HistExistLessColumn;2#MRETABLE1#1;";
                            string lstrFieldName = lobjStr.GetSubStrByToken(ref lstrMappedRow, "#");
                            llHeader = Convert.ToInt64(lstrMappedRow);
                            string lstrFldDataType = "";
                            string lstrCodelist = "";
                            if (Counter == 1)
                            {
                                mobjSubmit.CheckDataType(lstrFieldName, Convert.ToInt64(pstrSectionCol), ref lstrFldDataType, ref lstrCodelist, ref lstrError);
                                dictFldDataType.Add(llRowIndex, lstrFldDataType);
                                if (lstrFldDataType == "M")
                                {
                                    lstrCodelist = "None";
                                }
                                dictFldCodeListName.Add(llRowIndex, lstrCodelist);
                            }
                            else
                            {
                                dictFldDataType.TryGetValue(llRowIndex, out lstrFldDataType);
                                dictFldCodeListName.TryGetValue(llRowIndex, out lstrCodelist);
                            }
                            string lstrcodeName1 = "";
                            long llcodeValue1 = -1;
                            if (!(lstrCodelist == "None" || lstrCodelist == ""))
                            {
                                if (str == "")
                                    llcodeValue1 = -1;
                                else
                                {
                                    llcodeValue1 = Convert.ToInt16(str);
                                    mobjSubmit.GetCodeName(lstrCodelist, llcodeValue1, ref lstrcodeName1, ref lstrError);
                                    if (lstrcodeName1 == "")
                                    {
                                        mstrError = mstrError + "- Wrong code value entered";
                                    }
                                }
                            }

                            long llFldLength1 = -1;
                            if (Counter == 1)
                            {
                                mobjSubmit.GetFieldLength(lstrFieldName, Convert.ToInt64(pstrSectionCol), ref llFldLength1, ref lstrError);
                                dictFldLength.Add(llRowIndex, llFldLength1);
                            }
                            else
                            {
                                dictFldLength.TryGetValue(llRowIndex, out llFldLength1);
                            }

                            //Code for Text Validaton - bvelu
                            bool lbFieldValidate = false;
                            lbFieldValidate = IsFieldLengthValidate(lstrFldDataType, ref str, llFldLength1);
                            if (lbFieldValidate == false)
                            {
                                string lstrFldSize = "Field Data exceeds the allowed field length in row - " + l_lLineCount.ToString();
                                mstrError = mstrError + "- Field data exceeds length";
                                mldateStatus = 1; //Setting as Invalid Time Format
                            }
                            //Code for Text Validation Ends Above - bvelu
                            //Code done for Time validation - bvelu
                            bool lbTimeValidation = false;
                            lbTimeValidation = IsTimeValidate(lstrFldDataType, ref str);
                            if (lbTimeValidation == false)
                            {
                                mstrError = mstrError + "- Invalid time data";
                                mldateStatus = 1; //Setting as Invalid Time Format
                            }
                            //Code for Time Validation Ends Above - bvelu
                            //Code for Date Validation - bvelu
                            bool lbDateValidation = false;
                            lbDateValidation = IsDateValidate(lstrFldDataType, Counter, ref dictDateFormat, llRowIndex, l_lLineCount, ref str);
                            if (lbDateValidation == false)
                            {
                                string lstrdateValid = "For MR - Invalid Date Format in row %d " + l_lLineCount.ToString();
                                mstrError = mstrError + "- Invalid date format";
                                mldateStatus = 1;
                            }
                            //Code for Date Validation Ends Above - bvelu

                            if (lstrFldDataType != "M")
                            {
                                if (llHeader != 2)
                                    lstrFieldNames += lstrFieldName + "#/@" + str + "$/$";
                                else
                                    mstrHeaderFields += lstrFieldName + "#/@" + str + "$/$";
                                llColValueCount++;
                                lbSRESet = true;
                            }
                        }
                        #endregion

                        //MRE Validation - bvelu
                        /*Code for MR fields import starts here...............*/
                        string lstrMRMap = "";
                        #region MRE Validation
                        bool bGetMRvalue = sortedMRMap.TryGetValue(llRowIndex, out lstrMRMap);
                        long lHeader = -1;
                        if (bGetMRvalue)
                        {
                            mstrMRFieldName = lobjStr.GetSubStrByToken(ref lstrMRMap, "#").Trim();
                            mstrMRTableName = mstrMRFieldName;
                            lHeader = Convert.ToInt64(lobjStr.GetSubStrByToken(ref lstrMRMap, "#"));
                            string lstrCol = lobjStr.GetSubStrByToken(ref lstrMRMap, "#");
                            long lRowID = Convert.ToInt64(lstrMRMap);
                            string lstrmrType = "";
                            //string strHAH = "#@#";
                            //string strDSD = "$/$";
                            int lnindex = lstrFieldNames.IndexOf(mstrMRFieldName);
                            string lstrfldname = lstrCol.ToString().Trim();
                            string lstrfldCtrlType = "";
                            long llMRFldLength = -1;
                            string lstrfldDataType = "";
                            string lstrMRdataType = "";
                            string lstrfldCodeListNameMR = "";
                            string lstrfldCodelistTemp = "";
                            string lstrError = "";
                            if (Counter == 1)
                            {
                                DataRow drMrColumnDet = mobjSubmit.GetMRTableColumnDetails(lstrfldname, Convert.ToInt64(pstrSectionCol), mlVersionId.ToString(), ref lstrError);
                                if (drMrColumnDet == null)
                                {
                                    return;
                                }

                                lstrfldCtrlType = drMrColumnDet["COLUMNDATATYPE"].ToString();
                                llMRFldLength = Convert.ToInt64(drMrColumnDet["COLUMNMAXLENGTH"]);
                                lstrfldDataType = drMrColumnDet["COLUMNFIELDDATATYPE"].ToString();
                                lstrfldCodeListNameMR = drMrColumnDet["COLUMNCODELISTNAME"].ToString();
                                dictFldCtrlTypeMRE.Add(llRowIndex, lstrfldCtrlType);
                                dictFldLengthMRE.Add(llRowIndex, llMRFldLength);
                                dictFldDataTypeMRE.Add(llRowIndex, lstrfldDataType);
                                dictFldCodeListNameMRE.Add(llRowIndex, lstrfldCodeListNameMR);
                                lstrfldCodelistTemp = lstrfldCodeListNameMR;
                            }
                            else
                            {
                                dictFldCtrlTypeMRE.TryGetValue(llRowIndex, out lstrfldCtrlType);
                                dictFldLengthMRE.TryGetValue(llRowIndex, out llMRFldLength);
                                dictFldDataTypeMRE.TryGetValue(llRowIndex, out lstrMRdataType);
                                lstrfldDataType = lstrMRdataType;
                                dictFldCodeListNameMRE.TryGetValue(llRowIndex, out lstrfldCodeListNameMR);
                                lstrfldCodelistTemp = lstrfldCodeListNameMR;
                            }

                            lstrmrType = lstrfldDataType;
                            if (lstrmrType.CompareTo("") == 0)
                            {
                                //believe it should never hit here.
                                lstrmrType = "T";
                            }

                            bool lbFieldValidationForMR = false;
                            lbFieldValidationForMR = IsFieldLengthValidate(lstrfldDataType, ref str, llMRFldLength);
                            if (lbFieldValidationForMR == false)
                            {
                                mstrError = mstrError + "- Field Data Exceeds the Data Length in MR Field";
                                mldateStatus = 1;
                            }

                            //Code for MR - Time field validation.......
                            bool lbTimeValidationForMR = false;
                            lbTimeValidationForMR = IsTimeValidate(lstrfldDataType, ref str);
                            if (lbTimeValidationForMR == false)
                            {
                                mstrError = mstrError + "- Invalid time data in MR Field";
                                mldateStatus = 1; //Setting as Invalid Time Format
                            }
                            //Code for MR - Time validation ends here

                            // Code for MR- Date validation
                            bool lbDateValidationForMR = false;
                            lbDateValidationForMR = IsDateValidate(lstrfldDataType, Counter, ref dictDateFormatMRE, llRowIndex, l_lLineCount, ref str);
                            if (lbDateValidationForMR == false)
                            {
                                string dateValid = "For MR - Invalid Date Format in row %d " + l_lLineCount.ToString();
                                mstrError = mstrError + "- Invalid date format in MR";
                                mldateStatus = 1;
                            }
                            //Code for MR - Date validation ends here
                            string lstrcode = "";
                            string lstrcodeNameMR = "";
                            long lstrcodeValueMR = -1;
                            /*Code for Codelist validation in MR Combo Box
                            */
                            if ((lstrfldCodelistTemp != "None") && (lstrfldCodelistTemp == "ComboBox" || lstrfldCodelistTemp == "ListBox" || lstrfldCodelistTemp == "Radio" || lstrfldCodelistTemp == "Check"))
                            {
                                if (str.CompareTo("") == 0)
                                {
                                    lstrcodeValueMR = -1;
                                    lstrcode = " ";
                                }
                                else
                                {
                                    lstrcodeValueMR = Convert.ToInt64(str);
                                    mobjSubmit.GetCodeName(lstrfldCodelistTemp, lstrcodeValueMR, ref lstrcodeNameMR, ref lstrError);
                                    if (lstrcodeNameMR == "")
                                    {
                                        mstrError = mstrError + "- Wrong code value entered";
                                    }
                                    lstrcode = lstrcodeNameMR;
                                    //hr = ko->m_pIFlowChart->mf_GetCodeName(m_lVersionId, fldCodeListName, codeValue, &codeNameMR);
                                }
                                str = lstrcode;
                                if (lstrfldCodelistTemp == "Check")
                                {
                                    checkBoxValue = 1;
                                }
                                else
                                {
                                    checkBoxValue = 0;
                                }
                            }
                            /*Code for Codelist validation ends here*/
                            if (lnindex == -1)
                            {
                                if (checkBoxValue == 1)
                                {
                                    lstrFieldNames += mstrMRFieldName + "#@#" + "$/$" + str + "#/@" + str + "#/#";
                                }
                                else
                                {
                                    lstrFieldNames += mstrMRFieldName + "#@#" + "$/$" + lstrCol + "#/@" + str + "#/#";
                                }
                            }
                            else
                            {
                                if (checkBoxValue == 1)
                                {
                                    lstrCol = str;
                                }
                                int lindex1 = lstrFieldNames.IndexOf("#/#", lnindex);
                                //Issue with Import for MRE checkboxes - START
                                //As the Field Name and Label for Check box group items can be different,
                                //Retrieve the "Field Name" for this "Field Label" from "MRFIELDCODELISTMAP" table
                                //    string strFldName = "";
                                string strFldLabel = lstrCol;
                                //ko->m_pIFormsDesigner->GetChkFldNameForLabelForMRECBG(m_lVersionId, l_lSectionID, strFldLabel, &strFldName); //DWBDCom_000
                                if (strFldLabel.CompareTo("") != 0)
                                {
                                    mstrMRFieldName = strFldLabel;
                                }
                                lstrTemp = "$/$" + mstrMRFieldName + "#/@" + str + "#/#";
                                string strTemp = lobjStr.GetSubStrByToken(ref lstrFieldNames, "#/#");
                                lstrFieldNames = strTemp;
                                lstrFieldNames = lstrFieldNames.Insert(lindex1, lstrTemp);
                            }
                            if (lbSRESet != true)
                            {
                                llColValueCount++;
                            }
                            else
                            {
                                lbSRESet = false;
                            }
                        }
                        #endregion

                        //for multi visit
                        if (lbMultiVisit)
                        {
                            string lstrCheckMessage = "Row does not have mapped visit";
                        }

                        if (lbMultiVisit)
                        {
                            if (llRowIndex == lVisitIndex)
                            {
                                int lVisitId = 0;
                                bool lbFind = sortedMultiVisit.ContainsKey(str);
                                if (lbFind)
                                {
                                    sortedMultiVisit.TryGetValue(str, out lVisitId);
                                    lstrVisit = lVisitId.ToString();
                                }
                                else
                                {
                                    strFollowupVisit = str;
                                }

                                llColValueCount++;
                            }
                        }
                        //End of Multi Visit

                        //for site
                        if (llRowIndex == Convert.ToInt16(pstrSiteID))
                        {
                            lstrSite = str.ToString();
                            llColValueCount++;
                        }

                        //for subject
                        if (llRowIndex == Convert.ToInt16(pstrSubjectCol))
                        {
                            lstrSub = str.ToString();
                            llColValueCount++;
                        }
                        //mr row id
                        if (llRowIndex == pstrMRROW - 1)
                        {
                            //  l_strMRRowID = str;
                            llColValueCount++;

                            //Add one more Column Count for Pure MRE
                            if (IsPureMREWithPaper == true)
                                llColValueCount++;
                        }
                        //For Initial Column
                        if (pInitialCol != -1)
                        {
                            if (llRowIndex == pInitialCol)
                            {
                                lstrInitials = str;
                                llColValueCount++;
                            }
                        }
                        //For Screening Date Column
                        if (pScreeningDateCol != -1)
                        {
                            if (llRowIndex == pScreeningDateCol)
                            {
                                lstrScreeningDate = str;
                                llColValueCount++;
                            }
                        }

                        if (llColValueCount == (llFieldCount + lTempFieldCount))
                        {
                            long lPos = lstrFieldNames.IndexOf("#/#");
                            if (lPos != -1)
                            {
                                string strTemp = lobjStr.GetSubStrByToken(ref lstrFieldNames, "#/#");
                                lstrFieldNames = strTemp;
                            }
                            if (mstrHeaderFields.Length > 0)
                            {
                                lPos = mstrHeaderFields.IndexOf("#/#");
                                if (lPos != -1)
                                {
                                    string strTemp = lobjStr.GetSubStrByToken(ref mstrHeaderFields, "#/#");
                                    mstrHeaderFields = strTemp;
                                }
                            }
                            mllineNumber = l_lLineCount;

                            String lstrVerifyLog123 = lstrVerifyLogDataRow;
                            long lenn = mstrHeaderFields.Length;

                            if (lstrFieldNames.Length == 0)
                            {
                                mstrError = mstrError + "- No value is entered for any acceliant fields ";
                                mldateStatus = 1;
                            }

                            string lstrError = "";
                            if (SubmitImport(lstrSite, lstrSub, pstrSectionCol, pstrSectionName, lstrVisit, strFollowupVisit, ref lstrSubmitFile, ref lstrSubmitFileFailed, l_lLineCount, lstrFieldNames, mstrHeaderFields, lstrVerifyLog123, lstrMRRowID, pstrIsMR, lstrInitials, lstrScreeningDate, ref lstrError, pstrTrialName, pstrloginID) == false)
                            {
                                //to do if required
                                //strResponse += l_SubmitFile;
                                //return;
                            }
                            else
                            {
                                //to do if required
                                //strResponse += l_SubmitFile_Failed;
                            }
                            break;
                        }
                        //End of the Code
                        lstrFileHeader = lstrRest;
                        llRowIndex++;
                        count++;
                    }   //End of While loop

                }
                #endregion
                string lstrpath = lstrImportMapPath + "\\" + pstrFileName.Replace(".", "SubmitData_FAILED.");
                if (!File.Exists(lstrpath))
                {
                    File.Create(lstrpath).Dispose();
                    File.AppendAllText(lstrpath, lstrSubmitFileFailed);
                }
                else
                {
                    File.AppendAllText(lstrpath, lstrSubmitFileFailed);
                }
                string lstrMappath = lstrImportMapPath + "\\" + pstrFileName.Replace(".", "SubmitData.");
                if (!File.Exists(lstrMappath))
                {
                    File.Create(lstrMappath).Dispose();
                    File.AppendAllText(lstrMappath, lstrSubmitFile);
                }
                else
                {
                    File.AppendAllText(lstrMappath, lstrSubmitFile);
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrTrialName, Ex);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name   : SubmitImport
        Description     : This method used to validate the fields values before submitting into CRF Page
        Author : Balamurugan Velu
        Arguments : pstrSiteName,pstrSubjectID,pstrSectionID,pstrVisitID,pstrFollowupVisit,pstrSubmitFile,pstrSubmitFile_Failed,l_lLineCount,pstrFldValue,pstrHeaderFldValue,pstrVerifyLog,pstrMRRow,pstrInitialsValue,pstrScreenDateValue
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool SubmitImport(string pstrSiteName, string pstrSubjectID, string pstrSectionID, string pstrSectionName, string pstrVisitID, string pstrFollowupVisit, ref string pstrSubmitFile, ref string pstrSubmitFile_Failed, long l_lLineCount, string pstrFldValue, string pstrHeaderFldValue, string pstrVerifyLog, string pstrMRRow, string IsMR, string pstrInitialsValue, string pstrScreenDateValue, ref string pstrError, string pstrTrialName, string pstrLoginID)
        {
            string lstrCheckMessage = "";
            //   mobjSubmit = new SubmitHelper(pstrTrialName, pstrLoginID);
            string lstrFieldValue = "";
            if (mlColId != -1)
                pstrFldValue = pstrFldValue + mstrrowlabel;
            if (pstrFldValue == "2")
                lstrFieldValue = "4";
            else
                lstrFieldValue = pstrFldValue;

            string lstrStatusValue = "";
            string lstrMRStatusValue = "";
            string lstrHeaderValue = mstrHeaderFields;
            string lstrSiteTypeValue = "E";

            #region Checking the Verification Log
            if (pstrVerifyLog.Length > 0)
            {
                if ((pstrVerifyLog.IndexOf("Data exist for section") < 0) &&
                    (pstrVerifyLog.IndexOf("Data does not exist for section") < 0) &&
                    (pstrVerifyLog.IndexOf("MRRowid does not exist") < 0) &&
                    (pstrVerifyLog.IndexOf("MRRowid  exist") < 0) &&
                    (pstrVerifyLog.IndexOf("Section is deleted") < 0) &&
                    (pstrVerifyLog.IndexOf("Subject not present") < 0)
                    )
                {
                    pstrSubmitFile_Failed += pstrVerifyLog + ";\n";
                    mbSubmit = true;
                    return true;
                }
            }
            int llIndex = pstrVerifyLog.IndexOf(",");
            string lstrNormalLogStatus = "";
            string lstrMrLogStatus = "";
            if (llIndex != -1)
            {
                lstrNormalLogStatus = pstrVerifyLog.Substring(0, llIndex);
                lstrMrLogStatus = pstrVerifyLog.Substring((pstrVerifyLog.Length - llIndex) - 1);
                if (lstrNormalLogStatus.CompareTo("Data exist for section") == 0)
                    lstrStatusValue = "UPDATE";
                else
                    lstrStatusValue = "NEW";

                if (lstrMrLogStatus.CompareTo("MRRowid  exist") == 0)
                    lstrMRStatusValue = "UPDATE";
                else
                    lstrMRStatusValue = "NEW";

                if (lstrNormalLogStatus.CompareTo("Section is deleted") == 0)
                {
                    lstrStatusValue = "NEW";
                }
            }
            else
            {
                if (pstrVerifyLog.IndexOf("Data exist for section") >= 0)
                    lstrStatusValue = "UPDATE";
                else
                    lstrStatusValue = "NEW";

                if (pstrVerifyLog.IndexOf("MRRowid  exist") >= 0)
                    lstrMRStatusValue = "UPDATE";
                else
                    lstrMRStatusValue = "NEW";
                if (pstrVerifyLog.IndexOf("Section is deleted") >= 0)
                {
                    lstrStatusValue = "NEW";
                }
            }

            #endregion
            #region Site Validation
            //Verify the Given Site is deleted, closed, or Site Enrollment is closed.
            DataRow ldrSite = mobjImp.GetSiteDetails(pstrSiteName, ref pstrError);
            if (ldrSite == null)
            {
                pstrSubmitFile_Failed += "Site does not exist;\n";
                mbSubmit = false;
                return true;
            }
            string lstrSiteCRFVersion = ldrSite["SITECRFVERSION"].ToString();
            if (lstrSiteCRFVersion == null || lstrSiteCRFVersion == "")
            {
                pstrError = "Site is not Configured";
                pstrSubmitFile_Failed += "Site is not Configured;\n";
                return true;
            }
            string lstrSiteIdentifier = ldrSite["SITEIDENTIFIER"].ToString();
            string lstrSiteStatus = ldrSite["STATUS"].ToString();
            mstrSiteIDValue = ldrSite["SITEID"].ToString();
            mstrSiteTypeValue = ldrSite["SITETYPE"].ToString();
            if (lstrSiteStatus == "Y")
                pstrError = "Site is deleted";
            else if (lstrSiteStatus == "C")
                pstrError = "Site is closed";
            else if (lstrSiteStatus == "E")
                pstrError = "Site enrollment is closed";
            if (pstrError != "")
            {
                pstrSubmitFile_Failed += pstrError + ";\n";
                mbSubmit = false;
                return true;
            }
            if (mstrError.IndexOf("Wrong code value entered") >= 0)
            {
                pstrSubmitFile_Failed += "[" + mllineNumber.ToString() + "] Wrong code value entered for one or more columns;\n";
                mbSubmit = false;
                return mbSubmit;
            }
            string lstrTemp = "Subject not present";
            if ((pstrMRRow == "1" || pstrMRRow == "") && (pstrVerifyLog.IndexOf(lstrTemp) >= 0))
            {
                if (pstrInitialsValue != "" && pstrScreenDateValue != "" && lstrSiteTypeValue == "E")
                {
                    string lstrDate = pstrScreenDateValue;
                    /*Validations for 1. Initial Length  2. Special Characters	3. Date Type/Format	*/
                    if (pstrInitialsValue.Length > 3)
                    {
                        pstrSubmitFile_Failed += "Invalid Initials;\n";
                        mbSubmit = true;
                        return mbSubmit;
                    }

                    else if (CheckForSpecialChars(pstrInitialsValue, false))
                    {
                        pstrSubmitFile_Failed += "Initials should not contain special characters;\n";
                        mbSubmit = true;
                        return mbSubmit;
                    }
                    else if (CheckForSpecialChars(pstrSubjectID, true))
                    {
                        pstrSubmitFile_Failed += "Subject Name should not contain special characters;\n";
                        mbSubmit = true;
                        return mbSubmit;
                    }
                    else if (!mf_CheckForProperDate(ref lstrDate, 1))
                    {
                        pstrSubmitFile_Failed += "Invalid Screening Date;\n";
                        mbSubmit = true;
                        return mbSubmit;
                    }
                    else
                    {
                        long llNewCRFObjectId = 0;
                        bool lbStat = false;
                        lbStat = CreateSubjectFromImport(mstrSiteIDValue, lstrSiteIdentifier, pstrSubjectID, pstrInitialsValue, pstrScreenDateValue, ref llNewCRFObjectId, pstrTrialName, pstrLoginID);
                        if (lbStat == true)
                        {
                            //Setting the Created Subject into the subject Table for Processing.
                        }
                        else
                        {
                            pstrSubmitFile_Failed += "Unable to Create Subject. Please Check for Data Integrity;\n";
                            mbSubmit = true;
                            return mbSubmit;
                        }
                    }
                }
                else
                {
                    pstrSubmitFile_Failed += pstrVerifyLog.ToString() + ";\n";
                    mbSubmit = true;
                    return mbSubmit;
                }
            }
            #endregion

            //Subject Verification Before Submitting the Data to the Particular Subject - bvelu
            //Verify the Given Subject is deleted, locked, disqualified or signed.
            #region Subject Validation
            DataRow ldrSubject = mobjImp.GetSubjectDetails(mstrSiteIDValue, pstrSubjectID, mstrFormFlow, ref pstrError);
            if (ldrSubject == null)
            {
                pstrSubmitFile_Failed += pstrVerifyLog.ToString() + ";\n";
                mbSubmit = false;
                return true;
            }
            string lstrSubStatus = ldrSubject["STATUS"].ToString();
            string lstrLockStatus = ldrSubject["LOCKSTATUS"].ToString();
            string lstrESigStatus = ldrSubject["ESIGSTATUS"].ToString();

            if (lstrSubStatus == "H")
                lstrCheckMessage = "Subject is deleted";
            else if (lstrLockStatus == "L")
                lstrCheckMessage = "Subject is locked";
            else if (lstrLockStatus == "T")
                lstrCheckMessage = "Subject is disqualified";
            else if (lstrESigStatus == "SD")
                lstrCheckMessage = "Subject is signed";
            if (lstrCheckMessage != "")
            {
                pstrSubmitFile_Failed += lstrCheckMessage + ";\n";
                mbSubmit = true;
                return true;
            }
            //No Validation Error on Subject, go with Visit Validation
            string lstrCRFObjectIDValue = ldrSubject["CRFOBJECTID"].ToString();
            #endregion

            //Verify the Visit 
            #region Visit Validation
            //Verify whether Followup Visit or Not
            if (pstrFollowupVisit != "")
            {
                mobjImp.GetFollowupVisitID(lstrCRFObjectIDValue, pstrFollowupVisit, ref pstrVisitID);
            }

            //Verify the Visit Locked or Cancelled
            DataRow ldrVisit = mobjImp.GetVisitDetails(lstrCRFObjectIDValue, pstrVisitID, ref pstrError);
            if (ldrVisit == null)
            {
                lstrCheckMessage = pstrError.ToString();
                pstrSubmitFile_Failed += lstrCheckMessage + ";\n";
                mbSubmit = true;
                //Dont return, instead look for Follow up Visits, will be writing later.
                //Check if it is a Follow up visit the get the actual Visit ID from Acceliant side.
                return false;
            }
            string lstrVisitStatus = ldrSubject["STATUS"].ToString();
            string lstrVisitLock = ldrSubject["LOCKSTATUS"].ToString();
            if (lstrVisitStatus == "A")
                lstrCheckMessage = "Visit is cancelled";
            else if (lstrVisitLock == "L")
                lstrCheckMessage = "Visit is locked";
            else if (lstrVisitLock == "H")
                lstrCheckMessage = "Visit is deleted";

            if (lstrCheckMessage != "")
            {
                pstrSubmitFile_Failed += lstrCheckMessage + ";\n";
                mbSubmit = true;
                return false;
            }
            #endregion
            //End of Visit Validation

            string lstrRecievedFromSubmit = "";
            //Directly go for Submitting the Data Values already got.
            if (mldateStatus == 0)
            {
                lstrRecievedFromSubmit = SubmitCRF(mstrSiteIDValue, mstrSiteTypeValue, lstrCRFObjectIDValue, pstrSubjectID, pstrVisitID, pstrSectionID, pstrSectionName, lstrFieldValue, pstrHeaderFldValue, pstrMRRow, lstrStatusValue, lstrMRStatusValue, IsMR, pstrTrialName, pstrLoginID);
            }
            else
            {
                lstrRecievedFromSubmit += "Row " + mllineNumber.ToString() + "Not Imported;\n";
            }

            string lstrFinalLog = "[" + mllineNumber.ToString() + "]  " + lstrRecievedFromSubmit;
            string[] arrSuccList = new string[] {   "Successfully submitted the data;", 
                                                    "Successfully updated the data;", 
                                                    "Successfully submitted the data;Successfully updated the data;",
                                                    "Successfully updated the data;Successfully submitted the data;",
                                                    "Successfully updated the data;Successfully updated the data;",
                                                    "Successfully submitted the data;Successfully submitted the data;"};
            if (lstrRecievedFromSubmit.CompareTo(arrSuccList[0]) != 0 &&
                lstrRecievedFromSubmit.CompareTo(arrSuccList[1]) != 0 &&
                lstrRecievedFromSubmit.CompareTo(arrSuccList[2]) != 0 &&
                lstrRecievedFromSubmit.CompareTo(arrSuccList[3]) != 0 &&
                lstrRecievedFromSubmit.CompareTo(arrSuccList[4]) != 0
                )
            {
                mbSubmit = false;
            }

            if (mbSubmit == false)
                pstrSubmitFile_Failed += lstrFinalLog + "\n";
            else
                pstrSubmitFile += lstrFinalLog + "\n";

            return mbSubmit;
        }
        /*
        -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name   : SubmitCRF
        Description     : This method used to Submit the field values into CRF Page
        Author : Balamurugan Velu
        Arguments : pstrSiteNumber, pstrSiteType, pstrCRFObjectID, pstrSubjectID, pstrVisitId, pstrSecId, pstrFieldValues,pstrHeaderFieldValues, pstrRowId, pstrUpdate, pstrMRUpdate
        Returns : success or error message
        ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        private string SubmitCRF(string pstrSiteNumber, string pstrSiteType, string pstrCRFObjectID, string pstrSubjectID, string pstrVisitId, string pstrSecId, string pstrSectionName, string pstrFieldValues, string pstrHeaderFieldValues, string pstrRowId, string pstrUpdate, string pstrMRUpdate, string strIsMR, string pstrTrialName, string pstrLoginID)
        {
            //  mobjSubmit = new SubmitHelper(pstrTrialName, pstrLoginID);
            string lstrFinalSubmitRet = "";
            string lstrRet = "";
            CRFHandler lobjCRFHandler = new CRFHandler();
            VisitManagement lobjVisitMgmt = new VisitManagement();
            SectionManagement lobjSecMgmt = new SectionManagement();
            StringHelper lobjStr = new StringHelper();
            try
            {
                string lstrsectionName = pstrSectionName;
                string lstrnumSectionToDisplay = pstrSecId;
                string lstrHeaderSectionName = "";
                string lstrEOF = "";
                string lstrXMLMRFileName = "";
                string lstrVisitIDofSection = pstrVisitId;
                string lstrfieldValues = pstrFieldValues;
                string lstrupdstatus = pstrUpdate;
                long lnumSiteID = 0;
                if (pstrSiteNumber != "")
                {
                    lnumSiteID = long.Parse(pstrSiteNumber);
                }

                bool lbMultiRec = strIsMR.ToUpper() == "YES" ? true : false;
                DataTable ldtblSRE = new DataTable();
                DataTable ldtblMRE = null;

                if (mobjSubmit.CheckHiddenSection(pstrCRFObjectID, pstrVisitId, pstrSecId))
                {
                    lstrFinalSubmitRet += "Section is hidden." + ";\n";
                    return lstrFinalSubmitRet;
                }
                if (mobjSubmit.CheckOptionalSection(pstrCRFObjectID, pstrVisitId, pstrSecId))
                {
                    lstrFinalSubmitRet += "Section is not associate with given site." + ";\n";
                    return lstrFinalSubmitRet;
                }

                lstrXMLMRFileName = "MR-" + lstrsectionName.Trim() + ".xml";

                //Paper Related and other, frame here, bvelu
                DataTable ldtblPaperInfo = null;
                string lstrFormFlowApp = mstrFormFlow.ToUpper() == "YES" ? "1" : "0";
                string lstrVisitType = string.Empty;
                lobjVisitMgmt.GetVisitType(pstrTrialName, pstrVisitId, mlVersionId.ToString(), ref lstrVisitType);
                if (pstrSiteType == "P")
                {
                    lstrFormFlowApp = "0";
                    ldtblPaperInfo = new DataTable();
                    ldtblPaperInfo.Columns.Add("PAPERTYPE");
                    ldtblPaperInfo.Columns.Add("PREVPASSENTERED");
                    ldtblPaperInfo.Columns.Add("CURRENTPASSLOGINID");
                    DataRow drow = ldtblPaperInfo.NewRow();
                    drow["PAPERTYPE"] = "SINGLE";
                    drow["PREVPASSENTERED"] = string.Empty;
                    drow["CURRENTPASSLOGINID"] = pstrLoginID;
                    ldtblPaperInfo.Rows.Add(drow);
                }

                if (lbMultiRec == true)
                {
                    #region Parsing and Submitting MRE Part
                    string lstrMRTABLENAME = "";
                    string lstrMRTABLEID = "";
                    lobjSecMgmt.GetMRTableNameAndID(pstrTrialName, pstrSecId, mlVersionId.ToString(), ref lstrMRTABLENAME, ref lstrMRTABLEID);
                    if (mobjImp.CheckMRRowCount(lstrMRTABLENAME, pstrCRFObjectID))
                    {
                        lstrFinalSubmitRet += "MR Rows cannot exceed more than 1000." + ";\n";
                        return lstrFinalSubmitRet;
                    }

                    string lstrMRFldName = "";
                    int chk = 0;
                    chk = lstrfieldValues.ToString().IndexOf("#@#", 1);
                    if (chk > 0)//For MR Part of MRE
                    {
                        Hashtable lhtblMRsplitFields = lobjStr.SplitString(lstrfieldValues.ToString(), "$/$");
                        bool lbMrPart = false;
                        ldtblMRE = new DataTable();
                        DataRow lobjSREDRow = ldtblSRE.NewRow();
                        DataRow lobjMREDRow = ldtblMRE.NewRow();
                        int rowid = -1;
                        //if (pstrRowId.ToString() != "0" || pstrRowId.ToString() != "")
                        if (pstrRowId.ToString() != "0" && pstrRowId.ToString() != "")
                        {
                            rowid = Convert.ToInt32(pstrRowId);
                        }
                        else
                        {
                            rowid = lobjSecMgmt.GetMaxRowCount(pstrTrialName, pstrCRFObjectID, pstrVisitId, pstrSecId, lstrMRTABLENAME);
                            rowid++;
                        }
                        ldtblMRE.Columns.Add("ROW_ID");

                        for (int j = 0; j < lhtblMRsplitFields.Count; j++)
                        {
                            int chk1 = 0;
                            chk1 = lhtblMRsplitFields[j].ToString().IndexOf("#@#", 1);
                            if (chk1 > 0)
                            {
                                lbMrPart = true;
                                lstrMRFldName = lhtblMRsplitFields[j].ToString().Substring(0, chk1);
                            }
                            else if (lbMrPart == false) //This is MR Part of MRE
                            {
                                Hashtable htblNonMRsplits = lobjStr.SplitString(lhtblMRsplitFields[j].ToString(), "#/@");
                                for (int k = 0; k < htblNonMRsplits.Count; k = k + 2)
                                {
                                    ldtblSRE.Columns.Add(htblNonMRsplits[k].ToString());
                                    if (htblNonMRsplits[k + 1] != null)
                                        lobjSREDRow[htblNonMRsplits[k].ToString()] = htblNonMRsplits[k + 1].ToString();
                                    else
                                        lobjSREDRow[htblNonMRsplits[k].ToString()] = "NULL";
                                }//for

                            }
                            else if (lbMrPart == true)
                            {
                                Hashtable htblMRsplits = lobjStr.SplitString(lhtblMRsplitFields[j].ToString(), "#/@");
                                for (int k = 0; k < htblMRsplits.Count; k = k + 2)
                                {
                                    ldtblMRE.Columns.Add(htblMRsplits[k].ToString());
                                    if (htblMRsplits[k + 1] != null)
                                        lobjMREDRow[htblMRsplits[k].ToString()] = htblMRsplits[k + 1].ToString();
                                    else
                                        lobjMREDRow[htblMRsplits[k].ToString()] = "NULL";
                                }//for

                            }//else
                        }

                        ldtblSRE.Rows.Add(lobjSREDRow);
                        ldtblMRE.Rows.Add(lobjMREDRow);
                        ldtblMRE.Rows[0]["ROW_ID"] = rowid;
                    }
                    //Above the values are split. Now Format and insert,So now the input parameters are split
                    //Below was moved from bottom to close queries even before submit header is called 
                    if (pstrRowId.ToString() == "1")
                    {
                        if (pstrMRUpdate != "NEW")
                        {
                            lstrRet = mobjImp.UpdateQueryForImport(pstrCRFObjectID, lstrVisitIDofSection, lstrnumSectionToDisplay, "1", "0", "0", pstrSiteType);
                        }
                    }
                    if (pstrSiteType == "P")
                    {
                        //Get Header Section Name for the Acceliant.
                        mobjImp.GetHeaderSectionName(pstrTrialName, mlVersionId.ToString(), ref lstrHeaderSectionName);
                        //Check if it is I record of MR then submit Header
                        if (pstrHeaderFieldValues != null && pstrHeaderFieldValues.Length > 0)
                        {
                            if (pstrRowId.ToString() == "1") // For MR call only when MR is 1
                            {
                                DataTable ldtblHeader = new DataTable();
                                lstrRet = GetDataTableForHeader(pstrHeaderFieldValues, ref ldtblHeader);
                                lobjCRFHandler.SubmitCRFData(pstrTrialName, "english", pstrCRFObjectID, pstrVisitId, pstrSecId, "CRF_" + lstrHeaderSectionName, lstrMRTABLENAME, ldtblHeader, null, null, null,
                                            SubmitFlag.Submit, lstrVisitType, mlVersionId.ToString(), true, ldtblPaperInfo, "UTB", pstrLoginID, lstrFormFlowApp, string.Empty, string.Empty,
                                            pstrSiteType, string.Empty);
                                //strFinalSubmitRet += objCRFHandler.GetReturnMessageForImport() + ";";
                            }
                        }//header
                    }
                    if (pstrMRUpdate != "NEW")
                    {
                        lobjCRFHandler.SubmitChangeData(pstrTrialName, "english", pstrCRFObjectID, pstrVisitId, pstrSecId, "CRF_" + lstrsectionName, lstrMRTABLENAME,
                            ldtblSRE, ldtblMRE, null, null, mlVersionId.ToString(), "Changed Data", "UTB", pstrLoginID, lstrVisitType, string.Empty, pstrSiteType, pstrRowId);
                    }
                    else
                    {
                        lobjCRFHandler.SubmitCRFData(pstrTrialName, "english", pstrCRFObjectID, pstrVisitId, pstrSecId, "CRF_" + lstrsectionName, lstrMRTABLENAME, ldtblSRE, null, null, ldtblMRE,
                                                    SubmitFlag.Submit, lstrVisitType, mlVersionId.ToString(), false, ldtblPaperInfo, "UTB", pstrLoginID, lstrFormFlowApp, string.Empty, string.Empty, pstrSiteType, string.Empty);
                    }
                    lstrFinalSubmitRet += lobjCRFHandler.GetReturnMessageForImport() + ";";
                    if (pstrRowId != "" && pstrRowId != "-1") // If MR Part proceed with submission
                    {
                        //Writing into CRFIMPORTLOG, bvelu,
                        //strRet = objImp.CreateImportLogs(pstrCRFObjectID, strVisitIDofSection, numSectionToDisplay, m_lImportJobID.ToString(), strEOF);
                        //if (pstrRowId.ToString() == "1")
                        lstrRet = mobjImp.InsertImportDataDetails(mlImportJobID.ToString(), lstrVisitIDofSection, lstrnumSectionToDisplay, pstrCRFObjectID);

                        if (lstrEOF.ToUpper() == "TRUE")
                            lstrRet = mobjSubmit.DeleteImportedLogs(mlImportJobID);
                    }
                    #endregion
                }
                else
                {
                    #region Parsing and Submitting SRE Part
                    //Multi Record = False
                    string lstrTABLENAME = "CRF_" + lstrsectionName.Trim();
                    DataRow lobjSREDRow = ldtblSRE.NewRow();
                    Hashtable htblsplitFields = lobjStr.SplitString(lstrfieldValues.ToString(), "$/$");
                    for (int j = 2; j < htblsplitFields.Count; j++)
                    {
                        Hashtable htblNonMRsplits = lobjStr.SplitString(htblsplitFields[j].ToString(), "#/@");
                        for (int k = 0; k < htblNonMRsplits.Count; k = k + 2)
                        {
                            ldtblSRE.Columns.Add(htblNonMRsplits[k].ToString());
                            if (htblNonMRsplits[k + 1] != null)
                                lobjSREDRow[htblNonMRsplits[k].ToString()] = htblNonMRsplits[k + 1].ToString();
                            else
                                lobjSREDRow[htblNonMRsplits[k].ToString()] = "NULL";

                        }//for
                    }
                    ldtblSRE.Rows.Add(lobjSREDRow);
                    //For paper Subject
                    if (pstrSiteType == "P")
                    {
                        //Get Header Section Name for the Acceliant.
                        mobjImp.GetHeaderSectionName(pstrTrialName, mlVersionId.ToString(), ref lstrHeaderSectionName);
                        if (pstrHeaderFieldValues != null && pstrHeaderFieldValues.Length > 0)
                        {
                            DataTable dtblHeader = new DataTable();
                            lstrRet = GetDataTableForHeader(pstrHeaderFieldValues, ref dtblHeader);
                            lobjCRFHandler.SubmitCRFData(pstrTrialName, "english", pstrCRFObjectID, pstrVisitId, pstrSecId, "CRF_" + lstrHeaderSectionName, "", dtblHeader, null, null, null,
                                        SubmitFlag.Submit, lstrVisitType, mlVersionId.ToString(), true, ldtblPaperInfo, "UTB", pstrLoginID, lstrFormFlowApp, string.Empty, string.Empty,
                                        pstrSiteType, string.Empty);
                            //strFinalSubmitRet += objCRFHandler.GetReturnMessageForImport() + ";";
                        }//header
                    }
                    if (lstrupdstatus != "NEW")
                    {
                        lobjCRFHandler.SubmitChangeData(pstrTrialName, "english", pstrCRFObjectID, pstrVisitId, pstrSecId, "CRF_" + lstrsectionName, "", ldtblSRE,
                                null, null, null, mlVersionId.ToString(), "Changed Data", "UTB", pstrLoginID, lstrVisitType, string.Empty, pstrSiteType, string.Empty);
                    }
                    else
                    {
                        lobjCRFHandler.SubmitCRFData(pstrTrialName, "english", pstrCRFObjectID, pstrVisitId, pstrSecId, "CRF_" + lstrsectionName, "", ldtblSRE,
                                null, null, ldtblMRE, SubmitFlag.Submit, lstrVisitType, mlVersionId.ToString(), false, ldtblPaperInfo, "UTB", pstrLoginID,
                                lstrFormFlowApp, string.Empty, string.Empty, pstrSiteType, string.Empty);
                    }

                    lstrFinalSubmitRet += lobjCRFHandler.GetReturnMessageForImport() + ";";
                    if (lstrupdstatus != "NEW")
                    {
                        lstrRet = mobjImp.UpdateQueryForImport(pstrCRFObjectID, lstrVisitIDofSection, lstrnumSectionToDisplay, "1", "0", "0", pstrSiteType);
                    }

                    //Writing into CRFIMPORTLOG, bvelu,
                    //strRet = objImp.CreateImportLogs(pstrCRFObjectID, strVisitIDofSection, numSectionToDisplay, m_lImportJobID.ToString(), strEOF);
                    //if (pstrRowId.ToString() == "1")
                    lstrRet = mobjImp.InsertImportDataDetails(mlImportJobID.ToString(), lstrVisitIDofSection, lstrnumSectionToDisplay, pstrCRFObjectID);

                    if (lstrEOF.ToUpper() == "TRUE")
                        lstrRet = mobjSubmit.DeleteImportedLogs(mlImportJobID);
                    #endregion
                }
                //end of NON MR Part
            }//try
            catch (Exception excp)
            {
                // WriteToLog("Exception in SubmitCRF = " + excp.InnerException.ToString());
                AccLogHandler.LogException(pstrTrialName, excp);
                lstrFinalSubmitRet = excp.Message.ToString();
            }
            finally
            {
            }
            return lstrFinalSubmitRet;
        }
        #endregion
        #region Date Functionalities
        /*
        --------------------------------------------------------------------------------------------------
        Function Name   : IsFieldLengthValidate
        Description     : This method used to validate field length
        Author          : Balamurugan Velu
        Arguments       : pstrFldDataType, plFieldLength
        Returns         : bool
        --------------------------------------------------------------------------------------------------
        */
        private bool IsFieldLengthValidate(string pstrFldDataType, ref string pstr, long plFieldLength)
        {
            if (pstrFldDataType == "T" || pstrFldDataType == "I" || pstrFldDataType == "F")
            {
                if (plFieldLength > 0)
                {
                    if (pstr.Length > plFieldLength)
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        /*
        --------------------------------------------------------------------------------------------------
        Function Name   : IsTimeValidate
        Description     : This method used to validate the time
        Author          : Balamurugan Velu
        Arguments       : pstrFldDataType
        Returns         : bool
        --------------------------------------------------------------------------------------------------
        */
        private bool IsTimeValidate(string pstrFldDataType, ref string pstr)
        {
            string strTime = "";
            if (pstrFldDataType.CompareTo("H") == 0)
            {
                strTime = pstr.Replace(":", "");
                if ((strTime.Length != 4) && (strTime.Length != 0))
                {
                    mstrError = mstrError + "- Invalid time data";
                    mldateStatus = 1; //Setting as Invalid Time Format
                    return false;
                }
                else
                {
                    //Pending Need to Do
                    long lHour = Convert.ToInt64(pstr.Substring(0, 2));
                    long lMin = Convert.ToInt64(pstr.Substring(2, 2));
                    if ((lHour > 23 || lHour < 0) || (lMin > 60 || lMin < 0))
                    {
                        mstrError = mstrError + "- Invalid time data";
                        mldateStatus = 1; //Setting as Invalid Time Format
                        return false;
                    }
                }
            }
            return true;
        }

        /*
        ------------------------------------------------------------------------------------------------------------------------------------
        Function Name   : IsDateValidate
        Description     : This method used to validate the date
        Author          : Balamurugan Velu
        Arguments       : pstrFldDataType, p_lCounter, Dictionary<long, long> p_dictDateFormat, l_lRowIndex, l_lLineCount, string pRetStr
        Returns         : bool
        ------------------------------------------------------------------------------------------------------------------------------------
        */
        private bool IsDateValidate(string pstrFldDataType, long p_lCounter, ref Dictionary<long, long> p_dictDateFormat, long l_lRowIndex, long l_lLineCount, ref string pRetStr)
        {
            long lDateFormat = -1;
            if (pstrFldDataType.CompareTo("D") == 0)
                lDateFormat = 1;
            else if (pstrFldDataType.CompareTo("C") == 0)
                lDateFormat = 2;
            else if (pstrFldDataType.CompareTo("Y") == 0)
                lDateFormat = 3;
            else if (pstrFldDataType.CompareTo("E") == 0)
                lDateFormat = 4;

            //Code for Date Validation starts here.....bvelu
            if (pstrFldDataType.CompareTo("E") == 0 || pstrFldDataType.CompareTo("D") == 0 || pstrFldDataType.CompareTo("Y") == 0 || pstrFldDataType.CompareTo("C") == 0)
            {
                if (p_lCounter == 1)
                {
                    p_dictDateFormat.Add(l_lRowIndex, lDateFormat);
                }
                else
                {
                    p_dictDateFormat.TryGetValue(l_lRowIndex, out lDateFormat);
                }
                //user is able to import the data even the date foramt is enter wrong in flatfile
                if (mf_CheckPrimaryDateFormat(pRetStr, lDateFormat) == false)
                {
                    string dateValid = "Invalid Date Format in row %d " + l_lLineCount.ToString();
                    mstrError = mstrError + "- Invalid date format";
                    mldateStatus = 1;
                    return false;
                }
                else
                {
                    //user is able to import the data even the date foramt is enter wrong in flatfile
                    string l_strYear = "";
                    string l_strMM = "";
                    string l_strDD = "";
                    pRetStr = pRetStr.Replace("/", "");
                    pRetStr = pRetStr.Replace("-", "");
                    pRetStr = pRetStr.Replace(" ", "");

                    if (pRetStr.Length >= 8)
                    {
                        string temp = pRetStr;
                        if (lDateFormat == 3)
                        {
                            l_strYear = temp.Substring(0, 4);
                            l_strMM = temp.Substring(4, 2);
                            l_strDD = temp.Substring(6, 2);
                        }
                        else if (lDateFormat == 1)
                        {
                            l_strMM = temp.Substring(0, 2);
                            l_strDD = temp.Substring(2, 2);
                            l_strYear = temp.Substring(4, 4);
                        }
                        else if (lDateFormat == 2)
                        {
                            l_strDD = temp.Substring(0, 2);
                            l_strMM = temp.Substring(2, 2);
                            l_strYear = temp.Substring(4, 4);
                            //strFlatFileValue=l_strDD+"/"+l_strMM+"/"+l_strYear;
                        }
                        else if (lDateFormat == 4)
                        {
                            l_strDD = temp.Substring(0, 2);
                            l_strMM = temp.Substring(2, 3);
                            l_strYear = temp.Substring(5, 4);
                        }
                        if ((pstrFldDataType == "D") || (pstrFldDataType == "C") || (pstrFldDataType == "Y"))
                        {
                            if (lDateFormat == 4)
                            {
                                long i, pos = 0;
                                string[] Months = new string[] { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC", "999" };
                                for (i = 0; i < 12; i++)
                                {
                                    if (l_strMM.CompareTo(Months[i]) == 0)
                                    {
                                        pos = i;
                                        break;
                                    }
                                }
                                pos = pos + 1;

                                if (l_strDD.Length > 0)
                                {
                                    if (pstrFldDataType == "D")
                                    {
                                        pRetStr = pos.ToString() + "/" + l_strDD + "/" + l_strYear;
                                    }
                                    else if (pstrFldDataType == "C")
                                    {
                                        pRetStr = l_strDD + "/" + pos.ToString() + "/" + l_strYear;
                                    }
                                    else if (pstrFldDataType == "Y")
                                    {
                                        pRetStr = l_strYear + "/" + pos.ToString() + "/" + l_strDD;
                                    }

                                }
                                else
                                {
                                    string csD = "";
                                    string csM = "";
                                    string csY = "";
                                    csD = pRetStr.Substring(0, 2) + "/";
                                    csM = pRetStr.Substring(2, 2) + "/";
                                    csY = pRetStr.Substring(4, 4);
                                    pRetStr = csD + csM + csY;
                                }
                            }
                            else
                            {
                                if (pstrFldDataType == "D")
                                    pRetStr = l_strMM + "/" + l_strDD + "/" + l_strYear;
                                else if (pstrFldDataType == "C")
                                    pRetStr = l_strDD + "/" + l_strMM + "/" + l_strYear;
                                else if (pstrFldDataType == "Y")
                                    pRetStr = l_strYear + "/" + l_strMM + "/" + l_strDD;
                            }

                            bool check = false;
                            if (pstrFldDataType == "D")
                            {
                                check = mf_CheckForProperDate(ref pRetStr, 1);
                            }
                            else if (pstrFldDataType == "C")
                            {
                                check = mf_CheckForProperDate(ref pRetStr, 2);
                            }
                            else if (pstrFldDataType == "Y")
                            {
                                check = mf_CheckForProperDate(ref pRetStr, 3);
                            }

                            if ((pRetStr.Length == 10))
                            {
                                if (pRetStr.IndexOf("99") >= 0)
                                    check = true;
                            }
                            if (pRetStr.Length < 5)
                                check = true;
                            if (check == false)
                            {
                                string dateValid = "Invalid Date Format in row %d " + l_lLineCount.ToString();
                                mstrError = mstrError + "- Invalid date format";
                                mldateStatus = 1;
                                return false;
                            }
                        }
                        else if (pstrFldDataType == "E")
                        {
                            if (lDateFormat != 4)
                            {
                                long lenvar = l_strMM.Length;
                                string[] Months = new string[] { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC", "999" };
                                if (lenvar > 13)
                                    lenvar = 13;
                                //The Following line is modified to Insert the Date data in right format i.e., dd-mon-yyyy format. Durga on 27/Aug/04
                                if (l_strDD.Length > 0)
                                    pRetStr = l_strDD + "-" + Months[lenvar - 1] + "-" + l_strYear;
                                else
                                {
                                    string csD = "";
                                    string csM = "";
                                    string csY = "";
                                    csD = pRetStr.Substring(0, 2) + "-";
                                    csM = pRetStr.Substring(2, 3) + "-";
                                    csY = pRetStr.Substring(5, 4);
                                    pRetStr = csD + csM + csY;
                                }

                            }
                            else
                            {
                                pRetStr = l_strDD + "-" + l_strMM + "-" + l_strYear;
                            }

                            bool check = mf_CheckForProperDate(ref pRetStr, 4);
                            if (pRetStr.Length == 11)
                            {
                                if (pRetStr.IndexOf("99") >= 0)
                                    check = true;
                            }
                            if (pRetStr.Length < 5)
                                check = true;
                            if (check == false)
                            {
                                string dateValid = "Invalid Date Format in row %d " + l_lLineCount.ToString();
                                mstrError = mstrError + "- Invalid date format";
                                mldateStatus = 1;
                                return false;
                            }
                        }
                    }
                }
            }/*Code for Date Validation ends here*/
            return true;
        }

        /*
        ------------------------------------------------------------------------------------------------------------------------------------
        Function Name   : mf_CheckPrimaryDateFormat
        Description     : This method used to check the Primary Date Format
        Author          : Balamurugan Velu
        Arguments       : pstrDate, plDateFormat
        Returns         : bool
        ------------------------------------------------------------------------------------------------------------------------------------
        */
        private bool mf_CheckPrimaryDateFormat(string pstrDate, long plDateFormat)
        {
            bool bValidPrimaryDateFormat = false;
            int nDateLength = pstrDate.Length;
            if (nDateLength > 0)
            {
                pstrDate = pstrDate.Trim();
            }

            if (pstrDate.CompareTo("") == 0)
                return true;

            switch (plDateFormat)
            {
                case 1: //DATE1 Format : MM/DD/YYYY
                case 2: //DATE2 Format : DD/MM/YYYY
                    {
                        if ((nDateLength == 8) || (nDateLength == 10))
                        {
                            if (nDateLength == 10)
                            {
                                if ((pstrDate.Substring(2, 1) == "/") && (pstrDate.Substring(5, 1) == "/"))
                                    bValidPrimaryDateFormat = true;
                            }
                            else
                                bValidPrimaryDateFormat = true;
                        }
                        break;
                    }
                case 3: //DATE3 Format : YYYY/MM/DD
                    {
                        if ((nDateLength == 8) || (nDateLength == 10))
                        {
                            if (nDateLength == 10)
                            {
                                if ((pstrDate.Substring(4, 1) == "/") && (pstrDate.Substring(7, 1) == "/"))
                                    bValidPrimaryDateFormat = true;
                            }
                            else
                                bValidPrimaryDateFormat = true;
                        }
                        break;
                    }
                case 4: //DATE4 Format : DD-MON-YYYY
                    {
                        if (nDateLength == 11)
                        {
                            if ((pstrDate.Substring(2, 1) == "-") && (pstrDate.Substring(6, 1) == "-"))
                                bValidPrimaryDateFormat = true;

                            if (bValidPrimaryDateFormat)
                            {
                                string strDate4Month = pstrDate.Substring(3, 3);
                                if (char.IsLetterOrDigit(strDate4Month, 1) == false)
                                {
                                    return false;
                                }
                            }
                        }
                        break;
                    }
            }

            if (bValidPrimaryDateFormat)
            {
                pstrDate = pstrDate.Replace("/", "");
                pstrDate = pstrDate.Replace("-", "");
                pstrDate = pstrDate.Replace(" ", "");
                pstrDate = pstrDate.Trim();
                long lDateTrimLength = pstrDate.Length;

                if ((plDateFormat == 4) && (lDateTrimLength != 9))
                    return false;

                if ((plDateFormat != 4) && (lDateTrimLength != 8))
                    return false;

                string chDateChar;

                for (int nIndex = 0; nIndex < lDateTrimLength; nIndex++)
                {
                    chDateChar = pstrDate.Substring(nIndex, 1);
                    if ((plDateFormat == 4) && ((nIndex == 2) || (nIndex == 3) || (nIndex == 4)))
                    {
                        if (Char.IsDigit(chDateChar, 0))
                            return false;
                        continue;
                    }

                    if (!Char.IsDigit(chDateChar, 0))
                        return true;
                }
            }

            return bValidPrimaryDateFormat;
        }

        /*
        -------------------------------------------------------------------------------
        Function Name   : mf_CheckForProperDate
        Description     : This method used to check for the Proper Date
        Author          : Balamurugan Velu
        Arguments       : pstrOpText, plDateFormat
        Returns         : bool
        -------------------------------------------------------------------------------
        */
        private bool mf_CheckForProperDate(ref string pstrOpText, long plDateFormat)
        {
            StringHelper mobjStr = new StringHelper();
            long l_Day = 0;
            long l_Year = 0;
            long l_MonthNumber = 0;
            string strDate = pstrOpText;
            //op2Text += "^";
            bool l_IsValidDate = false;

            if (plDateFormat == 1) //Format is MM/DD/YYYY
            {
                l_MonthNumber = Convert.ToInt64(mobjStr.GetSubStrByToken(ref strDate, "/"));
                l_Day = Convert.ToInt64(mobjStr.GetSubStrByToken(ref strDate, "/"));
                l_Year = Convert.ToInt64(strDate);
                l_IsValidDate = mf_ValidateDate(l_Day, l_MonthNumber, l_Year, 1);
                if (l_IsValidDate)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if (plDateFormat == 2) //Format is DD/MM/YYYY
            {
                l_Day = Convert.ToInt64(mobjStr.GetSubStrByToken(ref strDate, "/"));
                l_MonthNumber = Convert.ToInt64(mobjStr.GetSubStrByToken(ref strDate, "/"));
                l_Year = Convert.ToInt64(strDate);
            }
            else if (plDateFormat == 3) //Format is YYYY/MM/DD
            {
                l_Year = Convert.ToInt64(mobjStr.GetSubStrByToken(ref strDate, "/"));
                l_MonthNumber = Convert.ToInt64(mobjStr.GetSubStrByToken(ref strDate, "/"));
                l_Day = Convert.ToInt64(strDate);
            }
            else if (plDateFormat == 4) //Format is DD-MON-YYYY
            {
                l_Day = Convert.ToInt64(mobjStr.GetSubStrByToken(ref strDate, "-"));
                string strMonth = mobjStr.GetSubStrByToken(ref strDate, "-");
                mf_GetMonthNumber(ref strMonth, ref l_MonthNumber);
                l_Year = Convert.ToInt64(strDate);
            }
            l_IsValidDate = mf_ValidateDate(l_Day, l_MonthNumber, l_Year, 0);
            if (l_IsValidDate)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /*
        -------------------------------------------------------------------------------
        Function Name   : mf_ValidateDate
        Description     : This method used to Validate the Date
        Author          : Balamurugan Velu
        Arguments       : pl_Day, pl_Month, pl_Year, pl_Option
        Returns         : bool
        -------------------------------------------------------------------------------
        */
        private bool mf_ValidateDate(long pl_Day, long pl_Month, long pl_Year, int pl_Option)
        {
            long l_Remainder;
            l_Remainder = pl_Year % 4;
            // Discard bad dates at the very beginning
            if ((pl_Day > 31) || (pl_Day < 1) || (pl_Month < 1) || (pl_Month > 12) || (pl_Year < 1900) || (pl_Year > 2100))
            {
                return false;
            }

            // No Of Days in February cannot be more than 28, unless it is a leap year
            if (((pl_Month == 2) && (pl_Day > 28)) && (l_Remainder != 0))
            {
                return false;
            }

            // No Of Days in February cannot be more than 29, for a leap year
            if (((pl_Month == 2) && (pl_Day > 29)) && (l_Remainder == 0))
            {
                return false;
            }

            // Check whether no. of days are proper in a month
            if (((pl_Month == 4) || (pl_Month == 6) || (pl_Month == 9) || (pl_Month == 11)) && (pl_Day == 31))
            {
                return false;
            }
            return true;
        }

        /*
        -------------------------------------------------------------------------------
        Function Name   : mf_GetMonthNumber
        Description     : This method used to Get the index of the Month
        Author          : Balamurugan Velu
        Arguments       : pstrToken, pl_retMonthNumber
        Returns         : bool
        -------------------------------------------------------------------------------
        */
        private bool mf_GetMonthNumber(ref string pstrToken, ref long pl_retMonthNumber)
        {
            string[] Months = new string[] { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC" };
            for (long l_Count = 0; l_Count < 12; l_Count++)
            {
                if (Months[l_Count].CompareTo(pstrToken.ToUpper()) == 0)
                {
                    pl_retMonthNumber = l_Count + 1;
                    return true;
                }
            }
            return false;
        }
        #endregion
        /*
       --------------------------------------------------------------------------------------------------
       Function Name   : GetDataRowIndexFromString
       Description     : This method used to get Row Index for the String in a file
       Author          : Balamurugan Velu
       Arguments       : pstrSource 
       Returns         : int
       --------------------------------------------------------------------------------------------------
       */
        private int GetDataRowIndexFromString(string pstrSource)
        {
            int idxLeft = -1;
            int idxRight = -1;
            if (pstrSource.Length > 0)
            {
                String strRowIndex = "";
                idxLeft = pstrSource.IndexOf("[");
                if (idxLeft == -1)
                    return -1;
                if (idxLeft >= 0)
                    idxRight = pstrSource.IndexOf("]");
                if (idxRight > idxLeft)
                    strRowIndex = pstrSource.Substring(idxLeft + 1, idxRight - 1); // For taking consideration of more than 10 rows also, bvelu
                return Convert.ToInt32(strRowIndex);
            }
            return -1;
        }
        /*
       --------------------------------------------------------------------------------------------------
       Function Name   : CheckForSpecialChars
       Description     : This method used to verify the special characters in a string
       Author          : Balamurugan Velu
       Arguments       : pstrItemName, p_bForSubjectID
       Returns         : bool
       --------------------------------------------------------------------------------------------------
       */
        private bool CheckForSpecialChars(string pstrItemName, bool p_bForSubjectID)
        {
            string l_strInvalidEntriesForSubjectID = "\"/;<>(),*+=~!@%&,:\"[]{#}\\|.^?$\'";
            string l_strInvalidEntries = "-\"/;<>(),*+=~!@%&,:\"[]{#}\\|.^?$\'";
            char[] ch1 = pstrItemName.ToCharArray();
            int index = 0;
            string strInvalid = "";
            if (p_bForSubjectID)
                strInvalid = l_strInvalidEntriesForSubjectID;
            else
                strInvalid = l_strInvalidEntries;
            while (index < ch1.Length)
            {
                int nPos = strInvalid.IndexOf(ch1[index]);
                if (nPos != -1)
                {
                    return true;
                }
                index++;
            }
            return false;
        }
        /*
       --------------------------------------------------------------------------------------------------
       Function Name   : CreateSubjectFromImport
       Description     : This method used to Create Subject for given Subject Identifier
       Author          : Balamurugan Velu
       Arguments       : pstrSiteID, pstrSiteIdentifier, pstrSubID, pstrInitialVal, pstrScreenDateVal 
       Returns         : CRFObjectID
       --------------------------------------------------------------------------------------------------
       */
        bool CreateSubjectFromImport(string pstrSiteID, string pstrSiteIdentifier, string pstrSubID, string pstrInitialVal, string pstrScreenDateVal, ref long plCRFObjId, string pstrTrialname, string pstrLoginID)
        {
            try
            {
                string strError = string.Empty;
                Subject objSubject = new Subject();
                string strCRFObjectID = mobjSubmit.GetCRFSeqID(pstrTrialname);
                DateTime _date;
                string day = "";
                _date = DateTime.Parse(pstrScreenDateVal);
                day = _date.ToString("dd-MMM-yyyy");

                if (objSubject.CreateSubject(pstrTrialname, pstrLoginID, "English", pstrSubID, day, pstrInitialVal, pstrSiteID, strCRFObjectID, "UTB", pstrSiteIdentifier,
                                        "EDC", null, null, ref strError) == true)
                {
                    plCRFObjId = Convert.ToInt64(strCRFObjectID);
                }
                else if (mobjImp.GetCRFObjectID(pstrSubID, mlVersionId.ToString(), mstrFormFlow, ref plCRFObjId) == true)
                {
                    return true;
                }

            }
            catch (Exception exCreateSubjectFromImport)
            {
                AccLogHandler.LogMessage("", exCreateSubjectFromImport.Message.ToString());
                return false;
            }
            return true;
        }
        /*
        --------------------------------------------------------------------------------------------------
        Function Name   : GetDataTableForHeader
        Description     : This method used to get Values for header Table
        Author          : Balamurugan Velu
        Arguments       : pstrHeaderFields 
        Returns         : pdtblHeader
        --------------------------------------------------------------------------------------------------
        */
        private string GetDataTableForHeader(string pstrHeaderFields, ref DataTable pdtblHeader)
        {
            StringHelper mobjStr = new StringHelper();
            try
            {
                Hashtable htblsplitFields = mobjStr.SplitString(pstrHeaderFields, "$/$");
                DataRow objHeaderRow = pdtblHeader.NewRow();
                for (int i = 0; i < htblsplitFields.Count; i++)
                {
                    Hashtable htblHeaderFieldName = mobjStr.SplitString(htblsplitFields[i].ToString(), "#/@");
                    pdtblHeader.Columns.Add(htblHeaderFieldName[0].ToString());
                    objHeaderRow[htblHeaderFieldName[0].ToString()] = htblHeaderFieldName[1].ToString();
                }
                pdtblHeader.Rows.Add(objHeaderRow);
                return "SUCCESS";
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException("", excp);
                return "FAILURE";
            }
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : ShowImportLog
       Description : To List Import log for a particular page
       Author : GOWRISHANKAR S
       Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords
       Returns : DataTable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public DataTable ShowImportLog(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblPrintLog = new DataTable();
            string strSelectQuery = string.Empty;
            string strSelectQueryCount = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT IMPORTID, CREATIONDATE, CREATEDBY, SUBMITTEDBY, STATUS, FILENAME, MAPNAME, CTVERSION, COMMENTS, RANK FROM ";

                strSelectQuery = strSelectQuery + "(SELECT IMPORTID, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "TO_CHAR(CREATIONDATE, 'DD-MON-YYYY HH24:MI') AS CREATIONDATE, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "CONVERT(VARCHAR,CREATIONDATE,110) + ' ' +  CONVERT(VARCHAR,CREATIONDATE,108) CREATIONDATE, ";
                strSelectQuery = strSelectQuery + "CREATEDBY, SUBMITTEDBY, STATUS, FILENAME, MAPNAME, CTVERSION, COMMENTS, row_number() OVER(ORDER BY " + pstrSortExpression + ") AS RANK FROM IMPORTJOBLOG ";
                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                }
                strSelectQuery = strSelectQuery + " ) A ";
                strSelectQueryCount = strSelectQuery;
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " ORDER BY RANK ASC ";
                dtblPrintLog = objDBHelper.FillDataTable(strSelectQueryCount);
                intTotalRecords = dtblPrintLog.Rows.Count;
                dtblPrintLog.Clear();
                dtblPrintLog = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
                objDBHelper = null;
            }
            return dtblPrintLog;
        }
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : DeleteData
      Description : This Method is used to Delete Imported Subject Data
      Author : GOWRISHANKAR S
      Arguments : pstrTrialName, pstrLoginID, pstrLanguage, pstrImportIds
      Returns : bool
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public bool DeleteData(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrImportIds, ref string pstrErrorMessage)
        {
            DBHelper objDBHelper = null;
            IDbConnection objConn = null;
            IDbTransaction objTrans = null;

            SectionManagement objSection = null;
            bool lblnDeleteStatus = false;
            StringBuilder lstrSelectQuery = null;
            DataTable ldtblImportSubjectDetails = null;
            DataTable ldtblImportSubjectSections = null;
            int lintSubjectLoop = 0;
            int lintSectionLoop = 0;
            int lintCrfObjectID = 0;
            int lintVisitID = 0;
            int lintSectionID = 0;
            int lintVersionID = 0;
            int lintSectionType = 0;
            int lintFormVisitSectionID = 0;
            string lstrSectionStatus = string.Empty;
            string lstrMonitorStatus = string.Empty;
            string lstrLockStatus = string.Empty;
            string lstrSectionESignStatus = string.Empty;
            string lstrSectionName = string.Empty;
            string lstrTableNametoDelete = string.Empty;
            string lstrMRTableName = string.Empty;
            string lstrMRTableID = string.Empty;
            string lstrFileXMLMRFileName = string.Empty;
            string lstrSiteType = string.Empty;
            string lstrResourceDesc = string.Empty;
            string lstrMsgSectionDeleted = string.Empty;
            string lstrMsgDeletedByImport = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                //lstrMsgSectionDeleted = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_SECTIONDELETED", ref lstrResourceDesc);
                lstrMsgSectionDeleted = "RES_LBL_SECTIONDELETED";
                lstrMsgDeletedByImport = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_IMPORTDELETE", ref lstrResourceDesc);
                objSection = new SectionManagement();
                objDBHelper = new DBHelper(pstrTrialName);
                Query objQuery = new Query();
                lstrSelectQuery = new StringBuilder();
                lstrSelectQuery.Length = 0;
                lstrSelectQuery.Append("SELECT DISTINCT IMPORTDATAIDENTITY.CRFOBJECTID, IMPORTDATAIDENTITY.VISITID, IMPORTDATAIDENTITY.SECTIONID, ");
                lstrSelectQuery.Append("ALLSECTIONLIST.SECTIONTYPE, ALLSECTIONLIST.SECTIONNAME, CRFDATA.VERSIONID, SITE.SITETYPE FROM IMPORTDATAIDENTITY ");
                lstrSelectQuery.Append("INNER JOIN ALLSECTIONLIST ON ALLSECTIONLIST.SECTIONID = IMPORTDATAIDENTITY.SECTIONID ");
                lstrSelectQuery.Append("INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = IMPORTDATAIDENTITY.CRFOBJECTID ");
                lstrSelectQuery.Append("INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ");
                lstrSelectQuery.Append("WHERE IMPORTID  IN (");
                lstrSelectQuery.Append(pstrImportIds);
                lstrSelectQuery.Append(")");
                ldtblImportSubjectDetails = objDBHelper.FillDataTable(lstrSelectQuery.ToString());
                if (ldtblImportSubjectDetails.Rows.Count > 0)
                {
                    objConn = objDBHelper.GetConnObject();
                    objTrans = objConn.BeginTransaction();
                    for (lintSubjectLoop = 0; lintSubjectLoop < ldtblImportSubjectDetails.Rows.Count; lintSubjectLoop++)
                    {
                        lintCrfObjectID = Convert.ToInt32(ldtblImportSubjectDetails.Rows[lintSubjectLoop]["CRFOBJECTID"]);
                        lintVisitID = Convert.ToInt32(ldtblImportSubjectDetails.Rows[lintSubjectLoop]["VISITID"]);
                        lintSectionID = Convert.ToInt32(ldtblImportSubjectDetails.Rows[lintSubjectLoop]["SECTIONID"]);
                        lintSectionType = Convert.ToInt32(ldtblImportSubjectDetails.Rows[lintSubjectLoop]["SECTIONTYPE"]);
                        lstrSectionName = Convert.ToString(ldtblImportSubjectDetails.Rows[lintSubjectLoop]["SECTIONNAME"]);
                        lintVersionID = Convert.ToInt32(ldtblImportSubjectDetails.Rows[lintSubjectLoop]["VERSIONID"]);
                        lstrSiteType = Convert.ToString(ldtblImportSubjectDetails.Rows[lintSubjectLoop]["SITETYPE"]);
                        lstrSelectQuery.Length = 0;
                        lstrSelectQuery.Append("SELECT CRFVISITSECTIONS.SECTIONID, ESIGSTATUS, STATUS, LOCKSTATUS, MONITORSTATUS, ALLSECTIONLIST.SECTIONNAME, ");
                        lstrSelectQuery.Append("CASE ALLSECTIONLIST.SECTIONTYPE WHEN 0 THEN 'SRE' WHEN 1 THEN 'MRE' WHEN 2 THEN 'PUREMRE' END AS SECTIONTYPE FROM CRFVISITSECTIONS ");
                        lstrSelectQuery.Append("INNER JOIN ALLSECTIONLIST ON ALLSECTIONLIST.SECTIONID = CRFVISITSECTIONS.SECTIONID ");
                        lstrSelectQuery.Append(" WHERE CRFVISITSECTIONS.CRFOBJECTID=");
                        lstrSelectQuery.Append(lintCrfObjectID.ToString());
                        lstrSelectQuery.Append(" AND CRFVISITSECTIONS.VISITID=");
                        lstrSelectQuery.Append(lintVisitID.ToString());
                        ldtblImportSubjectSections = objDBHelper.FillDataTable(lstrSelectQuery.ToString());
                        if (ldtblImportSubjectSections.Rows.Count > 0)
                        {
                            for (lintSectionLoop = 0; lintSectionLoop < ldtblImportSubjectSections.Rows.Count; lintSectionLoop++)
                            {
                                lintFormVisitSectionID = Convert.ToInt32(ldtblImportSubjectSections.Rows[lintSectionLoop]["SECTIONID"]);
                                lstrSectionESignStatus = Convert.ToString(ldtblImportSubjectSections.Rows[lintSectionLoop]["ESIGSTATUS"]);
                                lstrSectionStatus = Convert.ToString(ldtblImportSubjectSections.Rows[lintSectionLoop]["STATUS"]);
                                lstrLockStatus = Convert.ToString(ldtblImportSubjectSections.Rows[lintSectionLoop]["LOCKSTATUS"]);
                                lstrMonitorStatus = Convert.ToString(ldtblImportSubjectSections.Rows[lintSectionLoop]["MONITORSTATUS"]);
                                if (lstrSectionESignStatus != "SD" && (lstrSectionStatus == "I" || lstrSectionStatus == "C") && (lstrMonitorStatus == "N") && (lstrLockStatus != "L"))
                                {
                                    //Call section delete method
                                    objSection.DeleteUndeleteSection(pstrTrialName, pstrLoginID, lintCrfObjectID.ToString(), lintVisitID.ToString(),
                                        lintFormVisitSectionID.ToString(), Convert.ToString(ldtblImportSubjectSections.Rows[lintSectionLoop]["SECTIONNAME"]),
                                        lintVersionID.ToString(), lstrSiteType, Convert.ToString(ldtblImportSubjectSections.Rows[lintSectionLoop]["SECTIONTYPE"]),
                                        "Visit", "Delete", objDBHelper, objTrans, ref lblnDeleteStatus);

                                    objQuery.DeleteQuery(pstrTrialName, pstrLanguage, pstrLoginID, lintCrfObjectID.ToString(), lintVisitID.ToString(), lintFormVisitSectionID.ToString(), lstrMsgDeletedByImport, lstrMsgSectionDeleted, lstrMsgDeletedByImport, lstrSiteType, "Subject", objDBHelper, objTrans, ref lblnDeleteStatus);
                                }
                                else
                                {
                                    if (lstrLockStatus == "L")
                                    {
                                        pstrErrorMessage = "LOCKED";
                                        objTrans.Rollback();
                                        lblnDeleteStatus = false;
                                        return lblnDeleteStatus;
                                    }
                                }
                            }
                        }
                    } // end of for Subject loop
                } // end of if -- ldtblImportSubjectDetails.Rows.Count > 0
                lstrSelectQuery.Length = 0;
                lstrSelectQuery.Append("UPDATE IMPORTJOBLOG SET STATUS = 'DELETED' WHERE IMPORTID IN (" + pstrImportIds + ")");
                objDBHelper.ExecuteNonQuery(lstrSelectQuery.ToString(), objTrans);
                objTrans.Commit();
                lblnDeleteStatus = true;
            }
            catch (Exception ExDeleteData)
            {
                objTrans.Rollback();
                lblnDeleteStatus = false;
                AccLogHandler.LogException(pstrTrialName, ExDeleteData);
            }
            finally
            {
                objDBHelper = null;
                objSection = null;
            }
            return lblnDeleteStatus;
        }
    }
}
