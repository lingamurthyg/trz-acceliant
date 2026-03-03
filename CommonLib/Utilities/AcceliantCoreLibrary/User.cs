/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : User.cs
Type : Business Object 
Description : This class is used to get and set User related activities
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 23-Aug-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
0.1         11-Sep-2012     GOWRISHANKAR S      GetAddressBookUsers method added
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
using Acceliant.EventHandler;
using System.Xml;
using System.IO;
namespace Acceliant.CoreLibrary
{
    public class User
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strFrom = string.Empty;
        string strTrialName = string.Empty;
        int intSitesCount = 0;
        int intSelectedSitesCount = 0;
        public User()
        {
        }
        public User(string pstrFrom)
        {
            strFrom = pstrFrom;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetOtherUserLoggedInStatus
        Description : This Method is used to verfiy Other Users LoggedIn Status
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginID
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool GetOtherUserLoggedInStatus(string pstrTrialName, string pstrLoginID)
        {
            bool lblnReturn = false;
            try
            {
                DBHelper objDBHelper = new DBHelper();
                Login objLogin = new Login();
                string lstrClientID = objLogin.GetClientIDByTrialName(pstrTrialName);
                if (Convert.ToInt32(objDBHelper.ExecuteScalar("SELECT COUNT(*) FROM SESSIONINFO WHERE LOGINID NOT IN ('" + pstrLoginID + "') AND CLIENTID NOT IN (" + lstrClientID + ")")) > 0)
                    lblnReturn = true;
            }
            catch (Exception ExGetOtherUserLoggedInStatus)
            {
                throw ExGetOtherUserLoggedInStatus;
            }
            return lblnReturn;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : VerifyUsers
        Description : This Method is used to verfiy users
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pobjDBHelper, pstrSelectedSites
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string VerifyUsers(string pstrTrialName, DBHelper pobjDBHelper, string pstrSelectedLoginIDs)
        {
            string lstrQuery = string.Empty;
            DataTable dtblUsers = null;
            string strInvalidUserIDs = string.Empty;
            string[] strarrUserIDs = null;
            try
            {
                dtblUsers = GetAllUserInfo(pstrTrialName, "");
                strarrUserIDs = pstrSelectedLoginIDs.Split(',');
                for (int intIndex = 0; intIndex < strarrUserIDs.Length; intIndex++)
                {
                    if (dtblUsers.Select("LOGINID = '" + strarrUserIDs[intIndex] + "'").Length == 0)
                        strInvalidUserIDs = strInvalidUserIDs + strarrUserIDs[intIndex] + ",";
                }
                strInvalidUserIDs = strInvalidUserIDs.TrimEnd(',');
            }
            catch (Exception ExVerifyUsers)
            {
                throw ExVerifyUsers;
            }
            finally
            {
            }
            return strInvalidUserIDs;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetUserInfoforMobileDevice
        Description : This method used to Retrieve a selected user information
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginId
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetUserInfoforMobileDevice(string pstrClientID, string pstrLoginID)
        {
            DataTable ldtblUsers = new DataTable();
            string lstrSelectQuery = string.Empty;
            string lstrAssignedSiteIDs = string.Empty;
            string lstrSelectedSites = string.Empty;
            string lstrAssignSiteType = string.Empty;
            string lstrSelectedSiteIDs = string.Empty;
            string lstrExcludeSiteIDs = string.Empty;
            string lstrExcludeSites = string.Empty;
            string lstrSelectSubjectIDs = string.Empty;
            string lstrSelectSubjects = string.Empty;
            string lstrSelectedTrialIDs = string.Empty;
            string lstrSelectedTrials = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper();
                lstrSelectQuery = "SELECT FIRSTNAME,LASTNAME,PASSWORD,PASSWORDCHANGEDATE,WORKPHONENO,HOMEPHONENO,FAXNO,EMAILID,TITLE,ISACTIVE,ISFIRSTLOGIN,LASTUPDATEDLOGINID,PICTURE,TIMEZONE,LMSPASSSTATUS,ROLEID, USERTHEME, USERTYPE,ALLOWSCROLL, ' ' AS ASSIGNEDSITETYPE, ' ' AS ASSIGNEDSITEIDENTIFIERS, ' ' AS ASSIGNEDSITEIDS, ' ' AS EXCLUDEDSITEIDENTIFIERS, ' ' AS EXCLUDEDSITEIDS, ' ' AS EXISTINGTRIALNAMES, ' ' AS EXISTINGTRIALIDS FROM CTUSER WHERE LOGINID = '" + pstrLoginID + "' AND CLIENTID ='" + pstrClientID + "'";
                ldtblUsers = objDBHelper.FillDataTable(lstrSelectQuery);
                #region "GetAssignedSites"
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "' AND CTUSERSITE.CLIENTID ='" + pstrClientID + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS varchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginID + "' AND T.CLIENTID ='" + pstrClientID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                lstrAssignedSiteIDs = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                lstrAssignedSiteIDs = lstrAssignedSiteIDs.Trim().TrimEnd(',');
                if (lstrAssignedSiteIDs != "-10000")
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND STATUS <> 'Y' AND LOGINID = '" + pstrLoginID + "' AND CTUSERSITE.CLIENTID ='" + pstrClientID + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS varchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND SITE.STATUS <> 'Y' AND LOGINID = '" + pstrLoginID + "' AND T.CLIENTID ='" + pstrClientID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                    lstrAssignedSiteIDs = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                    lstrAssignedSiteIDs = lstrAssignedSiteIDs.Trim().TrimEnd(',');
                }
                if (lstrAssignedSiteIDs == "-10000")
                {
                    lstrSelectedSites = "ALL";
                    lstrAssignSiteType = "ALL";
                }
                else if (lstrAssignedSiteIDs != string.Empty)
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SITEIDENTIFIER || ',')).EXTRACT('//text()').GetClobVal() SITEIDENTIFIER FROM SITE WHERE SITEID IN (" + lstrAssignedSiteIDs + ")";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEIDENTIFIER] AS varchar)  FROM SITE T WHERE SITEID IN (" + lstrAssignedSiteIDs + ") FOR XML PATH('')),2,200000) AS SingleCol";
                    lstrSelectedSites = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                    lstrSelectedSites = lstrSelectedSites.Trim().TrimEnd(',');
                    lstrSelectedSiteIDs = lstrAssignedSiteIDs;
                    lstrAssignSiteType = "SITE";
                }
                //if (lstrSelectedSites.Trim() == string.Empty)
                //{
                //    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                //        lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SITEGROUPID || ',')).EXTRACT('//text()').GetClobVal() SITEGROUPID FROM CTUSERSITEGROUP WHERE LOGINID = '" + pstrLoginID + "'";
                //    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                //        lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEGROUPID] AS varchar)  FROM CTUSERSITEGROUP T WHERE LOGINID = '" + pstrLoginID + "' FOR XML PATH('')),2,200000) AS SingleCol";

                //    lstrSelectedSiteIDs = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                //    lstrSelectedSiteIDs = lstrSelectedSiteIDs.Trim().TrimEnd(',');
                //    if (lstrSelectedSiteIDs != string.Empty)
                //    {
                //        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                //            lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,GROUPNAME || '(G),')).EXTRACT('//text()').GetClobVal() GROUPNAME FROM GROUPS WHERE GROUPID IN (" + lstrSelectedSiteIDs + ")";
                //        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                //            lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(RTRIM(T.[GROUPNAME]) AS varchar)+'(G)'  FROM GROUPS T WHERE GROUPID IN (" + lstrSelectedSiteIDs + ") FOR XML PATH('')),2,200000) AS SingleCol";
                //        lstrSelectedSites = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                //        lstrSelectedSites = lstrSelectedSites.Trim().TrimEnd(',');
                //        lstrAssignSiteType = "GROUP";
                //    }
                //}
                #endregion "GetAssignedSites"

                #region "GetExcludedSites"
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'E' AND STATUS <> 'Y' AND LOGINID = '" + pstrLoginID + "' AND CTUSERSITE.CLIENTID ='" + pstrClientID + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS varchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'E' AND SITE.STATUS <> 'Y' AND LOGINID = '" + pstrLoginID + "' AND T.CLIENTID ='" + pstrClientID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                lstrExcludeSiteIDs = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                lstrExcludeSiteIDs = lstrExcludeSiteIDs.Trim().TrimEnd(',');
                if (lstrExcludeSiteIDs.Trim() != string.Empty)
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SITEIDENTIFIER || ',')).EXTRACT('//text()').GetClobVal() SITEIDENTIFIER FROM SITE WHERE SITEID IN (" + lstrExcludeSiteIDs + ")";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEIDENTIFIER] AS varchar)  FROM SITE T WHERE SITEID IN (" + lstrExcludeSiteIDs + ") FOR XML PATH('')),2,200000) AS SingleCol";
                    lstrExcludeSites = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                    lstrExcludeSites = lstrExcludeSites.Trim().TrimEnd(',');
                }
                #endregion "GetExcludedSites"

                #region "getassignedtrials"

                //Trial Ids
                lstrSelectQuery = "";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTTRIALUSERS.TRIALID || ',')).EXTRACT('//text()').GetClobVal() TRIALID FROM CTTRIALUSERS LEFT OUTER JOIN CTTRIALS ON CTTRIALS.TRIALID = CTTRIALUSERS.TRIALID WHERE CTTRIALUSERS.LOGINID = '" + pstrLoginID + "' AND CTTRIALUSERS.STATUS=1 ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[TRIALID] AS nvarchar)  FROM CTTRIALUSERS T LEFT OUTER JOIN CTTRIALS ON CTTRIALS.TRIALID = T.TRIALID WHERE T.LOGINID = '" + pstrLoginID + "' AND T.STATUS=1 FOR XML PATH('')),2,200000) AS SingleCol";
                lstrSelectedTrialIDs = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                lstrSelectedTrialIDs = lstrSelectedTrialIDs.Trim().TrimEnd(',');


                //Trial Names
                lstrSelectQuery = "";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTTRIALS.TRIALNAME || ',')).EXTRACT('//text()').GetClobVal() TRIALID FROM CTTRIALUSERS LEFT OUTER JOIN CTTRIALS ON CTTRIALS.TRIALID = CTTRIALUSERS.TRIALID WHERE CTTRIALUSERS.LOGINID = '" + pstrLoginID + "' AND CTTRIALUSERS.STATUS=1";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[TRIALNAME] AS nvarchar)  FROM CTTRIALS T LEFT OUTER JOIN CTTRIALUSERS ON CTTRIALUSERS.TRIALID = T.TRIALID WHERE CTTRIALUSERS.LOGINID = '" + pstrLoginID + "' AND CTTRIALUSERS.STATUS=1 FOR XML PATH('')),2,200000) AS SingleCol";
                lstrSelectedTrials = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                lstrSelectedTrials = lstrSelectedTrials.Trim().TrimEnd(',');

                #endregion "getassignedtrials"

                ldtblUsers.Rows[0]["ASSIGNEDSITETYPE"] = lstrAssignSiteType;
                ldtblUsers.Rows[0]["ASSIGNEDSITEIDENTIFIERS"] = lstrSelectedSites;
                ldtblUsers.Rows[0]["ASSIGNEDSITEIDS"] = lstrSelectedSiteIDs;
                ldtblUsers.Rows[0]["EXCLUDEDSITEIDENTIFIERS"] = lstrExcludeSites;
                ldtblUsers.Rows[0]["EXCLUDEDSITEIDS"] = lstrExcludeSiteIDs;
                ldtblUsers.Rows[0]["EXISTINGTRIALIDS"] = lstrSelectedTrialIDs;
                ldtblUsers.Rows[0]["EXISTINGTRIALNAMES"] = lstrSelectedTrials;
                ldtblUsers.AcceptChanges();
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrClientID, ExUserList);
            }
            return ldtblUsers;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllUserInfo
        Description : To List selected Users
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetAllUserInfo(string pstrTrialName, string pstrAdditionalWhereCondition)
        {
            DataTable ldtblUsers = new DataTable();
            string strSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT LASTNAME,FIRSTNAME,TITLE,LOGINID,ROLEID,ROLENAME,SITELIST,ISACTIVE,TITLE,GROUPNAME, LOGGEDIN, Rank from (Select distinct LASTNAME,FIRSTNAME,TITLE,LOGINID,ROLEID,ROLENAME,SITELIST,ISACTIVE,GROUPNAME, LoggedIn, row_number() over(Order BY LASTNAME ASC) as Rank FROM USERLISTVIEW) A ";
                strSelectQuery = strSelectQuery + " WHERE RANK > 0 ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                ldtblUsers = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
            }
            return ldtblUsers;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllUserInfo
        Description : To List selected Users for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetAllUserInfo(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable ldtblUsers = new DataTable();
            string strSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT LASTNAME, FIRSTNAME,LOGINID,ROLEID,ROLENAME,ISACTIVE,LOGGEDIN, SITELIST,USERTYPE, ";
                strSelectQuery = strSelectQuery + "Rank from (Select distinct LASTNAME,FIRSTNAME,LOGINID,ROLEID,ROLENAME,ISACTIVE,LoggedIn, SITELIST,USERTYPE,";
                strSelectQuery = strSelectQuery + " row_number() over(Order BY " + pstrSortExpression + ") as Rank FROM USERLISTVIEW ";
                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                }

                strSelectQuery = strSelectQuery + " ) A ";
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                ldtblUsers = objDBHelper.FillDataTable(strSelectQuery);
                strSelectQuery = string.Empty;
                strSelectQuery = "Select COUNT(LOGINID) as COUNT FROM USERLISTVIEW ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
            }
            return ldtblUsers;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAddressBookUsers
        Description : To List Address Book Users for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords, pstrFromPage
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetAddressBookUsers(string pstrTrialName, string pstrAdditionalWhereCondition, int pintStartNum, int pintEndNum, ref int intTotalRecords, string pstrFromPage, string pstrLoginId, string pstrClientID)
        {
            DataTable ldtblUsers = new DataTable();
            string lstrSelectQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                if (pstrTrialName != string.Empty)
                    objDBHelper = new DBHelper(pstrTrialName);
                else
                    objDBHelper = new DBHelper();
                if (pstrFromPage == "TEAMSITE")
                {
                    lstrSelectQuery = "SELECT LOGINID, NAME, LASTNAME, Rank FROM ( ";
                    lstrSelectQuery = lstrSelectQuery + "SELECT LOGINID, NAME, LASTNAME, row_number() over(Order BY LASTNAME ASC) as Rank FROM ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectQuery = lstrSelectQuery + "(SELECT LOGINID, LASTNAME || ' ' || FIRSTNAME AS NAME, LASTNAME  ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectQuery = lstrSelectQuery + "(SELECT LOGINID, CAST(LASTNAME AS NVARCHAR) + ' ' + CAST(FIRSTNAME AS NVARCHAR) AS NAME, LASTNAME   ";
                    lstrSelectQuery = lstrSelectQuery + "FROM CTUSER WHERE ISACTIVE = '1' AND ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectQuery = lstrSelectQuery + " NVL(LOGINID,'N') <> 'N' ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectQuery = lstrSelectQuery + " ISNULL(LOGINID,'N') <> 'N' ";
                    //lstrSelectQuery = lstrSelectQuery + " AND ISDELETED = '0' ";
                    lstrSelectQuery = lstrSelectQuery + "UNION ALL ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectQuery = lstrSelectQuery + "SELECT SMTPADDRESS, NAME|| '(G)', '' FROM ADDRESSBOOK ";
                    if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectQuery = lstrSelectQuery + "SELECT SMTPADDRESS, NAME+'(G)', '' FROM ADDRESSBOOK ";
                    lstrSelectQuery = lstrSelectQuery + " WHERE loginid = '" + pstrLoginId + "' AND IsDeleted = '0' AND NAME <> 'STATUS' AND ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectQuery = lstrSelectQuery + " NVL(NOTGRP,'N') <> 'Y' ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectQuery = lstrSelectQuery + " ISNULL(NOTGRP,'N') <> 'Y' ";
                    lstrSelectQuery = lstrSelectQuery + ") A WHERE 1 = 1 ";
                    if (pstrAdditionalWhereCondition.Length > 0)
                        lstrSelectQuery = lstrSelectQuery + " " + pstrAdditionalWhereCondition;
                    lstrSelectQuery = lstrSelectQuery + ") B  ";
                    lstrSelectQuery = lstrSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                    lstrSelectQuery = lstrSelectQuery + " Order By Rank ASC ";

                    ldtblUsers = objDBHelper.FillDataTable(lstrSelectQuery);

                    lstrSelectQuery = "SELECT COUNT(LOGINID) FROM( SELECT LOGINID, LASTNAME, '' AS NAME FROM CTUSER WHERE ISACTIVE = '1' "; // AND ISDELETED = '0' ";                    
                    lstrSelectQuery = lstrSelectQuery + " UNION ALL ";
                    lstrSelectQuery = lstrSelectQuery + " SELECT SMTPADDRESS AS LOGINID, '' AS LASTNAME, NAME FROM ADDRESSBOOK ";
                    lstrSelectQuery = lstrSelectQuery + " WHERE loginid = '" + pstrLoginId + "' AND IsDeleted = '0' AND NAME <> 'STATUS' ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectQuery = lstrSelectQuery + " AND NVL(NOTGRP,'N') <> 'Y' ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectQuery = lstrSelectQuery + " AND ISNULL(NOTGRP,'N') <> 'Y' ";
                    lstrSelectQuery = lstrSelectQuery + ") A WHERE 1 = 1 ";
                    if (pstrAdditionalWhereCondition.Length > 0)
                        lstrSelectQuery = lstrSelectQuery + " " + pstrAdditionalWhereCondition;
                    intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSelectQuery));
                }
                else
                {
                    lstrSelectQuery = "SELECT LOGINID, NAME, LASTNAME, Rank from ";
                    if (pstrTrialName != string.Empty)
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrSelectQuery = lstrSelectQuery + "(SELECT LOGINID, LASTNAME || ' ' || FIRSTNAME AS NAME, LASTNAME, ";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrSelectQuery = lstrSelectQuery + "(SELECT LOGINID, CAST(LASTNAME AS NVARCHAR) + ' ' + CAST(FIRSTNAME AS NVARCHAR) AS NAME, LASTNAME,";
                    }
                    else
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrSelectQuery = lstrSelectQuery + "(SELECT LOGINID, LASTNAME || ' ' || FIRSTNAME AS NAME, LASTNAME, ";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrSelectQuery = lstrSelectQuery + "(SELECT LOGINID, CAST(LASTNAME AS NVARCHAR) + ' ' + CAST(FIRSTNAME AS NVARCHAR) AS NAME, LASTNAME,  ";
                    }
                    lstrSelectQuery = lstrSelectQuery + " row_number() over(Order BY LASTNAME ASC) as Rank FROM CTUSER WHERE ISACTIVE = '1' ";
                    if (pstrTrialName == string.Empty)
                        lstrSelectQuery = lstrSelectQuery + "AND CLIENTID='" + pstrClientID + "' AND ROLEID<>12 ";
                    if (pstrAdditionalWhereCondition.Length > 0)
                        lstrSelectQuery = lstrSelectQuery + " " + pstrAdditionalWhereCondition;
                    if (pstrFromPage == "LMSFORCEPASS")
                        lstrSelectQuery = lstrSelectQuery + " AND LMSPASSSTATUS != 1";
                    lstrSelectQuery = lstrSelectQuery + ") A ";
                    lstrSelectQuery = lstrSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                    lstrSelectQuery = lstrSelectQuery + " Order By Rank ASC ";
                    //ldtblUsers = objDBHelper.FillDataTable(lstrSelectQuery, "UserList");
                    ldtblUsers = objDBHelper.FillDataTable(lstrSelectQuery);

                    lstrSelectQuery = "Select COUNT(LOGINID) as COUNT FROM CTUSER WHERE ISACTIVE = '1' ";
                    if (pstrTrialName == string.Empty)
                        lstrSelectQuery = lstrSelectQuery + "AND CLIENTID='" + pstrClientID + "' AND ROLEID<>12 ";
                    if (pstrAdditionalWhereCondition.Length > 0)
                        lstrSelectQuery = lstrSelectQuery + " " + pstrAdditionalWhereCondition;
                    if (pstrFromPage == "LMSFORCEPASS")
                        lstrSelectQuery = lstrSelectQuery + " AND LMSPASSSTATUS != 1";
                    intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSelectQuery));

                }
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
            }
            return ldtblUsers;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetEPROAddressBookUsers
        Description : This method used to Retrieve a selected user Site Access Info
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginId, pstrSiteAssignedType
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public DataTable GetEPROAddressBookUsers(string pstrTrialName, string pstrAdditionalWhereCondition, int pintStartNum, int pintEndNum, ref int intTotalRecords, string pstrFromPage, string pstrLoginId, string pstrClientID)
        {
            DataTable ldtblUsers = new DataTable();
            string lstrSelectQuery = string.Empty;
            string lstrSelectQueryCount = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                if (pstrTrialName != string.Empty)
                    objDBHelper = new DBHelper(pstrTrialName);
                else
                    objDBHelper = new DBHelper();
                lstrSelectQuery = "SELECT LOGINID, NAME, LASTNAME, Rank from ";
                lstrSelectQuery = lstrSelectQuery + "( SELECT LOGINID, NAME, LASTNAME, ISACTIVE, ISDELETED, Rank from ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = lstrSelectQuery + "(SELECT LOGINID, LASTNAME || ' ' || FIRSTNAME AS NAME, LASTNAME, ISACTIVE, ISDELETED, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = lstrSelectQuery + "(SELECT LOGINID, CAST(LASTNAME AS NVARCHAR) + ' ' + CAST(FIRSTNAME AS NVARCHAR) AS NAME, LASTNAME, ISACTIVE, ISDELETED, ";
                lstrSelectQuery = lstrSelectQuery + " row_number() over(Order BY LASTNAME ASC) as Rank FROM EPRO_CTUSER ) B WHERE ISACTIVE = '1' AND ISDELETED = '0' ";
              //  if (strTrialName == string.Empty)
                   // lstrSelectQuery = lstrSelectQuery + "AND CLIENTID='" + pstrClientID + "' ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    lstrSelectQuery = lstrSelectQuery + " " + pstrAdditionalWhereCondition;
                lstrSelectQuery = lstrSelectQuery + ") A ";
                lstrSelectQueryCount = lstrSelectQuery;
                lstrSelectQuery = lstrSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                lstrSelectQuery = lstrSelectQuery + " Order By Rank ASC ";
                ldtblUsers = objDBHelper.FillDataTable(lstrSelectQueryCount);
                intTotalRecords = ldtblUsers.Rows.Count;
                ldtblUsers.Clear();
                ldtblUsers = objDBHelper.FillDataTable(lstrSelectQuery);
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
            }
            return ldtblUsers;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetUserSiteAccess
        Description : This method used to Retrieve a selected users Site Access Info
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, dtblLoginSiteAccess
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public void GetUserSiteAccess(string pstrTrialName, ref DataTable dtblLoginSiteAccess)
        {
            string strSiteAccess = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            string strExcludedSites = string.Empty;
            string strAssignedSites = string.Empty;
            string strAssignedGroupIds = string.Empty;
            string strAssignedGroups = string.Empty;
            string strAssignedSubjectIds = string.Empty;
            string strAssignedSubjects = string.Empty;
            string strTrialAccessIds = string.Empty;
            string strTrialAccessNames = string.Empty;
            DataTable dtblSiteAccess = new DataTable();
            string strLoginID = string.Empty;
            int lintUserLoop = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                for (lintUserLoop = 0; lintUserLoop < dtblLoginSiteAccess.Rows.Count; lintUserLoop++)
                {
                    strLoginID = dtblLoginSiteAccess.Rows[lintUserLoop]["LOGINID"].ToString();
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + strLoginID + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + strLoginID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                    strSiteAccess = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    strSiteAccess = strSiteAccess.Trim().TrimEnd(',');
                    if (strSiteAccess.Trim() != "-10000")
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SITE.SITEIDENTIFIER || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND STATUS <> 'Y' AND SITE.DELETED <>'Y' AND LOGINID = '" + strLoginID + "'";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(SITE.[SITEIDENTIFIER] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND SITE.STATUS <> 'Y' AND SITE.DELETED <>'Y' AND LOGINID = '" + strLoginID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                        strSiteAccess = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                        strSiteAccess = strSiteAccess.Trim().TrimEnd(',');
                    }
                    if (strSiteAccess.Trim() == "-10000")
                    {
                        strSiteAccess = "ALL";
                        #region "GetExcludedSites"
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'E' AND STATUS <> 'Y' AND LOGINID = '" + strLoginID + "'";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'E' AND SITE.STATUS <> 'Y' AND LOGINID = '" + strLoginID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                        strExcludedSiteIds = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                        strExcludedSiteIds = strExcludedSiteIds.Trim().TrimEnd(',');
                        if (strExcludedSiteIds.Trim() != string.Empty)
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SITEIDENTIFIER || ', ')).EXTRACT('//text()').GetClobVal() SITEIDENTIFIER FROM SITE WHERE SITEID NOT IN (" + strExcludedSiteIds + ")";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strSelectQuery = "SELECT SUBSTRING((SELECT ', ' + CAST(RTRIM(T.[SITEIDENTIFIER]) AS nvarchar)  FROM SITE T WHERE SITEID NOT IN (" + strExcludedSiteIds + ") FOR XML PATH('')),2,200000) AS SingleCol";
                            strAssignedSites = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                            strAssignedSites = strAssignedSites.Trim().TrimEnd(',');
                        }
                        #endregion "GetExcludedSites"
                    }

                    if (strAssignedSites.Trim() != string.Empty)
                    {
                        strSiteAccess = strAssignedSites.Trim();
                        strAssignedSites = string.Empty;
                    }

                    #region "Assigned Subjects"
                    if (strSiteAccess == string.Empty)
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CRFOBJECTID || ',')).EXTRACT('//text()').GetClobVal() CRFOBJECTID FROM CTUSERSUBJECTS WHERE LOGINID = '" + strLoginID + "'";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[CRFOBJECTID] AS nvarchar)  FROM CTUSERSUBJECTS T WHERE LOGINID = '" + strLoginID + "' FOR XML PATH('')),2,200000) AS SingleCol";

                        strAssignedSubjectIds = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                        strAssignedSubjectIds = strAssignedSubjectIds.Trim().TrimEnd(',');
                        if (strAssignedSubjectIds.Trim() != string.Empty)
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SUBJECTID || ',')).EXTRACT('//text()').GetClobVal() SUBJECTID FROM CRFDATA WHERE CRFOBJECTID IN (" + strAssignedSubjectIds + ")";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strSelectQuery = "SELECT SUBSTRING((SELECT ', ' + CAST(RTRIM(T.[SUBJECTID]) AS nvarchar)  FROM CRFDATA T WHERE CRFOBJECTID IN (" + strAssignedSubjectIds + ") FOR XML PATH('')),2,200000) AS SingleCol";
                            strAssignedSubjects = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                            strAssignedSubjects = strAssignedSubjects.Trim().TrimEnd(',');
                            strSiteAccess = strAssignedSubjects.Trim();
                        }
                    }
                    #endregion "Assigned Subjects"
                    strSiteAccess = strSiteAccess.TrimEnd(',');

                    #region "Get User Subjects"
                    if (pstrTrialName != string.Empty)
                    {
                        strSelectQuery = "";
                        DBHelper objDBHelperTrial = new DBHelper(pstrTrialName);
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CRFOBJECTID || ',')).EXTRACT('//text()').GetClobVal() CRFOBJECTID FROM CTUSERSUBJECTS WHERE LOGINID = '" + strLoginID + "'";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[CRFOBJECTID] AS nvarchar)  FROM CTUSERSUBJECTS T WHERE LOGINID = '" + strLoginID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                        strAssignedSubjectIds = Convert.ToString(objDBHelperTrial.ExecuteScalar(strSelectQuery));
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SUBJECTID || ',')).EXTRACT('//text()').GetClobVal() SUBJECTID FROM CRFDATA,CTUSERSUBJECTS WHERE CRFDATA.CRFOBJECTID = CTUSERSUBJECTS.CRFOBJECTID AND CTUSERSUBJECTS.LOGINID='" + strLoginID + "'";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strSelectQuery = "SELECT SUBSTRING((SELECT ', ' + CAST(RTRIM(T.[SUBJECTID]) AS nvarchar)  FROM CRFDATA T,CTUSERSUBJECTS WHERE T.CRFOBJECTID =CTUSERSUBJECTS.CRFOBJECTID AND CTUSERSUBJECTS.LOGINID='" + strLoginID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                        strAssignedSubjects = Convert.ToString(objDBHelperTrial.ExecuteScalar(strSelectQuery));
                        strAssignedSubjects = strAssignedSubjects.Trim().TrimEnd(',');
                    }
                    #endregion "Get User Subjects"

                    dtblLoginSiteAccess.Rows[lintUserLoop]["SITEACCESS"] = strSiteAccess;
                    dtblLoginSiteAccess.Rows[lintUserLoop]["TRIALID"] = strTrialAccessIds;
                    dtblLoginSiteAccess.Rows[lintUserLoop]["TRIALNAME"] = strTrialAccessNames;
                    dtblLoginSiteAccess.Rows[lintUserLoop]["CRFOBJECTID"] = strAssignedSubjectIds;
                    dtblLoginSiteAccess.Rows[lintUserLoop]["SUBJECTNAME"] = strAssignedSubjects;
                }
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetUserSiteAccess
        Description : This method used to Retrieve a selected user Site Access Info
        Author : GOWRISHANKAR S
        Arguments : pstrLoginId , pstrClientID
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public string GetUserSiteAccess(string pstrLoginId, string pstrClientID)
        {
            string strSiteAccess = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            string strExcludedSites = string.Empty;
            string strAssignedSites = string.Empty;
            string strAssignedGroupIds = string.Empty;
            string strAssignedGroups = string.Empty;
            string strAssignedSubjectIds = string.Empty;
            string strAssignedSubjects = string.Empty;
            DataTable dtblSiteAccess = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginId + "' AND CTUSERSITE.CLIENTID = '" + pstrClientID + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginId + "' AND T.CLIENTID = '" + pstrClientID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                strSiteAccess = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                strSiteAccess = strSiteAccess.Trim().TrimEnd(',');
                if (strSiteAccess.Trim() != "-10000")
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SITE.SITEIDENTIFIER || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND STATUS <> 'Y' AND LOGINID = '" + pstrLoginId + "' AND CTUSERSITE.CLIENTID = '" + pstrClientID + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(SITE.[SITEIDENTIFIER] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND SITE.STATUS <> 'Y' AND LOGINID = '" + pstrLoginId + "' AND T.CLIENTID = '" + pstrClientID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                    strSiteAccess = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    strSiteAccess = strSiteAccess.Trim().TrimEnd(',');
                }
                if (strSiteAccess.Trim() == "-10000")
                {
                    strSiteAccess = "ALL";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'E' AND STATUS <> 'Y' AND LOGINID = '" + pstrLoginId + "' AND CTUSERSITE.CLIENTID = '" + pstrClientID + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'E' AND SITE.STATUS <> 'Y' AND LOGINID = '" + pstrLoginId + "' AND T.CLIENTID = '" + pstrClientID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                    strExcludedSiteIds = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    strExcludedSiteIds = strExcludedSiteIds.Trim().TrimEnd(',');
                    if (strExcludedSiteIds.Trim() != string.Empty)
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SITEIDENTIFIER || ', ')).EXTRACT('//text()').GetClobVal() SITEIDENTIFIER FROM SITE WHERE SITEID NOT IN (" + strExcludedSiteIds + ")";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strSelectQuery = "SELECT SUBSTRING((SELECT ', ' + CAST(RTRIM(T.[SITEIDENTIFIER]) AS nvarchar)  FROM SITE T WHERE SITEID NOT IN (" + strExcludedSiteIds + ") FOR XML PATH('')),2,200000) AS SingleCol";
                        strAssignedSites = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                        strAssignedSites = strAssignedSites.Trim().TrimEnd(',');
                    }
                }
                if (strAssignedSites.Trim() != string.Empty)
                {
                    strSiteAccess = strAssignedSites.Trim();
                    strAssignedSites = string.Empty;
                }
                strSiteAccess = strSiteAccess.TrimEnd(',');
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException("CTMSADMIN", ExUserList);
            }
            finally
            {
            }
            return strSiteAccess;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGlobalUserSiteAccess
        Description : This method used to Retrieve a selected users Site Access Info
        Author : Prakash Natarajan
        Arguments : dtblLoginSiteAccess
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public void GetGlobalUserSiteAccess(string pstrClientID, ref DataTable dtblLoginSiteAccess)
        {
            string strSiteAccess = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            string strExcludedSites = string.Empty;
            string strAssignedSites = string.Empty;
            string strAssignedGroupIds = string.Empty;
            string strAssignedGroups = string.Empty;
            string strAssignedSubjectIds = string.Empty;
            string strAssignedSubjects = string.Empty;
            string strTrialAccessIds = string.Empty;
            string strTrialAccessNames = string.Empty;
            DataTable dtblSiteAccess = new DataTable();
            string strLoginID = string.Empty;
            int lintUserLoop = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper();
                for (lintUserLoop = 0; lintUserLoop < dtblLoginSiteAccess.Rows.Count; lintUserLoop++)
                {
                    strLoginID = dtblLoginSiteAccess.Rows[lintUserLoop]["LOGINID"].ToString();
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + strLoginID + "' AND CTUSERSITE.CLIENTID = '" + pstrClientID + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + strLoginID + "' AND T.CLIENTID = '" + pstrClientID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                    strSiteAccess = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    strSiteAccess = strSiteAccess.Trim().TrimEnd(',');
                    if (strSiteAccess.Trim() != "-10000")
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SITE.SITEIDENTIFIER || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND STATUS <> 'Y'  AND SITE.DELETED <>'Y' AND LOGINID = '" + strLoginID + "' AND CTUSERSITE.CLIENTID = '" + pstrClientID + "'";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(SITE.[SITEIDENTIFIER] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND SITE.STATUS <> 'Y' AND SITE.DELETED <>'Y' AND LOGINID = '" + strLoginID + "' AND T.CLIENTID = '" + pstrClientID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                        strSiteAccess = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                        strSiteAccess = strSiteAccess.Trim().TrimEnd(',');
                    }
                    if (strSiteAccess.Trim() == "-10000")
                    {
                        strSiteAccess = "ALL";
                        #region "GetExcludedSites"
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'E' AND STATUS <> 'Y' AND LOGINID = '" + strLoginID + "' AND CTUSERSITE.CLIENTID = '" + pstrClientID + "'";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'E' AND SITE.STATUS <> 'Y' AND LOGINID = '" + strLoginID + "' AND T.CLIENTID = '" + pstrClientID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                        strExcludedSiteIds = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                        strExcludedSiteIds = strExcludedSiteIds.Trim().TrimEnd(',');
                        if (strExcludedSiteIds.Trim() != string.Empty)
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SITEIDENTIFIER || ', ')).EXTRACT('//text()').GetClobVal() SITEIDENTIFIER FROM SITE WHERE CLIENTID=" + pstrClientID + " AND SITEID NOT IN (" + strExcludedSiteIds + ")";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strSelectQuery = "SELECT SUBSTRING((SELECT ', ' + CAST(RTRIM(T.[SITEIDENTIFIER]) AS nvarchar)  FROM SITE T WHERE CLIENTID=" + pstrClientID + " AND SITEID NOT IN (" + strExcludedSiteIds + ") FOR XML PATH('')),2,200000) AS SingleCol";
                            strAssignedSites = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                            strAssignedSites = strAssignedSites.Trim().TrimEnd(',');
                        }
                        #endregion "GetExcludedSites"
                    }

                    if (strAssignedSites.Trim() != string.Empty)
                    {
                        strSiteAccess = strAssignedSites.Trim();
                        strAssignedSites = string.Empty;
                    }

                    strSiteAccess = strSiteAccess.TrimEnd(',');
                    #region "Get User Trial ID"
                    strSelectQuery = "";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTTRIALUSERS.TRIALID || ',')).EXTRACT('//text()').GetClobVal() TRIALID FROM CTTRIALUSERS LEFT OUTER JOIN CTTRIALS ON CTTRIALS.TRIALID = CTTRIALUSERS.TRIALID WHERE CTTRIALUSERS.LOGINID = '" + strLoginID + "' AND CTTRIALUSERS.STATUS=1 AND CLIENTID = '" + pstrClientID + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[TRIALID] AS nvarchar)  FROM CTTRIALUSERS T LEFT OUTER JOIN CTTRIALS ON CTTRIALS.TRIALID = T.TRIALID WHERE T.LOGINID = '" + strLoginID + "' AND T.STATUS=1 AND CTTRIALS.CLIENTID = '" + pstrClientID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                    strTrialAccessIds = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    strTrialAccessIds = strTrialAccessIds.Trim().TrimEnd(',');
                    #endregion "Get User Trial List"

                    #region "Get User Trial Name"
                    strSelectQuery = "";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTTRIALS.TRIALNAME || ',')).EXTRACT('//text()').GetClobVal() TRIALID FROM CTTRIALUSERS LEFT OUTER JOIN CTTRIALS ON CTTRIALS.TRIALID = CTTRIALUSERS.TRIALID WHERE CTTRIALUSERS.LOGINID = '" + strLoginID + "' AND CTTRIALUSERS.STATUS=1 AND CLIENTID = '" + pstrClientID + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[TRIALNAME] AS nvarchar)  FROM CTTRIALS T LEFT OUTER JOIN CTTRIALUSERS ON CTTRIALUSERS.TRIALID = T.TRIALID WHERE CTTRIALUSERS.LOGINID = '" + strLoginID + "' AND CTTRIALUSERS.STATUS=1 AND T.CLIENTID = '" + pstrClientID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                    strTrialAccessNames = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    strTrialAccessNames = strTrialAccessNames.Trim().TrimEnd(',');
                    #endregion "Get User Trial List"

                    dtblLoginSiteAccess.Rows[lintUserLoop]["SITEACCESS"] = strSiteAccess;
                    dtblLoginSiteAccess.Rows[lintUserLoop]["TRIALID"] = strTrialAccessIds;
                    dtblLoginSiteAccess.Rows[lintUserLoop]["TRIALNAME"] = strTrialAccessNames;
                    dtblLoginSiteAccess.Rows[lintUserLoop]["CRFOBJECTID"] = strAssignedSubjectIds;
                    dtblLoginSiteAccess.Rows[lintUserLoop]["SUBJECTNAME"] = strAssignedSubjects;
                }
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrClientID, ExUserList);
            }
            finally
            {
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetUserSiteIds
        Description : This method used to Retrieve a selected user's assigned Site Ids
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginId
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public string GetUserSiteIds(string pstrTrialName, string pstrLoginId)
        {
            string lstrSiteIds = string.Empty;
            string strSiteAccess = string.Empty;
            string strExcludedSiteIds = string.Empty;
            string strSelectQuery = string.Empty;
            string strAssignedGroupIds = string.Empty;
            string strAssignedSubjectIds = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginId + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + pstrLoginId + "' FOR XML PATH('')),2,200000) AS SingleCol";
                strSiteAccess = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                strSiteAccess = strSiteAccess.Trim().TrimEnd(',');
                lstrSiteIds = strSiteAccess;
                if (strSiteAccess.Trim() == "-10000")
                {
                    strSiteAccess = "ALL";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'E' AND STATUS <> 'Y' AND LOGINID = '" + pstrLoginId + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'E' AND SITE.STATUS <> 'Y' AND LOGINID = '" + pstrLoginId + "' FOR XML PATH('')),2,200000) AS SingleCol";
                    strExcludedSiteIds = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    strExcludedSiteIds = strExcludedSiteIds.Trim().TrimEnd(',');
                    if (strExcludedSiteIds.Trim() != string.Empty)
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SITEID || ', ')).EXTRACT('//text()').GetClobVal() SITEIDENTIFIER FROM SITE WHERE SITEID NOT IN (" + strExcludedSiteIds + ")";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strSelectQuery = "SELECT SUBSTRING((SELECT ', ' + CAST(RTRIM(T.[SITEID]) AS nvarchar)  FROM SITE T WHERE SITEID NOT IN (" + strExcludedSiteIds + ") FOR XML PATH('')),2,200000) AS SingleCol";
                        lstrSiteIds = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                        lstrSiteIds = lstrSiteIds.Trim().TrimEnd(',');
                    }
                    if (strFrom.ToUpper() == "LMSSERVICE" && strExcludedSiteIds.Trim() == string.Empty)
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SITEID || ', ')).EXTRACT('//text()').GetClobVal() SITEIDENTIFIER FROM SITE ";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strSelectQuery = "SELECT SUBSTRING((SELECT ', ' + CAST(RTRIM(T.[SITEID]) AS nvarchar)  FROM SITE T FOR XML PATH('')),2,200000) AS SingleCol";
                        lstrSiteIds = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                        lstrSiteIds = lstrSiteIds.Trim().TrimEnd(',');
                    }

                }
                if (lstrSiteIds == string.Empty)
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SITEGROUPID || ',')).EXTRACT('//text()').GetClobVal() SITEGROUPID FROM CTUSERSITEGROUP WHERE LOGINID = '" + pstrLoginId + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEGROUPID] AS nvarchar)  FROM CTUSERSITEGROUP T WHERE LOGINID = '" + pstrLoginId + "' FOR XML PATH('')),2,200000) AS SingleCol";
                    strAssignedGroupIds = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    strAssignedGroupIds = strAssignedGroupIds.Trim().TrimEnd(',');
                    if (strAssignedGroupIds != string.Empty)
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM GROUPSITES WHERE GROUPID IN (" + strAssignedGroupIds + ") ";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM GROUPSITES T WHERE GROUPID IN (" + strAssignedGroupIds + ") FOR XML PATH('')),2,200000) AS SingleCol";
                        lstrSiteIds = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                        lstrSiteIds = lstrSiteIds.Trim().TrimEnd(',');
                    }
                }
                #region "Assigned Subjects"
                if (lstrSiteIds == string.Empty)
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CRFOBJECTID || ',')).EXTRACT('//text()').GetClobVal() CRFOBJECTID FROM CTUSERSUBJECTS WHERE LOGINID = '" + pstrLoginId + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[CRFOBJECTID] AS nvarchar)  FROM CTUSERSUBJECTS T WHERE LOGINID = '" + pstrLoginId + "' FOR XML PATH('')),2,200000) AS SingleCol";

                    strAssignedSubjectIds = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    lstrSiteIds = strAssignedSubjectIds.Trim().TrimEnd(',');
                    if (strFrom.ToUpper() == "LMSSERVICE")
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CRFDATA.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSUBJECTS INNER JOIN CRFDATA ON CTUSERSUBJECTS.CRFOBJECTID = CRFDATA.CRFOBJECTID WHERE LOGINID = '" + pstrLoginId + "'";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(C.[SITEID] AS nvarchar)  FROM CTUSERSUBJECTS T INNER JOIN CRFDATA C ON T.[CRFOBJECTID] = [C].[CRFOBJECTID]  WHERE LOGINID = '" + pstrLoginId + "' FOR XML PATH('')),2,200000) AS SingleCol";

                        lstrSiteIds = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                        lstrSiteIds = lstrSiteIds.Trim().TrimEnd(',');
                    }
                }
                #endregion "Assigned Subjects"

            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrTrialName, ExUserList);
            }
            finally
            {
            }
            return lstrSiteIds.Trim();
        }

        #region GetSiteIDsforSiteIdentifier

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSiteIDsforSiteIdentifier
        Description : This Method is used to verfiy sites
        Author : Mohammed Kabir Rebai S
        Arguments : pobjDBHelper, dtrUpdateUser,pstrClientID,pstrarrSites,pstrSelectedSiteIdentifierList,pstrTrialName,pstrLoginId,ref intSitesCount
        Returns : string[]
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string[] GetSiteIDsforSiteIdentifier(DBHelper pobjDBHelper, IDbTransaction dtrUpdateUser, string pstrClientID, string[] pstrarrSites, string pstrSelectedSiteIdentifierList, string pstrTrialName, string pstrLoginId, ref int intSitesCount)
        {
            string lstrQuery = string.Empty;
            DataTable dtblSites = null;
            Acceliant.CoreLibrary.Site objSite = null;
            string[] strSiteIDs = new string[pstrarrSites.Length];
            DataRow[] drowSiteID = null;
            try
            {
                objSite = new Site();
                dtblSites = objSite.GetAllSites(pstrTrialName, pstrLoginId, pstrClientID, pstrSelectedSiteIdentifierList, pobjDBHelper, dtrUpdateUser);
                intSitesCount = dtblSites.Rows.Count;
                for (int intIndex = 0; intIndex < pstrarrSites.Length; intIndex++)
                {
                    drowSiteID = dtblSites.Select("SITEIDENTIFIER = '" + pstrarrSites[intIndex] + "'");
                    if (drowSiteID.Length > 0)
                    {
                        strSiteIDs[intIndex] = drowSiteID[0]["SITEID"].ToString();
                    }
                }

            }
            catch (Exception ExGetSiteIDsforSiteIdentifier)
            {
                throw ExGetSiteIDsforSiteIdentifier;
            }
            finally
            {
                if (objSite != null)
                    objSite = null;
            }
            return strSiteIDs;
        }

        #endregion

        #region VerifyEmailId

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : VerifyEMailID
        Description : This Method is used to verify email id
        Author : Mohammed Kabir Rebai S
        Arguments : objDBHelper
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool VerifyEMailID(DBHelper pobjDBHelper, string pstrEmail, string pstrLoginId, string pstrClientId)
        {
            string lstrQuery = string.Empty;
            int intCount = 0;
            bool lblnMailStatus = true;
            try
            {
                if (pstrEmail.Trim() != string.Empty)
                {
                    lstrQuery = "SELECT COUNT(*) MAILCOUNT FROM CTUSER WHERE UPPER(EMAILID) = UPPER('" + pstrEmail.Trim() + "') and LOGINID <> '" + pstrLoginId.Trim() + "' and CLIENTID = '" + pstrClientId.Trim() + "'";
                    intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrQuery.ToString()));
                    if (intCount > 0)
                    {
                        lblnMailStatus = false;
                    }
                }
            }
            catch (Exception ExVerifyEMailID)
            {
                throw ExVerifyEMailID;
            }
            finally
            {
            }
            return lblnMailStatus;
        }

        #endregion

        #region LMSUpdateUser
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LMSUpdateUser
        Description : This Method is used to update user in LMS
        Author : MOhammed Kabir Rebai S
        Arguments : pstrTrialName, pstrLoginID, pstrFirstName, pstrLastName, pstrEMail, pblnUserStatus, pstrRoleID, pstrSiteIDs
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string LMSUpdateUser(string pstrTrialName, string pstrLoginID, string pstrFirstName, string pstrLastName, string pstrEMail, bool pblnUserStatus, string pstrRoleID, string pstrLMSUrl, bool blnPassStatus)
        {
            gyaansolLMS.GyaanEduTRIANZServices objLMS = null;
            string lstrReturn = string.Empty;
            string lstrSiteIDS = string.Empty;
            try
            {
                User objULMSser = new User("LMSSERVICE");
                lstrSiteIDS = objULMSser.GetUserSiteIds(pstrTrialName, pstrLoginID);
                objLMS = new gyaansolLMS.GyaanEduTRIANZServices();
                objLMS.Url = Convert.ToString(pstrLMSUrl);
                lstrReturn = objLMS.UpdateUser(pstrTrialName, pstrLoginID, pstrFirstName, pstrLastName, pstrEMail, pblnUserStatus, pstrRoleID, lstrSiteIDS, blnPassStatus);
            }
            catch (Exception ExLMS)
            {
                string strLMSError = ExLMS.ToString();
            }
            finally
            {
                if (objLMS != null)
                    objLMS = null;
            }
            return lstrReturn;
        }

        #endregion

        #region LogNonCRFMessage
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LogNonCRFMessage
        Description : This Method is used to update user in LMS
        Author : Mohammed Kabir Rebai S
        Arguments : pstrTrialName, pstrLoginID, pstrFirstName, pstrLastName, pstrEMail, pblnUserStatus, pstrRoleID, pstrSiteIDs
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void LogNonCRFMessage(string pstrComponentName, string pstrMessageType, string pstrEventType, string pstrIdentityID, string[] pstrarrContent, string strLogMessage, string pstrClientID, string pstrLoginID, string pstrLanguage)
        {
            EventNotifier objEventNotifier = null;
            Common objCommon = null;
            string strUTCDateTime = string.Empty;
            GlobalizationManager objGlobalizations = null;
            string lstrTrialName = "CTADMIN";
            try
            {
                objGlobalizations = new GlobalizationManager();
                strUTCDateTime = TimeZoneUtility.GetUTC();
                objEventNotifier = new EventNotifier();
                objCommon = new Common();
                string strResourceDesc = string.Empty;
                if (strLogMessage == string.Empty)
                {
                    strLogMessage = objGlobalizations.GetResourceLabel(pstrLanguage, "RES_AUDIT_USERDETAILS", ref strResourceDesc);
                    strLogMessage = objCommon.ReplaceLocalizedText(lstrTrialName, Convert.ToString(strLogMessage), pstrarrContent);
                }
                pstrComponentName = "CTMS_" + pstrClientID;
                pstrIdentityID = Common.CheckDeviceType();
                objEventNotifier.LogNonCRFMessage(lstrTrialName, pstrComponentName, pstrMessageType, pstrLoginID, strUTCDateTime, pstrEventType, pstrIdentityID, strLogMessage, QueueName.AuditLogQueue);
            }
            catch (Exception ExLogNonCRFMessage)
            {
                throw ExLogNonCRFMessage;
            }
            finally
            {
                if (objEventNotifier != null)
                    objEventNotifier = null;
                if (objCommon != null)
                    objCommon = null;
                if (objGlobalizations != null)
                    objGlobalizations = null;
            }

        }

        #endregion



        #region SaveUserInfo

        public bool SaveUserInfo(string pstrTrialName, string pstrClientID, string pstrVwAllSites, string pstrLanguage, string pstrUserLoginId, string pstrFirstName,
            string pstrLastName, string pstrTitle, string pstrImage, string pstrEMail, string pstrWorkPhone, string pstrOtherPhone, string pstrFax,
            string pstrNewuserLoginId, string pstrPassword, string pstrRole, string pstrAssignSiteType, string pstrSelectedSites, string pstrSelectedSiteIds,
            string pstrExcludeSites, string pstrTimeZone, string pstrLMS, string pstrUserType, string pstrUserstatus,
            string pstrSelectedTrialIDs, string pstrSelectedTrials,
            ref string pstrMsgStatus)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            int intCount = 0;
            IDbConnection dconCreateUser = null;
            IDbTransaction dtrCreateUser = null;
            GlobalizationManager objGlobalization = null;
            CoreLibrary.Login objLogin = null;
            Common objCommon = new Common();
            string strResourceDesc = string.Empty;
            bool lblnReturnStatus = false;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            bool blnUserStatus = true;
            bool blnPassStatus = false;
            int intExeucteResult = 0;
            string strSiteIDs = string.Empty;
            string[] strarrSites = null;
            string[] strarrSiteIDs = null;           
            string[] strarrExcludeSites = null;
            string[] strarrExcludeSiteIDs = null;
            string[] strarrContent = null;
            string strLogMessage = string.Empty;
            string strTrialList = string.Empty;
            string strTrialNames = string.Empty;
            string strError = string.Empty;
            string strUserID = string.Empty;
            string strInvalidSites = string.Empty;
            string lstrTrialIDs = string.Empty;
            string[] lstrarrTrialIDs = null;
            string lstrTrialIDsValue = string.Empty;
            string UserSubTimeStamp = string.Empty;
            string strVwAllSites = string.Empty;
            string strUserType = string.Empty;
            string lstrTrialName = string.Empty;
            string lstrTrialNameValue = string.Empty;
            string[] lstrarrTrialName = null;
            try
            {
                objDBHelper = new DBHelper();

                #region "Verify LoginId"
                strQuery.Clear();
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(LOGINID) USERCOUNT FROM CTUSER WHERE UPPER(LOGINID) = UPPER('" + pstrNewuserLoginId + "')  AND ClientID='" + pstrClientID + "'");
                intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (intCount <= 0)
                {
                    strQuery.Clear();
                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(LOGINID) USERCOUNT FROM EPRO_CTUSER WHERE UPPER(LOGINID) = UPPER('" + pstrNewuserLoginId + "') AND ClientID='" + pstrClientID + "'");
                    intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                }
                objGlobalization = new GlobalizationManager();
                if (intCount > 0)
                {
                    pstrMsgStatus = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_LOGINCANNOTBEDUPLICATE", ref strResourceDesc);
                    return false;
                }
                #endregion "Verify LoginId"

                #region "Verify EMailId"

                if (pstrEMail.Trim() != string.Empty)
                {
                    lblnReturnStatus = VerifyEMailID(objDBHelper, pstrEMail, pstrNewuserLoginId, pstrClientID);
                    if (!lblnReturnStatus)
                    {
                        pstrMsgStatus = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_CHOOSEDIFFEMAILID", ref strResourceDesc);
                        return false;
                    }
                }

                #endregion "Verify EMailId"

                #region "Verify Sites"
                strQuery.Length = 0;
                if (pstrAssignSiteType == "ALL" && pstrSelectedSites != pstrVwAllSites)
                {
                    strInvalidSites = VerifySites(objDBHelper, pstrSelectedSites, pstrUserLoginId, pstrClientID);
                    if (strInvalidSites.Length > 0)
                    {
                        pstrMsgStatus = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_ONEORMORESITESNOTVALID", ref strResourceDesc) + "(" + strInvalidSites + ")";
                        return false;
                    }
                }
                strQuery.Length = 0;
                if (pstrAssignSiteType == "SITE" || pstrAssignSiteType == "")
                {
                    strInvalidSites = VerifySites(objDBHelper, pstrSelectedSites, pstrUserLoginId, pstrClientID);
                    if (strInvalidSites.Length > 0)
                    {
                        pstrMsgStatus = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_ONEORMORESITESNOTVALID", ref strResourceDesc) + "(" + strInvalidSites + ")";
                        return false;
                    }
                }
                strQuery.Length = 0;
                strInvalidSites = string.Empty;
                if (pstrExcludeSites.Length > 0)
                {
                    strInvalidSites = VerifySites(objDBHelper, pstrExcludeSites.Trim(), pstrUserLoginId, pstrClientID);
                    if (strInvalidSites.Length > 0)
                    {
                        pstrMsgStatus = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_ONEORMORESITESNOTVALID", ref strResourceDesc) + "(" + strInvalidSites + ")";
                        return false;
                    }
                    if (intSitesCount <= intSelectedSitesCount)
                    {
                        pstrMsgStatus = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_ALLSITESCANNOTBEEXCLUDED", ref strResourceDesc);
                        return false;
                    }
                }
                #endregion "Verify Sites"

                dconCreateUser = objDBHelper.GetConnObject();
                dtrCreateUser = dconCreateUser.BeginTransaction();

                objLogin = new CoreLibrary.Login();

                #region "Insert User Info"
                strQuery.Clear();
                strQuery.Length = 0;
                strQuery.Append("INSERT INTO CTUSER(LOGINID,CLIENTID,USERTIMESTAMP,FIRSTNAME,LASTNAME,PASSWORD,PASSWORDCHANGEDATE,WORKPHONENO,HOMEPHONENO,");
                strQuery.Append(" FAXNO, EMAILID,TITLE,ISACTIVE,ISFIRSTLOGIN,LASTUPDATEDLOGINID,PICTURE,TIMEZONE,LMSPASSSTATUS,ROLEID,USERTYPE) Values( '");
                strQuery.Append(pstrNewuserLoginId);
                strQuery.Append("','");
                strQuery.Append(pstrClientID);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append("',to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),'");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append("',convert(datetime,'" + strUTCDateTime + "'),'");
                strQuery.Append(pstrFirstName);
                strQuery.Append("','");
                strQuery.Append(pstrLastName);
                strQuery.Append("','");
                strQuery.Append(objLogin.GetEncryptedPassword(pstrTrialName, pstrPassword));
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append("',to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),'");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append("',convert(datetime,'" + strUTCDateTime + "'),'");
                strQuery.Append(pstrWorkPhone);
                strQuery.Append("','");
                strQuery.Append(pstrOtherPhone);
                strQuery.Append("','");
                strQuery.Append(pstrFax);
                strQuery.Append("','");
                strQuery.Append(pstrEMail);
                strQuery.Append("','");
                strQuery.Append(pstrTitle);
                strQuery.Append("',");
                strQuery.Append(pstrUserstatus);
                if (pstrUserstatus == "1")
                {
                    blnUserStatus = true;
                }
                else
                {
                    blnUserStatus = false;
                }

                strQuery.Append(",1,'");
                strQuery.Append(pstrUserLoginId);
                strQuery.Append("','");
                strQuery.Append(pstrImage);
                strQuery.Append("','");
                strQuery.Append(pstrTimeZone);
                strQuery.Append("','");
                if (pstrLMS == "1")
                {
                    strQuery.Append("1");
                    blnPassStatus = true;
                }
                else
                {
                    strQuery.Append("0");
                    blnPassStatus = false;
                }
                strQuery.Append("','");
                strQuery.Append(pstrRole);

                if (pstrUserType == "1")
                    strQuery.Append("','D");
                else
                    strQuery.Append("','A");
                strQuery.Append("')");
                intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrCreateUser);
                #endregion "Insert User Info"

                #region "Insert into User Page Layout"
                strQuery.Length = 0;
                strQuery.Append("DELETE FROM USERPAGELAYOUT WHERE LOGINID='" + pstrNewuserLoginId.Trim() + "' AND CLIENTID=" + pstrClientID + "");
                intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrCreateUser);
                strQuery.Length = 0;
                strQuery.Append("insert into userpagelayout(loginid,RESOURCEID,RESOURCENAME,CLIENTID) select '" + pstrNewuserLoginId.Trim() + "',RESOURCEID,RESOURCENAME," + pstrClientID + " ");
                strQuery.Append(" from defaultpagelayout   where SHOW=1");
                intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrCreateUser);
                #endregion "Insert into User Page Layout"

                #region "Insert UserSite"
                strQuery.Length = 0;
                if (pstrAssignSiteType.ToUpper() == "ALL")
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO CTUSERSITE(LOGINID, SITEID, ASSIGNTYPE,CLIENTID) VALUES('");
                    strQuery.Append(pstrNewuserLoginId);
                    strQuery.Append("','-10000','I'," + pstrClientID + ")");
                    intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrCreateUser);
                }
                else if (pstrAssignSiteType.ToUpper() == "SITE" || pstrAssignSiteType.Trim() == "")
                {
                    strQuery.Length = 0;
                    strarrSites = pstrSelectedSites.Trim().Split(',');
                    string lstrSelectedSiteIdentifierList = pstrSelectedSites.Trim().TrimEnd(',');
                    strarrSiteIDs = GetSiteIDsforSiteIdentifier(objDBHelper, dtrCreateUser, pstrClientID, strarrSites, lstrSelectedSiteIdentifierList, pstrTrialName, pstrUserLoginId, ref intSitesCount);
                    for (var i = 0; i < strarrSiteIDs.Length; i++)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO CTUSERSITE(LOGINID, SITEID, ASSIGNTYPE,CLIENTID) VALUES('");
                        strQuery.Append(pstrNewuserLoginId);
                        strQuery.Append("','" + strarrSiteIDs[i].ToString() + "','I'," + pstrClientID + ")");
                        intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrCreateUser);
                    }
                }
                if (pstrExcludeSites.Trim() != string.Empty && pstrAssignSiteType.ToUpper() == "ALL")
                {
                    strarrExcludeSites = pstrExcludeSites.Trim().Split(',');
                    string lstrSelectedSiteIdentifierList = pstrSelectedSites.Trim().TrimEnd(',');
                    strarrExcludeSiteIDs = GetSiteIDsforSiteIdentifier(objDBHelper, dtrCreateUser, pstrClientID, strarrExcludeSites, lstrSelectedSiteIdentifierList, pstrTrialName, pstrUserLoginId, ref intSitesCount);
                    for (var i = 0; i < strarrExcludeSites.Length; i++)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO CTUSERSITE(LOGINID, SITEID, ASSIGNTYPE,CLIENTID) VALUES('");
                        strQuery.Append(pstrNewuserLoginId);
                        strQuery.Append("','" + strarrExcludeSiteIDs[i].ToString() + "','E'," + pstrClientID + ")");
                        intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrCreateUser);
                    }
                }
                #endregion "Insert UserSite"

                #region "Insert Into CTTRIALUSERS"

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    UserSubTimeStamp = " to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    UserSubTimeStamp = " convert(datetime,'" + strUTCDateTime + "')";
                strTrialList = pstrSelectedTrialIDs;
                lstrTrialIDs = strTrialList.TrimEnd(',');
                if (lstrTrialIDs == "")
                    lstrTrialIDsValue = "";
                else
                {
                    lstrTrialIDsValue = "1";
                    lstrarrTrialIDs = lstrTrialIDs.Split(',');
                }
                if (lstrTrialIDsValue == "1")
                {
                    for (int j = 0; j < lstrarrTrialIDs.Length; j++)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO CTTRIALUSERS(TRIALID,LOGINID,STATUS,LASTUPDATEDLOGINID,TRIALUSERTIMESTAMP)VALUES(" + lstrarrTrialIDs[j] + " ,'" + pstrNewuserLoginId + "'," + pstrUserstatus + ",'" + pstrUserLoginId + "'," + UserSubTimeStamp + ")");
                        intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrCreateUser);
                    }
                }
                strTrialNames = pstrSelectedTrials;
                lstrTrialName = strTrialNames.TrimEnd(',');
                if (lstrTrialName == "")
                    lstrTrialNameValue = "";
                else
                {
                    lstrTrialNameValue = "1";
                    lstrarrTrialName = lstrTrialName.Split(',');
                }
                if (lstrTrialNameValue == "1")
                {
                    for (int j = 0; j < lstrarrTrialName.Length; j++)
                    {
                        DBHelper objDBHelperTrial = new DBHelper(lstrarrTrialName[j]);
                        IDbConnection ldconUpdateUserInTrials = null;
                        IDbTransaction ldtrUpdateUserInTrials = null;
                        ldconUpdateUserInTrials = objDBHelperTrial.GetConnObject();
                        ldtrUpdateUserInTrials = ldconUpdateUserInTrials.BeginTransaction();
                        if (pstrUserType == "1")
                            strUserType = "D";
                        else
                            strUserType = "A";
                        strQuery.Length = 0;
                        strQuery.Append(" INSERT INTO CTUSER (LOGINID,LASTNAME, FIRSTNAME,TIMEZONE,ROLEID,ISACTIVE,");
                        strQuery.Append(" USERTYPE) VALUES ('" + pstrNewuserLoginId + "',");
                        strQuery.Append(" '" + pstrLastName + "','" + pstrFirstName + "',");
                        strQuery.Append(" '" + pstrTimeZone + "'," + pstrRole + "," + pstrUserstatus + ",");
                        strQuery.Append(" '" + strUserType + "')");
                        intExeucteResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrUpdateUserInTrials);

                        #region "Insert UserSite"
                        strQuery.Length = 0;
                        if (pstrAssignSiteType.ToUpper() == "ALL")
                        {
                            strQuery.Length = 0;                         
                            strQuery.Append("INSERT INTO CTUSERSITE(LOGINID, SITEID, ASSIGNTYPE) VALUES('");
                            strQuery.Append(pstrNewuserLoginId);
                            strQuery.Append("','-10000','I')");
                            intExeucteResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrUpdateUserInTrials);
                        }
                        else if (pstrAssignSiteType.ToUpper() == "SITE" || pstrAssignSiteType.Trim() == "")
                        {
                            strQuery.Length = 0;
                            strarrSites = pstrSelectedSites.Trim().Split(',');
                            string lstrSelectedSiteIdentifierList = pstrSelectedSites.Trim().TrimEnd(',');
                            strarrSiteIDs = GetSiteIDsforSiteIdentifier(objDBHelperTrial, ldtrUpdateUserInTrials, "0", strarrSites, lstrSelectedSiteIdentifierList, pstrTrialName, pstrUserLoginId, ref intSitesCount);
                            
                                for (var i = 0; i < strarrSiteIDs.Length; i++)
                                {
                                    if (strarrSiteIDs[i] != null)
                                    {
                                        strQuery.Length = 0;
                                        strQuery.Append("INSERT INTO CTUSERSITE(LOGINID, SITEID, ASSIGNTYPE) VALUES('");
                                        strQuery.Append(pstrNewuserLoginId);
                                        strQuery.Append("','" + strarrSiteIDs[i].ToString() + "','I')");
                                        intExeucteResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrUpdateUserInTrials);
                                    }
                            }
                        }
                        if (pstrExcludeSites.Trim() != string.Empty && pstrAssignSiteType.ToUpper() == "ALL")
                        {
                            strarrExcludeSites = pstrExcludeSites.Trim().Split(',');
                            string lstrSelectedSiteIdentifierList = pstrSelectedSites.Trim().TrimEnd(',');
                            strarrExcludeSiteIDs = GetSiteIDsforSiteIdentifier(objDBHelperTrial, ldtrUpdateUserInTrials, "0", strarrExcludeSites, lstrSelectedSiteIdentifierList, pstrTrialName, pstrUserLoginId, ref intSitesCount);
                           
                                for (var i = 0; i < strarrExcludeSites.Length; i++)
                                {
                                    if (strarrExcludeSiteIDs[i] != null)
                                    {
                                        strQuery.Length = 0;
                                        strQuery.Append("INSERT INTO CTUSERSITE(LOGINID, SITEID, ASSIGNTYPE) VALUES('");
                                        strQuery.Append(pstrNewuserLoginId);
                                        strQuery.Append("','" + strarrExcludeSiteIDs[i].ToString() + "','E')");
                                        intExeucteResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrUpdateUserInTrials);
                                    }
                            }
                        }
                        #endregion "Insert UserSite"

                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO CHECKLISTMASTER (LOGINID,CHECKLISTID,CHECKLISTNAME,DATECREATED,ISDELETED) ");
                        strQuery.Append("VALUES('" + pstrNewuserLoginId + "',1,'INBOX',");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("convert(datetime,'" + strUTCDateTime + "')");
                        strQuery.Append(",0) ");
                        intExeucteResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrUpdateUserInTrials);

                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO CHECKLISTMASTER (LOGINID,CHECKLISTID,CHECKLISTNAME,DATECREATED,ISDELETED) ");
                        strQuery.Append("VALUES('" + pstrNewuserLoginId + "',2,'Outbox',");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("convert(datetime,'" + strUTCDateTime + "')");
                        strQuery.Append(",0) ");
                        intExeucteResult = objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrUpdateUserInTrials);

                        ldtrUpdateUserInTrials.Commit();
                        ldconUpdateUserInTrials.Close();
                    }
                }

                #endregion "Insert Into CTTRIALUSERS"

                dtrCreateUser.Commit();
                dtrCreateUser.Dispose();

                try
                {
                    #region "LMS Webservice"
                    XmlDocument xmlConfigFile = new XmlDocument();
                    string strLMSActive = string.Empty;
                    string strLMSWEBSERVICEURL = string.Empty;
                    objCommon.GetDataFromConfig(pstrClientID, ref xmlConfigFile);
                    if (xmlConfigFile.SelectSingleNode("configuration/globalization/Language") != null)
                    {
                        strLMSActive = Convert.ToString(xmlConfigFile.SelectSingleNode("configuration/lms/active").InnerText).ToUpper();
                        strLMSWEBSERVICEURL = xmlConfigFile.SelectSingleNode("configuration/lms/webservice").InnerText;
                    }
                    if (Convert.ToString(strLMSActive) == "YES")
                    {
                        LMSUpdateUser(pstrClientID, pstrNewuserLoginId.Trim(), pstrFirstName.Trim(), pstrLastName.Trim(), pstrEMail.Trim(), blnUserStatus, pstrRole, strLMSWEBSERVICEURL, blnPassStatus);
                    }
                    #endregion "LMS Webservice"

                    strarrContent = new string[12];
                    #region "Non CRF Log"
                    strarrContent[0] = pstrNewuserLoginId.Trim();
                    strarrContent[1] = pstrFirstName.Trim();
                    strarrContent[2] = pstrLastName.Trim();
                    strarrContent[3] = pstrTitle.Trim();
                    strarrContent[4] = pstrWorkPhone.Trim();
                    strarrContent[5] = pstrOtherPhone.Trim();
                    strarrContent[6] = pstrFax.Trim();
                    strarrContent[7] = pstrEMail.Trim();
                    strarrContent[8] = Convert.ToString(pstrTimeZone);
                    // strarrContent[9] = fuPicture.FileName;
                    strarrContent[9] = pstrImage;
                    strarrContent[10] = pstrRole;
                    if (pstrAssignSiteType.ToUpper() == "ALL")
                        strarrContent[11] = "ALL";
                    else
                        strarrContent[11] = pstrSelectedSiteIds;
                    LogNonCRFMessage("Administration", "S", "Add", "N/A", strarrContent, "", pstrClientID, pstrUserLoginId, pstrLanguage);                   
             
                    #endregion "Non CRF Log"
                }
                catch (Exception ExLMSandNonCRFLog)
                {
                    pstrMsgStatus = ExLMSandNonCRFLog.Message;
                    AccLogHandler.LogException(pstrClientID, ExLMSandNonCRFLog);
                }
                return true;
            }
            catch (Exception ExSaveUserInfo)
            {
                objCommon = new Common();
                if (dtrCreateUser != null)
                    dtrCreateUser.Rollback();
                pstrMsgStatus = ExSaveUserInfo.ToString();
                strarrContent = new string[] { pstrNewuserLoginId.Trim(), ExSaveUserInfo.Message };
                strLogMessage = objGlobalization.GetResourceLabel(pstrLanguage, "RES_AUDIT_USERDETAILS", ref strResourceDesc);
                strLogMessage = objCommon.ReplaceLocalizedText(pstrTrialName, strLogMessage, strarrContent);
                LogNonCRFMessage("Administration", "F", "Add", "N/A", strarrContent, strLogMessage, pstrClientID, pstrUserLoginId, pstrLanguage);
                AccLogHandler.LogException(pstrTrialName, ExSaveUserInfo);
                return false;
            }
            finally
            {
                if (objGlobalization != null)
                    objGlobalization = null;
                if (dtrCreateUser != null)
                    dtrCreateUser.Dispose();
                if (objDBHelper != null)
                {
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
            }
        }


        #endregion

        #region UpdateUserInfo

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateUserInfo
        Description : This Method is used to update user Info
        Author : Mohammed Kabir Rebai S
        Arguments : string pstrTrialName, string pstrLanguage, string pstrUserLoginId, string pstrFirstName, string pstrLastName, string pstrTitle, string pstrImage, string pstrEMail, string pstrWorkPhone, string pstrOtherPhone
           , string pstrFax, string pstrNewuserLoginId, string pstrPassword,string pstrConfirmPassword, string pstrRole, string pstrAssignSiteType, string pstrSelectedSites, string pstrSelectedSiteIds, string pstrExcludeSites, string pstrTimeZone, string pstrLMS, string pstrUserType,
            string pstrSelectSubject, string pstrselectSubjectIds, string pstrUserstatus, ref string pstrMsgStatus
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public bool UpdateUserInfo(string pstrTrialName, string pstrClientID, string pstrVwAllSites, string pstrLanguage, string pstrUserLoginId, string pstrFirstName, string pstrLastName,
            string pstrTitle, string pstrImage, string pstrEMail, string pstrWorkPhone, string pstrOtherPhone, string pstrFax, string pstrNewuserLoginId, string pstrPassword, string pstrConfirmPassword,
            string pstrRole, string pstrAssignSiteType, string pstrSelectedSites, string pstrSelectedSiteIds, string pstrExcludeSites, string pstrTimeZone, string pstrLMS, string pstrUserType,
            string pstrUserstatus, string pstrSelectedTrials, string pstrExistingTrials, string pstrSelectedTrialIDs, string pstrExistingTrialIDs, ref string pstrMsgStatus)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconUpdateUser = null;
            IDbTransaction dtrUpdateUser = null;
            int i = 0;
            int intExeucteResult = 0;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strRoleTimeStamp = string.Empty;
            string[] strarrSites = null;
            string[] strarrExcludeSites = null;
            string[] strarrExcludeSiteIDs = null;
            string strResourceDesc = string.Empty;
            string strLMSUpdateUserResult = string.Empty;
            string strSiteIDs = string.Empty;
            string[] strarrSiteIDs = null;
            bool lblnReturnStatus = true;
            string strInvalidSites = string.Empty;
            string strSelectedSiteIdentifiers = string.Empty;
            GlobalizationManager objGlobalization = null;
            CoreLibrary.Login objLogin = null;
            Common objCommon = null;
            string strLogMessage = string.Empty;
            string[] strarrContent = null;
            string[] strarrDelContent = null;
            string strDeleteLogMessage = string.Empty;
            string strLocalizedMsg = string.Empty;
            string lstrExcludedlist = string.Empty;
            bool blnUserStatus = true;
            bool blnPassStatus = false;          
            string strTrialList = string.Empty;
            string strTrialNames = string.Empty;
            string strError = string.Empty;
            string strUserID = string.Empty;
            string[] strErrorMsg = null;
            string DeallocatedTrials = string.Empty;
            bool chkDeallocationTrials = true;
            string DeallocatedTrialName = string.Empty;
            string[] lstrarrTrialName = null;
            int lintCount = 0;
            string[] lstrarrTrialIDs = null;
            string lstrUserSubTimeStamp = string.Empty;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrSiteIDs = string.Empty;
            string[] lstrarrSiteIDs = null;
            string lstrExcludedSiteIDs = string.Empty;
            string[] lstrarrExcludedSiteIDs = null;
            try
            {
                objDBHelper = new DBHelper();
                dconUpdateUser = objDBHelper.GetConnObject();
                dtrUpdateUser = dconUpdateUser.BeginTransaction();
                objGlobalization = new GlobalizationManager();

                #region "Verify EMailId"

                if (pstrEMail.Trim() != string.Empty)
                {
                    lblnReturnStatus = VerifyEMailID(objDBHelper, pstrEMail, pstrNewuserLoginId, pstrClientID);
                    if (!lblnReturnStatus)
                    {
                        pstrMsgStatus = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_CHOOSEDIFFEMAILID", ref strResourceDesc);
                        return false;
                    }
                }

                #endregion "Verify EMailId"


                #region "Verify Sites"
                strQuery.Length = 0;
                if (pstrAssignSiteType == "ALL" && pstrSelectedSites != pstrVwAllSites)
                {
                    strInvalidSites = VerifySites(objDBHelper, pstrSelectedSites, pstrUserLoginId, pstrClientID);
                    if (strInvalidSites.Length > 0)
                    {
                        pstrMsgStatus = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_ONEORMORESITESNOTVALID", ref strResourceDesc) + "(" + strInvalidSites + ")";
                        return false;
                    }
                }
                strQuery.Length = 0;
                if (pstrAssignSiteType == "SITE" || pstrAssignSiteType == "")
                {
                    strInvalidSites = VerifySites(objDBHelper, pstrSelectedSites, pstrUserLoginId, pstrClientID);
                    if (strInvalidSites.Length > 0)
                    {
                        pstrMsgStatus = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_ONEORMORESITESNOTVALID", ref strResourceDesc) + "(" + strInvalidSites + ")";
                        return false;
                    }
                }
                strQuery.Length = 0;
                strInvalidSites = string.Empty;
                if (pstrExcludeSites.Length > 0)
                {
                    strInvalidSites = VerifySites(objDBHelper, pstrExcludeSites.Trim(), pstrUserLoginId, pstrClientID);
                    if (strInvalidSites.Length > 0)
                    {
                        pstrMsgStatus = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_ONEORMORESITESNOTVALID", ref strResourceDesc) + "(" + strInvalidSites + ")";
                        return false;
                    }
                    if (intSitesCount <= intSelectedSitesCount)
                    {
                        pstrMsgStatus = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_ALLSITESCANNOTBEEXCLUDED", ref strResourceDesc);
                        return false;
                    }
                }
                #endregion "Verify Sites"

                objLogin = new CoreLibrary.Login();
                #region "Update User Info"
                strQuery.Clear();
                strQuery.Length = 0;
                strQuery.Append("UPDATE CTUSER SET ");
                strQuery.Append("FIRSTNAME = '" + pstrFirstName + "',");
                strQuery.Append("LASTNAME = '" + pstrLastName + "',");
                if (pstrPassword != string.Empty && pstrPassword == pstrConfirmPassword)
                {
                    strQuery.Append("PASSWORD = '" + objLogin.GetEncryptedPassword(pstrTrialName, pstrPassword) + "',");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("PASSWORDCHANGEDATE = to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("PASSWORDCHANGEDATE=convert(datetime,'" + strUTCDateTime + "'),");
                    strQuery.Append("ISFIRSTLOGIN = '1',");
                }
                strQuery.Append("WORKPHONENO = '" + pstrWorkPhone + "',");
                strQuery.Append("HOMEPHONENO = '" + pstrOtherPhone + "',");
                strQuery.Append("FAXNO = '" + pstrFax + "',");
                strQuery.Append("EMAILID = '" + pstrEMail + "',");
                strQuery.Append("TITLE = '" + pstrTitle + "',");
                strQuery.Append("ISACTIVE = '" + pstrUserstatus + "',");
                if (pstrUserstatus == "1")
                {
                    strQuery.Append("LOCKED = '0',");
                    blnUserStatus = true;
                }
                else
                {
                    blnUserStatus = false;
                }
                strQuery.Append("LASTUPDATEDLOGINID = '" + pstrUserLoginId + "',");
                if (pstrImage != string.Empty)
                    strQuery.Append("PICTURE = '" + pstrImage + "',");
                strQuery.Append("TIMEZONE = '" + pstrTimeZone + "',");                
                if (pstrLMS == "1")
                {
                    strQuery.Append("LMSPASSSTATUS = '1',");
                    blnPassStatus = true;
                }
                else
                {
                    strQuery.Append("LMSPASSSTATUS = '0',");
                    blnPassStatus = false;
                }
                strQuery.Append("ROLEID = '" + pstrRole + "' ");
                strQuery.Append("WHERE LOGINID = '" + pstrNewuserLoginId + "' AND CLIENTID = '" + pstrClientID + "'");
                intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdateUser);
                #endregion "Update User Info"

                #region "Delete Existing and Insert UserSite"
                strQuery.Length = 0;
                intExeucteResult = objDBHelper.ExecuteNonQuery("DELETE FROM CTUSERSITE WHERE LOGINID = '" + pstrNewuserLoginId + "' AND ClientID='" + pstrClientID + "'", dtrUpdateUser);
                strQuery.Length = 0;
                if (pstrAssignSiteType.ToUpper() == "ALL")
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO CTUSERSITE(LOGINID, SITEID, ASSIGNTYPE,CLIENTID) VALUES('");
                    strQuery.Append(pstrNewuserLoginId);
                    strQuery.Append("','-10000','I'," + pstrClientID + ")");
                    intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdateUser);
                }
                else if (pstrAssignSiteType.ToUpper() == "SITE" || pstrAssignSiteType.Trim() == "")
                {
                    strQuery.Length = 0;
                    string lstrSelectedSiteIdentifierList = pstrSelectedSites.Trim().TrimEnd(',');
                    strarrSites = pstrSelectedSites.Trim().Split(',');
                    strarrSiteIDs = GetSiteIDsforSiteIdentifier(objDBHelper, dtrUpdateUser, pstrClientID, strarrSites, lstrSelectedSiteIdentifierList, pstrTrialName, pstrNewuserLoginId, ref intSitesCount);
                    for (i = 0; i < strarrSiteIDs.Length; i++)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO CTUSERSITE(LOGINID, SITEID, ASSIGNTYPE,CLIENTID) VALUES('");
                        strQuery.Append(pstrNewuserLoginId);
                        strQuery.Append("','" + strarrSiteIDs[i].ToString() + "','I'," + pstrClientID + ")");
                        intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdateUser);
                    }
                }
                if (pstrExcludeSites.Trim() != string.Empty && pstrAssignSiteType.ToUpper() == "ALL")
                {
                    strQuery.Length = 0;
                    strarrExcludeSites = pstrExcludeSites.Trim().Split(',');
                    string lstrSelectedSiteIdentifierList = pstrSelectedSites.Trim().TrimEnd(',');
                    strarrExcludeSiteIDs = GetSiteIDsforSiteIdentifier(objDBHelper, dtrUpdateUser, pstrClientID, strarrExcludeSites, lstrSelectedSiteIdentifierList, pstrTrialName, pstrNewuserLoginId, ref intSitesCount);
                    for (i = 0; i < strarrExcludeSites.Length; i++)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO CTUSERSITE(LOGINID, SITEID, ASSIGNTYPE,CLIENTID) VALUES('");
                        strQuery.Append(pstrNewuserLoginId);
                        strQuery.Append("','" + strarrExcludeSiteIDs[i].ToString() + "','E'," + pstrClientID + ")");
                        intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdateUser);
                    }
                }             
                #endregion "Delete Existing and Insert UserSite"
                dtrUpdateUser.Commit();
                dtrUpdateUser.Dispose();

                #region "Deallocation of Trials"
                if (pstrExistingTrialIDs != string.Empty)
                {
                    DeallocatedTrials = Common.GetComparedValue(pstrExistingTrialIDs, pstrSelectedTrialIDs, "DeAllocation");
                    if (DeallocatedTrials != string.Empty)
                    {
                        DeallocatedTrialName = Common.GetComparedValue(pstrExistingTrials, pstrSelectedTrials, "DeAllocation");
                        chkDeallocationTrials = CheckAndDeallocateTrials(DeallocatedTrialName, DeallocatedTrials, pstrNewuserLoginId, strErrorMsg);
                    }
                }
                #endregion Deallocation of Trials

                #region "Allocation of Trials"
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrUserSubTimeStamp = " to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrUserSubTimeStamp = " convert(datetime,'" + lstrUTCDateTime + "')";
                strTrialList = Common.GetComparedValue(pstrExistingTrialIDs, pstrSelectedTrialIDs, "Allocation").TrimEnd(',');
                if (pstrSelectedTrialIDs != string.Empty)
                {
                    lstrarrTrialIDs = pstrSelectedTrialIDs.Split(',');
                    for (int j = 0; j < lstrarrTrialIDs.Length; j++)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("SELECT COUNT(*) FROM CTTRIALUSERS WHERE LOGINID='" + pstrNewuserLoginId + "' AND TRIALID='" + lstrarrTrialIDs[j] + "'");
                        intExeucteResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));

                        if (intExeucteResult > 0)
                        {
                            strQuery.Length = 0;
                            strQuery.Append("UPDATE CTTRIALUSERS SET STATUS= "+pstrUserstatus+" WHERE LOGINID='" + pstrNewuserLoginId + "' AND TRIALID='" + lstrarrTrialIDs[j] + "' ");
                            intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                        }
                        else
                        {
                            strQuery.Length = 0;
                            strQuery.Append("INSERT INTO CTTRIALUSERS VALUES (" + lstrarrTrialIDs[j] + ",'" + pstrNewuserLoginId + "'," + pstrUserstatus + ", '" + pstrUserLoginId + "'," + lstrUserSubTimeStamp + ")");
                            intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                        }
                    }
                }

                #endregion "Allocation of Trials"
                #region Update User Information within Trials

                if (pstrSelectedTrials != string.Empty)
                {
                    lstrarrTrialName = pstrSelectedTrials.TrimEnd(',').Split(',');
                    if (lstrarrTrialName.Length > 0)
                    {
                        strQuery.Length = 0;
                        strQuery.Append(" SELECT LASTNAME, FIRSTNAME,TIMEZONE,CTUSER.LOGINID,ROLEID,ISACTIVE,ISFIRSTLOGIN,LASTUPDATEDLOGINID,GROUPNAME,PASSWORD,");
                        strQuery.Append(" PASSWORDCHANGEDATE,SEQQTNID,SEQANS,LOCKED,USERTHEME,USERTYPE,ALLOWSCROLL,SEQQTNID2,SEQANS2,CTUSERSITE.SITEID,CTUSERSITE.ASSIGNTYPE ");
                        strQuery.Append(" FROM CTUSER LEFT JOIN CTUSERSITE ON CTUSER.LOGINID=CTUSERSITE.LOGINID AND CTUSERSITE.CLIENTID = CTUSER.CLIENTID WHERE CTUSER.LOGINID ='" + pstrNewuserLoginId + "' AND CTUSER.CLIENTID ='" + pstrClientID + "'");
                        DataTable dtblTrialUsers = new DataTable();
                        dtblTrialUsers = objDBHelper.FillDataTable(strQuery.ToString());

                        if (dtblTrialUsers.Rows.Count > 0)
                        {
                            #region Assigned Sites
                            strQuery.Length = 0;
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strQuery.Append("SELECT XMLAGG(XMLELEMENT(e,SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE WHERE LOGINID ='" + pstrNewuserLoginId + "' AND ASSIGNTYPE='I' AND ClientID='" + pstrClientID + "'");
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strQuery.Append("SELECT SUBSTRING((SELECT ',' + CAST([SITEID] AS varchar)  FROM CTUSERSITE WHERE LOGINID ='" + pstrNewuserLoginId + "' AND ASSIGNTYPE='I' AND ClientID='" + pstrClientID + "' FOR XML PATH('')),2,200000) AS SingleCol");
                            lstrSiteIDs = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                            lstrSiteIDs = lstrSiteIDs.TrimEnd(',');
                            if (lstrSiteIDs != string.Empty)
                                lstrarrSiteIDs = lstrSiteIDs.Split(',');
                            #endregion Assigned Sites

                            #region Excluded Sites
                            strQuery.Length = 0;
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strQuery.Append("SELECT XMLAGG(XMLELEMENT(e,SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE WHERE LOGINID ='" + pstrNewuserLoginId + "' AND ASSIGNTYPE='E' AND ClientID='" + pstrClientID + "'");
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strQuery.Append("SELECT SUBSTRING((SELECT ',' + CAST([SITEID] AS varchar)  FROM CTUSERSITE WHERE LOGINID ='" + pstrNewuserLoginId + "' AND ASSIGNTYPE='E' AND ClientID='" + pstrClientID + "' FOR XML PATH('')),2,200000) AS SingleCol");
                            lstrExcludedSiteIDs = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                            lstrExcludedSiteIDs = lstrExcludedSiteIDs.TrimEnd(',');
                            if (lstrExcludedSiteIDs != string.Empty)
                                lstrarrExcludedSiteIDs = lstrExcludedSiteIDs.Split(',');
                            #endregion Excluded Sites

                            for (int j = 0; j < lstrarrTrialName.Length; j++)
                            {
                                DBHelper objDBHelperTrial = new DBHelper(lstrarrTrialName[j]);
                                IDbConnection ldconUpdateUserInTrials = null;
                                IDbTransaction ldtrUpdateUserInTrials = null;
                                ldconUpdateUserInTrials = objDBHelperTrial.GetConnObject();
                                ldtrUpdateUserInTrials = ldconUpdateUserInTrials.BeginTransaction();
                                strQuery.Length = 0;
                                strQuery.Append(" SELECT COUNT(*) FROM CTUSER WHERE LOGINID = '" + Convert.ToString(dtblTrialUsers.Rows[0]["LOGINID"]) + "'");
                                lintCount = Convert.ToInt32(objDBHelperTrial.ExecuteScalar(strQuery.ToString()));
                                if (lintCount > 0)
                                {
                                    strQuery.Length = 0;
                                    strQuery.Append(" UPDATE CTUSER SET LASTNAME='" + Convert.ToString(dtblTrialUsers.Rows[0]["LASTNAME"]) + "',FIRSTNAME = '" + Convert.ToString(dtblTrialUsers.Rows[0]["FIRSTNAME"]) + "',");
                                    strQuery.Append(" TIMEZONE= '" + Convert.ToString(dtblTrialUsers.Rows[0]["TIMEZONE"]) + "',ROLEID= " + Convert.ToString(dtblTrialUsers.Rows[0]["ROLEID"]) + ",");
                                    strQuery.Append(" ISACTIVE= " + pstrUserstatus + ",");
                                    strQuery.Append(" USERTYPE= '" + Convert.ToString(dtblTrialUsers.Rows[0]["USERTYPE"]) + "'");
                                    strQuery.Append(" WHERE CTUSER.LOGINID ='" + Convert.ToString(dtblTrialUsers.Rows[0]["LOGINID"]) + "'");
                                    objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrUpdateUserInTrials);
                                }
                                else
                                {
                                    strQuery.Length = 0;
                                    strQuery.Append(" INSERT INTO CTUSER (LOGINID,LASTNAME, FIRSTNAME,TIMEZONE,ROLEID,ISACTIVE,");
                                    strQuery.Append(" USERTYPE) VALUES ('" + Convert.ToString(dtblTrialUsers.Rows[0]["LOGINID"]) + "',");
                                    strQuery.Append(" '" + Convert.ToString(dtblTrialUsers.Rows[0]["LASTNAME"]) + "','" + Convert.ToString(dtblTrialUsers.Rows[0]["FIRSTNAME"]) + "',");
                                    strQuery.Append(" '" + Convert.ToString(dtblTrialUsers.Rows[0]["TIMEZONE"]) + "'," + Convert.ToString(dtblTrialUsers.Rows[0]["ROLEID"]) + "," + pstrUserstatus + ",");
                                    strQuery.Append(" '" + Convert.ToString(dtblTrialUsers.Rows[0]["USERTYPE"]) + "') ");
                                    objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrUpdateUserInTrials);
                                }
                             
                                #region CTUSERSITE updation within trials
                                strQuery.Length = 0;
                                objDBHelperTrial.ExecuteNonQuery("DELETE FROM CTUSERSITE WHERE LOGINID = '" + Convert.ToString(dtblTrialUsers.Rows[0]["LOGINID"]) + "'", ldtrUpdateUserInTrials);
                                                              
                                strQuery.Length = 0;
                                if (lstrSiteIDs == "-10000")
                                {
                                    strQuery.Length = 0;
                                    strQuery.Append("INSERT INTO CTUSERSITE(LOGINID, SITEID, ASSIGNTYPE) VALUES('");
                                    strQuery.Append(pstrNewuserLoginId);
                                    strQuery.Append("','-10000','I')");
                                    objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrUpdateUserInTrials);
                                }
                                else
                                {
                                    if (lstrarrSiteIDs != null && lstrarrSiteIDs.Length > 0)
                                    {
                                        strQuery.Length = 0;
                                        for (i = 0; i < lstrarrSiteIDs.Length; i++)
                                        {
                                            if (lstrarrSiteIDs[i] != null)
                                            {
                                                strQuery.Length = 0;
                                                strQuery.Append("INSERT INTO CTUSERSITE(LOGINID, SITEID, ASSIGNTYPE) VALUES('");
                                                strQuery.Append(pstrNewuserLoginId);
                                                strQuery.Append("','" + lstrarrSiteIDs[i].ToString() + "','I')");
                                                objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrUpdateUserInTrials);
                                            }
                                        }
                                    }
                                }
                                if (lstrarrExcludedSiteIDs !=null && lstrarrExcludedSiteIDs.Length > 0)
                                {
                                    strQuery.Length = 0;
                                    for (i = 0; i < lstrarrExcludedSiteIDs.Length; i++)
                                    {
                                        if (lstrarrExcludedSiteIDs[i] != null)
                                        {
                                            strQuery.Length = 0;
                                            strQuery.Append("INSERT INTO CTUSERSITE(LOGINID, SITEID, ASSIGNTYPE) VALUES('");
                                            strQuery.Append(pstrNewuserLoginId);
                                            strQuery.Append("','" + lstrarrExcludedSiteIDs[i].ToString() + "','E')");
                                            objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrUpdateUserInTrials);
                                        }
                                    }
                                }

                                #endregion CTUSERSITE updation within trials     
                        
                                #region CHECKLISTMASTER updation within trials

                                strQuery.Length = 0;
                                objDBHelperTrial.ExecuteNonQuery("DELETE FROM CHECKLISTMASTER WHERE LOGINID = '" + Convert.ToString(dtblTrialUsers.Rows[0]["LOGINID"]) + "'", ldtrUpdateUserInTrials);

                                strQuery.Length = 0;
                                strQuery.Append("INSERT INTO CHECKLISTMASTER (LOGINID,CHECKLISTID,CHECKLISTNAME,DATECREATED,ISDELETED) ");
                                strQuery.Append("VALUES('" + Convert.ToString(dtblTrialUsers.Rows[0]["LOGINID"]) + "',1,'INBOX',");
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    strQuery.Append("to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    strQuery.Append("convert(datetime,'" + lstrUTCDateTime + "')");
                                strQuery.Append(",0) ");
                                objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrUpdateUserInTrials);

                                strQuery.Length = 0;
                                strQuery.Append("INSERT INTO CHECKLISTMASTER (LOGINID,CHECKLISTID,CHECKLISTNAME,DATECREATED,ISDELETED) ");
                                strQuery.Append("VALUES('" + Convert.ToString(dtblTrialUsers.Rows[0]["LOGINID"]) + "',2,'Outbox',");
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    strQuery.Append("to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    strQuery.Append("convert(datetime,'" + lstrUTCDateTime + "')");
                                strQuery.Append(",0) ");
                                objDBHelperTrial.ExecuteNonQuery(strQuery.ToString(), ldtrUpdateUserInTrials);

                                #endregion CHECKLISTMASTER updation within trials

                                ldtrUpdateUserInTrials.Commit();
                                ldtrUpdateUserInTrials.Dispose();
                            }
                        }
                    }
                }

                #endregion Update User Information within Trials
                try
                {
                    #region "LMS Webservice"
                    XmlDocument xmlConfigFile = new XmlDocument();
                    string strLMSActive = string.Empty;
                    string strLMSWEBSERVICEURL = string.Empty;
                    objCommon = new Common();
                    objCommon.GetDataFromConfig(pstrClientID, ref xmlConfigFile);
                    if (xmlConfigFile.SelectSingleNode("configuration/globalization/Language") != null)
                    {
                        strLMSActive = Convert.ToString(xmlConfigFile.SelectSingleNode("configuration/lms/active").InnerText).ToUpper();
                        strLMSWEBSERVICEURL = xmlConfigFile.SelectSingleNode("configuration/lms/webservice").InnerText;
                    }
                    if (Convert.ToString(strLMSActive) == "YES")
                    {
                        LMSUpdateUser(pstrClientID, pstrNewuserLoginId.Trim(), pstrFirstName.Trim(), pstrLastName.Trim(), pstrEMail.Trim(), blnUserStatus, pstrRole, strLMSWEBSERVICEURL, blnPassStatus);
                    }
                    #endregion "LMS Webservice"

                    objCommon = new Common();
                    #region "Non CRF Audit Log"
                    strarrDelContent = new string[4];
                    strarrDelContent[0] = pstrNewuserLoginId.Trim();
                    strarrDelContent[1] = pstrFirstName.Trim();
                    strarrDelContent[2] = pstrLastName.Trim();
                    strarrDelContent[3] = pstrTitle.Trim();
                    strLocalizedMsg = objGlobalization.GetResourceLabel(pstrLanguage, "RES_AUDIT_USERDETAILSWITHSTATUS_1", ref strResourceDesc);
                    strDeleteLogMessage = objCommon.ReplaceLocalizedText(pstrTrialName, strLocalizedMsg, strarrDelContent);
                    strarrContent = new string[9];
                    strarrContent[0] = pstrWorkPhone.Trim();
                    strarrContent[1] = pstrOtherPhone.Trim();
                    strarrContent[2] = pstrFax.Trim();
                    strarrContent[3] = pstrEMail.Trim();
                    strarrContent[4] = pstrTimeZone;
                    strarrContent[5] = pstrImage.Trim();
                    strarrContent[6] = pstrUserstatus;
                    strarrContent[7] = pstrRole;
                    if (pstrAssignSiteType.ToUpper() == "ALL")
                        strarrContent[8] = "ALL";
                    else
                        strarrContent[8] = pstrSelectedSiteIds.Trim();

                    strLogMessage = "User =";
                    strLogMessage = strLogMessage + pstrNewuserLoginId.Trim();
                    strLogMessage = strLogMessage + " with First Name = ";
                    strLogMessage = strLogMessage + pstrFirstName.Trim();
                    strLogMessage = strLogMessage + " ,Last Name = ";
                    strLogMessage = strLogMessage + pstrLastName.Trim();
                    strLogMessage = strLogMessage + " ,Title = ";
                    strLogMessage = strLogMessage + pstrTitle.Trim();
                    strDeleteLogMessage = strLogMessage;
                    strLogMessage = strLogMessage + " ,Work Phone No = ";
                    strLogMessage = strLogMessage + pstrWorkPhone.Trim();
                    strLogMessage = strLogMessage + " ,Home Phone No = ";
                    strLogMessage = strLogMessage + pstrOtherPhone.Trim();
                    strLogMessage = strLogMessage + " ,Fax Number = ";
                    strLogMessage = strLogMessage + pstrFax.Trim();
                    strLogMessage = strLogMessage + " ,E-Mail = ";
                    strLogMessage = strLogMessage + pstrEMail.Trim();
                    strLogMessage = strLogMessage + " ,UserTimeZone = ";
                    strLogMessage = strLogMessage + pstrTimeZone;
                    strLogMessage = strLogMessage + " ,User Picture = ";
                    strLogMessage = strLogMessage + pstrImage.Trim();
                    strLogMessage = strLogMessage + " ,Status = ";
                    strLogMessage = strLogMessage + pstrUserstatus;
                    strLogMessage = strLogMessage + " ,RoleID = ";
                    strLogMessage = strLogMessage + pstrRole;
                    strLogMessage = strLogMessage + " with following assigned Sites : ";
                    strLocalizedMsg = objGlobalization.GetResourceLabel(pstrLanguage, "RES_AUDIT_USERDETAILSWITHSTATUS_2", ref strResourceDesc);
                    strLogMessage = strLogMessage + objCommon.ReplaceLocalizedText(pstrTrialName, strLocalizedMsg, strarrContent);
                    LogNonCRFMessage("Administration", "S", "Modify", "N/A", strarrContent, "", pstrClientID, pstrUserLoginId, pstrLanguage);
                    if (pstrUserstatus == "2")
                        LogNonCRFMessage("Administration", "S", "Delete", "N/A", strarrContent, "", pstrClientID, pstrUserLoginId, pstrLanguage);
                    #endregion "Non CRF Audit Log"
                }
                catch (Exception ExLMSandNonCRFLog)
                {
                    AccLogHandler.LogException(pstrClientID, ExLMSandNonCRFLog);
                    pstrMsgStatus = ExLMSandNonCRFLog.ToString();
                }
                return true;

            }
            catch (Exception ExSaveUserInfo)
            {
                objCommon = new Common();
                if (dtrUpdateUser != null)
                    dtrUpdateUser.Rollback();
                strarrContent = new string[] { pstrNewuserLoginId.Trim(), ExSaveUserInfo.Message };
                strLogMessage = objGlobalization.GetResourceLabel(pstrLanguage, "RES_AUDIT_USERDETAILS", ref strResourceDesc);
                strLogMessage = objCommon.ReplaceLocalizedText(pstrClientID, strLogMessage, strarrContent);
                LogNonCRFMessage("Administration", "F", "Add", "N/A", strarrContent, "", pstrClientID, pstrUserLoginId, pstrLanguage);
                AccLogHandler.LogException(pstrTrialName, ExSaveUserInfo);
                pstrMsgStatus = ExSaveUserInfo.ToString();
                return false;
            }           
        }



        #endregion

        #region CreateLog
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : CreateLog
        Description   : Method is used to insert the Exception in Database
        Author        : Mohammed Kabir Rebai
        Arguments     : pstrTrialName,pstrMethodName,pstrException
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void CreateLog(string pstrTrialName, string pstrMethodName, string pstrException)
        {
            DBHelper objDBHelper = null;
            try
            {
                string lstrSqlQuery = string.Empty;
                string strSCDateTime = System.DateTime.Now.ToString("MM-dd-yyyy HH:mm:ss");
                lstrSqlQuery = " INSERT INTO ExceptionLog (MethodName,Description,LoggedTime)values ('" + pstrMethodName + "','" + pstrException + "',convert(datetime,'" + strSCDateTime + "'))";
                objDBHelper = new DBHelper();
                objDBHelper.ExecuteNonQuery(lstrSqlQuery);
            }
            catch (Exception exCreateLog)
            {
                WriteLogMessage(exCreateLog.Message);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
            }
        }

        #endregion

        # region WriteLogMessage
        /*--------------------------------------------------------------------------------------------------------------------------------
            Function Name : WriteLogMessage       
            Description   : To Write Log Message
            Author        : MOHAMMED KABIR REBAI 
            Arguments     : pstrLogMessage     
            Returns       : void
         -------------------------------------------------------------------------------------------------------------------------------- 
         */

        public void WriteLogMessage(string pstrLogMessage)
        {
            string filename = @"D:\" + "AcceliantAPI_" + DateTime.Now.ToString("d MMM yyyy") + ".log";
            StreamWriter logStreamWriter = null;
            try
            {
                if (!File.Exists(filename))
                {
                    using (StreamWriter sw = File.CreateText(filename))
                    {
                        logStreamWriter = File.AppendText(filename);
                        logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), pstrLogMessage);
                        logStreamWriter.Close();
                    }
                }
                else
                {
                    logStreamWriter = File.AppendText(filename);
                    logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), pstrLogMessage);
                    logStreamWriter.Close();
                }

            }
            catch (Exception)
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
            }
        }

        #endregion

        #region ValidateSecretQuestionAndAnswer

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ValidateSecretQuestionAndAnswer
        Description : This Method is used to verify ValidateSecretQuestionAndAnswer
        Author : Mohammed Kabir Rebai S
        Arguments : string pstrUserName, string pstrSecretAnswer1, string pstrSecretAnswer2
        Returns : Int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public int ValidateSecretQuestionAndAnswer(string pstrUserName, string pstrClientID, string pstrSecretAnswer1, string pstrSecretAnswer2)
        {
            int strUserCount = 0;
            DBHelper objDBHelper = null;
            string strQuery = string.Empty;
            try
            {
                objDBHelper = new DBHelper();
                strQuery = " SELECT COUNT(*)  FROM CTUSER WHERE LOGINID ='" + Convert.ToString(pstrUserName).Trim() + "' and CLIENTID = '" + pstrClientID + "' and SEQANS ='" + Convert.ToString(pstrSecretAnswer1).Trim() + "' and SEQANS2 ='" + Convert.ToString(pstrSecretAnswer2).Trim() + "'";
                strUserCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
            }
            catch (Exception exValidateSecretQuestionAndAnswer)
            {
                AccLogHandler.LogException(pstrClientID, exValidateSecretQuestionAndAnswer);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
            }
            return strUserCount;
        }

        #endregion



        #region Reset the User Password
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : UpdateUserPassword
        Description   : Method is used to update the User Password
        Author        : Bhavya D
        Arguments     : pstrClientID, pstrLanguage,strUserName,pstrOldPassword,strNewPassword,strSecQuestion1,strSecQuestion1,strSecAnswer1,strSecAnswer2,pstrLMSStatus
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */

        public bool UpdatePWdSecQuestion(string pstrClientID, string pstrLanguage, string strUserName, string pstrOldPassword, string strNewPassword, string strSecQuestion1, string strSecQuestion2, string strSecAnswer1, string strSecAnswer2, string pstrLMSStatus, ref string pstrSession, ref string pstrMessage, ref string pstrFlag)
        {

            string lstrSqlQuery = string.Empty;
            string lstrEncryptedPassword = string.Empty;
            string strPasswordAcc = string.Empty;
            string lstrLogMessage = string.Empty;
            string lstrResourceDesc = string.Empty;
            string lstrTableName = string.Empty;
            string lstrSessionId = string.Empty;
            string strModule = string.Empty;
            bool blnFlag = false;
            EventNotifier objEventNotifier = null;
            Acceliant.CoreLibrary.Login objLogin = null;
            DataTable dtblUserDetails = new DataTable();
            string strSCDateTime = TimeZoneUtility.GetUTC();
            GlobalizationManager objGlobalizations = new GlobalizationManager();

            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper();
                objEventNotifier = new EventNotifier();
                objLogin = new CoreLibrary.Login();
                // Checkong Old Password
                lstrSqlQuery = "SELECT PASSWORD,ISFIRSTLOGIN,LMSPASSSTATUS FROM CTUSER WHERE LOGINID = '" + strUserName + "' AND CLIENTID=" + pstrClientID + "";
                dtblUserDetails = objDBHelper.FillDataTable(lstrSqlQuery);
                if (dtblUserDetails.Rows.Count > 0)
                {
                    strPasswordAcc = dtblUserDetails.Rows[0]["PASSWORD"].ToString();
                    if (dtblUserDetails.Rows[0]["LMSPASSSTATUS"].ToString() == "0")
                        strModule = "LMS";
                    else
                        strModule = "Acceliant";

                    if (pstrLMSStatus != "YES")
                    {
                        strModule = "Acceliant";
                    }
                    lstrTableName = "CTUSER";
                }
                lstrEncryptedPassword = objLogin.GetEncryptedPassword(pstrClientID, pstrOldPassword);
                if (lstrEncryptedPassword == strPasswordAcc)
                {

                    string strEncrPwd = objLogin.GetEncryptedPassword(pstrClientID, strNewPassword);
                    if (dtblUserDetails.Rows[0]["ISFIRSTLOGIN"].ToString() == "0")
                        lstrSqlQuery = "UPDATE " + lstrTableName + " SET PASSWORD = '" + strEncrPwd + "', PASSWORDCHANGEDATE = ";
                    else
                        lstrSqlQuery = "UPDATE " + lstrTableName + " SET SEQQTNID = '" + strSecQuestion1 + "', SEQQTNID2 = '" + strSecQuestion2 + "', SEQANS = '" + strSecAnswer1 + "',SEQANS2 = '" + strSecAnswer2 + "',PASSWORD = '" + strEncrPwd + "', ISFIRSTLOGIN ='0', PASSWORDCHANGEDATE = ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSqlQuery = lstrSqlQuery + " TO_DATE('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS') ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSqlQuery = lstrSqlQuery + " CONVERT(datetime,'" + strSCDateTime + "') ";
                    lstrSqlQuery = lstrSqlQuery + " WHERE LOGINID = '" + strUserName + "' AND CLIENTID=" + pstrClientID + "";

                    int intNoOfRecAff = objDBHelper.ExecuteNonQuery(lstrSqlQuery);
                    if (intNoOfRecAff > 0)
                    {
                        objEventNotifier.LogNonCRFMessage("CTADMIN", Common.CheckDeviceType(), "F", strUserName, strSCDateTime, "MODIFY", "CTMS_" + pstrClientID, objGlobalizations.GetResourceLabel(pstrLanguage, "RES_AUDIT_USERPASSWORDCHANGED", ref lstrResourceDesc), QueueName.AuditLogQueue);
                        if (strModule == "Acceliant")
                        {
                            objLogin.CreateSession(strUserName, "I", pstrClientID, ref lstrSessionId);
                            pstrSession = lstrSessionId;
                            blnFlag = true;
                        }
                        if (strModule == "LMS")
                        {
                            if (pstrLMSStatus == "YES")
                            {
                                pstrMessage = objGlobalizations.GetResourceLabel(pstrLanguage, "RES_LBL_LMSTRAINING", ref lstrResourceDesc);
                                blnFlag = false;
                                pstrFlag = "LMS";
                            }
                        }
                    }
                }
                else
                {
                    blnFlag = false;
                    objEventNotifier.LogNonCRFMessage("CTADMIN",Common.CheckDeviceType(), "F", strUserName, strSCDateTime, "MODIFY", "CTMS_" + pstrClientID, objGlobalizations.GetResourceLabel(pstrLanguage, "RES_AUDIT_WRONGOLDPWDPASSWORDCANNOTBECHANGED", ref lstrResourceDesc), QueueName.AuditLogQueue);
                    pstrMessage = objGlobalizations.GetResourceLabel(pstrLanguage, "RES_MSG_INVALIDCURRENTPWDCASESENSITIVE", ref lstrResourceDesc);
                    pstrFlag = "Error";
                }
            }
            catch (Exception exResetPassword)
            {
                pstrMessage = objGlobalizations.GetResourceLabel(pstrLanguage, "RES_AUDIT_FAILEDTOCHANGEPASSWORD", ref lstrResourceDesc).Replace("%%1%%", exResetPassword.ToString());
                objEventNotifier.LogNonCRFMessage("CTADMIN", Common.CheckDeviceType(), "F", strUserName, strSCDateTime, "MODIFY", "CTMS_" + pstrClientID, objGlobalizations.GetResourceLabel(pstrLanguage, "RES_AUDIT_WRONGOLDPWDPASSWORDCANNOTBECHANGED", ref lstrResourceDesc), QueueName.AuditLogQueue);
                AccLogHandler.LogPageException(pstrClientID, exResetPassword);
                blnFlag = false;
                pstrFlag = "Error";
            }
            finally
            {
                if (objEventNotifier != null)
                {
                    objEventNotifier = null;
                }
                if (objLogin != null)
                {
                    objLogin = null;
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
            return blnFlag;
        }
        #endregion

        public int UpdateUserPassword(string pstrTrialName, string pstrUserName, string pstrNewPassword)
        {
            int lintStatusQuery = 0;
            string lstrSeqQtnId = string.Empty;
            string lstrSqlQuery = string.Empty;
            string lstrEncryptedPassword = string.Empty;
            int lintQueryStatus = 0;
            string lstrLogMessage = string.Empty;
            string lstrResourceDesc = string.Empty;
            EventNotifier objEventNotifier = null;
            string strUTCDateTime = null;
            Acceliant.CoreLibrary.Login objLogin = null;

            DBHelper objDBHelper = null;
            try
            {
                strUTCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(pstrTrialName);
                objEventNotifier = new EventNotifier();
                objLogin = new Acceliant.CoreLibrary.Login();
                lstrEncryptedPassword = objLogin.GetEncryptedPassword(pstrTrialName, pstrNewPassword);
                string strPWDCDateTime = Acceliant.CoreLibrary.TimeZoneUtility.GetUTC();
                lstrSqlQuery = "SELECT COUNT(*) CNT FROM CTUSER WHERE LOGINID ='" + pstrUserName + "'";
                string strCount = objDBHelper.ExecuteScalar(lstrSqlQuery).ToString();
                string strTableName = "";
                if (strCount == "0")
                    strTableName = "EPRO_CTUSER";
                else
                    strTableName = "CTUSER";
                string strConfiguration = Configuration.DefaultConnection;

                lstrSqlQuery = "UPDATE " + strTableName + " SET PASSWORD = '" + lstrEncryptedPassword + "', PASSWORDCHANGEDATE = ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSqlQuery = lstrSqlQuery + " to_date('" + strPWDCDateTime + "','mm-dd-yyyy HH24:MI:SS'), ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSqlQuery = lstrSqlQuery + " convert(datetime,'" + strPWDCDateTime + "'), ";
                lstrSqlQuery = lstrSqlQuery + " ISACTIVE = 1, LOCKED = 0, LASTUPDATEDLOGINID = '" + pstrUserName + "' WHERE LOGINID = '" + pstrUserName + "'";
                lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrSqlQuery);
                if (lintQueryStatus > 0)
                {
                    objEventNotifier.LogNonCRFMessage(pstrTrialName, "Administration", "S", pstrUserName, strUTCDateTime, "RESET", "", "User Password has been changed", QueueName.AuditLogQueue);
                    lintStatusQuery = 1;
                }
                else
                {
                    lintStatusQuery = 0;
                }
            }
            catch (Exception exResetPassword)
            {
                string lstrPasswordErrorMsg = "Failed to Change Password and the error message is %%1%%";
                lstrLogMessage = lstrPasswordErrorMsg.Replace("%%1%%", exResetPassword.ToString());
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "Administration", "F", pstrUserName, strUTCDateTime, "MODIFY", "", lstrLogMessage, QueueName.AuditLogQueue);
                WriteLogMessage(exResetPassword.Message);
                CreateLog(pstrTrialName, "ResetPassword", exResetPassword.StackTrace);
            }
            finally
            {
                if (objEventNotifier != null)
                {
                    objEventNotifier = null;
                }
                if (objLogin != null)
                {
                    objLogin = null;
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (strUTCDateTime != null)
                {
                    strUTCDateTime = null;
                }
            }
            return lintStatusQuery;
        }



        #region "Insert Subjects for Super Proxy Role"
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : AllocateSubjectsForUser
        Description   : Method is used to allocate the subjects for User
        Author        : PRAKASH NATARAJAN
        Arguments     : strTrialName, strLoginID, strSubjectList, ref strErrorMsg
        Returns       : boolean
        ----------------------------------------------------------------------------------------------
        */
        public bool AllocateSubjectsForUser(string pstrTrialName, string pstrLoginID, string pstrSubjectList, string pstrLastUpadtedLoginID, ref string strErrorMsg)
        {
            StringBuilder lstrQuery = new StringBuilder();
            IDbConnection ldconAllocateSubjects = null;
            IDbTransaction ldtrAllocateSubjects = null;
            int lintResult = 0;
            string lstrCrfObjectIDs = string.Empty;
            string[] lstrarrCrfObjectIDs = null;
            string lstrCrfObjectIDsValue = string.Empty;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrUserSubTimeStamp = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                ldconAllocateSubjects = objDBHelper.GetConnObject();
                ldtrAllocateSubjects = ldconAllocateSubjects.BeginTransaction();
                lstrCrfObjectIDs = pstrSubjectList.TrimEnd(',');
                if (lstrCrfObjectIDs == "")
                {
                    lstrCrfObjectIDsValue = "";
                }
                else
                {
                    lstrCrfObjectIDsValue = "1";
                    lstrarrCrfObjectIDs = lstrCrfObjectIDs.Split(',');
                }
                lstrQuery.Length = 0;
                lstrQuery.Append("DELETE FROM CTUSERSUBJECTS WHERE LOGINID= '" + pstrLoginID + "'");
                lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrAllocateSubjects);

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrUserSubTimeStamp = " to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrUserSubTimeStamp = " convert(datetime,'" + lstrUTCDateTime + "')";

                if (lstrCrfObjectIDsValue == "1")
                {
                    for (int j = 0; j < lstrarrCrfObjectIDs.Length; j++)
                    {
                        lstrQuery.Length = 0;
                        lstrQuery.Append("INSERT INTO CTUSERSUBJECTS(LOGINID,CRFOBJECTID,USERSUBTIMESTAMP,LASTUPDATEDLOGINID)VALUES('" + pstrLoginID + "', " + lstrarrCrfObjectIDs[j] + "," + lstrUserSubTimeStamp + ",'" + pstrLastUpadtedLoginID + "' )");
                        lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrAllocateSubjects);
                    }
                }
                ldtrAllocateSubjects.Commit();
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                if (ldtrAllocateSubjects != null)
                {
                    ldtrAllocateSubjects.Rollback();
                }
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
            finally
            {
                ldconAllocateSubjects.Close();
            }

        }
        #endregion "Insert Subjects for Super Proxy Role"

        #region GetGlobalUserList
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGlobalUserList
        Description : To List selected Users for a particular page
        Author : PRAKASH NATARAJAN
        Arguments : pstrAdditionalWhereCondition,pstrSortExpression, pstrClientID,pintStartNum, pintEndNum, intTotalRecords
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetGlobalUserList(string pstrAdditionalWhereCondition, string pstrSortExpression, string pstrClientID, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable ldtblUsers = new DataTable();
            StringBuilder lstrQuery = new StringBuilder();
            try
            {
                lstrQuery.Length = 0;
                DBHelper objDBHelper = new DBHelper();
                lstrQuery.Append("SELECT LASTNAME, FIRSTNAME,LOGINID,ROLEID,ROLENAME,ISACTIVE,TITLE,GROUPNAME, LOGGEDIN, SITELIST,USERTYPE, ");
                lstrQuery.Append("Rank from (Select distinct LASTNAME,FIRSTNAME,TITLE,LOGINID,ROLEID,ROLENAME,ISACTIVE,GROUPNAME, LoggedIn, SITELIST,USERTYPE,");
                lstrQuery.Append(" row_number() over(Order BY " + pstrSortExpression + ") as Rank FROM USERLISTVIEW A ");
                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    lstrQuery.Append(" " + pstrAdditionalWhereCondition);
                    lstrQuery.Append(" AND A.CLIENTID='" + pstrClientID + "'");
                }
                else
                    lstrQuery.Append("WHERE A.CLIENTID='" + pstrClientID + "'");
                lstrQuery.Append(" ) A ");
                lstrQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                lstrQuery.Append(" Order By Rank ASC ");
                ldtblUsers = objDBHelper.FillDataTable(lstrQuery.ToString());
                lstrQuery.Length = 0;
                lstrQuery.Append("Select COUNT(LOGINID) as COUNT FROM USERLISTVIEW ");
                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    lstrQuery.Append(" " + pstrAdditionalWhereCondition);
                    lstrQuery.Append(" AND CLIENTID='" + pstrClientID + "'");
                }
                else
                    lstrQuery.Append(" WHERE CLIENTID='" + pstrClientID + "'");
                intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString()));
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrClientID, ExUserList);
            }
            return ldtblUsers;
        }
        #endregion GetGlobalUserList

        #region Check And Deallocate Trials
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CheckAndDeallocateTrials
        Description : To allocate and deallocate the trials for user
        Author : PRAKASH NATARAJAN
        Arguments : pstrTrialName, DeallocatedTrials, strLoginID, strErrorMsg
        Returns : boolean
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool CheckAndDeallocateTrials(string pstrTrialName, string pstrDeallocatedTrials, string pstrLoginID, string[] pstrarrErrorMsg)
        {
            StringBuilder lstrQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection ldconDeAllocateUsers = null;
            IDbTransaction ldtrDeAllocateUsers = null;
            DBHelper objDBHelperTrial = null;
            IDbConnection ldconDeAllocateUsersTrial = null;
            IDbTransaction ldtrDeAllocateUsersTrial = null;
            int lintResult = 0;
            bool lblnResult = true;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            string lstrUserSubTimeStamp = string.Empty;
            string[] lstrarrTrialName = pstrTrialName.Split(',');
            string[] lstrTrialID = pstrDeallocatedTrials.Split(',');

            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrUserSubTimeStamp = " to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrUserSubTimeStamp = " convert(datetime,'" + lstrUTCDateTime + "')";

                for (int i = 0; i < lstrarrTrialName.Length; i++)
                {
                    objDBHelperTrial = new DBHelper(lstrarrTrialName[i]);
                    ldconDeAllocateUsersTrial = objDBHelperTrial.GetConnObject();
                    ldtrDeAllocateUsersTrial = ldconDeAllocateUsersTrial.BeginTransaction();

                    #region "Changing Status DeAllocate User Within Trials"
                    lstrQuery.Length = 0;
                    lstrQuery.Append("UPDATE CTUSER SET ISACTIVE=0 WHERE LOGINID= '" + pstrLoginID + "'");
                    lintResult = objDBHelperTrial.ExecuteNonQuery(lstrQuery.ToString(), ldtrDeAllocateUsersTrial);
                    lblnResult = true;
                    #endregion "Changing Status DeAllocate User Within Trials"                                       

                    if (lblnResult)
                    {
                        objDBHelper = new DBHelper();
                        ldconDeAllocateUsers = objDBHelper.GetConnObject();
                        ldtrDeAllocateUsers = ldconDeAllocateUsers.BeginTransaction();
                        #region "DeAllocate User from CTADMIN"
                        lstrQuery.Length = 0;
                        lstrQuery.Append("UPDATE CTTRIALUSERS SET STATUS = 0,LASTUPDATEDLOGINID = '" + pstrLoginID + "', TRIALUSERTIMESTAMP=" + lstrUserSubTimeStamp + " WHERE LOGINID = '" + pstrLoginID + "' AND TrialID='" + lstrTrialID[i] + "'");
                        lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), ldtrDeAllocateUsers);
                        #endregion "DeAllocate User"
                    }
                    ldtrDeAllocateUsersTrial.Commit();
                    ldtrDeAllocateUsers.Commit();
                }
            }
            catch (Exception ExDeleteSite)
            {
                lblnResult = false;
                if (ldtrDeAllocateUsers != null)
                    ldtrDeAllocateUsers.Rollback();
                AccLogHandler.LogException(strTrialName, ExDeleteSite);
            }
            finally
            {
                if (objDBHelper != null)
                    ldtrDeAllocateUsers = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return lblnResult;
        }
        #endregion

        #region GetUserAssociatedTrials
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetUserAssociatedTrials
        Description : This method used to Retrieve a trials based on selected user
        Author : PRAKASH NATARAJAN
        Arguments : pstrLoginId
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetUserAssociatedTrials(string pstrLoginId)
        {
            string lstrSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper();
                lstrSelectQuery = "SELECT TRIALNAME FROM CTTRIALUSERS INNER JOIN CTTRIALS ON CTTRIALUSERS.TRIALID=CTTRIALS.TRIALID WHERE LOGINID = '" + pstrLoginId + "'";
                return objDBHelper.FillDataTable(lstrSelectQuery);
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException("CTMSADMIN", ExUserList);
            }
            return new DataTable();
        }
        #endregion GetUserAssociatedTrials

        #region GetGlobalUserInfo
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGlobalUserInfo
        Description : This method used to Retrieve a selected user information
        Author : PRAKASH NATARAJAN
        Arguments : pstrLoginId
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetGlobalUserInfo(string pstrLoginId, string pstrClientID)
        {
            StringBuilder lstrSelectQuery = new StringBuilder();
            try
            {
                lstrSelectQuery.Length = 0;
                DBHelper objDBHelper = new DBHelper();
                lstrSelectQuery.Append("SELECT FIRSTNAME,LASTNAME,PASSWORD,PASSWORDCHANGEDATE,WORKPHONENO,HOMEPHONENO,FAXNO,");
                lstrSelectQuery.Append("EMAILID,TITLE,ISACTIVE,ISFIRSTLOGIN,A.LASTUPDATEDLOGINID,PICTURE,");
                lstrSelectQuery.Append("TIMEZONE,LMSPASSSTATUS,A.ROLEID, USERTHEME, USERTYPE,ALLOWSCROLL,");
                lstrSelectQuery.Append("ROLENAME FROM CTUSER A,CTROLE B WHERE A.ROLEID=B.ROLEID AND A.CLIENTID= B.CLIENTID AND A.LOGINID = '" + pstrLoginId + "' AND A.CLIENTID = '" + pstrClientID + "'");
                return objDBHelper.FillDataTable(lstrSelectQuery.ToString());
            }
            catch (Exception ExUserList)
            {
                AccLogHandler.LogException(pstrLoginId, ExUserList);
            }
            return new DataTable();
        }
        #endregion GetGlobalUserInfo

        #region  VerifySites
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : VerifySites
       Description : This Method is used to verfiy sites
       Author : PRAKASH NATARAJAN
       Arguments : pobjDBHelper, pstrSelectedSites
       Returns : bool
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private string VerifySites(DBHelper pobjDBHelper, string pstrSelectedSites, string pstrLoginId, string pstrClientID)
        {
            string lstrQuery = string.Empty;
            DataTable ldtblSites = null;
            Acceliant.CoreLibrary.Site objSite = null;
            string lstrInvalidSites = string.Empty;
            string[] lstrarrSites = null;
            try
            {
                objSite = new Site();
                ldtblSites = objSite.GetGlobalSites(pstrLoginId, pstrClientID);
                intSitesCount = ldtblSites.Rows.Count;
                lstrarrSites = pstrSelectedSites.Split(',');
                intSelectedSitesCount = lstrarrSites.Length;
                for (int intIndex = 0; intIndex < lstrarrSites.Length; intIndex++)
                {
                    if (ldtblSites.Select("SITEIDENTIFIER = '" + lstrarrSites[intIndex] + "'").Length == 0)
                        lstrInvalidSites = lstrInvalidSites + lstrarrSites[intIndex] + ",";
                }
                lstrInvalidSites = lstrInvalidSites.TrimEnd(',');
            }
            catch (Exception ExVerifySites)
            {
                throw ExVerifySites;
            }
            finally
            {
                if (objSite != null)
                    objSite = null;
            }
            return lstrInvalidSites;
        }
        #endregion  VerifySites
    }
}
