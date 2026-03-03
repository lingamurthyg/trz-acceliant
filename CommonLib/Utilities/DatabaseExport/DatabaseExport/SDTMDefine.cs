using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml;
using System.Xml.Xsl;
using System.Text;
using System.IO;
using System.Data;
using Acceliant.DataHandler;

namespace Acceliant.DatabaseExport
{
    public partial class SDTMDefine
    {
      //  string strTrialName = string.Empty;
        static internal void WriteToXML(string strLogPath, string strTrialName)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblFormula = null;
            DataTable dtblValueLvlMetadata = null;
            DataTable dtblValueLvlMetadataItem = null;
            DataTable dtblSecName = null;
            DataTable dtblSDTMSecName = null;
            DataTable dtblSecVariableName = null;
            DataTable dtbldictionary = null;
            DataTable dtblUnMappedSecName = null;
            DataTable dtblUnMappedSDTMSecName = null;
            DataTable dtblFullUnMapSecName = null;
            DataTable dtblUnGrpVariable = null;
            DataTable dtblGrpVariable = null;
            DataTable dtblValMetaData = null;
            DataTable dtblMapCodeName = null;
            DataTable dtblMapCodeValue = null;
            DataTable dtblUnMapCodeName = null;
            DataTable dtblUnMapCodeValue = null;
            DBHelper objDBHelper = null;
            DBHelper objCTAdminHelper = null;
            
            objDBHelper = new DBHelper(strTrialName);
            objCTAdminHelper = new DBHelper();
            StreamWriter strmWriter = null;
            strmWriter = new StreamWriter(strLogPath, true);
            strmWriter.WriteLine("<?xml version=\"1.0\" encoding=\"ISO-8859-1\" ?>");
            strmWriter.WriteLine("<?xml-stylesheet type=\"text/xsl\" href=\"define2-0-0.xsl\"?>");
            strmWriter.WriteLine("<!-- ******************************************************************************* -->");
            strmWriter.WriteLine("<!-- File: define.xml                                                                -->");
            strmWriter.WriteLine("<!-- Date: " + System.DateTime.Now + "                                                   -->");
            strmWriter.WriteLine("<!-- Author: Acceliant Team                                                          -->");
            strmWriter.WriteLine("<!-- Description: This is an example define.xml document of the Metadata             -->");
            strmWriter.WriteLine("<!--   Submission Guideline(SDTM-MSG), which is an appendix of SDTMIG V3.1.2.        -->");
            strmWriter.WriteLine("<!--   This document complies with the Case Report Tabulation Data Definition        -->");
            strmWriter.WriteLine("<!--   Specification Version 1.0.0 and has a corresponding style sheet reference.    -->");
            strmWriter.WriteLine("<!-- Release Notes:                                                                  -->");
            strmWriter.WriteLine("<!--  1. If the define.xml includes a style sheet reference and is available in the  -->");
            strmWriter.WriteLine("<!--      same folder as the define.xml file, a browser application will format the  -->");
            strmWriter.WriteLine("<!--      output to mirror the data definition document layout as described within   -->");
            strmWriter.WriteLine("<!--      define.xml specification.                                                  -->");
            strmWriter.WriteLine("<!--  2. The resulting HTML presentation and the availability and usability of       -->");
            strmWriter.WriteLine("<!--      functions will vary depending upon which browser application used.         -->");
            strmWriter.WriteLine("<!-- ******************************************************************************* -->");
            strmWriter.WriteLine("<ODM");
            strmWriter.WriteLine(" xmlns=\"http://www.cdisc.org/ns/odm/v1.2\"");
            strmWriter.WriteLine(" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"");
            strmWriter.WriteLine(" xmlns:xlink=\"http://www.w3.org/1999/xlink\"");
            strmWriter.WriteLine(" xmlns:def=\"http://www.cdisc.org/ns/def/v1.0\"");
            strmWriter.WriteLine(" xsi:schemaLocation=\"http://www.cdisc.org/ns/odm/v1.2 http://www.cdisc.org/schema/def/v1.0/define1-0-0.xsd\"");
            strmWriter.WriteLine(" FileOID=\"Studycdisc01\"");
            strmWriter.WriteLine(" ODMVersion=\"1.2.1\"");
            strmWriter.WriteLine(" FileType=\"Snapshot\"");
            strmWriter.WriteLine(" CreationDateTime=\"" + System.DateTime.Now + "\">");
            strmWriter.WriteLine("<Study OID=\"cdisc01\">");
            strmWriter.WriteLine(" <GlobalVariables>");
            strmWriter.WriteLine("  <StudyName>CDISC01</StudyName>");
            strmWriter.WriteLine("  <StudyDescription>");
            strmWriter.WriteLine("  CDISC Test Study");
            strmWriter.WriteLine("  </StudyDescription>");
            strmWriter.WriteLine("  <ProtocolName>CDISC01</ProtocolName>");
            strmWriter.WriteLine(" </GlobalVariables>");
            strmWriter.WriteLine(" <MetaDataVersion OID=\"CDISC.SDTMIG.3.1.2\"");
            strmWriter.WriteLine("  Name=\"Study CDISC01, Data Definitions\"");
            strmWriter.WriteLine("  Description=\"Study CDISC01, Data Definitions\"");
            strmWriter.WriteLine("  def:DefineVersion=\"1.0.0\"");
            strmWriter.WriteLine("  def:StandardName=\"CDISC SDTMIG\"");
            strmWriter.WriteLine("  def:StandardVersion=\"3.1.2\">");
            strmWriter.WriteLine("  <def:AnnotatedCRF>");
            strmWriter.WriteLine("   <def:DocumentRef leafID=\"blankcrf\"/>");
            strmWriter.WriteLine("  </def:AnnotatedCRF>");
            strmWriter.WriteLine("  <def:SupplementalDoc>");
            strmWriter.WriteLine("   <def:DocumentRef leafID=\"ReviewersGuide\"/>");
            strmWriter.WriteLine("  </def:SupplementalDoc>");
            strmWriter.WriteLine("  <def:leaf ID=\"blankcrf\" xlink:href=\"blankcrf.pdf\">");
            strmWriter.WriteLine("   <def:title>Annotated Case Report Form</def:title>");
            strmWriter.WriteLine("  </def:leaf>");
            strmWriter.WriteLine("  <def:leaf ID=\"ReviewersGuide\" xlink:href=\"ReviewersGuide.pdf\">");
            strmWriter.WriteLine("   <def:title>Reviewers Guide</def:title>");
            strmWriter.WriteLine("  </def:leaf>");
            //Do Computational algorithm here()
            strQuery.Length = 0;
            strQuery.Append("SELECT DISTINCT CASE WHEN (SDTMSECVARIABLENAME ='' OR SDTMSECVARIABLENAME IS NULL) THEN TRIALSECVARIABLENAME ELSE SDTMSECVARIABLENAME END AS NEWSDTMSECVARIABLENAME,FORMULA ");
            strQuery.Append(" FROM SDTMMAPPEDSECVARIABLE INNER JOIN SDTMMAPPEDSEC  ON SDTMMAPPEDSEC.SDTMID = SDTMMAPPEDSECVARIABLE.SDTMSECID");
            strQuery.Append(" LEFT JOIN SDTMMAPPEDCODELIST ON TRIALCODELISTNAME = CODELIST LEFT JOIN DERIVEDFORMULA ON TRIALSECVARIABLENAME = DERIVEDFIELD WHERE FORMULA != ''");
            dtblFormula = objDBHelper.FillDataTable(strQuery.ToString());
            if (dtblFormula.Rows.Count >= 1)
            {
                for (int i = 0; i <= dtblFormula.Rows.Count - 1; i++)
                {

                    strmWriter.WriteLine("<def:ComputationMethod OID=\"COMPMETHOD." + dtblFormula.Rows[i]["NEWSDTMSECVARIABLENAME"].ToString() + "\">");
                    strmWriter.WriteLine("  " + dtblFormula.Rows[i]["FORMULA"].ToString() + "");
                    strmWriter.WriteLine("</def:ComputationMethod>");
                }
            }
            strQuery.Length = 0;
            strQuery.Append("SELECT MAX(SDTMSECID) AS SDTMSECID,MAX(SDTMSECNAME) as SDTMNAME,SDTMSECVARIABLENAME,MAX(VARIABLEGROUP) AS VARIABLEGRP  FROM SDTMMAPPEDSECVARIABLE");
            strQuery.Append(" INNER JOIN SDTMMAPPEDSEC ON SDTMMAPPEDSEC.SDTMID = SDTMMAPPEDSECVARIABLE.SDTMSECID WHERE SDTMSECVARIABLENAME != ''AND VARIABLEGROUP!=''");
            strQuery.Append(" GROUP BY SDTMSECVARIABLENAME,SDTMSECID HAVING COUNT(*) > 1");
            dtblValueLvlMetadata = objDBHelper.FillDataTable(strQuery.ToString());
            if (dtblValueLvlMetadata.Rows.Count >= 1)
            {
                if (dtblValueLvlMetadata.Rows.Count >= 1)
                {
                    //Adding value Level MetaData lists
                    for (int i = 0; i <= dtblValueLvlMetadata.Rows.Count - 1; i++)
                    {
                        strQuery.Length = 0;
                        //strQuery.Append("SELECT TRIALCODELISTVALUE FROM SDTMMAPPEDCODELISTVALUE INNER JOIN ");
                        //strQuery.Append(" SDTMMAPPEDCODELIST ON SDTMMAPPEDCODELIST.CODELISTID = SDTMMAPPEDCODELISTVALUE.CODELISTID");
                        //strQuery.Append(" WHERE SDTMCODELISTNAME = '" + dtblValueLvlMetadata.Rows[i]["SDTMSECVARIABLENAME"].ToString() + "'");
                        strQuery.Append("SELECT CODESUBMISSIONVALUE AS TRIALCODELISTVALUE FROM SDTMMAPPEDSECVARIABLE WHERE SDTMSECVARIABLENAME = '" + dtblValueLvlMetadata.Rows[i]["SDTMSECVARIABLENAME"].ToString() + "'");
                        dtblValueLvlMetadataItem = objDBHelper.FillDataTable(strQuery.ToString());
                        if (dtblValueLvlMetadataItem.Rows.Count >= 1)
                        {
                            string strSecGrpName = dtblValueLvlMetadata.Rows[i]["SDTMNAME"].ToString() + "." + dtblValueLvlMetadata.Rows[i]["VARIABLEGRP"].ToString();
                            strmWriter.WriteLine("<def:ValueListDef OID=\"ValueList." + strSecGrpName + "\">");
                            for (int j = 0; j <= dtblValueLvlMetadataItem.Rows.Count - 1; j++)
                            {
                                int intorder = j + 1;
                                strmWriter.WriteLine("  <ItemRef ItemOID=\"" + strSecGrpName + "." + dtblValueLvlMetadataItem.Rows[j]["TRIALCODELISTVALUE"].ToString() + "\" OrderNumber=\"" + intorder + "\" Mandatory=\"No\"/>");
                            }
                            strmWriter.WriteLine("</def:ValueListDef>");
                        }
                    }
                }
            }
            //Adding Section level variable
            strmWriter.WriteLine("<!-- ************************************************************** -->");
            strmWriter.WriteLine("<!-- ItemGroupDef (domain) information Section                      -->");
            strmWriter.WriteLine("<!-- ************************************************************** -->");
            strQuery.Length = 0;
            strQuery.Append(" SELECT SDTMID,SDTMSECNAME  FROM SDTMMAPPEDSEC WHERE MAPPEDSTATUS=1 AND SDTMSECNAME !='' ");
            dtblSecName = objDBHelper.FillDataTable(strQuery.ToString());
            if (dtblSecName.Rows.Count >= 1)
            {
                for (int i = 0; i <= dtblSecName.Rows.Count - 1; i++)
                {
                    strQuery.Length = 0;
                    strQuery.Append(" SELECT COUNT(*) FROM SDTMMAPPEDSECVARIABLE WHERE SDTMSECID =" + dtblSecName.Rows[i]["SDTMID"] + " ");
                    strQuery.Append(" AND MAPPEDSTATUS = 1 AND SDTMSECVARIABLENAME != ''");
                    int intSecVariableCnt = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    if (intSecVariableCnt >= 1)
                    {
                        strQuery.Length = 0;
                        strQuery.Append(" SELECT DATASETNAME,OBSERVATIONCLASS,DATASETLABEL,STRUCTURE,NATURALPRIMARYKEYS FROM SDTM_ALLSECTIONLIST ");
                        strQuery.Append(" WHERE DATASETNAME = '" + dtblSecName.Rows[i]["SDTMSECNAME"] + "'");
                        dtblSDTMSecName = objCTAdminHelper.FillDataTable(strQuery.ToString());
                        if (dtblSDTMSecName.Rows.Count >= 1)
                        {
                            strmWriter.WriteLine("<ItemGroupDef OID=\"" + dtblSDTMSecName.Rows[0]["DATASETNAME"].ToString() + "\"");
                            strmWriter.WriteLine("  Name=\"" + dtblSDTMSecName.Rows[0]["DATASETNAME"].ToString() + "\"");
                            strmWriter.WriteLine("  SASDatasetName=\"" + dtblSDTMSecName.Rows[0]["DATASETNAME"].ToString() + "\"");
                            strmWriter.WriteLine("  Repeating=\"No\"");
                            strmWriter.WriteLine("  IsReferenceData=\"Yes\"");
                            strmWriter.WriteLine("  Purpose=\"Tabulation\"");
                            strmWriter.WriteLine("  def:Label=\"" + dtblSDTMSecName.Rows[0]["DATASETLABEL"].ToString() + "\"");
                            strmWriter.WriteLine("  def:Structure=\"" + dtblSDTMSecName.Rows[0]["STRUCTURE"].ToString() + "\"");
                            strmWriter.WriteLine("  def:DomainKeys=\"" + dtblSDTMSecName.Rows[0]["NATURALPRIMARYKEYS"].ToString() + "\"");
                            strmWriter.WriteLine("  def:Class=\"" + dtblSDTMSecName.Rows[0]["OBSERVATIONCLASS"].ToString() + "\"");
                            strmWriter.WriteLine("  def:ArchiveLocationID=\"Location." + dtblSDTMSecName.Rows[0]["DATASETNAME"].ToString() + "\">");
                        }
                        strQuery.Length = 0;
                        strQuery.Append(" SELECT DISTINCT 0 as SEQFORORDER,SDTMMAPPEDSEC.SDTMSECNAME,SDTMSECVARIABLENAME,ROLE,CORE FROM CTTRIAL_" + strTrialName + "..SDTMMAPPEDSECVARIABLE");
                        strQuery.Append(" INNER JOIN CTTRIAL_" + strTrialName + "..SDTMMAPPEDSEC  ON SDTMMAPPEDSEC.SDTMID = SDTMMAPPEDSECVARIABLE.SDTMSECID");
                        strQuery.Append(" WHERE SDTMMAPPEDSECVARIABLE.SDTMSECID =" + dtblSecName.Rows[i]["SDTMID"] + " AND SDTMMAPPEDSECVARIABLE.MAPPEDSTATUS = 1 AND SDTMSECVARIABLENAME != ''");
                        strQuery.Append(" AND SDTMSECVARIABLENAME NOT IN (SELECT DISTINCT SDTMSECVARIABLENAME FROM CTTRIAL_" + strTrialName + "..SDTMMAPPEDSECVARIABLE");
                        strQuery.Append(" INNER JOIN CTTRIAL_" + strTrialName + "..SDTMMAPPEDSEC  ON SDTMMAPPEDSEC.SDTMID = SDTMMAPPEDSECVARIABLE.SDTMSECID");
                        strQuery.Append(" INNER JOIN SDTM_ALLSECTIONLIST ON SDTM_ALLSECTIONLIST.DATASETNAME = SDTMMAPPEDSEC.SDTMSECNAME");
                        strQuery.Append(" INNER JOIN SDTM_ALLFIELDLIST ON SDTM_ALLFIELDLIST.SECID = SDTM_ALLSECTIONLIST.SECID AND SDTMSECVARIABLENAME = SDTM_ALLFIELDLIST.VARIABLENAME");
                        strQuery.Append(" WHERE SDTMMAPPEDSECVARIABLE.SDTMSECID =" + dtblSecName.Rows[i]["SDTMID"] + " AND SDTMMAPPEDSECVARIABLE.MAPPEDSTATUS = 1 AND SDTMSECVARIABLENAME != '')");
                        strQuery.Append(" UNION");
                        strQuery.Append(" SELECT DISTINCT 0 as SEQFORORDER,SDTMMAPPEDSEC.SDTMSECNAME,VARIABLEGROUP,ROLE,CORE FROM CTTRIAL_" + strTrialName + "..SDTMMAPPEDSECVARIABLE");
                        strQuery.Append(" INNER JOIN CTTRIAL_" + strTrialName + "..SDTMMAPPEDSEC  ON SDTMMAPPEDSEC.SDTMID = SDTMMAPPEDSECVARIABLE.SDTMSECID");
                        strQuery.Append(" WHERE SDTMMAPPEDSECVARIABLE.SDTMSECID =" + dtblSecName.Rows[i]["SDTMID"] + " AND SDTMMAPPEDSECVARIABLE.MAPPEDSTATUS = 1 AND VARIABLEGROUP != ''");
                        strQuery.Append(" AND SDTMSECVARIABLENAME NOT IN (SELECT DISTINCT SDTMSECVARIABLENAME FROM CTTRIAL_" + strTrialName + "..SDTMMAPPEDSECVARIABLE");
                        strQuery.Append(" INNER JOIN CTTRIAL_" + strTrialName + "..SDTMMAPPEDSEC  ON SDTMMAPPEDSEC.SDTMID = SDTMMAPPEDSECVARIABLE.SDTMSECID");
                        strQuery.Append(" INNER JOIN SDTM_ALLSECTIONLIST ON SDTM_ALLSECTIONLIST.DATASETNAME = SDTMMAPPEDSEC.SDTMSECNAME");
                        strQuery.Append(" INNER JOIN SDTM_ALLFIELDLIST ON SDTM_ALLFIELDLIST.SECID = SDTM_ALLSECTIONLIST.SECID AND SDTMSECVARIABLENAME = SDTM_ALLFIELDLIST.VARIABLENAME");
                        strQuery.Append(" WHERE SDTMMAPPEDSECVARIABLE.SDTMSECID =" + dtblSecName.Rows[i]["SDTMID"] + " AND SDTMMAPPEDSECVARIABLE.MAPPEDSTATUS = 1 AND VARIABLEGROUP != '')");
                        strQuery.Append(" UNION");
                        strQuery.Append(" SELECT DISTINCT CAST(SDTM_ALLFIELDLIST.SEQFORORDER AS INT) AS SEQFORORDER ,SDTMMAPPEDSEC.SDTMSECNAME,SDTMSECVARIABLENAME,ROLE,SDTMMAPPEDSECVARIABLE.CORE");
                        strQuery.Append(" FROM CTTRIAL_" + strTrialName + "..SDTMMAPPEDSECVARIABLE INNER JOIN CTTRIAL_" + strTrialName + "..SDTMMAPPEDSEC  ON SDTMMAPPEDSEC.SDTMID = SDTMMAPPEDSECVARIABLE.SDTMSECID ");
                        strQuery.Append(" INNER JOIN SDTM_ALLSECTIONLIST ON SDTM_ALLSECTIONLIST.DATASETNAME = SDTMMAPPEDSEC.SDTMSECNAME ");
                        strQuery.Append(" INNER JOIN SDTM_ALLFIELDLIST ON SDTM_ALLFIELDLIST.SECID = SDTM_ALLSECTIONLIST.SECID AND SDTMSECVARIABLENAME = SDTM_ALLFIELDLIST.VARIABLENAME");
                        strQuery.Append(" WHERE SDTMMAPPEDSECVARIABLE.SDTMSECID =" + dtblSecName.Rows[i]["SDTMID"] + " AND SDTMMAPPEDSECVARIABLE.MAPPEDSTATUS = 1 AND SDTMSECVARIABLENAME != ''");
                        strQuery.Append(" UNION");
                        strQuery.Append(" SELECT DISTINCT CAST(SDTM_ALLFIELDLIST.SEQFORORDER AS INT) AS SEQFORORDER ,SDTMMAPPEDSEC.SDTMSECNAME,VARIABLEGROUP,ROLE,SDTMMAPPEDSECVARIABLE.CORE");
                        strQuery.Append(" FROM CTTRIAL_" + strTrialName + "..SDTMMAPPEDSECVARIABLE INNER JOIN CTTRIAL_" + strTrialName + "..SDTMMAPPEDSEC  ON SDTMMAPPEDSEC.SDTMID = SDTMMAPPEDSECVARIABLE.SDTMSECID ");
                        strQuery.Append(" INNER JOIN SDTM_ALLSECTIONLIST ON SDTM_ALLSECTIONLIST.DATASETNAME = SDTMMAPPEDSEC.SDTMSECNAME ");
                        strQuery.Append(" INNER JOIN SDTM_ALLFIELDLIST ON SDTM_ALLFIELDLIST.SECID = SDTM_ALLSECTIONLIST.SECID AND SDTMSECVARIABLENAME = SDTM_ALLFIELDLIST.VARIABLENAME");
                        strQuery.Append(" WHERE SDTMMAPPEDSECVARIABLE.SDTMSECID =" + dtblSecName.Rows[i]["SDTMID"] + " AND SDTMMAPPEDSECVARIABLE.MAPPEDSTATUS = 1 AND VARIABLEGROUP != ''");
                        strQuery.Append(" ORDER BY SEQFORORDER ASC");
                        dtblSecVariableName = objCTAdminHelper.FillDataTable(strQuery.ToString());
                        if (dtblSecVariableName.Rows.Count >= 1)
                        {
                            strmWriter.WriteLine("<!-- ************************************************************ -->");
                            strmWriter.WriteLine("<!-- Each variable is listed here for this ItemGroupDef (domain)  -->");
                            strmWriter.WriteLine("<!-- ************************************************************ -->");
                            strmWriter.WriteLine("<ItemRef ItemOID=\"STUDYID\"");
                            strmWriter.WriteLine("    OrderNumber=\"1\"");
                            strmWriter.WriteLine("    Mandatory=\"Yes\"");
                            strmWriter.WriteLine("    Role=\"IDENTIFIER\"");
                            strmWriter.WriteLine("    RoleCodeListOID=\"RoleCodeList\"/>");
                            strmWriter.WriteLine("<ItemRef ItemOID=\"DOMAIN\"");
                            strmWriter.WriteLine("    OrderNumber=\"2\"");
                            strmWriter.WriteLine("    Mandatory=\"Yes\"");
                            strmWriter.WriteLine("    Role=\"IDENTIFIER\"");
                            strmWriter.WriteLine("    RoleCodeListOID=\"RoleCodeList\"/>");
                            for (int j = 0; j <= dtblSecVariableName.Rows.Count - 1; j++)
                            {
                                int intjvalue = j + 3;
                                strmWriter.WriteLine("<ItemRef ItemOID=\"" + dtblSDTMSecName.Rows[0]["DATASETNAME"].ToString() + "." + dtblSecVariableName.Rows[j]["SDTMSECVARIABLENAME"].ToString() + "\"");
                                strmWriter.WriteLine("    OrderNumber=\"" + intjvalue + "\"");
                                if (dtblSecVariableName.Rows[j]["CORE"].ToString() == "Req")
                                {
                                    strmWriter.WriteLine("    Mandatory=\"Yes\"");
                                }
                                else
                                {
                                    strmWriter.WriteLine("    Mandatory=\"No\"");
                                }
                                strmWriter.WriteLine("    Role=\"" + dtblSecVariableName.Rows[0]["ROLE"].ToString() + "\"");
                                strmWriter.WriteLine("    RoleCodeListOID=\"RoleCodeList\"/>");

                            }
                        }
                        //strQuery.Length = 0;
                        //strQuery.Append(" SELECT DISTINCT VARIABLEGROUP,ROLE,CORE FROM SDTMMAPPEDSECVARIABLE WHERE SDTMSECID =" + dtblSecName.Rows[i]["SDTMID"] + " ");
                        //strQuery.Append(" AND MAPPEDSTATUS = 1 AND VARIABLEGROUP != ''");
                        //dtblSecVariableGrPName = objDBHelper.FillDataTable(strQuery.ToString());
                        //if (dtblSecVariableGrPName.Rows.Count >= 1)
                        //{
                        //    int intNextvalue = dtblSecVariableName.Rows.Count+3;
                        //    for (int k = 0; k <= dtblSecVariableGrPName.Rows.Count - 1; k++)
                        //    {
                        //        intNextvalue = intNextvalue + k;
                        //        strmWriter.WriteLine("<ItemRef ItemOID=\"" + dtblSDTMSecName.Rows[0]["DATASETNAME"].ToString() + "." + dtblSecVariableGrPName.Rows[k]["VARIABLEGROUP"].ToString() + "\"");
                        //        strmWriter.WriteLine("    OrderNumber=\"" + intNextvalue + "\"");
                        //        strmWriter.WriteLine("    Mandatory=\"Yes\"");
                        //        strmWriter.WriteLine("    Role=\"Topic\"");
                        //        strmWriter.WriteLine("    RoleCodeListOID=\"RoleCodeList\"/>");
                        //    }
                        //}
                        strmWriter.WriteLine("    <!-- ************************************************************** -->");
                        strmWriter.WriteLine("    <!-- def:leaf details for hypertext linking the dataset             -->");
                        strmWriter.WriteLine("    <!-- ************************************************************** -->");
                        strmWriter.WriteLine("    <def:leaf ID=\"Location." + dtblSDTMSecName.Rows[0]["DATASETNAME"].ToString() + "\" xlink:href=\"" + dtblSDTMSecName.Rows[0]["DATASETNAME"].ToString() + ".xpt\">");
                        strmWriter.WriteLine("         <def:title>" + dtblSDTMSecName.Rows[0]["DATASETNAME"].ToString() + ".xpt" + "</def:title>");
                        strmWriter.WriteLine("    </def:leaf>");
                        strmWriter.WriteLine("</ItemGroupDef>");
                    }
                }

            }
            //Adding UnMapped Section level variable(Supplementary)[Main Data set already listed above]
            strQuery.Length = 0;
            strQuery.Append(" SELECT SDTMID,SDTMSECNAME  FROM SDTMMAPPEDSEC WHERE MAPPEDSTATUS=1 AND SDTMSECNAME !='' ");
            dtblUnMappedSecName = objDBHelper.FillDataTable(strQuery.ToString());
            if (dtblSecName.Rows.Count >= 1)
            {
                for (int i = 0; i <= dtblSecName.Rows.Count - 1; i++)
                {
                    strQuery.Length = 0;
                    strQuery.Append(" SELECT COUNT(*) FROM SDTMMAPPEDSECVARIABLE WHERE SDTMSECID =" + dtblUnMappedSecName.Rows[i]["SDTMID"] + " ");
                    strQuery.Append(" AND MAPPEDSTATUS = 0");
                    int intUnMappSecVariableCnt = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    if (intUnMappSecVariableCnt >= 1)
                    {
                        strQuery.Length = 0;
                        strQuery.Append(" SELECT DATASETNAME,OBSERVATIONCLASS,DATASETLABEL,STRUCTURE,NATURALPRIMARYKEYS FROM SDTM_ALLSECTIONLIST ");
                        strQuery.Append(" WHERE DATASETNAME = '" + dtblUnMappedSecName.Rows[i]["SDTMSECNAME"] + "'");
                        dtblUnMappedSDTMSecName = objCTAdminHelper.FillDataTable(strQuery.ToString());
                        if (dtblSDTMSecName.Rows.Count >= 1)
                        {
                            strmWriter.WriteLine("<ItemGroupDef OID=\"SUPP" + dtblUnMappedSDTMSecName.Rows[0]["DATASETNAME"].ToString() + "\"");
                            strmWriter.WriteLine("  Name=\"SUPP" + dtblUnMappedSDTMSecName.Rows[0]["DATASETNAME"].ToString() + "\"");
                            strmWriter.WriteLine("  SASDatasetName=\"SUPP" + dtblUnMappedSDTMSecName.Rows[0]["DATASETNAME"].ToString() + "\"");
                            strmWriter.WriteLine("  Repeating=\"Yes\"");
                            strmWriter.WriteLine("  IsReferenceData=\"No\"");
                            strmWriter.WriteLine("  Purpose=\"Tabulation\"");
                            strmWriter.WriteLine("  def:Label=\"Supplemental Qualifier\"");
                            strmWriter.WriteLine("  def:Structure=\"One record per IDVAR, IDVARVAL, and QNAM value per subject\"");
                            strmWriter.WriteLine("  def:DomainKeys=\"\"");
                            strmWriter.WriteLine("  def:Class=\"Relationship\"");
                            strmWriter.WriteLine("  def:ArchiveLocationID=\"Location.SUPP" + dtblUnMappedSDTMSecName.Rows[0]["DATASETNAME"].ToString() + "\">");
                        }

                        strQuery.Length = 0;
                        strQuery.Append(" SELECT CASE WHEN SDTMSECVARIABLENAME != '' THEN SDTMSECVARIABLENAME ELSE TRIALSECVARIABLENAME END AS SDTMSECVARIABLENAME,");
                        strQuery.Append(" ROLE,CORE FROM SDTMMAPPEDSECVARIABLE WHERE SDTMSECID = " + dtblUnMappedSecName.Rows[i]["SDTMID"] + " AND MAPPEDSTATUS = 0");
                        dtblSecVariableName = objDBHelper.FillDataTable(strQuery.ToString());
                        if (dtblSecVariableName.Rows.Count >= 1)
                        {
                            strmWriter.WriteLine("<!-- ************************************************************ -->");
                            strmWriter.WriteLine("<!-- Each variable is listed here for this ItemGroupDef (domain)  -->");
                            strmWriter.WriteLine("<!-- ************************************************************ -->");
                            strmWriter.WriteLine("<ItemRef ItemOID=\"STUDYID\"");
                            strmWriter.WriteLine("    OrderNumber=\"1\"");
                            strmWriter.WriteLine("    Mandatory=\"Yes\"");
                            strmWriter.WriteLine("    Role=\"IDENTIFIER\"");
                            strmWriter.WriteLine("    RoleCodeListOID=\"RoleCodeList\"/>");
                            strmWriter.WriteLine("<ItemRef ItemOID=\"RDOMAIN\"");
                            strmWriter.WriteLine("    OrderNumber=\"2\"");
                            strmWriter.WriteLine("    Mandatory=\"Yes\"");
                            strmWriter.WriteLine("    Role=\"IDENTIFIER\"");
                            strmWriter.WriteLine("    RoleCodeListOID=\"RoleCodeList\"/>");
                            for (int j = 0; j <= dtblSecVariableName.Rows.Count - 1; j++)
                            {
                                int intjvalue = j + 3;
                                strmWriter.WriteLine("<ItemRef ItemOID=\"SUPP" + dtblUnMappedSDTMSecName.Rows[0]["DATASETNAME"].ToString() + "." + dtblSecVariableName.Rows[j]["SDTMSECVARIABLENAME"].ToString() + "\"");
                                strmWriter.WriteLine("    OrderNumber=\"" + intjvalue + "\"");
                                if (dtblSecVariableName.Rows[j]["CORE"].ToString() == "Req")
                                {
                                    strmWriter.WriteLine("    Mandatory=\"Yes\"");
                                }
                                else
                                {
                                    strmWriter.WriteLine("    Mandatory=\"No\"");
                                }
                                strmWriter.WriteLine("    Role=\"" + dtblSecVariableName.Rows[0]["ROLE"].ToString() + "\"");
                                strmWriter.WriteLine("    RoleCodeListOID=\"RoleCodeList\"/>");
                            }
                        }
                        strmWriter.WriteLine("    <!-- ************************************************************** -->");
                        strmWriter.WriteLine("    <!-- def:leaf details for hypertext linking the dataset             -->");
                        strmWriter.WriteLine("    <!-- ************************************************************** -->");
                        strmWriter.WriteLine("    <def:leaf ID=\"Location.SUPP" + dtblUnMappedSDTMSecName.Rows[0]["DATASETNAME"].ToString() + "\" xlink:href=\"SUPP" + dtblUnMappedSDTMSecName.Rows[0]["DATASETNAME"].ToString() + ".xpt\">");
                        strmWriter.WriteLine("         <def:title>SUPP" + dtblUnMappedSDTMSecName.Rows[0]["DATASETNAME"].ToString() + ".xpt" + "</def:title>");
                        strmWriter.WriteLine("    </def:leaf>");
                        strmWriter.WriteLine("</ItemGroupDef>");
                    }
                }
            }
            //Adding UnMapped Section level variable(Supplementary)[Full Section Supplementary]
            strQuery.Length = 0;
            strQuery.Append(" SELECT SDTMID,CASE WHEN SDTMSECNAME != '' THEN SDTMSECNAME ELSE TRIALSECNAME END AS SDTMSECNAME FROM SDTMMAPPEDSEC WHERE MAPPEDSTATUS=0 ");
            dtblFullUnMapSecName = objDBHelper.FillDataTable(strQuery.ToString());
            if (dtblFullUnMapSecName.Rows.Count >= 1)
            {
                for (int i = 0; i <= dtblFullUnMapSecName.Rows.Count - 1; i++)
                {
                    strQuery.Length = 0;
                    strQuery.Append(" SELECT COUNT(*) FROM SDTMMAPPEDSECVARIABLE WHERE SDTMSECID =" + dtblFullUnMapSecName.Rows[i]["SDTMID"] + " ");
                    int intUnMappSecVariableCnt = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    if (intUnMappSecVariableCnt >= 1)
                    {

                        strmWriter.WriteLine("<ItemGroupDef OID=\"SUPP" + dtblFullUnMapSecName.Rows[i]["SDTMSECNAME"].ToString() + "\"");
                        strmWriter.WriteLine("  Name=\"SUPP" + dtblFullUnMapSecName.Rows[i]["SDTMSECNAME"].ToString() + "\"");
                        strmWriter.WriteLine("  SASDatasetName=\"SUPP" + dtblFullUnMapSecName.Rows[i]["SDTMSECNAME"].ToString() + "\"");
                        strmWriter.WriteLine("  Repeating=\"Yes\"");
                        strmWriter.WriteLine("  IsReferenceData=\"No\"");
                        strmWriter.WriteLine("  Purpose=\"Tabulation\"");
                        strmWriter.WriteLine("  def:Label=\"Supplemental Qualifier\"");
                        strmWriter.WriteLine("  def:Structure=\"One record per IDVAR, IDVARVAL, and QNAM value per subject\"");
                        strmWriter.WriteLine("  def:DomainKeys=\"\"");
                        strmWriter.WriteLine("  def:Class=\"Relationship\"");
                        strmWriter.WriteLine("  def:ArchiveLocationID=\"Location.SUPP" + dtblFullUnMapSecName.Rows[i]["SDTMSECNAME"].ToString() + "\">");

                        strQuery.Length = 0;
                        strQuery.Append(" SELECT CASE WHEN SDTMSECVARIABLENAME != '' THEN SDTMSECVARIABLENAME ELSE TRIALSECVARIABLENAME END AS SDTMSECVARIABLENAME,");
                        strQuery.Append(" ROLE,CORE FROM SDTMMAPPEDSECVARIABLE WHERE SDTMSECID = " + dtblFullUnMapSecName.Rows[i]["SDTMID"] + " AND MAPPEDSTATUS = 0");
                        dtblSecVariableName = objDBHelper.FillDataTable(strQuery.ToString());
                        if (dtblSecVariableName.Rows.Count >= 1)
                        {
                            strmWriter.WriteLine("<!-- ************************************************************ -->");
                            strmWriter.WriteLine("<!-- Each variable is listed here for this ItemGroupDef (domain)  -->");
                            strmWriter.WriteLine("<!-- ************************************************************ -->");
                            strmWriter.WriteLine("<ItemRef ItemOID=\"STUDYID\"");
                            strmWriter.WriteLine("    OrderNumber=\"1\"");
                            strmWriter.WriteLine("    Mandatory=\"Yes\"");
                            strmWriter.WriteLine("    Role=\"IDENTIFIER\"");
                            strmWriter.WriteLine("    RoleCodeListOID=\"RoleCodeList\"/>");
                            strmWriter.WriteLine("<ItemRef ItemOID=\"RDOMAIN\"");
                            strmWriter.WriteLine("    OrderNumber=\"2\"");
                            strmWriter.WriteLine("    Mandatory=\"Yes\"");
                            strmWriter.WriteLine("    Role=\"IDENTIFIER\"");
                            strmWriter.WriteLine("    RoleCodeListOID=\"RoleCodeList\"/>");
                            for (int j = 0; j <= dtblSecVariableName.Rows.Count - 1; j++)
                            {
                                int intjvalue = j + 3;
                                strmWriter.WriteLine("<ItemRef ItemOID=\"SUPP" + dtblFullUnMapSecName.Rows[i]["SDTMSECNAME"].ToString() + "." + dtblSecVariableName.Rows[j]["SDTMSECVARIABLENAME"].ToString() + "\"");
                                strmWriter.WriteLine("    OrderNumber=\"" + intjvalue + "\"");
                                if (dtblSecVariableName.Rows[j]["CORE"].ToString() == "Req")
                                {
                                    strmWriter.WriteLine("    Mandatory=\"Yes\"");
                                }
                                else
                                {
                                    strmWriter.WriteLine("    Mandatory=\"No\"");
                                }
                                strmWriter.WriteLine("    Role=\"" + dtblSecVariableName.Rows[0]["ROLE"].ToString() + "\"");
                                strmWriter.WriteLine("    RoleCodeListOID=\"RoleCodeList\"/>");
                            }
                        }
                        strmWriter.WriteLine("    <!-- ************************************************************** -->");
                        strmWriter.WriteLine("    <!-- def:leaf details for hypertext linking the dataset             -->");
                        strmWriter.WriteLine("    <!-- ************************************************************** -->");
                        strmWriter.WriteLine("    <def:leaf ID=\"Location.SUPP" + dtblFullUnMapSecName.Rows[i]["SDTMSECNAME"].ToString() + "\" xlink:href=\"SUPP" + dtblFullUnMapSecName.Rows[i]["SDTMSECNAME"].ToString() + ".xpt\">");
                        strmWriter.WriteLine("         <def:title>SUPP" + dtblFullUnMapSecName.Rows[i]["SDTMSECNAME"].ToString() + ".xpt" + "</def:title>");
                        strmWriter.WriteLine("    </def:leaf>");
                        strmWriter.WriteLine("</ItemGroupDef>");
                    }
                }
            }
            strmWriter.WriteLine("    <!-- ************************************************************ -->");
            strmWriter.WriteLine("    <!-- The details of each variable is here for all domains         -->");
            strmWriter.WriteLine("    <!-- ************************************************************ -->");
            //Adding all variables which are not grouped
            strmWriter.WriteLine("<ItemDef OID=\"STUDYID\"");
            strmWriter.WriteLine("    Name=\"STUDYID\"");
            strmWriter.WriteLine("    DataType=\"text\"");
            strmWriter.WriteLine("    Length=\"7\"");
            strmWriter.WriteLine("    Origin=\"Protocol\"");
            strmWriter.WriteLine("    def:Label=\"Study Identifier\"");
            strmWriter.WriteLine("    >");
            strmWriter.WriteLine("</ItemDef>");
            strmWriter.WriteLine("<ItemDef OID=\"RDOMAIN\"");
            strmWriter.WriteLine("    Name=\"RDOMAIN\"");
            strmWriter.WriteLine("    DataType=\"text\"");
            strmWriter.WriteLine("    Length=\"2\"");
            strmWriter.WriteLine("    Origin=\"Derived\"");
            strmWriter.WriteLine("    Comment=\"Domain abbreviation  from where data originated.\"");
            strmWriter.WriteLine("    def:Label=\"Related Domain Abbreviation\"");
            strmWriter.WriteLine("    >");
            strmWriter.WriteLine("</ItemDef>");
            strmWriter.WriteLine("<ItemDef OID=\"DOMAIN\"");
            strmWriter.WriteLine("    Name=\"DOMAIN\"");
            strmWriter.WriteLine("    DataType=\"text\"");
            strmWriter.WriteLine("    Length=\"2\"");
            strmWriter.WriteLine("    Origin=\"Assigned\"");
            strmWriter.WriteLine("    def:Label=\"Domain Abbreviation\"");
            strmWriter.WriteLine("    >");
            strmWriter.WriteLine("</ItemDef>");
            strQuery.Length = 0;
            strQuery.Append(" SELECT SDTMSECID,CASE WHEN SDTMSECNAME != '' THEN SDTMSECNAME ELSE TRIALSECNAME END AS SDTMSECNAME, ");
            strQuery.Append(" CASE WHEN SDTMMAPPEDSEC.MAPPEDSTATUS = '0' THEN 'SUPP'+CASE WHEN SDTMSECNAME != '' THEN SDTMSECNAME ELSE TRIALSECNAME END ELSE");
            strQuery.Append(" CASE WHEN (SDTMMAPPEDSEC.MAPPEDSTATUS = '1' AND (SDTMSECVARIABLENAME ='' OR SDTMSECVARIABLENAME IS NULL OR SDTMMAPPEDSECVARIABLE.EDITEDSTATUS=1)) THEN 'SUPP'+CASE WHEN SDTMSECNAME != '' THEN SDTMSECNAME ELSE TRIALSECNAME END");
            strQuery.Append(" ELSE SDTMSECNAME END END AS NEWSDTMSECNAME,TRIALSECNAME,SDTMMAPPEDSEC.MAPPEDSTATUS AS SECMAPPED,CASE WHEN (SDTMSECVARIABLENAME ='' OR SDTMSECVARIABLENAME IS NULL) ");
            strQuery.Append(" THEN TRIALSECVARIABLENAME ELSE SDTMSECVARIABLENAME END AS NEWSDTMSECVARIABLENAME,TRIALSECVARIABLENAME,SDTMSECVARIABLENAME,");
            strQuery.Append(" CASE WHEN DATATYPE = 'I' THEN 'Integer' ELSE  CASE WHEN DATATYPE = 'T' THEN 'Text' ELSE CASE WHEN DATATYPE = 'F'THEN 'Float' ELSE");
            strQuery.Append(" CASE WHEN DATATYPE = 'D'THEN 'Date' ELSE CASE WHEN DATATYPE = 'C'THEN 'Date' ELSE CASE WHEN DATATYPE = 'Y'THEN 'Date' ELSE CASE WHEN DATATYPE = 'E'THEN 'Date' ELSE");
            strQuery.Append(" CASE WHEN DATATYPE = 'H'THEN 'Date' END END END END END END END END AS DATATYPE,CASE WHEN (SDTMCODELISTNAME = '' OR  SDTMCODELISTNAME IS NULL )THEN CODELIST ELSE SDTMCODELISTNAME ");
            strQuery.Append(" END AS SDTMCODELISTNAME,MAXLENGTH,ORIGIN,FIELDLABEL,VARIABLEGROUP,CODESUBMISSIONVALUE,FORMULA FROM SDTMMAPPEDSECVARIABLE ");
            strQuery.Append(" INNER JOIN SDTMMAPPEDSEC  ON SDTMMAPPEDSEC.SDTMID = SDTMMAPPEDSECVARIABLE.SDTMSECID LEFT JOIN SDTMMAPPEDCODELIST ON TRIALCODELISTNAME = CODELIST LEFT JOIN DERIVEDFORMULA ON TRIALSECVARIABLENAME = DERIVEDFIELD");
            strQuery.Append(" WHERE VARIABLEGROUP = ''");
            dtblUnGrpVariable = objDBHelper.FillDataTable(strQuery.ToString());
            if (dtblUnGrpVariable.Rows.Count >= 1)
            {
                for (int i = 0; i <= dtblUnGrpVariable.Rows.Count - 1; i++)
                {
                    strmWriter.WriteLine("<ItemDef OID=\"" + dtblUnGrpVariable.Rows[i]["NEWSDTMSECNAME"].ToString() + "." + dtblUnGrpVariable.Rows[i]["NEWSDTMSECVARIABLENAME"].ToString() + "\"");
                    strmWriter.WriteLine("    Name=\"" + dtblUnGrpVariable.Rows[i]["NEWSDTMSECVARIABLENAME"].ToString() + "\"");
                    strmWriter.WriteLine("    DataType=\"" + dtblUnGrpVariable.Rows[i]["DATATYPE"].ToString() + "\"");
                    strmWriter.WriteLine("    Length=\"" + dtblUnGrpVariable.Rows[i]["MAXLENGTH"].ToString() + "\"");

                    if (dtblUnGrpVariable.Rows[i]["FORMULA"].ToString() == "")
                    {
                        strmWriter.WriteLine("    Origin=\"" + dtblUnGrpVariable.Rows[i]["ORIGIN"].ToString() + "\"");
                    }
                    else
                    {
                        strmWriter.WriteLine("    Origin=\"DERIVED\"");
                        strmWriter.WriteLine("    def:ComputationMethodOID=\"COMPMETHOD." + dtblUnGrpVariable.Rows[i]["NEWSDTMSECVARIABLENAME"].ToString() + "\"");
                    }

                    strmWriter.WriteLine("    def:Label=\"" + dtblUnGrpVariable.Rows[i]["FIELDLABEL"].ToString() + "\"");
                    strmWriter.WriteLine("    >");
                    if (dtblUnGrpVariable.Rows[i]["SDTMCODELISTNAME"].ToString() != "None")
                    {
                        strmWriter.WriteLine("    <CodeListRef CodeListOID=\"" + dtblUnGrpVariable.Rows[i]["SDTMCODELISTNAME"].ToString() + "\"/>");
                    }
                    if (dtblUnGrpVariable.Rows[i]["DATATYPE"].ToString() == "Date")
                    {
                        strmWriter.WriteLine("    <CodeListRef CodeListOID=\"ISO8601\"/>");
                    }
                    strmWriter.WriteLine("</ItemDef>");
                }
            }
            //Adding all variables which are  grouped
            strQuery.Length = 0;
            strQuery.Append(" SELECT SDTMSECID,CASE WHEN SDTMSECNAME != '' THEN SDTMSECNAME ELSE TRIALSECNAME END AS SDTMSECNAME, ");
            strQuery.Append(" CASE WHEN SDTMMAPPEDSEC.MAPPEDSTATUS = '0' THEN 'SUPP'+CASE WHEN SDTMSECNAME != '' THEN SDTMSECNAME ELSE TRIALSECNAME END ELSE");
            strQuery.Append(" CASE WHEN (SDTMMAPPEDSEC.MAPPEDSTATUS = '1' AND (SDTMSECVARIABLENAME ='' OR SDTMSECVARIABLENAME IS NULL OR SDTMMAPPEDSECVARIABLE.EDITEDSTATUS=1)) THEN 'SUPP'+CASE WHEN SDTMSECNAME != '' THEN SDTMSECNAME ELSE TRIALSECNAME END");
            strQuery.Append(" ELSE SDTMSECNAME END END AS NEWSDTMSECNAME,TRIALSECNAME,SDTMMAPPEDSEC.MAPPEDSTATUS AS SECMAPPED,CASE WHEN (SDTMSECVARIABLENAME ='' OR SDTMSECVARIABLENAME IS NULL) ");
            strQuery.Append(" THEN TRIALSECVARIABLENAME ELSE SDTMSECVARIABLENAME END AS NEWSDTMSECVARIABLENAME,VARIABLEGROUP,TRIALSECVARIABLENAME,SDTMSECVARIABLENAME,");
            strQuery.Append(" CASE WHEN DATATYPE = 'I' THEN 'Integer' ELSE  CASE WHEN DATATYPE = 'T' THEN 'Text' ELSE CASE WHEN DATATYPE = 'F'THEN 'Float' ELSE");
            strQuery.Append(" CASE WHEN DATATYPE = 'D'THEN 'Date' ELSE CASE WHEN DATATYPE = 'C'THEN 'Date' ELSE CASE WHEN DATATYPE = 'Y'THEN 'Date' ELSE CASE WHEN DATATYPE = 'E'THEN 'Date' ELSE");
            strQuery.Append(" CASE WHEN DATATYPE = 'H'THEN 'Date' END END END END END END END END AS DATATYPE,CASE WHEN (SDTMCODELISTNAME = '' OR  SDTMCODELISTNAME IS NULL )THEN CODELIST ELSE SDTMCODELISTNAME ");
            strQuery.Append(" END AS SDTMCODELISTNAME,MAXLENGTH,ORIGIN,FIELDLABEL,VARIABLEGROUP,CODESUBMISSIONVALUE,FORMULA FROM SDTMMAPPEDSECVARIABLE ");
            strQuery.Append(" INNER JOIN SDTMMAPPEDSEC  ON SDTMMAPPEDSEC.SDTMID = SDTMMAPPEDSECVARIABLE.SDTMSECID LEFT JOIN SDTMMAPPEDCODELIST ON TRIALCODELISTNAME = CODELIST LEFT JOIN DERIVEDFORMULA ON TRIALSECVARIABLENAME = DERIVEDFIELD ");
            strQuery.Append(" WHERE VARIABLEGROUP != ''");
            dtblGrpVariable = objDBHelper.FillDataTable(strQuery.ToString());
            if (dtblGrpVariable.Rows.Count >= 1)
            {
                for (int i = 0; i <= dtblGrpVariable.Rows.Count - 1; i++)
                {
                    strmWriter.WriteLine("<ItemDef OID=\"" + dtblGrpVariable.Rows[i]["NEWSDTMSECNAME"].ToString() + "." + dtblGrpVariable.Rows[i]["VARIABLEGROUP"].ToString() + "." + dtblGrpVariable.Rows[i]["CODESUBMISSIONVALUE"].ToString() + "\"");
                    strmWriter.WriteLine("    Group=\"" + dtblGrpVariable.Rows[i]["VARIABLEGROUP"].ToString() + "\"");
                    strmWriter.WriteLine("    Name=\"" + dtblGrpVariable.Rows[i]["CODESUBMISSIONVALUE"].ToString() + "\"");
                    strmWriter.WriteLine("    DataType=\"" + dtblGrpVariable.Rows[i]["DATATYPE"].ToString() + "\"");
                    strmWriter.WriteLine("    Length=\"" + dtblGrpVariable.Rows[i]["MAXLENGTH"].ToString() + "\"");
                    if (dtblGrpVariable.Rows[i]["FORMULA"].ToString() != "")
                    {
                        strmWriter.WriteLine("    Origin=\"" + dtblGrpVariable.Rows[i]["ORIGIN"].ToString() + "\"");
                    }
                    else
                    {
                        strmWriter.WriteLine("    Origin=\"DERIVED\"");
                        strmWriter.WriteLine("    def:ComputationMethodOID=\"COMPMETHOD." + dtblGrpVariable.Rows[i]["CODESUBMISSIONVALUE"].ToString() + "\"");
                    }
                    strmWriter.WriteLine("    def:Label=\"" + dtblGrpVariable.Rows[i]["FIELDLABEL"].ToString() + "\"");
                    strmWriter.WriteLine("    >");
                    if (dtblGrpVariable.Rows[i]["SDTMCODELISTNAME"].ToString() != "None")
                    {
                        strmWriter.WriteLine("    <CodeListRef CodeListOID=\"" + dtblGrpVariable.Rows[i]["SDTMCODELISTNAME"].ToString() + "\"/>");
                    }
                    strmWriter.WriteLine("</ItemDef>");
                }
            }
            //Adding value level Metadata Variables
            strQuery.Length = 0;
            strQuery.Append(" SELECT SDTMSECVARIABLENAME,VARIABLEGROUP,MAX(TRIALSECNAME) AS SECLABEL,CASE WHEN MAX(SDTMSECNAME) != '' THEN MAX(SDTMSECNAME) ELSE MAX(TRIALSECNAME) END AS SDTMSECNAME, ");
            strQuery.Append(" CASE WHEN MAX(DATATYPE) = 'I' THEN 'Integer' ELSE CASE WHEN MAX(DATATYPE) = 'T' THEN 'Text' ELSE ");
            strQuery.Append(" CASE WHEN MAX(DATATYPE) = 'F'THEN 'Float' ELSE CASE WHEN MAX(DATATYPE) = 'D'THEN 'Date' ELSE");
            strQuery.Append(" CASE WHEN MAX(DATATYPE) = 'C'THEN 'Date' ELSE CASE WHEN MAX(DATATYPE) = 'Y'THEN 'Date' ELSE CASE WHEN MAX(DATATYPE) = 'E'THEN 'Date' ELSE");
            strQuery.Append(" CASE WHEN MAX(DATATYPE) = 'H'THEN 'Date' END END END END END END END END AS DATATYPE,");
            strQuery.Append(" MAX(MAXLENGTH) AS MAXLENGTH,MAX(ORIGIN) AS ORIGIN, MAX(COMMENTS) AS COMMENTS  FROM SDTMMAPPEDSECVARIABLE");
            strQuery.Append(" INNER JOIN SDTMMAPPEDSEC  ON SDTMMAPPEDSEC.SDTMID = SDTMMAPPEDSECVARIABLE.SDTMSECID");
            strQuery.Append(" WHERE SDTMSECVARIABLENAME != '' GROUP BY SDTMSECVARIABLENAME,VARIABLEGROUP HAVING COUNT(*) > 1");
            dtblValMetaData = objDBHelper.FillDataTable(strQuery.ToString());
            if (dtblValMetaData.Rows.Count >= 1)
            {
                for (int i = 0; i <= dtblValMetaData.Rows.Count - 1; i++)
                {
                    if (dtblValMetaData.Rows[i]["VARIABLEGROUP"].ToString() != "")
                    {
                        strmWriter.WriteLine("<ItemDef OID=\"" + dtblValMetaData.Rows[i]["SDTMSECNAME"].ToString() + "." + dtblValMetaData.Rows[i]["VARIABLEGROUP"].ToString() + "\"");
                        strmWriter.WriteLine("    Name=\"" + dtblValMetaData.Rows[i]["VARIABLEGROUP"].ToString() + "\"");
                        strmWriter.WriteLine("    DataType=\"text\"");
                        strmWriter.WriteLine("    Length=\"" + dtblValMetaData.Rows[i]["MAXLENGTH"].ToString() + "\"");
                        strmWriter.WriteLine("    Origin=\"Assigned\"");
                        strmWriter.WriteLine("    def:Label=\"Short Name of " + dtblValMetaData.Rows[i]["SECLABEL"].ToString() + "\"");
                        strmWriter.WriteLine("    >");
                        strmWriter.WriteLine("    <def:ValueListRef ValueListOID=\"ValueList." + dtblValMetaData.Rows[i]["SDTMSECNAME"].ToString() + "." + dtblValMetaData.Rows[i]["VARIABLEGROUP"].ToString() + "\"/>");
                        strmWriter.WriteLine("</ItemDef>");
                    }
                }
                for (int i = 0; i <= dtblValMetaData.Rows.Count - 1; i++)
                {
                    strmWriter.WriteLine("<ItemDef OID=\"" + dtblValMetaData.Rows[i]["SDTMSECNAME"].ToString() + "." + dtblValMetaData.Rows[i]["SDTMSECVARIABLENAME"].ToString() + "\"");
                    strmWriter.WriteLine("    Name=\"" + dtblValMetaData.Rows[i]["SDTMSECVARIABLENAME"].ToString() + "\"");
                    strmWriter.WriteLine("    DataType=\"text\"");
                    strmWriter.WriteLine("    Length=\"" + dtblValMetaData.Rows[i]["MAXLENGTH"].ToString() + "\"");
                    strmWriter.WriteLine("    Origin=\"CRF Page\"");
                    strmWriter.WriteLine("    def:Label=\"Name of " + dtblValMetaData.Rows[i]["SECLABEL"].ToString() + "\"");
                    strmWriter.WriteLine("    >");
                    strmWriter.WriteLine("</ItemDef>");
                }
            }

            strmWriter.WriteLine("    <!-- ************************************************************ -->");
            strmWriter.WriteLine("    <!-- The Codelist details are here for all domains                -->");
            strmWriter.WriteLine("    <!-- ************************************************************ -->");
            //Adding CodeList and its Vales(Mapped)
            strQuery.Length = 0;
            strQuery.Append(" SELECT CODELISTID,CASE WHEN (SDTMCODELISTNAME = '' OR  SDTMCODELISTNAME IS NULL)THEN TRIALCODELISTNAME ELSE SDTMCODELISTNAME END AS SDTMCODELISTNAME  ");
            strQuery.Append(" FROM SDTMMAPPEDCODELIST WHERE STATUS=1 ");
            dtblMapCodeName = objDBHelper.FillDataTable(strQuery.ToString());
            if (dtblMapCodeName.Rows.Count >= 1)
            {
                for (int i = 0; i <= dtblMapCodeName.Rows.Count - 1; i++)
                {
                    strmWriter.WriteLine("<CodeList OID=\"" + dtblMapCodeName.Rows[i]["SDTMCODELISTNAME"].ToString() + "\" Name=\"" + dtblMapCodeName.Rows[i]["SDTMCODELISTNAME"].ToString() + "\" DataType=\"text\">");
                    strQuery.Length = 0;
                    dtblMapCodeValue = null;
                    strQuery.Append(" SELECT SDTMCODELISTVALUE,SDTMCODESUBMISSIONVALUE FROM SDTMMAPPEDCODELISTVALUE WHERE CODELISTID =" + dtblMapCodeName.Rows[i]["CODELISTID"].ToString());
                    dtblMapCodeValue = objDBHelper.FillDataTable(strQuery.ToString());
                    if (dtblMapCodeValue.Rows.Count >= 1)
                    {
                        for (int j = 0; j <= dtblMapCodeValue.Rows.Count - 1; j++)
                        {
                            strmWriter.WriteLine("<CodeListItem CodedValue=\"" + dtblMapCodeValue.Rows[j]["SDTMCODESUBMISSIONVALUE"].ToString() + "\">");
                            strmWriter.WriteLine("   <Decode>");
                            strmWriter.WriteLine("      <TranslatedText>" + dtblMapCodeValue.Rows[j]["SDTMCODELISTVALUE"].ToString() + "</TranslatedText>");
                            strmWriter.WriteLine("   </Decode>");
                            strmWriter.WriteLine("</CodeListItem>");
                        }
                    }
                    strmWriter.WriteLine("</CodeList>");
                }
            }
            //Adding CodeList and its Vales(UnMapped)
            strQuery.Length = 0;
            strQuery.Append(" SELECT CODELISTID,CASE WHEN (SDTMCODELISTNAME = '' OR  SDTMCODELISTNAME IS NULL)THEN TRIALCODELISTNAME ELSE SDTMCODELISTNAME END AS SDTMCODELISTNAME  ");
            strQuery.Append(" FROM SDTMMAPPEDCODELIST WHERE STATUS=0 ");
            dtblUnMapCodeName = objDBHelper.FillDataTable(strQuery.ToString());
            if (dtblUnMapCodeName.Rows.Count >= 1)
            {
                for (int i = 0; i <= dtblUnMapCodeName.Rows.Count - 1; i++)
                {
                    strmWriter.WriteLine("<CodeList OID=\"" + dtblUnMapCodeName.Rows[i]["SDTMCODELISTNAME"].ToString() + "\" Name=\"" + dtblUnMapCodeName.Rows[i]["SDTMCODELISTNAME"].ToString() + "\" DataType=\"text\">");
                    strQuery.Length = 0;
                    dtblMapCodeValue = null;
                    strQuery.Append(" SELECT TRIALCODELISTVALUE,TRIALCODESUBMISSIONVALUE FROM SDTMMAPPEDCODELISTVALUE WHERE CODELISTID =" + dtblUnMapCodeName.Rows[i]["CODELISTID"].ToString());
                    dtblUnMapCodeValue = objDBHelper.FillDataTable(strQuery.ToString());
                    if (dtblUnMapCodeValue.Rows.Count >= 1)
                    {
                        for (int j = 0; j <= dtblUnMapCodeValue.Rows.Count - 1; j++)
                        {
                            strmWriter.WriteLine("<CodeListItem CodedValue=\"" + dtblUnMapCodeValue.Rows[j]["TRIALCODESUBMISSIONVALUE"].ToString() + "\">");
                            strmWriter.WriteLine("   <Decode>");
                            strmWriter.WriteLine("      <TranslatedText>" + dtblUnMapCodeValue.Rows[j]["TRIALCODELISTVALUE"].ToString() + "</TranslatedText>");
                            strmWriter.WriteLine("   </Decode>");
                            strmWriter.WriteLine("</CodeListItem>");
                        }
                    }
                    strmWriter.WriteLine("</CodeList>");
                }
            }
            //Adding Dictionary and ISO
            strQuery.Length = 0;
            strQuery.Append("SELECT  DISTINCT COUNT(DICTNAME)  FROM CODEDTERMS");
            int intdictcount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
            if (intdictcount >= 1)
            {
                strQuery.Length = 0;
                strQuery.Append(" SELECT DISTINCT CASE WHEN  SUBSTRING(DICTNAME,0,4)= 'Med'THEN  SUBSTRING(DICTNAME,0,7) ELSE CASE WHEN  SUBSTRING(DICTNAME,0,4)= 'WHO'THEN  SUBSTRING(DICTNAME,0,8) END  ");
                strQuery.Append(" END AS DICTIONARY,CASE WHEN  SUBSTRING(DICTNAME,0,4)= 'Med'THEN  SUBSTRING(DICTNAME,8,LEN(DICTNAME))  ");
                strQuery.Append(" ELSE CASE WHEN  SUBSTRING(DICTNAME,0,4)= 'WHO'THEN  SUBSTRING(DICTNAME,8,LEN(DICTNAME)) END END AS VERSION FROM CODEDTERMS ");
                dtbldictionary = objDBHelper.FillDataTable(strQuery.ToString());
                for (int i = 0; i <= dtbldictionary.Rows.Count - 1; i++)
                {
                    if (dtbldictionary.Rows[i]["DICTIONARY"].ToString() == "MedDRA")
                    {
                        strmWriter.WriteLine("<CodeList OID=\"AEDICT_F\" Name=\"ADVERSE EVENT DICTIONARY\" DataType=\"text\">");
                        strmWriter.WriteLine("   <ExternalCodeList Dictionary=\"MEDDRA\" Version=\"" + dtbldictionary.Rows[i]["VERSION"].ToString() + "\"/>");
                        strmWriter.WriteLine(" </CodeList>");
                    }
                    else if (dtbldictionary.Rows[i]["DICTIONARY"].ToString() == "WHODRUG")
                    {
                        strmWriter.WriteLine("<CodeList OID=\"DRUGDICT_F\" Name=\"DRUG DICTIONARY\" DataType=\"text\">");
                        strmWriter.WriteLine("   <ExternalCodeList Dictionary=\"WHODRUG\" Version=\"" + dtbldictionary.Rows[i]["VERSION"].ToString() + "\"/>");
                        strmWriter.WriteLine(" </CodeList>");
                    }

                }
            }
            strmWriter.WriteLine("<CodeList OID=\"ISO8601\" Name=\"ISO8601\"  DataType=\"text\">");
            strmWriter.WriteLine("   <ExternalCodeList>");
            strmWriter.WriteLine("   </ExternalCodeList>");
            strmWriter.WriteLine(" </CodeList>");
            strmWriter.WriteLine("     </MetaDataVersion>");
            strmWriter.WriteLine("  </Study>");
            strmWriter.WriteLine("</ODM>");
            strmWriter.Flush();
            strmWriter.Close();
        }
    }

}