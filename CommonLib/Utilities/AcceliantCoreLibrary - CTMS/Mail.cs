/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Mail.cs
Type : Business Object 
Description : This class is used to access internal messages
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 29-Oct-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Acceliant.LogHandler;
using Acceliant.DataHandler;

namespace Acceliant.CoreLibrary
{
    public class Mail
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        int intMessageId = 0;
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : dbMessageStore
        Description : This method used to insert information into MESSAGES
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrDateSent, pstrMessageSubject, pstrMessageBody, pstrReadReceiptRequired, pstrIsSMTPMessage, pstrFromLoginID, pstrAttachmentName1, pintAttachmentID1, pstrAttachmentName2, pintAttachmentID2, pintAttachmentserial
        Returns : int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private int dbMessageStore(string pstrTrialName, string pstrDateSent, string pstrMessageSubject, string pstrMessageBody, string pstrReadReceiptRequired, string pstrIsSMTPMessage, string pstrFromLoginID, string pstrAttachmentName1, int pintAttachmentID1, string pstrAttachmentName2, int pintAttachmentID2, int pintAttachmentserial)
        {
            int intExeucteResult = 0;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append("SELECT MESSAGEIDSEQ.NEXTVAL FROM DUAL");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append("SELECT NEXT VALUE FOR MESSAGEIDSEQ");
                intMessageId = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                strQuery.Length = 0;
                pstrMessageBody = pstrMessageBody.Replace("'", "''");
                strQuery.Append("INSERT INTO MESSAGES(MESSAGEID,DATESENT,MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,ISSMTPMESSAGE,FROMLOGINID,ATTACHMENTNAME1,ATTACHMENTID1,ATTACHMENTNAME2,ATTACHMENTID2,ATTACHMENTSERIALNO) ");
                strQuery.Append("VALUES(" + intMessageId + ",");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append(" to_date('" + pstrDateSent + "','mm-dd-yyyy HH24:MI:SS')");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append(" convert(datetime,'" + pstrDateSent + "')");
                strQuery.Append(",'" + pstrMessageSubject + "','" + pstrMessageBody + "','" + pstrReadReceiptRequired + "','" + pstrIsSMTPMessage + "','" + pstrFromLoginID + "','" + pstrAttachmentName1 + "'," + pintAttachmentID1 + ",'" + pstrAttachmentName2 + "'," + pintAttachmentID2 + "," + pintAttachmentserial + ")");
                intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                intExeucteResult = 1;
            }
            catch (Exception exdbMessageStore)
            {
                AccLogHandler.LogException(pstrTrialName, exdbMessageStore);
            }
            finally
            {
                if (objDBHelper!=null)
                    objDBHelper = null;
            }
            return intExeucteResult;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : sendMessageToInbox
        Description : This method used to insert information into FOLDERDETAILS
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrToLoginID, pintFolderID, pintFromFolderID, pstrToLoginID, pstrFromLoginID, pstrMessageSubject, pstrDateReceived, pstrDateSent, pstrIsRead, pstrReadReceiptRequired, pstrIsNewMessage
        Returns : int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private int sendMessageToInbox(string pstrTrialName, string pstrLoginID, int pintFolderID, int pintFromFolderID, string pstrToLoginID, string pstrFromLoginID, string pstrMessageSubject, string pstrDateReceived, string pstrDateSent, string pstrIsRead, string pstrReadReceiptRequired, string pstrIsNewMessage)
        {
            int intExeucteResult = 0;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                strQuery.Append("INSERT INTO FOLDERDETAILS(LOGINID,FOLDERID,FROMFOLDERID,MESSAGEID,TOLOGINID,FROMLOGINID,MESSAGESUBJECT,DATERECEIVED,DATESENT,ISREAD,READRECEIPTREQUIRED,ISNEWMESSAGE,ISDELETED) ");
                strQuery.Append("VALUES('" + pstrLoginID + "'," + pintFolderID + "," + pintFromFolderID + "," + intMessageId + ",'" + pstrToLoginID + "','" + pstrFromLoginID + "','" + pstrMessageSubject + "',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append(" to_date('" + pstrDateReceived + "','mm-dd-yyyy HH24:MI:SS'),to_date('" + pstrDateSent + "','mm-dd-yyyy HH24:MI:SS')");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append(" convert(datetime,'" + pstrDateReceived + "'),convert(datetime,'" + pstrDateSent + "')");

                strQuery.Append(",'" + pstrIsRead + "','" + pstrReadReceiptRequired + "','" + pstrIsNewMessage + "',0)");
                intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString()); 
                intExeucteResult = 1;
            }
            catch (Exception exsendMessageToInbox)
            {
                AccLogHandler.LogException(pstrTrialName, exsendMessageToInbox);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return intExeucteResult;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : dbMessagesRecipientsStore
        Description : This method used to store Message recipents information
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pintSerialNo, pstrToLoginID, pstrSmtpAddress, pstrType
        Returns : int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private int dbMessagesRecipientsStore(string pstrTrialName, int pintSerialNo, string pstrToLoginID, string pstrSmtpAddress, string pstrType)
        {
            int intExeucteResult = 0;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("INSERT INTO MESSAGERECIPIENTS (MESSAGEID,SERIALNO,TOLOGINID,SMTPADDRESS,TYPE) ");
                strQuery.Append("VALUES(" + intMessageId + "," + pintSerialNo + ",'" + pstrToLoginID + "','" + pstrSmtpAddress + "','" + pstrType + "')");
                objDBHelper = new DBHelper(pstrTrialName);
                intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString()); 
                intExeucteResult = 1;
            }
            catch (Exception exdbMessagesRecipientsStore)
            {
                AccLogHandler.LogException(pstrTrialName, exdbMessagesRecipientsStore);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return intExeucteResult;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SendMailFromCTForms
        Description : This method used to send Message information
        Author : GOWRISHANKAR S
        Arguments : pstrSessionId, pstrTrialName, pstrLoginID, pstrTo, pstrMessageSubject, pstrMessageBody, pstrSendDate
        Returns : int
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public int SendMailFromCTForms(string pstrSessionId, string pstrTrialName, string pstrLoginID, string pstrTo, string pstrMessageSubject, string pstrMessageBody, string pstrSendDate)
        {
            int intSerialNo = 1;
            int intResult = 0;
            int intReturnVal = 0;
            int k = 0;
            int j = 0;
            //flag to determine the message is smtp message or not
            string isSMTPMessage = "n";
            string ToAdd = string.Empty;
            string toLoginID = string.Empty;
            string smtpAddress = string.Empty;
            try
            {
                if (Convert.ToString(pstrMessageSubject).Trim() == "")
                    pstrMessageSubject = "no subject";
                if (Convert.ToString(pstrLoginID).Trim() == "")
                {
                    pstrLoginID = "SYSTEM";
                }
                intResult = dbMessageStore(pstrTrialName, pstrSendDate, pstrMessageSubject, pstrMessageBody, "n", isSMTPMessage, pstrLoginID, "null", 0, "null", 0, 0);
                if (intResult == 1)
                {
                    string[] ToAddress = pstrTo.Split(',');
                    for (int AddLoop = 0; AddLoop < ToAddress.Length; AddLoop++)
                    {
                        ToAdd = Convert.ToString(ToAddress[AddLoop]);
                        j = ToAdd.IndexOf("@");
                        if (j != -1)
                        {
                            isSMTPMessage = "y";
                            toLoginID = "nil";
                            smtpAddress = ToAdd;
                        }
                        else
                        {
                            isSMTPMessage = "n";
                            toLoginID = ToAdd;
                            smtpAddress = "nil";
                        }
                        intReturnVal = sendMessageToInbox(pstrTrialName, toLoginID, 1, 1, toLoginID, pstrLoginID, pstrMessageSubject, pstrSendDate, pstrSendDate, "n", "n", "n");
                        k = dbMessagesRecipientsStore(pstrTrialName, intSerialNo, toLoginID, smtpAddress, "t");
                        intSerialNo++;

                    }// End of For Loop
                    intReturnVal = sendMessageToInbox(pstrTrialName, pstrLoginID, 2, 2, pstrLoginID, pstrLoginID, pstrMessageSubject, pstrSendDate, pstrSendDate, "n", "n", "n");
                } // End of If m=1

            }
            catch (Exception exsendMailFromCTForms)
            {
                AccLogHandler.LogException(pstrTrialName, exsendMailFromCTForms);
            }
            finally
            {
            }
            return intReturnVal;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ShowFolders
        Description : This method used to Retrieve Message Folder information
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginID
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable ShowFolders(string pstrTrialName, string pstrLoginID)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            DataTable dtblFolder = new DataTable();
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dtblFolder = objDBHelper.FillDataTable("SELECT FOLDERID,FOLDERNAME FROM FOLDERS WHERE LOGINID='" + pstrLoginID + "' AND ISDELETED = 0 AND FOLDERID NOT IN(1,2,3) ORDER BY UPPER(FOLDERNAME)");
            }
            catch (Exception exshowFolders)
            {
                AccLogHandler.LogException(pstrTrialName, exshowFolders);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return dtblFolder;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGroupList
        Description : To List User groups for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetGroupList(string pstrTrialName, string pstrloginID, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {
            DataTable dtblGroups = new DataTable();
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT ADDRESSID, NAME, SMTPADDRESS, Rank from (SELECT ADDRESSID, NAME, SMTPADDRESS, row_number() over(Order BY " + pstrSortExpression + ") as Rank FROM ADDRESSBOOK WHERE IsDeleted = '0' AND LOGINID='" + pstrloginID + "' AND NAME <> 'STATUS' ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + " AND NVL(NOTGRP,'N') <> 'Y' ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + " AND ISNULL(NOTGRP,'N') <> 'Y' ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                strSelectQuery = strSelectQuery + " ) A ";
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                //dtblUsers = objDBHelper.FillDataTable(strSelectQuery, "UserList");
                dtblGroups = objDBHelper.FillDataTable(strSelectQuery);
                strSelectQuery = "SELECT COUNT(ADDRESSID) COUNT FROM ADDRESSBOOK WHERE IsDeleted = '0' AND LOGINID='" + pstrloginID + "' AND NAME <> 'STATUS' ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + " AND NVL(NOTGRP,'N') <> 'Y' ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + " AND ISNULL(NOTGRP,'N') <> 'Y' ";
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
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return dtblGroups;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetMailList
        Description : To List Mail for a particular page
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, intTotalRecords, pstrFromPage
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetMailList(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords, string pstrFromPage, string pstrTzdiff, int pintFolderId, string pstrLoginId)
        {
            DataTable dtblUsers = new DataTable();
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT LOGINID, FOLDERID, FROMFOLDERID, MESSAGEID, TOLOGINID, FROMLOGINID, MESSAGESUBJECT, ";
                strSelectQuery = strSelectQuery + " DATERECEIVED, DATESENT, ISREAD, READRECEIPTREQUIRED, ISNEWMESSAGE, MessageReceivedDateTime, AttachmentSerialNo, Rank from ";
                strSelectQuery = strSelectQuery + "(SELECT FOLDERDETAILS.LOGINID,FOLDERDETAILS.FOLDERID,FOLDERDETAILS.FROMFOLDERID,FOLDERDETAILS.MESSAGEID,FOLDERDETAILS.TOLOGINID,FOLDERDETAILS.FROMLOGINID,FOLDERDETAILS.MESSAGESUBJECT,";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + " TO_CHAR(FOLDERDETAILS.DATERECEIVED+(" + pstrTzdiff + "/24),'dd-Mon-yyyy hh24:mi:ss') MessageReceivedDateTime ,TO_CHAR(FOLDERDETAILS.DATESENT+(" + pstrTzdiff + "/24),'dd-Mon-yyyy hh24:mi:ss') DATESENT,FOLDERDETAILS.ISREAD,FOLDERDETAILS.READRECEIPTREQUIRED,FOLDERDETAILS.ISNEWMESSAGE, FOLDERDETAILS.DATERECEIVED+(" + pstrTzdiff + "/24) as DATERECEIVED,  MESSAGES.AttachmentSerialNo ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + "Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),FOLDERDETAILS.DATERECEIVED),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),FOLDERDETAILS.DATERECEIVED),108) AS MessageReceivedDateTime, Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),FOLDERDETAILS.DATESENT),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),FOLDERDETAILS.DATESENT),108) AS DATESENT,FOLDERDETAILS.ISREAD,FOLDERDETAILS.READRECEIPTREQUIRED,FOLDERDETAILS.ISNEWMESSAGE, DATEADD(mi,(" + pstrTzdiff + "*60),FOLDERDETAILS.DATERECEIVED) as DATERECEIVED,  MESSAGES.AttachmentSerialNo ";
                strSelectQuery = strSelectQuery + ", row_number() over(Order BY FOLDERDETAILS." + pstrSortExpression + ") as Rank FROM FOLDERDETAILS INNER JOIN MESSAGES ON FOLDERDETAILS.MessageID = MESSAGES.MESSAGEID WHERE FOLDERDETAILS.ISDELETED= 0 AND FOLDERDETAILS.LOGINID = '" + pstrLoginId + "' AND FOLDERDETAILS.FOLDERID='" + pintFolderId + "' ";
                if (pstrFromPage == "EPRO")
                    strSelectQuery = strSelectQuery + " AND MESSAGEFLAG = 1 ";
                else
                    strSelectQuery = strSelectQuery + " AND (MESSAGEFLAG IS NULL OR MESSAGEFLAG = 0) ";
                if (pstrAdditionalWhereCondition.Length > 0)
                    strSelectQuery = strSelectQuery + " " + pstrAdditionalWhereCondition;
                strSelectQuery = strSelectQuery + ") A ";
                strSelectQuery = strSelectQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strSelectQuery = strSelectQuery + " Order By Rank ASC ";
                //dtblUsers = objDBHelper.FillDataTable(strSelectQuery, "UserList");
                dtblUsers = objDBHelper.FillDataTable(strSelectQuery);
                strSelectQuery = "Select COUNT(LOGINID) as COUNT FROM FOLDERDETAILS WHERE ISDELETED= 0 AND LOGINID = '" + pstrLoginId + "' AND FOLDERID='" + pintFolderId + "' ";
                if (pstrFromPage == "EPRO")
                    strSelectQuery = strSelectQuery + " AND MESSAGEFLAG = 1 ";
                else
                    strSelectQuery = strSelectQuery + " AND (MESSAGEFLAG IS NULL OR MESSAGEFLAG = 0) ";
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
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return dtblUsers;
        }

       /*----------------------------------------------------------------------------------------------
       Function Name : GetPersonalizedSummaryForMail()
       Description   : Method is used to Get the Personalized Summary For Unread messages
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : int
       ----------------------------------------------------------------------------------------------
       */
        public int GetPersonalizedSummaryForMail(string pstrTrialName, string pstrLoginID)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                strSQL = "SELECT COUNT(*) FROM FOLDERDETAILS WHERE LOGINID='" + pstrLoginID + "' AND ISDELETED=0 AND FOLDERID=1 AND ISNEWMESSAGE='n'";
                return Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
                return 0;
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }

      /*----------------------------------------------------------------------------------------------
       Function Name : ShowMessageDetails()
       Description   : Method is used to Get the Message details
       Author        : Bhavya D
       Arguments     : N/A
       Returns       : 
       ----------------------------------------------------------------------------------------------
       */

        #region "Showmessagedetails"
        public DataTable ShowMessageDetails(string pstrTrialName, string pstrTzdiff, string pstrMessageID, ref string pstrToUserIds, ref string pstrCCUserIds)
        {
            string lstrQuery = string.Empty;
            DBHelper objDBHelperDT = null;
            DBHelper objDBHelper = null;
            objDBHelper = new DBHelper(pstrTrialName);
            DataTable ldtblMessage = new DataTable();

            try
            {

               
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = "SELECT TO_CHAR(DATESENT+(" + pstrTzdiff + "/24),'dd-Mon-yyyy hh24:mi:ss') DATESENT ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = "SELECT Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),DATESENT),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pstrTzdiff + "*60),DATESENT),108) AS DATESENT ";
                lstrQuery = lstrQuery + ",MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,FROMLOGINID,ATTACHMENTNAME1,ATTACHMENTID1,ATTACHMENTNAME2,ATTACHMENTID2,ATTACHMENTSERIALNO FROM MESSAGES WHERE MESSAGEID = '" + pstrMessageID + "'";
                ldtblMessage = objDBHelper.FillDataTable(lstrQuery);



               if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = "SELECT XMLAGG(XMLELEMENT(e,TOLOGINID || ',')).EXTRACT('//text()').GetClobVal() TOLOGINID FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + pstrMessageID + "' AND TYPE='t'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[TOLOGINID] AS varchar)  FROM MESSAGERECIPIENTS T WHERE MESSAGEID = '" + pstrMessageID + "' AND TYPE='t'  FOR XML PATH('')),2,200000) AS SingleCol";
                    pstrToUserIds = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery));
                    
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = "SELECT XMLAGG(XMLELEMENT(e,TOLOGINID || ',')).EXTRACT('//text()').GetClobVal() TOLOGINID FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + pstrMessageID + "' AND TYPE='c'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[TOLOGINID] AS varchar)  FROM MESSAGERECIPIENTS T WHERE MESSAGEID = '" + pstrMessageID + "' AND TYPE='c'  FOR XML PATH('')),2,200000) AS SingleCol";
                    pstrCCUserIds = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery));


             }
            catch (Exception ExShowMsgDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExShowMsgDetails);
            }
            return ldtblMessage;
        }
                #endregion "Showmessagedetails"
    }
}
