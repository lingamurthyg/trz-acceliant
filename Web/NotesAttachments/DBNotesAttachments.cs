/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : NotesAttachments
File Name : DBNotesAttachments.cs
Type : Business Object 
Description : This class is used to get and set notes and attachment related activities
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 30-May-2016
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
using Acceliant.CoreLibrary;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using System.Collections;
using Acceliant.GlobalizationHandler;
namespace Acceliant.NotesAttachments
{
    public class DBNotesAttachments
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteNote
        Description : This Method is used to delete note
        Author : GOWRISHANKAR S
        Arguments : string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrNoteType, string pstrNoteID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool DeleteNote(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrNoteType, string pstrNoteID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrDeviceType)
        {
            string lstrQuery = string.Empty;
            int lintExecuteResult = 0;
            string lstrResourceDesc = string.Empty;
            string lstrComments = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection dconNotes = null;
            IDbTransaction dtrNotes = null;
            string strVersionID = string.Empty;
            try
            {
                lstrQuery = "SELECT VERSIONID FROM DEPLOYEDFORMDTLS";
                strVersionID = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery));
                lstrQuery = "DELETE FROM ";
                switch (pstrNoteType)
                {
                    case "SUBJECT":
                        lstrQuery = lstrQuery + " FORMNOTES ";
                        break;
                    case "VISIT":
                        lstrQuery = lstrQuery + " VISITNOTES ";
                        break;
                    case "SECTION":
                        lstrQuery = lstrQuery + " SECTIONNOTES ";
                        break;
                    case "FIELD":
                        if (Convert.ToInt32(pstrRowID) == 0)
                        {
                            lstrQuery = lstrQuery + " FIELDNOTES ";
                        }
                        else
                        {
                            lstrQuery = lstrQuery + " MRFIELDNOTES ";
                        }
                        break;
                    case "ROW":
                        lstrQuery = lstrQuery + " MRROWNOTES ";
                        break;
                }
                lstrQuery = lstrQuery + " WHERE NOTEID IN(" + pstrNoteID +")";
                dconNotes = objDBHelper.GetConnObject();
                dtrNotes = dconNotes.BeginTransaction();
                lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery, dtrNotes);
                AuditTrails objAuditTrial = new AuditTrails();
                objAuditTrial.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, strVersionID, pstrLoginID, "A", pstrDeviceType, string.Empty, "", "RES_MSG_NOTEDELETED", lstrComments, objDBHelper, dtrNotes);
                dtrNotes.Commit();
                return true;
            }
            catch (Exception ExDeleteNote)
            {
                AccLogHandler.LogException(pstrTrialName, ExDeleteNote);
                return false;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteAttachment
        Description : This Method is used to delete attachment
        Author : GOWRISHANKAR S
        Arguments : string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrNoteType, string pstrNoteID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrDeviceType
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool DeleteAttachment(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrNoteType, string pstrNoteID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrDeviceType)
        {
            string lstrQuery = string.Empty;
            int lintExecuteResult = 0;
            string lstrResourceDesc = string.Empty;
            string lstrComments = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection dconAttchment = null;
            IDbTransaction dtrAttchment = null;
            string strVersionID = string.Empty;
            try
            {
                lstrQuery = "SELECT VERSIONID FROM DEPLOYEDFORMDTLS";
                strVersionID = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery));
                lstrQuery = "DELETE FROM ";
                switch (pstrNoteType)
                {
                    case "SUBJECT":
                        lstrQuery = lstrQuery + " FORMATTACHMENTS ";
                        break;
                    case "VISIT":
                        lstrQuery = lstrQuery + " VISITATTACHMENTS ";
                        break;
                    case "SECTION":
                        lstrQuery = lstrQuery + " SECTIONATTACHMENTS ";
                        break;
                    case "FIELD":
                        if (Convert.ToInt32(pstrRowID) == 0)
                        {
                            lstrQuery = lstrQuery + " FIELDATTACHMENTS ";
                        }
                        else
                        {
                            lstrQuery = lstrQuery + " MRFIELDATTACHMENTS ";
                        }
                        break;
                    case "ROW":
                        lstrQuery = lstrQuery + " MRROWATTACHMENTS ";
                        break;
                }
                lstrQuery = lstrQuery + " WHERE ATTACHMENTID IN(" + pstrNoteID + ")";
                dconAttchment = objDBHelper.GetConnObject();
                dtrAttchment = dconAttchment.BeginTransaction();
                lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery, dtrAttchment);
                AuditTrails objAuditTrial = new AuditTrails();
                objAuditTrial.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, strVersionID, pstrLoginID, "A", pstrDeviceType, string.Empty, "", "RES_MSG_ATTACHDELETED", lstrComments, objDBHelper, dtrAttchment);
                dtrAttchment.Commit();
                return true;
            }
            catch (Exception ExDeleteAttachment)
            {
                AccLogHandler.LogException(pstrTrialName, ExDeleteAttachment);
                return false;
            }
        }
    }
}