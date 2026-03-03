/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Randomization.cs
Type : Business Object
Description : This class is used for Randomization related activities
Author : SURESH TARLANA,VENKATESAN K
Copyright : Trianz
Current Version : 0.00
Created on : 23-Sep-2016
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
 1.0      02-Feb-2018     PY                 Randamization Field Factor and DSM Changes
 1.1      19-Apr-2018     PY                 Randamization Criteria Changes
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.EventHandler;
using Acceliant.CoreLibrary;
using System.Linq;
using System.Security.Cryptography;
using System.IO;
using System.Xml;
namespace Acceliant.CoreLibrary
{

    /*
---------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Randomization
File Name : Randomization.cs
Type : User Interface / Business Object
Description : Class to group and organize Randomization data.
Author : Tarlana Sures Kumar
Copyright : Trianz
Current Version : 1
Created on : 15-Oct-2016
Last Modified on : 15-Nov-2016
---------------------------------------------------------------------------------------------------------------------------------
Version 		Date		Author 		Change 				Description
---------------------------------------------------------------------------------------------------------------------------------
*/
    public class Randomization
    {
        internal const string gstrRandCodePatternElementSeparator = "(+)";
        internal const string gstrRandCodePatternFormatSpecifier = "(#)";
        internal const int BF_RANDID = 1;
        internal const int BF_SITEID = 2;
        internal const int BF_SITEIWISECOUNTER = 4;
        internal const int BF_SUBJECTID = 8;
        internal const int BF_SUBJECTCOUNTER = 16;
        internal const int BF_CONSTVAL = 32;
        internal const int BF_FORMATSPECIFIER = 64;
        private const int DERIVATIONITERATIONS = 1000;
        private const int KEYSIZE = 256;
        private RndmDtls mobjRanPlanDtls = new RndmDtls();

        StringBuilder strQuery = new StringBuilder();

        #region GetSections
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetSections
       Description   : Method to Get the Section details of screening visit
       Author        : Venkatesan K
       Arguments     : pstrTrialName
       Returns       : Datatable
       ----------------------------------------------------------------------------------------------
       */
        public DataTable GetSections(string pstrTrialName)
        {
            DataTable ldtblSection = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Append("select distinct d.sectionlabel,d.sectionid from CODELISTS a inner join ALLFIELDLIST b on a.codelistname = b.codelist ");
                strQuery.Append("inner join ALLVISITSECTIONSLIST c on b.sectionid = c.sectionid inner join ALLSECTIONLIST d on c.sectionid = d.sectionid inner join ALLVISITLIST e on e.visitid = c.visitid ");
                strQuery.Append("where b.codelist != 'none' and b.controltype in ('Radio','ComboBox','ListBox','Slider','Grouping Slider','Grouping Slider','NumericScale','imagemap-singleselect') and e.visittype =3");
                ldtblSection = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ExGetSections)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSections);
            }

            return ldtblSection;
        }
        #endregion GetSections

        #region GetOnlyFields
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetOnlyFields
       Description   : Method to Get the fileds of screening visit
       Author        : Venkatesan K
       Arguments     : pstrTrialName
       Returns       : Datatable
       ----------------------------------------------------------------------------------------------
       */
        public DataTable GetOnlyFields(string pstrTrialName)
        {
            strQuery.Length = 0;
            DataTable ldtblSection = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Append("select distinct b.fieldid,b.fieldname from CODELISTS a inner join ALLFIELDLIST b on a.codelistname = b.codelist ");
                strQuery.Append("inner join ALLVISITSECTIONSLIST c on b.sectionid = c.sectionid inner join ALLSECTIONLIST d on c.sectionid = d.sectionid inner join ALLVISITLIST e on e.visitid = c.visitid ");
                strQuery.Append("where b.codelist != 'none' and b.controltype in ('Radio','ComboBox','ListBox','Slider','Grouping Slider','Grouping Slider','NumericScale','imagemap-singleselect') and e.visittype =3");
                ldtblSection = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ExGetSections)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSections);
            }

            return ldtblSection;
        }
        #endregion GetOnlyFields

        #region GetFields
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetFields
       Description   : Method to Get the fileds of screening visit based on screening section
       Author        : Venkatesan K
       Arguments     : pstrTrialName,pintSectionid
       Returns       : Datatable
       ----------------------------------------------------------------------------------------------
       */
        public DataTable GetFields(string pstrTrialName, int pintSectionid)
        {
            strQuery.Length = 0;
            DataTable ldtblFields = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Append("select distinct b.fieldid,b.fieldname from CODELISTS a inner join ALLFIELDLIST b on a.codelistname = b.codelist ");
                strQuery.Append("inner join ALLVISITSECTIONSLIST c on b.sectionid = c.sectionid inner join ALLSECTIONLIST d on c.sectionid = d.sectionid inner join ALLVISITLIST e on e.visitid = c.visitid ");
                strQuery.Append("where b.codelist != 'none' and b.controltype in ('Radio','ComboBox','ListBox','Slider','Grouping Slider','Grouping Slider','NumericScale','imagemap-singleselect') and e.visittype =3 ");
                strQuery.Append("and d.sectionid = '" + pintSectionid + "'");
                ldtblFields = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ExGetSections)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSections);
            }

            return ldtblFields;
        }
        #endregion GetFields

        #region GetSectionFields
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetSectionFields
       Description   : Method to Get the fileds of screening visit based on screening section
       Author        : Venkatesan K
       Arguments     : pstrTrialName
       Returns       : Datatable
       ----------------------------------------------------------------------------------------------
       */
        public DataTable GetSectionFields(string pstrTrialName)
        {
            strQuery.Length = 0;
            DataTable ldtblFields = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Append("SELECT  STUFF((SELECT DISTINCT ',' + CAST(sectionid AS VARCHAR(50)) [text()] FROM RNDMSTRATIFIEDFIELDDTL WHERE planid = t.planid ");
                strQuery.Append("FOR XML PATH('')),1,1,'')  SectionID, STUFF((SELECT DISTINCT ',' + CAST(fieldid AS VARCHAR(50)) [text()] FROM RNDMSTRATIFIEDFIELDDTL ");
                strQuery.Append("WHERE planid = t.planid FOR XML PATH('')),1,1,'') fieldid FROM RNDMSTRATIFIEDFIELDDTL t GROUP BY planid ");
                ldtblFields = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ExGetSections)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSections);
            }

            return ldtblFields;
        }
        #endregion GetSectionFields

        #region GetSubGroup
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetSubGroup
       Description   : Method to Get the sub group details
       Author        : Venkatesan K
       Arguments     : pstrTrialName,pstrSectionid,pstrFieldid
       Returns       : Datatable
       ----------------------------------------------------------------------------------------------
       */

        public DataTable GetSubGroup(string pstrTrialName, string pstrSectionid, string pstrFieldid)
        {
            strQuery.Length = 0;
            DataTable ldtblFields = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Append("select d.sectionlabel,d.sectionid,b.fieldname,b.fieldid,a.codename,a.CodeValue,weightage as Weightage from CODELISTS a inner join ALLFIELDLIST b on a.codelistname = b.codelist ");
                strQuery.Append("inner join ALLVISITSECTIONSLIST c on b.sectionid = c.sectionid inner join ALLSECTIONLIST d on c.sectionid = d.sectionid inner join ALLVISITLIST e on e.visitid = c.visitid ");
                strQuery.Append("left join  RNDMSTRATIFIEDFIELDDTL f on f.sectionid = c.sectionid and f.fieldid = b.fieldid and f.sectionid = b.sectionid and f.CODEVALUE = a.CodeValue ");
                strQuery.Append("where b.codelist != 'none' and b.controltype in ('Radio','ComboBox','ListBox','Slider','Grouping Slider','Grouping Slider','NumericScale','imagemap-singleselect') and e.visittype =3 ");
                strQuery.Append("and d.sectionid in(" + pstrSectionid + ") and b.fieldid in (" + pstrFieldid + ")");
                ldtblFields = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ExGetSections)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSections);
            }

            return ldtblFields;
        }
        #endregion GetSubGroup

        #region GetSubGroupCombDepth
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetSubGroupCombDepth
       Description   :Method to Get the sub group combination details
       Author        : Venkatesan K
       Arguments     : pstrTrialName,pstrSectionid,pstrFieldid
       Returns       : Datatable
       ----------------------------------------------------------------------------------------------
       */

        public DataTable GetSubGroupCombDepth(string pstrTrialName, string pstrSectionid, string pstrFieldid)
        {
            strQuery.Length = 0;
            DataTable ldtblFields = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Append("select distinct d.sectionlabel,d.sectionid,b.fieldname,b.fieldid,'' as codename,'' as CodeValue,'' as Weightage from CODELISTS a inner join ALLFIELDLIST b on a.codelistname = b.codelist ");
                strQuery.Append("inner join ALLVISITSECTIONSLIST c on b.sectionid = c.sectionid inner join ALLSECTIONLIST d on c.sectionid = d.sectionid inner join ALLVISITLIST e on e.visitid = c.visitid ");
                strQuery.Append("where b.codelist != 'none' and b.controltype in ('Radio','ComboBox','ListBox','Slider','Grouping Slider','Grouping Slider','NumericScale','imagemap-singleselect') and e.visittype =3 ");
                strQuery.Append("and d.sectionid in(" + pstrSectionid + ") and b.fieldid in (" + pstrFieldid + ")");
                ldtblFields = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ExGetSections)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSections);
            }

            return ldtblFields;
        }
        #endregion GetSubGroupCombDepth

        #region GetSiteListRandom
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetSiteListRandom
       Description : This method used to get Site List During Randomization
       Author : VENKATESAN.K
       Arguments : pstrTrialName
       Returns : datatable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public DataTable GetSiteListRandom(string pstrTrialName)
        {
            strQuery.Length = 0;
            DataTable ldtblSiteListRandom = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper();
                strQuery.Append("SELECT SITENAME,SITE.SITEID,'' AS NOOFSUBJECTS FROM SITE  INNER JOIN CTTRIALSITES ON CTTRIALSITES.SITEID = SITE.SITEID ");
                strQuery.Append(" INNER JOIN CTTRIALS ON CTTRIALS.TRIALID =  CTTRIALSITES.TRIALID WHERE CTTRIALS.TRIALNAME = '" + pstrTrialName + "'");
                ldtblSiteListRandom = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ExGetSections)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSections);
            }
            return ldtblSiteListRandom;
        }
        #endregion GetSiteListRandom

        #region GetPlanDetails
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetSiteListRandom
       Description : This method used to get randomized plan details to display
       Author : VENKATESAN.K
       Arguments : pstrTrialName
       Returns : NULL
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public void GetPlanDetails(string pstrTrialName, ref DataTable dtPlandtls, ref DataTable dtTreatment, ref DataTable dtSiteList, ref DataTable dtstratified, ref DataTable dtFieldList,
            ref DataTable dtCriteria)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection ldconRanPlan = null;
            IDbTransaction ldtrRanPlan = null;
            strQuery.Length = 0;
            try
            {
                ldconRanPlan = objDBHelper.GetConnObject();
                ldtrRanPlan = ldconRanPlan.BeginTransaction();
                strQuery.Append("SELECT SEEDNO,RANDOMTYPE,PERMUTATIONTYPE,IMBALANCEAMOUNT,TREATMENTCODEPATTERN, ");
                strQuery.Append(" RANDOMIZEBLOCKSIZE,SUBGROUPFACTOR,TOTALSUBJECTS,SUBGROUPTYPE,COMBINATIONDEPTH,CONTAINERALLOCATION FROM RNDMDTL");
                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = objDBHelper.ExecuteDataReader(strQuery.ToString(), objDBParam, ldtrRanPlan);
                dtPlandtls.Load(objIDReader);
                objIDReader.Close();
                int iSubGroupFactor = 0;
                if (dtPlandtls != null && dtPlandtls.Rows.Count > 0)
                    iSubGroupFactor = dtPlandtls.Rows[0]["SUBGROUPFACTOR"] == DBNull.Value ? 0 : Convert.ToInt16(dtPlandtls.Rows[0]["SUBGROUPFACTOR"]);

                strQuery.Length = 0;
                strQuery.Append("SELECT TREATMENTNAME,WEIGHTAGE,CAPSULESNEEDEDPERVISIT,CAPSULESPERCONTAINER FROM RNDMTREATMENTS");
                DBParameterCollection objDBParamTrt = new DBParameterCollection();
                IDataReader objIDReaderTrt = objDBHelper.ExecuteDataReader(strQuery.ToString(), objDBParamTrt, ldtrRanPlan);
                dtTreatment.Load(objIDReaderTrt);
                objIDReaderTrt.Close();

                if (iSubGroupFactor.Equals(1))//Site Factor
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT RNDMSITEINFO.SITEID,SITENAME,NOOFSUBJECTS FROM RNDMSITEINFO INNER JOIN SITE ON SITE.SITEID = RNDMSITEINFO.SITEID");
                    DBParameterCollection objDBParamSite = new DBParameterCollection();
                    IDataReader objIDReaderSite = objDBHelper.ExecuteDataReader(strQuery.ToString(), objDBParamSite, ldtrRanPlan);
                    dtSiteList.Load(objIDReaderSite);
                    objIDReaderSite.Close();
                }
                else if (iSubGroupFactor.Equals(2))//Field Factor
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT R.VISITID,R.SECTIONID,R.FIELDID,R.CODELISTNAME,C.CODENAME,R.CODEVALUE,NOOFSUBJECTS from RNDMFIELDINFO R INNER JOIN CODELISTS C ");
                    strQuery.Append(" ON  R.CODELISTNAME = C.CODELISTNAME  AND R.CODEVALUE = C.CODEVALUE");
                    DBParameterCollection objDBParamSite = new DBParameterCollection();
                    IDataReader objIDReaderfield = objDBHelper.ExecuteDataReader(strQuery.ToString(), objDBParamSite, ldtrRanPlan);
                    dtFieldList.Load(objIDReaderfield);
                    objIDReaderfield.Close();
                }
                string strSubgrp = dtPlandtls.Rows[0]["SUBGROUPTYPE"].ToString();
                if (strSubgrp == "Group by Combination Depth")
                {
                    strQuery.Length = 0;
                    strQuery.Append("select distinct d.sectionlabel,d.sectionid,b.fieldname,b.fieldid,'' as codename,'' as CodeValue,'' as Weightage from CODELISTS a inner join ALLFIELDLIST b on a.codelistname = b.codelist ");
                    strQuery.Append("inner join ALLVISITSECTIONSLIST c on b.sectionid = c.sectionid inner join ALLSECTIONLIST d on c.sectionid = d.sectionid inner join ALLVISITLIST e on e.visitid = c.visitid ");
                    strQuery.Append("where b.codelist != 'none' and b.controltype in ('Radio','ComboBox','ListBox','Slider','Grouping Slider','Grouping Slider','NumericScale','imagemap-singleselect') and e.visittype =3 ");
                    strQuery.Append("and d.sectionid in(SELECT DISTINCT SECTIONID FROM RNDMSTRATIFIEDFIELDDTL) and b.fieldid in (SELECT DISTINCT FIELDID FROM RNDMSTRATIFIEDFIELDDTL)");

                }
                else
                {
                    strQuery.Length = 0;
                    strQuery.Append("select d.sectionlabel,d.sectionid,b.fieldname,b.fieldid,a.codename,a.CodeValue,weightage as Weightage from CODELISTS a inner join ALLFIELDLIST b on a.codelistname = b.codelist ");
                    strQuery.Append("inner join ALLVISITSECTIONSLIST c on b.sectionid = c.sectionid inner join ALLSECTIONLIST d on c.sectionid = d.sectionid inner join ALLVISITLIST e on e.visitid = c.visitid ");
                    strQuery.Append("inner join  RNDMSTRATIFIEDFIELDDTL f on f.sectionid = c.sectionid and f.fieldid = b.fieldid and f.sectionid = b.sectionid and f.CODEVALUE = a.CodeValue ");
                    strQuery.Append("where b.codelist != 'none' and b.controltype in ('Radio','ComboBox','ListBox','Slider','Grouping Slider','Grouping Slider','NumericScale','imagemap-singleselect') and e.visittype =3 ");
                    strQuery.Append("and d.sectionid in(SELECT DISTINCT SECTIONID FROM RNDMSTRATIFIEDFIELDDTL) and b.fieldid in (SELECT DISTINCT FIELDID FROM RNDMSTRATIFIEDFIELDDTL)");
                }
                DBParameterCollection objDBStratified = new DBParameterCollection();
                IDataReader objIDDBStratified = objDBHelper.ExecuteDataReader(strQuery.ToString(), objDBStratified, ldtrRanPlan);
                dtstratified.Load(objIDDBStratified);
                objIDDBStratified.Close();

                try
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT PLANID,VISITID,SECTIONID,FIELDID,FIELDNAME,CODELISTNAME,CODEVALUE FROM RNDMCRITERIA");
                    DBParameterCollection objDBParamCri = new DBParameterCollection();
                    IDataReader objIDReaderCri = objDBHelper.ExecuteDataReader(strQuery.ToString(), objDBParamCri, ldtrRanPlan);
                    dtCriteria.Load(objIDReaderCri);
                    objIDReaderCri.Close();
                }
                catch
                {
                }
                ldtrRanPlan.Commit();
            }
            catch (Exception ExGetPlanDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPlanDetails);
            }
        }
        #endregion GetPlanDetails



        #region GetRandomizedSiteList
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetSiteListRandom
       Description : This method used to get Site List During Randomization
       Author : VENKATESAN.K
       Arguments : pstrTrialName
       Returns : datatable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public DataTable GetRandomizedSiteList(string pstrTrialName)
        {
            strQuery.Length = 0;
            DataTable ldtblSiteListRandom = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Append("SELECT RNDMSITEINFO.SITEID,SITENAME,NOOFSUBJECTS FROM RNDMSITEINFO INNER JOIN SITE ON SITE.SITEID = RNDMSITEINFO.SITEID ");
                ldtblSiteListRandom = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ExGetSections)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSections);
            }
            return ldtblSiteListRandom;
        }
        #endregion GetRandomizedSiteList
        #region GetRandomizedFieldList
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetRandomizedFieldList
       Description : This method used to get Field List During Randomization
       Author : VENKATESAN.K
       Arguments : pstrTrialName
       Returns : datatable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public DataTable GetRandomizedFieldList(string pstrTrialName)
        {
            strQuery.Length = 0;
            DataTable ldtblFieldListRandom = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Append("SELECT R.VISITID,R.SECTIONID,R.FIELDID,R.CODELISTNAME,C.CODENAME,R.CODEVALUE,NOOFSUBJECTS from RNDMFIELDINFO R INNER JOIN CODELISTS C ");
                strQuery.Append("ON  R.CODELISTNAME = C.CODELISTNAME  AND R.CODEVALUE = C.CODEVALUE");
                ldtblFieldListRandom = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ExGetSections)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSections);
            }
            return ldtblFieldListRandom;
        }
        #endregion GetRandomizedSiteList

        #region GetSelectedFieldList
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetSelectedFieldList
       Description : This method used to get Field List During Randomization
       Author : VENKATESAN.K
       Arguments : pstrTrialName
       Returns : datatable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public DataTable GetSelectedFieldList(string pstrTrialName, string pstrVisitId, string pstrSectionId, string pstrFieldId)
        {
            strQuery.Length = 0;
            DataTable ldtblFieldListRandom = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Append("SELECT CODENAME,CODELISTNAME,CODEVALUE,'' NOOFSUBJECTS FROM CODELISTS C INNER JOIN ALLFIELDLIST F ");
                strQuery.Append(" ON C.CODELISTNAME=F.CODELIST AND F.SECTIONID=" + pstrSectionId + " AND F.FIELDID=" + pstrFieldId);
                ldtblFieldListRandom = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ExGetSections)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSections);
            }
            return ldtblFieldListRandom;
        }
        #endregion GetSelectedFieldList



        #region GetRandomizedFieldList
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetRandomizedFieldList
       Description : This method used to get Field List During Randomization
       Author : VENKATESAN.K
       Arguments : pstrTrialName
       Returns : datatable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public DataTable GetFieldListToRandomize(string pstrTrialName)
        {
            strQuery.Length = 0;
            DataTable ldtblFieldListRandom = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper().Equals(Common.SQLSERVERDB))
                {

                    strQuery.Append(" select distinct (cast(v.VISITID as varchar)+'-'+cast(f.sectionid as varchar)+'-'+cast(f.fieldid as varchar)+'-'+cast(f.CODELIST as varchar)) as ID,fieldlabel as TEXT ");
                    strQuery.Append(" from ALLFIELDLIST F INNER JOIN ALLVISITSECTIONSLIST S on f.sectionid = s.sectionid  ");
                    strQuery.Append(" inner join ALLVISITLIST V on v.VISITID=s.VISITID and v.visittype=0  ");
                    strQuery.Append(" where codelist!='None' and controltype in ('Radio','ComboBox')  ");
                }
                else if (Configuration.DefaultConnection.ToUpper().Equals(Common.ORACLEDB))
                {
                    strQuery.Append(" select distinct (v.VISITID ||'-'||f.sectionid||'-'||f.fieldid||'-'||f.CODELIST)  ");
                    strQuery.Append(" as ID,fieldlabel as TEXT  from ALLFIELDLIST F INNER JOIN ALLVISITSECTIONSLIST S on f.sectionid = s.sectionid   ");
                    strQuery.Append(" inner join ALLVISITLIST V on v.VISITID=s.VISITID and v.visittype=0    ");
                    strQuery.Append(" where codelist!='None' and controltype in ('Radio','ComboBox')  ");
                }

                ldtblFieldListRandom = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ExGetSections)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSections);
            }
            return ldtblFieldListRandom;
        }
        #endregion GetRandomizedSiteList
        #region GenerateRanPlan
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GenerateRanPlan
       Description : This method used to generate random plan
       Author : VENKATESAN.K
       Arguments : pstrTrialName,pintseed,pstrRanType,pstrPermType,pintsub,pintimbamount,pstrPrefix,pstrSuffix,pintBlkSize,pblnSiteRandom,pstrSubGrp,pstrComDepth,pdtblTreatment,pdtblSiteList,pdtblStratified
       Returns : bool
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public bool GenerateRanPlan(string pstrTrialName, int pintseed, string pstrRanType, string pstrPermType, int pintsub, int pintimbamount, string pstrTrCode,
            int pintBlkSize, string pstrSubGroupFactor, string pstrSubGrp, string pstrComDepth, string ConAllocation, DataTable pdtblTreatment,
            DataTable pdtblSiteList, DataTable pdtblStratified, DataTable pdtblFieldList, DataTable pdtblCriteriaList)
        {
            bool lblnResult = true;
            strQuery.Length = 0;
            int lintValue = 0;
            int lintPlanID = 0;
            int ltreatmentValue = 0;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection ldconInsertGenerateRanPlan = null;
            IDbTransaction ldtrInsertGenerateRanPlan = null;

            try
            {
                ldconInsertGenerateRanPlan = objDBHelper.GetConnObject();
                ldtrInsertGenerateRanPlan = ldconInsertGenerateRanPlan.BeginTransaction();
                if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    strQuery.Append("SELECT NEXT VALUE FOR RANDOMPLAN_SEQ AS PLANID");
                else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    strQuery.Append("SELECT  RANDOMPLAN_SEQ.NEXTVAL FROM DUAL");
                lintPlanID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertGenerateRanPlan));
                strQuery.Length = 0;
                if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                {
                    strQuery.Append("INSERT INTO RNDMDTL(PLANID,SEEDNO,RANDOMTYPE,PERMUTATIONTYPE,TOTALSUBJECTS,IMBALANCEAMOUNT,TREATMENTCODEPATTERN,RANDOMIZEBLOCKSIZE,SUBGROUPFACTOR,SUBGROUPTYPE,COMBINATIONDEPTH,CONTAINERALLOCATION,MODIFIEDDATE)");
                    strQuery.Append(" VALUES ('" + lintPlanID + "'," + pintseed + ",'" + pstrRanType + "','" + pstrPermType + "'," + pintsub + "," + pintimbamount + ",'" + pstrTrCode + "', ");
                    strQuery.Append("" + pintBlkSize + ",'" + pstrSubGroupFactor + "','" + pstrSubGrp + "','" + pstrComDepth + "','" + ConAllocation + "',convert(datetime,'" + lstrUTCDateTime + "'))");
                }
                else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                {
                    strQuery.Append("INSERT INTO RNDMDTL(PLANID,SEEDNO,RANDOMTYPE,PERMUTATIONTYPE,TOTALSUBJECTS,IMBALANCEAMOUNT,TREATMENTCODEPATTERN,RANDOMIZEBLOCKSIZE,SUBGROUPFACTOR,SUBGROUPTYPE,COMBINATIONDEPTH,CONTAINERALLOCATION,MODIFIEDDATE)");
                    strQuery.Append(" VALUES ('" + lintPlanID + "'," + pintseed + ",'" + pstrRanType + "','" + pstrPermType + "'," + pintsub + "," + pintimbamount + ",'" + pstrTrCode + "', ");
                    strQuery.Append("" + pintBlkSize + ",'" + pstrSubGroupFactor + "','" + pstrSubGrp + "','" + pstrComDepth + "','" + ConAllocation + "',to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'))");
                }
                lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);

                if (pdtblTreatment.Rows.Count >= 1)
                {
                    int intNoofContainers = 0;
                    if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    {
                        foreach (DataRow row in pdtblTreatment.Rows)
                        {

                            strQuery.Length = 0;
                            string strweightage = string.Empty;
                            string strCapPerVisit = string.Empty;
                            string strCapPerContainer = string.Empty;
                            if (Convert.ToString(row["Weightage(Ratio)"]) == "")
                                strweightage = null;
                            else
                                strweightage = row["Weightage(Ratio)"].ToString();
                            if (Convert.ToString(row["Capsules Per Visit"]) == "")
                                strCapPerVisit = null;
                            else
                                strCapPerVisit = row["Capsules Per Visit"].ToString();
                            if (Convert.ToString(row["Capsules Per Bottle"]) == "")
                                strCapPerContainer = null;
                            else
                                strCapPerContainer = row["Capsules Per Bottle"].ToString();
                            if (Convert.ToString(row["Capsules Per Bottle"]) != "" && Convert.ToString(row["Capsules Per Visit"]) != "")
                                intNoofContainers = Convert.ToInt16(Math.Ceiling(Convert.ToDecimal(row["Capsules Per Visit"]) / Convert.ToDecimal(row["Capsules Per Bottle"])));
                            else
                                intNoofContainers = 0;
                            strQuery.Append("SELECT NEXT VALUE FOR RANDOMTREATMENT_SEQ AS PLANID");
                            ltreatmentValue = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertGenerateRanPlan));
                            strQuery.Length = 0;
                            strQuery.Append("INSERT INTO RNDMTREATMENTS(PLANID,TREATMENTID,TREATMENTNAME,WEIGHTAGE,CAPSULESNEEDEDPERVISIT,CAPSULESPERCONTAINER,CONTAINERALLOCATION,MODIFIEDDATE)");
                            strQuery.Append("VALUES ('" + lintPlanID + "','" + ltreatmentValue + "','" + Convert.ToString(row["Treatment Name"]) + "','" + Convert.ToDecimal(strweightage) + "','" + Convert.ToInt16(strCapPerVisit) + "','" + Convert.ToInt16(strCapPerContainer) + "','" + intNoofContainers + "',convert(datetime,'" + lstrUTCDateTime + "'))");
                            lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                        }
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    {
                        foreach (DataRow row in pdtblTreatment.Rows)
                        {
                            strQuery.Length = 0;
                            string strweightage = string.Empty;
                            string strCapPerVisit = string.Empty;
                            string strCapPerContainer = string.Empty;
                            if (Convert.ToString(row["Weightage(Ratio)"]) == "")
                                strweightage = null;
                            else
                                strweightage = row["Weightage(Ratio)"].ToString();
                            if (Convert.ToString(row["Capsules Per Visit"]) == "")
                                strCapPerVisit = null;
                            else
                                strCapPerVisit = row["Capsules Per Visit"].ToString();
                            if (Convert.ToString(row["Capsules Per Bottle"]) == "")
                                strCapPerContainer = null;
                            else
                                strCapPerContainer = row["Capsules Per Bottle"].ToString();
                            if (Convert.ToString(row["Capsules Per Bottle"]) != "" && Convert.ToString(row["Capsules Per Visit"]) != "")
                                intNoofContainers = Convert.ToInt16(Math.Ceiling(Convert.ToDecimal(row["Capsules Per Visit"]) / Convert.ToDecimal(row["Capsules Per Bottle"])));
                            else
                                intNoofContainers = 0;
                            strQuery.Append("SELECT  RANDOMTREATMENT_SEQ.NEXTVAL FROM DUAL");
                            ltreatmentValue = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertGenerateRanPlan));
                            strQuery.Length = 0;
                            strQuery.Append("INSERT INTO RNDMTREATMENTS(PLANID,TREATMENTID,TREATMENTNAME,WEIGHTAGE,CAPSULESNEEDEDPERVISIT,CAPSULESPERCONTAINER,CONTAINERALLOCATION,MODIFIEDDATE)");
                            strQuery.Append("VALUES ('" + lintPlanID + "','" + ltreatmentValue + "','" + Convert.ToString(row["Treatment Name"]) + "','" + Convert.ToDecimal(strweightage) + "','" + Convert.ToInt16(strCapPerVisit) + "','" + Convert.ToInt16(strCapPerContainer) + "','" + intNoofContainers + "',to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'))");
                            lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);

                        }
                    }

                }

                if (pdtblSiteList.Rows.Count >= 1)
                {
                    foreach (DataRow row in pdtblSiteList.Rows)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO RNDMSITEINFO(PLANID,SITEID,NOOFSUBJECTS)");
                        strQuery.Append("VALUES ('" + lintPlanID + "','" + row["SiteID"] + "'," + row["No.of Subjects"] + ")");
                        lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                    }
                }
                //Randomization Criteria
                if (pdtblFieldList.Rows.Count >= 1)
                {
                    foreach (DataRow row in pdtblFieldList.Rows)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO RNDMFIELDINFO(PLANID,VISITID,SECTIONID,FIELDID,CODELISTNAME,CODEVALUE,NOOFSUBJECTS)");
                        strQuery.Append("VALUES ('" + lintPlanID + "','" + row["VISITID"] + "','" + row["SECTIONID"] + "','" + row["FIELDID"] + "','" + row["CODELISTNAME"] + "','" + row["CODEVALUE"] + "'," + row["NOOFSUBJECTS"] + ")");
                        lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                    }
                }

                if (pdtblStratified.Rows.Count >= 1)
                {
                    if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    {
                        foreach (DataRow row in pdtblStratified.Rows)
                        {
                            strQuery.Length = 0;
                            string strweightage = string.Empty;
                            string strCodeValue = string.Empty;
                            if (Convert.ToString(row["Weightage %"]) == "")
                                strweightage = null;
                            else
                                strweightage = row["Weightage %"].ToString();
                            if (Convert.ToString(row["Code Value"]) == "")
                                strCodeValue = null;
                            else
                                strCodeValue = row["Code Value"].ToString();
                            strQuery.Append("INSERT INTO RNDMSTRATIFIEDFIELDDTL(PLANID,SECTIONID,FIELDID,CODEVALUE,WEIGHTAGE,MODIFIEDDATE)");
                            strQuery.Append("VALUES ('" + lintPlanID + "','" + row["Section ID"] + "','" + row["Field ID"] + "','" + Convert.ToInt16(strCodeValue) + "'," + Convert.ToInt16(strweightage) + ",convert(datetime,'" + lstrUTCDateTime + "'))");
                            lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                        }
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    {
                        foreach (DataRow row in pdtblStratified.Rows)
                        {
                            strQuery.Length = 0;
                            string strweightage = string.Empty;
                            string strCodeValue = string.Empty;
                            if (Convert.ToString(row["Weightage %"]) == "")
                                strweightage = null;
                            else
                                strweightage = row["Weightage %"].ToString();
                            if (Convert.ToString(row["Code Value"]) == "")
                                strCodeValue = null;
                            else
                                strCodeValue = row["Code Value"].ToString();
                            strQuery.Append("INSERT INTO RNDMSTRATIFIEDFIELDDTL(PLANID,SECTIONID,FIELDID,CODEVALUE,WEIGHTAGE,MODIFIEDDATE)");
                            strQuery.Append("VALUES ('" + lintPlanID + "','" + row["Section ID"] + "','" + row["Field ID"] + "','" + Convert.ToInt16(strCodeValue) + "'," + Convert.ToInt16(strweightage) + ",to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'))");
                            lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                        }
                    }
                }

                if (pdtblCriteriaList.Rows.Count >= 1)
                {
                    foreach (DataRow row in pdtblCriteriaList.Rows)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO RNDMCRITERIA(PLANID,VISITID,SECTIONID,FIELDID,FIELDNAME,CODELISTNAME,CODEVALUE)");
                        strQuery.Append("VALUES ('" + lintPlanID + "','" + row["VISITID"] + "','" + row["SECTIONID"] + "','" + row["FIELDID"] + "','" + row["FIELDNAME"] + "','" + row["CODELISTNAME"] + "','" + row["CODEVALUE"] + "')");
                        lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                    }
                }

                ldtrInsertGenerateRanPlan.Commit();
                lblnResult = true;
            }
            catch (Exception ExGenerateRanPlan)
            {
                lblnResult = false;
                if (ldtrInsertGenerateRanPlan != null)
                    ldtrInsertGenerateRanPlan.Rollback();
                AccLogHandler.LogException(pstrTrialName, ExGenerateRanPlan);
            }
            return lblnResult;
        }
        #endregion GenerateRanPlan

        #region UpdateRanPlan
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : UpdateRanPlan
       Description : This method used to update generated  random plan
       Author : VENKATESAN.K
       Arguments : pstrTrialName,pintseed,pstrRanType,pstrPermType,pintsub,pintimbamount,pstrPrefix,pstrSuffix,pintBlkSize,pblnSiteRandom,pstrSubGrp,pstrComDepth,pdtblTreatment,pdtblSiteList,pdtblStratified
       Returns : bool
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public bool UpdateRanPlan(string pstrTrialName, int pintseed, string pstrRanType, string pstrPermType, int pintsub, int pintimbamount, string pstrTrCode, int pintBlkSize,
           string pstrSubGroupFactor, string pstrSubGrp, string pstrComDepth, string pstrConAllocation, DataTable pdtblTreatment, DataTable pdtblSiteList,
            DataTable pdtblStratified, DataTable pdtblFieldList, DataTable pdtblCriteriaList)
        {
            bool lblnResult = true;
            strQuery.Length = 0;
            int lintValue = 0;
            int lintPlanID = 0;
            int lintTrtID = 0;
            int ltreatmentValue = 0;
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection ldconInsertGenerateRanPlan = null;
            IDbTransaction ldtrInsertGenerateRanPlan = null;
            try
            {
                ldconInsertGenerateRanPlan = objDBHelper.GetConnObject();
                ldtrInsertGenerateRanPlan = ldconInsertGenerateRanPlan.BeginTransaction();
                strQuery.Append("SELECT  PLANID FROM RNDMDTL");
                lintPlanID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertGenerateRanPlan));
                strQuery.Length = 0;
                if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                {
                    strQuery.Append("UPDATE RNDMDTL SET SEEDNO = " + pintseed + " ,RANDOMTYPE = '" + pstrRanType + "',PERMUTATIONTYPE = '" + pstrPermType + "',TOTALSUBJECTS = " + pintsub + ",");
                    strQuery.Append(" IMBALANCEAMOUNT = " + pintimbamount + ",TREATMENTCODEPATTERN = '" + pstrTrCode + "', ");
                    strQuery.Append(" RANDOMIZEBLOCKSIZE = " + pintBlkSize + " , SUBGROUPFACTOR = '" + pstrSubGroupFactor + "',SUBGROUPTYPE = '" + pstrSubGrp + "',COMBINATIONDEPTH = '" + pstrComDepth + "',CONTAINERALLOCATION = '" + pstrConAllocation + "',");
                    strQuery.Append(" MODIFIEDDATE = convert(datetime,'" + lstrUTCDateTime + "') WHERE PLANID =  '" + lintPlanID + "'");
                }
                else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                {
                    strQuery.Append("UPDATE RNDMDTL SET SEEDNO = " + pintseed + " ,RANDOMTYPE = '" + pstrRanType + "',PERMUTATIONTYPE = '" + pstrPermType + "',TOTALSUBJECTS = " + pintsub + ",");
                    strQuery.Append(" IMBALANCEAMOUNT = " + pintimbamount + ",TREATMENTCODEPATTERN = '" + pstrTrCode + "', ");
                    strQuery.Append(" RANDOMIZEBLOCKSIZE = " + pintBlkSize + " , SUBGROUPFACTOR = '" + pstrSubGroupFactor + "',SUBGROUPTYPE = '" + pstrSubGrp + "',COMBINATIONDEPTH = '" + pstrComDepth + "',CONTAINERALLOCATION = '" + pstrConAllocation + "',");
                    strQuery.Append(" MODIFIEDDATE = to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') WHERE PLANID =  '" + lintPlanID + "'");
                }
                lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);

                strQuery.Length = 0;
                if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    strQuery.Append("SELECT TOP 1 TREATMENTID FROM RNDMTREATMENTS");
                else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    strQuery.Append("SELECT  TREATMENTID FROM RNDMTREATMENTS WHERE ROWNUM = 1");
                lintTrtID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertGenerateRanPlan));
                if (lintTrtID == 0)
                {
                    if (pdtblTreatment.Rows.Count >= 1)
                    {
                        int intNoofContainers = 0;
                        if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                        {
                            foreach (DataRow row in pdtblTreatment.Rows)
                            {
                                strQuery.Length = 0;
                                string strweightage = string.Empty;
                                string strCapPerVisit = string.Empty;
                                string strCapPerContainer = string.Empty;
                                if (Convert.ToString(row["Weightage(Ratio)"]) == "")
                                    strweightage = null;
                                else
                                    strweightage = row["Weightage(Ratio)"].ToString();
                                if (Convert.ToString(row["Capsules Per Visit"]) == "")
                                    strCapPerVisit = null;
                                else
                                    strCapPerVisit = row["Capsules Per Visit"].ToString();
                                if (Convert.ToString(row["Capsules Per Bottle"]) == "")
                                    strCapPerContainer = null;
                                else
                                    strCapPerContainer = row["Capsules Per Bottle"].ToString();
                                if (Convert.ToString(row["Capsules Per Bottle"]) != "" && Convert.ToString(row["Capsules Per Visit"]) != "")
                                    intNoofContainers = Convert.ToInt16(Math.Ceiling(Convert.ToDecimal(row["Capsules Per Visit"]) / Convert.ToDecimal(row["Capsules Per Bottle"])));
                                else
                                    intNoofContainers = 0;

                                strQuery.Append("SELECT NEXT VALUE FOR RANDOMTREATMENT_SEQ AS PLANID");
                                ltreatmentValue = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertGenerateRanPlan));
                                strQuery.Length = 0;
                                strQuery.Append("INSERT INTO RNDMTREATMENTS(PLANID,TREATMENTID,TREATMENTNAME,WEIGHTAGE,CAPSULESNEEDEDPERVISIT,CAPSULESPERCONTAINER,CONTAINERALLOCATION,MODIFIEDDATE)");
                                strQuery.Append("VALUES ('" + lintPlanID + "','" + ltreatmentValue + "','" + Convert.ToString(row["Treatment Name"]) + "','" + Convert.ToDecimal(strweightage) + "','" + Convert.ToInt16(strCapPerVisit) + "','" + Convert.ToInt16(strCapPerContainer) + "','" + intNoofContainers + "',convert(datetime,'" + lstrUTCDateTime + "'))");
                                lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                            }
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                        {
                            foreach (DataRow row in pdtblTreatment.Rows)
                            {
                                strQuery.Length = 0;
                                string strweightage = string.Empty;
                                string strCapPerVisit = string.Empty;
                                string strCapPerContainer = string.Empty;
                                if (Convert.ToString(row["Weightage(Ratio)"]) == "")
                                    strweightage = null;
                                else
                                    strweightage = row["Weightage(Ratio)"].ToString();
                                if (Convert.ToString(row["Capsules Per Visit"]) == "")
                                    strCapPerVisit = null;
                                else
                                    strCapPerVisit = row["Capsules Per Visit"].ToString();
                                if (Convert.ToString(row["Capsules Per Bottle"]) == "")
                                    strCapPerContainer = null;
                                else
                                    strCapPerContainer = row["Capsules Per Bottle"].ToString();
                                if (Convert.ToString(row["Capsules Per Bottle"]) != "" && Convert.ToString(row["Capsules Per Visit"]) != "")
                                    intNoofContainers = Convert.ToInt16(Math.Ceiling(Convert.ToDecimal(row["Capsules Per Visit"]) / Convert.ToDecimal(row["Capsules Per Bottle"])));
                                else
                                    intNoofContainers = 0;                           
                              
                                strQuery.Append("SELECT  RANDOMTREATMENT_SEQ.NEXTVAL FROM DUAL");
                                ltreatmentValue = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrInsertGenerateRanPlan));
                                strQuery.Length = 0;
                                strQuery.Append("INSERT INTO RNDMTREATMENTS(PLANID,TREATMENTID,TREATMENTNAME,WEIGHTAGE,CAPSULESNEEDEDPERVISIT,CAPSULESPERCONTAINER,CONTAINERALLOCATION,MODIFIEDDATE)");
                                strQuery.Append("VALUES ('" + lintPlanID + "','" + ltreatmentValue + "','" + Convert.ToString(row["Treatment Name"]) + "','" + Convert.ToDecimal(strweightage) + "','" + Convert.ToInt16(strCapPerVisit) + "','" + Convert.ToInt16(strCapPerContainer) + "','" + intNoofContainers + "',to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'))");
                                lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                            }
                        }

                    }
                }
                else
                {
                    strQuery.Length = 0;
                    strQuery.Append("DELETE FROM RNDMTREATMENTS");
                    lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                    if (pdtblTreatment.Rows.Count >= 1)
                    {
                        int TrtId = lintTrtID;
                        int lintRow = 0;
                        int intNoofContainers = 0;
                        if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                        {

                            foreach (DataRow row in pdtblTreatment.Rows)
                            {
                                TrtId = TrtId + lintRow;
                                strQuery.Length = 0;
                                string strweightage = string.Empty;
                                string strCapPerVisit = string.Empty;
                                string strCapPerContainer = string.Empty;
                                if (Convert.ToString(row["Weightage(Ratio)"]) == "")
                                    strweightage = null;
                                else
                                    strweightage = row["Weightage(Ratio)"].ToString();
                                if (Convert.ToString(row["Capsules Per Visit"]) == "")
                                    strCapPerVisit = null;
                                else
                                    strCapPerVisit = row["Capsules Per Visit"].ToString();
                                if (Convert.ToString(row["Capsules Per Bottle"]) == "")
                                    strCapPerContainer = null;
                                else
                                    strCapPerContainer = row["Capsules Per Bottle"].ToString();
                                if (Convert.ToString(row["Capsules Per Bottle"]) != "" && Convert.ToString(row["Capsules Per Visit"]) != "")
                                    intNoofContainers = Convert.ToInt16(Math.Ceiling(Convert.ToDecimal(row["Capsules Per Visit"]) / Convert.ToDecimal(row["Capsules Per Bottle"])));
                                else
                                    intNoofContainers = 0;

                                strQuery.Append("INSERT INTO RNDMTREATMENTS(PLANID,TREATMENTID,TREATMENTNAME,WEIGHTAGE,CAPSULESNEEDEDPERVISIT,CAPSULESPERCONTAINER,CONTAINERALLOCATION,MODIFIEDDATE)");
                                strQuery.Append("VALUES ('" + lintPlanID + "','" + TrtId + "','" + Convert.ToString(row["Treatment Name"]) + "','" + Convert.ToDecimal(strweightage) + "','" + Convert.ToInt16(strCapPerVisit) + "','" + Convert.ToInt16(strCapPerContainer) + "','" + intNoofContainers + "',convert(datetime,'" + lstrUTCDateTime + "'))");
                                lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                                lintRow = lintRow + 1;
                            }
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                        {
                            foreach (DataRow row in pdtblTreatment.Rows)
                            {
                                TrtId = TrtId + lintRow;
                                strQuery.Length = 0;
                                string strweightage = string.Empty;
                                string strCapPerVisit = string.Empty;
                                string strCapPerContainer = string.Empty;
                                if (Convert.ToString(row["Weightage(Ratio)"]) == "")
                                    strweightage = null;
                                else
                                    strweightage = row["Weightage(Ratio)"].ToString();
                                if (Convert.ToString(row["Capsules Per Visit"]) == "")
                                    strCapPerVisit = null;
                                else
                                    strCapPerVisit = row["Capsules Per Visit"].ToString();
                                if (Convert.ToString(row["Capsules Per Bottle"]) == "")
                                    strCapPerContainer = null;
                                else
                                    strCapPerContainer = row["Capsules Per Bottle"].ToString();
                                if (Convert.ToString(row["Capsules Per Bottle"]) != "" && Convert.ToString(row["Capsules Per Visit"]) != "")
                                    intNoofContainers = Convert.ToInt16(Math.Ceiling(Convert.ToDecimal(row["Capsules Per Visit"]) / Convert.ToDecimal(row["Capsules Per Bottle"])));
                                else
                                    intNoofContainers = 0;

                                strQuery.Append("INSERT INTO RNDMTREATMENTS(PLANID,TREATMENTID,TREATMENTNAME,WEIGHTAGE,CAPSULESNEEDEDPERVISIT,CAPSULESPERCONTAINER,CONTAINERALLOCATION,MODIFIEDDATE)");
                                strQuery.Append("VALUES ('" + lintPlanID + "','" + TrtId + "','" + Convert.ToString(row["Treatment Name"]) + "','" + Convert.ToDecimal(strweightage) + "','" + Convert.ToInt16(strCapPerVisit) + "','" + Convert.ToInt16(strCapPerContainer) + "','" + intNoofContainers + "',to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'))");
                                lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                                lintRow = lintRow + 1;
                            }
                        }

                    }
                }
                strQuery.Length = 0;
                strQuery.Append("DELETE FROM RNDMSITEINFO");
                lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                if (pdtblSiteList.Rows.Count >= 1)
                {
                    foreach (DataRow row in pdtblSiteList.Rows)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO RNDMSITEINFO(PLANID,SITEID,NOOFSUBJECTS)");
                        strQuery.Append("VALUES ('" + lintPlanID + "','" + row["SiteID"] + "'," + row["No.of Subjects"] + ")");
                        lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                    }
                }

                //Field Factor
                strQuery.Length = 0;
                strQuery.Append("DELETE FROM RNDMFIELDINFO");
                lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                if (pdtblFieldList.Rows.Count >= 1)
                {
                    foreach (DataRow row in pdtblFieldList.Rows)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO RNDMFIELDINFO(PLANID,VISITID,SECTIONID,FIELDID,CODELISTNAME,CODEVALUE,NOOFSUBJECTS)");
                        strQuery.Append("VALUES ('" + lintPlanID + "','" + row["VISITID"] + "','" + row["SECTIONID"] + "','" + row["FIELDID"] + "','" + row["CODELISTNAME"] + "','" + row["CODEVALUE"] + "'," + row["NOOFSUBJECTS"] + ")");
                        lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                    }
                }

                //Uncomment when stratified is included
                strQuery.Length = 0;
                strQuery.Append("DELETE FROM RNDMSTRATIFIEDFIELDDTL");
                lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                if (pdtblStratified.Rows.Count >= 1)
                {
                    if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    {
                        foreach (DataRow row in pdtblStratified.Rows)
                        {
                            strQuery.Length = 0;
                            string strweightage = string.Empty;
                            string strCodeValue = string.Empty;
                            if (Convert.ToString(row["Weightage %"]) == "")
                                strweightage = null;
                            else
                                strweightage = row["Weightage %"].ToString();
                            if (Convert.ToString(row["Code Value"]) == "")
                                strCodeValue = null;
                            else
                                strCodeValue = row["Code Value"].ToString();
                            strQuery.Append("INSERT INTO RNDMSTRATIFIEDFIELDDTL(PLANID,SECTIONID,FIELDID,CODEVALUE,WEIGHTAGE,MODIFIEDDATE)");
                            strQuery.Append("VALUES ('" + lintPlanID + "','" + row["Section ID"] + "','" + row["Field ID"] + "','" + Convert.ToInt16(strCodeValue) + "'," + Convert.ToDecimal(strweightage) + ",convert(datetime,'" + lstrUTCDateTime + "'))");
                            lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                        }
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    {
                        foreach (DataRow row in pdtblStratified.Rows)
                        {
                            strQuery.Length = 0;
                            string strweightage = string.Empty;
                            string strCodeValue = string.Empty;
                            if (Convert.ToString(row["Weightage %"]) == "")
                                strweightage = null;
                            else
                                strweightage = row["Weightage %"].ToString();
                            if (Convert.ToString(row["Code Value"]) == "")
                                strCodeValue = null;
                            else
                                strCodeValue = row["Code Value"].ToString();
                            strQuery.Append("INSERT INTO RNDMSTRATIFIEDFIELDDTL(PLANID,SECTIONID,FIELDID,CODEVALUE,WEIGHTAGE,MODIFIEDDATE)");
                            strQuery.Append("VALUES ('" + lintPlanID + "','" + row["Section ID"] + "','" + row["Field ID"] + "','" + Convert.ToInt16(strCodeValue) + "'," + Convert.ToDecimal(strweightage) + ",to_date('" + lstrUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'))");
                            lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                        }
                    }

                }


                //Randomization Criteria
                strQuery.Length = 0;
                strQuery.Append("DELETE FROM RNDMCRITERIA");
                lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);
                if (pdtblCriteriaList.Rows.Count >= 1)
                {
                    foreach (DataRow row in pdtblCriteriaList.Rows)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO RNDMCRITERIA(PLANID,VISITID,SECTIONID,FIELDID,FIELDNAME,CODELISTNAME,CODEVALUE)");
                        strQuery.Append("VALUES ('" + lintPlanID + "','" + row["VISITID"] + "','" + row["SECTIONID"] + "','" + row["FIELDID"] + "','" + row["FIELDNAME"] + "','" + row["CODELISTNAME"] + "','" + row["CODEVALUE"] + "')");
                        lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrInsertGenerateRanPlan);

                    }
                }
                ldtrInsertGenerateRanPlan.Commit();
                lblnResult = true;
            }
            catch (Exception ExGenerateRanPlan)
            {
                lblnResult = false;
                if (ldtrInsertGenerateRanPlan != null)
                    ldtrInsertGenerateRanPlan.Rollback();
                AccLogHandler.LogException(pstrTrialName, ExGenerateRanPlan);
            }
            return lblnResult;
        }
        #endregion UpdateRanPlan

        #region GetRandomizedSubjects

        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetRandomizedSubjects
         Description : This method used to get Randmized subjects
         Author : VENKATESAN.K
         Arguments : pstrtrialname,pstrAdditionalWhereCondition,pstrSortExpression,pintStartNum,pintEndNum,pstrpatient,intTotalRecords
         Returns : datatable
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public DataTable GetRandomizedSubjects(string pstrtrialname, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int pintTotalRecords)
        {
            DataTable ldtblTrials = null;
            try
            {
                pintTotalRecords = 0;
                DBHelper objDBHelper = new DBHelper(pstrtrialname);
                strQuery.Length = 0;

                strQuery.Append("SELECT  RNDMID,RNDMNUM,SITEIDENTIFIER,SITEID,SUBJECTID,CRFOBJECTID,TREATMENTID,MODIFIEDDATE,\"COMMENT\",STATUS, RANK,TOTALROWCOUNT FROM   ");
                strQuery.Append("( SELECT RS.RNDMID,RS.RNDMNUM,SITE.SITEIDENTIFIER,SITE.SITEID,C.SUBJECTID,RS.CRFOBJECTID,RP.TREATMENTID,RS.MODIFIEDDATE,\"COMMENT\",RP.STATUS,  ");
                strQuery.Append("ROW_NUMBER() OVER (ORDER BY RS.CRFOBJECTID ASC) AS RANK,COUNT(RS.RNDMID) OVER (ORDER BY RS.RNDMID RANGE BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING) TOTALROWCOUNT  ");
                strQuery.Append("FROM RNDMSUBJECTLIST  RS INNER JOIN CRFDATA C ON C.CRFOBJECTID = RS.CRFOBJECTID INNER JOIN SITE ON SITE.SITEID = C.SITEID   ");
                strQuery.Append("INNER JOIN RNDMPLAN RP ON RS.RNDMID = RP.RNDMID ");

                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    strQuery.Append(pstrAdditionalWhereCondition);
                }
                strQuery.Append("  )A WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                strQuery.Append(" Order By Rank ASC ");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());

                if (ldtblTrials != null && ldtblTrials.Rows.Count > 0)
                {
                    pintTotalRecords = Convert.ToInt32(ldtblTrials.Rows[0]["TOTALROWCOUNT"]);
                    ldtblTrials.Columns.Remove("TOTALROWCOUNT");
                }
                return ldtblTrials;
            }
            catch (Exception ExGetAllClientList)
            {
                AccLogHandler.LogException(pstrtrialname, ExGetAllClientList);
            }
            return null;
        }
        #endregion GetRandomizedSubjects
        #region GetRandomizationNum
        public string GetRandomizationNum(string pstrtrialname, string pstrCRFOBJECTID)
        {
            string strRandamizationNumber = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrtrialname);
                strQuery.Length = 0;
                strQuery.Append("SELECT  RNDMNUM FROM RNDMSUBJECTLIST WHERE CRFOBJECTID= " + pstrCRFOBJECTID);


                object oReturn = objDBHelper.ExecuteScalar(strQuery.ToString());
                if (oReturn != null)
                    strRandamizationNumber = Convert.ToString(oReturn);
            }
            catch (Exception ExGetAllClientList)
            {
                AccLogHandler.LogException(pstrtrialname, ExGetAllClientList);
            }
            return strRandamizationNumber;
        }
        #endregion

        #region RansubCnt

        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : RansubCnt
         Description : This method used to get Randomized subject cnt 
         Author : VENKATESAN.K
         Arguments : pstrtrialname
         Returns : int
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public int RansubCnt(string pstrtrialname)
        {
            int lintSubCnt = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrtrialname);
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) CRFOBJECTID FROM RNDMSUBJECTLIST");
                lintSubCnt = Convert.ToInt16(objDBHelper.ExecuteScalar(strQuery.ToString()));
                return lintSubCnt;
            }
            catch (Exception ExGetAllClientList)
            {
                AccLogHandler.LogException(pstrtrialname, ExGetAllClientList);
            }
            return lintSubCnt;
        }
        #endregion RansubCnt

        #region RanPlanCnt

        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetRandomizedSubjects
         Description : This method used to get randomization plan generated or not
         Author : VENKATESAN.K
         Arguments : pstrtrialname
         Returns : int
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public int RanPlanCnt(string pstrtrialname)
        {
            int lintPlanrcnt = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrtrialname);
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) PLANID FROM RNDMDTL");
                lintPlanrcnt = Convert.ToInt16(objDBHelper.ExecuteScalar(strQuery.ToString()));
                return lintPlanrcnt;
            }
            catch (Exception ExGetAllClientList)
            {
                AccLogHandler.LogException(pstrtrialname, ExGetAllClientList);
            }
            return lintPlanrcnt;
        }
        #endregion RanPlanCnt

        #region RejectRandomization

        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : RejectRandomization
         Description : This method used to reject randomized subjects
         Author : VENKATESAN.K
         Arguments : pstrAdditionalWhereCondition,pstrSortExpression,pintStartNum,pintEndNum,pstrpatient,intTotalRecords
         Returns : bool
         --------------------------------------------------------------------------------------------------------------------------------
         */
        public bool RejectRandomization(string pstrtrialname, string pstrRandomno, string pstrcomments, string pstrsubid, string pstrdevicetype, string pstrversionid, string pstrlanguauge, string pstrloginid)
        {
            bool lblnResult = true;
            int lintValue = 0;
            string lstrcrfobjid = string.Empty;
            AuditTrails objAudit = new AuditTrails();
            DBHelper objDBHelper = new DBHelper(pstrtrialname);
            IDbConnection ldconRejectRandomization = null;
            IDbTransaction ldtrRejectRandomization = null;
            try
            {
                ldconRejectRandomization = objDBHelper.GetConnObject();
                ldtrRejectRandomization = ldconRejectRandomization.BeginTransaction();
                strQuery.Length = 0;
                strQuery.Append("UPDATE RNDMPLAN SET STATUS = 'Rejected' WHERE RNDMID = '" + pstrRandomno + "'");
                lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrRejectRandomization);

                strQuery.Length = 0;
                strQuery.Append("UPDATE RNDMSUBJECTLIST SET COMMENT='" + pstrcomments + "' WHERE RNDMID = '" + pstrRandomno + "'");
                lintValue = objDBHelper.ExecuteNonQuery(strQuery.ToString(), ldtrRejectRandomization);

                strQuery.Length = 0;
                strQuery.Append("SELECT CRFOBJECTID FROM CRFDATA WHERE SUBJECTID = '" + pstrsubid + "'");
                lstrcrfobjid = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString(), ldtrRejectRandomization));

                objAudit.LogCRFAuditTrails(pstrtrialname, pstrlanguauge, lstrcrfobjid, "", "", "", "", pstrversionid, pstrloginid, "A", pstrdevicetype, "", "", "RES_LBL_REJECTED", pstrcomments, objDBHelper, ldtrRejectRandomization);

                ldtrRejectRandomization.Commit();
                lblnResult = true;
            }
            catch (Exception ExRejectRandomization)
            {
                lblnResult = false;
                if (ldtrRejectRandomization != null)
                    ldtrRejectRandomization.Rollback();
                AccLogHandler.LogException(pstrtrialname, ExRejectRandomization);
            }
            return lblnResult;
        }
        #endregion RejectRandomization


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetNextRandomNumber
        Description : This method used to get Next Unique Random Number
        Author : Tarlana Suresh Kumar
        Arguments : pintSeed, pstrPreFix, pstrPostFix, pdicSubjDtls
        Returns : string - returns unique random number on success else Empty
        --------------------------------------------------------------------------------------------------------------------------------
        */
        internal string GetNextRandomNumber(ref RndmDtls prndmDtls, Dictionary<string, SubjectWiseRndmDtls> pdicSubjDtls)
        {
            try
            {
                int? pintSeed = mobjRanPlanDtls.intSeed;
                string pstrPreFix = "";// mobjRanPlanDtls.strTreatmentCodePrefix; 
                string pstrPostFix = "";//mobjRanPlanDtls.strTreatmentCodeSuffix;
                int lintSeed = 0;
                if (pintSeed == null)
                    lintSeed = (int)DateTime.Now.Ticks & 0x0000FFFF;
                else
                    lintSeed = pintSeed.Value;

                int lintMax = 9999;
                int lintMin = 1;
                if (pdicSubjDtls.Count < 9999)
                {
                    lintMin = 1;
                    lintMax = 9999;
                }
                else if (pdicSubjDtls.Count < 99999)
                {
                    lintMin = 9999;
                    lintMax = 99999;
                }
                else
                {
                    lintMin = 99999;
                    lintMax = 999999999;
                }

                //Get the next unique random number as per timestamp
                string lstrRanNum = string.Empty;
                Random rand1 = new Random(lintSeed);
                int iRanNum = 0;
                do
                {
                    iRanNum = rand1.Next(lintMin, lintMax); // To generate random number between two numbers.
                    lstrRanNum = string.Format("{0}{1:0000}{2}", pstrPreFix, iRanNum, pstrPostFix);

                    // Check if the generated number exists in the list or not. if exist generate new number otherwise break.
                    if (pdicSubjDtls.Keys.Contains(lstrRanNum) == false)
                        break;

                } while (true);

                return lstrRanNum; //iRanNum;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : SaveRndmPlanDtlsToDB
       Description : This method used to save the randomization plan details to Database.
       Author : Tarlana Suresh Kumar
       Arguments : pstrTrialNm, objDBHelper, plstTreatments
       Returns : bool - returns true on success otherwise false
       --------------------------------------------------------------------------------------------------------------------------------
       */
        internal bool SaveRndmPlanDtlsToDB(string pstrTrialNm, ref DBHelper objDBHelper, ref List<Treatment> plstTreatments)
        {
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            StringBuilder lstrbSQL = new StringBuilder();

            try
            {
                string strTimestamp = string.Format("{0}-{1:00}-{2:00}", DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day);
                string strTreamentID = string.Empty;
                string lstrRanIDNew = string.Empty;
                string strBlockID = "0";
                string strBlockSeqNo = "0";
                string strStatusNew = "NotRandomized";

                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();

                foreach (Treatment t in plstTreatments)
                {
                    lstrRanIDNew = t.strRandomID;

                    if (t.intSiteID == null)
                        strTreamentID = t.intTreatementID.ToString();
                    else
                    {
                        strTreamentID = string.Format("{0}.{1}", t.intTreatementID, t.intSiteID);

                        // strBlockID = t.intSiteID.ToString();//Debug 00000
                        // strBlockSeqNo = t.intTreatementID.ToString();
                    }

                    strBlockID = t.intBlockID.ToString();
                    strBlockSeqNo = t.intBlockSeqID.ToString();

                    EncryptString(pstrTrialNm, lstrRanIDNew, ref strTreamentID);
                    EncryptString(pstrTrialNm, lstrRanIDNew, ref strBlockID);
                    EncryptString(pstrTrialNm, lstrRanIDNew, ref strBlockSeqNo);
                    strTreamentID = strTreamentID.Replace("'", "''");
                    strBlockID = strBlockID.Replace("'", "''");
                    strBlockSeqNo = strBlockSeqNo.Replace("'", "''");

                    lstrbSQL.Length = 0;
                    lstrbSQL.Append("insert into RNDMPLAN(RNDMID,TREATMENTID,BLOCKID,BLOCKSEQID,MODIFIEDDATE,STATUS)");
                    lstrbSQL.AppendFormat(" values('{0}','{1}','{2}','{3}','{4}','{5}')", lstrRanIDNew, strTreamentID, strBlockID, strBlockSeqNo, strTimestamp, strStatusNew);
                    objDBHelper.ExecuteNonQuery(lstrbSQL.ToString(), dtrUpdate);
                }

                dtrUpdate.Commit();
                return true;
            }
            catch (Exception ex)
            {
                dtrUpdate.Rollback();
            }
            return false;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : AppendRecordsToPlan
        Description : This method used to appedb records to plan(dicRanNums).
        Author : Tarlana Suresh Kumar
        Arguments : pstrTrialNm, dicRanNums, dicSitewiseSubCnt, objDBHelper
        Returns : bool - returns true on success otherwise false
        --------------------------------------------------------------------------------------------------------------------------------
        */
        internal bool AppendRecordsToSimplePlan(string pstrTrialNm, ref Dictionary<string, SubjectWiseRndmDtls> dicRanNums,
            ref Dictionary<int, int> dicSitewiseSubCnt, ref DBHelper objDBHelper)
        {
            List<Treatment> lstTs = new List<Treatment>();
            int lintSiteID = -1;
            foreach (var objSiteWiseSubCnt in dicSitewiseSubCnt)
            {
                lintSiteID = objSiteWiseSubCnt.Key;

                int lintRanSubCnt = objSiteWiseSubCnt.Value;// objRanPlanDtls.intNoOfSubjects;

                //if (objRanPlanDtls.blnSiteWiseRan == false)
                {
                    int lintRandomizedTreamentCnt = 0;

                    int lintTCnt = 0;
                    string strTimestamp = string.Format("{0}-{1:00}-{2:00}", DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day);
                    foreach (Treatment t in mobjRanPlanDtls.lstTreatments)
                    {
                        if (t.dblWeitage > 0)
                        {
                            lintTCnt = Convert.ToInt32((lintRanSubCnt * t.dblWeitage) / mobjRanPlanDtls.dblTotalWeitage);
                            lintTCnt = lintTCnt;
                            for (int i = 0; i < lintTCnt; i++)
                            {
                                Treatment tmp = new Treatment();
                                tmp.strRandomID = GetNextRandomNumber(ref mobjRanPlanDtls, dicRanNums);
                                tmp.intTreatementID = t.intTreatementID;

                                if (mobjRanPlanDtls.intSiteWiseRan == 0)
                                    tmp.intSiteID = null;
                                else
                                    tmp.intSiteID = lintSiteID;

                                lintRandomizedTreamentCnt++;
                                if (lintRandomizedTreamentCnt > lintRanSubCnt)
                                    break;

                                lstTs.Add(tmp);
                                dicRanNums.Add(tmp.strRandomID, null);
                            }
                        }
                    }

                    for (int idx = 0; idx < (lintRanSubCnt - lintRandomizedTreamentCnt); idx++)
                    {
                        Treatment tmp = new Treatment();
                        tmp.strRandomID = GetNextRandomNumber(ref mobjRanPlanDtls, dicRanNums);
                        int iTmp = idx % mobjRanPlanDtls.lstTreatments.Count;
                        tmp.intTreatementID = mobjRanPlanDtls.lstTreatments[iTmp].intTreatementID;
                        tmp.intContainerNOs = mobjRanPlanDtls.lstTreatments[iTmp].intContainerNOs;
                        lstTs.Add(tmp);
                        dicRanNums.Add(tmp.strRandomID, null);
                    }
                } // end of for - Sitewise sub Cnt
                // Generate Random number
                // Prepare Treatment List
                // suffel     
            } // end of for loop SitewiseSubCnt

            // Save to DB.
            SaveRndmPlanDtlsToDB(pstrTrialNm, ref objDBHelper, ref lstTs);
            return true;
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : AppendRecordsToBlockRndmPlan
       Description : This method used to add records to block randomization paln(dicRanNums).
       Author : Tarlana Suresh Kumar
       Arguments : pstrTrialNm, dicRanNums, dicSitewiseSubCnt, objDBHelper
       Returns : bool - returns true on success otherwise false
       --------------------------------------------------------------------------------------------------------------------------------
       */
        internal bool AppendRecordsToBlockRndmPlan(string pstrTrialNm, ref Dictionary<string, SubjectWiseRndmDtls> dicRanNums,
            ref Dictionary<int, int> dicSitewiseSubCnt,
            ref DBHelper objDBHelper)
        {
            List<Treatment> lstTs = new List<Treatment>();
            int lintSiteID = -1;

            try
            {
                Dictionary<string, int> pdicTreatementMaping = new Dictionary<string, int>();
                List<string> plstUniPeruBlocks = new List<string>();
                GetUniquePerumulationBlocksAndTreatmentMapping(ref pdicTreatementMaping, ref plstUniPeruBlocks);

                int lintBlockID = 0;

                //Get the new block id
                string lstrBlockID = string.Empty;
                foreach (var v in dicRanNums.Values)
                {
                    lstrBlockID = v.strBlockID;
                    DecryptString(pstrTrialNm, v.strBlockID, ref lstrBlockID);
                    lintBlockID = Math.Max(lintBlockID, Convert.ToInt32(lstrBlockID));
                }


                foreach (var objSiteWiseSubCnt in dicSitewiseSubCnt)
                {
                    lintSiteID = objSiteWiseSubCnt.Key;

                    int lintRanSubCnt = objSiteWiseSubCnt.Value;// objRanPlanDtls.intNoOfSubjects;

                    string strTimestamp = string.Format("{0}-{1:00}-{2:00}", DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day);

                    int lintRandomizedTreamentCnt = 0;

                    do
                    {
                        Random rnd = new Random();
                        int idxRnd = rnd.Next(0, plstUniPeruBlocks.Count);
                        string lstrTBlock = plstUniPeruBlocks[idxRnd];
                        char[] larrchrT = lstrTBlock.ToCharArray();

                        lintBlockID++;
                        for (int i = 0; i < larrchrT.Length; i++)
                        {
                            Treatment tmp = new Treatment();
                            tmp.strRandomID = GetNextRandomNumber(ref mobjRanPlanDtls, dicRanNums);

                            string strTChr = new string(larrchrT[i], 1);
                            tmp.intTreatementID = pdicTreatementMaping[strTChr];

                            if (mobjRanPlanDtls.intSiteWiseRan == 0)
                                tmp.intSiteID = null;
                            else
                                tmp.intSiteID = lintSiteID;

                            tmp.intBlockSeqID = i + 1;
                            tmp.intBlockID = lintBlockID;
                            lstTs.Add(tmp);
                            dicRanNums.Add(tmp.strRandomID, null);
                            lintRandomizedTreamentCnt++;
                        }

                        //lintRandomizedTreamentCnt += plstUniPeruBlocks.Count;
                        if (lintRandomizedTreamentCnt >= lintRanSubCnt || larrchrT.Length < 1)
                            break;

                    } while (true);
                } // end of for loop SitewiseSubCnt

                // Save to DB.
                SaveRndmPlanDtlsToDB(pstrTrialNm, ref objDBHelper, ref lstTs);
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        static void GenerateUniquePermutationBlocks(char[] elementsList, int startIndex, ref List<string> llstBlocks)
        {
            if (startIndex == elementsList.Length)
            {
                StringBuilder strBldr = new StringBuilder();
                //int iBlockSqID = 0;
                foreach (char element in elementsList)
                {
                    strBldr.Append(element);
                    //strBldr.Append(" " + element);
                    //strBldr.AppendFormat(" {0} - {1} - {2}", element, iBlockID, iBlockSqID);
                    //iBlockSqID++;
                }

                string lstrT = strBldr.ToString();
                if (llstBlocks.Contains(lstrT) == false)
                    llstBlocks.Add(lstrT);

                //strBldr.AppendLine("");
            }
            else
            {
                for (int tempIndex = startIndex; tempIndex <= elementsList.Length - 1; tempIndex++)
                {
                    Swap(ref elementsList[startIndex], ref elementsList[tempIndex]);

                    GenerateUniquePermutationBlocks(elementsList, (startIndex + 1), ref llstBlocks);

                    Swap(ref elementsList[startIndex], ref elementsList[tempIndex]);
                }
            }

            //return strBldr.ToString();
        }

        static void Swap(ref char Char1, ref char Char2)
        {
            char tempElement = Char1;
            Char1 = Char2;
            Char2 = tempElement;
        }

        void GetUniquePerumulationBlocksAndTreatmentMapping(ref Dictionary<string, int> dicTreatementMaping, ref List<string> llstUniPeruBlocks)
        {
            StringBuilder lstrbT = new StringBuilder();

            char[] larrChrT = new char[] { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L' };
            //Block Size should be multiples of treaments.
            int iCnt = mobjRanPlanDtls.intBlockSize / mobjRanPlanDtls.lstTreatments.Count;
            for (int i = 0; i < iCnt; i++)
            {
                int idx = 0;
                foreach (var v in mobjRanPlanDtls.lstTreatments)
                {
                    if (i == 0)
                        dicTreatementMaping.Add(larrChrT[idx].ToString(), v.intTreatementID);

                    lstrbT.Append(larrChrT[idx]);
                    idx++;
                }
            }

            GenerateUniquePermutationBlocks(lstrbT.ToString().ToCharArray(), 0, ref llstUniPeruBlocks);
        }

        public bool GenerateRandomizationPlan(string pstrTrialNm)
        {
            // Treatment Weightage Applicable only for Balanced Perumulation Type.
            // Site wise randomization.
            DBHelper objDBHelper = new DBHelper(pstrTrialNm);
            if (false == LoadRandomizationDetails(pstrTrialNm, ref objDBHelper))
                return false;

            int lintRetVal = Convert2Int(objDBHelper.ExecuteScalar("select count(*) from RNDMSUBJECTLIST"), 0);
            if (lintRetVal < 1)
                objDBHelper.ExecuteNonQuery("delete from RNDMPLAN");

            if (mobjRanPlanDtls.PermType == PermutationType.Balanced)
            {
                if (mobjRanPlanDtls.intSiteWiseRan == 0)
                    mobjRanPlanDtls.dicSitewiseSubCnt.Add(-1, mobjRanPlanDtls.intNoOfSubjects);

                if (mobjRanPlanDtls.RndType == RndmType.Simple)
                {
                    Dictionary<string, SubjectWiseRndmDtls> dicRanNums = new Dictionary<string, SubjectWiseRndmDtls>();

                    AppendRecordsToSimplePlan(pstrTrialNm, ref dicRanNums, ref mobjRanPlanDtls.dicSitewiseSubCnt, ref objDBHelper);

                    if (mobjRanPlanDtls.intSiteWiseRan == 0)
                        mobjRanPlanDtls.dicSitewiseSubCnt.Clear();
                }
                else if (mobjRanPlanDtls.RndType == RndmType.Block)
                {
                    // Generate unique perumulation blocks


                    Dictionary<string, SubjectWiseRndmDtls> dicRanNums = new Dictionary<string, SubjectWiseRndmDtls>();
                    AppendRecordsToBlockRndmPlan(pstrTrialNm, ref dicRanNums, ref mobjRanPlanDtls.dicSitewiseSubCnt, ref objDBHelper);
                    // randomly pick - add random perumulation blcoks either site wise or trial leven , till max count
                    // initialize site id, block iD and sequence numbers
                    // Save to DB.
                }
            }
            return true;
        }

        public DataTable GetRndmSubjectsDtls(string pstrtrialname)
        {
            DataTable ldtblTrials = null;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrtrialname);
                StringBuilder strQuery = new StringBuilder();
                strQuery.Append("SELECT RNDMSUBJECTLIST.RNDMID,SITE.SITEID,");
                strQuery.Append(" RNDMPLAN.TREATMENTID,RNDMPLAN.STATUS");
                strQuery.Append(" FROM RNDMSUBJECTLIST");
                strQuery.Append(" INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = RNDMSUBJECTLIST.CRFOBJECTID");
                strQuery.Append(" INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID");
                strQuery.Append(" INNER JOIN RNDMPLAN ON RNDMPLAN.RNDMID = RNDMSUBJECTLIST.RNDMID");
                strQuery.Append(" ORDER BY RNDMSUBJECTLIST.MODIFIEDDATE DESC");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                return ldtblTrials;
            }
            catch (Exception ExGetAllClientList)
            {
                AccLogHandler.LogException(pstrtrialname, ExGetAllClientList);
            }
            return null;
        }

        public DataTable GetRandomizationPlanRecords(string pstrtrialname, ref Dictionary<string, SubjectWiseRndmDtls> dicSubjDtls, bool lblnAllRows)
        {
            DataTable ldtblTrials = null;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrtrialname);
                StringBuilder strQuery = new StringBuilder();

                strQuery.Append("select RNDMID,TREATMENTID,STATUS,BLOCKID,BLOCKSEQID,MODIFIEDDATE from RNDMPLAN "); //where 

                if (lblnAllRows == false)
                    strQuery.Append(" where status='NotRandomized'");

                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                if (ldtblTrials != null)
                {
                    string lstrRndId = string.Empty;
                    string lstrStatus = string.Empty;
                    string lstrDecryptStr = string.Empty;
                    string[] larrstrTmp = null;
                    foreach (DataRow dr in ldtblTrials.Rows)
                    {
                        SubjectWiseRndmDtls lobjSubDtls = new SubjectWiseRndmDtls();
                        lstrRndId = Convert.ToString(dr["RNDMID"]);
                        lobjSubDtls.strStatus = Convert.ToString(dr["STATUS"]).Trim().ToUpper();
                        lobjSubDtls.strTreatementID = dr["TREATMENTID"].ToString();
                        lobjSubDtls.strBlockID = dr["BLOCKID"].ToString();
                        lstrDecryptStr = lobjSubDtls.strTreatementID;
                        if (DecryptString(pstrtrialname, lstrRndId, ref lstrDecryptStr))
                            lobjSubDtls.strTreatementID = lstrDecryptStr;

                        larrstrTmp = lobjSubDtls.strTreatementID.Split('.');
                        if (larrstrTmp.Length == 2)
                        {
                            lobjSubDtls.strTreatementID = larrstrTmp[0];
                            lobjSubDtls.intSiteID = Convert.ToInt32(larrstrTmp[1]);
                        }

                        //Decript the treatment code
                        dicSubjDtls[lstrRndId] = lobjSubDtls;
                    }
                }
                return ldtblTrials;
            }
            catch (Exception ExGetAllClientList)
            {
                AccLogHandler.LogException(pstrtrialname, ExGetAllClientList);
            }
            return null;
        }

        public bool GetRandNums(string pstrtrialname, ref Dictionary<string, string> dicRandNums)
        {
            DataTable ldtblTrials = null;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrtrialname);
                StringBuilder strQuery = new StringBuilder();
                strQuery.Append("select RNDMID, RNDMNUM from RNDMSUBJECTLIST");
                ldtblTrials = objDBHelper.FillDataTable(strQuery.ToString());
                if (ldtblTrials != null)
                {
                    string lstrRndId = string.Empty;
                    string lstrRndNum = string.Empty;
                    foreach (DataRow dr in ldtblTrials.Rows)
                    {
                        lstrRndId = Convert.ToString(dr["RNDMID"]);
                        lstrRndNum = Convert.ToString(dr["RNDMNUM"]);
                        dicRandNums.Add(lstrRndNum, lstrRndId);
                    }
                }
                return true;
            }
            catch (Exception ExGetAllClientList)
            {
                AccLogHandler.LogException(pstrtrialname, ExGetAllClientList);
            }
            return false;
        }
        public static bool DecryptString(string pstrTrialName, string pstrPassPhrase, ref string pstrCipherText)
        {
            // return true;
            try
            {
                string lstrSalt = "42F97B9FBF96421A8D3746790795DA3A";
                string lstrIV = "07904D2A29154B0489ACB7065167C536";
                //pstrPassPhrase = string.Format("{0}.{1}", pstrTrialName, pstrPassPhrase);
                // Get the complete stream of bytes that represent:
                // [32 bytes of Salt] + [32 bytes of IV] + [n bytes of CipherText]
                var cipherTextBytesWithSaltAndIv = Convert.FromBase64String(pstrCipherText);
                // Get the saltbytes by extracting the first 32 bytes from the supplied cipherText bytes.
                var saltStringBytes = Encoding.ASCII.GetBytes(lstrSalt);// cipherTextBytesWithSaltAndIv.Take(Keysize / 8).ToArray();
                // Get the IV bytes by extracting the next 32 bytes from the supplied cipherText bytes.
                var ivStringBytes = Encoding.ASCII.GetBytes(lstrIV);// cipherTextBytesWithSaltAndIv.Skip(Keysize / 8).Take(Keysize / 8).ToArray();
                // Get the actual cipher text bytes by removing the first 64 bytes from the cipherText string.
                var cipherTextBytes = cipherTextBytesWithSaltAndIv;// Encoding.ASCII.GetBytes(cipherTextBytesWithSaltAndIv); // cipherTextBytesWithSaltAndIv.Skip((Keysize / 8) * 2).Take(cipherTextBytesWithSaltAndIv.Length - ((Keysize / 8) * 2)).ToArray();

                using (var password = new Rfc2898DeriveBytes(pstrPassPhrase, saltStringBytes, DERIVATIONITERATIONS))
                {
                    var keyBytes = password.GetBytes(KEYSIZE / 8);
                    using (var symmetricKey = new RijndaelManaged())
                    {
                        symmetricKey.BlockSize = 256;
                        symmetricKey.Mode = CipherMode.CBC;
                        symmetricKey.Padding = PaddingMode.PKCS7;
                        using (var decryptor = symmetricKey.CreateDecryptor(keyBytes, ivStringBytes))
                        {
                            using (var memoryStream = new MemoryStream(cipherTextBytes))
                            {
                                using (var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                                {
                                    var plainTextBytes = new byte[cipherTextBytes.Length];
                                    var decryptedByteCount = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length);
                                    memoryStream.Close();
                                    cryptoStream.Close();
                                    pstrCipherText = Encoding.UTF8.GetString(plainTextBytes, 0, decryptedByteCount);
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
            return false;
        }

        private static byte[] Generate256BitsOfRandomEntropy()
        {
            var randomBytes = new byte[32]; // 32 Bytes will give us 256 bits.
            using (var rngCsp = new RNGCryptoServiceProvider())
            {
                // Fill the array with cryptographically secure random bytes.
                rngCsp.GetBytes(randomBytes);
            }
            return randomBytes;
        }

        internal static bool EncryptString(string pstrTrialName, string pstrPassPhrase, ref string pstrTxtToEncry)
        {
            //return true;
            try
            {
                //pstrPassPhrase = string.Format("{0}.{1}", pstrTrialName, pstrPassPhrase);
                // Salt and IV is randomly generated each time, but is preprended to encrypted cipher text
                // so that the same Salt and IV values can be used when decrypting.
                string lstrSalt = "42F97B9FBF96421A8D3746790795DA3A";
                string lstrIV = "07904D2A29154B0489ACB7065167C536";
                var saltStringBytes = Encoding.ASCII.GetBytes(lstrSalt);// Generate256BitsOfRandomEntropy();
                var ivStringBytes = Encoding.ASCII.GetBytes(lstrIV);//Generate256BitsOfRandomEntropy();
                var plainTextBytes = Encoding.UTF8.GetBytes(pstrTxtToEncry);
                using (var password = new Rfc2898DeriveBytes(pstrPassPhrase, saltStringBytes, DERIVATIONITERATIONS))
                {
                    var keyBytes = password.GetBytes(KEYSIZE / 8);
                    using (var symmetricKey = new RijndaelManaged())
                    {
                        symmetricKey.BlockSize = 256;
                        symmetricKey.Mode = CipherMode.CBC;
                        symmetricKey.Padding = PaddingMode.PKCS7;
                        using (var encryptor = symmetricKey.CreateEncryptor(keyBytes, ivStringBytes))
                        {
                            using (var memoryStream = new MemoryStream())
                            {
                                using (var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                                {
                                    cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
                                    cryptoStream.FlushFinalBlock();
                                    // Create the final bytes as a concatenation of the random salt bytes, the random iv bytes and the cipher bytes.
                                    var cipherTextBytes = memoryStream.ToArray();
                                    //var cipherTextBytes = saltStringBytes;
                                    //cipherTextBytes = cipherTextBytes.Concat(ivStringBytes).ToArray();
                                    //cipherTextBytes = cipherTextBytes.Concat(memoryStream.ToArray()).ToArray();
                                    memoryStream.Close();
                                    cryptoStream.Close();
                                    pstrTxtToEncry = Convert.ToBase64String(cipherTextBytes);
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
            return false;
        }

        protected static double Convert2Double(object oVal, double dDefVal)
        {
            try
            {
                if (oVal == DBNull.Value)
                    return dDefVal;

                string strVal = oVal.ToString();
                if (strVal.Length < 1)
                    return dDefVal;

                return Convert.ToDouble(oVal);
            }
            catch (Exception)
            {
                return dDefVal;
            }
        }

        internal bool GetTreatmentDetails(string pstrTrialName, ref DBHelper objDBHelper, ref List<Treatment> plstTreatments)
        {
            DataTable ldtblTrials = null;
            try
            {
                ldtblTrials = objDBHelper.FillDataTable("SELECT TREATMENTID,TREATMENTNAME,WEIGHTAGE,MODIFIEDDATE,CONTAINERALLOCATION FROM RNDMTREATMENTS order by TREATMENTID");
                if (ldtblTrials != null)
                {
                    if (ldtblTrials.Rows != null)
                    {
                        foreach (DataRow dr in ldtblTrials.Rows)
                        {
                            Treatment tr = new Treatment();
                            tr.intTreatementID = Convert.ToInt32(dr["TREATMENTID"]);
                            tr.strTreatementName = Convert.ToString(dr["TREATMENTNAME"]);
                            tr.dblWeitage = Convert2Double(dr["WEIGHTAGE"], 0);
                            //DSM Changes
                            tr.intContainerNOs = dr["CONTAINERALLOCATION"] == DBNull.Value ? 0 : Convert.ToInt32(dr["CONTAINERALLOCATION"]);

                            plstTreatments.Add(tr);
                        }
                    }
                }
                return true;
            }
            catch (Exception ExGetAllClientList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetAllClientList);
            }
            return false;
        }

        internal int GetRandomSamplingIndex(string pstrTrialNm, ref List<Treatment> plstTreatments)
        {
            try
            {
                Random rand1 = new Random((int)DateTime.Now.Ticks & 0x0000FFFF);
                int lintTreatmentID = rand1.Next(0, plstTreatments.Count);
                return lintTreatmentID;// plstTreatments[lintTreatmentID].intTreatementID;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialNm, ex);
            }
            return -1;
        }

        protected static int Convert2Int(object oVal, int iDefVal)
        {
            try
            {
                if (oVal == DBNull.Value)
                    return iDefVal;

                string strVal = oVal.ToString();
                if (strVal.Length < 1)
                    return iDefVal;

                return Convert.ToInt32(oVal);
            }
            catch (Exception)
            {
                return iDefVal;
            }
        }

        // The main function that prints all combinations of size r
        // in []arr of size n. This function mainly uses combinationUtil()
        void GenerateCombinations(char[] arr, int r, ref List<string> llstSubGrp)
        {
            /* usage 
           int[] arr = { 1, 2, 3, 4, 5 };
           int r = 2;
           GenerateCombinations(arr, r);
           MessageBox.Show(strBldr.ToString()); */

            // A temporary array to store all combination one by one
            char[] data = new char[r];

            // Print all combination using temprary array '[]data'
            GenerateAllPossibleCombinations(arr, r, 0, data, 0, ref llstSubGrp);
        }

        /* []arr  ---> Input Array
           r      ---> Size of a combination to be printed
           index  ---> Current index in []data
           []data ---> Temporary array to store current combination
           i      ---> index of current element in []arr     */
        // Program to print all combination of size r in an array of size n
        void GenerateAllPossibleCombinations(char[] arr, int r, int index, char[] data, int i, ref List<string> llstSubGrp)
        {
            int n = arr.Length;
            // Current cobination is ready, print it
            if (index == r)
            {
                StringBuilder lstrbSubGrp = new StringBuilder();
                for (int j = 0; j < r; j++)
                {
                    lstrbSubGrp.Append(data[j]);
                    //   printf("%d ", data[j]);
                    //strBldr.AppendFormat("{0}", data[j]);
                }
                // printf("\n");
                // strBldr.Append("\n");

                string lstrT = lstrbSubGrp.ToString();
                if (llstSubGrp.Contains(lstrT) == false)
                    llstSubGrp.Add(lstrT);

                return;
            }

            // When no more elements are there to put in []data
            if (i >= n)
                return;

            // current is included, put next at next location
            data[index] = arr[i];
            GenerateAllPossibleCombinations(arr, r, index + 1, data, i + 1, ref llstSubGrp);

            // current is excluded, replace it with next (Note that
            // i+1 is passed, but index is not changed)
            GenerateAllPossibleCombinations(arr, r, index, data, i + 1, ref llstSubGrp);
        }

        internal RandCodePatternDtls GetRandCodePatternDtlsObject(int pintEType, ref List<RandCodePatternDtls> lstCodePatternDtls)
        {
            if (lstCodePatternDtls == null)
                return null;
            foreach (RandCodePatternDtls rcpd in lstCodePatternDtls)
            {
                if (rcpd.iElementType == pintEType)
                    return rcpd;
            }
            RandCodePatternDtls pobjTmp = new RandCodePatternDtls(pintEType, "", -1);
            lstCodePatternDtls.Add(pobjTmp);
            return pobjTmp;
        }
        internal bool ParseRandomizationCodePattern(ref RndmDtls prndmDtls, out string pstrErrorText)
        {
            pstrErrorText = "Randomization code pattern can't be blank";
            try
            {
                string pstrRandCodePattern = prndmDtls.strTreatmentCodePattern;
                if (pstrRandCodePattern == null || pstrRandCodePattern.Length < 1)
                    return false;
                List<RandCodePatternDtls> lstCodePatternDtls = prndmDtls.lstCodePatternDtls;
                lstCodePatternDtls.Clear();
                string[] lstrRandEle = pstrRandCodePattern.Split('+');
                int iEleCnt = lstrRandEle.Count();
                int iRandCodePatternEleCombination = 0;
                string lstrFormatVal = string.Empty;
                string lstrPrevFormatVal = string.Empty;
                RandCodePatternDtls codePatternDtls = null;
                for (int i = 0; i < iEleCnt; i++)
                {
                    if (lstrRandEle[i] != null && lstrRandEle[i].Trim().Length > 0)
                    {
                        lstrRandEle[i] = lstrRandEle[i].Trim();
                        codePatternDtls = null;
                        lstrFormatVal = string.Empty;
                        if (lstrRandEle[i].ToLower() == "randid")
                        {
                            iRandCodePatternEleCombination = iRandCodePatternEleCombination | BF_RANDID;
                            codePatternDtls = GetRandCodePatternDtlsObject(BF_RANDID, ref lstCodePatternDtls);
                        }
                        else if (lstrRandEle[i].ToLower() == "siteid")
                        {
                            iRandCodePatternEleCombination = iRandCodePatternEleCombination | BF_SITEID;
                            codePatternDtls = GetRandCodePatternDtlsObject(BF_SITEID, ref lstCodePatternDtls);
                        }
                        else if (lstrRandEle[i].ToLower() == "sitewisecounter")
                        {
                            iRandCodePatternEleCombination = iRandCodePatternEleCombination | BF_SITEIWISECOUNTER;
                            codePatternDtls = GetRandCodePatternDtlsObject(BF_SITEIWISECOUNTER, ref lstCodePatternDtls);
                        }
                        else if (lstrRandEle[i].ToLower() == "subjectcounter")
                        {
                            iRandCodePatternEleCombination = iRandCodePatternEleCombination | BF_SUBJECTCOUNTER;
                            codePatternDtls = GetRandCodePatternDtlsObject(BF_SUBJECTCOUNTER, ref lstCodePatternDtls);
                        }
                        else //string Constant
                        {
                            int iLen = lstrRandEle[i].Length;
                            int idx = lstrRandEle[i].LastIndexOf('#');
                            if (iLen > 1 && idx > -1 && (iLen - 1) == idx)
                                lstrPrevFormatVal = lstrRandEle[i].Substring(0, lstrRandEle[i].Length - 1);
                            else
                            {
                                iRandCodePatternEleCombination = iRandCodePatternEleCombination | BF_CONSTVAL;
                                codePatternDtls = new RandCodePatternDtls(BF_CONSTVAL, lstrFormatVal, -1);
                                codePatternDtls.strElementValue = lstrRandEle[i].Trim();
                                lstCodePatternDtls.Add(codePatternDtls);
                            }
                        }
                        if (codePatternDtls != null)
                        {
                            codePatternDtls.strElementFormat = lstrPrevFormatVal;
                            lstrPrevFormatVal = "";
                        }
                    }
                }

                //Check for mandator field combination
                if (
                    ((iRandCodePatternEleCombination & BF_RANDID) != 0) ||
                    ((iRandCodePatternEleCombination & BF_SUBJECTCOUNTER) != 0) ||
                    ((iRandCodePatternEleCombination & (BF_SITEID | BF_SITEIWISECOUNTER)) != 0)
                    )
                {
                    pstrErrorText = "";
                    return true;
                }
                else
                {
                    pstrErrorText = "Randomization code pattern should have one of the following combinations to uniquly identify record:\nRandID, \nSiteID + SiteCounter\nSubjectCounter";
                    return false;
                }
            }
            catch (Exception ex)
            {
                pstrErrorText = "Exception in Parsing Parsing RandomizationCodePattern :" + ex.Message;
            }
            return false;
        }
        internal bool LoadRandomizationDetails(string pstrTrialNm, ref DBHelper pobjDBHelpe)
        {
            if (mobjRanPlanDtls.lstTreatments != null)
                return true; // already loaded so return;

            DataTable ldtblTrials = null;
            try
            {

                ldtblTrials = pobjDBHelpe.FillDataTable("select * from RNDMDTL");
                if (ldtblTrials == null || ldtblTrials.Rows == null || ldtblTrials.Rows.Count < 1)
                    return false;

                DataRow dr = ldtblTrials.Rows[0];

                //mobjRanPlanDtls. blnSite WiseRan = Convert.ToBoolean(dr["SITEWISERANDOMIZATION"]);
                mobjRanPlanDtls.intSiteWiseRan = Convert2Int(dr["SUBGROUPFACTOR"], mobjRanPlanDtls.intSiteWiseRan);
                mobjRanPlanDtls.intNoOfSubjects = Convert2Int(dr["TOTALSUBJECTS"], mobjRanPlanDtls.intNoOfSubjects);
                //mobjRanPlanDtls.strTreatmentCodePrefix = dr["TREATMENTCODEPREFIX"].ToString();
                mobjRanPlanDtls.strTreatmentCodePattern = dr["TREATMENTCODEPATTERN"].ToString();

                // Parse Treatment Code Pattern
                string lstrErrorCode = string.Empty;
                ParseRandomizationCodePattern(ref mobjRanPlanDtls, out lstrErrorCode);
                mobjRanPlanDtls.intSeed = (dr["SEEDNO"] == DBNull.Value ? mobjRanPlanDtls.intSeed : Convert.ToInt32(dr["SEEDNO"]));

                //Debug defaults
                //objRanPlanDtls.blnSiteWiseRan = true;


                string lstrTmp = dr["RANDOMTYPE"].ToString().Trim().ToLower();
                if (lstrTmp == "simple")
                    mobjRanPlanDtls.RndType = RndmType.Simple;
                else if (lstrTmp == "block")
                    mobjRanPlanDtls.RndType = RndmType.Block;
                else if (lstrTmp == "stratified")
                    mobjRanPlanDtls.RndType = RndmType.Statified;
                else
                    return false;

                lstrTmp = dr["PERMUTATIONTYPE"].ToString().Trim().ToLower();
                if (lstrTmp == "random")
                    mobjRanPlanDtls.PermType = PermutationType.Rndm;
                else if (lstrTmp == "balanced")
                    mobjRanPlanDtls.PermType = PermutationType.Balanced;
                else
                    return false;

                //DSM Changes
                mobjRanPlanDtls.blnContainerRan = dr["CONTAINERALLOCATION"] == DBNull.Value ? false : Convert.ToBoolean(dr["CONTAINERALLOCATION"]);

                //Default values for Randomization type
                if (mobjRanPlanDtls.RndType == RndmType.Block)
                    mobjRanPlanDtls.PermType = PermutationType.Balanced;

                // Load Treatement details from DB.
                if (mobjRanPlanDtls.lstTreatments == null)
                    mobjRanPlanDtls.lstTreatments = new List<Treatment>();

                if (GetTreatmentDetails(pstrTrialNm, ref pobjDBHelpe, ref mobjRanPlanDtls.lstTreatments) == false)
                    return false;

                // Initialize default values for treatement weightage
                mobjRanPlanDtls.dblTotalWeitage = 0;
                foreach (Treatment t in mobjRanPlanDtls.lstTreatments)
                    mobjRanPlanDtls.dblTotalWeitage += t.dblWeitage;

                if (mobjRanPlanDtls.dblTotalWeitage <= 0)
                {
                    foreach (Treatment t2 in mobjRanPlanDtls.lstTreatments)
                        t2.dblWeitage = (1.0 / mobjRanPlanDtls.lstTreatments.Count);

                    mobjRanPlanDtls.dblTotalWeitage = 1;
                }

                // Load stratification details from DB
                if (mobjRanPlanDtls.RndType == RndmType.Statified)
                {
                    mobjRanPlanDtls.lstStrata = new List<StratifiedFieldDtls>();
                    DataTable ldtblStrata = pobjDBHelpe.FillDataTable("select * from RNDMSTRATIFIEDFIELDDTL");
                    if (ldtblStrata == null || ldtblStrata.Rows == null || ldtblStrata.Rows.Count < 1)
                        return false;

                    mobjRanPlanDtls.intBlockSize = Convert2Int(dr["COMBINATIONDEPTH"], mobjRanPlanDtls.intBlockSize);

                    foreach (DataRow drStrta in ldtblStrata.Rows)
                    {
                        StratifiedFieldDtls lobjStata = new StratifiedFieldDtls();
                        lobjStata.intSecID = Convert.ToInt32(drStrta["SECTIONID"]);
                        lobjStata.intFldID = Convert.ToInt32(drStrta["FIELDID"]);
                        lobjStata.intCodeVal = Convert.ToInt32(drStrta["CODEVALUE"]);
                        lobjStata.dblWeitage = Convert2Double(drStrta["WEIGHTAGE"], 0.0);

                        mobjRanPlanDtls.lstStrata.Add(lobjStata);
                    }
                }

                // Load SiteWise Subject Count details from DB for Balanced Randomization;
                if (mobjRanPlanDtls.PermType == PermutationType.Balanced && mobjRanPlanDtls.intSiteWiseRan == 1)
                {
                    ldtblTrials = pobjDBHelpe.FillDataTable("select * from RNDMSITEINFO");
                    if (ldtblTrials == null || ldtblTrials.Rows == null || ldtblTrials.Rows.Count < 1)
                        return false;

                    int lintSubCnt = 0;
                    int lintSiteID = 0;
                    foreach (DataRow dr2 in ldtblTrials.Rows)
                    {
                        lintSiteID = Convert.ToInt32(dr2["SITEID"]);
                        lintSubCnt = Convert2Int(dr2["NOOFSUBJECTS"], 0);
                        mobjRanPlanDtls.dicSitewiseSubCnt.Add(lintSiteID, lintSubCnt);
                    }
                }
                if (mobjRanPlanDtls.PermType == PermutationType.Balanced && mobjRanPlanDtls.intSiteWiseRan == 2)
                {
                    ldtblTrials = pobjDBHelpe.FillDataTable("select * from RNDMFIELDINFO");
                    if (ldtblTrials == null || ldtblTrials.Rows == null || ldtblTrials.Rows.Count < 1)
                        return false;
                    int lintSubCnt = 0;
                    int lintCodeVal = 0;
                    foreach (DataRow dr2 in ldtblTrials.Rows)
                    {
                        lintCodeVal = Convert.ToInt32(dr2["CODEVALUE"]);
                        lintSubCnt = Convert2Int(dr2["NOOFSUBJECTS"], 0);
                        mobjRanPlanDtls.dicSitewiseSubCnt.Add(lintCodeVal, lintSubCnt);
                        if (mobjRanPlanDtls.VisitID < 0)
                        {
                            mobjRanPlanDtls.VisitID = Convert.ToInt32(dr2["VISITID"]);
                            mobjRanPlanDtls.SectionID = Convert.ToInt32(dr2["SECTIONID"]);
                            mobjRanPlanDtls.FieldID = Convert.ToInt32(dr2["FIELDID"]);
                            mobjRanPlanDtls.CodeListNm = dr2["CODELISTNAME"].ToString();
                        }
                    }
                }

                return true;
            }
            catch (Exception ExGetAllClientList)
            {
                AccLogHandler.LogException(pstrTrialNm, ExGetAllClientList);
            }
            return false;
        }

        internal bool AddURNTreaments(ref List<Treatment> plstTreatments, ref Dictionary<string, SubjectWiseRndmDtls> dicSubjDtls)
        {
            try
            {
                string lstrTmp = string.Empty;
                int lintTreatmentID = 0;
                foreach (SubjectWiseRndmDtls swrd in dicSubjDtls.Values)
                {
                    lintTreatmentID = Convert.ToInt32(swrd.strTreatementID);
                    foreach (Treatment t in mobjRanPlanDtls.lstTreatments)
                    {
                        if (t.intTreatementID != lintTreatmentID)
                        {
                            Treatment objNewURNT = new Treatment();
                            objNewURNT.intTreatementID = t.intTreatementID;
                            //DSM Changes
                            objNewURNT.intContainerNOs = t.intContainerNOs;

                            plstTreatments.Add(objNewURNT);
                        }
                        else
                            lintTreatmentID = 0;
                    }
                }
                // objRanPlanDtls
                return true;
            }
            catch (Exception)
            {
            }
            return false;
        }

        internal bool GetFieldValue(string pstrTrialName, int pintCRFObjID, int pintVerID, int pintVisitID, int pintSectionID, int pintFldID, ref DBHelper pobjDBHelper, out string pstrOriginalValue)
        {
            pstrOriginalValue = "";

            if (pintVisitID < 0 || pintSectionID < 0 || pintFldID < 0 || pintCRFObjID < 0)
                return false;


            string lstrSelectQuery = string.Empty;
            string strTableName = string.Empty;
            try
            {
                string strSQL = string.Format("SELECT VERSIONID FROM CRFDATA where CRFOBJECTID = {0}", pintCRFObjID);
                string pstrVersionID = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL));
                strSQL = string.Format("select FIELDNAME from ALLFIELDLIST where VERSIONID={0} and SECTIONID={1} and FIELDID={2}", pstrVersionID, pintSectionID, pintFldID);
                string pstrFieldName = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL));
                strSQL = "SELECT SECTIONNAME FROM ALLSECTIONLIST WHERE SECTIONID =" + pintSectionID.ToString() + " AND VERSIONID=" + pstrVersionID;
                strTableName = "CRF_" + Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL));
                strSQL = " SELECT " + pstrFieldName + " FROM " + strTableName + " WHERE CRFOBJECTID = " + pintCRFObjID.ToString() +
                               " AND VISITID= " + pintVisitID.ToString();
                pstrOriginalValue = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL));

                if (pstrOriginalValue.Trim().Length < 1)
                    return false;

                return true;
            }
            catch (Exception exs)
            {
            }
            return false;
        }
        internal bool GenerateRandomizationCodePattern(string pstrRndmId, int pintCRFObjID, string pstrSiteIdentifier, int iSiteCnt, out string pstrRndmNum)
        {
            pstrRndmNum = pstrRndmId;
            int iSubCnt = 0;
            string lstrFormat = string.Empty;
            // NA - Amount of imbalance is not needed for simple randomization.
            try
            {
                StringBuilder lbstrCodePattern = new StringBuilder();
                foreach (RandCodePatternDtls rcpd in mobjRanPlanDtls.lstCodePatternDtls)
                {
                    if (rcpd.strElementFormat.Length < 1)
                        lstrFormat = "{0}";
                    else
                        lstrFormat = "{0:" + rcpd.strElementFormat + "}";
                    switch (rcpd.iElementType)
                    {
                        case BF_RANDID:
                            lbstrCodePattern.AppendFormat(lstrFormat, pstrRndmId);
                            break;
                        case BF_SITEID:
                            lbstrCodePattern.AppendFormat(lstrFormat, pstrSiteIdentifier);
                            break;
                        case BF_SUBJECTID:
                            lbstrCodePattern.AppendFormat(lstrFormat, pintCRFObjID);
                            break;
                        case BF_SITEIWISECOUNTER:
                            lbstrCodePattern.AppendFormat(lstrFormat, iSiteCnt);
                            break;
                        case BF_SUBJECTCOUNTER:
                            lbstrCodePattern.AppendFormat(lstrFormat, iSubCnt);
                            break;
                        case BF_CONSTVAL:
                            lbstrCodePattern.AppendFormat(lstrFormat, rcpd.strElementValue);
                            break;
                        default:
                            break;
                    }
                }
                if (lbstrCodePattern.ToString().Length > 0)
                    pstrRndmNum = lbstrCodePattern.ToString();
                return true;
            }
            catch (Exception ex)
            {
            }
            return false;
        }
        public bool RandomizeSubject(string pstrTrialNm, int pintCRFObjID, ref string pstrErrorMessage, string pstrLanguage)
        { // NA - Amount of imbalance is not needed for simple randomization.
            string strIPManagement = string.Empty;
            pstrErrorMessage = string.Empty;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            StringBuilder lstrbSQL = new StringBuilder();
            try
            {
                int lintSiteID = -1;
                string lstrSiteIdentifier = string.Empty;
                int lintVerID = -1;
                int iContainerNOs = 0;
                DBHelper objDBHelper = new DBHelper(pstrTrialNm);
                string lstrRanIDNew = string.Empty;
                int lintNewTreatmentID = -1;
                string strBlockID = "0";

                //First check whether the subject is randomized or not
                object subjRan = objDBHelper.ExecuteScalar(string.Format("select RNDMID from RNDMSUBJECTLIST where CRFOBJECTID= {0}", pintCRFObjID));
                if (subjRan != null)
                    return false; // already randomized the subject.
                // Get Treamtment Details.
                if (false == LoadRandomizationDetails(pstrTrialNm, ref objDBHelper))
                    return false;

                List<Treatment> plstTreatments = mobjRanPlanDtls.lstTreatments;

                Dictionary<string, SubjectWiseRndmDtls> dicSubjDtls = new Dictionary<string, SubjectWiseRndmDtls>(); //Key-RandomizationID, Value-Subject Random Details.
                lintSiteID = Convert.ToInt32(objDBHelper.ExecuteScalar(string.Format("select siteid from crfdata where CRFobjectid = {0}", pintCRFObjID)));
                lstrSiteIdentifier = Convert.ToString(objDBHelper.ExecuteScalar(string.Format("SELECT SITEIDENTIFIER FROM SITE where siteid = {0}", lintSiteID)));
                lintVerID = Convert.ToInt32(objDBHelper.ExecuteScalar(string.Format("SELECT VERSIONID FROM CRFDATA where CRFOBJECTID = {0}", pintCRFObjID)));
                if (mobjRanPlanDtls.RndType == RndmType.Simple || mobjRanPlanDtls.RndType == RndmType.Block)
                {
                    if (mobjRanPlanDtls.PermType == PermutationType.Rndm)
                    {
                        // Get Full Randomization list(Exclude rejected subjects) - To get unique random number.
                        DataTable dtRanLis = GetRndmSubjectsDtls(pstrTrialNm);
                        if (dtRanLis != null)
                        {
                            string lstrRndId = string.Empty;
                            string lstrStatus = string.Empty;
                            string lstrDecryptStr = string.Empty;
                            foreach (DataRow dr in dtRanLis.Rows)
                            {
                                lstrStatus = Convert.ToString(dr["STATUS"]);

                                // Exclude Rejected Subjects from processing
                                //if (lstrStatus.Trim().ToUpper() != "REJECTED")
                                {
                                    SubjectWiseRndmDtls lobjSubDtls = new SubjectWiseRndmDtls();
                                    lobjSubDtls.strStatus = lstrStatus.Trim().ToUpper();
                                    lobjSubDtls.intSiteID = Convert.ToInt32(dr["SITEID"].ToString());
                                    lstrRndId = Convert.ToString(dr["RNDMID"]);
                                    lobjSubDtls.strTreatementID = dr["TREATMENTID"].ToString();
                                    lstrDecryptStr = lobjSubDtls.strTreatementID;
                                    if (DecryptString(pstrTrialNm, lstrRndId, ref lstrDecryptStr))
                                        lobjSubDtls.strTreatementID = lstrDecryptStr;

                                    //Decript the treatment code
                                    dicSubjDtls[lstrRndId] = lobjSubDtls;
                                }
                            }
                        }

                        // GetNextRandomNumber
                        lstrRanIDNew = GetNextRandomNumber(ref mobjRanPlanDtls, dicSubjDtls);

                        // Filter - Sitewise randomization list
                        List<string> llstRemovableItems = new List<string>();
                        int iSiteID = -1;

                        // Get the CRFObj's Site ID only if site wise randomization is selected.
                        if (mobjRanPlanDtls.intSiteWiseRan != 0)
                            iSiteID = lintSiteID;

                        foreach (var v in dicSubjDtls)
                        {
                            if (iSiteID != -1 && v.Value.intSiteID != iSiteID)
                                llstRemovableItems.Add(v.Key);
                            else
                            {
                                // Remove rejected items from processing
                                if (v.Value.strStatus == "REJECTED")
                                    llstRemovableItems.Add(v.Key);
                            }
                        }

                        // Remove non site id items and rejected items from processing
                        foreach (var r in llstRemovableItems)
                            dicSubjDtls.Remove(r);

                        // Done - plstTreatments - initialize treatments with number of treatments for random pick.
                        // Done - GetExistingTreatmentDetails => dicSubjDtls
                        // NA - GetTreatmentWiseCount
                        // Done - Add URN treamments for random pick
                        AddURNTreaments(ref plstTreatments, ref dicSubjDtls);

                        // Pick Treatment Randomly.
                        int idx = GetRandomSamplingIndex(pstrTrialNm, ref plstTreatments);
                        lintNewTreatmentID = plstTreatments[idx].intTreatementID;
                        iContainerNOs = plstTreatments[idx].intContainerNOs;

                    }
                    else if (mobjRanPlanDtls.PermType == PermutationType.Balanced)
                    {
                        // Get all the records from RANDOMIZATIONPLAN table - RANDOMIZATIONT REATMENTMAPPING table. - RNDMID,TREATMENTID,BLOCKID,BLOCKSEQID,  MODIFIEDDATE, ST ATUS
                        GetRandomizationPlanRecords(pstrTrialNm, ref dicSubjDtls, false);
                        // remove randomized items
                        // remove non-siteid items
                        // RandomSampling
                        // Update/Save to DB.
                        // Treatment Weightage Applicable only for Balanced Perumulation Type while generating plan only.

                        List<string> llstRemovableItems = new List<string>();
                        int iSubGrpID = -1;

                        // Get the CRFObj's Site ID only if site wise randomization is selected.
                        if (mobjRanPlanDtls.intSiteWiseRan == 1)
                            iSubGrpID = lintSiteID;
                        else if (mobjRanPlanDtls.intSiteWiseRan == 2)
                        {
                            iSubGrpID = -1;
                            string strFldVal = string.Empty;
                            if (GetFieldValue(pstrTrialNm, pintCRFObjID, lintVerID, mobjRanPlanDtls.VisitID, mobjRanPlanDtls.SectionID, mobjRanPlanDtls.FieldID, ref objDBHelper, out strFldVal))
                                iSubGrpID = Convert2Int(strFldVal, -1);
                            else
                            {
                                string lstrResourceDesc = string.Empty;

                                GlobalizationManager objGlobalization = new GlobalizationManager();
                                pstrErrorMessage = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_RANDOMFIELDFACTORERR", ref lstrResourceDesc);
                                return false;
                            }
                        }

                        // Filter items specific to subgroup i.e. siteid or codevalue of a field
                        foreach (var v in dicSubjDtls)
                        {
                            if (iSubGrpID != -1 && v.Value.intSiteID != iSubGrpID)
                                llstRemovableItems.Add(v.Key);
                            else
                            {
                                // Remove rejected and randomized items from processing
                                if (v.Value.strStatus == "REJECTED" || v.Value.strStatus == "RANDOMIZED")
                                    llstRemovableItems.Add(v.Key);
                            }
                        }

                        // Remove non site id items and rejected items from processing
                        foreach (var r in llstRemovableItems)
                            dicSubjDtls.Remove(r);

                        List<Treatment> llstTmp = new List<Treatment>();
                        foreach (var v2 in dicSubjDtls)
                        {
                            Treatment t = new Treatment();
                            t.strRandomID = v2.Key;
                            t.intTreatementID = Convert.ToInt32(v2.Value.strTreatementID);
                            llstTmp.Add(t);
                        }

                        if (llstTmp.Count < 1)
                        {
                            GetRandomizationPlanRecords(pstrTrialNm, ref dicSubjDtls, true);
                            Dictionary<int, int> dicSiteWiseSubCnt = new Dictionary<int, int>();
                            if (mobjRanPlanDtls.RndType == RndmType.Simple)
                            {
                                if (mobjRanPlanDtls.intSiteWiseRan == 0)
                                    dicSiteWiseSubCnt.Add(-1, mobjRanPlanDtls.lstTreatments.Count * 4);
                                else
                                    dicSiteWiseSubCnt.Add(iSubGrpID, mobjRanPlanDtls.lstTreatments.Count * 4);
                            }
                            if (mobjRanPlanDtls.RndType == RndmType.Block)
                            {
                                if (mobjRanPlanDtls.intSiteWiseRan == 0)
                                    dicSiteWiseSubCnt.Add(-1, mobjRanPlanDtls.intBlockSize);
                                else
                                    dicSiteWiseSubCnt.Add(iSubGrpID, mobjRanPlanDtls.intBlockSize);
                            }

                            if (mobjRanPlanDtls.RndType == RndmType.Simple)
                                AppendRecordsToSimplePlan(pstrTrialNm, ref dicSubjDtls, ref dicSiteWiseSubCnt, ref objDBHelper);
                            if (mobjRanPlanDtls.RndType == RndmType.Block)
                                AppendRecordsToBlockRndmPlan(pstrTrialNm, ref dicSubjDtls, ref dicSiteWiseSubCnt, ref objDBHelper);

                            return RandomizeSubject(pstrTrialNm, pintCRFObjID, ref pstrErrorMessage, pstrLanguage);
                        }

                        int idx = GetRandomSamplingIndex(pstrTrialNm, ref llstTmp);
                        lstrRanIDNew = llstTmp[idx].strRandomID;
                        lintNewTreatmentID = llstTmp[idx].intTreatementID;
                        foreach (Treatment t in mobjRanPlanDtls.lstTreatments)
                        {
                            if (t.intTreatementID.Equals(lintNewTreatmentID))
                            {
                                iContainerNOs = t.intContainerNOs;
                            }
                        }
                        //0000   lstrRanIDNew = dicSubjDtls[
                    }
                }
                else if (mobjRanPlanDtls.RndType == RndmType.Statified)
                {
                    //2. Create subgroups as per combination depth.
                    //  Dictionary<char, string> ldicMapping = new Dictionary<char, string>();
                    char[] larrChrT = new char[] { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L' };

                    int idx = 0;
                    string strTmp = string.Empty;
                    StringBuilder lstrbChars = new StringBuilder();
                    foreach (var v in mobjRanPlanDtls.lstStrata)
                    {
                        strTmp = string.Format("{0}.{1}", v.intSecID, v.intFldID);
                        //ldicMapping.Add(larrChrT[idx], strTmp);
                        lstrbChars.Append(larrChrT[idx]);
                        idx++;
                    }

                    // Generate combinaton depth unique sub groups
                    char[] larr = lstrbChars.ToString().ToCharArray();
                    List<string> llstSubGrp = new List<string>();
                    GenerateCombinations(larr, Math.Min(mobjRanPlanDtls.intBlockSize, mobjRanPlanDtls.lstStrata.Count), ref llstSubGrp);

                    Random rnd = new Random((int)DateTime.Now.Ticks & 0x0000FFFF);
                    int intSubGrpIdx = rnd.Next(0, llstSubGrp.Count);
                    strBlockID = intSubGrpIdx.ToString();

                    //7. Generate radom number and save to DB.
                    // Get Full Randomization list(Exclude rejected subjects) - To get unique random number.
                    DataTable dtRanLis = GetRndmSubjectsDtls(pstrTrialNm);
                    if (dtRanLis != null)
                    {
                        string lstrRndId = string.Empty;
                        string lstrStatus = string.Empty;
                        string lstrDecryptStr = string.Empty;
                        foreach (DataRow dr in dtRanLis.Rows)
                        {
                            lstrStatus = Convert.ToString(dr["STATUS"]);

                            SubjectWiseRndmDtls lobjSubDtls = new SubjectWiseRndmDtls();
                            lobjSubDtls.strStatus = lstrStatus.Trim().ToUpper();
                            lobjSubDtls.intSiteID = Convert.ToInt32(dr["SITEID"].ToString());
                            lstrRndId = Convert.ToString(dr["RNDMID"]);
                            lobjSubDtls.strTreatementID = dr["TREATMENTID"].ToString();
                            lstrDecryptStr = lobjSubDtls.strTreatementID;
                            if (DecryptString(pstrTrialNm, lstrRndId, ref lstrDecryptStr))
                                lobjSubDtls.strTreatementID = lstrDecryptStr;

                            //Decript the treatment code
                            dicSubjDtls[lstrRndId] = lobjSubDtls;
                        }
                    }

                    // GetNextRandomNumber
                    lstrRanIDNew = GetNextRandomNumber(ref mobjRanPlanDtls, dicSubjDtls);

                    // Filter - Sitewise randomization list
                    List<string> llstRemovableItems = new List<string>();
                    int iSiteID = -1;

                    // Get the CRFObj's Site ID only if site wise randomization is selected.
                    if (mobjRanPlanDtls.intSiteWiseRan != 0)
                        iSiteID = lintSiteID;

                    bool lblnItemRemoved = false;
                    foreach (var v in dicSubjDtls)
                    {
                        lblnItemRemoved = false;
                        if (iSiteID != -1 && v.Value.intSiteID != iSiteID)
                        {
                            lblnItemRemoved = true;
                            llstRemovableItems.Add(v.Key);
                        }
                        else
                        {
                            // Remove rejected items from processing
                            if (v.Value.strStatus == "REJECTED")
                            {
                                llstRemovableItems.Add(v.Key);
                                lblnItemRemoved = true;
                            }
                        }

                        if (lblnItemRemoved == false)
                        {
                            // Remove non sub group items.
                            if (intSubGrpIdx != Convert.ToInt32(v.Value.strBlockID))
                                llstRemovableItems.Add(v.Key);
                        }
                    }

                    // Remove non site id items and rejected items from processing
                    foreach (var r in llstRemovableItems)
                        dicSubjDtls.Remove(r);

                    // Done - plstTreatments - initialize treatments with number of treatments for random pick.
                    // Done - GetExistingTreatmentDetails => dicSubjDtls
                    // NA - GetTreatmentWiseCount
                    // Done - Add URN treamments for random pick
                    AddURNTreaments(ref plstTreatments, ref dicSubjDtls);

                    // Pick Treatment Randomly.
                    idx = GetRandomSamplingIndex(pstrTrialNm, ref plstTreatments);
                    lintNewTreatmentID = plstTreatments[idx].intTreatementID;
                    iContainerNOs = plstTreatments[idx].intContainerNOs;
                    mobjRanPlanDtls.PermType = PermutationType.Rndm;
                }

                //DSM Changes

                string strContainerIds = string.Empty;

                /*Randamize Containers*/
                if (mobjRanPlanDtls.blnContainerRan)
                {

                    string strSiteID = lintSiteID.ToString();
                    Common objCommon = new Common();
                    XmlDocument xmlConfigFile = new XmlDocument();
                    objCommon.GetDataFromConfig(pstrTrialNm, ref xmlConfigFile);
                    XmlNodeList xmlIPManagement = xmlConfigFile.GetElementsByTagName("IPManagement");

                    foreach (XmlNode xn in xmlIPManagement)
                    {
                        strIPManagement = xn.SelectSingleNode("CustomizationClient").InnerXml;
                    }
                    if ((strIPManagement).Equals("CLINNEX"))
                        strContainerIds = string.Empty;
                    else
                        strContainerIds = RandomizeContainers(pstrTrialNm, strSiteID, iContainerNOs, ref pstrErrorMessage, pstrLanguage)[0];
                    if (!string.IsNullOrEmpty(pstrErrorMessage))
                    {
                        return false;
                    }
                }


                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();

                // Associate with suject and save to DB.

                string strTimestamp = string.Format("{0}-{1:00}-{2:00}", DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day);
                string strTreamentID = lintNewTreatmentID.ToString();

                string strBlockSeqNo = "0";
                string strStatusNew = "Randomized";
                EncryptString(pstrTrialNm, lstrRanIDNew, ref strTreamentID);
                // EncryptString(pstrTrialNm, lstrRanIDNew, ref strBlockID);
                // EncryptString(pstrTrialNm, lstrRanIDNew, ref strBlockSeqNo);
                //EncryptString(pstrTrialNm, lstrRanIDNew, ref strStatusNew);
                if (mobjRanPlanDtls.PermType == PermutationType.Balanced)
                {
                    lstrbSQL.AppendFormat("update RNDMPLAN set TREATMENTID = '{0}', MODIFIEDDATE = '{1}', STATUS = '{2}' ", strTreamentID, strTimestamp, strStatusNew);
                    lstrbSQL.AppendFormat(" where RNDMID = '{0}'", lstrRanIDNew);
                }
                else
                {
                    lstrbSQL.Append("insert into RNDMPLAN(RNDMID,TREATMENTID,BLOCKID,BLOCKSEQID,MODIFIEDDATE,STATUS)");
                    lstrbSQL.AppendFormat(" values('{0}','{1}',{2},{3},'{4}','{5}')", lstrRanIDNew, strTreamentID, strBlockID, strBlockSeqNo, strTimestamp, strStatusNew);
                }
                objDBHelper.ExecuteNonQuery(lstrbSQL.ToString(), dtrUpdate);

                string lstrRndNum = string.Empty;
                //000 Subject Count

                //Fetch the details randnum details from the DB.
                Dictionary<string, string> ldicRandNums = new Dictionary<string, string>();
                GetRandNums(pstrTrialNm, ref ldicRandNums);

                // Site Count
                bool bRetVal = false;
                for (int iSiteWiseCnter = 1; iSiteWiseCnter < 100000; iSiteWiseCnter++)
                {
                    if (GenerateRandomizationCodePattern(lstrRanIDNew, pintCRFObjID, lstrSiteIdentifier, iSiteWiseCnter, out lstrRndNum))
                    {
                        if (ldicRandNums.Keys.Contains(lstrRndNum) == false)
                        {
                            bRetVal = true;
                            break;
                        }
                    }
                }
                if (bRetVal == false)
                    lstrRndNum = lstrRanIDNew;

                //GenerateRandomizationCodePattern

                // Save the details to RanSubjectList Table
                // string lstrSubID = Convert.ToString(objDBHelper.ExecuteScalar(string.Format("select subjectid from crfdata where CRFobjectid={0}", pintCRFObjID)));
                lstrbSQL.Length = 0;
                lstrbSQL.Append("insert into RNDMSUBJECTLIST(RNDMID,CRFOBJECTID,MODIFIEDDATE,COMMENT,RNDMNUM,CONTAINERID)");
                lstrbSQL.AppendFormat(" values('{0}',{1},'{2}','System-Randomized','{3}','{4}')", lstrRanIDNew, pintCRFObjID, strTimestamp, lstrRndNum, strContainerIds);
                objDBHelper.ExecuteNonQuery(lstrbSQL.ToString(), dtrUpdate);
                if (mobjRanPlanDtls.blnContainerRan)
                {
                    if ((strIPManagement).Equals("CLINNEX"))
                    {
                        strQuery.Length = 0;
                        strQuery.Append(" INSERT INTO DSMDRUGALLOCATION (CRFOBJECTID,VISITID,VISITORDER,CAPSULESPERCONTAINER,CONTAINERSALLOCATED, ");
                        strQuery.Append(" NOOFCONTAINERSALLOCATED,CAPSULESNEEDED,CAPSULESGIVEN,CAPSULESREMAINING,TREATEMENTID,MODIFIEDDATE,MODIFIEDBY)   ");
                        strQuery.Append(" SELECT  CRFOBJECTID,C.VISITID,C.VISITORDER,CAPSULESPERBOTTLE,'',BOTTLESPERVISIT,CAPSULESPERVISIT,(CAPSULESPERBOTTLE*BOTTLESPERVISIT), ");
                        strQuery.Append(" (CAPSULESPERBOTTLE*BOTTLESPERVISIT - CAPSULESPERVISIT)," + lintNewTreatmentID + ",'" + TimeZoneUtility.GetUTC() + "','System' FROM CRFVISITS C INNER JOIN DSMDISPENSIONPERVISIT  DSM ");
                        strQuery.Append(" ON C.VISITID = DSM.VISITID AND C.VISITTYPE = DSM.VISITTYPE AND DSM.TREATMENTID=" + lintNewTreatmentID);
                        strQuery.Append(" WHERE CRFOBJECTID='" + pintCRFObjID + "' AND C.VISITID=(SELECT TOP 1 VISITID FROM [DBO].DSMDISPENSIONPERVISIT DSM WHERE TREATMENTID=" + lintNewTreatmentID + " ORDER BY VISITID ASC ) ");
                        objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(strContainerIds))
                        {
                            strQuery.Length = 0;
                            strQuery.Append(" UPDATE DSMDRUGCONTAINER SET ");
                            strQuery.Append(" STATUS='ALLOCATED',");
                            strQuery.Append(" MODIFIEDBY='System',");
                            strQuery.Append(" MODIFIEDDATE='" + TimeZoneUtility.GetUTC() + "'");
                            strQuery.Append(" WHERE DSMDRUGCONTAINERID  IN (");
                            strQuery.Append(strContainerIds);
                            strQuery.Append(" )");
                            objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate);
                            strQuery.Length = 0;
                            strQuery.Append(" INSERT INTO DSMDRUGALLOCATION (CRFOBJECTID,VISITID,VISITORDER,CAPSULESPERCONTAINER,CONTAINERSALLOCATED,NOOFCONTAINERSALLOCATED,CAPSULESNEEDED,CAPSULESGIVEN,CAPSULESREMAINING,MODIFIEDDATE,MODIFIEDBY)  ");
                            strQuery.Append(" SELECT  CRFOBJECTID,VISITID,VISITORDER,CAPSULESPERCONTAINER,'" + strContainerIds + "'," + iContainerNOs + ",CAPSULESNEEDEDPERVISIT,(CAPSULESPERCONTAINER*CONTAINERALLOCATION),(CAPSULESPERCONTAINER*CONTAINERALLOCATION - CAPSULESNEEDEDPERVISIT), ");
                            strQuery.Append("'" + TimeZoneUtility.GetUTC() + "'" + ",'System' FROM CRFVISITS,RNDMTREATMENTS  where CRFOBJECTID='" + pintCRFObjID + "' and VISITORDER=(SELECT (VISITORDER+1) FROM CRFVISITS WHERE CRFOBJECTID='" + pintCRFObjID + "'  AND VISITTYPE=0");
                            strQuery.Append(") AND TREATMENTID=" + lintNewTreatmentID);
                            objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate);
                        }

                    }
                }
                dtrUpdate.Commit();

                return true;
            }
            catch (Exception)
            {
                if (dtrUpdate != null)
                    dtrUpdate.Rollback();
            }
            return false;
        }


        #region GetRandomizationNum
        public bool CheckRndEligConfirmCode(string pstrtrialname, string pstrSectionID, string pstrVisitID, string pstrFieldName, string pstrVersion, string pstrECCode)
        {
            Boolean bEligibility = false; string strTableName = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrtrialname);
                strQuery.Length = 0;
                strQuery.Append(" SELECT COUNT(RNDMID) AS RPCOUNT FROM RNDMPLAN WHERE RNDMID = " + pstrECCode);
                object oReturn = objDBHelper.ExecuteScalar(strQuery.ToString());
                if (oReturn != null)
                    bEligibility = Convert.ToInt16(oReturn) > 0 ? true : false;
                if (bEligibility)
                {
                    strQuery.Length = 0;
                    strQuery.Append(" SELECT SECTIONNAME FROM ALLSECTIONLIST WHERE SECTIONID =" + pstrSectionID + " AND VERSIONID=" + pstrVersion);
                    strTableName = "CRF_" + Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));

                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(" + pstrFieldName + ") AS RSCOUNT FROM   ");
                    strQuery.Append(strTableName + " WHERE VISITID=" + pstrVisitID + " AND " + pstrFieldName + " = " + pstrECCode);
                    oReturn = objDBHelper.ExecuteScalar(strQuery.ToString());
                    if (oReturn != null)
                        bEligibility = Convert.ToInt16(oReturn) > 0 ? false : true;
                }
            }
            catch (Exception ExGetAllClientList)
            {
                AccLogHandler.LogException(pstrtrialname, ExGetAllClientList);
            }
            return bEligibility;
        }
        #endregion

        public string[] RandomizeContainers(string pstrTrialName, string pstrSiteID, int iNoOfContainersToAllocate, ref string pstrErrorMessage, string pstrLanguage)
        {
            string[] strRandomizedContainers = new string[2];
            int iidx = -1; int TotalRandCount = 0;
            DataTable dtToRanContainLis = GetContainersToRandm(pstrTrialName, pstrSiteID);
            if (dtToRanContainLis.Rows.Count < iNoOfContainersToAllocate)
            {
                string lstrResourceDesc = string.Empty;
                GlobalizationManager objGlobalization = new GlobalizationManager();
                pstrErrorMessage = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_RANDOMCONTAINERERR", ref lstrResourceDesc);
            }
            else
            {
                while (TotalRandCount < iNoOfContainersToAllocate)
                {
                    iidx = GetRandomContainerSamplingIndex(pstrTrialName, ref dtToRanContainLis);
                    dtToRanContainLis.Rows[iidx]["STATUS"] = "ALLOCATED";
                    TotalRandCount = (dtToRanContainLis.Select("STATUS = 'ALLOCATED'")).Length;
                }

                if (dtToRanContainLis.Rows.Count > 0)
                {
                    var rowColl = dtToRanContainLis.AsEnumerable();
                    strRandomizedContainers[0] = String.Join(",", (from r in rowColl where r.Field<string>("STATUS") == "ALLOCATED" select r.Field<int>("DSMDRUGCONTAINERID").ToString()));
                    strRandomizedContainers[1] = String.Join(",", (from r in rowColl where r.Field<string>("STATUS") == "ALLOCATED" select r.Field<string>("CONTAINERIDNO").ToString()));
                }
                pstrErrorMessage = string.Empty;
            }
            return strRandomizedContainers;
        }
        #region GetContainersToRandm
        /*
        ------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetContainersToRandm
        Description   : Method is used to get the containers to be randamized
        Author        : PY
        Arguments     : pstrTrialName,pstrSiteID
        Returns       : container list 
        ----------------------------------------------------------------------------------------------------------------------------------------------------------
        */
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
        #endregion
        #region GetContainersToRandm
        /*
        ------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetContainersToRandm
        Description   : Method is used to get the containers to be randamized
        Author        : PY
        Arguments     : pstrTrialName,pstrSiteID
        Returns       : container list 
        ----------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetContainersToRandm(string pstrTrialName, string pstrSiteID)
        {
            DataTable dtblContainerList = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            strQuery.Length = 0;
            strQuery.Append(" SELECT  DSMDRUGCONTAINERID,CONTAINERIDNO,STATUS FROM DSMDRUGCONTAINER WHERE STATUS='INTACT' AND SITEID='" + pstrSiteID + "'");

            dtblContainerList = objDBHelper.FillDataTable(strQuery.ToString());
            return dtblContainerList;
        }
        #endregion
        #region GetSubjectRandamizationStatus
        /*
        ------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSubjectRandamizationStatus
        Description   : Method is used to get the subjectstatus
        Author        : PY
        Arguments     : pstrTrialName,pstrCrfobjectID
        Returns       : string
        ----------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetSubjectRandamizationStatus(string pstrTrialName, string pstrCrfobjectID)
        {
            StringBuilder strQuery = new StringBuilder();
            string lstrSubjectStatus = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT RNDMPLAN.STATUS FROM RNDMSUBJECTLIST INNER JOIN CRFDATA ON CRFDATA.CRFOBJECTID = RNDMSUBJECTLIST.CRFOBJECTID");
                strQuery.Append(" INNER JOIN RNDMPLAN ON RNDMPLAN.RNDMID = RNDMSUBJECTLIST.RNDMID WHERE CRFDATA.CRFOBJECTID = " + pstrCrfobjectID);
                lstrSubjectStatus = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                return lstrSubjectStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
                return lstrSubjectStatus;
            }
        }
        #endregion GetSubjectRandamizationStatus
        #region GetRandomCriteriaVisitList
        /*
        ------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetRandomCriteriaVisitList
        Description   : Method is used to get the Visit List
        Author        : PY
        Arguments     : pstrTrialName
        Returns       : Datatable
        ----------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetRandomCriteriaVisitList(string pstrTrialName)
        {
            strQuery.Length = 0;
            DataTable ldtblVisitList = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Append(" SELECT VISITID,VISITNAME FROM ALLVISITLIST WHERE VISITID!= 99 ");
                ldtblVisitList = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return ldtblVisitList;
        }
        #endregion GetRandomCriteriaVisitList
        #region GetRandomCriteriaSectionList
        /*
        ------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetRandomCriteriaSectionList
        Description   : Method is used to get the Visit List
        Author        : PY
        Arguments     : pstrTrialName,visitid
        Returns       : Datatable
        ----------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetRandomCriteriaSectionList(string pstrTrialName, string pstrVisitid)
        {
            strQuery.Length = 0;
            DataTable ldtblSectionList = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Append(" SELECT SL.SECTIONID,SL.SECTIONLABEL FROM ALLSECTIONLIST SL INNER JOIN ALLVISITSECTIONSLIST VSL ");
                strQuery.Append(" ON SL.SECTIONID = VSL.SECTIONID AND  VSL.VISITID=" + pstrVisitid);
                ldtblSectionList = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return ldtblSectionList;
        }
        #endregion GetRandomCriteriaSectionList
        #region GetRandomCriteriaFieldList
        /*
        ------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetRandomCriteriaFieldList
        Description   : Method is used to get the Visit List
        Author        : PY
        Arguments     : pstrTrialName,pstrSectionid
        Returns       : Datatable
        ----------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetRandomCriteriaFieldList(string pstrTrialName, string pstrSectionid)
        {
            strQuery.Length = 0;
            DataTable ldtblFieldList = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper().Equals(Common.SQLSERVERDB))
                    strQuery.Append(" SELECT CAST(FIELDID AS VARCHAR)+'|'+FIELDNAME FIELDID,FIELDLABEL FROM ALLFIELDLIST WHERE CODELIST!='None' AND CONTROLTYPE IN ('Radio','ComboBox')");
                else if (Configuration.DefaultConnection.ToUpper().Equals(Common.ORACLEDB))
                    strQuery.Append(" SELECT FIELDID ||'|'||FIELDNAME FIELDID,FIELDLABEL FROM ALLFIELDLIST WHERE CODELIST!='None' AND CONTROLTYPE IN ('Radio','ComboBox')");

                strQuery.Append(" AND SECTIONID =" + pstrSectionid);
                ldtblFieldList = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return ldtblFieldList;
        }
        #endregion GetRandomCriteriaFieldList
        #region GetRandomCriteriaCodeValueList
        /*
        ------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetRandomCriteriaCodeValueList
        Description   : Method is used to get the Visit List
        Author        : PY
        Arguments     : pstrTrialName,pstrSectionid,pstrFieldid
        Returns       : Datatable
        ----------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetRandomCriteriaCodeValueList(string pstrTrialName, string pstrSectionid, string pstrFieldid)
        {
            strQuery.Length = 0;
            DataTable ldtblFieldList = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper().Equals(Common.SQLSERVERDB))
                    strQuery.Append(" SELECT CL.CODENAME , CL.CODELISTNAME+'|'+CAST(CL.CODEVALUE AS VARCHAR) CODEVALUE FROM CODELISTS CL INNER JOIN ALLFIELDLIST FL ON CL.CODELISTNAME = FL.CODELIST");
                else if (Configuration.DefaultConnection.ToUpper().Equals(Common.ORACLEDB))
                    strQuery.Append(" SELECT CL.CODENAME , CL.CODELISTNAME||'|'||CL.CODEVALUE  CODEVALUE FROM CODELISTS CL INNER JOIN ALLFIELDLIST FL ON CL.CODELISTNAME = FL.CODELIST");
                strQuery.Append(" WHERE SECTIONID =" + pstrSectionid + " AND FIELDID =" + pstrFieldid);
                strQuery.Append(" AND CODELIST!='None' AND CONTROLTYPE IN ('Radio','ComboBox') ");
                ldtblFieldList = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return ldtblFieldList;
        }
        #endregion GetRandomCriteriaCodeValueList

        #region GetRandomCriteriaList
        /*
        ------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetRandomCriteriaCodeValueList
        Description   : Method is used to get the Visit List
        Author        : PY
        Arguments     : pstrTrialName
        Returns       : Datatable
        ----------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public DataTable GetRandomCriteriaList(string pstrTrialName)
        {
            strQuery.Length = 0;
            DataTable ldtblCriteriaList = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Append("  SELECT PLANID,VISITID,SECTIONID,FIELDID,FIELDNAME,CODELISTNAME,CODEVALUE FROM RNDMCRITERIA ");
                ldtblCriteriaList = objDBHelper.FillDataTable(strQuery.ToString());
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            return ldtblCriteriaList;
        }
        #endregion GetRandomCriteriaList


    }
    // end of Randomization class

    enum RndmType
    {
        Simple,
        Block,
        Statified
    }

    enum PermutationType
    {
        Rndm,
        Balanced
    }

    public class SubjectWiseRndmDtls
    {
        internal string strTreatementID;
        internal int intSiteID;
        internal string strBlockID;
        internal string strStatus;
    }

    public class Treatment
    {
        internal string strRandomID;
        internal int intTreatementID;
        internal int intBlockID = 0;
        internal int intBlockSeqID = 0;

        internal int? intSiteID = null;
        internal string strTreatementName;
        internal double dblWeitage;
        internal int intContainerNOs = 0;
    }

    public class StratifiedFieldDtls
    {
        internal int intSecID = 0;
        internal int intFldID = 0;
        internal int intCodeVal = 0;
        internal double dblWeitage = 0;
    }

    /*
---------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Randomization
File Name : Randomization.cs
Type : User Interface / Business Object
Description : Class to group and organize Randomization Details data.
Author : Tarlana Sures Kumar
Copyright : Trianz
Current Version : 1
Created on : 15-Oct-2016
Last Modified on : 15-Nov-2016
---------------------------------------------------------------------------------------------------------------------------------
Version 		Date		Author 		Change 				Description
---------------------------------------------------------------------------------------------------------------------------------
*/
    internal class RndmDtls
    {

        internal int? intSeed;
        internal int intNoOfSubjects;
        internal RndmType RndType;
        internal PermutationType PermType;

        //internal string strTreatmentCodePrefix;
        //internal string strTreatmentCodeSuffix;
        internal string strTreatmentCodePattern;
        internal int VisitID; //Fieldwise randomization
        internal int SectionID;//Fieldwise randomization
        internal int FieldID;//Fieldwise randomization
        internal string CodeListNm;//Fieldwise randomization

        internal int intSiteWiseRan; //1-Site, 2-Field, 0-None	
        internal bool blnContainerRan;

        internal List<Treatment> lstTreatments = null;
        internal List<RandCodePatternDtls> lstCodePatternDtls = new List<RandCodePatternDtls>();

        internal Dictionary<int, int> dicSitewiseSubCnt = new Dictionary<int, int>(); //Key: Site ID, Value Subject Count.

        // Block randomization
        internal int intBlockSize = 0;


        internal List<StratifiedFieldDtls> lstStrata = null;
        //internal int intComDepSize = 0;

        // Calculation Fields
        internal double dblTotalWeitage = 0;
        internal int intContainerNOs = 0;

        public RndmDtls()
        {
            //Default values
            intSiteWiseRan = 0; // Default value - none
            //strTreatmentCodePrefix = "DR";// string.Empty;
            //strTreatmentCodeSuffix = string.Empty;
            strTreatmentCodePattern = "00#+SiteID+-R-+00#SiteCount";//"DR+RANDID"; //SideID-R-SiteCount   "00#+SiteID+-R-+00#SiteCount"
            PermType = PermutationType.Rndm;
            RndType = RndmType.Simple;
            intSeed = null;
            intNoOfSubjects = 0;
            blnContainerRan = false;
            intContainerNOs = 0;
            VisitID = -1;
            SectionID = -1;
            FieldID = -1;
            CodeListNm = string.Empty;
        }
    }
    internal class RandCodePatternDtls
    {
        internal int iElementType;
        internal string strElementFormat;
        internal string strElementValue = string.Empty;
        internal int iCounter = 0;
        internal int iRefElmentIdx = -1;
        internal RandCodePatternDtls(int pintEType, string pstrEFormat, int pintRefEIdx)
        {
            iElementType = pintEType;
            strElementFormat = pstrEFormat;
            iRefElmentIdx = pintRefEIdx;
            iCounter = 0;
            strElementValue = string.Empty;
        }
    }
}
