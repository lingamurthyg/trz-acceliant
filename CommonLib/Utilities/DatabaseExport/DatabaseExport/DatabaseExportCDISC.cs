/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Database Export
File Name : DatabaseExportCDISC.cs
Type : Business Object
Description : This class helps to export the data in CDISC format.
Author : Prabhakaran
Copyright : Trianz
Current Version : 1.0
Created on : 09-Feb-2011
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         09-Feb-2011     Prabhakaran     Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */
using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.IO;
using System.Collections;
using Acceliant.DataHandler;

namespace Acceliant.DatabaseExport
{
    public class DatabaseExportCDISC
    {
        public bool ExportDataToCDISC(DBHelper pobjDBHelper, string strTrialName, string strDataFilePath, string strSectionName, string strSQL, string strSectionID,
                                      string strWriteFlag, Hashtable htVisitDetails, string strCodelistType) 
        {
            StringBuilder strXMLHeaderContent = new System.Text.StringBuilder();
            StringBuilder strXMLContent = new System.Text.StringBuilder();
            DataTable dtResult = new DataTable();
            StreamWriter strm = new StreamWriter(strDataFilePath, true,Encoding.UTF8);
            try
            {
                dtResult = pobjDBHelper.FillDataTable(strSQL);
                if (strWriteFlag == "START" || strWriteFlag == "SINGLE")
                {
                    // Header data
                    strm.WriteLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
                    strm.WriteLine("\n<!DOCTYPE ODM SYSTEM \"ODMDraftv1-1.dtd\">");
                    strm.WriteLine("\n<ODM TransferType =\"Archive\" TransferID =\"1000\">");
                    strm.WriteLine(WriteHeaderPart(strTrialName, pobjDBHelper, strCodelistType));
                    strm.WriteLine(WriteUserSitePart(pobjDBHelper));
                }
                strm.WriteLine(WriteSubjectDataPart(pobjDBHelper, dtResult, strSectionID, strSectionName, htVisitDetails));
                if (strWriteFlag == "END" || strWriteFlag == "SINGLE")
                    strm.WriteLine("</ODM>");
                strm.Flush();
                strm.Close();
                return true;
            }
            catch (Exception objEx)
            {
                strm.Flush();
                strm.Close();
                throw objEx;
            }
        }

        private string WriteSubjectDataPart(DBHelper pobjDBHelper, DataTable dtResult, string strSectionID, string strSectionName, Hashtable htVisitDetails)
        {
            StringBuilder strSubjectXML = new StringBuilder();
            string strVisitID = string.Empty;
            string strSubjectID = string.Empty;
            DatabaseExportCommon objCommon = new DatabaseExportCommon();
            try
            {
                foreach (DataRow drow in dtResult.Rows)
                {
                    strVisitID = htVisitDetails[drow["VISITNAME"].ToString()].ToString();
                    strSubjectID = drow["SUBJECTID"].ToString();

                    strSubjectXML.Append("<SubjectData  SubjectKey= \""+ strSubjectID+"\">");
                    strSubjectXML.Append("<StudyEventData StudyEventID =\"Visit_"+strVisitID+"\">");
                    strSubjectXML.Append("<FormData FormID=\"PAGE_0\">");
                    strSubjectXML.Append("<ItemGroupData ItemGroupID=\"_"+strSectionID+"\">");
                    for (int col = 7; col < dtResult.Columns.Count; col++) //starting from column 7 i.e) section fields
                    {
                         strSubjectXML.Append("<ItemData ItemID =\"_"+strSectionName +"."+dtResult.Columns[col].ToString() + "\"><Value>"+drow[col].ToString()+"</Value></ItemData>");
                    }
                    strSubjectXML.Append("</ItemGroupData>");
                    strSubjectXML.Append("</FormData>");
                    strSubjectXML.Append("</StudyEventData>");
                    strSubjectXML.Append("</SubjectData>");

                }
                return strSubjectXML.ToString();
            }
            catch(Exception objEx)
            {
                throw objEx;
            }
        }

        
        private string WriteUserSitePart(DBHelper pobjDBHelper)
        {
            StringBuilder strAdminXML = new StringBuilder();
            DataTable dtUsers = null;
            DataTable dtSites = null;
            string strSQL = string.Empty;
            try
            {
                strAdminXML.Append("<AdminData StudyID=\"core\">");
                strSQL = "SELECT LOGINID,FIRSTNAME,LASTNAME FROM CTUSER ";
                dtUsers = pobjDBHelper.FillDataTable(strSQL);
                foreach (DataRow drow in dtUsers.Rows)
                {
                    strAdminXML.Append("<User ID=\"");
                    strAdminXML.Append(drow["LOGINID"].ToString());
                    strAdminXML.Append("\"><FullName>");
                    strAdminXML.Append(drow["FIRSTNAME"].ToString() + drow["LASTNAME"].ToString());
                    strAdminXML.Append("</FullName>");
                    strAdminXML.Append("<FirstName>");
                    strAdminXML.Append(drow["FIRSTNAME"].ToString());
                    strAdminXML.Append("</FirstName>");
                    strAdminXML.Append("<LastName>");
                    strAdminXML.Append(drow["LASTNAME"].ToString());
                    strAdminXML.Append("</LastName>");
                    strAdminXML.Append("</User>");
                }
                strSQL = "  SELECT SITEID,SITENAME FROM SITE  ";
                dtSites = pobjDBHelper.FillDataTable(strSQL);
                foreach (DataRow drow in dtSites.Rows)
                {
                    strAdminXML.Append("<Location LocationType=\"Site\" ID=\"_");
                    strAdminXML.Append(drow["SITEID"].ToString());
                    strAdminXML.Append("\" Name =\"");
                    strAdminXML.Append(drow["SITENAME"].ToString());
                    strAdminXML.Append("\"><MetaDataVersionRef MetaDataVersionID=\"MetaDataVersion.001\"/>");
                    strAdminXML.Append("</Location>");
                }
                strAdminXML.Append("</AdminData>");
                return strAdminXML.ToString();
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        private string WriteHeaderPart(string strTrialName, DBHelper pobjDBHelper, string strCodelistType)
        {
            StringBuilder strXMLHeaderContent = new System.Text.StringBuilder();
            string strProtocolVersion = string.Empty;
            string strVersionID = string.Empty;

            strXMLHeaderContent.Append("\n<Study ID=\"");
            strXMLHeaderContent.Append(strTrialName);
            strXMLHeaderContent.Append("\">");

            //Global data
            strXMLHeaderContent.Append("<GlobalVariables>\n");
            strXMLHeaderContent.Append("<StudyName>");
            strXMLHeaderContent.Append(strTrialName);
            strXMLHeaderContent.Append(" </StudyName>\n");
            strXMLHeaderContent.Append("<StudyDescription>");
            strXMLHeaderContent.Append("</StudyDescription>\n");
            strXMLHeaderContent.Append("<ProtocolName>");
            strXMLHeaderContent.Append(strTrialName);
            strXMLHeaderContent.Append("</ProtocolName>\n");
            strXMLHeaderContent.Append("</GlobalVariables>\n\n");

            //Basic data
            strXMLHeaderContent.Append("<BasicDefinitions>\n");
            strXMLHeaderContent.Append("</BasicDefinitions>\n\n");

            //Version data
            GetProtocolInfo(pobjDBHelper, ref strProtocolVersion, ref strVersionID);
            strXMLHeaderContent.Append("\n<MetaDataVersion ID=\"MetaDataVersion.");
            strXMLHeaderContent.Append(strVersionID);
            strXMLHeaderContent.Append("\" Name=\"Version.");
            strXMLHeaderContent.Append(strVersionID);
            strXMLHeaderContent.Append("\">\n");

            strXMLHeaderContent.Append(GetVisitXML(pobjDBHelper).ToString());
            strXMLHeaderContent.Append(GetSectionFieldPartXML(pobjDBHelper, strCodelistType).ToString());
            strXMLHeaderContent.Append("</MetaDataVersion></Study>");
            
            return strXMLHeaderContent.ToString();
        }


        private string GetVisitXML(DBHelper pobjDBHelper)
        {

            string strSQL = string.Empty;
            StringBuilder strVisitXMLContentRef = new StringBuilder();
            StringBuilder strVisitXMLContentDef = new StringBuilder();
            StringBuilder strFormSecXMLContentDef = new StringBuilder();
            StringBuilder strXMLContent = new StringBuilder();
            DataTable dtVisits = new DataTable();
            DataTable dtSections = new DataTable();
            string strVisitIDs = string.Empty;
            string strTempVisitID = string.Empty;
            string strTempVisitName = string.Empty;
            string strTempVisitType = string.Empty;
            string strMand = "No";

            DatabaseExportCommon objCommon = new DatabaseExportCommon();

            try
            {
                strVisitXMLContentRef.Append("<Protocol>\n");
                strSQL = "SELECT DISTINCT VISITID,VISITNAME,VISITTYPE FROM CRFVISITS";
                dtVisits = pobjDBHelper.FillDataTable(strSQL);
                DataSet ds = new DataSet();
                for (int vCnt = 0; vCnt < dtVisits.Rows.Count; vCnt++)
                {
                    strTempVisitType = dtVisits.Rows[vCnt]["VISITTYPE"].ToString();
                    strTempVisitName = dtVisits.Rows[vCnt]["VISITNAME"].ToString();

                    if (strTempVisitType == "0")
                    {
                        strTempVisitType = "Common";
                        strMand = "Yes";
                    }
                    else if (strTempVisitType == "1")
                    {
                        strTempVisitType = "Scheduled";
                        strMand = "Yes";
                    }
                    else if (strTempVisitType == "2")
                    {
                        strTempVisitType = "Unscheduled";
                        strMand = "No";
                    }
                    else if (strTempVisitType == "3")
                    {
                        strTempVisitType = "Ongoing";
                        strMand = "No";
                    }
                    else if (strTempVisitType == "4")
                    {
                        strTempVisitType = "Followup";
                        strMand = "No";
                    }
                    strTempVisitID = dtVisits.Rows[vCnt]["VISITID"].ToString();
                    strVisitIDs += strTempVisitID;
                    strVisitXMLContentRef.Append("<StudyEventRef StudyEventID = ");
                    strVisitXMLContentRef.Append("\"Visit_");
                    strVisitXMLContentRef.Append(strTempVisitID);
                    strVisitXMLContentRef.Append("\" Mandatory = \"");
                    strVisitXMLContentRef.Append(strMand);
                    strVisitXMLContentRef.Append("\"/>");
                    strVisitXMLContentDef.Append("<StudyEventDef ID= \"Visit_");
                    strVisitXMLContentDef.Append(strTempVisitID);
                    strVisitXMLContentDef.Append("\" Name = \"");
                    strVisitXMLContentDef.Append(strTempVisitName);
                    strVisitXMLContentDef.Append("\" Repeating = \"");
                    strVisitXMLContentDef.Append("No");
                    strVisitXMLContentDef.Append(" \" Type = \"");
                    strVisitXMLContentDef.Append(strTempVisitType);
                    strVisitXMLContentDef.Append("\">");
                    strVisitXMLContentDef.Append("<FormRef FormID = \"PAGE_");
                    strVisitXMLContentDef.Append(strTempVisitID);
                    strVisitXMLContentDef.Append("\" Mandatory = \"");
                    strVisitXMLContentDef.Append(strMand);
                    strVisitXMLContentDef.Append("\"/>");
                    strVisitXMLContentDef.Append("</StudyEventDef>");
                    
                    //SectionPart
                    strFormSecXMLContentDef.Append("<FormDef Name = \"");
                    strFormSecXMLContentDef.Append(strTempVisitName);
                    strFormSecXMLContentDef.Append("\" ID = ");
                    strFormSecXMLContentDef.Append("\"PAGE_");
                    strFormSecXMLContentDef.Append(strTempVisitID);
                    strFormSecXMLContentDef.Append("\" Repeating = \"");
                    strFormSecXMLContentDef.Append("No");
                    strFormSecXMLContentDef.Append("\">");

                    strSQL = "SELECT DISTINCT SECTIONID,SECTIONNAME FROM CRFVISITSECTIONS WHERE VISITID=" + strTempVisitID;
                    dtSections = pobjDBHelper.FillDataTable(strSQL);
                    foreach (DataRow drow in dtSections.Rows)
                    {
                        strFormSecXMLContentDef.Append("<ItemGroupRef ItemGroupID = \"_");
                        strFormSecXMLContentDef.Append(drow["SECTIONID"].ToString());
                        strFormSecXMLContentDef.Append("\" Mandatory = \"");
                        strFormSecXMLContentDef.Append("No");
                        strFormSecXMLContentDef.Append("\"/>");
                    }
                    dtSections.Rows.Clear();
                    strFormSecXMLContentDef.Append("</FormDef>");   
                }
                strVisitXMLContentRef.Append("</Protocol>");

                strXMLContent.Append(strVisitXMLContentRef);
                strXMLContent.Append(strVisitXMLContentDef);
                strXMLContent.Append(strFormSecXMLContentDef);
                return strXMLContent.ToString();
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        private string GetSectionFieldPartXML(DBHelper pobjDBHelper, string strCodelistType)
        {
            DataTable dtSections = new DataTable();
            DataTable dtFields = new DataTable();           
            DatabaseExportCommon objCommon = new DatabaseExportCommon();
            string strSQL = string.Empty;
            string strTempSectionID = string.Empty;
            string strTempSectionName = string.Empty;
            string strTempVisitType = string.Empty;
            StringBuilder strSecFldXMLContentDef = new StringBuilder();
            StringBuilder strCodelistXMLContent = new StringBuilder();
            StringBuilder strXMLContent = new StringBuilder();
            StringBuilder strFldDTypeXMLContent = new StringBuilder();
            string strFieldNamesAlias = string.Empty;
            string lstrVersionID = string.Empty;
            try
            {
                //Writing fields part
                lstrVersionID = Convert.ToString(pobjDBHelper.ExecuteScalar("SELECT VERSIONID FROM DEPLOYEDFORMDTLS")); 

                strSQL = "SELECT DISTINCT SECTIONID,SECTIONNAME FROM ALLSECTIONLIST WHERE VERSIONID = " + lstrVersionID;
                dtSections = pobjDBHelper.FillDataTable(strSQL);
                foreach (DataRow drow in dtSections.Rows)
                {
                    strTempSectionID = drow["SECTIONID"].ToString();
                    strTempSectionName = drow["SECTIONNAME"].ToString();

                    strSecFldXMLContentDef.Append("<ItemGroupDef Name = \"");
                    strSecFldXMLContentDef.Append(strTempSectionName);
                    strSecFldXMLContentDef.Append("\" ID = \"_");
                    strSecFldXMLContentDef.Append(drow["SECTIONID"].ToString());
                    strSecFldXMLContentDef.Append("\" Repeating = \"");
                    strSecFldXMLContentDef.Append("No");
                    strSecFldXMLContentDef.Append("\">");

                    objCommon.GetSectionFieldInfo(pobjDBHelper, strTempSectionID, strCodelistType, ref strFieldNamesAlias, ref dtFields);
                    foreach (DataRow fldRow in dtFields.Rows)
                    {
                        string strDataType = fldRow["DATATYPE"].ToString();
                        string strCodelist = fldRow["CODELIST"].ToString();
                        switch (strDataType)
                        {
                            case "I": strDataType = "integer";
                                break;
                            case "T": strDataType = "text";
                                break;
                            case "H": strDataType = "time";
                                break;
                            case "F": strDataType = "float";
                                break;
                            default:
                                if (strDataType == "E" || strDataType == "D" || strDataType == "Y" || strDataType == "C")
                                    strDataType = "date";
                                break;
                        }

                        strSecFldXMLContentDef.Append("<ItemRef ItemID = \"_");
                        strSecFldXMLContentDef.Append(strTempSectionName);
                        strSecFldXMLContentDef.Append(".");
                        strSecFldXMLContentDef.Append(fldRow["FIELDNAME"].ToString());
                        strSecFldXMLContentDef.Append("\" Mandatory = \"");
                        strSecFldXMLContentDef.Append("No");
                        strSecFldXMLContentDef.Append("\"/>");

                        strFldDTypeXMLContent.Append("\n<ItemDef ID =\"_");
                        strFldDTypeXMLContent.Append(strTempSectionName);
                        strFldDTypeXMLContent.Append(".");
                        strFldDTypeXMLContent.Append(fldRow["FIELDNAME"].ToString());
                        strFldDTypeXMLContent.Append("\" Name = \"");

                        strFldDTypeXMLContent.Append(fldRow["FIELDNAME"].ToString());
                        strFldDTypeXMLContent.Append(" \" DataType = \"");
                        strFldDTypeXMLContent.Append(strDataType);
                        strFldDTypeXMLContent.Append("\">");
                        strFldDTypeXMLContent.Append("</ItemDef>");

                        if (strCodelist != string.Empty && strCodelist.ToUpper() != "NONE")
                        {
                            strCodelistXMLContent.Append("\n<CodeList ID=\"");
                            strCodelistXMLContent.Append(strCodelist);
                            strCodelistXMLContent.Append("\" Name=\"");
                            strCodelistXMLContent.Append(strCodelist);
                            strCodelistXMLContent.Append("\"");
                            strCodelistXMLContent.Append(" DataType =\"");
                            strCodelistXMLContent.Append("integer");
                            strCodelistXMLContent.Append("\">");
                            strCodelistXMLContent.Append("</CodeList>");
                        }
                    }
                    strSecFldXMLContentDef.Append("</ItemGroupDef>");
                    dtFields.Rows.Clear();
                }
                strXMLContent.Append(strSecFldXMLContentDef);
                strXMLContent.Append(strFldDTypeXMLContent);
                strXMLContent.Append(strCodelistXMLContent);
                return strXMLContent.ToString();
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }

        private void GetProtocolInfo(DBHelper pobjDBHelper, ref string strProtocolVersion, ref string strVersionID)
        {
            DataTable dtProtocolInfo = null;
            try
            {
                dtProtocolInfo = pobjDBHelper.FillDataTable("SELECT PROTOCOLVERSIONNO,VERSIONID FROM  DEPLOYEDFORMDTLS");
                if (dtProtocolInfo.Rows.Count > 0)
                {
                    strProtocolVersion = dtProtocolInfo.Rows[0]["PROTOCOLVERSIONNO"].ToString();
                    strVersionID = dtProtocolInfo.Rows[0]["VERSIONID"].ToString();
                }
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }
    }
}