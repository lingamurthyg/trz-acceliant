/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TrialManagement
File Name : TrialManagement.cs
Type : Business Object 
Description : This class is used to get and set Trial related activities
Author : PRAKASH NATARAJAN
Copyright : Trianz
Current Version : 0.00
Created on : 31-Mar-2016
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date               Author              Change Description
0.1         11-Sep-2012     
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;
using System.Xml;
using System.IO;
using System.Web;
using Acceliant.CoreLibrary;
using Acceliant.EventHandler;

namespace Acceliant.CoreLibrary
{
   public class TrialManagement
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strTrialID = string.Empty;
        string strTrialsSite = string.Empty;
        string strTrialsSiteID = string.Empty;
        string strTrialName = string.Empty;
        string strTrialUsers = string.Empty;
        string strSchBackup = string.Empty;
        string strUserTimeZone = string.Empty;

        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetTrialList
       Description   : Method to Get the Triallist
       Author        : PRAKASH NATARAJAN
       Arguments     : pstrLoginID,pstrClientID, pstrAdditionalWhereCondition, pstrSortExpression, pintStartNum, pintEndNum, ref intTotalRecords
       Returns       : Datatable
       ----------------------------------------------------------------------------------------------
       */
        public DataTable GetTrialList(string pstrLoginID, string pstrClientID, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblTrials = new DataTable();
            string strSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper();  

                strSelectQuery = "SELECT TRIALID, TRIALNAME, TRIALSTATUS, TRIALTYPE, RANK FROM ";
                strSelectQuery = strSelectQuery + "(SELECT TRIALID, TRIALNAME, TRIALSTATUS, TRIALTYPE, row_number() over(Order BY " + pstrSortExpression + ") AS RANK FROM ";
                strSelectQuery = strSelectQuery + "(SELECT CTTRIALS.TRIALID, CTTRIALS.TRIALNAME, CASE CTTRIALS.STATUS WHEN 'P' THEN 'ACTIVE' WHEN 'R' THEN 'SUSPENDED'";
                strSelectQuery = strSelectQuery + " WHEN 'S' THEN 'CLOSED' WHEN 'T' THEN 'TERMINATED' END AS TRIALSTATUS, ";
                strSelectQuery = strSelectQuery + "CASE (select cttrialterms.keyValue from cttrialterms where CTTRIALS.trialid=cttrialterms.trialid and cttrialterms.keyname='TRIALPAPER')  ";
                strSelectQuery = strSelectQuery + "WHEN 'No' THEN 'EDC' ELSE (select cttrialterms.keyValue from cttrialterms where CTTRIALS.trialid=cttrialterms.trialid and cttrialterms.keyname='TRIALPAPER') END AS TRIALTYPE ";
                strSelectQuery = strSelectQuery + "FROM CTTRIALS ";
                strSelectQuery = strSelectQuery + "INNER JOIN CTTRIALUSERS ON CTTRIALUSERS.TRIALID = CTTRIALS.TRIALID WHERE CTTRIALS.CLIENTID= '" + pstrClientID + "' AND CTTRIALUSERS.LOGINID='" + pstrLoginID + "' ) A ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                strSelectQuery = strSelectQuery + ") B ";

                dtblTrials = objDBHelper.FillDataTable(strSelectQuery);
                intTotalRecords = dtblTrials.Rows.Count;
                dtblTrials = new DataTable();
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                dtblTrials = objDBHelper.FillDataTable(strSelectQuery);


            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrClientID, ex);
            }
            return dtblTrials;
        }
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : GetAllTrialList
      Description   : Method to Get All Triallist
      Author        : PRAKASH NATARAJAN
      Arguments     : pstrAdditionalWhereCondition, pstrSortExpression, pstrClientID,pintStartNum, pintEndNum, ref intTotalRecords
      Returns       : Datatable
      ----------------------------------------------------------------------------------------------
      */
        public DataTable GetAllTrialList(string pstrAdditionalWhereCondition, string pstrSortExpression, string pstrClientID, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblTrials = new DataTable();
            string strSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper();

                strSelectQuery = "SELECT TRIALID, TRIALNAME, TRIALSTATUS, TRIALTYPE, RANK FROM ";
                strSelectQuery = strSelectQuery + "(SELECT TRIALID, TRIALNAME, TRIALSTATUS, TRIALTYPE, row_number() over(Order BY " + pstrSortExpression + ") AS RANK FROM ";
                strSelectQuery = strSelectQuery + "(SELECT CTTRIALS.TRIALID, CTTRIALS.TRIALNAME, CASE CTTRIALS.STATUS WHEN 'P' THEN 'ACTIVE' WHEN 'R' THEN 'SUSPENDED'";
                strSelectQuery = strSelectQuery + " WHEN 'S' THEN 'STOPPED' WHEN 'T' THEN 'TERMINATED' END AS TRIALSTATUS, ";
                strSelectQuery = strSelectQuery + "CASE (select cttrialterms.keyValue from cttrialterms where CTTRIALS.trialid=cttrialterms.trialid and cttrialterms.keyname='TRIALPAPER')  ";
                strSelectQuery = strSelectQuery + "WHEN 'No' THEN 'EDC' ELSE (select cttrialterms.keyValue from cttrialterms where CTTRIALS.trialid=cttrialterms.trialid and cttrialterms.keyname='TRIALPAPER') END AS TRIALTYPE ";
                strSelectQuery = strSelectQuery + "FROM CTTRIALS WHERE CLIENTID=" + pstrClientID + ")A ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                strSelectQuery = strSelectQuery + ") B ";

                dtblTrials = objDBHelper.FillDataTable(strSelectQuery);
                intTotalRecords = dtblTrials.Rows.Count;
                dtblTrials = new DataTable();
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                dtblTrials = objDBHelper.FillDataTable(strSelectQuery);


            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrClientID, ex);
            }
            return dtblTrials;
        }
        #region Check And Deallocate Sites
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : CheckAndDeallocateSites
      Description   : Method to check and deallocated the sites for the respective trial
      Author        : PRAKASH NATARAJAN
      Arguments     : pstrTrialName, pstrDeallocatedSites, pintTrialID,strErrorMsg
      Returns       : bool
      ----------------------------------------------------------------------------------------------
      */
        public bool CheckAndDeallocateSites(string pstrTrialName, string pstrDeallocatedSites, int pintTrialID, string[] strErrorMsg)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconDeleteSite = null;
            IDbTransaction dtrDeleteSite = null;
            int intResult = 0;
            int intChkCount = 0;
            int intFolderCount = 0;
            int intUserCount = 0;
            int intCrfCount = 0;
            bool blnResult = true;
            string[] SiteID = pstrDeallocatedSites.Split(',');
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                for (int i = 0; i < SiteID.Length; i++)
                {

                    #region "Sites in CRFDATA"
                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(*) FROM CRFDATA WHERE SITEID =" + SiteID[i] + "");
                    intCrfCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    #endregion "Sites in CRFDATA"

                    if (intCrfCount > 0)
                    {
                        HttpContext.Current.Response.Write("<script>alert('" + strErrorMsg[0] + "'  );</script>");
                        return blnResult = false;
                    }

                    #region "Sites in CheckList"
                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(CHECKLISTID) CHKCOUNT FROM SITECHECKLIST WHERE DELETED='N' AND SITEID=" + SiteID[i] + "");
                    intChkCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    #endregion "Sites in CheckList"

                    #region "Sites in Folders"
                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(*) FROM DOCUMENTVERSION JOIN FOLDER ON DOCUMENTVERSION.FOLDERID=FOLDER.FOLDERID AND FOLDER.SITEID=" + SiteID[i] + "");
                    intFolderCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    #endregion "Sites in Folders"

                    if (intChkCount > 0 || intFolderCount > 0)
                    {
                        HttpContext.Current.Response.Write("<script>alert('" + strErrorMsg[1] + "'  );</script>");
                        return blnResult = false;
                    }

                    #region "Sites associated Users"
                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(DISTINCT A.LOGINID) USERCOUNT FROM CTUSERSITE A, CTUSER D WHERE A.LOGINID = D.LOGINID AND D.ISACTIVE = 1 AND A.SITEID=" + SiteID[i] + "");
                    intUserCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    if (intUserCount > 0)
                    {
                        HttpContext.Current.Response.Write("<script>alert('" + strErrorMsg[2] + "'  );</script>");
                        return blnResult = false;
                    }
                    #endregion "Sites associated Users"

                    if (blnResult == true)
                    {
                        dconDeleteSite = objDBHelper.GetConnObject();
                        dtrDeleteSite = dconDeleteSite.BeginTransaction();

                        #region "Delete Site"
                        strQuery.Length = 0;
                        strQuery.Append("DELETE FROM DOCUMENTVERSION WHERE FOLDERID=(SELECT FOLDERID FROM FOLDER WHERE FOLDER.SITEID=" + SiteID[i] + ")");
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDeleteSite);

                        strQuery.Length = 0;
                        strQuery.Append("DELETE FROM FOLDER WHERE FOLDER.SITEID=" + SiteID[i] + "");
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDeleteSite);

                        strQuery.Length = 0;
                        strQuery.Append("DELETE FROM CTUSERSITE WHERE SITEID = " + SiteID[i] + " AND ASSIGNTYPE='E'");
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDeleteSite);

                        strQuery.Length = 0;
                        strQuery.Append("DELETE FROM SITE WHERE SITEID = " + SiteID[i] + "");
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDeleteSite);

                        #endregion "Delete Site"

                        dtrDeleteSite.Commit();
                        blnResult = true;
                    }
                    if (blnResult == true)
                    {                        
                        DBHelper objDBHelperAdmin = null;
                        IDbConnection dconDeleteSiteAdmin = null;
                        IDbTransaction dtrDeleteSiteAdmin = null;
                        objDBHelperAdmin = new DBHelper();
                        dconDeleteSiteAdmin = objDBHelperAdmin.GetConnObject();
                        dtrDeleteSiteAdmin = dconDeleteSiteAdmin.BeginTransaction();

                        #region "Delete Site from CTADMIN"
                        strQuery.Length = 0;
                        strQuery.Append("DELETE FROM CTTRIALSITES WHERE SITEID = " + SiteID[i] + " AND TRIALID='" + pintTrialID + "'");
                        intResult = objDBHelperAdmin.ExecuteNonQuery(strQuery.ToString(), dtrDeleteSiteAdmin);
                        #endregion "Delete Site"
                        dtrDeleteSiteAdmin.Commit();
                        blnResult = true;
                    }
                }
            }
            catch (Exception ExDeleteSite)
            {
                blnResult = false;
                if (dtrDeleteSite != null)
                    dtrDeleteSite.Rollback();
                AccLogHandler.LogException(pstrTrialName, ExDeleteSite);
            }
            finally
            {
                if (objDBHelper != null)
                    dtrDeleteSite = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        #endregion

        # region AllocateSiteForTrial
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : AllocateSitesForTrial
      Description   : Method to allocate sites for the respective trial
      Author        : PRAKASH NATARAJAN
      Arguments     : pstrTrialName, pintTrialID, pstrSiteList,pstrLoginID,ref strError
      Returns       : bool
      ----------------------------------------------------------------------------------------------
      */

        public bool AllocateSitesForTrial(string pstrTrialName, int pintTrialID, string pstrSiteList, string pstrLoginID, ref string strError)
        {
            DBHelper objDBHelper = new DBHelper();
            StringBuilder lstrQuery = new StringBuilder();
            IDbConnection ldconAllocateSites = null;
            IDbTransaction ldtrAllocateSites = null;
            DBHelper objDBHelperTrial = new DBHelper(pstrTrialName);
            IDbConnection ldconAllocateSitesTrial = null;
            IDbTransaction ldtrAllocateSitesTrial = null;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            int lintResult = 0;
            int lintCount = 0;
            string lstrSiteIDs = string.Empty;
            string[] lstrarrSiteIDs = null;
            string lstrSiteIDsValue = string.Empty;
            try
            {
                ldconAllocateSites = objDBHelper.GetConnObject();
                ldtrAllocateSites = ldconAllocateSites.BeginTransaction();
                lstrSiteIDs = pstrSiteList.TrimEnd(',');

                if (lstrSiteIDs == "")
                    lstrSiteIDsValue = "";
                else
                {
                    lstrSiteIDsValue = "1";
                    lstrarrSiteIDs = pstrSiteList.Split(',');
                }

                #region CTTRIALSITES insertion
                lstrQuery.Length = 0;
                lstrQuery.Append("DELETE FROM CTTRIALSITES WHERE TrialID='" + pintTrialID + "'");
                lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrAllocateSites);
                if (lstrSiteIDsValue == "1")
                {
                    for (int j = 0; j < lstrarrSiteIDs.Length; j++)
                    {
                        lstrQuery.Length = 0;
                        lstrQuery.Append("INSERT INTO CTTRIALSITES(TRIALID,SITEID)VALUES('" + pintTrialID + "', '" + lstrarrSiteIDs[j] + "' )");
                        lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrAllocateSites);
                    }
                }
                #endregion CTTRIALSITES insertion
                lstrQuery.Length = 0;
                lstrQuery.Append( "SELECT SITE.SITEID,SITE.SITENAME,SITE.SITEIDENTIFIER,SITE.SITEADDRESS1,SITE.SITEADDRESS2,SITE.SITECITY,SITE.SITESTATE,");
                lstrQuery.Append( "SITE.SITECOUNTRY,SITE.SITEZIPCODE,SITE.SITEPHONE,SITE.SITEOTHERPHONE,SITE.SITEFAXNO,SITE.STATUS,SITE.CPTITLE,");
                lstrQuery.Append( "SITE.CPFIRSTNAME,SITE.CPLASTNAME,SITE.CPOTHERPHONE,SITE.CPWORKPHONE,SITE.CPMOBILE,SITE.CPFAXNO,SITE.CPEMAIL,SITE.SITETRIALEXP,");
                lstrQuery.Append( "SITE.SITETYPE FROM SITE INNER JOIN CTTRIALSITES ON SITE.SITEID =CTTRIALSITES.SITEID WHERE TrialID='" + pintTrialID + "'");
                DataTable dtblTrialSites = new DataTable();
                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = objDBHelper.ExecuteDataReader(lstrQuery.ToString(), objDBParam, ldtrAllocateSites);
                dtblTrialSites.Load(objIDReader);
                objIDReader.Close();

                ldconAllocateSitesTrial = objDBHelperTrial.GetConnObject();
                ldtrAllocateSitesTrial = ldconAllocateSitesTrial.BeginTransaction();

                if (lstrSiteIDsValue == "1")
                {
                    for (int j = 0; j < dtblTrialSites.Rows.Count; j++)
                    {
                        lstrQuery.Length = 0;
                        lstrQuery.Append("SELECT COUNT(*) FROM SITE WHERE SITEID = " + Convert.ToString(dtblTrialSites.Rows[j]["SITEID"])+"");
                        lintCount = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(lstrQuery.ToString(), ldtrAllocateSitesTrial));
                        if (lintCount == 0)
                        {
                            lstrQuery.Length = 0;
                            lstrQuery.Append(" INSERT INTO SITE (SITEID,SITENAME,SITEIDENTIFIER,STATUS,");
                            lstrQuery.Append(" SITETYPE,DELETED) VALUES (" + Convert.ToString(dtblTrialSites.Rows[j]["SITEID"]) + ",");
                            lstrQuery.Append(" '" + Convert.ToString(dtblTrialSites.Rows[j]["SITENAME"]) + "','" + Convert.ToString(dtblTrialSites.Rows[j]["SITEIDENTIFIER"]) + "',");
                            lstrQuery.Append(" '" + Convert.ToString(dtblTrialSites.Rows[j]["STATUS"]) + "','" + Convert.ToString(dtblTrialSites.Rows[j]["SITETYPE"]) + "','N' ) ");
                        }
                        lintResult = objDBHelperTrial.ExecuteNonQuery(lstrQuery.ToString(), ldtrAllocateSitesTrial);

                        #region "Sequence from Dual For Folder"
                        lstrQuery.Length = 0;
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)                      
                            lstrQuery.Append("SELECT DOCID_SEQ.NEXTVAL FROM DUAL");                      
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)                      
                            lstrQuery.Append("SELECT NEXT VALUE FOR DOCID_SEQ");                      
                        int intFolderID = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(lstrQuery.ToString(), ldtrAllocateSitesTrial));
                        #endregion "Sequence from Dual For Folder"

                        #region "Insert into Folder"
                        lstrQuery.Length = 0;
                        lstrQuery.Append("SELECT COUNT(*) FROM FOLDER WHERE SITEID = " + Convert.ToString(dtblTrialSites.Rows[j]["SITEID"]) + "");
                        lintCount = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(lstrQuery.ToString(), ldtrAllocateSitesTrial));
                        if (lintCount == 0)
                        {
                            lstrQuery.Length = 0;                          
                            lstrQuery.Append("INSERT INTO FOLDER(FOLDERID,PARENTFOLDERID,HEIGHT,CREATEDTIME,CREATORNAME,LASTMODIFIED,NAME,SITEID,DELETED)");
                            lstrQuery.Append("VALUES('" + intFolderID + "','" + intFolderID + "','0',");
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                lstrQuery.Append("to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                lstrQuery.Append("convert(datetime,'" + lstrUTCDateTime + "'),");
                            lstrQuery.Append("'" + pstrLoginID + "',");
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                lstrQuery.Append("to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                lstrQuery.Append("convert(datetime,'" + lstrUTCDateTime + "'),");
                            lstrQuery.Append("'" + Convert.ToString(dtblTrialSites.Rows[j]["SITENAME"]) + "','" + Convert.ToString(dtblTrialSites.Rows[j]["SITEID"]) + "','N') ");
                            lintResult = objDBHelperTrial.ExecuteNonQuery(lstrQuery.ToString(), ldtrAllocateSitesTrial);
                        }
                        #endregion "Insert into Folder"
                    }
                }
                ldtrAllocateSitesTrial.Commit();
                ldtrAllocateSites.Commit();
                strError = "";
                return true;
            }
            catch (Exception ex)
            {
                if (ldtrAllocateSites != null)
                {
                    ldtrAllocateSites.Rollback();
                }
                if (ldtrAllocateSitesTrial != null)
                {
                    ldtrAllocateSitesTrial.Rollback();
                }
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                strError = ex.Message.ToString();
                return false;
            }
            finally
            {
                ldconAllocateSitesTrial.Close();
                ldconAllocateSites.Close();
            }

        }
        # endregion

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetTrialSiteAndUserList
        Description : This method used to Retrieve a selected Trial sites and users
        Author : PRAKASH NATARAJAN
        Arguments : dtblSites
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public void GetTrialSitesAndUsersList(ref DataTable dtblSites)
        {
            string strSiteAccess = string.Empty;
            string strSelectQuery = string.Empty;
            DataTable dtblSiteAccess = new DataTable();
            string strLoginID = string.Empty;
            int lintUserLoop = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper();
                for (lintUserLoop = 0; lintUserLoop < dtblSites.Rows.Count; lintUserLoop++)
                {
                    strTrialID = dtblSites.Rows[lintUserLoop]["TRIALID"].ToString();
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SITE.SITEIDENTIFIER || ',')).EXTRACT('//text()').GetClobVal() SITEIDENTIFIER FROM CTTRIALSITES LEFT OUTER JOIN SITE ON SITE.SITEID = CTTRIALSITES.SITEID WHERE CTTRIALSITES.TRIALID = '" + strTrialID + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(B.[SITEIDENTIFIER] AS nvarchar)  FROM CTTRIALSITES A LEFT OUTER JOIN SITE B ON  B.SITEID = A.SITEID WHERE A.TRIALID = '" + strTrialID + "' FOR XML PATH('')),2,200000) AS SITENAME";
                    strTrialsSite = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    strTrialsSite = strTrialsSite.Trim().TrimEnd(',');

                    strSelectQuery = string.Empty;
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTTRIALSITES.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTTRIALSITES WHERE TRIALID = '" + strTrialID + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST([SITEID] AS nvarchar)  FROM CTTRIALSITES WHERE TRIALID = '" + strTrialID + "' FOR XML PATH('')),2,200000) AS SITEID";
                    strTrialsSiteID = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    strTrialsSiteID = strTrialsSiteID.Trim().TrimEnd(',');

                    strSelectQuery = string.Empty;
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTTRIALUSERS.LOGINID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTTRIALUSERS WHERE TRIALID = '" + strTrialID + "' AND STATUS=1 ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST([LOGINID] AS nvarchar)  FROM CTTRIALUSERS WHERE TRIALID = '" + strTrialID + "' AND STATUS=1 FOR XML PATH('')),2,200000) AS LOGINID";
                    strTrialUsers = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    strTrialUsers = strTrialUsers.Trim().TrimEnd(',');

                    strSelectQuery = string.Empty;
                    strSelectQuery = "SELECT COUNT(*) FROM CTTRIALBACKUP WHERE TRIALID='" + strTrialID + "'";
                    strSchBackup = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));

                    dtblSites.Rows[lintUserLoop]["SITENAME"] = strTrialsSite;
                    dtblSites.Rows[lintUserLoop]["SITEID"] = strTrialsSiteID;
                    dtblSites.Rows[lintUserLoop]["LOGINID"] = strTrialUsers;
                    dtblSites.Rows[lintUserLoop]["SCHBACKUP"] = strSchBackup;
                }
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException("CTMSADMIN", ExUserList);
            }
            finally
            {
            }
        }


        # region AllocateUsersForTrial
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : AllocateUsersForTrial
      Description   : Method to allocate users for the respective trial
      Author        : PRAKASH NATARAJAN
      Arguments     : pintTrialID,pstrTrialName, pstrUserList,pstrLoginID,ref strErrorMsg
      Returns       : bool
      ----------------------------------------------------------------------------------------------
      */

        public bool AllocateUsersForTrial(int pintTrialID, string pstrTrialName, string pstrUserList, string pstrLoginID, ref string strErrorMsg)
        {
            DBHelper objDBHelper = new DBHelper();
            StringBuilder lstrQuery = new StringBuilder();
            IDbConnection ldconAllocateUsers = null;
            IDbTransaction ldtrAllocateUsers = null;
            DBHelper objDBHelperTrial = new DBHelper(pstrTrialName);
            IDbConnection ldconAllocateUsersTrial = null;
            IDbTransaction ldtrAllocateUsersTrial = null;
            string strUTCDateTime = TimeZoneUtility.GetUTC();        
            string UserSubTimeStamp = string.Empty;
            int lintResult = 0;
            int lintCount = 0;
            string lstrUserIDs = string.Empty;
            string[] lstrarrUserIDs = null;
            string lstrUserIDsValue = string.Empty;
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    UserSubTimeStamp = " to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    UserSubTimeStamp = " convert(datetime,'" + strUTCDateTime + "')";
                ldconAllocateUsers = objDBHelper.GetConnObject();
                ldtrAllocateUsers = ldconAllocateUsers.BeginTransaction();
                ldconAllocateUsersTrial = objDBHelperTrial.GetConnObject();
                ldtrAllocateUsersTrial = ldconAllocateUsersTrial.BeginTransaction();
                lstrUserIDs = pstrUserList.TrimEnd(',');
                if (lstrUserIDs == "")
                    lstrUserIDsValue = "";
                else
                {
                    lstrUserIDsValue = "1";
                    lstrarrUserIDs = lstrUserIDs.Split(',');
                }

                #region CTTRIALUSER Insertion
                if (lstrUserIDsValue == "1")
                {
                    for (int j = 0; j < lstrarrUserIDs.Length; j++)
                    {
                        lstrQuery.Length=0;
                        lstrQuery.Append("SELECT COUNT(*) FROM CTTRIALUSERS WHERE LOGINID='" + lstrarrUserIDs[j] + "' AND TRIALID='" + pintTrialID + "'");
                        lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString(), ldtrAllocateUsers));
                        if (lintCount > 0)
                        {
                            lstrQuery.Length = 0;
                            lstrQuery.Append("UPDATE CTTRIALUSERS SET STATUS = 1,LASTUPDATEDLOGINID = '" + pstrLoginID + "', TRIALUSERTIMESTAMP=" + UserSubTimeStamp + " WHERE LOGINID = '" + lstrarrUserIDs[j] + "' AND TRIALID='" + pintTrialID + "'");
                            lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrAllocateUsers);
                        }
                        else
                        {
                            lstrQuery.Length = 0;
                            lstrQuery.Append(" INSERT INTO CTTRIALUSERS(TRIALID,LOGINID,STATUS,LASTUPDATEDLOGINID,TRIALUSERTIMESTAMP)");
                            lstrQuery.Append(" VALUES('" + pintTrialID + "', '" + lstrarrUserIDs[j] + "',1,'" + pstrLoginID + "'," + UserSubTimeStamp + " ) ");
                            lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrAllocateUsers);
                        }
                       
                    }
                }
                #endregion CTTRIALUSER Insertion

                if (lstrUserIDsValue == "1")
                {
                    for (int i = 0; i < lstrarrUserIDs.Length; i++)
                    {
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" SELECT LASTNAME, FIRSTNAME,TITLE,LOGINID,ROLEID,ISACTIVE,ISFIRSTLOGIN,LASTUPDATEDLOGINID,GROUPNAME,TIMEZONE,");
                        lstrQuery.Append(" PASSWORD,PASSWORDCHANGEDATE,SEQQTNID,SEQANS,LOCKED,USERTHEME,USERTYPE,ALLOWSCROLL,SEQQTNID2,SEQANS2");
                        lstrQuery.Append(" FROM CTUSER WHERE LOGINID='" + lstrarrUserIDs[i] + "'");
                        DataTable dtblTrialUsers = new DataTable();
                        DBParameterCollection objDBParam = new DBParameterCollection();
                        IDataReader objIDReader = objDBHelper.ExecuteDataReader(lstrQuery.ToString(), objDBParam, ldtrAllocateUsers);
                        dtblTrialUsers.Load(objIDReader);
                        objIDReader.Close();
                        for (int j = 0; j < dtblTrialUsers.Rows.Count; j++)
                        {
                            lstrQuery.Length = 0;
                            lstrQuery.Append("SELECT COUNT(*) FROM CTUSER WHERE LOGINID = '" + Convert.ToString(dtblTrialUsers.Rows[j]["LOGINID"]) + "'");
                            lintCount = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(lstrQuery.ToString(), ldtrAllocateUsersTrial));
                            if (lintCount > 0)
                            {
                                lstrQuery.Length = 0;
                                lstrQuery.Append(" UPDATE CTUSER SET ISACTIVE=1 WHERE LOGINID= '" + Convert.ToString(dtblTrialUsers.Rows[j]["LOGINID"]) + "'");
                                lintResult = objDBHelperTrial.ExecuteNonQuery(lstrQuery.ToString(), ldtrAllocateUsersTrial);
                            }
                            else
                            {
                                lstrQuery.Length = 0;
                                lstrQuery.Append(" INSERT INTO CTUSER (LOGINID,LASTNAME, FIRSTNAME,ROLEID,ISACTIVE,");
                                lstrQuery.Append(" USERTYPE) VALUES ('" + Convert.ToString(dtblTrialUsers.Rows[j]["LOGINID"]) + "',");
                                lstrQuery.Append(" '" + Convert.ToString(dtblTrialUsers.Rows[j]["LASTNAME"]) + "','" + Convert.ToString(dtblTrialUsers.Rows[j]["FIRSTNAME"]) + "',");
                                lstrQuery.Append(" " + Convert.ToString(dtblTrialUsers.Rows[j]["ROLEID"]) + ",1,");
                                lstrQuery.Append(" '" + Convert.ToString(dtblTrialUsers.Rows[j]["USERTYPE"]) + "')");
                                lintResult = objDBHelperTrial.ExecuteNonQuery(lstrQuery.ToString(), ldtrAllocateUsersTrial);
                            }

                            lstrQuery.Length = 0;
                            lstrQuery.Append("SELECT COUNT(*) FROM CHECKLISTMASTER WHERE LOGINID = '" + Convert.ToString(dtblTrialUsers.Rows[j]["LOGINID"]) + "' AND CHECKLISTID=1");
                            lintCount = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(lstrQuery.ToString(), ldtrAllocateUsersTrial));
                            if (lintCount == 0)
                            {
                                lstrQuery.Length = 0;
                                lstrQuery.Append("INSERT INTO CHECKLISTMASTER (LOGINID,CHECKLISTID,CHECKLISTNAME,DATECREATED,ISDELETED) ");
                                lstrQuery.Append("VALUES('" + Convert.ToString(dtblTrialUsers.Rows[j]["LOGINID"]) + "',1,'INBOX',");
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    lstrQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    lstrQuery.Append("convert(datetime,'" + strUTCDateTime + "')");
                                lstrQuery.Append(",0) ");
                                lintResult = objDBHelperTrial.ExecuteNonQuery(lstrQuery.ToString(), ldtrAllocateUsersTrial);
                            }
                            
                            lstrQuery.Length = 0;
                            lstrQuery.Append("SELECT COUNT(*) FROM CHECKLISTMASTER WHERE LOGINID = '" + Convert.ToString(dtblTrialUsers.Rows[j]["LOGINID"]) + "' AND CHECKLISTID=2");
                            lintCount = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(lstrQuery.ToString(), ldtrAllocateUsersTrial));
                            if (lintCount == 0)
                            {
                                lstrQuery.Length = 0;
                                lstrQuery.Append("INSERT INTO CHECKLISTMASTER (LOGINID,CHECKLISTID,CHECKLISTNAME,DATECREATED,ISDELETED) ");
                                lstrQuery.Append("VALUES('" + Convert.ToString(dtblTrialUsers.Rows[j]["LOGINID"]) + "',2,'Outbox',");
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    lstrQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    lstrQuery.Append("convert(datetime,'" + strUTCDateTime + "')");
                                lstrQuery.Append(",0) ");
                                lintResult = objDBHelperTrial.ExecuteNonQuery(lstrQuery.ToString(), ldtrAllocateUsersTrial);
                            }
                           
                        }
                    }
                }
                ldtrAllocateUsersTrial.Commit();
                ldtrAllocateUsers.Commit();
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                if (ldtrAllocateUsers != null)
                {
                    ldtrAllocateUsers.Rollback();
                }
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
            finally
            {
                ldconAllocateUsers.Close();
            }

        }
        # endregion


        #region Check And Deallocate Users
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : CheckAndDeallocateUsers
      Description   : Method to check and deallocate the users for the respective trial
      Author        : PRAKASH NATARAJAN
      Arguments     : pstrTrialName,pstrDeallocatedUsers,pintTrialID,pstrLoginID,strErrorMsg
      Returns       : bool
      ----------------------------------------------------------------------------------------------
      */

        public bool CheckAndDeallocateUsers(string pstrTrialName, string pstrDeallocatedUsers, int pintTrialID, string pstrLoginID, string[] strErrorMsg)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconDeAllocateUsers = null;
            IDbTransaction dtrDeAllocateUsers = null;
            int intResult = 0;
            bool blnResult = true;

            DBHelper objDBHelperTrial = null;
            IDbConnection dconDeAllocateUsersTrial = null;
            IDbTransaction dtrDeAllocateUsersTrial = null;

            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string UserSubTimeStamp = string.Empty;


            string[] LoginID = pstrDeallocatedUsers.Split(',');
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    UserSubTimeStamp = " to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'), ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    UserSubTimeStamp = " convert(datetime,'" + strUTCDateTime + "')";

                for (int i = 0; i < LoginID.Length; i++)
                {
                    objDBHelperTrial = new DBHelper(pstrTrialName);
                    dconDeAllocateUsersTrial = objDBHelperTrial.GetConnObject();
                    dtrDeAllocateUsersTrial = dconDeAllocateUsersTrial.BeginTransaction();

                    #region "DeAllocate User from CTTRIAL"
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE CTUSER SET ISACTIVE=0 WHERE LOGINID= '" + LoginID[i] + "'");
                    intResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), dtrDeAllocateUsersTrial);
                    blnResult = true;
                    #endregion "DeAllocate User"

                    if (blnResult)
                    {
                        objDBHelper = new DBHelper();
                        dconDeAllocateUsers = objDBHelper.GetConnObject();
                        dtrDeAllocateUsers = dconDeAllocateUsers.BeginTransaction();
                        #region "DeAllocate User from CTADMIN"
                        strQuery.Length = 0;
                        strQuery.Append("UPDATE CTTRIALUSERS SET STATUS = 0,LASTUPDATEDLOGINID = '" + pstrLoginID + "', TRIALUSERTIMESTAMP=" + UserSubTimeStamp + " WHERE LOGINID = '" + LoginID[i] + "' AND TRIALID='" + pintTrialID + "'");
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDeAllocateUsers);
                        #endregion "DeAllocate User"
                    }
                    dtrDeAllocateUsersTrial.Commit();
                    dtrDeAllocateUsers.Commit();
                }
            }
            catch (Exception ExDeleteSite)
            {
                blnResult = false;
                if (dtrDeAllocateUsers != null)
                    dtrDeAllocateUsers.Rollback();
                AccLogHandler.LogException(pstrTrialName, ExDeleteSite);
            }
            finally
            {
                if (objDBHelper != null)
                    dtrDeAllocateUsers = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        #endregion

        /*
      ----------------------------------------------------------------------------------------------
      Function Name : GetJobList
      Description   : Method to get the backuptrial job list 
      Author        : PRAKASH NATARAJAN
      Arguments     : pintTrialID,pstrAdditionalWhereCondition,pstrSortExpression,pintStartNum,pintEndNum,ref intTotalRecords
      Returns       : DataTable
      ----------------------------------------------------------------------------------------------
      */
        public DataTable GetJobList(int pintTrialID, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblTrials = new DataTable();
            string strSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper();

                strSelectQuery = "SELECT JOBID,JOBNAME,FREQUENCYDATE,JOBTYPE,LOGINID,JOBSTATUS,LASTUPDATEDON,RANK FROM ";
                strSelectQuery = strSelectQuery + "(SELECT JOBID,JOBNAME,FREQUENCYDATE, CASE FREQUENCYTYPE  WHEN '0' THEN 'Daily' WHEN '1' THEN 'Weekly' WHEN '2' THEN 'Monthly' WHEN '' THEN 'OnDemand' END ";
                strSelectQuery = strSelectQuery + "  AS JOBTYPE, LOGINID,BACKUPSTATUS  AS JOBSTATUS,LASTUPDATEDON,ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + ") AS RANK ";
                strSelectQuery = strSelectQuery + "FROM CTTRIALBACKUP WHERE CTTRIALBACKUP.TRIALID =" + pintTrialID + "";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                strSelectQuery = strSelectQuery + ") A ";
                dtblTrials = objDBHelper.FillDataTable(strSelectQuery);
                intTotalRecords = dtblTrials.Rows.Count;
                dtblTrials = new DataTable();
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                dtblTrials = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException("CTMSADMIN", ex);
            }
            return dtblTrials;
        }


        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetJobInfo
       Description : To List Schedule log for a particular page
       Author : PRAKASH NATARAJAN
       Arguments : pstrJobID,pstrTzdiff
       Returns : DataTable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public DataTable GetJobInfo(string pstrJobID, string pstrTzdiff)
        {
            DataTable dtblJobs = new DataTable();
            string strSelectQuery = string.Empty;
            string strSelectQueryCount = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper();
                strSelectQuery = "SELECT CTTRIALBACKUP.JOBID,JOBNAME,JOBDESCRIPTION,TRIALID,FREQUENCY,FREQUENCYDATE, ";
                strSelectQuery = strSelectQuery + "FREQUENCYTYPE,FREQUENCYMONTH,BACKUPPATH,LOGINID,BACKUPSTATUS AS STATUS,DATEOFCREATION,LASTUPDATEDON, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "TO_CHAR(FREQUENCYDATE+(" + pstrTzdiff + "/24), 'DD-MON-YYYY HH24:MI') AS FREQUENCYDATETODISP, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),FREQUENCYDATE),106),' ','-') + ' ' + CONVERT(varchar(5), DATEADD(mi,(" + pstrTzdiff + "*60),FREQUENCYDATE),108) AS FREQUENCYDATETODISP, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "TO_CHAR(DATEOFCREATION+(" + pstrTzdiff + "/24), 'DD-MON-YYYY HH24:MI') AS DATEOFCREATION, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),DATEOFCREATION),106),' ','-') + ' ' + CONVERT(varchar(5), DATEADD(mi,(" + pstrTzdiff + "*60),DATEOFCREATION),108) AS DATEOFCREATION, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "TO_CHAR(LASTUPDATEDON+(" + pstrTzdiff + "/24), 'DD-MON-YYYY HH24:MI') AS LASTUPDATEDON, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),LASTUPDATEDON),106),' ','-') + ' ' + CONVERT(varchar(5), DATEADD(mi,(" + pstrTzdiff + "*60),LASTUPDATEDON),108) AS LASTUPDATEDON, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "TO_CHAR(FREQUENCYDATE+(" + pstrTzdiff + "/24), 'MM/DD/YYYY') AS STARTDATE, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "CONVERT(varchar,DATEADD(mi,(" + pstrTzdiff + "*60),FREQUENCYDATE),101) AS STARTDATE, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + "TO_CHAR(FREQUENCYDATE+(" + pstrTzdiff + "/24), 'hh24:mi') AS STARTTIME, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "CONVERT(varchar(5),DATEADD(mi,(" + pstrTzdiff + "*60),FREQUENCYDATE),108) AS STARTTIME ";
                strSelectQuery = strSelectQuery + " , CTTRIALBACKUPLOG.LOGSTATUS AS JOBSTATUS FROM CTTRIALBACKUP LEFT JOIN CTTRIALBACKUPLOG ON CTTRIALBACKUP.JOBID = CTTRIALBACKUPLOG.JOBID  ";
                strSelectQuery = strSelectQuery + "WHERE CTTRIALBACKUP.JOBID = " + pstrJobID + " ";
                strSelectQueryCount = strSelectQuery;
                dtblJobs = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException("CTMSADMIN", ExUserList);
            }
            finally
            {
                objDBHelper = null;
            }
            return dtblJobs;
        }

        /*
      ----------------------------------------------------------------------------------------------
      Function Name : GetTrialsBackupLog
      Description   : Method to get the backuptrial Log List 
      Author        : PRAKASH NATARAJAN
      Arguments     : pstrAdditionalWhereCondition,pstrSortExpression,pintStartNum,pintEndNum,ref intTotalRecords
      Returns       : DataTable
      ----------------------------------------------------------------------------------------------
      */
        public DataTable GetTrialsBackupLog(string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblTrials = new DataTable();
            string strSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper();

                strSelectQuery = "SELECT TRIALNAME,JOBNAME,BACKUPPATH,FREQUENCYTYPE,LOGSTATUS,REMARKS,TIMESTAMP, RANK FROM ";
                strSelectQuery = strSelectQuery + "(SELECT B.TRIALNAME,C.JOBNAME,C.BACKUPPATH,";
                strSelectQuery = strSelectQuery + "CASE C.FREQUENCYTYPE  WHEN '0' THEN 'Daily' WHEN '1' THEN 'Weekly' WHEN '2' THEN 'Monthly' END As FREQUENCYTYPE, ";
                strSelectQuery = strSelectQuery + "A.LOGSTATUS,A.REMARKS,A.TIMESTAMP, ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + ") AS RANK FROM ";
                strSelectQuery = strSelectQuery + "CTTRIALBACKUPLOG A,CTTRIALS B,CTTRIALBACKUP C WHERE A.JOBID=C.JOBID AND C.TRIALID=B.TRIALID";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                strSelectQuery = strSelectQuery + ") A ";
                dtblTrials = objDBHelper.FillDataTable(strSelectQuery);
                intTotalRecords = dtblTrials.Rows.Count;
                dtblTrials = new DataTable();
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                dtblTrials = objDBHelper.FillDataTable(strSelectQuery);


            }
            catch (Exception ex)
            {
                AccLogHandler.LogException("CTMSADMIN", ex);
            }
            return dtblTrials;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : InsertTrialData
        Description : This method used to insert trial propersties details
        Author : VENKATESAN.K
        Arguments : pstrTrialName,pstrclientcode,pstrdrugname,pdatstartdate,pdatstartdate,pdatcompletiondate,pintpatients,pintsites,pstrsponsorname,pstrprotocolnum
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool InsertTrialData(string pstrTrialName, string pstrclientcode, string pstrdrugname, string pdatstartdate, string pdatcompletiondate, int pintpatients, int pintsites, string pstrsponsorname, string pstrprotocolnum,
                                    string pdatprotocoldate, string pstrphase, string pstrprover)
        {
            string strQuery = string.Empty;        
            int intResult = 0;
            bool blnResult = true;

            DBHelper objDBHelperTrial = null;
            IDbConnection dconInsertdataTrial = null;
            IDbTransaction dtrInsertdataTrial = null;
            try
            {                
                strQuery = "";
                objDBHelperTrial = new DBHelper(pstrTrialName);
                dconInsertdataTrial = objDBHelperTrial.GetConnObject();
                dtrInsertdataTrial = dconInsertdataTrial.BeginTransaction();
                if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery = "INSERT INTO TRIALS(TRIALNAME,STATUS,DRUGNAME,STARTDATE,PLANNEDCOMPLETIONDATE,PLANNEDNOPATIENTS,PLANNEDNOSITES,SPONSORNAME,PHASENO,PROTOCOLNO,PROTOCOLDATE,PROTOCOLVERNO)";
                    strQuery = strQuery + " VALUES ('" + pstrTrialName + "','P','" + pstrdrugname + "',convert(datetime,'" + pdatstartdate + "'),convert(datetime,'" + pdatcompletiondate + "'),'" + pintpatients + "',";
                    strQuery = strQuery + " '" + pintsites + "','" + pstrsponsorname + "','" + pstrphase + "','" + pstrprotocolnum + "',convert(datetime,'" + pdatprotocoldate + "'),'" + pstrprover + "')";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery = "INSERT INTO TRIALS(TRIALNAME,STATUS,DRUGNAME,STARTDATE,PLANNEDCOMPLETIONDATE,PLANNEDNOPATIENTS,PLANNEDNOSITES,SPONSORNAME,PHASENO,PROTOCOLNO,PROTOCOLDATE,PROTOCOLVERNO)";
                    strQuery = strQuery + " VALUES ('" + pstrTrialName + "','P','" + pstrdrugname + "',to_date('" + pdatstartdate + "','mm-dd-yyyy HH24:MI:SS'),to_date('" + pdatcompletiondate + "','mm-dd-yyyy HH24:MI:SS'),'" + pintpatients + "',";
                    strQuery = strQuery + " '" + pintsites + "','" + pstrsponsorname + "','" + pstrphase + "','" + pstrprotocolnum + "',to_date('" + pdatprotocoldate + "','mm-dd-yyyy HH24:MI:SS'),'" + pstrprover + "')";
                }
                intResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), dtrInsertdataTrial);
                dtrInsertdataTrial.Commit();
                blnResult = true;

            }
            catch (Exception EXInserTrialData)
            {
                blnResult = false;
                if (dtrInsertdataTrial != null)
                    dtrInsertdataTrial.Rollback();
                if (pstrTrialName != "")
                {
                    AccLogHandler.LogException(pstrTrialName, EXInserTrialData);
                }
                else
                {
                    AccLogHandler.LogException(pstrTrialName, EXInserTrialData);
                }
            }
            finally
            {
                dconInsertdataTrial.Close();
            }
            return blnResult;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateTrialStatus
        Description : This method used to update trial status
        Author : VENKATESAN.K
        Arguments : pstrTrialName,pstrClientCode,pstrdrugname,pstrTrialStatus,pstrLoginID
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateTrialStatus(string pstrTrialName, string pstrClientCode, string pstrTrialStatus, string pstrLoginID)
        {
            EventNotifier objEventNotifier = new EventNotifier();
            DBHelper objTrialDBHelper = new DBHelper(pstrTrialName);
            DBHelper objDBHelper = new DBHelper();
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strLogMsg = string.Empty;
            string pstrStatus = string.Empty;
            string strCTSQL = string.Empty;
            string strSQL = string.Empty;
            bool blnResult = false;
            try
            {
                strSQL = "";
                strCTSQL = "";
                strSQL = "UPDATE TRIALS SET  STATUS = ";
                strCTSQL = "UPDATE CTTRIALS SET  STATUS = ";
                if (pstrTrialStatus.ToUpper() == "S")
                {
                    strSQL += "'S'";
                    strCTSQL += "'S'";
                    pstrStatus = "Closed";
                }
                else if (pstrTrialStatus.ToUpper() == "P")
                {
                    strSQL += "'P'";
                    strCTSQL += "'P'";
                    pstrStatus = "Resumed";
                }
                else if (pstrTrialStatus.ToUpper() == "R")
                {
                    strSQL += "'R'";
                    strCTSQL += "'R'";
                    pstrStatus = "Suspended";
                }
                else if (pstrTrialStatus.ToUpper() == "T")
                {
                    strSQL += "'T'";
                    strCTSQL += "'T'";
                    pstrStatus = "Terminated";
                }
                strSQL += " WHERE TRIALNAME = '" + pstrTrialName + "'";
                strCTSQL += " WHERE TRIALNAME = '" + pstrTrialName + "' AND CLIENTID = '" + pstrClientCode + "' ";
                
                int intResult = objTrialDBHelper.ExecuteNonQuery(strSQL.ToString());
                int intCTResult = objDBHelper.ExecuteNonQuery(strCTSQL.ToString());
                strLogMsg = "Trial has been " + pstrStatus + " by User='" + pstrLoginID + "'";
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "S", pstrLoginID, strUTCDateTime, "Trial", "N/A", strLogMsg, QueueName.LogQueue);
                blnResult = true;
            }
            catch (Exception ExUpdateTrialStatus)
            {
                blnResult = false;
                strLogMsg = "Trial has been " + pstrStatus + " by User='" + pstrLoginID + "' and the error message is '" + ExUpdateTrialStatus.ToString() + "'";
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "F", pstrLoginID, strUTCDateTime, "Trial", "N/A", strLogMsg, QueueName.LogQueue);
                AccLogHandler.LogException(pstrTrialName, ExUpdateTrialStatus);
            }
            finally
            {
                objEventNotifier = null;
                objTrialDBHelper = null;
                objDBHelper = null;
            }
            return blnResult;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateAccessCode
        Description : This method used to update Access Code of a Trial
        Author : VENKATESAN.K
        Arguments : pstrAccessCode,pstrTrialName
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateAccessCode(string pstrAccessCode, string pstrTrialName)
        {
            string strquery = string.Empty;
            bool blnResult = false;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                strquery = "UPDATE CTTRIALTERMS SET CTTRIALTERMS.KEYVALUE = '" + Convert.ToString(pstrAccessCode) + "' FROM CTTRIALTERMS INNER JOIN CTTRIALS ON CTTRIALS.TRIALID = CTTRIALTERMS.TRIALID ";
                strquery = strquery + " WHERE CTTRIALS.TRIALNAME = '" + Convert.ToString(pstrTrialName) + "' AND CTTRIALTERMS.KEYNAME = 'ACCESSCODE'";
                objDBHelper.ExecuteNonQuery(strquery);
            }
            catch (Exception ExUpdateAccessCode)
            {
                AccLogHandler.LogException(pstrTrialName,ExUpdateAccessCode);
            }
            finally
            {
                objDBHelper = null;
            }
            return blnResult;
        }

        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : UpdateTrialProperties
         Description : This method used to update Trial Properties detaisl
         Author : VENKATESAN.K
         Arguments : pstrdrugname,pstrsponsor,pstrstratdate,pstrcompletiondate,pstrpatient,pstrsites,pstrprotocol,pstrProtocolDate,pstrProtocolVer,pstrPhaseNumber,pstrtrialname
         Returns : bool
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public bool UpdateTrialProperties(string pstrdrugname,string pstrsponsor,string pstrstratdate,string pstrcompletiondate,string pstrpatient,string pstrsites,string pstrprotocol,string pstrProtocolDate,string pstrProtocolVer,string pstrPhaseNumber,string pstrtrialname)
        {
            string strquery = string.Empty;
            bool blnResult = false;
            DBHelper objTrialDBHelper = new DBHelper(pstrtrialname);
            DBHelper objDBHelper = new DBHelper();
           
            try
            {
                strquery = "UPDATE CTTRIALS SET DRUGNAME = '" + pstrdrugname + "',SPONSORNAME = '" + pstrsponsor + "',";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strquery = strquery + "STARTDATE = to_date('" + pstrstratdate + "','mm-dd-yyyy HH24:MI:SS'),PLANNEDCOMPLETIONDATE = to_date('" + pstrcompletiondate + "','mm-dd-yyyy HH24:MI:SS'),PROTOCOLDATE =  to_date('" + pstrProtocolDate + "','mm-dd-yyyy HH24:MI:SS'), "; 
                }   
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strquery = strquery + "STARTDATE = convert(datetime,'" + pstrstratdate + "'),PLANNEDCOMPLETIONDATE = convert(datetime,'" + pstrcompletiondate + "'),PROTOCOLDATE = convert(datetime,'" + pstrProtocolDate + "')";
                }
                strquery = strquery + "PLANNEDNOPATIENTS = '"+ pstrpatient +"',PLANNEDNOSITES = '"+ pstrsites +"',PROTOCOLNO = '" + pstrprotocol +"',PROTOCOLVERNO = '" +pstrProtocolVer +"',PHASENO = '"+ pstrPhaseNumber +"'";
                strquery = strquery + "WHERE TRIALNAME = '" + pstrtrialname + "'";
                objDBHelper.ExecuteNonQuery(strquery);


                strquery = "";
                strquery = "UPDATE TRIALS SET DRUGNAME = '" + pstrdrugname + "',SPONSORNAME = '" + pstrsponsor + "',";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strquery = strquery + "STARTDATE = to_date('" + pstrstratdate + "','mm-dd-yyyy HH24:MI:SS'),PLANNEDCOMPLETIONDATE = to_date('" + pstrcompletiondate + "','mm-dd-yyyy HH24:MI:SS'),PROTOCOLDATE =  to_date('" + pstrProtocolDate + "','mm-dd-yyyy HH24:MI:SS'), ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strquery = strquery + "STARTDATE = convert(datetime,'" + pstrstratdate + "'),PLANNEDCOMPLETIONDATE = convert(datetime,'" + pstrcompletiondate + "'),PROTOCOLDATE = convert(datetime,'" + pstrProtocolDate + "')";
                }
                strquery = strquery + "PLANNEDNOPATIENTS = '" + pstrpatient + "',PLANNEDNOSITES = '" + pstrsites + "',PROTOCOLNO = '" + pstrprotocol + "',PROTOCOLVERNO = '" + pstrProtocolVer + "',PHASENO = '" + pstrPhaseNumber + "'";
                strquery = strquery + "WHERE TRIALNAME = '" + pstrtrialname + "'";
                objTrialDBHelper.ExecuteNonQuery(strquery);
                blnResult = true;
            }
            catch (Exception ExUpdateTrialProperties)
            {
                blnResult = false;
                AccLogHandler.LogException(pstrtrialname, ExUpdateTrialProperties);
            }
            finally
            {
                objDBHelper = null;
                objTrialDBHelper = null;
            }
            return blnResult;
        }


        public DataTable GetAllClientList(string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblTrials = new DataTable();
            string strSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper();
                strSelectQuery = "SELECT CLIENTCODE ,CLIENTNAME,CONTACTPERSON ,LOGINID,STATUS,RANK FROM( ";
                strSelectQuery = strSelectQuery + " SELECT CLIENTCODE ,CLIENTNAME,CONTACTPERSON ,LOGINID,STATUS,ROW_NUMBER() OVER (ORDER BY " + pstrSortExpression + ") AS RANK FROM ( ";
                strSelectQuery = strSelectQuery + " SELECT CLIENTMASTER.CLIENTCODE ,CLIENTNAME,CONTACTPERSON ,LOGINID,STATUS,";
                strSelectQuery = strSelectQuery + " DENSE_Rank() over (Partition BY CLIENTMASTER.CLIENTCODE  ORDER BY USERTIMESTAMP ASC) AS RanNk FROM CLIENTMASTER";
                strSelectQuery = strSelectQuery + " INNER JOIN CTUSER ON CTUSER.CLIENTID = CLIENTMASTER.CLIENTID)R  WHERE RanNk=1)A ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                //strSelectQuery = strSelectQuery + ") B ";

                dtblTrials = objDBHelper.FillDataTable(strSelectQuery);
                intTotalRecords = dtblTrials.Rows.Count;
                dtblTrials = new DataTable();
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                dtblTrials = objDBHelper.FillDataTable(strSelectQuery);


            }
            catch (Exception ex)
            {
                AccLogHandler.LogException("CTMSADMIN", ex);
            }
            return dtblTrials;
        }


        /*
          --------------------------------------------------------------------------------------------------------------------------------
          Function Name : SaveClientMaster
          Description : This method used to SAveClient Details
          Author : VENKATESAN.K
          Arguments : pstrclientname,pstrContactPerson,pstrusername,pstrpassword,pstrClientcode,logofilename,pstrmsg
          Returns : bool
          --------------------------------------------------------------------------------------------------------------------------------
          */
        public bool SaveClientMaster(string pstrclientname, string pstrContactPerson, string pstrusername, string pstrpassword, string pstrClientcode, string logofilename, ref string pstrmsg)
        {
            bool blnResult = true;
            DBHelper objDBHelper = new DBHelper();
            IDbConnection dconInsertClient = null;
            IDbTransaction dtrInsertClient = null;
            CoreLibrary.Login objLogin = null;
            objLogin = new CoreLibrary.Login();
            string strClientID = string.Empty;
            string strSelectQuery = string.Empty;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string UserSubTimeStamp = string.Empty;
            int lintValue = 0;
            int intResult = 0;
            try
            {
                dconInsertClient = objDBHelper.GetConnObject();
                dtrInsertClient = dconInsertClient.BeginTransaction();
                strSelectQuery = "SELECT COUNT(CLIENTNAME) FROM CLIENTMASTER WHERE UPPER(CLIENTNAME)=UPPER('" + pstrclientname + "')";
                int lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery.ToString()));
                if (lintCount > 0)
                {
                    blnResult = false;
                    pstrmsg = "Client name cannot be duplicate";
                }

                strSelectQuery = "";
                strSelectQuery = "SELECT COUNT(CLIENTCODE) FROM CLIENTMASTER WHERE UPPER(CLIENTCODE)=UPPER('" + pstrClientcode + "')";
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery.ToString()));
                if (lintCount > 0)
                {
                    blnResult = false;
                    pstrmsg = "Client Code cannot be duplicate";
                }

                strSelectQuery = "";
                strSelectQuery = "SELECT COUNT(LOGINID) FROM CTUSER WHERE UPPER(LOGINID)=UPPER('" + pstrusername + "')";
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery.ToString()));
                if (lintCount > 0)
                {
                    blnResult = false;
                    pstrmsg = "User Name Code cannot be duplicate";
                }
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        UserSubTimeStamp = " to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ";

                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        UserSubTimeStamp = " convert(datetime,'" + strUTCDateTime + "')";

                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSelectQuery = ("SELECT CLIENTMASTER_SEQ.NEXTVAL FROM DUAL");
                        lintValue = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery.ToString()));

                        strSelectQuery = "";
                        strSelectQuery = "INSERT INTO CLIENTMASTER(CLIENTID,CLIENTNAME,CLIENTCODE,CONTACTPERSON,STATUS,CLIENTTYPE,LOGONAME) VALUES ";
                        strSelectQuery = strSelectQuery + "(" + lintValue + ",'" + pstrclientname + "' , '" + pstrClientcode + "','" + pstrContactPerson + "','Active','S','" + logofilename + "')";
                        intResult = objDBHelper.ExecuteNonQuery(strSelectQuery.ToString(), dtrInsertClient);
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSelectQuery = "INSERT INTO CLIENTMASTER(CLIENTNAME,CLIENTCODE,CONTACTPERSON,STATUS,CLIENTTYPE,LOGONAME) VALUES ";
                        strSelectQuery = strSelectQuery + "('" + pstrclientname + "' , '" + pstrClientcode + "','" + pstrContactPerson + "','Active','S','" + logofilename + "')";
                        intResult = objDBHelper.ExecuteNonQuery(strSelectQuery.ToString(), dtrInsertClient);
                    }

                    strSelectQuery = "";
                    strSelectQuery = "SELECT CLIENTID FROM CLIENTMASTER WHERE UPPER(CLIENTNAME)=UPPER('" + pstrclientname + "')";
                    strClientID = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery.ToString(), dtrInsertClient));

                    strSelectQuery = "";
                    strSelectQuery = "INSERT INTO CTUSER (LOGINID,USERTIMESTAMP,CLIENTID,PASSWORD,ISACTIVE,ISFIRSTLOGIN,LASTUPDATEDLOGINID,TIMEZONE,USERTYPE,ROLEID,FIRSTNAME,LASTNAME,LMSPASSSTATUS)VALUES";
                    strSelectQuery = strSelectQuery + "( '" + pstrusername + "'," + UserSubTimeStamp + ",'" + strClientID + "','" + objLogin.GetEncryptedPassword("", pstrpassword) + "',1,1,'Admin','GMT','A',1,'System','Administrator',1)";
                    intResult = objDBHelper.ExecuteNonQuery(strSelectQuery.ToString(), dtrInsertClient);

                    strSelectQuery = "";
                    strSelectQuery = "INSERT INTO CTUSERSITE (LOGINID,SITEID,ASSIGNTYPE)VALUES";
                    strSelectQuery = strSelectQuery + "( '" + pstrusername + "','-10000','I')";
                    intResult = objDBHelper.ExecuteNonQuery(strSelectQuery.ToString(), dtrInsertClient);

                    strSelectQuery = "";
                    strSelectQuery = "INSERT INTO CTROLE (ROLEID,CLIENTID,ROLETIMESTAMP,ROLENAME,ISDELETED,LASTUPDATEDLOGINID)";
                    strSelectQuery = strSelectQuery + "(SELECT ROLEID,'" + strClientID + "',ROLETIMESTAMP,ROLENAME,ISDELETED,LASTUPDATEDLOGINID FROM CTROLE WHERE CLIENTID = 1)";
                    intResult = objDBHelper.ExecuteNonQuery(strSelectQuery.ToString(), dtrInsertClient);

                    //strSelectQuery = "";
                    //strSelectQuery = "INSERT INTO CTRESOURCE (GROUPID,GROUPNAME,SUBGROUPID,SUBGROUPNAME,PRIVILEGEID,DISPLAYORDER,DESCRIPTION,CONTROLTYPE) ";
                    //strSelectQuery = strSelectQuery + "(SELECT GROUPID,GROUPNAME,SUBGROUPID,SUBGROUPNAME,PRIVILEGEID,DISPLAYORDER,DESCRIPTION,CONTROLTYPE FROM CTRESOURCE WHERE CLIENTID =1 )";
                    //intResult = objDBHelper.ExecuteNonQuery(strSelectQuery.ToString(), dtrInsertClient);

                    strSelectQuery = "";
                    strSelectQuery = "INSERT INTO CTROLERESOURCE (ROLEID,CLIENTID,PRIVILEGEID,PERMISSION)";
                    strSelectQuery = strSelectQuery + "(SELECT ROLEID,'" + strClientID + "',PRIVILEGEID,PERMISSION FROM CTROLERESOURCE WHERE CLIENTID = 1)";
                    intResult = objDBHelper.ExecuteNonQuery(strSelectQuery.ToString(), dtrInsertClient);

                    strSelectQuery = "";
                    strSelectQuery = "INSERT INTO CTSESSIONMANAGER(CLIENTID,KEYNAME,KEYVALUE) VALUES ('" + strClientID + "','InActiveLogOutTimeInMin','20')";
                    intResult = objDBHelper.ExecuteNonQuery(strSelectQuery.ToString(), dtrInsertClient);

                    strSelectQuery = "";
                    strSelectQuery = "INSERT INTO CTRBAC (CLIENTID,KEYNAME,KEYVALUE) values('" + strClientID + "','NoOfFailedLoginAttempts','5')";
                    intResult = objDBHelper.ExecuteNonQuery(strSelectQuery.ToString(), dtrInsertClient);

                    strSelectQuery = "";
                    strSelectQuery = "INSERT INTO CTRBAC (CLIENTID,KEYNAME,KEYVALUE) values('" + strClientID + "','PwdExpiryDays','60')";
                    intResult = objDBHelper.ExecuteNonQuery(strSelectQuery.ToString(), dtrInsertClient);

                    strSelectQuery = "";
                    strSelectQuery = "INSERT INTO CTRBAC (CLIENTID,KEYNAME,KEYVALUE) values('" + strClientID + "','PwdExpiryWarningDays','15')";
                    intResult = objDBHelper.ExecuteNonQuery(strSelectQuery.ToString(), dtrInsertClient);

                    dtrInsertClient.Commit();
                    blnResult = true;
                }

            }
            catch (Exception ExSaveClientMaster)
            {
                blnResult = false;
                if (dtrInsertClient != null)
                    dtrInsertClient.Rollback();
                AccLogHandler.LogException("CTMSADMIN", ExSaveClientMaster);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }

        /*
          --------------------------------------------------------------------------------------------------------------------------------
          Function Name : UpdateClientMaster
          Description : This method used to Update Client Details
          Author : VENKATESAN.K
          Arguments : pstrclientname,pstrContactPerson,pstrusername,pstrpassword,pstrClientcode,logofilename,pstrmsg,intClientID,pstrstatus
          Returns : bool
          --------------------------------------------------------------------------------------------------------------------------------
          */
        public bool UpdateClientMaster(string pstrclientname, string pstrContactPerson, string pstrusername, string pstrpassword, string pstrClientcode, string logofilename, string pstrstatus, int intClientID, ref string pstrmsg)
        {
            bool blnResult = true;
            string strquery = string.Empty;
            StringBuilder strupdatequery = new StringBuilder();
            CoreLibrary.Login objLogin = null;
            objLogin = new CoreLibrary.Login();
            int intExeucteResult = 0;
            int lintCount = 0;
            IDbConnection dconUpdateClient = null;
            IDbTransaction dtrUpdateClient = null;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                dconUpdateClient = objDBHelper.GetConnObject();
                dtrUpdateClient = dconUpdateClient.BeginTransaction();
                if (pstrclientname != "")
                {
                    strquery = "SELECT COUNT(CLIENTNAME) FROM CLIENTMASTER WHERE UPPER(CLIENTNAME)=UPPER('" + pstrclientname + "')";
                    lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strquery.ToString()));
                    if (lintCount > 0)
                    {
                        blnResult = false;
                        pstrmsg = "Client name cannot be duplicate";
                    }
                }
                if (pstrClientcode != "")
                {
                    strquery = "";
                    strquery = "SELECT COUNT(CLIENTCODE) FROM CLIENTMASTER WHERE UPPER(CLIENTCODE)=UPPER('" + pstrClientcode + "')";
                    lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strquery.ToString()));
                    if (lintCount > 0)
                    {
                        blnResult = false;
                        pstrmsg = "Client Code cannot be duplicate";
                    }
                }

                if (pstrpassword != "")
                {
                    strquery = "UPDATE CTUSER SET PASSWORD ='" + objLogin.GetEncryptedPassword("", pstrpassword) + "' WHERE CLIENTID = '" + intClientID + "' AND LOGINID = '" + pstrusername + "'";
                    intExeucteResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strquery.ToString(), dtrUpdateClient));
                }
                if (blnResult == true)
                {
                    strupdatequery.Append("UPDATE CLIENTMASTER SET STATUS = '" + pstrstatus + "'");
                    if (pstrclientname != "")
                    {
                        strupdatequery.Append(", CLIENTNAME = '" + pstrclientname + "'");
                    }
                    strupdatequery.Append(", CONTACTPERSON = '" + pstrContactPerson + "'");
                    if (pstrClientcode != "")
                    {
                        strupdatequery.Append(", CLIENTCODE = '" + pstrClientcode + "'");
                    }
                    if (logofilename != "")
                    {
                        strupdatequery.Append(", LOGONAME = '" + logofilename + "'");
                    }
                    strupdatequery.Append(" WHERE CLIENTID = '" + intClientID + "'");
                    intExeucteResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strupdatequery.ToString(), dtrUpdateClient));
                    dtrUpdateClient.Commit();
                }
                return blnResult;
            }

            catch (Exception ExUpdateClientMaster)
            {
                blnResult = false;
                if (dtrUpdateClient != null)
                    dtrUpdateClient.Rollback();
                AccLogHandler.LogException(Convert.ToString(intClientID), ExUpdateClientMaster);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        public DataTable GetClientInfo(string pstClientName)
        {
            DataTable dtbClient = new DataTable();
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                strSelectQuery = " SELECT CLIENTNAME,CLIENTMASTER.CLIENTCODE ,CONTACTPERSON ,LOGINID,STATUS,LOGONAME FROM CLIENTMASTER INNER JOIN CTUSER ON CTUSER.CLIENTID = CLIENTMASTER.CLIENTID";
                strSelectQuery = strSelectQuery + " WHERE CLIENTNAME = '" + pstClientName + "' ORDER BY USERTIMESTAMP ASC";
                dtbClient = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExGetClientInfo)
            {
                AccLogHandler.LogException("CTMSADMIN", ExGetClientInfo);
            }
            return dtbClient;
        }

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetClientID
        Description   : Method to Get Client ID
        Author        : PRAKASH NATARAJAN   
        Arguments     : pstrClientCode
        Returns       : Client ID
        ----------------------------------------------------------------------------------------------
        */
        public string GetClientID(string pstrClientCode)
        {
            string strClientID = string.Empty;
            string strquery = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                strquery = "SELECT CLIENTID FROM CLIENTMASTER WHERE UPPER(CLIENTCODE)=UPPER('" + pstrClientCode + "')";
                strClientID = Convert.ToString(objDBHelper.ExecuteScalar(strquery.ToString()));
            }
            catch (Exception ExGetClientID)
            {
                AccLogHandler.LogException(strClientID, ExGetClientID);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return strClientID;
        }



        # region AllocateUsersForSites
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : AllocateUsersForSites
      Description   : Method to allocate users for the respective Site
      Author        : PRAKASH NATARAJAN
      Arguments     : pintTrialID,pstrTrialName, pstrSiteList,pstrLoginID,ref strError
      Returns       : bool
      ----------------------------------------------------------------------------------------------
      */

        public bool AllocateUsersForSites(int pintTrialID, string pstrTrialName, string pstrUserList, string pstrSiteList, string pstrLoginID, ref string strErrorMsg)
        {
            DBHelper objDBHelper = new DBHelper();
            StringBuilder lstrQuery = new StringBuilder();
            IDbConnection ldconAllocateUsers = null;
            IDbTransaction ldtrAllocateUsers = null;
            DBHelper objDBHelperTrial = new DBHelper(pstrTrialName);
            IDbConnection ldconAllocateUsersTrial = null;
            IDbTransaction ldtrAllocateUsersTrial = null;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            int lintResult = 0;
            int lintCount = 0;
            int lintCountTrial = 0;
            string strQuery = string.Empty;            
            string lstrUserIDs = string.Empty;
            string[] lstrarrUserIDs = null;
            string lstrUserIDsValue = string.Empty;
            string lstrSiteIDs = string.Empty;
            string[] lstrarrSiteIDs = null;
            string lstrSiteIDsValue = string.Empty;

            try
            {              
                ldconAllocateUsers = objDBHelper.GetConnObject();
                ldtrAllocateUsers = ldconAllocateUsers.BeginTransaction();
                ldconAllocateUsersTrial = objDBHelperTrial.GetConnObject();
                ldtrAllocateUsersTrial = ldconAllocateUsersTrial.BeginTransaction();
                lstrUserIDs = pstrUserList.TrimEnd(',');
                lstrSiteIDs = pstrSiteList.TrimEnd(',');
                if (lstrUserIDs == "")
                    lstrUserIDsValue = "";
                else
                {
                    lstrUserIDsValue = "1";
                    lstrarrUserIDs = lstrUserIDs.Split(',');
                }
                if (lstrSiteIDs == "")
                    lstrSiteIDsValue = "";
                else
                {
                    lstrSiteIDsValue = "1";
                    lstrarrSiteIDs = lstrSiteIDs.Split(',');
                }

                #region CTUSERSITE Insertion
                if (lstrUserIDsValue == "1" && lstrSiteIDsValue == "1")
                {
                    for (int i = 0; i < lstrarrUserIDs.Length; i++)
                    {
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" SELECT COUNT(*) FROM CTUSERSITE WHERE LOGINID = '" + lstrarrUserIDs[i] + "' AND SITEID = -10000");
                        lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString(), ldtrAllocateUsers));
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" SELECT COUNT(*) FROM CTUSERSITE WHERE LOGINID = '" + lstrarrUserIDs[i] + "' AND SITEID = -10000");
                        lintCountTrial = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(lstrQuery.ToString(), ldtrAllocateUsersTrial));

                        if (lintCount == 0)
                        {
                            for (int j = 0; j < lstrarrSiteIDs.Length; j++)
                            {
                                lstrQuery.Length = 0;
                                lstrQuery.Append(" SELECT COUNT(*) FROM CTUSERSITE WHERE LOGINID = '" + lstrarrUserIDs[i] + "' AND SITEID= '" + lstrarrSiteIDs[j] + "'");
                                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString(), ldtrAllocateUsers));
                                if (lintCount == 0)
                                {
                                    lstrQuery.Length = 0;
                                    lstrQuery.Append("INSERT INTO CTUSERSITE(LOGINID,SITEID,ASSIGNTYPE) VALUES ('" + lstrarrUserIDs[i] + "','" + lstrarrSiteIDs[j] + "','I') ");
                                    lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrAllocateUsers);
                                }
                            }
                        }

                        if (lintCountTrial == 0)
                        {
                            for (int j = 0; j < lstrarrSiteIDs.Length; j++)
                            {
                                lstrQuery.Length = 0;
                                lstrQuery.Append("SELECT COUNT(*) FROM CTUSERSITE WHERE LOGINID = '" + lstrarrUserIDs[i] + "' AND SITEID= '" + lstrarrSiteIDs[j] + "' ");
                                lintCountTrial = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(lstrQuery.ToString(), ldtrAllocateUsersTrial));
                                if (lintCountTrial == 0)
                                {
                                    lstrQuery.Length = 0;
                                    lstrQuery.Append("INSERT INTO CTUSERSITE(LOGINID,SITEID,ASSIGNTYPE) VALUES ('" + lstrarrUserIDs[i] + "','" + lstrarrSiteIDs[j] + "','I') ");
                                    lintResult = objDBHelperTrial.ExecuteNonQuery(lstrQuery.ToString(), ldtrAllocateUsersTrial);
                                }
                            }
                        }
                    }
                }
                #endregion CTUSERSITE Insertion
                ldtrAllocateUsersTrial.Commit();
                ldtrAllocateUsers.Commit();
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                if (ldtrAllocateUsers != null)
                {
                    ldtrAllocateUsers.Rollback();
                }
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
            finally
            {
                ldconAllocateUsersTrial.Close();
                ldconAllocateUsers.Close();
            }

        }
        # endregion


        #region Get Trial Status
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetTrialStatus()
       Description   : Method is used to Get the Trial status
       Author        : Prakash Natarajan
       Arguments     : N/A
       Returns       : DataTable
       ----------------------------------------------------------------------------------------------
       */
        public DataTable GetTrialStatus(string pstrLoginID,ref int intCount)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            DataTable dtblTrialStatus = null;
            try
            {
                objDBHelper = new DBHelper();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "SELECT * FROM (SELECT COUNT(*) AS ACTIVE FROM  CTTRIALUSERS INNER JOIN CTTRIALS ON CTTRIALUSERS.TrialID=CTTRIALS.TrialID WHERE LOGINID='" + pstrLoginID + "' AND CTTRIALS.STATUS  = 'P') ACTIVE,";
                    strSQL += "(SELECT COUNT(*) AS SUSPENDED FROM   CTTRIALUSERS INNER JOIN CTTRIALS ON CTTRIALUSERS.TrialID=CTTRIALS.TrialID WHERE LOGINID='" + pstrLoginID + "' AND CTTRIALS.STATUS = 'R') SUSPENDED,";
                    strSQL += "(SELECT COUNT(*) AS CLOSED FROM   CTTRIALUSERS INNER JOIN CTTRIALS ON CTTRIALUSERS.TrialID=CTTRIALS.TrialID WHERE LOGINID='" + pstrLoginID + "' AND CTTRIALS.STATUS = 'S') CLOSED";
                    strSQL += "(SELECT COUNT(*) AS TERMINATED FROM   CTTRIALUSERS INNER JOIN CTTRIALS ON CTTRIALUSERS.TrialID=CTTRIALS.TrialID WHERE LOGINID='" + pstrLoginID + "' AND CTTRIALS.STATUS = 'T') TERMINATED";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = "SELECT * FROM (SELECT COUNT(*) AS ACTIVE FROM  CTTRIALUSERS INNER JOIN CTTRIALS ON CTTRIALUSERS.TrialID=CTTRIALS.TrialID WHERE LOGINID='" + pstrLoginID + "' AND CTTRIALS.STATUS  = 'P') ACTIVE,";
                    strSQL += "(SELECT COUNT(*) AS SUSPENDED FROM   CTTRIALUSERS INNER JOIN CTTRIALS ON CTTRIALUSERS.TrialID=CTTRIALS.TrialID WHERE LOGINID='" + pstrLoginID + "' AND CTTRIALS.STATUS = 'R') SUSPENDED,";
                    strSQL += "(SELECT COUNT(*) AS CLOSED FROM   CTTRIALUSERS INNER JOIN CTTRIALS ON CTTRIALUSERS.TrialID=CTTRIALS.TrialID WHERE LOGINID='" + pstrLoginID + "' AND CTTRIALS.STATUS = 'S') CLOSED,";
                    strSQL += "(SELECT COUNT(*) AS TERMINATED FROM   CTTRIALUSERS INNER JOIN CTTRIALS ON CTTRIALUSERS.TrialID=CTTRIALS.TrialID WHERE LOGINID='" + pstrLoginID + "' AND CTTRIALS.STATUS = 'T') TERMINATED";
                }
                dtblTrialStatus = objDBHelper.FillDataTable(strSQL);                
                foreach (DataRow drow in dtblTrialStatus.Rows)
                {
                    intCount = Convert.ToInt32(drow["ACTIVE"].ToString()) + Convert.ToInt32(drow["SUSPENDED"].ToString()) + Convert.ToInt32(drow["CLOSED"].ToString())+ Convert.ToInt32(drow["TERMINATED"].ToString());
                }             
               
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
            return dtblTrialStatus;
        }
        #endregion

        #region SaveUserPageLayoutForMobile
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : SaveUserPageLayoutForMobile
        Description   : Method is used to update the save user page layout 
        Author        : Bhavya D
        Arguments     : pstrClientID, pstrLoginID, pstrLanguage, pstrSecretQues1ID, pstrSecretQues2ID, pstrSecretAns1, pstrSecretAns2, strSelectedTimeZone
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        public bool SaveUserPageLayoutForMobile(string pstrClientID, string pstrLoginID, string pstrLanguage, string pstrSecretQues1ID, string pstrSecretQues2ID, string pstrSecretAns1, string pstrSecretAns2, string strSelectedTimeZone)
        {
            DBHelper objDBHelper = null;
            IDbConnection dconPreferences = null;
            IDbTransaction dtrPreferences = null;
            EventNotifier objEventNotifier = null;
            string strUTCDateTime = null;
            string strSQL = string.Empty;
            string strMessage = string.Empty;
            string strResourceDesc = string.Empty;
            int intExecuteResult = 0;
            GlobalizationManager objGlobalization = new GlobalizationManager();
            try
            {
                strUTCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper();
                dconPreferences = objDBHelper.GetConnObject();
                dtrPreferences = dconPreferences.BeginTransaction();
                objEventNotifier = new EventNotifier();
                // Update Secret Question and Answer
                strSQL = "UPDATE CTUSER SET SEQQTNID = '" + pstrSecretQues1ID + "',SEQQTNID2 ='" + pstrSecretQues2ID + "', SEQANS = '" + pstrSecretAns1 + "',SEQANS2='" + pstrSecretAns2 + "', TIMEZONE = '" + strSelectedTimeZone + "' WHERE LOGINID = '" + pstrLoginID + "' AND CLIENTID=" + pstrClientID + "";
                intExecuteResult = objDBHelper.ExecuteNonQuery(strSQL, dtrPreferences);
                dtrPreferences.Commit();
                return true;
            }
            catch (Exception exSaveUserPageLayoutForMobile)
            {
                dtrPreferences.Rollback();
                strMessage = objGlobalization.GetResourceLabel(pstrLanguage, "RES_AUDIT_FAILEDTOMODIFYUSERSETTINGS", ref strResourceDesc);
                objEventNotifier.LogNonCRFMessage(pstrClientID, "Groupware", "F", pstrLoginID, strUTCDateTime, "MODIFY", "", strMessage, QueueName.AuditLogQueue);
                AccLogHandler.LogException(pstrClientID, exSaveUserPageLayoutForMobile);
                return false;
            }
        }
        #endregion

    }
}
