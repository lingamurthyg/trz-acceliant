using Acceliant.DataHandler;
using Acceliant.LogHandler;
using System;
using System.Collections.Generic;
/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant DSM
File Name : DSM.cs
Type : Middle Layer Object Common methods
Description : 
Author : PY
Copyright : Trianz
Current Version : 1.0
Created on : 01-Nov-2017
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
  
-------------------------------------------------------------------------------------------------------------------------------
 */
using System.Data;
using System.Text;

namespace Acceliant.CoreLibrary
{
    public class DBDSM
    {
        StringBuilder strQuery = new StringBuilder();
        /*
       -----------------------------------------------------------------------------
       Function Name : GetDSMMasterList
       Description   : Gets the detials from 
       Author        : PY
       Arguments     : Trial Name, Start Num, End Num, total no of records 
       Returns       : DataSet
       -----------------------------------------------------------------------------
       */

        /// <summary>
        /// GetDSMMasterList
        /// </summary>
        public DataSet GetDSMMasterList(string pstrTrialName, int pintStartNum, int pintEndNum, ref int pintTotalRecords)
        {
            DataSet dsDrugMaster = new DataSet();
            DataTable dtDrugMaster1 = new DataTable();
            DataTable dtDrugMaster2 = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                if (Configuration.DefaultConnection.ToUpper().Equals(Common.SQLSERVERDB))
                {
                    strQuery.Length = 0;
                    strQuery.Append(" SELECT DSMMASTERID,PROJECT,RECEIPTDATE,DRUGNAME,MANUFACTURER,TOTALNOOFCONTAINERS,CAPSULES,DEPOTNAME,DEPOTLOCATION,MANUFACBATCHNO,DATETYPE,EXPIRYDATE,RETESTDATE,DISPATCHED,RANK,TOTALROWCOUNT FROM ");
                    strQuery.Append(" (SELECT DSMMASTERID,PROJECT,RECEIPTDATE,DRUGNAME,MANUFACTURER,TOTALNOOFCONTAINERS,CAPSULES,DEPOTNAME,DEPOTLOCATION,MANUFACBATCHNO,DATETYPE,EXPIRYDATE,RETESTDATE   ");
                    strQuery.Append(" ,(SELECT COUNT(DSMDRUGCONTAINERID) FROM DSMDRUGCONTAINER DC WHERE  DC.DSMMASTERID=   DSMMASTER.DSMMASTERID  ");
                    strQuery.Append(" AND DC.DSMDRUGDISPATCHID in (select DSMDRUGDISPATCHID from DSMDRUGDISPATCH where DISPATCHCONFIRM=1)) AS DISPATCHED, ");
                    strQuery.Append(" ROW_NUMBER() OVER(ORDER BY DSMMASTERID DESC ) AS RANK, ");
                    strQuery.Append(" COUNT(DSMMASTERID) OVER (ORDER BY DSMMASTERID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING ) as TOTALROWCOUNT ");
                    strQuery.Append(" FROM DSMMASTER ");

                    strQuery.Append(")A");
                    strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                    strQuery.Append(" Order By Rank ASC ");

                    strQuery.Append(" SELECT (SELECT ISNULL(SUM(TOTALNOOFCONTAINERS),0) FROM DSMMASTER) AS RECEIVED,(SELECT ISNULL(SUM(NOOFCONTAINERS),0) FROM DSMDRUGDISPATCH WHERE DISPATCHCONFIRM=1) AS DISPATCHED ");
                    dsDrugMaster = objDBHelper.FillDataSet(strQuery.ToString());
                }
                else if (Configuration.DefaultConnection.ToUpper().Equals(Common.ORACLEDB))
                {
                    strQuery.Length = 0;
                    strQuery.Append(" SELECT DSMMASTERID,PROJECT,RECEIPTDATE,DRUGNAME,MANUFACTURER,TOTALNOOFCONTAINERS,CAPSULES,DEPOTNAME,DEPOTLOCATION,MANUFACBATCHNO,DATETYPE,EXPIRYDATE,RETESTDATE,DISPATCHED,RANK,TOTALROWCOUNT FROM ");
                    strQuery.Append(" (SELECT DSMMASTERID,PROJECT,RECEIPTDATE,DRUGNAME,MANUFACTURER,TOTALNOOFCONTAINERS,CAPSULES,DEPOTNAME,DEPOTLOCATION,MANUFACBATCHNO,DATETYPE,EXPIRYDATE,RETESTDATE   ");
                    strQuery.Append(" ,(SELECT COUNT(DSMDRUGCONTAINERID) FROM DSMDRUGCONTAINER DC WHERE  DC.DSMMASTERID=   DSMMASTER.DSMMASTERID  ");
                    strQuery.Append(" AND DC.DSMDRUGDISPATCHID in (select DSMDRUGDISPATCHID from DSMDRUGDISPATCH where DISPATCHCONFIRM=1)) AS DISPATCHED, ");
                    strQuery.Append(" ROW_NUMBER() OVER(ORDER BY DSMMASTERID DESC ) AS RANK, ");
                    strQuery.Append(" COUNT(DSMMASTERID) OVER (ORDER BY DSMMASTERID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING ) as TOTALROWCOUNT ");
                    strQuery.Append(" FROM DSMMASTER ");
                    strQuery.Append(")A");
                    strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                    strQuery.Append(" Order By Rank ASC ");

                    dtDrugMaster1 = objDBHelper.FillDataTable(strQuery.ToString());
                    dsDrugMaster.Tables.Add(dtDrugMaster1);
                    strQuery.Length = 0;
                    strQuery.Append("SELECT (SELECT NVL(SUM(TOTALNOOFCONTAINERS),0) FROM DSMMASTER) AS RECEIVED,(SELECT NVL(SUM(NOOFCONTAINERS),0) FROM DSMDRUGDISPATCH WHERE DISPATCHCONFIRM=1) AS DISPATCHED FROM dual ");
                    dtDrugMaster2 = objDBHelper.FillDataTable(strQuery.ToString());
                    dsDrugMaster.Tables.Add(dtDrugMaster2);
                }                
                if (dsDrugMaster.Tables[0] != null && dsDrugMaster.Tables[0].Rows.Count > 0)
                {
                    pintTotalRecords = Convert.ToInt32(dsDrugMaster.Tables[0].Rows[0]["TOTALROWCOUNT"]);
                    dsDrugMaster.Tables[0].Columns.Remove("TOTALROWCOUNT");
                }
            }
            catch (System.Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return dsDrugMaster;
        }

        public bool SaveDrugMaster(string pstrTrialName, string pstrProjno, string pstrDrug, string pstrStrength, string pstrManufaturer, string pstrSponsor, string pstrProvided,
             string pstrDepotName, string pstrDepotLocation, string pstrDepotEmail, string pstrVerifNo, string pstrDispatchReady, string pstrTotalCon, string pstrUnitsInCon, string pstrRecpDate, string pstrloginid, DataTable pStrarrContainersId, string pstrManufctBtchNo, string pstrManufctDate, string pstrDatetype, string pstrDateTypeDate)
        {
            bool blnResult = true;
            strQuery.Length = 0;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection ldconInsertDrugMaster = null;
            IDbTransaction ldtrInsertDrugMaster = null;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string UserSubTimeStamp = string.Empty;
            int iDrugMasterID = 0;
            string strContainerNums = string.Empty;
            try
            {
                ldconInsertDrugMaster = objDBHelper.GetConnObject();
                ldtrInsertDrugMaster = ldconInsertDrugMaster.BeginTransaction();
                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    UserSubTimeStamp = " to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ";
                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    UserSubTimeStamp = " convert(datetime,'" + strUTCDateTime + "')";
                if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                {
                    strQuery.Length = 0;
                strQuery.Append("INSERT INTO DSMMASTER(PROJECT,DRUGNAME,STRENGTH,MANUFACTURER,SPONSOR,PROVIDEDIN,TOTALNOOFCONTAINERS,UNITSINCONTAINERS,RECEIPTDATE,");
                    strQuery.Append(" DEPOTNAME,DEPOTLOCATION,DEPOTEMAIL,CONFIRMATIONREQUIRED,DISPATCHREADY,MODIFIEDDATE,MODIFIEDBY,MANUFACBATCHNO,MANUFACTURINGDATE,DATETYPE,EXPIRYDATE,RETESTDATE)  ");
                strQuery.Append(" OUTPUT INSERTED.DSMMASTERID ");
                strQuery.Append(" VALUES('" + pstrProjno + "' , '" + pstrDrug + "','" + pstrStrength + "','" + pstrManufaturer + "','" + pstrSponsor + "','" + pstrProvided + "',");
                    strQuery.Append("'" + pstrTotalCon + "' , '" + pstrUnitsInCon + "'," + "convert(datetime,'" + pstrRecpDate + "')" + ",'" + pstrDepotName + "','" + pstrDepotLocation + "','" + pstrDepotEmail + "',");
                    strQuery.Append("'" + pstrVerifNo + "' , '" + pstrDispatchReady + "'," + UserSubTimeStamp + ",'" + pstrloginid + "',");
                    strQuery.Append("'" + pstrManufctBtchNo + "',");
                    strQuery.Append(" convert(datetime,'" + pstrManufctDate + "'),");
                    strQuery.Append("'" + pstrDatetype + "',");
                    if (pstrDatetype == "0")
                    {
                        strQuery.Append("convert(datetime,'" + pstrDateTypeDate + "'),'" + null + "')");
                    }
                    if (pstrDatetype == "1")
                    {
                        strQuery.Append("'" + null + "',convert(datetime,'" + pstrDateTypeDate + "'))");
                    }
                    iDrugMasterID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster));
                }
                else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO DSMMASTER(PROJECT,DRUGNAME,STRENGTH,MANUFACTURER,SPONSOR,PROVIDEDIN,TOTALNOOFCONTAINERS,UNITSINCONTAINERS,RECEIPTDATE,");
                    strQuery.Append(" DEPOTNAME,DEPOTLOCATION,DEPOTEMAIL,CONFIRMATIONREQUIRED,DISPATCHREADY,MODIFIEDDATE,MODIFIEDBY,MANUFACBATCHNO,MANUFACTURINGDATE,DATETYPE,EXPIRYDATE,RETESTDATE)  ");
                    strQuery.Append(" VALUES('" + pstrProjno + "' , '" + pstrDrug + "','" + pstrStrength + "','" + pstrManufaturer + "','" + pstrSponsor + "','" + pstrProvided + "',");
                    strQuery.Append("'" + pstrTotalCon + "' , '" + pstrUnitsInCon + "'," + "to_date('" + pstrRecpDate + "','yyyy-mm-dd HH24:MI:SS') " + ",'" + pstrDepotName + "','" + pstrDepotLocation + "','" + pstrDepotEmail + "',");
                    strQuery.Append("'" + pstrVerifNo + "' , '" + pstrDispatchReady + "'," + UserSubTimeStamp + ",'" + pstrloginid + "',");
                    strQuery.Append("'" + pstrManufctBtchNo + "',");
                    strQuery.Append("to_date('" + pstrManufctDate + "','yyyy-mm-dd HH24:MI:SS'), ");
                    strQuery.Append("'" + pstrDatetype + "',");
                    if (pstrDatetype == "0")
                    {

                        strQuery.Append("to_date('" + pstrDateTypeDate + "','yyyy-mm-dd HH24:MI:SS'),'" + null + "')");
                    }
                    if (pstrDatetype == "1")
                    {
            
                        strQuery.Append("'" + null + "',to_date('" + pstrDateTypeDate + "','yyyy-mm-dd HH24:MI:SS'))");
                    }
                    iDrugMasterID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster));
                    iDrugMasterID = Convert.ToInt32(objDBHelper.ExecuteScalar("SELECT DSMMASTERID FROM DSMMASTER ORDER BY DSMMASTERID DESC", ldtrInsertDrugMaster));
                }
                if (iDrugMasterID > 0)
                {
                    foreach (DataRow dr in pStrarrContainersId.Rows)
                    {
                        if (!string.IsNullOrWhiteSpace(dr[0].ToString()))
                        {
                            strContainerNums = strContainerNums + dr[0].ToString() + ",";
                            if (string.IsNullOrWhiteSpace(dr[1].ToString()))
                            {
                                if (pstrDatetype == "0")
                                {
                                    strQuery.Length = 0;
                                    strQuery.Append(" INSERT INTO DSMDRUGCONTAINER(CONTAINERIDNO,DSMMASTERID,STATUS,EXPIRYDATE,MODIFIEDBY,MODIFIEDDATE) ");
                                    strQuery.Append(" VALUES( ");
                                    strQuery.Append(" '" + dr[0] + "',");
                                    strQuery.Append(" '" + iDrugMasterID + "',");
                                    strQuery.Append(" 'CREATED',");
                                    if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                                        strQuery.Append(" to_date('" + pstrDateTypeDate + "','yyyy-mm-dd HH24:MI:SS') ,");
                                    else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                                        strQuery.Append(" convert(datetime,'" + pstrDateTypeDate + "'),");
                                    strQuery.Append(" '" + pstrloginid + "',");
                                    strQuery.Append(" " + UserSubTimeStamp + "");
                                    strQuery.Append(" ) ");
                                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);
                                }
                                if (pstrDatetype == "1")
                                {
                                    strQuery.Length = 0;
                                    strQuery.Append(" INSERT INTO DSMDRUGCONTAINER(CONTAINERIDNO,DSMMASTERID,STATUS,RETESTDATE,MODIFIEDBY,MODIFIEDDATE) ");
                                    strQuery.Append(" VALUES( ");
                                    strQuery.Append(" '" + dr[0] + "',");
                                    strQuery.Append(" '" + iDrugMasterID + "',");
                                    strQuery.Append(" 'CREATED',");
                                    if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                                        strQuery.Append(" to_date('" + pstrDateTypeDate + "','yyyy-mm-dd HH24:MI:SS') ,");
                                    else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                                        strQuery.Append(" convert(datetime,'" + pstrDateTypeDate + "'),");
                                    strQuery.Append(" '" + pstrloginid + "',");
                                    strQuery.Append(" " + UserSubTimeStamp + "");
                                    strQuery.Append(" ) ");
                                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);
                                }
                            }
                            else
                            {
                                strQuery.Length = 0;
                                strQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                                strQuery.Append(" CONTAINERIDNO= '" + dr[0] + "',");
                                strQuery.Append(" MODIFIEDBY='" + pstrloginid + "',");
                                strQuery.Append(" MODIFIEDDATE=" + UserSubTimeStamp + "");
                                strQuery.Append(" WHERE DSMDRUGCONTAINERID=");
                                strQuery.Append(dr[1].ToString());
                                objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);
                            }
                        }
                    }

                    strContainerNums = strContainerNums.TrimEnd(',');
                    if (strContainerNums.Length > 0)
                    {
                /*Audit Trial*/
                strQuery.Length = 0;
                        strQuery.Append("SELECT NEWVALUE FROM DSMAUDITTRIAL  WHERE ACTIONTYPE='DSMMASTER' AND FIELD='CONTAINERS' AND ACTIONID='" + iDrugMasterID + "' ORDER BY DSMAUDITTRIALID DESC");
                        object objOldValue = objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);
                        if (objOldValue == null)
                            objOldValue = string.Empty;
                        strQuery.Length = 0;
                        strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','CONTAINERS','" + objOldValue.ToString() + "','" + strContainerNums + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                        objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);
                        strQuery.Length = 0;
                    }
                }

                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                {
                    /*Audit Trial*/
                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','PROJECT','','" + pstrProjno + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);

                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','DRUGNAME','','" + pstrDrug + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");

                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);

                    strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','STRENGTH','','" + pstrStrength + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);

                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','MANUFACTURER','','" + pstrManufaturer + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);

                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','SPONSOR','','" + pstrSponsor + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);

                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','PROVIDEDIN','','" + pstrProvided + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);

                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','TOTALNOOFCONTAINERS','','" + pstrTotalCon + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);

                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','UNITSINCONTAINERS','','" + pstrUnitsInCon + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);

                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','RECEIPTDATE','','" + pstrRecpDate + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);

                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','DEPOTNAME','','" + pstrDepotName + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);

                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','DEPOTLOCATION','','" + pstrDepotLocation + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);

                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','DEPOTEMAIL','','" + pstrDepotEmail + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);

                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','CONFIRMATIONREQUIRED','','" + pstrVerifNo + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);

                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','DISPATCHREADY','','" + pstrDispatchReady + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);
                    if (pstrDatetype == "0")
                    {
                        strQuery.Length = 0;
                        strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','DATETYPEDATE','','" + pstrDateTypeDate + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                        objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);
                    }
                    if (pstrDatetype == "1")
                    {
                        strQuery.Length = 0;
                        strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','DATETYPEDATE','','" + pstrDateTypeDate + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                        objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);
                    }
                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','DISPATCHREADY','','" + pstrDispatchReady + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);
                }
                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                {
                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','PROJECT','','" + pstrProjno + "'," + UserSubTimeStamp + ",'" + pstrloginid + "'),");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','DRUGNAME','','" + pstrDrug + "'," + UserSubTimeStamp + ",'" + pstrloginid + "'),");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','STRENGTH','','" + pstrStrength + "'," + UserSubTimeStamp + ",'" + pstrloginid + "'),");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','MANUFACTURER','','" + pstrManufaturer + "'," + UserSubTimeStamp + ",'" + pstrloginid + "'),");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','SPONSOR','','" + pstrSponsor + "'," + UserSubTimeStamp + ",'" + pstrloginid + "'),");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','PROVIDEDIN','','" + pstrProvided + "'," + UserSubTimeStamp + ",'" + pstrloginid + "'),");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','TOTALNOOFCONTAINERS','','" + pstrTotalCon + "'," + UserSubTimeStamp + ",'" + pstrloginid + "'),");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','UNITSINCONTAINERS','','" + pstrUnitsInCon + "'," + UserSubTimeStamp + ",'" + pstrloginid + "'),");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','RECEIPTDATE','','" + pstrRecpDate + "'," + UserSubTimeStamp + ",'" + pstrloginid + "'),");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','DEPOTNAME','','" + pstrDepotName + "'," + UserSubTimeStamp + ",'" + pstrloginid + "'),");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','DEPOTLOCATION','','" + pstrDepotLocation + "'," + UserSubTimeStamp + ",'" + pstrloginid + "'),");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','DEPOTEMAIL','','" + pstrDepotEmail + "'," + UserSubTimeStamp + ",'" + pstrloginid + "'),");
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','CONFIRMATIONREQUIRED','','" + pstrVerifNo + "'," + UserSubTimeStamp + ",'" + pstrloginid + "'),");
                    if (pstrDatetype == "0")
                    {
                        strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','DATETYPEDATE','','" + pstrDateTypeDate + "'," + UserSubTimeStamp + ",'" + pstrloginid + "'),");
                    }
                    if (pstrDatetype == "1")
                    {
                        strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','DATETYPEDATE','','" + pstrDateTypeDate + "'," + UserSubTimeStamp + ",'" + pstrloginid + "'),");
                    }
                    strQuery.Append(" ('DSMMASTER','" + iDrugMasterID + "','DISPATCHREADY','','" + pstrDispatchReady + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                    objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertDrugMaster);
                }
                ldtrInsertDrugMaster.Commit();
                blnResult = true;
            }
            catch (System.Exception ex)
            {
                blnResult = false;
                if (ldtrInsertDrugMaster != null)
                    ldtrInsertDrugMaster.Rollback();
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }

            return blnResult;
        }

        #region GetDrugMasterInfo
        /*
          --------------------------------------------------------------------------------------------------------------------------------
          Function Name : GetDrugMasterInfo
          Description : This method used to get client details
          Author : PY
          Arguments : pstClientName
          Returns : DataTable
          --------------------------------------------------------------------------------------------------------------------------------
          */
        public DataSet GetDrugMasterInfo(string pstrTrialName, int intDrugID)
        {
            DataSet ldsDrugMaster = new DataSet();
            DataTable ldtDrugMaster1 = new DataTable();
            DataTable ldtDrugMaster2 = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                if (Configuration.DefaultConnection.ToUpper().Equals(Common.SQLSERVERDB))
                {
                strQuery.Length = 0;
                strQuery.Append(" SELECT DSMMASTERID,PROJECT,DRUGNAME,RECEIPTDATE,STRENGTH ,MANUFACTURER,SPONSOR,PROVIDEDIN,TOTALNOOFCONTAINERS,UNITSINCONTAINERS,CONTAINERSPROVIDED,");
                    strQuery.Append(" CAPSULES,DEPOTNAME,DEPOTLOCATION,DEPOTEMAIL,CONFIRMATIONREQUIRED,DISPATCHREADY,MODIFIEDDATE,MODIFIEDBY,MANUFACBATCHNO,MANUFACTURINGDATE,DATETYPE,EXPIRYDATE,RETESTDATE FROM DSMMASTER WHERE DSMMASTERID = " + intDrugID + "");

                    strQuery.Append(" SELECT ROW_NUMBER() OVER(ORDER BY DSMDRUGCONTAINERID ASC)  SNO,DSMDRUGCONTAINERID,CONTAINERIDNO CONTAINERNUM");
                    strQuery.Append(" FROM DSMDRUGCONTAINER AS DRUGCONTAINER WHERE DSMMASTERID=" + intDrugID);
                    ldsDrugMaster = objDBHelper.FillDataSet(strQuery.ToString());
            }
                else if (Configuration.DefaultConnection.ToUpper().Equals(Common.ORACLEDB))
                {
                    strQuery.Length = 0;
                    strQuery.Append(" SELECT DSMMASTERID,PROJECT,DRUGNAME,RECEIPTDATE,STRENGTH ,MANUFACTURER,SPONSOR,PROVIDEDIN,TOTALNOOFCONTAINERS,UNITSINCONTAINERS,CONTAINERSPROVIDED,");
                    strQuery.Append(" CAPSULES,DEPOTNAME,DEPOTLOCATION,DEPOTEMAIL,CONFIRMATIONREQUIRED,DISPATCHREADY,MODIFIEDDATE,MODIFIEDBY,MANUFACBATCHNO,MANUFACTURINGDATE,DATETYPE,EXPIRYDATE,RETESTDATE FROM DSMMASTER WHERE DSMMASTERID = " + intDrugID + "");
                    ldtDrugMaster1 = objDBHelper.FillDataTable(strQuery.ToString());
                    ldsDrugMaster.Tables.Add(ldtDrugMaster1);
                    strQuery.Length = 0;
                    strQuery.Append(" SELECT ROW_NUMBER() OVER(ORDER BY DSMDRUGCONTAINERID ASC)  SNO,DSMDRUGCONTAINERID,CONTAINERIDNO CONTAINERNUM");
                    strQuery.Append(" FROM DSMDRUGCONTAINER WHERE DSMMASTERID=" + intDrugID);
                    ldtDrugMaster2 = objDBHelper.FillDataTable(strQuery.ToString());
                    ldsDrugMaster.Tables.Add(ldtDrugMaster2);
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return ldsDrugMaster;
        }
        public DataTable GetDrugMasterInfoByTrialName(string pstrTrialName)
        {
            DataTable dtDrugMasterInfo = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                strQuery.Length = 0;
                strQuery.Append(" SELECT DSMMASTERID,PROJECT,DRUGNAME ,STRENGTH ,MANUFACTURER,SPONSOR,PROVIDEDIN,DEPOTNAME,DEPOTLOCATION,DEPOTEMAIL,UNITSINCONTAINERS FROM DSMMASTER WHERE upper(PROJECT) = upper('" + pstrTrialName + "')");
                dtDrugMasterInfo = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception EX)
            {
                AccLogHandler.LogException("CTMSADMIN", EX);
            }
            return dtDrugMasterInfo;
        }
        #endregion GetDrugMasterInfo

        #region UpdateDrugMaster
        /*
          --------------------------------------------------------------------------------------------------------------------------------
          Function Name : UpdateDrugMaster
          Description : This method used to Update UpdateDrugMaster Details
          Author : VENKATESAN.K
          Arguments : 
          Returns : bool
          --------------------------------------------------------------------------------------------------------------------------------
          */
        public bool UpdateDrugMaster(string pstrTrialName, int intDrugMasterID, string pstrProjno, string pstrDrug, string pstrStrength, string pstrManufaturer, string pstrSponsor, string pstrProvided,
             string pstrDepotName, string pstrDepotLocation, string pstrDepotEmail, string pstrVerifNo, string pstrDispatchReady, string pstrTotalCon,
            string pstrUnitsInCon, string pstrRecpDate, string pstrloginid, DataTable pStrarrContainersId, string pstrManufctBtchNo, string pstrManufctDate, string pstrDatetype, string pstrDateTypeDate)
        {
            bool lblnResult = true;
            strQuery.Length = 0;
            CoreLibrary.Login objLogin = null;
            objLogin = new CoreLibrary.Login();
            int lintExeucteResult = 0;
            IDbConnection dconUpdateDrugMaster = null;
            IDbTransaction dtrUpdateDrugMaster = null;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string UserSubTimeStamp = string.Empty;
            string strContainerNums = string.Empty;
            if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                UserSubTimeStamp = " to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ";
            else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                UserSubTimeStamp = " convert(datetime,'" + strUTCDateTime + "')";
            try
            {
                dconUpdateDrugMaster = objDBHelper.GetConnObject();
                dtrUpdateDrugMaster = dconUpdateDrugMaster.BeginTransaction();



                /*Audit Trial*/
                strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','PROJECT',PROJECT,'" + pstrProjno + "'," + UserSubTimeStamp + ",'" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);
                
                strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','DRUGNAME',DRUGNAME,'" + pstrDrug + "'," + UserSubTimeStamp + ",'" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);

                strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','STRENGTH',STRENGTH,'" + pstrStrength + "'," + UserSubTimeStamp + ",'" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);

                strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','MANUFACTURER',MANUFACTURER,'" + pstrManufaturer + "'," + UserSubTimeStamp + ",'" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);

                strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','SPONSOR',SPONSOR,'" + pstrSponsor + "'," + UserSubTimeStamp + ",'" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);

                strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','PROVIDEDIN',PROVIDEDIN,'" + pstrProvided + "'," + UserSubTimeStamp + ",'" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);

                strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','TOTALNOOFCONTAINERS',TOTALNOOFCONTAINERS,'" + pstrTotalCon + "'," + UserSubTimeStamp + ",'" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);

                strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','UNITSINCONTAINERS',UNITSINCONTAINERS,'" + pstrUnitsInCon + "'," + UserSubTimeStamp + ",'" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);

                strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','RECEIPTDATE',RECEIPTDATE,'" + pstrRecpDate + "'," + UserSubTimeStamp + ",'" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);

                strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','DEPOTNAME',DEPOTNAME,'" + pstrDepotName + "'," + UserSubTimeStamp + ",'" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);

                strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','DEPOTLOCATION',DEPOTLOCATION,'" + pstrDepotLocation + "'," + UserSubTimeStamp + ",'" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);

                strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','DEPOTEMAIL',DEPOTEMAIL,'" + pstrDepotEmail + "'," + UserSubTimeStamp + ",'" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);

                strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','CONFIRMATIONREQUIRED',CONFIRMATIONREQUIRED,'" + pstrVerifNo + "'," + UserSubTimeStamp + ",'" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);

                strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','DISPATCHREADY',DISPATCHREADY,'" + pstrDispatchReady + "'," + UserSubTimeStamp + ",'" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);

                if (pstrDatetype == "0")
                {
                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                    strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','EXPIRYDATE',EXPIRYDATE,'" + pstrDateTypeDate + "','" + strUTCDateTime + "','" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                }
                if (pstrDatetype == "1")
                {
                    strQuery.Length = 0;
                    strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                    strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','RETESTDATE',RETESTDATE,'" + pstrDateTypeDate + "','" + strUTCDateTime + "','" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                }
                strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','CONFIRMATIONREQUIRED',CONFIRMATIONREQUIRED,'" + pstrVerifNo + "','" + strUTCDateTime + "','" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);

                strQuery.Length = 0;
                strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                strQuery.Append(" 'DSMMASTER','" + intDrugMasterID + "','DISPATCHREADY',DISPATCHREADY,'" + pstrDispatchReady + "','" + strUTCDateTime + "','" + pstrloginid + "' FROM DSMMASTER where DSMMASTERID=" + intDrugMasterID);
                objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);
                strQuery.Length = 0;
                strQuery.Append("UPDATE DSMMASTER SET PROJECT ='" + pstrProjno + "',DRUGNAME='" + pstrDrug + "',STRENGTH ='" + pstrStrength + "',MANUFACTURER='" + pstrManufaturer + "',SPONSOR ='" + pstrSponsor + "',PROVIDEDIN='" + pstrProvided + "',");
                    strQuery.Append(" TOTALNOOFCONTAINERS ='" + pstrTotalCon + "',UNITSINCONTAINERS='" + pstrUnitsInCon + "',RECEIPTDATE=" + "convert(datetime,'" + pstrRecpDate + "')" + ",DEPOTNAME ='" + pstrDepotName + "',DEPOTLOCATION='" + pstrDepotLocation + "',");
                strQuery.Append("  DEPOTEMAIL ='" + pstrDepotEmail + "',CONFIRMATIONREQUIRED ='" + pstrVerifNo + "',DISPATCHREADY='" + pstrDispatchReady + "',MODIFIEDDATE =" + UserSubTimeStamp + ",MODIFIEDBY='" + pstrloginid + "',");
                strQuery.Append("MANUFACBATCHNO='" + pstrManufctBtchNo + "',MANUFACTURINGDATE='" + pstrManufctDate + "',DATETYPE =" + pstrDatetype + ",");

                if (pstrDatetype == "0")
                {
                    strQuery.Append("EXPIRYDATE='" + pstrDateTypeDate + "'");
                }
                if (pstrDatetype == "1")
                {
                    strQuery.Append("RETESTDATE='" + pstrDateTypeDate + "'");
                }
                strQuery.Append(" WHERE DSMMASTERID = '" + intDrugMasterID + "'");
                lintExeucteResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster));

                if (intDrugMasterID > 0)
                {
                    foreach (DataRow dr in pStrarrContainersId.Rows)
                    {
                        if (!string.IsNullOrWhiteSpace(dr[0].ToString()))
                        {
                            strContainerNums = strContainerNums + dr[0].ToString() + ",";
                            if (string.IsNullOrWhiteSpace(dr[1].ToString()))
                            {

                                if (pstrDatetype == "0")
                                {
                                    strQuery.Length = 0;
                                    strQuery.Append(" INSERT INTO DSMDRUGCONTAINER(CONTAINERIDNO,DSMMASTERID,STATUS,EXPIRYDATE,MODIFIEDBY,MODIFIEDDATE) ");
                                    strQuery.Append(" OUTPUT INSERTED.DSMDRUGDISPATCHID ");
                                    strQuery.Append(" VALUES( ");
                                    strQuery.Append(" '" + dr[0] + "',");
                                    strQuery.Append(" '" + intDrugMasterID + "',");
                                    strQuery.Append(" 'CREATED',");
                                    strQuery.Append(" convert(datetime,'" + pstrDateTypeDate + "'),");
                                    strQuery.Append(" '" + pstrloginid + "',");
                                    strQuery.Append(" " + UserSubTimeStamp + "");
                                    strQuery.Append(" ) ");
                                    objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);
                                }
                                if (pstrDatetype == "1")
                                {
                                    strQuery.Length = 0;
                                    strQuery.Append(" INSERT INTO DSMDRUGCONTAINER(CONTAINERIDNO,DSMMASTERID,STATUS,RETESTDATE,MODIFIEDBY,MODIFIEDDATE) ");
                                    strQuery.Append(" OUTPUT INSERTED.DSMDRUGDISPATCHID ");
                                    strQuery.Append(" VALUES( ");
                                    strQuery.Append(" '" + dr[0] + "',");
                                    strQuery.Append(" '" + intDrugMasterID + "',");
                                    strQuery.Append(" 'CREATED',");
                                    strQuery.Append(" convert(datetime,'" + pstrDateTypeDate + "'),");
                                    strQuery.Append(" '" + pstrloginid + "',");
                                    strQuery.Append(" " + UserSubTimeStamp + "");
                                    strQuery.Append(" ) ");
                                    objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);
                                }

                            }
                            else
                            {
                                if (pstrDatetype == "0")
                                {
                                    strQuery.Length = 0;
                                    strQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                                    strQuery.Append(" CONTAINERIDNO= '" + dr[0] + "',");
                                    strQuery.Append(" MODIFIEDBY='" + pstrloginid + "',");
                                    strQuery.Append(" MODIFIEDDATE=" + UserSubTimeStamp + "");
                                    strQuery.Append(" WHERE DSMDRUGCONTAINERID=");
                                    strQuery.Append(dr[1].ToString());
                                    objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);

                                    strQuery.Length = 0;
                                    strQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                                    strQuery.Append(" EXPIRYDATE= convert(datetime,'" + pstrDateTypeDate + "')");
                                    strQuery.Append(" ,RETESTDATE= NULL");
                                    strQuery.Append(" WHERE DSMDRUGCONTAINERID=");
                                    strQuery.Append(dr[1].ToString());
                                    strQuery.Append(" AND (DSMDRUGDISPATCHID IS NULL OR DSMDRUGDISPATCHID IN (select DSMDRUGDISPATCHID from DSMDRUGDISPATCH where DISPATCHCONFIRM=0))");
                                    objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);

                                }
                                if (pstrDatetype == "1")
                                {
                                    strQuery.Length = 0;
                                    strQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                                    strQuery.Append(" CONTAINERIDNO= '" + dr[0] + "',");
                                    strQuery.Append(" MODIFIEDBY='" + pstrloginid + "',");
                                    strQuery.Append(" MODIFIEDDATE=" + UserSubTimeStamp + "");
                                    strQuery.Append(" WHERE DSMDRUGCONTAINERID=");
                                    strQuery.Append(dr[1].ToString());
                                    objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);


                                    strQuery.Length = 0;
                                    strQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                                    strQuery.Append(" RETESTDATE= convert(datetime,'" + pstrDateTypeDate + "')");
                                    strQuery.Append(" ,EXPIRYDATE= NULL");
                                    strQuery.Append(" WHERE DSMDRUGCONTAINERID=");
                                    strQuery.Append(dr[1].ToString());
                                    strQuery.Append(" AND (DSMDRUGDISPATCHID IS NULL OR DSMDRUGDISPATCHID IN (select DSMDRUGDISPATCHID from DSMDRUGDISPATCH where DISPATCHCONFIRM=0))");
                                    objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);
                                }

                            }
                        }
                    }

                    strContainerNums = strContainerNums.TrimEnd(',');
                    if (strContainerNums.Length > 0)
                    {
                        /*Audit Trial*/
                        strQuery.Length = 0;
                        strQuery.Append("SELECT NEWVALUE FROM DSMAUDITTRIAL  WHERE ACTIONTYPE='DSMMASTER' AND FIELD='CONTAINERS' AND ACTIONID='" + intDrugMasterID + "' ORDER BY DSMAUDITTRIALID DESC");
                        object objOldValue = objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);
                        if (objOldValue == null)
                            objOldValue = string.Empty;
                        strQuery.Length = 0;
                        strQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) OUTPUT INSERTED.DSMAUDITTRIALID VALUES ");
                        strQuery.Append(" ('DSMMASTER','" + intDrugMasterID + "','CONTAINERS','" + objOldValue.ToString() + "','" + strContainerNums + "'," + UserSubTimeStamp + ",'" + pstrloginid + "')");
                        objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateDrugMaster);
                        strQuery.Length = 0;
                    }
                }
                dtrUpdateDrugMaster.Commit();
                lblnResult = true;
                return lblnResult;
            }

            catch (System.Exception ex)
            {
                lblnResult = false;
                if (dtrUpdateDrugMaster != null)
                    dtrUpdateDrugMaster.Rollback();
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return lblnResult;
        }

        #endregion UpdateDrugMaster

        public DataTable GetDrugDispatchList(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int pintTotalRecords)
        {
            DataTable dtblDrugDispatchList = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            try
            {

                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                strQuery.Append("SELECT DSMDRUGDISPATCHID,SHIPMENTNO,INVESTIGATOR,SITEID,SITEADDRESS,NOOFCONTAINERS,NOOFCAPSULES,SHIPMENTDATE, DISPATCHCONFIRM,RANK,TOTALROWCOUNT FROM ");
                strQuery.Append(" (SELECT DSMDRUGDISPATCHID,SHIPMENTNO,INVESTIGATOR,SITEIDENTIFIER as SITEID,SITEADDRESS,NOOFCONTAINERS,NOOFCAPSULES, SHIPMENTDATE,DISPATCHCONFIRM,ROW_NUMBER() OVER(ORDER BY " + pstrSortExpression + ") AS RANK, ");
                strQuery.Append(" COUNT(DSMDRUGDISPATCHID) OVER ( ORDER BY DSMDRUGDISPATCHID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING ) as TOTALROWCOUNT FROM DSMDRUGDISPATCH ");
                strQuery.Append(" INNER JOIN SITE ON  DSMDRUGDISPATCH.SITEID=SITE.SITEID ");
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(" " + pstrAdditionalWhereCondition);
                strQuery.Append(")A");
                strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" Order By Rank ASC ");
                dtblDrugDispatchList = objDBHelper.FillDataTable(strQuery.ToString());
                if (dtblDrugDispatchList != null && dtblDrugDispatchList.Rows.Count > 0)
                {
                    pintTotalRecords = Convert.ToInt32(dtblDrugDispatchList.Rows[0]["TOTALROWCOUNT"]);
                    dtblDrugDispatchList.Columns.Remove("TOTALROWCOUNT");
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return dtblDrugDispatchList;


        }


        public Boolean SaveDrugDispatch(string pStrTrialName, string strDispatchID, string pStrShipmentNo, string pStrSiteList, string pStrSiteAddress, string pStrInvestigator, //string pStrCapsulesNo,
            string pStrShipmentDate, string pStrVendor, string pStrTempRange, string pStrContainersNo, string pStrloginId, DataTable pStrarrContainersId,
            string pstrMailids, string pstrShipmntReqNo, string PstrDspcthCnfrmtnStatus, string pstrDrugMasterid)
        {
            DBHelper objDBHelper = null;
            StringBuilder lstrQuery = new StringBuilder();
            IDbConnection dconSaveDrugDispatch = null;
            IDbTransaction dtrSaveDrugDispatch = null;
            string strDateTime = TimeZoneUtility.GetUTC();
            string UserSubTimeStamp = string.Empty;
            if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                UserSubTimeStamp = " to_date('" + strDateTime + "','mm-dd-yyyy HH24:MI:SS') ";
            else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                UserSubTimeStamp = " convert(datetime,'" + strDateTime + "')";
            string strContainerNums = string.Empty;
            int iDrugDispatchID = 0;
            try
            {
                objDBHelper = new DBHelper(pStrTrialName);
                dconSaveDrugDispatch = objDBHelper.GetConnObject();
                lstrQuery.Length = 0;
                dtrSaveDrugDispatch = dconSaveDrugDispatch.BeginTransaction();
                if (string.IsNullOrWhiteSpace(strDispatchID))
                {
                    if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    {

                        lstrQuery.Append(" INSERT INTO DSMDRUGDISPATCH (SHIPMENTNO,INVESTIGATOR,SITEID,SITEADDRESS,NOOFCONTAINERS,SHIPMENTDATE,VENDORNAME,TEMPRANGE,MODIFIEDBY,MODIFIEDDATE,EMAILIDS,DISPATCHCONFIRM,SHIPREQNUM,DSMMASTERID) ");
                    lstrQuery.Append(" OUTPUT INSERTED.DSMDRUGDISPATCHID ");
                    lstrQuery.Append(" VALUES( ");
                    lstrQuery.Append(" '" + pStrShipmentNo + "',");
                    lstrQuery.Append(" '" + pStrInvestigator + "',");
                    lstrQuery.Append(" '" + pStrSiteList + "',");
                    lstrQuery.Append(" '" + pStrSiteAddress + "',");
                    lstrQuery.Append(" '" + pStrContainersNo + "',");
                    lstrQuery.Append(" convert(datetime,'" + pStrShipmentDate + "'),");
                    lstrQuery.Append(" '" + pStrVendor + "',");
                    lstrQuery.Append(" '" + pStrTempRange + "',");
                    lstrQuery.Append(" '" + pStrloginId + "',");
                        lstrQuery.Append(" " + UserSubTimeStamp + ",");
                        lstrQuery.Append(" '" + pstrMailids + "',");
                        lstrQuery.Append(" '" + PstrDspcthCnfrmtnStatus + "',");
                        lstrQuery.Append(" '" + pstrShipmntReqNo + "',");
                        lstrQuery.Append(" '" + pstrDrugMasterid + "'");
                    lstrQuery.Append(" ) ");
                    iDrugDispatchID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch));

                        /*Audit Trial*/
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','SHIPMENTNO','','" + pStrShipmentNo + "'," + UserSubTimeStamp + ",'" + pStrloginId + "'),");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','INVESTIGATOR','','" + pStrInvestigator + "'," + UserSubTimeStamp + ",'" + pStrloginId + "'),");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','SITEID','','" + pStrSiteList + "'," + UserSubTimeStamp + ",'" + pStrloginId + "'),");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','SITEADDRESS','','" + pStrSiteAddress + "'," + UserSubTimeStamp + ",'" + pStrloginId + "'),");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','NOOFCONTAINERS','','" + pStrContainersNo + "'," + UserSubTimeStamp + ",'" + pStrloginId + "'),");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','SHIPMENTDATE','','" + pStrShipmentDate + "'," + UserSubTimeStamp + ",'" + pStrloginId + "'),");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','VENDORNAME','','" + pStrVendor + "'," + UserSubTimeStamp + ",'" + pStrloginId + "'),");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','TEMPRANGE','','" + pStrTempRange + "'," + UserSubTimeStamp + ",'" + pStrloginId + "'),");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','EMAILS','','" + pstrMailids + "'," + UserSubTimeStamp + ",'" + pStrloginId + "'),");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','DISPATCHCONFIRM','','" + PstrDspcthCnfrmtnStatus + "'," + UserSubTimeStamp + ",'" + pStrloginId + "'),");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','SHIPREQNUM','','" + pstrShipmntReqNo + "'," + UserSubTimeStamp + ",'" + pStrloginId + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    {

                        lstrQuery.Append(" INSERT INTO DSMDRUGDISPATCH (SHIPMENTNO,INVESTIGATOR,SITEID,SITEADDRESS,NOOFCONTAINERS,SHIPMENTDATE,VENDORNAME,TEMPRANGE,MODIFIEDBY,MODIFIEDDATE,EMAILIDS,DISPATCHCONFIRM,SHIPREQNUM,DSMMASTERID) ");
                        lstrQuery.Append(" VALUES( ");
                        lstrQuery.Append(" '" + pStrShipmentNo + "',");
                        lstrQuery.Append(" '" + pStrInvestigator + "',");
                        lstrQuery.Append(" '" + pStrSiteList + "',");
                        lstrQuery.Append(" '" + pStrSiteAddress + "',");
                        lstrQuery.Append(" '" + pStrContainersNo + "',");
                        lstrQuery.Append(" to_date('" + pStrShipmentDate + "','yyyy-mm-dd HH24:MI:SS'), ");
                        lstrQuery.Append(" '" + pStrVendor + "',");
                        lstrQuery.Append(" '" + pStrTempRange + "',");
                        lstrQuery.Append(" '" + pStrloginId + "',");
                        lstrQuery.Append(" " + UserSubTimeStamp + ",");
                        lstrQuery.Append(" '" + pstrMailids + "',");
                        lstrQuery.Append(" '" + PstrDspcthCnfrmtnStatus + "',");
                        lstrQuery.Append(" '" + pstrShipmntReqNo + "',");
                        lstrQuery.Append(" '" + pstrDrugMasterid + "'");
                        lstrQuery.Append(" ) ");
                        iDrugDispatchID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch));
                        iDrugDispatchID = Convert.ToInt32(objDBHelper.ExecuteScalar("SELECT DSMDRUGDISPATCHID FROM DSMDRUGDISPATCH ORDER BY DSMDRUGDISPATCHID DESC", dtrSaveDrugDispatch));
                        /*Audit Trial*/
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','SHIPMENTNO','','" + pStrShipmentNo + "'," + UserSubTimeStamp + ",'" + pStrloginId + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','INVESTIGATOR','','" + pStrInvestigator + "'," + UserSubTimeStamp + ",'" + pStrloginId + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','SITEID','','" + pStrSiteList + "'," + UserSubTimeStamp + ",'" + pStrloginId + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','SITEADDRESS','','" + pStrSiteAddress + "'," + UserSubTimeStamp + ",'" + pStrloginId + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','NOOFCONTAINERS','','" + pStrContainersNo + "'," + UserSubTimeStamp + ",'" + pStrloginId + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','SHIPMENTDATE','','" + pStrShipmentDate + "'," + UserSubTimeStamp + ",'" + pStrloginId + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','VENDORNAME','','" + pStrVendor + "'," + UserSubTimeStamp + ",'" + pStrloginId + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','TEMPRANGE','','" + pStrTempRange + "'," + UserSubTimeStamp + ",'" + pStrloginId + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','EMAILS','','" + pstrMailids + "'," + UserSubTimeStamp + ",'" + pStrloginId + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','DISPATCHCONFIRM','','" + PstrDspcthCnfrmtnStatus + "'," + UserSubTimeStamp + ",'" + pStrloginId + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','SHIPREQNUM','','" + pstrShipmntReqNo + "'," + UserSubTimeStamp + ",'" + pStrloginId + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);
                    }
                }
                else
                {
                    iDrugDispatchID = Convert.ToInt32(strDispatchID);

                    if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    {
                        /*Audit Trial*/
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','SHIPMENTNO',SHIPMENTNO,'" + pStrShipmentNo + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','INVESTIGATOR',INVESTIGATOR,'" + pStrInvestigator + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','SITEID',SITEID,'" + pStrSiteList + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','SITEADDRESS',SITEADDRESS,'" + pStrSiteAddress + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','NOOFCONTAINERS',NOOFCONTAINERS,'" + pStrContainersNo + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        //lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        //lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','NOOFCAPSULES',NOOFCAPSULES,'" + pStrCapsulesNo + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','SHIPMENTDATE',SHIPMENTDATE,'" + pStrShipmentDate + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','VENDORNAME',VENDORNAME,'" + pStrVendor + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','TEMPRANGE',TEMPRANGE,'" + pStrTempRange + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','EMAILIDS',EMAILIDS,'" + pstrMailids + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','DISPATCHCONFIRM',DISPATCHCONFIRM,'" + PstrDspcthCnfrmtnStatus + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','SHIPREQNUM',SHIPREQNUM,'" + pstrShipmntReqNo + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                    lstrQuery.Length = 0;
                        lstrQuery.Append(" UPDATE DSMDRUGDISPATCH SET ");
                        lstrQuery.Append(" SHIPMENTNO='" + pStrShipmentNo + "',");
                        lstrQuery.Append(" INVESTIGATOR='" + pStrInvestigator + "',");
                        lstrQuery.Append(" SITEID='" + pStrSiteList + "',");
                        lstrQuery.Append(" SITEADDRESS='" + pStrSiteAddress + "',");
                        lstrQuery.Append(" NOOFCONTAINERS='" + pStrContainersNo + "',");
                        lstrQuery.Append(" SHIPMENTDATE=convert(datetime,'" + pStrShipmentDate + "'),");
                        lstrQuery.Append(" VENDORNAME='" + pStrVendor + "',");
                        lstrQuery.Append(" TEMPRANGE='" + pStrTempRange + "',");
                        lstrQuery.Append(" MODIFIEDBY='" + pStrloginId + "',");
                        lstrQuery.Append(" MODIFIEDDATE=" + UserSubTimeStamp + ",");
                        lstrQuery.Append(" EMAILIDS='" + pstrMailids + "',");
                        lstrQuery.Append(" DISPATCHCONFIRM='" + PstrDspcthCnfrmtnStatus + "',");
                        lstrQuery.Append(" SHIPREQNUM='" + pstrShipmntReqNo + "',");
                        lstrQuery.Append(" DSMMASTERID='" + pstrDrugMasterid + "'");
                        lstrQuery.Append(" WHERE DSMDRUGDISPATCHID=");
                        lstrQuery.Append(strDispatchID);
                    objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                }
                    else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                {
                        /*Audit Trial*/
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','SHIPMENTNO',SHIPMENTNO,'" + pStrShipmentNo + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','INVESTIGATOR',INVESTIGATOR,'" + pStrInvestigator + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','SITEID',SITEID,'" + pStrSiteList + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                    lstrQuery.Length = 0;
                    lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','SITEADDRESS',SITEADDRESS,'" + pStrSiteAddress + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                    lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','NOOFCONTAINERS',NOOFCONTAINERS,'" + pStrContainersNo + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                    lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','SHIPMENTDATE',SHIPMENTDATE,'" + pStrShipmentDate + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                    lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','VENDORNAME',VENDORNAME,'" + pStrVendor + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                    lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','TEMPRANGE',TEMPRANGE,'" + pStrTempRange + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                    lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','EMAILIDS',EMAILIDS,'" + pstrMailids + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                    lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','DISPATCHCONFIRM',DISPATCHCONFIRM,'" + PstrDspcthCnfrmtnStatus + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                        lstrQuery.Length = 0;
                    lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGDISPATCH','" + iDrugDispatchID + "','SHIPREQNUM',SHIPREQNUM,'" + pstrShipmntReqNo + "'," + UserSubTimeStamp + ",'" + pStrloginId + "' FROM DSMDRUGDISPATCH where DSMDRUGDISPATCHID=" + strDispatchID);
                    objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                    lstrQuery.Length = 0;
                    lstrQuery.Append(" UPDATE DSMDRUGDISPATCH SET ");
                    lstrQuery.Append(" SHIPMENTNO='" + pStrShipmentNo + "',");
                    lstrQuery.Append(" INVESTIGATOR='" + pStrInvestigator + "',");
                    lstrQuery.Append(" SITEID='" + pStrSiteList + "',");
                    lstrQuery.Append(" SITEADDRESS='" + pStrSiteAddress + "',");
                    lstrQuery.Append(" NOOFCONTAINERS='" + pStrContainersNo + "',");
                        lstrQuery.Append(" SHIPMENTDATE=to_date('" + pStrShipmentDate + "','yyyy-mm-dd HH24:MI:SS'), ");
                    lstrQuery.Append(" VENDORNAME='" + pStrVendor + "',");
                    lstrQuery.Append(" TEMPRANGE='" + pStrTempRange + "',");
                    lstrQuery.Append(" MODIFIEDBY='" + pStrloginId + "',");
                        lstrQuery.Append(" MODIFIEDDATE=" + UserSubTimeStamp + ",");
                        lstrQuery.Append(" EMAILIDS='" + pstrMailids + "',");
                        lstrQuery.Append(" DISPATCHCONFIRM='" + PstrDspcthCnfrmtnStatus + "',");
                        lstrQuery.Append(" SHIPREQNUM='" + pstrShipmntReqNo + "',");
                        lstrQuery.Append(" DSMMASTERID='" + pstrDrugMasterid + "'");
                    lstrQuery.Append(" WHERE DSMDRUGDISPATCHID=");
                    lstrQuery.Append(strDispatchID);
                    objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                    }

                }
                if (iDrugDispatchID > 0)
                {
                    lstrQuery.Length = 0;
                    lstrQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                    lstrQuery.Append(" STATUS='CREATED',");
                    lstrQuery.Append(" MODIFIEDBY='" + pStrloginId + "',");
                    lstrQuery.Append(" MODIFIEDDATE=" + UserSubTimeStamp + "");
                    lstrQuery.Append(" WHERE DSMDRUGDISPATCHID=");
                    lstrQuery.Append(iDrugDispatchID);
                    lstrQuery.Append(" AND  STATUS='SHIPPED'");
                    objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);

                    foreach (DataRow dr in pStrarrContainersId.Rows)
                    {
                        if (!string.IsNullOrWhiteSpace(dr[0].ToString()))
                        {
                            strContainerNums = strContainerNums + dr[0].ToString() + ",";

                                lstrQuery.Length = 0;
                                lstrQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                            lstrQuery.Append(" DSMDRUGDISPATCHID= '" + iDrugDispatchID + "',");
                                lstrQuery.Append(" CONTAINERIDNO= '" + dr[0] + "',");
                                lstrQuery.Append(" SITEID= '" + pStrSiteList + "',");
                            lstrQuery.Append(" SHIPMENTNO='" + pStrShipmentNo + "',");
                            lstrQuery.Append(" STATUS='SHIPPED',");
                                lstrQuery.Append(" MODIFIEDBY='" + pStrloginId + "',");
                            lstrQuery.Append(" MODIFIEDDATE=" + UserSubTimeStamp + "");
                                lstrQuery.Append(" WHERE DSMDRUGCONTAINERID=");
                                lstrQuery.Append(dr[1].ToString());
                                objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);
                            }
                        }

                    strContainerNums = strContainerNums.TrimEnd(',');
                    if (strContainerNums.Length > 0)
                    {
                        /*Audit Trial*/
                        lstrQuery.Length = 0;
                        lstrQuery.Append("SELECT NEWVALUE FROM DSMAUDITTRIAL  WHERE ACTIONTYPE='DSMDRUGDISPATCH' AND FIELD='CONTAINERS' AND ACTIONID='" + iDrugDispatchID + "' ORDER BY DSMAUDITTRIALID DESC");
                        object objOldValue = objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);
                        if (objOldValue == null)
                            objOldValue = string.Empty;
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGDISPATCH','" + iDrugDispatchID + "','CONTAINERS','" + objOldValue.ToString() + "','" + strContainerNums + "'," + UserSubTimeStamp + ",'" + pStrloginId + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugDispatch);
                        lstrQuery.Length = 0;
                    }
                }
                dtrSaveDrugDispatch.Commit();
            }
            catch (Exception)
            {
                dtrSaveDrugDispatch.Rollback();
                return false;
                throw;
            }
            finally
            {
                if (dtrSaveDrugDispatch != null)
                    dtrSaveDrugDispatch.Dispose();
                if (objDBHelper != null)
                {
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
            }

            return true;
        }

        public DataSet GetDrugDispatchDetails(string pstrTrialName, string pstrDispatchID)
        {
            DataSet dsDrugDispatchDetails = new DataSet();
            StringBuilder strQuery = new StringBuilder();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                if (!string.IsNullOrEmpty(pstrDispatchID))
                {
                    if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    {
                        strQuery.Append("SELECT DSMDRUGDISPATCHID,SHIPMENTNO,INVESTIGATOR,SITEID,SITEADDRESS,NOOFCONTAINERS,NOOFCAPSULES,EMAILIDS,");
                        strQuery.Append("SHIPMENTDATE,VENDORNAME,TEMPRANGE,MODIFIEDDATE,MODIFIEDBY,SHIPREQNUM,DISPATCHCONFIRM,(SELECT count(DSMDRUGRECEIPTACKID) FROM DSMDRUGRECEIPTACK where DSMDRUGDISPATCHID=" + pstrDispatchID);
                    strQuery.Append(") as ISACKNOWLEDGED FROM DSMDRUGDISPATCH AS DRUGDISPATCH");
                    strQuery.Append(" WHERE DSMDRUGDISPATCHID=" + pstrDispatchID);
                    strQuery.Append(" SELECT ROW_NUMBER() OVER(ORDER BY DSMDRUGCONTAINERID ASC) AS SNO,DSMDRUGCONTAINERID,CONTAINERIDNO as CONTAINERNUM");
                        strQuery.Append(" FROM DSMDRUGCONTAINER AS DRUGCONTAINER WHERE DSMDRUGDISPATCHID=" + pstrDispatchID + " AND STATUS='SHIPPED' ORDER BY DSMMASTERID DESC ");

                        strQuery.Append(" SELECT ((SELECT ISNULL(SUM(TOTALNOOFCONTAINERS),0) FROM DSMMASTER)-(SELECT ISNULL(SUM(NOOFCONTAINERS),0) FROM DSMDRUGDISPATCH WHERE DISPATCHCONFIRM=1)) AS AVAILABLE ");
                    dsDrugDispatchDetails = objDBHelper.FillDataSet(strQuery.ToString());
                }
                    else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    {
                        DataTable dtDrugDispatchDetails1 = new DataTable(); DataTable dtDrugDispatchDetails2 = new DataTable(); DataTable dtDrugDispatchDetails3 = new DataTable();
                        strQuery.Append("SELECT DSMDRUGDISPATCHID,SHIPMENTNO,INVESTIGATOR,SITEID,SITEADDRESS,NOOFCONTAINERS,NOOFCAPSULES,EMAILIDS,");
                        strQuery.Append("SHIPMENTDATE,VENDORNAME,TEMPRANGE,MODIFIEDDATE,MODIFIEDBY,SHIPREQNUM,DISPATCHCONFIRM,(SELECT count(DSMDRUGRECEIPTACKID) FROM DSMDRUGRECEIPTACK where DSMDRUGDISPATCHID=" + pstrDispatchID);
                        strQuery.Append(") as ISACKNOWLEDGED FROM DSMDRUGDISPATCH DRUGDISPATCH");
                        strQuery.Append(" WHERE DSMDRUGDISPATCHID=" + pstrDispatchID);
                        dtDrugDispatchDetails1 = objDBHelper.FillDataTable(strQuery.ToString());
                        dsDrugDispatchDetails.Tables.Add(dtDrugDispatchDetails1);
                        strQuery.Length = 0;
                        strQuery.Append(" SELECT ROW_NUMBER() OVER(ORDER BY DSMDRUGCONTAINERID ASC) AS SNO,DSMDRUGCONTAINERID,CONTAINERIDNO as CONTAINERNUM");
                        strQuery.Append(" FROM DSMDRUGCONTAINER DRUGCONTAINER WHERE DSMDRUGDISPATCHID=" + pstrDispatchID + " AND STATUS='SHIPPED' ORDER BY DSMMASTERID DESC ");
                        dtDrugDispatchDetails2 = objDBHelper.FillDataTable(strQuery.ToString());
                        dsDrugDispatchDetails.Tables.Add(dtDrugDispatchDetails2);
                        strQuery.Length = 0;
                        strQuery.Append(" SELECT ((SELECT NVL(SUM(TOTALNOOFCONTAINERS),0) FROM DSMMASTER)-(SELECT NVL(SUM(NOOFCONTAINERS),0) FROM DSMDRUGDISPATCH WHERE DISPATCHCONFIRM=1)) AS AVAILABLE FROM dual ");
                        dtDrugDispatchDetails3 = objDBHelper.FillDataTable(strQuery.ToString());
                        dsDrugDispatchDetails.Tables.Add(dtDrugDispatchDetails3);
                    }
                }
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                        strQuery.Append(" SELECT ((SELECT NVL(SUM(TOTALNOOFCONTAINERS),0) FROM DSMMASTER)-(SELECT NVL(SUM(NOOFCONTAINERS),0) FROM DSMDRUGDISPATCH WHERE DISPATCHCONFIRM=1)) AS AVAILABLE FROM dual ");
                    else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                        strQuery.Append(" SELECT ((SELECT ISNULL(SUM(TOTALNOOFCONTAINERS),0) FROM DSMMASTER)-(SELECT ISNULL(SUM(NOOFCONTAINERS),0) FROM DSMDRUGDISPATCH WHERE DISPATCHCONFIRM=1)) AS AVAILABLE ");
                    dsDrugDispatchDetails = objDBHelper.FillDataSet(strQuery.ToString());
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return dsDrugDispatchDetails;

        }
        public DataTable GetSiteReceiptList(string pstrTrialName, string pstrLoginID, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int pintTotalRecords)
        {
            DataTable dtblDrugDispatchList = new DataTable();
            StringBuilder strQuery = new StringBuilder();

            string strSiteIds = string.Empty;

            try
            {
                strSiteIds = GetSiteList(pstrTrialName, pstrLoginID);

                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                strQuery.Append(" SELECT DSMDRUGRECEIPTACKID,DSMDRUGDISPATCHID,SHIPMENTNO,RECEIPTDATE,NOOFDAMAGECONTAINER,INTACTCONTAINERS, DAMAGECONTAINERS,RANK,TOTALROWCOUNT FROM ");
                strQuery.Append(" (SELECT DSMDRUGRECEIPTACKID,DSM.DSMDRUGDISPATCHID,DSM.SHIPMENTNO,RECEIPTDATE,NOOFDAMAGECONTAINER, ");
                if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                {
                    strQuery.Append(" (SELECT  CAST(B.CONTAINERIDNO AS NVARCHAR)+ ','FROM DSMDRUGCONTAINER B WHERE DSMDRUGDISPATCHID=DSM.DSMDRUGDISPATCHID AND STATUS NOT in ('DAMAGED') FOR XML PATH(''))AS INTACTCONTAINERS, ");
                    strQuery.Append(" (SELECT  CAST(B.CONTAINERIDNO AS NVARCHAR)+ ','FROM DSMDRUGCONTAINER B WHERE DSMDRUGDISPATCHID=DSM.DSMDRUGDISPATCHID AND STATUS in ('DAMAGED') FOR XML PATH(''))AS DAMAGECONTAINERS, ");
                }
                else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                {
                    strQuery.Append(" (SELECT XMLAGG(XMLELEMENT(e,B.CONTAINERIDNO || ',')).EXTRACT('//text()').GetClobVal() INTACTCONTAINERS FROM DSMDRUGCONTAINER B WHERE DSMDRUGDISPATCHID=DSM.DSMDRUGDISPATCHID AND STATUS NOT in ('DAMAGED'))AS INTACTCONTAINERS, ");
                    strQuery.Append(" (SELECT XMLAGG(XMLELEMENT(e,B.CONTAINERIDNO || ',')).EXTRACT('//text()').GetClobVal() DAMAGECONTAINERS FROM DSMDRUGCONTAINER B WHERE DSMDRUGDISPATCHID=DSM.DSMDRUGDISPATCHID AND STATUS in ('DAMAGED'))AS DAMAGECONTAINERS, ");
                }

                strQuery.Append(" ROW_NUMBER() OVER(ORDER BY DSMDRUGRECEIPTACKID ASC) AS RANK, COUNT(DSMDRUGRECEIPTACKID) OVER ( ORDER BY DSMDRUGRECEIPTACKID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING )  ");
                strQuery.Append(" as TOTALROWCOUNT FROM DSMDRUGRECEIPTACK DSM  ");
                strQuery.Append(" INNER JOIN DSMDRUGDISPATCH DP ON DP.DSMDRUGDISPATCHID=DSM.DSMDRUGDISPATCHID ");
                if (strSiteIds.Length > 0)
                    strQuery.Append(" AND DP.SITEID IN ( " + strSiteIds + ")");
                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition.Replace("UPPER(SHIPMENTNO)", "UPPER(DSM.SHIPMENTNO)");
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition.Replace("upper(SHIPMENTNO)", "UPPER(DSM.SHIPMENTNO)");
                    strQuery.Append(" " + pstrAdditionalWhereCondition);
                }
                strQuery.Append(")A");
                strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" Order By Rank ASC ");
                dtblDrugDispatchList = objDBHelper.FillDataTable(strQuery.ToString());
                if (dtblDrugDispatchList != null && dtblDrugDispatchList.Rows.Count > 0)
                {
                    pintTotalRecords = Convert.ToInt32(dtblDrugDispatchList.Rows[0]["TOTALROWCOUNT"]);
                    dtblDrugDispatchList.Columns.Remove("TOTALROWCOUNT");
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return dtblDrugDispatchList;


        }
        public DataTable GetUnAckShipmentNos(string pstrTrialName, string pstrLoginID)
        {
            DataTable dtblShipments = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            try
            {
                string strSiteIds = string.Empty;

                strSiteIds = GetSiteList(pstrTrialName, pstrLoginID);

                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;

                strQuery.Append(" SELECT DSMDRUGDISPATCHID, SHIPMENTNO FROM DSMDRUGDISPATCH WHERE DSMDRUGDISPATCHID NOT IN (SELECT DSMDRUGDISPATCHID FROM DSMDRUGRECEIPTACK) AND DISPATCHCONFIRM =1 ");
                if (strSiteIds.Length > 0)
                    strQuery.Append(" AND SITEID IN ( " + strSiteIds + ")");

                dtblShipments = objDBHelper.FillDataTable(strQuery.ToString());

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return dtblShipments;


        }
        public DataTable GetPopUpContainerList(int pstrFromPage, string pstrID, string pstrTrialName, string pstrAdditionalWhereCondition, int pintStartNum, int pintEndNum, ref int pintTotalRecords)
        {
            DataTable dtblContainerList = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            try
            {
                strQuery.Length = 0;
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                if (pstrFromPage == 1)
                {
                    strQuery.Append(" SELECT  DSMDrugContainerID,ContainerIDNO,STATUS, RANK,TOTALROWCOUNT FROM (SELECT  DSMDrugContainerID,ContainerIDNO,STATUS, ROW_NUMBER() OVER(ORDER BY DSMDrugContainerID) AS RANK,");
                    strQuery.Append(" COUNT(DSMDrugContainerID) OVER ( ORDER BY DSMDrugContainerID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING ) as TOTALROWCOUNT FROM DSMDRUGCONTAINER");
                    strQuery.Append(" where DSMDRUGDISPATCHID=" + pstrID);
                }
                else if (pstrFromPage == 2)
                {
                    strQuery.Append(" SELECT  DSMDRUGCONTAINERID,CONTAINERIDNO,STATUS, RANK,TOTALROWCOUNT FROM (SELECT  DSMDRUGCONTAINERID,CONTAINERIDNO,STATUS, ROW_NUMBER() OVER(ORDER BY DSMDRUGCONTAINERID) AS RANK, ");
                    strQuery.Append(" COUNT(DSMDRUGCONTAINERID) OVER ( ORDER BY DSMDRUGCONTAINERID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING ) AS TOTALROWCOUNT FROM DSMDRUGCONTAINER ");
                    strQuery.Append(" WHERE STATUS IN ('INTACT','ALLOCATED') ");
                    //  strQuery.Append(" AND DSMDRUGCONTAINERID NOT IN (SELECT ITEM FROM DBO.SPLITSTRING((SELECT CONTAINERSALLOCATED  FROM DSMDRUGALLOCATION ");
                    //strQuery.Append(" WHERE DSMDRUGALLOCATIONID=" + pstrID + "),','))");
                }


                else if (pstrFromPage == 3)
                {
                    //strQuery.Append(" SELECT  DSMDRUGCONTAINERID,CONTAINERIDNO,STATUS, RANK,TOTALROWCOUNT FROM (SELECT  DSMDRUGCONTAINERID,CONTAINERIDNO,STATUS, ROW_NUMBER()  ");
                    //strQuery.Append(" OVER(ORDER BY DSMDRUGCONTAINERID) AS RANK, COUNT(DSMDRUGCONTAINERID) OVER ( ORDER BY DSMDRUGCONTAINERID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING )  ");
                    //strQuery.Append(" AS TOTALROWCOUNT FROM DSMDRUGCONTAINER C WHERE C.DSMMASTERID IN (" + pstrID + ") AND  STATUS IN ('CREATED','SHIPPED')   ");

                    strQuery.Append(" SELECT  DSMDRUGCONTAINERID,CONTAINERIDNO,STATUS, RANK,TOTALROWCOUNT FROM (SELECT  DSMDRUGCONTAINERID,CONTAINERIDNO,STATUS, ROW_NUMBER()      ");
                    strQuery.Append(" OVER(ORDER BY DSMDRUGCONTAINERID) AS RANK, COUNT(DSMDRUGCONTAINERID) OVER ( ORDER BY DSMDRUGCONTAINERID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING )     ");
                    strQuery.Append(" AS TOTALROWCOUNT FROM (SELECT DISTINCT DSMDRUGCONTAINERID,CONTAINERIDNO,STATUS FROM DSMDRUGCONTAINER C left join DSMDRUGDISPATCH DP ON c.DSMDRUGDISPATCHID = DP.DSMDRUGDISPATCHID WHERE      ");
                    strQuery.Append(" (C.DSMMASTERID IN (" + pstrID + ") AND STATUS in ('CREATED')) or (C.DSMMASTERID IN (" + pstrID + ") AND STATUS in ('SHIPPED') and DP.DISPATCHCONFIRM =0))B  where 1=1 ");
                }

                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(" " + pstrAdditionalWhereCondition);
                strQuery.Append(" )A");
                strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" Order By Rank ASC ");
                dtblContainerList = objDBHelper.FillDataTable(strQuery.ToString());
                if (dtblContainerList != null && dtblContainerList.Rows.Count > 0)
                {
                    pintTotalRecords = Convert.ToInt32(dtblContainerList.Rows[0]["TOTALROWCOUNT"]);
                    dtblContainerList.Columns.Remove("TOTALROWCOUNT");
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return dtblContainerList;
        }
        public DataTable GetPopUpContainerListALL(int pstrFromPage, string pstrID, string pstrTrialName)
        {
            DataTable dtblContainerList = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            try
            {
                strQuery.Length = 0;
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                if (pstrFromPage == 3)
                {
                    //strQuery.Append(" SELECT  DSMDRUGCONTAINERID,CONTAINERIDNO,STATUS FROM DSMDRUGCONTAINER C WHERE C.DSMMASTERID IN (" + pstrID + ") AND  STATUS IN ('CREATED','SHIPPED')   ");
                    strQuery.Append(" SELECT DISTINCT DSMDRUGCONTAINERID,CONTAINERIDNO,STATUS FROM DSMDRUGCONTAINER C left join DSMDRUGDISPATCH DP ");
                    strQuery.Append(" ON c.DSMDRUGDISPATCHID = DP.DSMDRUGDISPATCHID WHERE   (C.DSMMASTERID IN (" + pstrID + ") AND STATUS in ('CREATED')) or (C.DSMMASTERID IN (" + pstrID + ") AND STATUS in ('SHIPPED') and DP.DISPATCHCONFIRM =0)");
                    strQuery.Append(" ORDER BY DSMDRUGCONTAINERID ");
                }
                else if (pstrFromPage == 1)
                {
                    strQuery.Append(" SELECT  DSMDrugContainerID,ContainerIDNO,STATUS FROM DSMDRUGCONTAINER where DSMDRUGDISPATCHID=" + pstrID);
                }
                dtblContainerList = objDBHelper.FillDataTable(strQuery.ToString());

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return dtblContainerList;
        }

        public DataTable GetAllocationContainerList(string pstrSiteID, string pstrTrialName, string pstrAdditionalWhereCondition, int pintStartNum, int pintEndNum, ref int pintTotalRecords, string pstrDrugAllocateID)
        {
            DataTable dtblContainerList = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            try
            {
                int iDrugAllocateID = 0;

                if (!string.IsNullOrEmpty(pstrDrugAllocateID))
                    iDrugAllocateID = Convert.ToInt32(pstrDrugAllocateID);
                strQuery.Length = 0;
                DBHelper objDBHelper = new DBHelper(pstrTrialName);

                strQuery.Append(" SELECT  DSMDRUGCONTAINERID,CONTAINERIDNO,STATUS, RANK,TOTALROWCOUNT FROM (SELECT  DSMDRUGCONTAINERID,CONTAINERIDNO,STATUS, ROW_NUMBER() OVER(ORDER BY DSMDRUGCONTAINERID) AS RANK, ");
                strQuery.Append(" COUNT(DSMDRUGCONTAINERID) OVER ( ORDER BY DSMDRUGCONTAINERID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING ) AS TOTALROWCOUNT FROM DSMDRUGCONTAINER ");
                strQuery.Append(" WHERE (STATUS IN ('INTACT') AND SITEID='" + pstrSiteID + "')");
                strQuery.Append(" OR (DSMDRUGCONTAINERID IN (SELECT ITEM FROM DBO.SPLITSTRING((SELECT  CASE ASSGCONTDISPENSED WHEN '1' THEN CONTAINERSALLOCATED WHEN '0' THEN CONTAINERSDISPENSED END  FROM DSMDRUGALLOCATION WHERE DSMDRUGALLOCATIONID=" + iDrugAllocateID + "),',')))");
                //strQuery.Append(" WHERE DSMDRUGALLOCATIONID=" + pstrID + "),','))");
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(" " + pstrAdditionalWhereCondition);
                strQuery.Append(" )A");
                strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" Order By Rank ASC ");
                dtblContainerList = objDBHelper.FillDataTable(strQuery.ToString());
                if (dtblContainerList != null && dtblContainerList.Rows.Count > 0)
                {
                    pintTotalRecords = Convert.ToInt32(dtblContainerList.Rows[0]["TOTALROWCOUNT"]);
                    dtblContainerList.Columns.Remove("TOTALROWCOUNT");
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return dtblContainerList;
        }
        public DataSet GetSiteReceiptDetails(string pstrTrialName, string pstrReceiptID)
        {
            DataSet dsDrugDispatchDetails = new DataSet();
            StringBuilder strQuery = new StringBuilder();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                strQuery.Append(" SELECT DSMDRUGRECEIPTACKID,DSMDRUGDISPATCHID,SHIPMENTNO,RECEIPTDATE,IMPTEMP,IMPCONDITION,NOOFDAMAGECONTAINER,DAMAGEREASON, ");
                strQuery.Append(" MODIFIEDDATE,MODIFIEDBY,EMAILIDS FROM DSMDRUGRECEIPTACK AS DRUGRECEIPTACK WHERE DSMDRUGRECEIPTACKID=" + pstrReceiptID);
                strQuery.Append(" SELECT ROW_NUMBER() OVER(ORDER BY DSMDRUGCONTAINERID ASC) AS SNO,DC.DSMDRUGCONTAINERID,CONTAINERIDNO as CONTAINERNUM  ");
                strQuery.Append(" FROM DSMDRUGCONTAINER DC INNER JOIN DSMDRUGRECEIPTACK DR ON DC.DSMDRUGDISPATCHID =DR.DSMDRUGDISPATCHID  ");
                strQuery.Append(" WHERE DSMDRUGRECEIPTACKID=" + pstrReceiptID + " AND STATUS='DAMAGED' ");

                dsDrugDispatchDetails = objDBHelper.FillDataSet(strQuery.ToString());

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return dsDrugDispatchDetails;

        }
        public Boolean SaveSiteReceipt(string pstrTrialName, string pstrSiteReceiptID, string pstrDispatchID, string pstrShipmentNo, string pstrRecAckDate, string pstrImpTemp,
                 string pstrShpmtIntactDamage, string pstrTtlContainersNo, //string pstrDamageReason, 
           string pstrLoginID, DataTable pldtContainersId, string pstrMailids)
        {
            DBHelper objDBHelper = null;
            StringBuilder lstrQuery = new StringBuilder();
            IDbConnection dconSaveSiteReceipt = null;
            IDbTransaction dtrSaveSiteReceipt = null;
            int iSiteReceiptID = 0;
            string strDateTime = TimeZoneUtility.GetUTC();
            string UserSubTimeStamp = string.Empty;
            if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                UserSubTimeStamp = " to_date('" + strDateTime + "','mm-dd-yyyy HH24:MI:SS') ";
            else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                UserSubTimeStamp = " convert(datetime,'" + strDateTime + "')";
            string strIntactcontainerids = string.Empty;
            string strIntactcontainerNums = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconSaveSiteReceipt = objDBHelper.GetConnObject();
                lstrQuery.Length = 0;
                dtrSaveSiteReceipt = dconSaveSiteReceipt.BeginTransaction();
                if (string.IsNullOrWhiteSpace(pstrSiteReceiptID))
                {
                    if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    {
                        lstrQuery.Append(" INSERT INTO DSMDRUGRECEIPTACK (DSMDRUGDISPATCHID,SHIPMENTNO,RECEIPTDATE,IMPTEMP,IMPCONDITION,NOOFDAMAGECONTAINER,MODIFIEDBY,MODIFIEDDATE,EMAILIDS) ");
                    lstrQuery.Append(" OUTPUT INSERTED.DSMDRUGRECEIPTACKID ");
                    lstrQuery.Append(" VALUES( ");
                    lstrQuery.Append(" '" + pstrDispatchID + "',");
                    lstrQuery.Append(" '" + pstrShipmentNo + "',");
                    lstrQuery.Append(" convert(datetime,'" + pstrRecAckDate + "'),");
                    lstrQuery.Append(" '" + pstrImpTemp + "',");
                    lstrQuery.Append(" '" + pstrShpmtIntactDamage + "',");
                    lstrQuery.Append(" '" + pstrTtlContainersNo + "',");
                    // lstrQuery.Append(" '" + pstrDamageReason + "',");
                    lstrQuery.Append(" '" + pstrLoginID + "',");
                        lstrQuery.Append(" " + UserSubTimeStamp + ",");
                        lstrQuery.Append(" '" + pstrMailids + "'");
                        lstrQuery.Append(" ) ");
                        iSiteReceiptID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt));

                        /*Audit Trial*/
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','SHIPMENTNO','','" + pstrShipmentNo + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "'),");
                        lstrQuery.Append(" ('DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','RECEIPTDATE','','" + pstrRecAckDate + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "'),");
                        lstrQuery.Append(" ('DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','IMPTEMP','','" + pstrImpTemp + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "'),");
                        lstrQuery.Append(" ('DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','IMPCONDITION','','" + pstrShpmtIntactDamage + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "'),");
                        lstrQuery.Append(" ('DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','NOOFDAMAGECONTAINER','','" + pstrTtlContainersNo + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "'),");
                        lstrQuery.Append(" ('DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','EMAILIDS','','" + pstrMailids + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "')");
                        //lstrQuery.Append(" ('DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','DAMAGEREASON','','" + pstrShipmentNo + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    {
                        lstrQuery.Append(" INSERT INTO DSMDRUGRECEIPTACK (DSMDRUGDISPATCHID,SHIPMENTNO,RECEIPTDATE,IMPTEMP,IMPCONDITION,NOOFDAMAGECONTAINER,MODIFIEDBY,MODIFIEDDATE,EMAILIDS) ");
                        lstrQuery.Append(" VALUES( ");
                        lstrQuery.Append(" '" + pstrDispatchID + "',");
                        lstrQuery.Append(" '" + pstrShipmentNo + "',");
                        lstrQuery.Append(" to_date('" + pstrRecAckDate + "','yyyy-mm-dd HH24:MI:SS'), ");
                        lstrQuery.Append(" '" + pstrImpTemp + "',");
                        lstrQuery.Append(" '" + pstrShpmtIntactDamage + "',");
                        lstrQuery.Append(" '" + pstrTtlContainersNo + "',");
                        lstrQuery.Append(" '" + pstrLoginID + "',");
                        lstrQuery.Append(" " + UserSubTimeStamp + ",");
                        lstrQuery.Append(" '" + pstrMailids + "'");
                    lstrQuery.Append(" ) ");
                    iSiteReceiptID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt));

                    /*Audit Trial*/
                    lstrQuery.Length = 0;
                    lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','SHIPMENTNO','','" + pstrShipmentNo + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','RECEIPTDATE','','" + pstrRecAckDate + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','IMPTEMP','','" + pstrImpTemp + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','IMPCONDITION','','" + pstrShpmtIntactDamage + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','NOOFDAMAGECONTAINER','','" + pstrTtlContainersNo + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','EMAILIDS','','" + pstrMailids + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "')");
                    objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);
                }
                }
                else
                {
                    iSiteReceiptID = Convert.ToInt32(pstrSiteReceiptID);
                    /*Audit Trial*/
                    if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    {
                    lstrQuery.Length = 0;
                    lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','SHIPMENTNO',SHIPMENTNO,'" + pstrShipmentNo + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "' FROM DSMDRUGRECEIPTACK where DSMDRUGRECEIPTACKID=" + pstrSiteReceiptID);
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','RECEIPTDATE',RECEIPTDATE,'" + pstrRecAckDate + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "' FROM DSMDRUGRECEIPTACK where DSMDRUGRECEIPTACKID=" + pstrSiteReceiptID);
                    lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','IMPTEMP',IMPTEMP,'" + pstrImpTemp + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "' FROM DSMDRUGRECEIPTACK where DSMDRUGRECEIPTACKID=" + pstrSiteReceiptID);
                    lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','IMPCONDITION',IMPCONDITION,'" + pstrShpmtIntactDamage + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "' FROM DSMDRUGRECEIPTACK where DSMDRUGRECEIPTACKID=" + pstrSiteReceiptID);
                    lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','NOOFDAMAGECONTAINER',NOOFDAMAGECONTAINER,'" + pstrTtlContainersNo + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "' FROM DSMDRUGRECEIPTACK where DSMDRUGRECEIPTACKID=" + pstrSiteReceiptID);
                    lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','EMAILIDS',EMAILIDS,'" + pstrMailids + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "' FROM DSMDRUGRECEIPTACK where DSMDRUGRECEIPTACKID=" + pstrSiteReceiptID);
                    //lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        //lstrQuery.Append(" 'DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','DAMAGEREASON',DAMAGEREASON,'" + pstrDamageReason + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "' FROM DSMDRUGRECEIPTACK where DSMDRUGRECEIPTACKID=" + pstrSiteReceiptID);
                    objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);

                    lstrQuery.Length = 0;
                    lstrQuery.Append(" UPDATE DSMDRUGRECEIPTACK SET ");
                    lstrQuery.Append(" DSMDRUGDISPATCHID='" + pstrDispatchID + "',");
                    lstrQuery.Append(" SHIPMENTNO='" + pstrShipmentNo + "',");
                        lstrQuery.Append(" RECEIPTDATE=convert(datetime,'" + pstrRecAckDate + "'),");
                    lstrQuery.Append(" IMPTEMP='" + pstrImpTemp + "',");
                    lstrQuery.Append(" IMPCONDITION='" + pstrShpmtIntactDamage + "',");
                    lstrQuery.Append(" NOOFDAMAGECONTAINER='" + pstrTtlContainersNo + "',");
                    lstrQuery.Append(" MODIFIEDBY='" + pstrLoginID + "',");
                        lstrQuery.Append(" MODIFIEDDATE=" + UserSubTimeStamp + ",");
                        lstrQuery.Append(" EMAILIDS='" + pstrMailids + "'");
                    lstrQuery.Append(" WHERE DSMDRUGRECEIPTACKID=");
                    lstrQuery.Append(pstrSiteReceiptID);
                    objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    {
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','SHIPMENTNO',SHIPMENTNO,'" + pstrShipmentNo + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "' FROM DSMDRUGRECEIPTACK where DSMDRUGRECEIPTACKID=" + pstrSiteReceiptID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','RECEIPTDATE',RECEIPTDATE,'" + pstrRecAckDate + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "' FROM DSMDRUGRECEIPTACK where DSMDRUGRECEIPTACKID=" + pstrSiteReceiptID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);

                        lstrQuery.Length = 0; 
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','IMPTEMP',IMPTEMP,'" + pstrImpTemp + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "' FROM DSMDRUGRECEIPTACK where DSMDRUGRECEIPTACKID=" + pstrSiteReceiptID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);

                        lstrQuery.Length = 0; 
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','IMPCONDITION',IMPCONDITION,'" + pstrShpmtIntactDamage + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "' FROM DSMDRUGRECEIPTACK where DSMDRUGRECEIPTACKID=" + pstrSiteReceiptID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);

                        lstrQuery.Length = 0; 
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','NOOFDAMAGECONTAINER',NOOFDAMAGECONTAINER,'" + pstrTtlContainersNo + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "' FROM DSMDRUGRECEIPTACK where DSMDRUGRECEIPTACKID=" + pstrSiteReceiptID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);

                        lstrQuery.Length = 0; 
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) SELECT ");
                        lstrQuery.Append(" 'DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','EMAILIDS',EMAILIDS,'" + pstrMailids + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "' FROM DSMDRUGRECEIPTACK where DSMDRUGRECEIPTACKID=" + pstrSiteReceiptID);                       
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);

                        lstrQuery.Length = 0;
                        lstrQuery.Append(" UPDATE DSMDRUGRECEIPTACK SET ");
                        lstrQuery.Append(" DSMDRUGDISPATCHID='" + pstrDispatchID + "',");
                        lstrQuery.Append(" SHIPMENTNO='" + pstrShipmentNo + "',");
                        lstrQuery.Append(" RECEIPTDATE= to_date('" + pstrRecAckDate + "','yyyy-mm-dd HH24:MI:SS') ,");
                        lstrQuery.Append(" IMPTEMP='" + pstrImpTemp + "',");
                        lstrQuery.Append(" IMPCONDITION='" + pstrShpmtIntactDamage + "',");
                        lstrQuery.Append(" NOOFDAMAGECONTAINER='" + pstrTtlContainersNo + "',");
                        lstrQuery.Append(" MODIFIEDBY='" + pstrLoginID + "',");
                        lstrQuery.Append(" MODIFIEDDATE=" + UserSubTimeStamp + ",");
                        lstrQuery.Append(" EMAILIDS='" + pstrMailids + "'");
                        lstrQuery.Append(" WHERE DSMDRUGRECEIPTACKID=");
                        lstrQuery.Append(pstrSiteReceiptID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);
                    }

                }
                if (iSiteReceiptID > 0)
                {
                    foreach (DataRow dr in pldtContainersId.Rows)
                    {
                        if (!string.IsNullOrWhiteSpace(dr[0].ToString()))
                        {
                            strIntactcontainerNums = strIntactcontainerNums + dr[0].ToString() + ",";
                            strIntactcontainerids = strIntactcontainerids + dr[1].ToString() + ",";
                            lstrQuery.Length = 0;
                            lstrQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                            lstrQuery.Append(" STATUS='DAMAGED',");
                            lstrQuery.Append(" MODIFIEDBY='" + pstrLoginID + "',");
                            lstrQuery.Append(" MODIFIEDDATE=" + UserSubTimeStamp + "");
                            lstrQuery.Append(" WHERE DSMDRUGCONTAINERID=");
                            lstrQuery.Append(dr[1].ToString());
                            objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);
                        }
                    }
                    strIntactcontainerids = strIntactcontainerids.TrimEnd(',');
                    strIntactcontainerNums = strIntactcontainerNums.TrimEnd(',');
                    if (pstrShpmtIntactDamage.Equals("INTACT"))
                    {
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                        lstrQuery.Append(" STATUS='INTACT',");
                        lstrQuery.Append(" MODIFIEDBY='" + pstrLoginID + "',");
                        lstrQuery.Append(" MODIFIEDDATE=" + UserSubTimeStamp + "");
                        lstrQuery.Append(" WHERE STATUS NOT IN ('ALLOCATED','DISPENSED','NOTUSED') AND DSMDRUGDISPATCHID=");
                        lstrQuery.Append(pstrDispatchID);
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);

                        /*Audit Trial*/
                        lstrQuery.Length = 0;
                        lstrQuery.Append("SELECT TOP 1 NEWVALUE FROM DSMAUDITTRIAL  WHERE ACTIONTYPE='DSMDRUGRECEIPTACK' AND FIELD='DAMAGEDCONTAINERS' AND ACTIONID='" + iSiteReceiptID + "' ORDER BY DSMAUDITTRIALID DESC");
                        object objOldValue = objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);
                        if (objOldValue == null)
                            objOldValue = string.Empty;
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) OUTPUT INSERTED.DSMAUDITTRIALID VALUES ");
                        lstrQuery.Append(" ('DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','DAMAGEDCONTAINERS','" + objOldValue.ToString() + "','" + strIntactcontainerNums + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);
                        lstrQuery.Length = 0;
                    }

                    if (strIntactcontainerids.Length > 0)
                    {
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                        lstrQuery.Append(" STATUS='INTACT',");
                        lstrQuery.Append(" MODIFIEDBY='" + pstrLoginID + "',");
                        lstrQuery.Append(" MODIFIEDDATE=" + UserSubTimeStamp + "");
                        lstrQuery.Append(" WHERE STATUS NOT IN ('ALLOCATED','DISPENSED','NOTUSED') AND DSMDRUGDISPATCHID=");
                        lstrQuery.Append(pstrDispatchID);
                        lstrQuery.Append(" AND DSMDRUGCONTAINERID NOT IN (");
                        lstrQuery.Append(strIntactcontainerids);
                        lstrQuery.Append(" )");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);

                        /*Audit Trial*/
                        lstrQuery.Length = 0;
                        lstrQuery.Append("SELECT NEWVALUE FROM DSMAUDITTRIAL  WHERE ACTIONTYPE='DSMDRUGRECEIPTACK' AND FIELD='DAMAGEDCONTAINERS' AND ACTIONID='" + iSiteReceiptID + "' ORDER BY DSMAUDITTRIALID DESC");
                        object objOldValue = objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);
                        if (objOldValue == null)
                            objOldValue = string.Empty;
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" INSERT INTO DSMAUDITTRIAL (ACTIONTYPE,ACTIONID,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY) VALUES ");
                        lstrQuery.Append(" ('DSMDRUGRECEIPTACK','" + iSiteReceiptID + "','DAMAGEDCONTAINERS','" + objOldValue.ToString() + "','" + strIntactcontainerNums + "'," + UserSubTimeStamp + ",'" + pstrLoginID + "')");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveSiteReceipt);
                        lstrQuery.Length = 0;
                    }
                }
                dtrSaveSiteReceipt.Commit();
            }
            catch (Exception)
            {
                dtrSaveSiteReceipt.Rollback();
                return false;
                throw;
            }
            finally
            {
                if (dtrSaveSiteReceipt != null)
                    dtrSaveSiteReceipt.Dispose();
                if (objDBHelper != null)
                {
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
            }

            return true;
        }
        public DataTable GetDSMAuditTrialList(string pstrAction, string pstrActionID, string pstrTrialName, string pstrAdditionalWhereCondition, int pintStartNum, int pintEndNum, ref int pintTotalRecords)
        {
            DataTable dtblContainerList = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            try
            {

                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                strQuery.Append(" SELECT  SNO,FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY ,TOTALROWCOUNT FROM");
                strQuery.Append(" (SELECT  FIELD,OLDVALUE,NEWVALUE,MODIFIEDDATE,MODIFIEDBY , ROW_NUMBER() OVER(ORDER BY FIELD ASC) AS SNO,");
                strQuery.Append(" COUNT(DSMAUDITTRIALID) OVER ( ORDER BY DSMAUDITTRIALID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING ) AS TOTALROWCOUNT ");
                strQuery.Append(" FROM DSMAUDITTRIAL ");
                if (pstrAdditionalWhereCondition.Length > 0)
                    strQuery.Append(pstrAdditionalWhereCondition + " AND ");
                else
                    strQuery.Append(" WHERE ");
                strQuery.Append(" ACTIONTYPE='" + pstrAction + "' AND ACTIONID= " + pstrActionID);
                strQuery.Append(" )A");
                strQuery.Append(" WHERE SNO BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" Order By SNO ASC ");
                dtblContainerList = objDBHelper.FillDataTable(strQuery.ToString());
                if (dtblContainerList != null && dtblContainerList.Rows.Count > 0)
                {
                    pintTotalRecords = Convert.ToInt32(dtblContainerList.Rows[0]["TOTALROWCOUNT"]);
                    dtblContainerList.Columns.Remove("TOTALROWCOUNT");
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return dtblContainerList;
        }
        public string[] RandomizeContainers(string pstrTrialName, string pstrSiteID, int iNoOfContainersToAllocate, ref string strErrorMessage)
        {
            string[] strRandomizedContainers = new string[2];
            int iidx = -1; int iTotalRandCount = 0;
            DataTable dtToRanContainLis = GetContainersToRandm(pstrTrialName, pstrSiteID);
            DataTable dtToRanContainCount = GetContainersCountToRandm(pstrTrialName, pstrSiteID);
            if (dtToRanContainLis.Rows.Count < iNoOfContainersToAllocate)
            {
                strErrorMessage = "No containers available to allocate.";
            }
            else
            {
                int intMaxValue = 0;
                foreach (DataRow dr in dtToRanContainCount.Rows)
                {
                    intMaxValue = intMaxValue + Convert.ToInt16(dr["CHECKCOUNT"]);
                    if (intMaxValue >= iNoOfContainersToAllocate)
                        break;
                }
                while (iTotalRandCount < iNoOfContainersToAllocate)
                {
                    iidx = GetRandomContainerSamplingIndex(pstrTrialName, intMaxValue);
                    dtToRanContainLis.Rows[iidx]["STATUS"] = "ALLOCATED";
                    iTotalRandCount = (dtToRanContainLis.Select("STATUS = 'ALLOCATED'")).Length;
                }

                if (dtToRanContainLis.Rows.Count > 0)
                {
                    var rowColl = dtToRanContainLis.AsEnumerable();
                    strRandomizedContainers[0] = String.Join(",", (from r in rowColl where r.Field<string>("STATUS") == "ALLOCATED" select r.Field<int>("DSMDRUGCONTAINERID").ToString()));
                    strRandomizedContainers[1] = String.Join(",", (from r in rowColl where r.Field<string>("STATUS") == "ALLOCATED" select r.Field<string>("CONTAINERIDNO").ToString()));
                }
                strErrorMessage = string.Empty;
            }
            return strRandomizedContainers;
        }
        internal int GetRandomContainerSamplingIndex(string pstrTrialNm, int pintMaxValue)
        {
            try
            {
                Random rand1 = new Random((int)DateTime.Now.Ticks & 0x0000FFFF);
                int lintTreatmentID = rand1.Next(0, pintMaxValue);
                return lintTreatmentID;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialNm, ex);
            }
            return -1;
        }
        internal int GetRandomContainerSamplingIndex(string pstrTrialNm, ref DataTable dtToRanContainLis)
        {
            try
            {
                Random rand1 = new Random((int)DateTime.Now.Ticks & 0x0000FFFF);
                int lintTreatmentID = rand1.Next(0, dtToRanContainLis.Rows.Count);
                return lintTreatmentID;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialNm, ex);
            }
            return -1;
        }
        public DataTable GetContainersToRandm(string pstrTrialName, string pstrSiteID)
        {
            DataTable dtblContainerList = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            strQuery.Length = 0;
            strQuery.Append(" SELECT  DSMDRUGCONTAINERID,CONTAINERIDNO,STATUS,isNULL(EXPIRYDATE,RETESTDATE) AS CHECKDATE");
            strQuery.Append(" FROM DSMDRUGCONTAINER WHERE STATUS='INTACT' AND SITEID='" + pstrSiteID + "'");
            strQuery.Append(" AND DATEDIFF(month, getdate(), isNULL(EXPIRYDATE,RETESTDATE))>=1  order by CHECKDATE");
            dtblContainerList = objDBHelper.FillDataTable(strQuery.ToString());
            return dtblContainerList;
        }
        public DataTable GetContainersCountToRandm(string pstrTrialName, string pstrSiteID)
        {
            DataTable dtblContainerList = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            strQuery.Length = 0;
            strQuery.Append(" select isNULL(EXPIRYDATE,RETESTDATE)  as CHECKDATE,count(isNULL(EXPIRYDATE,RETESTDATE))  as CHECKCOUNT from DSMDRUGCONTAINER ");
            strQuery.Append("  WHERE STATUS='INTACT' AND SITEID='" + pstrSiteID + "'");
            strQuery.Append(" AND DATEDIFF(month, getdate(), isNULL(EXPIRYDATE,RETESTDATE))>=1 ");
            strQuery.Append(" group by isNULL(EXPIRYDATE,RETESTDATE) order by CHECKDATE");

            dtblContainerList = objDBHelper.FillDataTable(strQuery.ToString());
            return dtblContainerList;
        }
        public DataTable GetSubjectsForDSM(string pstrTrialName)
        {
            DataTable dtblSubjects = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            strQuery.Length = 0;
            strQuery.Append(" SELECT CRFDATA.SUBJECTID,RNDMSUBJECTLIST.CRFOBJECTID FROM RNDMSUBJECTLIST ");
            strQuery.Append(" INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = RNDMSUBJECTLIST.CRFOBJECTID ");
            strQuery.Append(" INNER JOIN RNDMPLAN ON RNDMSUBJECTLIST.RNDMID = RNDMPLAN.RNDMID ");
            strQuery.Append(" WHERE upper(RNDMPLAN.STATUS)=upper('RANDOMIZED')");
            dtblSubjects = objDBHelper.FillDataTable(strQuery.ToString());
            return dtblSubjects;
        }

        public DataTable GetDrugAllocationList(string pstrTrialName, string pstrAdditionalWhereCondition, int pintStartNum, int pintEndNum, ref int pintTotalRecords)
        {
            DataTable dtblSubjects = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            strQuery.Length = 0;
            strQuery.Append(" SELECT CRFOBJECTID,SITEID,SUBJECTID,CURRENTVISITID,CURRENTVISIT,PREVIOUSVISITID,PREVIOUSVISIT,RANK,TOTALROWCOUNT from ( ");
            strQuery.Append(" SELECT CD.CRFOBJECTID as CRFOBJECTID,SITEID,SUBJECTID,CV.VISITID AS CURRENTVISITID,CV.VISITNAME AS CURRENTVISIT,PV.VISITID AS PREVIOUSVISITID,PV.VISITNAME AS PREVIOUSVISIT, ");
            strQuery.Append(" ROW_NUMBER() OVER(ORDER BY SUBJECTID) AS RANK,COUNT(SUBJECTID) OVER ( ORDER BY SUBJECTID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING ) AS TOTALROWCOUNT ");
            strQuery.Append(" FROM CRFDATA CD INNER JOIN RNDMSUBJECTLIST ON CD.CRFOBJECTID = RNDMSUBJECTLIST.CRFOBJECTID  ");
            strQuery.Append(" INNER JOIN RNDMPLAN ON RNDMSUBJECTLIST.RNDMID = RNDMPLAN.RNDMID AND UPPER(RNDMPLAN.STATUS)=UPPER('RANDOMIZED') ");
            strQuery.Append(" INNER JOIN CRFVISITS CV ON CD.CRFOBJECTID = CV.CRFOBJECTID ");
            strQuery.Append(" AND CV.VISITORDER = (SELECT TOP 1 (VISITORDER) FROM CRFVISITS WHERE CRFOBJECTID=CD.CRFOBJECTID  AND STATUS NOT IN ('C','A','H'))  ");
            strQuery.Append(" LEFT JOIN CRFVISITS PV ON CD.CRFOBJECTID = PV.CRFOBJECTID ");
            strQuery.Append(" AND PV.VISITORDER = (SELECT TOP 1 (VISITORDER-1) FROM CRFVISITS WHERE CRFOBJECTID=CD.CRFOBJECTID  AND STATUS NOT IN ('C','A','H'))  ");
            strQuery.Append(" AND  CV.VISITTYPE NOT IN (2,3,4) AND  PV.VISITTYPE NOT IN (2,3,4) ");
            if (pstrAdditionalWhereCondition.Length > 0)
                strQuery.Append(pstrAdditionalWhereCondition);
            strQuery.Append(" )A ");
            strQuery.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
            strQuery.Append(" Order By Rank ASC ");
            dtblSubjects = objDBHelper.FillDataTable(strQuery.ToString());
            pintTotalRecords = dtblSubjects.Rows.Count;
            return dtblSubjects;
        }


        public DataSet GetDrugDispensionDetails(string pstrTrialName, string pstrCRFObjectID, int piVisitID, string pstrLoginID, ref int iDSMDrugAllocationID)
        {
            DataSet dsDrugAlloc = new DataSet(); DataTable dtblDrugAllocPrev = new DataTable("DrugAllocPrev");
            DataTable dtblDrugAllocCont = new DataTable("DrugAllocCont");
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            iDSMDrugAllocationID = 0;
            strQuery.Length = 0;
            strQuery.Append(" SELECT TOP 1 DSMDRUGALLOCATIONID,CAPSULESNEEDED,CAPSULESGIVEN,CAPSULESREMAINING,CAPSULESPERCONTAINER, ");
            strQuery.Append(" (SELECT  CAST(B.CONTAINERIDNO AS NVARCHAR)+ ','FROM DSMDRUGCONTAINER B WHERE  CAST(DSMDRUGCONTAINERID AS NVARCHAR) IN ");
            strQuery.Append(" (SELECT ITEM FROM DBO.SPLITSTRING((CONTAINERSALLOCATED),',') )FOR XML PATH('') ) AS CONTAINERSALLOCATED,CONTAINERSALLOCATED as CONTAINERIDSALLOCATED, ");
            strQuery.Append(" (SELECT  CAST(B.CONTAINERIDNO AS NVARCHAR)+ ','FROM DSMDRUGCONTAINER B WHERE  CAST(DSMDRUGCONTAINERID AS NVARCHAR)");
            strQuery.Append(" IN ( SELECT ITEM FROM DBO.SPLITSTRING((CONTAINERSDISPENSED),',') )FOR XML PATH('') ) AS CONTAINERSDISPENSED,CONTAINERSDISPENSED as CONTAINERIDSDISPENSED, ");
            strQuery.Append(" NOOFCONTAINERSALLOCATED,NOOFCONTAINERSDISPENSED,ASSGCONTDISPENSED ");
            strQuery.Append(" FROM DSMDRUGALLOCATION DSM  WHERE DSM.CRFOBJECTID='" + pstrCRFObjectID + "' AND DSM.VISITID=" + piVisitID + " order by DSMDRUGALLOCATIONID desc");
            dtblDrugAllocPrev = objDBHelper.FillDataTable(strQuery.ToString());

            if (dtblDrugAllocPrev != null && dtblDrugAllocPrev.Rows.Count > 0)
            {
                iDSMDrugAllocationID = dtblDrugAllocPrev.Rows[0][0] == DBNull.Value ? 0 : Convert.ToInt32(dtblDrugAllocPrev.Rows[0][0]);
                strQuery.Length = 0;
                strQuery.Append("  SELECT DSMDRUGCONTAINERID,CONTAINERIDNO,STATUS,ISNULL(REMAININGCAP,'') as REMAININGCAP FROM DSMDRUGCONTAINER");
                strQuery.Append(" WHERE CAST(DSMDRUGCONTAINERID AS NVARCHAR) IN ");
                strQuery.Append(" (SELECT ITEM FROM DBO.SPLITSTRING((SELECT ");
                strQuery.Append(" CASE ASSGCONTDISPENSED WHEN '1' THEN CONTAINERSALLOCATED WHEN '0' THEN CONTAINERSDISPENSED END");
                strQuery.Append(" FROM DSMDRUGALLOCATION WHERE DSMDRUGALLOCATIONID=" + iDSMDrugAllocationID + "),',') )");

                dtblDrugAllocCont = objDBHelper.FillDataTable(strQuery.ToString());
            }
            dsDrugAlloc.Tables.Add(dtblDrugAllocPrev); dsDrugAlloc.Tables[0].TableName = "DrugAllocPrev";
            dsDrugAlloc.Tables.Add(dtblDrugAllocCont); dsDrugAlloc.Tables[1].TableName = "DrugAllocCont";

            return dsDrugAlloc;
        }
        public DataSet GetDrugAllocationDetails(string pstrTrialName, string pstrCRFObjectID, int piVisitID, string pstrLoginID, ref int iDSMDrugAllocationID)
        {
            DataSet dsDrugAlloc = new DataSet(); DataTable dtblDrugAllocPrev = new DataTable("DrugAllocPrev"); DataTable dtblDrugAllocCurrent = new DataTable("DrugAllocCurrent");
            StringBuilder strQuery = new StringBuilder();
            string strDateTime = TimeZoneUtility.GetUTC();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            strQuery.Length = 0;
            iDSMDrugAllocationID = 0;


            strQuery.Length = 0;
            strQuery.Append(" SELECT DSMDRUGALLOCATIONID,CAPSULESNEEDED,CAPSULESGIVEN,CAPSULESREMAINING,CAPSULESPERCONTAINER, ");
            strQuery.Append(" (SELECT  CAST(B.CONTAINERIDNO AS NVARCHAR)+ ','FROM DSMDRUGCONTAINER B WHERE  CAST(DSMDRUGCONTAINERID AS NVARCHAR) IN ");
            strQuery.Append(" (SELECT ITEM FROM DBO.SPLITSTRING((CONTAINERSALLOCATED),',') )FOR XML PATH('') ) AS CONTAINERSALLOCATED,CONTAINERSALLOCATED as CONTAINERIDSALLOCATED, ");
            strQuery.Append(" (SELECT  CAST(B.CONTAINERIDNO AS NVARCHAR)+ ','FROM DSMDRUGCONTAINER B WHERE  CAST(DSMDRUGCONTAINERID AS NVARCHAR)");
            strQuery.Append(" IN ( SELECT ITEM FROM DBO.SPLITSTRING((CONTAINERSDISPENSED),',') )FOR XML PATH('') ) AS CONTAINERSDISPENSED,CONTAINERSDISPENSED as CONTAINERIDSDISPENSED, ");
            strQuery.Append(" NOOFCONTAINERSALLOCATED,NOOFCONTAINERSDISPENSED,ASSGCONTDISPENSED,DISPENSEREMARKS,ISPARTIALDISPENSE,PARTIALDISPENSEREMARKS ");
            strQuery.Append(" FROM DSMDRUGALLOCATION DSM  WHERE DSM.CRFOBJECTID='" + pstrCRFObjectID + "' AND DSM.VISITID=" + piVisitID);
            dtblDrugAllocCurrent = objDBHelper.FillDataTable(strQuery.ToString());
            if (dtblDrugAllocCurrent != null && dtblDrugAllocCurrent.Rows.Count > 0)
                iDSMDrugAllocationID = dtblDrugAllocCurrent.Rows[0][0] == DBNull.Value ? 0 : Convert.ToInt32(dtblDrugAllocCurrent.Rows[0][0]);

            strQuery.Length = 0;
            strQuery.Append(" SELECT DSMDRUGALLOCATIONID,CAPSULESNEEDED,CAPSULESREMAINING,CAPSULESPERCONTAINER FROM DSMDRUGALLOCATION DSM  WHERE DSM.CRFOBJECTID='" + pstrCRFObjectID + "' AND DSM.VISITID=" + (piVisitID - 1));
            dtblDrugAllocPrev = objDBHelper.FillDataTable(strQuery.ToString());

            dsDrugAlloc.Tables.Add(dtblDrugAllocCurrent); dsDrugAlloc.Tables[0].TableName = "DrugAllocCurrent";
            dsDrugAlloc.Tables.Add(dtblDrugAllocPrev); dsDrugAlloc.Tables[1].TableName = "DrugAllocPrev";

            return dsDrugAlloc;
        }
        public DataTable GetCurrentVisitDetails(string pstrTrialName, string pstrCRFObjectID)
        {
            DataTable dtVisit = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            strQuery.Length = 0;
            strQuery.Append(" SELECT VISITID,VISITNAME,VISITORDER FROM CRFVISITS WHERE CRFOBJECTID=" + pstrCRFObjectID + " AND  VISITORDER = (SELECT top 1 (VISITORDER) FROM CRFVISITS ");
            strQuery.Append(" WHERE CRFOBJECTID=" + pstrCRFObjectID + "  AND STATUS NOT IN ('C','A','H')) AND   VISITTYPE NOT IN (2,3,4)");

            dtVisit = objDBHelper.FillDataTable(strQuery.ToString());
            return dtVisit;
        }
        public DataTable GetPreviousVisitDetails(string pstrTrialName, string pstrCRFObjectID)
        {
            DataTable dtVisit = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            strQuery.Length = 0;
            strQuery.Append(" SELECT VISITID,VISITNAME,VISITORDER FROM CRFVISITS WHERE CRFOBJECTID=" + pstrCRFObjectID + " AND  VISITORDER = (SELECT top 1 (VISITORDER-1) FROM CRFVISITS ");
            strQuery.Append(" WHERE CRFOBJECTID=" + pstrCRFObjectID + "  AND VISITTYPE NOT IN (2,3,4) AND VISITID =(");
            strQuery.Append(" SELECT VISITID FROM CRFVISITS WHERE CRFOBJECTID=" + pstrCRFObjectID + " AND  VISITORDER = (SELECT top 1 (VISITORDER) FROM CRFVISITS ");
            strQuery.Append(" WHERE CRFOBJECTID=" + pstrCRFObjectID + "  AND STATUS NOT IN ('C','A','H')) AND   VISITTYPE NOT IN (2,3,4) ))");

            dtVisit = objDBHelper.FillDataTable(strQuery.ToString());
            return dtVisit;
        }
        public DataTable GetSubjectSiteDetails(string pstrTrialName, string pstrCRFObjectID)
        {
            DataTable dtSite = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            strQuery.Length = 0;
            strQuery.Append(" SELECT CRFOBJECTID,SITEID FROM CRFDATA ");
            strQuery.Append(" WHERE CRFOBJECTID=" + pstrCRFObjectID);

            dtSite = objDBHelper.FillDataTable(strQuery.ToString());
            return dtSite;
        }
        public void GetCRFObjectId(string pstrTrialName, string pstrSubjectId, ref string pstrCRFObjectId)
        {
            DBHelper objDBHelper = null;
            string strQuery = string.Empty;

            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strQuery = "SELECT CRFOBJECTID FROM CRFDATA WHERE SUBJECTID = '" + pstrSubjectId + "' OR SCREENINGID = '" + pstrSubjectId + "'";
                pstrCRFObjectId = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));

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
        public Boolean UpdateDrugAllocation(string pstrTrialName, int piDSMDrugAllocationID, int piCapsulesNeededCV, int piCapsulesGivenCV, int piCapsulesRemainingCV, string pstrContNumsAllctCV, string pstrTtlContNoAllctCV,
                     int piAssgContanDispensed, string pstrContainersDispensed, int piNoContainersDispensed, string pstrDispenseRemarks, int piPartialDispense, string pstrPartialRemarks, string pstrLoginID)
        {
            DBHelper objDBHelper = null;
            StringBuilder lstrQuery = new StringBuilder();
            IDbConnection dconSaveDrugAllocat = null;
            IDbTransaction dtrSaveDrugAllocat = null;
            string strDateTime = TimeZoneUtility.GetUTC();
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconSaveDrugAllocat = objDBHelper.GetConnObject();
                lstrQuery.Length = 0;
                dtrSaveDrugAllocat = dconSaveDrugAllocat.BeginTransaction();
                if (piDSMDrugAllocationID > 0)
                {
                    lstrQuery.Length = 0;
                    lstrQuery.Append(" UPDATE DSMDRUGALLOCATION SET ");
                    lstrQuery.Append(" CAPSULESNEEDED='" + piCapsulesNeededCV + "',");
                    lstrQuery.Append(" CAPSULESGIVEN='" + piCapsulesGivenCV + "',");
                    lstrQuery.Append(" CAPSULESREMAINING='" + piCapsulesRemainingCV + "',");
                    lstrQuery.Append(" CONTAINERSALLOCATED='" + pstrContNumsAllctCV + "',");
                    lstrQuery.Append(" NOOFCONTAINERSALLOCATED='" + pstrTtlContNoAllctCV + "',");
                    lstrQuery.Append(" CONTAINERSDISPENSED='" + pstrContainersDispensed + "',");
                    lstrQuery.Append(" NOOFCONTAINERSDISPENSED='" + piNoContainersDispensed + "',");
                    lstrQuery.Append(" ASSGCONTDISPENSED='" + piAssgContanDispensed + "',");
                    lstrQuery.Append(" DISPENSEREMARKS='" + pstrDispenseRemarks + "',");
                    lstrQuery.Append(" ISPARTIALDISPENSE='" + piPartialDispense + "',");
                    lstrQuery.Append(" PARTIALDISPENSEREMARKS='" + pstrPartialRemarks + "',");
                    lstrQuery.Append(" MODIFIEDBY='" + pstrLoginID + "',");
                    lstrQuery.Append(" MODIFIEDDATE='" + strDateTime + "'");
                    lstrQuery.Append(" WHERE DSMDRUGALLOCATIONID=");
                    lstrQuery.Append(piDSMDrugAllocationID);
                    objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugAllocat);

                    if (!string.IsNullOrEmpty(pstrContainersDispensed))
                    {
                        if (!string.IsNullOrEmpty(pstrContNumsAllctCV))
                        {
                            lstrQuery.Length = 0;
                            lstrQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                            lstrQuery.Append(" STATUS='INTACT',");
                            lstrQuery.Append(" MODIFIEDBY='" + pstrLoginID + "',");
                            lstrQuery.Append(" MODIFIEDDATE='" + strDateTime + "'");
                            lstrQuery.Append(" WHERE DSMDRUGCONTAINERID IN (");
                            lstrQuery.Append(pstrContNumsAllctCV);
                            lstrQuery.Append(" )");
                            objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugAllocat);
                        }
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                        lstrQuery.Append(" STATUS='ALLOCATED',");
                        lstrQuery.Append(" MODIFIEDBY='" + pstrLoginID + "',");
                        lstrQuery.Append(" MODIFIEDDATE='" + strDateTime + "'");
                        lstrQuery.Append(" WHERE DSMDRUGCONTAINERID IN (");
                        lstrQuery.Append(pstrContainersDispensed);
                        lstrQuery.Append(" )");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugAllocat);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(pstrContNumsAllctCV))
                        {
                            lstrQuery.Length = 0;
                            lstrQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                            lstrQuery.Append(" STATUS='ALLOCATED',");
                            lstrQuery.Append(" MODIFIEDBY='" + pstrLoginID + "',");
                            lstrQuery.Append(" MODIFIEDDATE='" + strDateTime + "'");
                            lstrQuery.Append(" WHERE DSMDRUGCONTAINERID IN (");
                            lstrQuery.Append(pstrContNumsAllctCV);
                            lstrQuery.Append(" )");
                            objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugAllocat);
                        }
                    }
                    /*   strQuery.Length = 0;
                       lstrQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                       lstrQuery.Append(" STATUS='DISPENSED',");
                       lstrQuery.Append(" MODIFIEDBY='" + pstrLoginID + "',");
                       lstrQuery.Append(" MODIFIEDDATE='" + strDateTime + "'");
                       lstrQuery.Append(" WHERE DSMDRUGCONTAINERID IN (");
                       lstrQuery.Append(pstrContainersDispensed);
                       lstrQuery.Append(" )");
                       objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugAllocat);*/

                }
                dtrSaveDrugAllocat.Commit();
            }
            catch (Exception)
            {
                dtrSaveDrugAllocat.Rollback();
                return false;
                throw;
            }
            finally
            {
                if (dtrSaveDrugAllocat != null)
                    dtrSaveDrugAllocat.Dispose();
                if (objDBHelper != null)
                {
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
            }

            return true;
        }

        public Boolean SaveDrugAllocation(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, int piCapsulesNeededCV, int piCapsulesGivenCV, int piCapsulesRemainingCV, string pstrContNumsAllctCV, string pstrTtlContNoAllctCV,
                  int piAssgContanDispensed, string pstrContainersDispensed, int piNoContainersDispensed, string pstrDispenseRemarks, int piPartialDispense, string pstrPartialRemarks, string pstrLoginID, int iCapsulesPerContainer)
        {
            DBHelper objDBHelper = null;
            StringBuilder lstrQuery = new StringBuilder();
            IDbConnection dconSaveDrugAllocat = null;
            IDbTransaction dtrSaveDrugAllocat = null;
            string strDateTime = TimeZoneUtility.GetUTC();
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconSaveDrugAllocat = objDBHelper.GetConnObject();
                lstrQuery.Length = 0;
                dtrSaveDrugAllocat = dconSaveDrugAllocat.BeginTransaction();

                lstrQuery.Length = 0;
                lstrQuery.Append(" INSERT INTO DSMDRUGALLOCATION (CRFOBJECTID,VISITID,VISITORDER,CAPSULESNEEDED,CAPSULESGIVEN,CAPSULESREMAINING,CONTAINERSALLOCATED,NOOFCONTAINERSALLOCATED,");
                lstrQuery.Append(" ASSGCONTDISPENSED,CONTAINERSDISPENSED,NOOFCONTAINERSDISPENSED,DISPENSEREMARKS,ISPARTIALDISPENSE,PARTIALDISPENSEREMARKS,MODIFIEDDATE,MODIFIEDBY,CAPSULESPERCONTAINER) SELECT ");
                lstrQuery.Append("'" + pstrCRFObjectID + "','" + pstrVisitID + "',VISITORDER,'" + piCapsulesNeededCV + "','" + piCapsulesGivenCV + "','" + piCapsulesRemainingCV + "','" + pstrContNumsAllctCV + "','");
                lstrQuery.Append(pstrTtlContNoAllctCV + "','" + piAssgContanDispensed + "','" + pstrContainersDispensed + "','" + piNoContainersDispensed + "','");
                lstrQuery.Append(pstrDispenseRemarks + "','" + piPartialDispense + "','" + pstrPartialRemarks + "','" + strDateTime + "','" + pstrLoginID + "','" + iCapsulesPerContainer + "'");
                lstrQuery.Append(" FROM CRFVISITS where CRFOBJECTID=" + pstrCRFObjectID + " and VISITID=" + pstrVisitID);
                objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugAllocat);


                if (!string.IsNullOrEmpty(pstrContainersDispensed))
                {
                    if (!string.IsNullOrEmpty(pstrContNumsAllctCV))
                    {
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                        lstrQuery.Append(" STATUS='INTACT',");
                        lstrQuery.Append(" MODIFIEDBY='" + pstrLoginID + "',");
                        lstrQuery.Append(" MODIFIEDDATE='" + strDateTime + "'");
                        lstrQuery.Append(" WHERE DSMDRUGCONTAINERID IN (");
                        lstrQuery.Append(pstrContNumsAllctCV);
                        lstrQuery.Append(" )");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugAllocat);
                    }
                    lstrQuery.Length = 0;
                    lstrQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                    lstrQuery.Append(" STATUS='ALLOCATED',");
                    lstrQuery.Append(" MODIFIEDBY='" + pstrLoginID + "',");
                    lstrQuery.Append(" MODIFIEDDATE='" + strDateTime + "'");
                    lstrQuery.Append(" WHERE DSMDRUGCONTAINERID IN (");
                    lstrQuery.Append(pstrContainersDispensed);
                    lstrQuery.Append(" )");
                    objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugAllocat);
                }
                else
                {
                    if (!string.IsNullOrEmpty(pstrContNumsAllctCV))
                    {
                        lstrQuery.Length = 0;
                        lstrQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                        lstrQuery.Append(" STATUS='ALLOCATED',");
                        lstrQuery.Append(" MODIFIEDBY='" + pstrLoginID + "',");
                        lstrQuery.Append(" MODIFIEDDATE='" + strDateTime + "'");
                        lstrQuery.Append(" WHERE DSMDRUGCONTAINERID IN (");
                        lstrQuery.Append(pstrContNumsAllctCV);
                        lstrQuery.Append(" )");
                        objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugAllocat);
                    }
                }

                /*   strQuery.Length = 0;
                   lstrQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                   lstrQuery.Append(" STATUS='DISPENSED',");
                   lstrQuery.Append(" MODIFIEDBY='" + pstrLoginID + "',");
                   lstrQuery.Append(" MODIFIEDDATE='" + strDateTime + "'");
                   lstrQuery.Append(" WHERE DSMDRUGCONTAINERID IN (");
                   lstrQuery.Append(pstrContainersDispensed);
                   lstrQuery.Append(" )");
                   objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugAllocat);*/


                dtrSaveDrugAllocat.Commit();
            }
            catch (Exception)
            {
                dtrSaveDrugAllocat.Rollback();
                return false;
                throw;
            }
            finally
            {
                if (dtrSaveDrugAllocat != null)
                    dtrSaveDrugAllocat.Dispose();
                if (objDBHelper != null)
                {
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
            }

            return true;
        }

        public Boolean SaveDrugDispension(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, int piCapsulesRemainingCV, DataTable dtContainerList, string pstrLoginID)
        {
            DBHelper objDBHelper = null;
            StringBuilder lstrQuery = new StringBuilder();
            IDbConnection dconSaveDrugAllocat = null;
            IDbTransaction dtrSaveDrugAllocat = null;
            int iDSMDrugAllocationID = 0;
            string strDateTime = TimeZoneUtility.GetUTC();
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconSaveDrugAllocat = objDBHelper.GetConnObject();
                lstrQuery.Length = 0;
                dtrSaveDrugAllocat = dconSaveDrugAllocat.BeginTransaction();

                lstrQuery.Length = 0;
                lstrQuery.Append(" UPDATE DSMDRUGALLOCATION SET ");
                lstrQuery.Append(" CAPSULESREMAINING='" + piCapsulesRemainingCV + "',");
                lstrQuery.Append(" MODIFIEDBY='" + pstrLoginID + "',");
                lstrQuery.Append(" MODIFIEDDATE='" + strDateTime + "'");
                lstrQuery.Append(" OUTPUT INSERTED.DSMDRUGALLOCATIONID ");
                lstrQuery.Append(" WHERE CRFOBJECTID=" + pstrCRFObjectID);
                lstrQuery.Append(" AND VISITID=" + pstrVisitID);
                iDSMDrugAllocationID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugAllocat));

                if (iDSMDrugAllocationID > 0)
                {
                    if (dtContainerList != null && dtContainerList.Rows.Count > 0)
                    {
                        for (int i = 0; i < dtContainerList.Rows.Count; i++)
                        {
                            lstrQuery.Length = 0;
                            lstrQuery.AppendFormat("update DSMDRUGCONTAINER set STATUS = '{0}', REMAININGCAP = '{1}',MODIFIEDDATE = '{2}', MODIFIEDBY = '{3}' ", dtContainerList.Rows[i][2].ToString(), dtContainerList.Rows[i][3].ToString(), strDateTime, pstrLoginID);
                            lstrQuery.AppendFormat(" where DSMDRUGCONTAINERID = '{0}'", dtContainerList.Rows[i][0].ToString());
                            objDBHelper.ExecuteScalar(lstrQuery.ToString(), dtrSaveDrugAllocat);
                        }
                    }
                }
                dtrSaveDrugAllocat.Commit();
            }
            catch (Exception)
            {
                dtrSaveDrugAllocat.Rollback();
                return false;
                throw;
            }
            finally
            {
                if (dtrSaveDrugAllocat != null)
                    dtrSaveDrugAllocat.Dispose();
                if (objDBHelper != null)
                {
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
            }
            return true;
        }

        public string GetSiteEmailIdForDSM(string strSiteID, string strClientId)
        {
            string strEmailID = string.Empty;
            string strQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper();
                strQuery = "select CPEMAIL from site where SITEID=" + strSiteID + " and CLIENTID=" + strClientId;
                object objReturn = objDBHelper.ExecuteScalar(strQuery);
                strEmailID = objReturn == null ? string.Empty : objReturn.ToString();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
            return strEmailID;
        }
        public string GetSiteAddressForDSM(string strSiteID, string strClientId)
        {
            string strEmailID = string.Empty;
            string strQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper();
                if (Configuration.DefaultConnection.ToUpper().Equals(Common.SQLSERVERDB))
                    strQuery = "select SITEADDRESS1+' '+SITEADDRESS2+', '+SITECITY+', '+SITESTATE+', '+SITECOUNTRY+', '+SITEZIPCODE as SITEADDRESS from site where SITEID=" + strSiteID + " and CLIENTID=" + strClientId;
                else if (Configuration.DefaultConnection.ToUpper().Equals(Common.ORACLEDB))
                    strQuery = "select SITEADDRESS1||' '||SITEADDRESS2||', '||SITECITY||', '||SITESTATE||', '||SITECOUNTRY||', '||SITEZIPCODE as SITEADDRESS from site where SITEID=" + strSiteID + " and CLIENTID=" + strClientId;

                object objReturn = objDBHelper.ExecuteScalar(strQuery);
                strEmailID = objReturn == null ? string.Empty : objReturn.ToString();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
            return strEmailID;
        }
        public string GetSiteInvestigatorForDSM(string pstrTrialName, string strSiteID, string strClientId)
        {
            string strEmailID = string.Empty;
            string strQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strQuery = "select INVNAME from site where SITEID=" + strSiteID;
                object objReturn = objDBHelper.ExecuteScalar(strQuery);
                strEmailID = objReturn == null ? string.Empty : objReturn.ToString();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
            return strEmailID;
        }
        public string GetDepotEmailIdForSiteReceipt(string pstrTrialName)
        {
            string strEmailID = string.Empty;
            string strQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper().Equals(Common.SQLSERVERDB))
                    strQuery = "select DEPOTNAME+'|'+DEPOTEMAIL,isnull(DEPOTNAME,'')+'|'+isnull(DEPOTEMAIL,'') from DSMMASTER where upper(PROJECT)=upper('" + pstrTrialName + "') ORDER BY DSMMASTERID DESC";
                else if (Configuration.DefaultConnection.ToUpper().Equals(Common.ORACLEDB))
                    strQuery = "select DEPOTNAME||'|'||DEPOTEMAIL,NVL(DEPOTNAME,'')||'|'||NVL(DEPOTEMAIL,'') from DSMMASTER where upper(PROJECT)=upper('" + pstrTrialName + "') ORDER BY DSMMASTERID DESC";
                object objReturn = objDBHelper.ExecuteScalar(strQuery);
                strEmailID = objReturn == null ? string.Empty : objReturn.ToString();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
            return strEmailID;
        }
        public string GetSiteList(string pstrTrialName, string pstrLoginID)
        {
            string strSQL = string.Empty;
            DataTable dtblSiteList = null;
            string lstrSiteIds = string.Empty;
            string strIncludedSite = string.Empty;
            string strExcludedSite = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                dtblSiteList = objDBHelper.FillDataTable("SELECT cast(IT.SITEID as nvarchar) as SITEID,IT.ASSIGNTYPE  as ASSIGNTYPE FROM CTUSERSITE  IT LEFT OUTER JOIN SITE ON SITE.SITEID = IT.SITEID WHERE IT.LOGINID = '" + pstrLoginID + "'");
                strIncludedSite = String.Join(",", (from r in dtblSiteList.AsEnumerable() where r.Field<string>("ASSIGNTYPE") == "I" select r.Field<string>("SITEID").ToString()));
                strExcludedSite = String.Join(",", (from r in dtblSiteList.AsEnumerable() where r.Field<string>("ASSIGNTYPE") == "E" select r.Field<string>("SITEID").ToString()));

                strSQL = "";
                strSQL = " SELECT SITEID FROM SITE A WHERE A.STATUS <>'Y' AND A.DELETED <>'Y' ";

                if (strIncludedSite != string.Empty && strIncludedSite != "-10000")
                {
                    strSQL = strSQL + " AND SITEID IN(" + strIncludedSite + ")";
                }
                if (strExcludedSite != string.Empty)
                {
                    strSQL = strSQL + " AND SITEID NOT IN(" + strExcludedSite + ") ";
                }
                dtblSiteList = objDBHelper.FillDataTable(strSQL);
                lstrSiteIds = string.Join(",", dtblSiteList.AsEnumerable().Select(r => r["SITEID"]));
            }
            catch (Exception)
            {

            }
            return lstrSiteIds;
        }
        public DataTable GetManufactBatcNoList(string pstrTrialName, string pstrLoginID, string pstrDispatchID)
        {
            DataTable dtblManufactBatcNo = null;
            StringBuilder strQuery = new StringBuilder();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                if (string.IsNullOrEmpty(pstrDispatchID))
                {
                    strQuery.Append(" SELECT DISTINCT M.DSMMASTERID,MANUFACBATCHNO,0 AS STATUSCOUNT FROM  DSMMASTER M INNER JOIN  DSMDRUGCONTAINER DC ON M.DSMMASTERID = DC.DSMMASTERID ");
                    strQuery.Append(" LEFT JOIN DSMDRUGDISPATCH DP ON DC.DSMDRUGDISPATCHID =DP.DSMDRUGDISPATCHID WHERE (STATUS IN ('CREATED')) OR (STATUS IN ('SHIPPED') AND DP.DISPATCHCONFIRM =0) ");
                }
                else
                {
                    if (Configuration.DefaultConnection.ToUpper().Equals(Common.SQLSERVERDB))
                    {
                        strQuery.Append(" SELECT M.DSMMASTERID,MANUFACBATCHNO, ");
                        strQuery.Append("  (SELECT COUNT(DSMDRUGDISPATCHID) FROM DSMDRUGDISPATCH DP WHERE DP.DSMDRUGDISPATCHID=" + pstrDispatchID + " AND M.DSMMASTERID IN ");
                        strQuery.Append("  ( SELECT ITEM FROM DBO.SPLITSTRING((DP.DSMMASTERID),','))) AS STATUSCOUNT ");
                        strQuery.Append("  FROM  DSMMASTER M WHERE M.DSMMASTERID  IN (SELECT DSMMASTERID FROM DSMDRUGCONTAINER WHERE STATUS in ('CREATED','SHIPPED'))");
                    }
                    else if (Configuration.DefaultConnection.ToUpper().Equals(Common.ORACLEDB))
                    {
                        strQuery.Append(" SELECT M.DSMMASTERID,MANUFACBATCHNO, ");
                        strQuery.Append("  (SELECT COUNT(DSMDRUGDISPATCHID) FROM DSMDRUGDISPATCH DP WHERE DP.DSMDRUGDISPATCHID=" + pstrDispatchID + " AND M.DSMMASTERID IN ");
                        strQuery.Append("  ( SELECT * FROM TABLE(SPLITSTRING(DP.DSMMASTERID)))) AS STATUSCOUNT ");
                        strQuery.Append("  FROM  DSMMASTER M WHERE M.DSMMASTERID  IN (SELECT DSMMASTERID FROM DSMDRUGCONTAINER WHERE STATUS in ('CREATED','SHIPPED'))");

                    }

                }

                dtblManufactBatcNo = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return dtblManufactBatcNo;
        }
    }
}