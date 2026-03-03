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
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using Acceliant.GlobalizationHandler;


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

        #region DeleteMessage
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : DeleteMessage
        Description   : Method is used to Delete Mail
        Author        : Bhavya D
        Arguments     : pstrTrialName,pstrSiteId,strLanguage
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */

        public bool DeleteMessage(string strTrialName, string pstrLoginID, string pstrMessageIDs, string pstrFolderID)
        {
            string lstrQuery = string.Empty;
            bool blnResult = true;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                if (pstrFolderID == "3")
                    lstrQuery = "DELETE FROM FOLDERDETAILS WHERE FOLDERID='" + pstrFolderID + "' AND MESSAGEID IN ( " + pstrMessageIDs + ") AND LOGINID = '" + pstrLoginID + "'";
                else
                    lstrQuery = "UPDATE FOLDERDETAILS SET FOLDERID = '3' WHERE FOLDERID='" + pstrFolderID + "' AND FROMFOLDERID in (" + pstrFolderID + ") AND MESSAGEID IN ( " + pstrMessageIDs + ") AND LOGINID = '" + pstrLoginID + "'";
                objDBHelper.ExecuteNonQuery(lstrQuery);
            }
            catch (Exception ExDeleteMessage)
            {
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExDeleteMessage);
            }
            return blnResult;
        }
        #endregion


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAttachmentPath
        Description : This method used to get Attachment Path Details
        Author : MOHAMMED KABIR REBAI S
        Arguments : pstrTrialName, pstrFromPage
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetAttachmentPath(string pstrTrialName,string pstrFromPage)
        {
            int lintAttachmentSerialNo = 0;
            string lstrAttachmentPath = string.Empty;      
            string lstrAttachmentDirectory = string.Empty;
            string lstrAttachmentNewDirectory = string.Empty;
            string lstrBaseFilePath = string.Empty;
            string lstrQuery = string.Empty; 
            DBHelper objDBHelper = null;          
            CTAdmin objCTAdmin = new CTAdmin(); 
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                //Mail
                if (pstrFromPage.ToUpper() == "MAIL")
                {
                    lstrBaseFilePath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                    lstrAttachmentDirectory = lstrBaseFilePath + pstrTrialName + "\\" + "Mail\\";
                    DirectoryInfo difoMain = new DirectoryInfo(lstrBaseFilePath + pstrTrialName + "\\");
                    DirectoryInfo disMail;
                    if (difoMain.Exists == true)
                    {
                        DirectoryInfo difoMail = new DirectoryInfo(lstrAttachmentDirectory);
                        if (difoMail.Exists == false)
                            disMail = difoMain.CreateSubdirectory("Mail");
                    }
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = "SELECT NVL(MAX(attachmentserialno),0)+ 1 FROM attachments";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = "SELECT ISNULL(MAX(attachmentserialno),0)+ 1 FROM attachments";
                    lintAttachmentSerialNo = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));

                    DirectoryInfo difo = new DirectoryInfo(lstrAttachmentDirectory);
                    DirectoryInfo dis;
                    if (difo.Exists == true)
                    {
                        dis = difo.CreateSubdirectory(lintAttachmentSerialNo.ToString());
                    }
                    lstrAttachmentPath = lstrAttachmentDirectory + lintAttachmentSerialNo.ToString() + "\\";
                }
                else
                {
                    string strDirBasePath = string.Empty;                 
                    CTAdmin objAdmin = new CTAdmin();
                    strDirBasePath = objAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                    lstrAttachmentPath = strDirBasePath + pstrTrialName + "\\CTForms\\UPLOAD\\";
                }
            }
            catch (Exception exGetAttachmentPath)
            {
                AccLogHandler.LogException(pstrTrialName, exGetAttachmentPath);
            }
            return lstrAttachmentPath;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SendMessage
        Description : This Method is used to send a message
        Author : Bhavya D
        Arguments : pstrTrialName
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool SendMessage(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrTo, string pstrCC, string pstrBCC, string pstrMessageSubject, string pstrMessageBody, bool pblnSendReceipt, string pstrMessageFlag, string pstrTimeDiff, string pstrMsgID, bool pblnUploadFile, string pstrFileName1, string pstrFileName2, ref string pstrStatusMsg)
        {
            int lintAttachmentid1 = 0;
            int lintAttachmentid2 = 0;
            string lstrFileName1 = string.Empty;
            string lstrFileName2 = string.Empty;
            string lstrFilePath1 = string.Empty;
            string lstrFilePath2 = string.Empty;
            string lstrBasePath = string.Empty;
            int lintAttachmentSerialNo = 0;
            int lintSerialNo = 0;
            string lstrAttachmentSubDirectory = string.Empty;
            string lstrAttachmentDirectory = string.Empty;
            string lstrAttachmentNewDirectory = string.Empty;
            string[] lstrarrSendTo = null;
            string[] lstrarrSendCc = null;
            string[] lstrarrSendBcc = null;
            string lstrSourceFile = "";
            string lstrDestinationFile = "";
            string lstrUnitedUsers = string.Empty;
            string[] lstrarrValidUsers = null;
            DBHelper objDBHelper = null;
            DataTable dtblAttachSerial = new DataTable();
            IDbConnection dconMail = null;
            IDataReader drdrMail = null;
            IDbTransaction dtrMail = null;
            CTAdmin objCTAdmin = null;
            string lstrBaseFilePath = string.Empty;
            string lstrQuery = string.Empty;
            string lstrUTCDateTime = string.Empty;
            int lintLoop = 0;
            int lintNewMessageId = 0;
            string lstrMessageFlag = "0";
            int intExeucteResult = 0;
            string lstrMsgSubject = string.Empty;
            string lstrMsgBody = string.Empty;
            string lstrReadReceitRequired = string.Empty;
            string strResourceDesc = string.Empty;
            int lIntCountFolder = 0;
            int lintCountMsgRec = 0;
            int lintSerialNo1 = 0;
            GlobalizationManager objGlobalization = new GlobalizationManager();

            try
            {
                lstrUTCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(pstrTrialName);
                dconMail = objDBHelper.GetConnObject();
                drdrMail = null;
                dtrMail = dconMail.BeginTransaction();
                objCTAdmin = new CTAdmin();
                if (pblnSendReceipt == true)
                    lstrReadReceitRequired = "t";
                else 
                    lstrReadReceitRequired = "f";
                lstrUnitedUsers = pstrTo;
                if (pstrCC != "")
                    lstrUnitedUsers += "," + pstrCC;
                if (pstrBCC != "")
                    lstrUnitedUsers += "," + pstrBCC;
                lstrarrValidUsers = lstrUnitedUsers.Split(',');
                for (lintLoop = 0; lintLoop < lstrarrValidUsers.Length; lintLoop++)
                {
                    lstrQuery = "SELECT COUNT(*) FROM CTUSER WHERE LOGINID = '" + lstrarrValidUsers[lintLoop] + "'";
                    if (Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery)) == 0)
                    {
                        pstrStatusMsg = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_INVALIDUSERNOMSESSAGESEND", ref strResourceDesc);
                        pstrMessageBody = HttpUtility.UrlDecode(pstrMessageBody);
                        return false;
                    }
                }

                lstrarrSendTo = pstrTo.Trim(',').Split(',');
                lstrarrSendCc = pstrCC.Trim(',').Split(',');
                lstrarrSendBcc = pstrBCC.Trim(',').Split(',');

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = "SELECT MESSAGEIDSEQ.NEXTVAL FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = "SELECT NEXT VALUE FOR MESSAGEIDSEQ";
                lintNewMessageId = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                if (pstrMessageFlag == "FWD")
                {
                    lstrQuery = "SELECT Replace(CONVERT(varchar, DATEADD(mi,(" + pstrTimeDiff + "*60),DATESENT),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pstrTimeDiff + "*60),DATESENT),108) as DATESENT,MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,FROMLOGINID,ATTACHMENTNAME1,ATTACHMENTID1,ATTACHMENTNAME2,ATTACHMENTID2,ATTACHMENTSERIALNO FROM MESSAGES WHERE MESSAGEID = '" + pstrMsgID + "'";
                    drdrMail = objDBHelper.ExecuteDataReader(lstrQuery, dconMail);
                    lstrFileName1 = drdrMail["ATTACHMENTNAME1"].ToString();
                    lstrFileName2 = drdrMail["ATTACHMENTNAME2"].ToString();
                    if (lstrFileName1 == "null")
                        lstrFileName1 = string.Empty;
                    if (lstrFileName2 == "null")
                        lstrFileName2 = string.Empty;
                    if (lstrFileName1 != "" || lstrFileName2 != "")
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = "SELECT NVL(MAX(attachmentid1),0)+1,NVL(MAX(attachmentid2),0)+ 1 FROM MESSAGES";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = "SELECT ISNULL(MAX(attachmentid1),0)+1,ISNULL(MAX(attachmentid2),0)+ 1 FROM MESSAGES";
                        dtblAttachSerial = objDBHelper.FillDataTable(lstrQuery);
                        if (dtblAttachSerial.Rows.Count > 0)
                        {
                            lintAttachmentid1 = Convert.ToInt32(dtblAttachSerial.Rows[0][0]);
                            lintAttachmentid2 = Convert.ToInt32(dtblAttachSerial.Rows[0][1]);
                        }
                        lstrBaseFilePath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                        lstrAttachmentDirectory = lstrBaseFilePath + pstrTrialName + "/" + "Mail/";
                        lstrAttachmentSubDirectory = lstrAttachmentDirectory + drdrMail["ATTACHMENTSERIALNO"].ToString() + "/";
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = "SELECT NVL(MAX(attachmentserialno),0)+ 1 FROM attachments";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = "SELECT ISNULL(MAX(attachmentserialno),0)+ 1 FROM attachments";

                        lintAttachmentSerialNo = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                        DirectoryInfo difo = new DirectoryInfo(lstrAttachmentDirectory);
                        DirectoryInfo dis;
                        if (difo.Exists == true)
                        {
                            dis = difo.CreateSubdirectory(lintAttachmentSerialNo.ToString());
                        }

                        lstrAttachmentNewDirectory = lstrAttachmentDirectory + lintAttachmentSerialNo.ToString() + "/";
                        if (lstrFileName1.Trim() != "")
                        {
                            lstrFilePath1 = lstrAttachmentSubDirectory + lstrFileName1;
                            lstrSourceFile = lstrAttachmentSubDirectory + lstrFileName1.Trim();
                            lstrDestinationFile = lstrAttachmentNewDirectory + lstrFileName1.Trim();
                            File.Copy(lstrSourceFile, lstrDestinationFile);
                            lstrQuery = "INSERT INTO ATTACHMENTS  (Attachmentserialno,ATTACHMENTNAME,ATTACHMENTID,ISDELETED) VALUES('" + lintAttachmentSerialNo.ToString() + "','" + lstrFileName1 + "','" + lintAttachmentid1.ToString() + "','0')";
                            intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                        }
                        else
                        {
                            lintAttachmentid1 = 0;
                            lstrFileName1 = "null";
                        }

                        if (lstrFileName2.Trim() != "")
                        {
                            lstrSourceFile = lstrAttachmentSubDirectory + lstrFileName2.Trim();
                            lstrDestinationFile = lstrAttachmentNewDirectory + lstrFileName2.Trim();
                            File.Copy(lstrSourceFile, lstrDestinationFile);
                            lstrQuery = "INSERT INTO ATTACHMENTS  (Attachmentserialno,ATTACHMENTNAME,ATTACHMENTID,ISDELETED) VALUES('" + lintAttachmentSerialNo.ToString() + "','" + lstrFileName2 + "','" + lintAttachmentid2.ToString() + "','0')";
                            intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                        }
                        else
                        {
                            lintAttachmentid2 = 0;
                            lstrFileName2 = "null";
                        }
                    }
                }
                else
                {
                    if (pstrFileName1.Trim() == "" || pstrFileName2.Trim() == "")
                    {
                        lintAttachmentSerialNo = 0;
                        lintAttachmentid1 = 0;
                        lintAttachmentid2 = 0;
                        lstrFileName1 = "null";
                        lstrFileName2 = "null";
                    }

                    if (pstrFileName1.Length > 0 || pstrFileName1.Length > 0)
                    {
                        lstrFileName1 = pstrFileName1;
                        lstrFileName2 = pstrFileName2;
                        if (pblnUploadFile == true)
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                lstrQuery = "SELECT NVL(MAX(attachmentid1),0)+1,NVL(MAX(attachmentid2),0)+ 1 FROM MESSAGES";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                lstrQuery = "SELECT ISNULL(MAX(attachmentid1),0)+1,ISNULL(MAX(attachmentid2),0)+ 1 FROM MESSAGES";
                            dtblAttachSerial = objDBHelper.FillDataTable(lstrQuery);
                            if (dtblAttachSerial.Rows.Count > 0)
                            {
                                lintAttachmentid1 = Convert.ToInt32(dtblAttachSerial.Rows[0][0]);
                                lintAttachmentid2 = Convert.ToInt32(dtblAttachSerial.Rows[0][1]);
                            }
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                lstrQuery = "SELECT NVL(MAX(attachmentserialno),0)+ 1 FROM attachments";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                lstrQuery = "SELECT ISNULL(MAX(attachmentserialno),0)+ 1 FROM attachments";
                            lintAttachmentSerialNo = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));
                            if (pstrFileName1.Length > 0)
                            {
                                lstrQuery = "INSERT INTO ATTACHMENTS  (Attachmentserialno,ATTACHMENTNAME,ATTACHMENTID,ISDELETED) VALUES('" + lintAttachmentSerialNo.ToString() + "','" + pstrFileName1 + "','" + lintAttachmentid1.ToString() + "','0')";
                                intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                            }
                            if (pstrFileName2.Length > 0)
                            {
                                lstrQuery = "INSERT INTO ATTACHMENTS  (Attachmentserialno,ATTACHMENTNAME,ATTACHMENTID,ISDELETED) VALUES('" + lintAttachmentSerialNo.ToString() + "','" + pstrFileName2 + "','" + lintAttachmentid2.ToString() + "','0')";
                                intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                            }
                        }
                        else
                        {
                            pstrStatusMsg = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_FAILEDUPLOADINGATTACHMENT", ref strResourceDesc);
                            return false;
                        }
                    }
                }
                //to add message to messages
                if (pstrMessageBody != "")
                {
                    pstrMessageBody = pstrMessageBody.Replace("\n", "**");
                }
                if ((pstrMessageSubject == "") || (pstrMessageSubject == null))
                {
                    pstrMessageSubject = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_NOSUBJECT", ref strResourceDesc);//"no subject";
                }
                lstrMsgSubject = pstrMessageSubject.Trim().Replace("'", "''");
                lstrMsgBody = pstrMessageBody.Trim().Replace("'", "''");
                lstrQuery = "INSERT INTO MESSAGES(MESSAGEID,DATESENT,MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,ISSMTPMESSAGE,FROMLOGINID,ATTACHMENTNAME1,ATTACHMENTID1,ATTACHMENTNAME2,ATTACHMENTID2,ATTACHMENTSERIALNO) ";
                lstrQuery = lstrQuery + "VALUES(" + lintNewMessageId.ToString() + ", ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = lstrQuery + "TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = lstrQuery + "CONVERT(DATETIME,'" + lstrUTCDateTime + "',110) ";
                lstrQuery = lstrQuery + ", '" + lstrMsgSubject + "', '" + HttpUtility.UrlDecode(lstrMsgBody).Replace("'", "''") + "', '" + lstrReadReceitRequired + "', 'n', '" + pstrLoginID + "',  '" + lstrFileName1 + "', '" + lintAttachmentid1.ToString() + "', '" + lstrFileName2 + "', '" + lintAttachmentid2.ToString() + "', '" + lintAttachmentSerialNo.ToString() + "')";
                intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);

                lstrQuery = "INSERT  INTO FOLDERDETAILS (LOGINID,FOLDERID,FROMFOLDERID,MESSAGEID,TOLOGINID,FROMLOGINID,MESSAGESUBJECT,DATERECEIVED,DATESENT,ISREAD,READRECEIPTREQUIRED,ISNEWMESSAGE,ISDELETED,MESSAGEFLAG) VALUES('" + pstrLoginID + "','2','2','" + lintNewMessageId.ToString() + "','" + lstrarrSendTo[0].ToString() + "','" + pstrLoginID + "','" + lstrMsgSubject + "',";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = lstrQuery + "TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = lstrQuery + "CONVERT(DATETIME,'" + lstrUTCDateTime + "',110),CONVERT(DATETIME,'" + lstrUTCDateTime + "',110)";
                lstrQuery = lstrQuery + ",'N','" + lstrReadReceitRequired + "','n','0','" + lstrMessageFlag + "')";
                intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);

                //to send message to toids
                for (lintLoop = 0; lintLoop < lstrarrSendTo.Length; lintLoop++)
                {
                    lstrQuery = "INSERT  INTO FOLDERDETAILS (LOGINID,FOLDERID,FROMFOLDERID,MESSAGEID,TOLOGINID,FROMLOGINID,MESSAGESUBJECT,DATERECEIVED,DATESENT,ISREAD,READRECEIPTREQUIRED,ISNEWMESSAGE,ISDELETED,MESSAGEFLAG) VALUES('" + lstrarrSendTo[lintLoop].ToString() + "','1','1','" + lintNewMessageId.ToString() + "','" + lstrarrSendTo[lintLoop].ToString() + "','" + pstrLoginID + "','" + lstrMsgSubject + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = lstrQuery + "TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = lstrQuery + "CONVERT(DATETIME,'" + lstrUTCDateTime + "',110),CONVERT(DATETIME,'" + lstrUTCDateTime + "',110)";
                    lstrQuery = lstrQuery + ",'n','" + lstrReadReceitRequired + "','n','0','" + lstrMessageFlag + "')";
                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = "SELECT NVL(MAX(SERIALNO),0)+1 FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + lintNewMessageId.ToString() + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = "SELECT ISNULL(MAX(SERIALNO),0)+1 FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + lintNewMessageId.ToString() + "'";
                    lintSerialNo = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));
                    lstrQuery = "INSERT INTO MESSAGERECIPIENTS (MESSAGEID,SERIALNO,TOLOGINID,SMTPADDRESS,TYPE) VALUES('" + lintNewMessageId.ToString() + "','" + lintSerialNo + "','" + lstrarrSendTo[lintLoop].ToString() + "','nil','t')";
                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                }

                //to send message to cc ids
                if (pstrCC.Trim() != "")
                {
                    for (lintLoop = 0; lintLoop < lstrarrSendCc.Length; lintLoop++)
                    {
                        lstrQuery = "SELECT COUNT(*) FROM FOLDERDETAILS WHERE FOLDERID='1' AND MESSAGEID = '" + lintNewMessageId.ToString() + "' AND TOLOGINID = '" + lstrarrSendCc[lintLoop].ToString() + "'";
                        lIntCountFolder = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));

                        if (lIntCountFolder == 0)
                        {
                            lstrQuery = "INSERT  INTO FOLDERDETAILS (LOGINID,FOLDERID,FROMFOLDERID,MESSAGEID,TOLOGINID,FROMLOGINID,MESSAGESUBJECT,DATERECEIVED,DATESENT,ISREAD,READRECEIPTREQUIRED,ISNEWMESSAGE,ISDELETED,MESSAGEFLAG) VALUES('" + lstrarrSendCc[lintLoop].ToString() + "','1','1','" + lintNewMessageId.ToString() + "','" + lstrarrSendCc[lintLoop].ToString() + "','" + pstrLoginID + "','" + lstrMsgSubject + "',";
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                lstrQuery = lstrQuery + "TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                lstrQuery = lstrQuery + "CONVERT(DATETIME,'" + lstrUTCDateTime + "',110),CONVERT(DATETIME,'" + lstrUTCDateTime + "',110)";
                            lstrQuery = lstrQuery + ",'n','" + lstrReadReceitRequired + "','n','0','" + lstrMessageFlag + "')";
                            intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                        }
                        lstrQuery = "SELECT COUNT(*) FROM MESSAGERECIPIENTS WHERE  MESSAGEID = '" + lintNewMessageId.ToString() + "' AND TOLOGINID = '" + lstrarrSendCc[lintLoop].ToString() + "'";
                        lintCountMsgRec = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));
                        if (lintCountMsgRec == 0)
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                lstrQuery = "SELECT NVL(MAX(SERIALNO),0)+1 FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + lintNewMessageId.ToString() + "'";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                lstrQuery = "SELECT ISNULL(MAX(SERIALNO),0)+1 FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + lintNewMessageId.ToString() + "'";
                            lintSerialNo1 = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));
                            lstrQuery = "INSERT INTO MESSAGERECIPIENTS (MESSAGEID,SERIALNO,TOLOGINID,SMTPADDRESS,TYPE) VALUES('" + lintNewMessageId.ToString() + "','" + lintSerialNo1 + "','" + lstrarrSendCc[lintLoop].ToString() + "','nil','c')";
                            intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                        }
                    }
                }
                //to send message to bcc ids
                if (pstrBCC.Trim() != "")
                {
                    for (lintLoop = 0; lintLoop < lstrarrSendBcc.Length; lintLoop++)
                    {
                        lstrQuery = "SELECT COUNT(*) FROM FOLDERDETAILS WHERE FOLDERID='1' AND MESSAGEID = '" + lintNewMessageId.ToString() + "' AND TOLOGINID = '" + lstrarrSendBcc[lintLoop].ToString() + "'";
                        lIntCountFolder = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));

                        if (lIntCountFolder == 0)
                        {
                            lstrQuery = "INSERT  INTO FOLDERDETAILS (LOGINID,FOLDERID,FROMFOLDERID,MESSAGEID,TOLOGINID,FROMLOGINID,MESSAGESUBJECT,DATERECEIVED,DATESENT,ISREAD,READRECEIPTREQUIRED,ISNEWMESSAGE,ISDELETED,MESSAGEFLAG) VALUES('" + lstrarrSendCc[lintLoop].ToString() + "','1','1','" + lintNewMessageId.ToString() + "','" + lstrarrSendCc[lintLoop].ToString() + "','" + pstrLoginID + "','" + lstrMsgSubject + "',";
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                lstrQuery = lstrQuery + "TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                lstrQuery = lstrQuery + "CONVERT(DATETIME,'" + lstrUTCDateTime + "',110),CONVERT(DATETIME,'" + lstrUTCDateTime + "',110)";
                            lstrQuery = lstrQuery + ",'n','" + lstrReadReceitRequired + "','n','0','" + lstrMessageFlag + "')";
                            intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                        }
                        lstrQuery = "SELECT COUNT(*) FROM MESSAGERECIPIENTS WHERE  MESSAGEID = '" + lintNewMessageId.ToString() + "' AND TOLOGINID = '" + lstrarrSendCc[lintLoop].ToString() + "'";
                        lintCountMsgRec = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));
                        if (lintCountMsgRec == 0)
                        {
                            lstrQuery = "SELECT COUNT(*) FROM MESSAGERECIPIENTS WHERE  MESSAGEID = '" + lintNewMessageId.ToString() + "' AND TOLOGINID = '" + lstrarrSendCc[lintLoop].ToString() + "'";
                            lintCountMsgRec = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));
                            if (lintCountMsgRec == 0)
                            {
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    lstrQuery = "SELECT NVL(MAX(SERIALNO),0)+1 FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + lintNewMessageId.ToString() + "'";
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    lstrQuery = "SELECT ISNULL(MAX(SERIALNO),0)+1 FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + lintNewMessageId.ToString() + "'";
                                lintSerialNo1 = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));
                                lstrQuery = "INSERT INTO MESSAGERECIPIENTS (MESSAGEID,SERIALNO,TOLOGINID,SMTPADDRESS,TYPE) VALUES('" + lintNewMessageId.ToString() + "','" + lintSerialNo1 + "','" + lstrarrSendCc[lintLoop].ToString() + "','nil','c')";
                                intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                            }
                        }
                    }
                }
                dtrMail.Commit();
                dconMail.Dispose();
                objDBHelper.GetConnObject().Close();
                return true;
            }
            catch (Exception exSendMessage)
            {
                if (dtrMail != null)
                {
                    dtrMail.Rollback();
                    dconMail.Dispose();
                }
                return false;
                AccLogHandler.LogException(pstrTrialName, exSendMessage);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Showreadreceipt
        Description : This Method is used to set read receipt
        Author : Bhavya D
        Arguments : pstrTrialName, pstrLoginID, pstrLanguage, pstrFromPage, pintMessageId,  pstrIsRead, pstrReadReceiptRequired
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public void ShowReadReceipt(string pstrTrialName, string pstrLoginID, string pstrLanguage, int pintMessageId, string pstrIsRead, string pstrReadReceiptRequired)
        {
            string lstrQuery = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconMeeting = null;
            IDbTransaction dtrMeeting = null;
            string lstrSendTo = string.Empty;
            int lintNewMessageId = 0;
            int lintAlreadyRead = 0;
            string lstrMsgSubject = string.Empty;
            string lstrMsgBody = string.Empty;
            string strResourceDesc = string.Empty;
            GlobalizationManager objGlobalization = new GlobalizationManager();
            lstrMsgSubject = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_READRECEIPT", ref strResourceDesc);
            lstrMsgBody = Convert.ToString(objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_MAILREADBY", ref strResourceDesc)).Replace("%%1%%", pstrLoginID);
            string lstrUTCDateTime = string.Empty;
            string lstrMessageFlag = "0";
            int intExeucteResult = 0;
            string lstrSystem = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_SYSTEM", ref strResourceDesc);
            CTAdmin objCTAdmin = new CTAdmin();
            try
            {
                lstrUTCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(pstrTrialName);
                dconMeeting = objDBHelper.GetConnObject();
                dtrMeeting = dconMeeting.BeginTransaction();

                lstrQuery = "SELECT COUNT(*) FROM FOLDERDETAILS  WHERE MESSAGEID='" + pintMessageId.ToString() + "' AND LOGINID = '" + pstrLoginID + "' AND ISREAD='r'";
                lintAlreadyRead = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMeeting));
                if (lintAlreadyRead <= 0)
                {
                    lstrQuery = "UPDATE FOLDERDETAILS SET ISREAD = 'r' WHERE MESSAGEID='" + pintMessageId.ToString() + "' AND LOGINID = '" + pstrLoginID + "'";
                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery, dtrMeeting);
                    if (pstrIsRead.ToUpper() == "N" && pstrReadReceiptRequired.ToUpper() == "T")
                    {
                        lstrQuery = "SELECT FROMLOGINID FROM FOLDERDETAILS  WHERE MESSAGEID='" + pintMessageId.ToString() + "' AND LOGINID = '" + pstrLoginID + "' AND ISREAD='r' AND FROMFOLDERID='1'";
                        lstrSendTo = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery, dtrMeeting));
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = "SELECT MESSAGEIDSEQ.NEXTVAL FROM DUAL";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = "SELECT NEXT VALUE FOR MESSAGEIDSEQ";
                        lintNewMessageId = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                        //intExeucteResult = objDBHelper.ExecuteNonQuery("{Call CREATEMESSAGES(?,?,?,?,?,?,?,?,?,?,?,?)}", objDraftParam);
                        lstrQuery = "INSERT INTO MESSAGES(MESSAGEID,DATESENT,MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,ISSMTPMESSAGE,FROMLOGINID,ATTACHMENTNAME1,ATTACHMENTID1,ATTACHMENTNAME2,ATTACHMENTID2,ATTACHMENTSERIALNO) ";
                        lstrQuery = lstrQuery + "VALUES(" + lintNewMessageId.ToString() + ", ";
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = lstrQuery + "TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = lstrQuery + "CONVERT(DATETIME,'" + lstrUTCDateTime + "',110) ";
                        lstrQuery = lstrQuery + ", '" + lstrMsgSubject + "', '" + lstrMsgBody + "', 'n', 'n', '" + lstrSystem + "',  '', 0, '', 0, 0)";
                        intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMeeting);

                        lstrQuery = "INSERT  INTO FOLDERDETAILS (LOGINID,FOLDERID,FROMFOLDERID,MESSAGEID,TOLOGINID,FROMLOGINID,MESSAGESUBJECT,DATERECEIVED,DATESENT,ISREAD,READRECEIPTREQUIRED,ISNEWMESSAGE,ISDELETED,MESSAGEFLAG) VALUES('" + lstrSendTo + "','1','1','" + lintNewMessageId.ToString() + "','" + lstrSendTo + "','" + lstrSystem + "','" + lstrMsgSubject + "',";
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = lstrQuery + "TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = lstrQuery + "CONVERT(DATETIME,'" + lstrUTCDateTime + "',110),CONVERT(DATETIME,'" + lstrUTCDateTime + "',110)";
                        lstrQuery = lstrQuery + ",'n','n','n','0','" + lstrMessageFlag + "')";
                        intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMeeting);
                    }
                }
                dtrMeeting.Commit();
            }
            catch (Exception ExShowReadReceipt)
            {
                if (dtrMeeting != null)
                {
                    dtrMeeting.Rollback();
                    dtrMeeting.Dispose();
                }
                AccLogHandler.LogException(pstrTrialName, ExShowReadReceipt);
            }
        }


    }
}
