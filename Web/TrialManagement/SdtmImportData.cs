#define SQLSERVER
using Acceliant.CoreLibrary;
using System;
using System.Collections.Generic;
using System.Data;
//using System.Data.OleDb;
//using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Acceliant.DataHandler;
using System.Data.OleDb;

namespace TrialManagement
{
    class SdtmSectionInfo
    {
        public string ActivityRelated = string.Empty;
        public string ObservationClass = string.Empty;
        public string DataSetName = string.Empty;
        public string DataSetLabel = string.Empty;
        public string Structure = string.Empty;
        public string NaturalPrimaryKeys = string.Empty;
        private string CDISCNotes = string.Empty;
        private string Core = string.Empty;

        public int SecID = -1;
        public int BDIRTY = 0;
        internal Dictionary<string, SdtmFieldInfo> mdicFlds = null;
        //Property
        public string ACTIVITYRELATED    // the Name property
        {
            set
            {
                if (ActivityRelated != value)
                {
                    BDIRTY = BDIRTY | 1;
                    ActivityRelated = value;
                }
            }
        }

        public string OBSERVATIONCLASS    // the Name property
        {
            set
            {
                if (ObservationClass != value)
                {
                    BDIRTY = BDIRTY | 2;
                    ObservationClass = value;
                }
            }
        }

        public string DATASETNAME    // the Name property
        {
            set
            {
                if (DataSetName != value)
                {
                    BDIRTY = BDIRTY | 4;
                    DataSetName = value;
                }
            }
        }

        public string DATASETLABEL    // the Name property
        {
            set
            {
                if (DataSetLabel != value)
                {
                    BDIRTY = BDIRTY | 8;
                    DataSetLabel = value;
                }
            }
        }

        public string STRUCTURE    // the Name property
        {
            set
            {
                if (Structure != value)
                {
                    BDIRTY = BDIRTY | 16;
                    Structure = value;
                }
            }
        }

        public string NATURALPRIMARYKEYS    // the Name property
        {
            set
            {
                if (NaturalPrimaryKeys != value)
                {
                    BDIRTY = BDIRTY | 32;
                    NaturalPrimaryKeys = value;
                }
            }
        }

        // internal List<SdtmCLDtls> mlstCodeNames = null;
    }

    class SdtmFieldInfo
    {
        public string VariableName = string.Empty;
        public string VariableLabel = string.Empty;
        public string DataType = string.Empty;
        public string FldLength = string.Empty;
        public string Origin = string.Empty;
        public string FldRole = string.Empty;
        public string ActivityRelated = string.Empty;
        public string SeqForOrder = string.Empty;
        public string ControlledTermsCodelist = string.Empty;
        public string Core = string.Empty;
        public string CDISCNotes = string.Empty;

        public int SecID = -1;
        public int FldID = -1;//unique PK
        public int BDIRTY = 0;


        //Property
        public string VARIABLENAME    // the Name property
        {
            set
            {
                if (VariableName != value)
                {
                    BDIRTY = BDIRTY | 1;
                    VariableName = value;
                }
            }
        }

        public string VARIABLELABEL    // the Name property
        {
            set
            {
                if (VariableLabel != value)
                {
                    BDIRTY = BDIRTY | 2;
                    VariableLabel = value;
                }
            }
        }

        public string TYPE    // the Name property
        {
            set
            {
                if (DataType != value)
                {
                    BDIRTY = BDIRTY | 4;
                    DataType = value;
                }
            }
        }

        public string LENGTH    // the Name property
        {
            set
            {
                if (FldLength != value)
                {
                    BDIRTY = BDIRTY | 8;
                    FldLength = value;
                }
            }
        }

        public string ORIGIN    // the Name property
        {
            set
            {
                if (Origin != value)
                {
                    BDIRTY = BDIRTY | 16;
                    Origin = value;
                }
            }
        }

        public string ROLE    // the Name property
        {
            set
            {
                if (FldRole != value)
                {
                    BDIRTY = BDIRTY | 32;
                    FldRole = value;
                }
            }
        }

        public string ACTIVITYRELATED    // the Name property
        {
            set
            {
                if (ActivityRelated != value)
                {
                    BDIRTY = BDIRTY | 64;
                    ActivityRelated = value;
                }
            }
        }

        public string SEQFORORDER    // the Name property
        {
            set
            {
                if (SeqForOrder != value)
                {
                    BDIRTY = BDIRTY | 128;
                    SeqForOrder = value;
                }
            }
        }

        public string CONTROLLEDTERMSCODELIST    // the Name property
        {
            set
            {
                if (ControlledTermsCodelist != value)
                {
                    BDIRTY = BDIRTY | 128;
                    ControlledTermsCodelist = value;
                }
            }
        }

        public string CDISCNOTES    // the Name property
        {
            set
            {
                if (Core != value)
                {
                    BDIRTY = BDIRTY | 256;
                    CDISCNotes = value;
                }
            }
        }

        public string CORE    // the Name property
        {
            set
            {
                if (Core != value)
                {
                    BDIRTY = BDIRTY | 512;
                    Core = value;
                }
            }
        }
    }

    class SdtmCLDtls
    {
        #region DB_Fields
        public int CLID = -1;// PK in C o d e Lista Table

        public string Code = string.Empty; //PK
        public string CodelistCode = string.Empty;
        public string CodelistExtensible = string.Empty;
        public string CodelistName = string.Empty;
        public string CDISCSubmissionValue = string.Empty;
        public string CDISCSynonym = string.Empty;
        public string CDISCDefinition = string.Empty;
        public string NCIPreferredTerm = string.Empty;

        public int CNID = -1; // PK in C o d e Names Table

        // Row Level Dirty flag.
        public int BDIRTY = 0; // Don't Set/Get for this - only performance
        #endregion DB_Fields

        // Other fields for supporting
        internal List<SdtmCLDtls> mlstCodeNames = null;

        public string CODE2    // the Name property
        {
            set
            {
                if (Code != value)
                {
                    BDIRTY = BDIRTY | 2;
                    Code = value;
                }
            }
        }

        public string CL_CODE    // the Name property
        {
            set
            {
                if (CodelistCode != value)
                {
                    BDIRTY = BDIRTY | 4;
                    CodelistCode = value;
                }
            }
        }

        public string CL_EXTENSIBLE    // the Name property
        {
            set
            {
                if (CodelistExtensible != value)
                {
                    BDIRTY = BDIRTY | 8;
                    CodelistExtensible = value;
                }
            }
        }

        public string CL_NAME    // the Name property
        {
            set
            {
                if (CodelistName != value)
                {
                    BDIRTY = BDIRTY | 16;
                    CodelistName = value;
                }
            }
        }

        public string CDISCSUBMISSIONVALUE    // the Name property
        {
            set
            {
                if (CDISCSubmissionValue != value)
                {
                    BDIRTY = BDIRTY | 32;
                    CDISCSubmissionValue = value;
                }
            }
        }

        public string CDISCSYNONYM    // the Name property
        {
            set
            {
                if (CDISCSynonym != value)
                {
                    BDIRTY = BDIRTY | 64;
                    CDISCSynonym = value;
                }
            }
        }

        public string CDISCDEFINITION    // the Name property
        {
            set
            {
                if (CDISCDefinition != value)
                {
                    BDIRTY = BDIRTY | 128;
                    CDISCDefinition = value;
                }
            }
        }

        public string NCIPREFERREDTERM    // the Name property
        {
            set
            {
                if (NCIPreferredTerm != value)
                {
                    BDIRTY = BDIRTY | 256;
                    NCIPreferredTerm = value;
                }
            }
        }
    }

    enum SdtmSheetType
    {
        CodeList,
        Section,
        SectionFields,
        DomainFields,
        Invalid
    }

    class SdtmImportData
    {
        int iRetVal = 0;
        internal DataTable dtblXsl = new DataTable();
        private string strSheetName = string.Empty;
        static internal string mstrErrorText = string.Empty;
        static private string strXlsPath = string.Empty;

        //public Dictionary<string, List<SdtmCLDtls>> mobjCN = new Dictionary<string, List<SdtmCLDtls>>(); //Key CodeList C o d e, value code list item detail.

        //public List<SdtmCLDtls> mlstCNs = new List<SdtmCLDtls>(); //Key CodeList C o d e, value code list item detail.
        public Dictionary<string, SdtmCLDtls> mobjCL = new Dictionary<string, SdtmCLDtls>(); //Key CodeList C o d e, value code list item detail.
        public Dictionary<string, SdtmCLDtls> mobjCNms = new Dictionary<string, SdtmCLDtls>(); //Key CodeList C o d e, value code list item detail.

        public void GetColumnNameIndexs(ref DataTable pdtblXls, ref Dictionary<string, int> pdicColNmsIdx)
        {
            if (pdicColNmsIdx == null)
                pdicColNmsIdx = new Dictionary<string, int>();
            else
                pdicColNmsIdx.Clear();

            string[] lstrAr = null;
            string lstrColNm = string.Empty;
            int lintColIdx = 0;
            foreach (DataColumn col in pdtblXls.Columns)
            {
                lstrColNm = col.ColumnName.Trim().ToUpper();
                lstrColNm = lstrColNm.Replace(" ", "");
                lstrColNm = lstrColNm.Replace(".", "");
                lstrColNm = lstrColNm.Replace(",", "");
                lstrColNm = lstrColNm.Replace("#", "");
                lstrAr = lstrColNm.Split('(');
                lstrColNm = lstrAr[0];
                if (pdicColNmsIdx.Keys.Contains(lstrColNm) == false)
                    pdicColNmsIdx[lstrColNm] = lintColIdx;

                lintColIdx++;
            }
        }

        public void MergeSectionData(DataTable dtblXls, Dictionary<string, SdtmSectionInfo> pobjSecs)
        {
            if (dtblXls == null)
                return;

            string lstrTmp = string.Empty;
            string lstrCLExt = string.Empty;
            // Merge DB and Excel Data
            if (dtblXls != null)
            {
                SdtmSectionInfo lobjTmp = null;
                Dictionary<string, int> ldicColNmsIdx = null;
                GetColumnNameIndexs(ref dtblXls, ref ldicColNmsIdx);
                if (ldicColNmsIdx.Count < 1)
                    return;

                int lintColIdx_AR = -1; //ActivityRelated
                int lintColIdx_SecNm = -1; //DataSetName
                int lintColIdx_SecLbl = -1; //DataSetLabel
                int lintColIdx_Cls = -1; // ObservationClass
                int lintColIdx_Struct = -1; //Structure
                int lintColIdx_NPks = -1;//NaturalPrimaryKeys
                bool lblnFlagDomNm = false;
                if (ldicColNmsIdx.TryGetValue("DATASETNAME", out lintColIdx_SecNm) == false)
                {
                    if (ldicColNmsIdx.TryGetValue("DOMAINPREFIX", out lintColIdx_SecNm) == false)
                        lintColIdx_SecNm = -1;
                    else
                        lblnFlagDomNm = true;
                }

                if (lintColIdx_SecNm < 1)
                    return;

                if (lblnFlagDomNm == false)
                {
                    if (ldicColNmsIdx.TryGetValue("ACTIVITYRELATED", out lintColIdx_AR) == false)
                        lintColIdx_AR = -1;

                    if (ldicColNmsIdx.TryGetValue("DATASETLABEL", out lintColIdx_SecLbl) == false)
                        lintColIdx_SecLbl = -1;

                    if (ldicColNmsIdx.TryGetValue("OBSERVATIONCLASS", out lintColIdx_Cls) == false)
                        lintColIdx_Cls = -1;

                    if (ldicColNmsIdx.TryGetValue("STRUCTURE", out lintColIdx_Struct) == false)
                        lintColIdx_Struct = -1;

                    if (ldicColNmsIdx.TryGetValue("NATURALPRIMARYKEYS", out lintColIdx_NPks) == false)
                        lintColIdx_NPks = -1;
                }


                foreach (DataRow rDB in dtblXls.Rows)
                {
                    lstrTmp = rDB[lintColIdx_SecNm].ToString().Trim().ToUpper();
                    if (lstrTmp.Length > 0 || lblnFlagDomNm)
                    {
                        if (pobjSecs.TryGetValue(lstrTmp, out lobjTmp) == false)
                        {
                            lobjTmp = new SdtmSectionInfo();
                            lobjTmp.DATASETNAME = lstrTmp;
                            pobjSecs.Add(lstrTmp, lobjTmp);
                        }
                        else
                            lstrTmp = lstrTmp;

                        if (lintColIdx_SecLbl != -1)
                        {
                            lobjTmp.DATASETLABEL = rDB[lintColIdx_SecLbl].ToString();

                            if (lintColIdx_Cls != -1)
                                lobjTmp.OBSERVATIONCLASS = rDB[lintColIdx_Cls].ToString();

                            if (lintColIdx_AR != -1)
                                lobjTmp.ACTIVITYRELATED = rDB[lintColIdx_AR].ToString();

                            if (lintColIdx_Struct != -1)
                                lobjTmp.STRUCTURE = rDB[lintColIdx_Struct].ToString();

                            if (lintColIdx_NPks != -1)
                                lobjTmp.NATURALPRIMARYKEYS = rDB[lintColIdx_NPks].ToString();
                        }
                    }
                }
            }
        }

        public void MergeFieldData(DataTable dtblXls, string pstrDominNm, Dictionary<string, SdtmSectionInfo> pobjSecs)
        {
            if (dtblXls == null)
                return;

            string lstrFldNm = string.Empty;
            string lstrCLExt = string.Empty;
            // Merge DB and Excel Data
            if (dtblXls != null)
            {
                SdtmFieldInfo lobjTmp = null;
                Dictionary<string, int> ldicColNmsIdx = null;
                GetColumnNameIndexs(ref dtblXls, ref ldicColNmsIdx);
                if (ldicColNmsIdx.Count < 1)
                    return;

                int lintColIdx_AR = -1; //ActivityRelated
                int lintColIdx_FldNm = -1; //DataSetName
                int lintColIdx_FldLbl = -1; //DataSetLabel
                int lintColIdx_DType = -1; // ObservationClass
                int lintColIdx_FldLen = -1; //Structure
                int lintColIdx_Origin = -1;//NaturalPrimaryKeys
                int lintColIdx_FldRole = -1;
                int lintColIdx_SeqForOrde = -1;
                int lintColIdx_ConTermsCL = -1;
                // int lintColIdx_DomainNm = -1;
                int lintColIdx_SecNm = -1;

                int lintColIdx_Core = -1;
                int lintColIdx_CDiskNotes = -1;


                if (ldicColNmsIdx.TryGetValue("VARIABLENAME", out lintColIdx_FldNm) == false)
                    lintColIdx_FldNm = -1;

                if (lintColIdx_FldNm < 1)
                    return;

                if (ldicColNmsIdx.TryGetValue("VARIABLELABEL", out lintColIdx_FldLbl) == false)
                    lintColIdx_FldLbl = -1;
                if (ldicColNmsIdx.TryGetValue("ACTIVITYRELATED", out lintColIdx_AR) == false)
                {
                    if (ldicColNmsIdx.TryGetValue("OBSERVATIONCLASS", out lintColIdx_AR) == false)
                        lintColIdx_AR = -1;
                }
                if (ldicColNmsIdx.TryGetValue("TYPE", out lintColIdx_DType) == false)
                    lintColIdx_DType = -1;
                if (ldicColNmsIdx.TryGetValue("LENGTH", out lintColIdx_FldLen) == false)
                    lintColIdx_FldLen = -1;
                if (ldicColNmsIdx.TryGetValue("ORIGIN", out lintColIdx_Origin) == false)
                    lintColIdx_Origin = -1;
                if (ldicColNmsIdx.TryGetValue("ROLE", out lintColIdx_FldRole) == false)
                    lintColIdx_FldRole = -1;
                if (ldicColNmsIdx.TryGetValue("SEQFORORDER", out lintColIdx_SeqForOrde) == false)
                    lintColIdx_SeqForOrde = -1;
                if (ldicColNmsIdx.TryGetValue("CONTROLLEDTERMSCODELISTORFORMAT", out lintColIdx_ConTermsCL) == false)
                    lintColIdx_ConTermsCL = -1;

                if (ldicColNmsIdx.TryGetValue("CDISCNOTES", out lintColIdx_CDiskNotes) == false)
                    lintColIdx_CDiskNotes = -1;

                if (ldicColNmsIdx.TryGetValue("CORE", out lintColIdx_Core) == false)
                    lintColIdx_Core = -1;

                if (ldicColNmsIdx.TryGetValue("DATASETNAME", out lintColIdx_SecNm) == false)
                {
                    if (ldicColNmsIdx.TryGetValue("DOMAINPREFIX", out lintColIdx_SecNm) == false)
                        lintColIdx_SecNm = -1;
                }

                Dictionary<string, SdtmFieldInfo> llstFlds = null;
                SdtmSectionInfo pobjSec = null;
                if (pstrDominNm != null)
                {
                    pstrDominNm = pstrDominNm.Trim().ToUpper();
                    if (pstrDominNm.Length > 0)
                    {
                        if (pobjSecs.TryGetValue(pstrDominNm, out pobjSec) == false)
                            return;
                        llstFlds = pobjSec.mdicFlds;
                    }
                }

                //string lstrFldKey = strin 
                string strFldKey = string.Empty;
                int idx = 0;
                try
                {

                    foreach (DataRow rDB in dtblXls.Rows)
                    {
                        idx++;
                        lstrFldNm = rDB[lintColIdx_FldNm].ToString().Trim().ToUpper();
                        if ("--MODIFY" == lstrFldNm)
                            lstrFldNm = lstrFldNm;

                        strFldKey = lstrFldNm;
                        if (lstrFldNm.Length > 0)
                        {
                            if (lintColIdx_SecNm != -1)
                            {
                                string strTmp = rDB[lintColIdx_SecNm].ToString().Trim().ToUpper();
                                if (strTmp.Length > 0 || pstrDominNm.Length < 1)
                                {
                                    //pstrDominNm = strTmp;
                                    if (pobjSecs.TryGetValue(strTmp, out pobjSec) == false)
                                        continue;
                                    if (pobjSec.mdicFlds == null)
                                        pobjSec.mdicFlds = new Dictionary<string, SdtmFieldInfo>();

                                    llstFlds = pobjSec.mdicFlds;

                                    //strFldKey = string.Format("{0}.{1}", pobjSec.SecID, lstrFldNm);
                                }
                            }

                            /*if (llstFlds == null)
                            {
                                pstrDominNm = rDB[lintColIdx_DomainNm].ToString().Trim().ToUpper();
                                if (pobjSecs.TryGetValue(pstrDominNm, out pobjSec) == false)
                                    continue;
                                llstFlds = pobjSec.mdicFlds;
                            }*/

                            if (llstFlds == null)
                                continue;

                            if (llstFlds.TryGetValue(strFldKey, out lobjTmp) == false)
                            {
                                lobjTmp = new SdtmFieldInfo();
                                lobjTmp.VARIABLENAME = lstrFldNm;
                                llstFlds.Add(lstrFldNm, lobjTmp);
                            }
                            else
                                lobjTmp = lobjTmp;

                            lobjTmp.SecID = pobjSec.SecID;

                            if (lintColIdx_FldLbl != -1)
                                lobjTmp.VARIABLELABEL = rDB[lintColIdx_FldLbl].ToString();

                            if (lintColIdx_DType != -1)
                                lobjTmp.TYPE = rDB[lintColIdx_DType].ToString();

                            if (lintColIdx_AR != -1)
                                lobjTmp.ACTIVITYRELATED = rDB[lintColIdx_AR].ToString();

                            if (lintColIdx_FldLen != -1)
                                lobjTmp.LENGTH = rDB[lintColIdx_FldLen].ToString();

                            if (lintColIdx_Origin != -1)
                                lobjTmp.ORIGIN = rDB[lintColIdx_Origin].ToString();

                            if (lintColIdx_FldRole != -1)
                                lobjTmp.ROLE = rDB[lintColIdx_FldRole].ToString();

                            if (lintColIdx_SeqForOrde != -1)
                                lobjTmp.SEQFORORDER = rDB[lintColIdx_SeqForOrde].ToString();

                            if (lintColIdx_ConTermsCL != -1)
                                lobjTmp.CONTROLLEDTERMSCODELIST = rDB[lintColIdx_ConTermsCL].ToString();

                            if (lintColIdx_CDiskNotes != -1)
                                lobjTmp.CDISCNOTES = rDB[lintColIdx_CDiskNotes].ToString();

                            if (lintColIdx_Core != -1)
                                lobjTmp.CORE = rDB[lintColIdx_Core].ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        public void MergeCLData(DataTable dtblXls, Dictionary<string, SdtmCLDtls> pobjCL)
        {
            if (dtblXls == null)
                return;

            string lstrTmp = string.Empty;
            string lstrCLExt = string.Empty;
            // Merge DB and Excel Data
            // mobjCL.Clear();
            // mobjCN.Clear();
            if (dtblXls != null)
            {
                SdtmCLDtls lobjTmp = new SdtmCLDtls();
                Dictionary<string, int> ldicColNmsIdx = null;
                GetColumnNameIndexs(ref dtblXls, ref ldicColNmsIdx);

                int lintColIdx_Ex = -1;
                int lintColIdx_CDiscDef = -1;
                int lintColIdx_Code = -1;
                int lintColIdx_CDiscSubVal = -1;
                int lintColIdx_CDiscSync = -1;
                int lintColIdx_ClNm = -1;
                int lintColIdx_NCIPreTerm = -1;

                if (ldicColNmsIdx.TryGetValue("CODELISTEXTENSIBLE", out lintColIdx_Ex) == false)
                    lintColIdx_Ex = -1;

                if (lintColIdx_Ex < 1)
                    return;

                if (ldicColNmsIdx.TryGetValue("CODE", out lintColIdx_Code) == false)
                    lintColIdx_Code = -1;
                if (ldicColNmsIdx.TryGetValue("CDISCDEFINITION", out lintColIdx_CDiscDef) == false)
                    lintColIdx_CDiscDef = -1;
                if (ldicColNmsIdx.TryGetValue("CDISCSUBMISSIONVALUE", out lintColIdx_CDiscSubVal) == false)
                    lintColIdx_CDiscSubVal = -1;
                if (ldicColNmsIdx.TryGetValue("CDISCSYNONYM", out lintColIdx_CDiscSync) == false)
                    lintColIdx_CDiscSync = -1;
                if (ldicColNmsIdx.TryGetValue("CODELISTNAME", out lintColIdx_ClNm) == false)
                    lintColIdx_ClNm = -1;
                if (ldicColNmsIdx.TryGetValue("NCIPREFERREDTERM", out lintColIdx_NCIPreTerm) == false)
                    lintColIdx_NCIPreTerm = -1;

                foreach (DataRow rDB in dtblXls.Rows)
                {
                    lstrCLExt = rDB[lintColIdx_Ex].ToString().Trim();
                    if (lstrCLExt.Length > 0)
                    {
                        lstrTmp = Convert.ToString(rDB[lintColIdx_Code]).Trim().ToUpper();
                        if (pobjCL.TryGetValue(lstrTmp, out lobjTmp) == false)
                        {
                            lobjTmp = new SdtmCLDtls();
                            lobjTmp.CODE2 = lstrTmp;
                            pobjCL.Add(lstrTmp, lobjTmp);
                        }
                        lobjTmp.CL_EXTENSIBLE = lstrCLExt;
                        lobjTmp.CDISCDEFINITION = rDB[lintColIdx_CDiscDef].ToString();
                        lobjTmp.CDISCSUBMISSIONVALUE = rDB[lintColIdx_CDiscSubVal].ToString();
                        lobjTmp.CDISCSYNONYM = rDB[lintColIdx_CDiscSync].ToString();
                        lobjTmp.CL_NAME = rDB[lintColIdx_ClNm].ToString();
                        lobjTmp.NCIPREFERREDTERM = rDB[lintColIdx_NCIPreTerm].ToString();
                    }
                }
            }
        }

        public void MergeCNData(DataTable dtblXls, Dictionary<string, SdtmCLDtls> pobjCNms, Dictionary<string, SdtmCLDtls> pobjCL)
        {
            if (dtblXls == null)
                return;

            string lstrTmp = string.Empty;
            string lstrCLExt = string.Empty;
            // Merge DB and Excel Data
            //   mobjCL.Clear();
            //    mobjCN.Clear();

            try
            {
                if (dtblXls != null)
                {
                    Dictionary<string, int> ldicColNmsIdx = null;
                    GetColumnNameIndexs(ref dtblXls, ref ldicColNmsIdx);

                    int lintColIdx_Ex = -1;
                    int lintColIdx_CDiscDef = -1;
                    int lintColIdx_Code = -1;
                    int lintColIdx_CDiscSubVal = -1;
                    int lintColIdx_CDiscSync = -1;
                    int lintColIdx_ClNm = -1;
                    int lintColIdx_ClCode = -1;
                    int lintColIdx_NCIPreTerm = -1;

                    if (ldicColNmsIdx.TryGetValue("CODELISTEXTENSIBLE", out lintColIdx_Ex) == false)
                        lintColIdx_Ex = -1;
                    if (ldicColNmsIdx.TryGetValue("CODE", out lintColIdx_Code) == false)
                        lintColIdx_Code = -1;
                    if (ldicColNmsIdx.TryGetValue("CDISCDEFINITION", out lintColIdx_CDiscDef) == false)
                        lintColIdx_CDiscDef = -1;
                    if (ldicColNmsIdx.TryGetValue("CDISCSUBMISSIONVALUE", out lintColIdx_CDiscSubVal) == false)
                        lintColIdx_CDiscSubVal = -1;
                    if (ldicColNmsIdx.TryGetValue("CDISCSYNONYM", out lintColIdx_CDiscSync) == false)
                        lintColIdx_CDiscSync = -1;
                    if (ldicColNmsIdx.TryGetValue("CODELISTNAME", out lintColIdx_ClNm) == false)
                        lintColIdx_ClNm = 0;
                    if (ldicColNmsIdx.TryGetValue("NCIPREFERREDTERM", out lintColIdx_NCIPreTerm) == false)
                        lintColIdx_NCIPreTerm = -1;
                    if (ldicColNmsIdx.TryGetValue("CODELISTCODE", out lintColIdx_ClCode) == false)
                        lintColIdx_ClCode = -1;

                    lintColIdx_NCIPreTerm = lintColIdx_NCIPreTerm;
                    SdtmCLDtls lobjCN = null;
                    foreach (DataRow rDB in dtblXls.Rows)
                    {
                        if (rDB[lintColIdx_Ex] == null || rDB[lintColIdx_Ex] == DBNull.Value)
                            lstrCLExt = string.Empty;
                        else
                            lstrCLExt = rDB[lintColIdx_Ex].ToString().Trim();

                        if (lstrCLExt.Length < 1) //handing only C o d e Names
                        {
                            lstrTmp = Convert.ToString(rDB[lintColIdx_Code]).Trim().ToUpper();
                            //if (pobjCNms.TryGetValue(lstrTmp, out lobjCN) == false)
                            //{
                            lobjCN = new SdtmCLDtls();
                            lobjCN.CODE2 = lstrTmp;
                            // pobjCNms.Add(lstrTmp, lobjCN);
                            //}
                            //else
                            //    lstrTmp = lstrTmp;

                            if (lintColIdx_CDiscDef != -1)
                                lobjCN.CDISCDEFINITION = rDB[lintColIdx_CDiscDef].ToString();

                            if (lintColIdx_CDiscSubVal != -1)
                                lobjCN.CDISCSUBMISSIONVALUE = rDB[lintColIdx_CDiscSubVal].ToString();

                            if (lintColIdx_CDiscSync != -1)
                                lobjCN.CDISCSYNONYM = rDB[lintColIdx_CDiscSync].ToString();

                            //if(lintColIdx_ClNm != -1)
                            //    lobjCN.CodelistName = rDB[lintColIdx_ClNm].ToString();

                            if (lintColIdx_NCIPreTerm != -1)
                                lobjCN.NCIPREFERREDTERM = rDB[lintColIdx_NCIPreTerm].ToString();

                            if (lintColIdx_ClCode != -1) // C o d e List Code
                            {
                                string lstrCL_Code = rDB[lintColIdx_ClCode].ToString().Trim().ToUpper();
                                lobjCN.CL_CODE = lstrCL_Code;

                                SdtmCLDtls lobjCL = null;
                                if (pobjCL.TryGetValue(lstrCL_Code, out lobjCL))
                                {
                                    if (lobjCL.mlstCodeNames == null)
                                        lobjCL.mlstCodeNames = new List<SdtmCLDtls>();

                                    lobjCN.CLID = lobjCL.CLID;

                                    lobjCL.mlstCodeNames.Add(lobjCN);
                                }
                                else
                                    lstrCL_Code = lstrCL_Code;
                            }
                            else
                                lintColIdx_ClCode = lintColIdx_ClCode;
                        }
                        else
                            lstrTmp = lstrTmp;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public SdtmSheetType GetSdtmImportSheetType(DataTable dbtlXls)
        {
            Dictionary<string, int> ldicColNmsIdx = null;
            GetColumnNameIndexs(ref dbtlXls, ref ldicColNmsIdx);

            int lintColIdx_Ex = -1;
            if (ldicColNmsIdx.TryGetValue("CODELISTEXTENSIBLE", out lintColIdx_Ex))
                return SdtmSheetType.CodeList;

            if (ldicColNmsIdx.TryGetValue("VARIABLENAME", out lintColIdx_Ex) && ldicColNmsIdx.TryGetValue("VARIABLELABEL", out lintColIdx_Ex)
               && ldicColNmsIdx.TryGetValue("ROLE", out lintColIdx_Ex) && ldicColNmsIdx.TryGetValue("TYPE", out lintColIdx_Ex)
               && ldicColNmsIdx.TryGetValue("DOMAINPREFIX", out lintColIdx_Ex))
                return SdtmSheetType.DomainFields;

            if (ldicColNmsIdx.TryGetValue("VARIABLENAME", out lintColIdx_Ex) && ldicColNmsIdx.TryGetValue("VARIABLELABEL", out lintColIdx_Ex)
                && ldicColNmsIdx.TryGetValue("ROLE", out lintColIdx_Ex) && ldicColNmsIdx.TryGetValue("TYPE", out lintColIdx_Ex))
                return SdtmSheetType.SectionFields;

            if (ldicColNmsIdx.TryGetValue("DATASETNAME", out lintColIdx_Ex) && ldicColNmsIdx.TryGetValue("DATASETLABEL", out lintColIdx_Ex)
                && ldicColNmsIdx.TryGetValue("NATURALPRIMARYKEYS", out lintColIdx_Ex))
                return SdtmSheetType.Section;


            return SdtmSheetType.Invalid;
        }

        public void ImportData(string pstrXlsPath)
        {
            strXlsPath = pstrXlsPath;
            //strXlsPath = ;

            DataSet ds = new DataSet();
            var excelConnectionString = ConnectionString(strXlsPath);
            OleDbConnection connection = new OleDbConnection();
            connection.ConnectionString = excelConnectionString;

            DataTable sheets = GetSchemaTable(excelConnectionString);
            string lstrTmp = string.Empty;

            List<string> lstColNm = new List<string>();
            List<int> lstColLen = new List<int>();
            int iSheetCnt = sheets.Rows.Count;
            Dictionary<string, SdtmSectionInfo> ldicSecs = null;

            Dictionary<string, DataTable> lstrSheetsProcessed = new Dictionary<string, DataTable>();
            DataTable dbtlXls = null;

            List<SdtmSectionInfo> llstSecNull = null;
            Load4DB<SdtmSectionInfo>(ObjectType.Dictionary, ref llstSecNull, ref ldicSecs, "DataSetName", "Select * from SDTM_ALLSECTIONLIST", false);

            //First round to process section details
            // second round is to fld details
            //for (int iRound = 0; iRound < 2; iRound++)
            {
                foreach (DataRow r in sheets.Rows)
                {
                    lstrTmp = r.ToString();
                    string lstrSheetName = r["TABLE_NAME"].ToString().Trim().ToUpper();
                    if (lstrSheetName.Length > 0)
                    {
                        //if (lstrSheetsProcessed.Contains(lstrSheetName) == true)
                        //    continue;
                        //lstrSheetsProcessed.Add(lstrSheetName); // Add the item to processed list.
                        try
                        {
                            if (lstrSheetName.IndexOf("CONTENTS") >= 0)
                                lstrSheetName = lstrSheetName;
                            string query = "SELECT * FROM [" + lstrSheetName + "]";
                            if (dbtlXls != null)
                                dbtlXls.Clear();
                            ds.Clear();
                            using (OleDbDataAdapter data = new OleDbDataAdapter(query, connection))
                            {
                                data.Fill(ds);
                                if (ds.Tables.Count > 0)
                                {
                                    dbtlXls = ds.Tables[0];

                                    //Validate the xls sheet;
                                    SdtmSheetType sdtmImportType = GetSdtmImportSheetType(dbtlXls);
                                    if (sdtmImportType == SdtmSheetType.Invalid)
                                        continue;

                                    if (sdtmImportType == SdtmSheetType.CodeList)
                                    {
                                        //check if the datatable is of codelist type
                                        List<SdtmCLDtls> lobjLstNull = null;
                                        //Dictionary<string, SdtmCLDtls> lobjDicNull = null;
                                        Load4DB<SdtmCLDtls>(ObjectType.Dictionary, ref lobjLstNull, ref mobjCL, "Code", "Select * from SDTM_CODELISTS", false);
                                        MergeCLData(dbtlXls, mobjCL);

                                        //Save the Data to CL
                                        string[] lstrExFlds_CL = { "CODELISTCODE", "CNID" };
                                        Save2DB_Lst(mobjCL.Values, "SDTM_CODELISTS", 0, lstrExFlds_CL, "CLID");
                                        ////   mobjCL.Clear();
                                        ////   Load4DB<SdtmCLDtls>(ObjectType.Dictionary, ref lobjLstNull, ref mobjCL, "Code", "Select * from SDTM_CODELISTS", false);

                                        /////////////////////////////////////////////////
                                        //Load the existing data - Code NAMES
                                        Load4DB<SdtmCLDtls>(ObjectType.Dictionary, ref lobjLstNull, ref mobjCNms, "Code", "Select * from SDTM_CODENAMES", false);
                                        MergeCNData(dbtlXls, mobjCNms, mobjCL);

                                        string[] lstrExFldsCNms = { "CODELISTEXTENSIBLE", "CODELISTNAME", "CODELISTCODE" }; //CODELISTCODE

                                        foreach (SdtmCLDtls cl in mobjCL.Values)
                                            Save2DB_Lst(cl.mlstCodeNames, "SDTM_CODENAMES", 0, lstrExFldsCNms, "CNID");
                                    }
                                    else if (sdtmImportType == SdtmSheetType.Section)
                                    {
                                        MergeSectionData(dbtlXls, ldicSecs);
                                        Save2DB_Lst(ldicSecs.Values, "SDTM_ALLSECTIONLIST", 0, null, "SECID");
                                    }
                                    else if (sdtmImportType == SdtmSheetType.SectionFields)
                                    {
                                        MergeSectionData(dbtlXls, ldicSecs);
                                        if (ldicSecs != null)
                                            Save2DB_Lst(ldicSecs.Values, "SDTM_ALLSECTIONLIST", 0, null, "SECID");

                                        if (ldicSecs != null)
                                        {
                                            SdtmSectionInfo pobjSec = null;
                                            string lstrDomainName = lstrSheetName.Trim().ToUpper();
                                            lstrDomainName = lstrDomainName.Replace("$", "");
                                            List<SdtmFieldInfo> ldicFlds = null;
                                            if (ldicSecs.TryGetValue(lstrDomainName, out pobjSec))
                                            {
                                                //List<SdtmFieldInfo> llstFldNull = null;
                                                //Load4DB<SdtmFieldInfo>(ObjectType.Dictionary, ref ldicFlds, ref pobjSec.mdicFlds, "VARIABLENAME", "select cast(SECID as varchar(50))  + '.' + VariableName  as SECIDFLDNM, * from SDTM_ALLFIELDLIST", false);
                                                Load4DB<SdtmFieldInfo>(ObjectType.Dictionary, ref ldicFlds, ref pobjSec.mdicFlds, "VARIABLENAME", string.Format("select * from SDTM_ALLFIELDLIST where SECID = (select SECID from SDTM_ALLSECTIONLIST where DataSetName ='{0}')", lstrDomainName), false);
                                                MergeFieldData(dbtlXls, lstrDomainName, ldicSecs);
                                                string[] lstrExFldsCNms = { "SECIDFLDNM" };
                                                Save2DB_Lst(pobjSec.mdicFlds.Values, "SDTM_ALLFIELDLIST", 0, lstrExFldsCNms, "FLDID");
                                            }
                                        }
                                        else
                                        {
                                            lstrSheetsProcessed.Add(lstrSheetName, dbtlXls);
                                        }
                                    }
                                    else if (sdtmImportType == SdtmSheetType.DomainFields)
                                    {
                                        MergeSectionData(dbtlXls, ldicSecs);
                                        if (ldicSecs != null)
                                            Save2DB_Lst(ldicSecs.Values, "SDTM_ALLSECTIONLIST", 0, null, "SECID");

                                        List<SdtmFieldInfo> llstFldNull = null;
                                        Dictionary<string, SdtmFieldInfo> ldicFlds = null;
                                        //Load4DB<SdtmFieldInfo>(ObjectType.Dictionary, ref llstFldNull, ref ldicFlds, "SECIDFLDNM", "select cast(SECID as varchar(4))  + '.' + VariableName  as SECIDFLDNM, * from SDTM_ALLFIELDLIST", false);
                                        string[] lstrExFldsCNms = { "SECIDFLDNM" };
                                        foreach (var s1 in ldicSecs)
                                        {
                                            string lstrDomainName = s1.Key;
                                            Load4DB<SdtmFieldInfo>(ObjectType.Dictionary, ref llstFldNull, ref s1.Value.mdicFlds, "VARIABLENAME", string.Format("select * from SDTM_ALLFIELDLIST where SECID = (select SECID from SDTM_ALLSECTIONLIST where DataSetName ='{0}')", lstrDomainName), false);
                                        }
                                        MergeFieldData(dbtlXls, "", ldicSecs);
                                        foreach (var s in ldicSecs)
                                        {
                                            if (s.Value.mdicFlds != null && s.Value.mdicFlds.Values != null)
                                                Save2DB_Lst(s.Value.mdicFlds.Values, "SDTM_ALLFIELDLIST", 0, lstrExFldsCNms, "FLDID");
                                        }
                                        ldicFlds = ldicFlds;
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }

                    }// end if condition - sheetname.len>0
                } // end of for loop - Sheets count
                //  iRound = iRound;

                foreach (var r in lstrSheetsProcessed)
                {
                    SdtmSectionInfo pobjSec = null;
                    string lstrDomainName = r.Key;
                    dbtlXls = r.Value;
                    List<SdtmFieldInfo> ldicFlds = null;
                    if (ldicSecs.TryGetValue(lstrDomainName, out pobjSec))
                    {
                        //List<SdtmFieldInfo> llstFldNull = null;
                        Load4DB<SdtmFieldInfo>(ObjectType.Dictionary, ref ldicFlds, ref pobjSec.mdicFlds, "VARIABLENAME", "select cast(SECID as varchar(50))  + '.' + VariableName  as SECIDFLDNM, * from SDTM_ALLFIELDLIST", false);
                        MergeFieldData(dbtlXls, lstrDomainName, ldicSecs);
                    }
                }
            } // end of for loop - iRound.
            // GetRecords(strXlsPath);
        }

        internal int GetRecords(string pstrExcelPath)
        {
            DataSet ds = new DataSet();
            int iRetVal = GetXlsSheetData2(strSheetName, ds, pstrExcelPath);

            dtblXsl = ds.Tables[0];

            // if (iRetVal == 0)
            //     iRetVal = GetRecordsFromDB();

            return iRetVal;
        }

        internal static string ConnectionString(string filePath)
        {
            string fileExtension = Path.GetExtension(filePath);

            //if (fileExtension == ".xls")
            //    return "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + filePath + //Provider=Microsoft.Jet.OLEDB.4.0; Provider=Microsoft.ACE.OLEDB.12.0;
            //        ";Extended Properties=Excel 8.0;";//;HDR=Yes
            //else if (fileExtension == ".xlsx")
                return "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filePath +
                    ";Extended Properties=\"Excel 12.0 Xml;HDR=Yes;IMEX=1\";";
            //else if (fileExtension == ".xlsm")
            //    return "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + filePath +
            //       ";Extended Properties=Excel 8.0 Macro;HDR=Yes\";";//;HDR=Yes
            //else
            //    return "";
        }

        static DataTable GetSchemaTable(string connectionString)
        {
            using (OleDbConnection connection = new
                       OleDbConnection(connectionString))
            {
                connection.Open();
                DataTable schemaTable = connection.GetOleDbSchemaTable(
                    OleDbSchemaGuid.Tables,
                    new object[] { null, null, null, "TABLE" });
                return schemaTable;
            }
        }

        protected int GetXlsSheetData2(string strSheetName, DataSet ds, string strXlsPath)
        {
            try
            {
                OleDbConnection oledbConn = new OleDbConnection(ConnectionString(strXlsPath));

                // Open connection with the database.
                oledbConn.Open();   // ERROR: External table is not in the expected format.

                // The code to follow uses a SQL SELECT command to display the data from the worksheet.
                // Create new OleDbCommand to return data from worksheet.
                string strSQL = String.Format(@"SELECT * FROM [{0}$]", strSheetName);
                OleDbCommand oledbCmdSelect = new OleDbCommand(strSQL, oledbConn);


                //OleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, New Object() {Nothing, Nothing, Nothing, "TABLE"})

                // Create new OleDbDataAdapter that is used to build a DataSet
                // based on the preceding SQL SELECT statement.
                OleDbDataAdapter oledbAdapter = new OleDbDataAdapter();

                // Pass the Select command to the adapter.
                oledbAdapter.SelectCommand = oledbCmdSelect;

                // Create new DataSet to hold information from the worksheet.
                //DataSet oledbDataset = new DataSet();

                // Fill the DataSet with the information from the worksheet.
                oledbAdapter.Fill(ds);//oledbAdapter.Fill(oledbDataset, "Codelists$");
                oledbConn.Close();
                //DisplayData(ds);
                return 0;
            }
            catch (Exception ex)
            {
                WriteToLog("Exception:" + ex.Message, "GetXlsSheetData");
                return 'E';
            }
        }

        internal int WriteToLog(string pstrErrorMsg, string pstrAdditionalInfo = "", int? pintRowID = null)
        {
            StringBuilder lstrbError = new StringBuilder();
            lstrbError.AppendFormat("Import CRF Failed. \n\n Error : {0}", pstrErrorMsg);

            if (pstrAdditionalInfo != null && pstrAdditionalInfo.Length > 0)
                lstrbError.AppendFormat("\n\n Addtional Info(Location) : {0}", pstrAdditionalInfo);

            if (pintRowID != null)
                lstrbError.AppendFormat("\n\nSheetname : {0}\nRowID : {1}", strSheetName, pintRowID.Value);

            mstrErrorText = lstrbError.ToString();
            MessageBox.Show(mstrErrorText);
            return 1;
        }

        //static public SqlConnection openConnection2()
        //{
        //    SqlConnection objConnection = null;
        //    string strConStr = string.Empty;
        //    try
        //    {
        //        // Messa geB ox.SH(Application.StartupPath);
        //        try
        //        {
        //            strConStr = GetConnectionString();
        //            objConnection = new SqlConnection(strConStr);
        //            objConnection.Open();
        //        }
        //        catch (Exception)
        //        {
        //            //Debug2.HandleException(0, "", ref ex2);
        //            strConStr = SqlConnectionString;// "PROVIDER=Microsoft.Jet.OLEDB.4.0;Jet OLEDB:Database Password=9989010234;Data Source = " + string.Format(@"{0}\P2Mdb.mdb", Application.StartupPath);
        //            objConnection.ConnectionString = strConStr;
        //            objConnection.Open();
        //        }
        //        return objConnection;
        //    }
        //    catch (Exception ex2)
        //    {
        //        string ERROR = string.Format("Exception in open Connection() -\n\n {0} \n\n{1}", strConStr, ex2.ToString());
        //        Debug2.HandleException(0, ERROR, ref ex2);
        //        return null;
        //    }
        //}

        static string GetFieldValueAsString(object objFldVal, Type fldType)
        {  // 00000 null value for date,int and double datyapes
            try
            {
                if (fldType == typeof(string))
                {
                    if (objFldVal == DBNull.Value || objFldVal == null)
                        return "''";

                    //  string strVal = objFldVal.ToString();
                    string strFldVal2 = objFldVal.ToString().Trim().Replace("'", "''");
                    return string.Format("'{0}'", strFldVal2);
                }

                if (objFldVal == DBNull.Value)
                    return "null";

                if (objFldVal == null)
                    return "null";

                if (fldType == typeof(DateTime))
                    return string.Format("'{0}'", objFldVal.ToString().Trim());

                if (fldType == typeof(bool))
                {
                    bool blnVal = Convert.ToBoolean(objFldVal);
                    return (blnVal == true ? "-1" : "0");
                }

                if (fldType.IsEnum)
                    return string.Format("'{0}'", objFldVal);

                return objFldVal.ToString();
            }
            catch (Exception ex2)
            {
                MessageBox.Show(ex2.Message);
                //Debug2.HandleException(0, "", ref ex2);
                return "null";
            }
        }

        // 000 - // Return identify column value in insert statement.
        // Field wise dirty field code.
        // strExFlds - List the fields that are 1. Part of public member variable but not part of DB or 2. Add fields that doen't needs to be saved to UB.
        static public bool Save2DB_Lst<T>(ICollection<T> lstData, string strTableName, int pintAnPkIdx, string[] strExFlds, params string[] strPKFlds)
        { // <T>, IEnumerable<T>, IList, ICollection, IEnumerable
            if (strPKFlds == null)
            {
                MessageBox.Show("PrimaryKeyField can't be null.");
                return false;
            }

            if (lstData == null) // ParameterValidation
            {
                MessageBox.Show("Datatable==null, No data is there to update.");
                return false;
            }

            if (pintAnPkIdx != -1)
            {
                if (pintAnPkIdx >= strPKFlds.Length)
                {
                    MessageBox.Show("Invalid ANPK index. Index should be in the range 0 to " + strPKFlds.Length.ToString());
                    return false;
                }
            }

            if (lstData.Count < 1) // ParameterValidation
            {
                MessageBox.Show("Rows.Count==0, No rows present to update.");
                return true;
            }

            if (strTableName.Trim().Length < 1) // ParameterValidation
            {
                MessageBox.Show("TableName Can't be blank.");
                return false;
            }

            bool bRetVal = false;
            try
            {
                //frmMain.dbLock.EnterWriteLock();

                StringBuilder strbVals = new StringBuilder();
                StringBuilder strbSQLWhere = new StringBuilder();
                string strFldLst4Insert = string.Empty;
                string strSQL = string.Empty;

                //Change the fieldname to upper case to avoid casesensitive issues.
                if (strPKFlds != null)
                {
                    for (int i = 0; i < strPKFlds.Length; i++)
                        strPKFlds[i] = strPKFlds[i].Trim().ToUpper();
                }

                if (strExFlds != null)
                {
                    for (int i = 0; i < strExFlds.Length; i++)
                        strExFlds[i] = strExFlds[i].Trim().ToUpper(); //if (strExFlds[i] == "ANPK") strExFlds[i] = "123";// handle ANPK column which might have added accidentally.// some invalide field name becuase no field name starts with numbers. 
                }

                string[] aClsFlds = null;
                string strColNm = string.Empty;
                FieldInfo fldPkInfo = null;
                // prepare the comma separated field list for insert.
                StringBuilder strbFldList = new StringBuilder();
                FieldInfo[] arrFlds = typeof(T).GetFields();
                aClsFlds = new string[arrFlds.Length];
                int iDirtyFldIdx = -1;
                int idxCol = 0;

                string pstrAnPkFldNm = null;
                if (pintAnPkIdx != -1)
                    pstrAnPkFldNm = strPKFlds[pintAnPkIdx];

                foreach (System.Reflection.FieldInfo a in arrFlds)
                {
                    strColNm = a.Name.Trim().ToUpper();
                    idxCol++;

                    if (strColNm == "BDIRTY")
                    {
                        iDirtyFldIdx = idxCol - 1;
                        continue;
                    }

                    if (pstrAnPkFldNm != null && strColNm == pstrAnPkFldNm) //if (strColNm == "ANPK")
                    {
                        fldPkInfo = a;
                        continue;
                    }

                    if (strExFlds != null && strExFlds.Contains(strColNm) == true)// exclue the fields that are part of tmp fields - like tmp flds SortFld, calculated fields.
                        continue;

                    aClsFlds[idxCol - 1] = strColNm;
                    if (strbFldList.Length > 0)
                        strbFldList.Append(",");
                    strbFldList.Append(strColNm.ToUpper());
                }
                strFldLst4Insert = strbFldList.ToString();
                strbFldList.Clear();
                //strbFldList.Remove(0, strbFldList.Length);
                // ParameterValidation
                if (strPKFlds == null && fldPkInfo == null)
                {
                    MessageBox.Show("Either AntoNumberField or PrimaryKeyField should be present.");
                    return false;
                }

                DBHelper lobjDB = new DBHelper();

                //using (IDbConnection con2 = lobjDB.GetConnObject())
                {
                    //using (IDbCommand command = lobjDB.GetCommand())
                    {
                        string strWhereAnpk = string.Empty;
                        bool bUpdate = true;
                        string strFldValTmp = string.Empty;
                        // command.Connection = con2;
                        int idx2 = 0;
                        int lintRowDirty = 0;
                        foreach (T dr in lstData)
                        {
                            strbSQLWhere.Remove(0, strbSQLWhere.Length);// Clear the fields
                            bUpdate = true;
                            idx2 = 0;
                            bool bValidANFldData = false;

                            if (fldPkInfo != null) // if pk field present
                            {
                                int iANPK = frmMain.Convert2Int23(fldPkInfo.GetValue(dr), -1);//frmMain.Convert2Int23(arrFlds[iANFldIdx].GetValue(dr), -1);
                                if (iANPK > 0) //if valid anpk field
                                {
                                    strWhereAnpk = string.Format("{0}={1}", pstrAnPkFldNm, iANPK);
                                    bValidANFldData = true;
                                }
                                else
                                { // invalide value for anpk so do insert record here
                                    idx2++;
                                    bUpdate = false; // so that insert will be executed first without trying for update
                                }
                            }

                            // arrFlds = dr.GetType().GetFields();//00000
                            if (bUpdate && iDirtyFldIdx >= 0) // record level dirty flag checking
                            {
                                lintRowDirty = Convert.ToInt32(arrFlds[iDirtyFldIdx].GetValue(dr));// record not modified so exit
                                if (lintRowDirty == 0)
                                    continue;
                            }

                            for (; idx2 < 2; idx2++)//first round for update statement, second round for insert statement.
                            {
                                strbVals.Remove(0, strbVals.Length);

                                //bool bInited = false;
                                idxCol = 0;
                                foreach (FieldInfo col2 in arrFlds) //foreach (FieldInfo4DB col in lstFieldInfo) //foreach (DataColumn col in lstData.Columns)
                                {
                                    strColNm = aClsFlds[idxCol];
                                    idxCol++;

                                    if (strColNm == null) // either ANPK Field or ExcludeFields
                                        continue;

                                    if (bUpdate && (iDirtyFldIdx >= 0) && ((lintRowDirty & (1 << (idxCol - 1))) == 0))
                                        continue;

                                    #region CommentedCode
                                    /*  if (bInited == false) // compute this value only once per row
                                    {
                                        bInited = true;
                                        if (bUpdate && fldPkInfo != null) // if pk field present
                                        {
                                            int iANPK = frmMain.Convert2Int23(fldPkInfo.GetValue(dr), -1);//frmMain.Convert2Int23(arrFlds[iANFldIdx].GetValue(dr), -1);
                                            if (iANPK >= 0) //if valid anpk field
                                            {
                                                strWhereAnpk = string.Format("ANPK={0}", iANPK);
                                                bValidANFldData = true;
                                            }
                                            //else
                                            //{ // invalide value for anpk so do insert record here
                                            //    idx2++;
                                            //    bUpdate = false; // so that insert will be executed first without trying for update
                                            //}
                                        }
                                    } */
                                    #endregion

                                    bool bIsPkFld4Where = false;
                                    if (bUpdate && bValidANFldData == false)
                                    {
                                        if (strPKFlds != null && strPKFlds.Contains(strColNm))
                                            bIsPkFld4Where = true;
                                    }

                                    strFldValTmp = GetFieldValueAsString(col2.GetValue(dr), col2.FieldType); // col.GetValue used two times optimize
                                    if (bIsPkFld4Where) // prepare where condition for update statement
                                    {
                                        if (strbSQLWhere.Length > 0)
                                            strbSQLWhere.Append(" AND ");

                                        strbSQLWhere.Append(strColNm);
                                        strbSQLWhere.Append("=");
                                        strbSQLWhere.Append(strFldValTmp);
                                    }
                                    else
                                    {
                                        // Applicatble for both insert/update
                                        if (strbVals.Length > 0)
                                            strbVals.Append(",");

                                        // Applicable only for Update. like Col23 = 
                                        if (bUpdate)
                                        {
                                            strbVals.Append(strColNm);
                                            strbVals.Append("=");
                                        }

                                        //Append value - applicable for both insert/update
                                        strbVals.Append(strFldValTmp);
                                    } // end of else 
                                } // end of Fields loop

                                if (bUpdate)
                                {
                                    if (bValidANFldData)
                                        strSQL = string.Format("UPDATE {0} SET {1} where {2}", strTableName, strbVals.ToString(), strWhereAnpk.ToString());
                                    else
                                        strSQL = string.Format("UPDATE {0} SET {1} where {2}", strTableName, strbVals.ToString(), strbSQLWhere.ToString());
                                }
                                else
                                {
                                    strSQL = string.Format("INSERT INTO {0}({1}) VALUES({2})", strTableName, strFldLst4Insert, strbVals.ToString()); //prepare the insert sql statement and execute the same
#if SQLSERVER
                                    strSQL += string.Format(";SELECT IDENT_CURRENT ('{0}') AS Current_Identity;", strTableName);
#endif
                                }

                                int rowsAffected = -1;
                                try
                                {
                                    //command.CommandText = strSQL;
                                    if (bUpdate)
                                    {
                                        rowsAffected = (int)lobjDB.ExecuteNonQuery(strSQL);
                                        if (rowsAffected > 1)
                                            MessageBox.Show("Multiple records updated. please check. \n" + strSQL);
                                    }
                                    else
                                    {
#if SQLSERVER
                                        rowsAffected = Convert.ToInt32(lobjDB.ExecuteScalar(strSQL));
                                        if (rowsAffected > 0)
                                        {
                                            if (fldPkInfo != null)
                                                fldPkInfo.SetValue(dr, rowsAffected);
                                        }
#endif
                                    }
                                }
                                catch (Exception ex2)
                                {
                                    MessageBox.Show(ex2.Message);
                                    //  Debug2.HandleException(0, "", ref ex2);
                                    rowsAffected = -1;
                                }

                                if (rowsAffected > 0)
                                    break;

                                bUpdate = false; // try appending the record.
                            } // end of for - idx<2
                        } // end of for - rows
                        bRetVal = true;
                    } // end of using for SqlCommand
                } // end of using block for con
            } // end of tru
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                bRetVal = false;
                // Debug2.HandleException(0, strTableName, ref ex);
            }
            finally
            {
                //frmMain.dbLock.ExitWriteLock();
            }
            return bRetVal;
        }

        static public bool Load4DB<T>(ObjectType loadType, ref List<T> lstData, ref Dictionary<string, T> dicData, string strKeyFldName, string strSQL, bool bUpdateDicData = false)
        {
            if (loadType == ObjectType.List)
            {
                if (lstData == null)
                    lstData = new List<T>();
            }

            if (loadType == ObjectType.Dictionary)
            {
                if (dicData == null)
                    dicData = new Dictionary<string, T>();
            }
            string strFldNm4Debug = string.Empty;
            object ob2 = null;
            int iRecIdx = 0;
            //    Type fldType = null;
            try
            {
                //frmMain.dbLock.EnterWriteLock();
                // using (SqlConnection con2 = openConnection2())
                {
                    // using (SqlCommand command = new SqlCommand(strSQL, con2))
                    {
                        //  command.CommandType = CommandType.Text;
                        DBHelper objDBHelper = new DBHelper();
                        using (IDataReader reader = objDBHelper.ExecuteDataReader(strSQL, objDBHelper.GetConnObject()))
                        {
                            if (reader != null) //&& reader.HasRows)
                            {
                                int iReaderFldCnt = -1;
                                int iClsFldIdx = -1;
                                //short[] aMapClsFldIdx = null; // for better performance use look up table key- reader arr idx, value - struct field idx
                                char cClsFldType = ' ';
                                char cRdrFldType = ' ';
                                FLD_INFO[] aMapInfo = null;
                                FieldInfo[] aClsFlds = null;
                                if (loadType == ObjectType.Dictionary)
                                    strKeyFldName = strKeyFldName.ToUpper();
                                object objFldVal = null;
                                int iKeyFldIdxInReader = -1;
                                //string strFldNm2 = string.Empty;
                                while (reader.Read())
                                {
                                    iRecIdx++;

                                    T objRow = (T)Utils2.InstantiateType2<T>(); // create object for storing data.

                                    if (aMapInfo == null) // Field Mapping code.
                                        iReaderFldCnt = MapDataRow2Struct<T>(objRow, reader, out aMapInfo, out iKeyFldIdxInReader, strKeyFldName);
                                    //iReaderFldCnt = MapDataRow2Struct(ref objRow, reader, out aMapClsFldIdx, out iKeyFldIdxInReader, strKeyFldName);

                                    // Set the Field Value

                                    aClsFlds = objRow.GetType().GetFields();
                                    for (int iReaderFldIdx = 0; iReaderFldIdx < iReaderFldCnt; iReaderFldIdx++) // navigate thr reader field list for each row
                                    {
                                        iClsFldIdx = aMapInfo[iReaderFldIdx].iFldIdx;
                                        //strFldNm2 = aClsFlds[iClsFldIdx].Name;
                                        if (iClsFldIdx != -1) // ReaderFieldName found in ClassFieldNames so set the ReaderFieldValue to ClassFieldValue
                                        {
                                            cClsFldType = aMapInfo[iReaderFldIdx].cClsFIdType;
                                            strFldNm4Debug = aClsFlds[iClsFldIdx].Name; // only for debugging
                                            //object ob2 = Utils.GetValue_Nullable(reader.GetValue(iReaderFldIdx)); // read the value from reader
                                            ob2 = reader.GetValue(iReaderFldIdx); // read the value from reader
                                            if (ob2 == DBNull.Value || ob2 == null)
                                            {
                                                if (cClsFldType == 'd' || cClsFldType == 'i' || cClsFldType == 'b')
                                                    aClsFlds[iClsFldIdx].SetValue(objRow, null); // 00000 need to handle for diff datatype
                                                // else if (cClsFldType == 'S')
                                                //     aClsFlds[iClsFldIdx].SetValue(objRow, "");
                                                else
                                                    aClsFlds[iClsFldIdx].SetValue(objRow, aMapInfo[iReaderFldIdx].objDefVal); //Set Default value
                                            }
                                            else
                                            {
                                                cRdrFldType = aMapInfo[iReaderFldIdx].cReaderFldType;
                                                if (iKeyFldIdxInReader == iReaderFldIdx) // Key Index i.e ScNm 
                                                    objFldVal = ob2;

                                                if (cClsFldType == cRdrFldType) // Same datatype 
                                                    aClsFlds[iClsFldIdx].SetValue(objRow, ob2); // Set the Class Field Value
                                                else
                                                {
                                                    switch (cClsFldType)
                                                    {
                                                        case 'd': // nullable type
                                                            aClsFlds[iClsFldIdx].SetValue(objRow, Convert.ToDouble(ob2));
                                                            break;
                                                        case 'i':  // nullable type
                                                            aClsFlds[iClsFldIdx].SetValue(objRow, frmMain.Convert2Int_Nullable(ob2, aMapInfo[iReaderFldIdx].objDefVal));
                                                            break;
                                                        case 'B':
                                                            if (frmMain.TryConvert2Bool(ref ob2))// if not able convert then dont set the value so that default value will be used.
                                                                aClsFlds[iClsFldIdx].SetValue(objRow, ob2);
                                                            break;
                                                        case 'D':
                                                            aClsFlds[iClsFldIdx].SetValue(objRow, frmMain.Convert2Double_Nullable(ob2, (double)aMapInfo[iReaderFldIdx].objDefVal));
                                                            break;
                                                        case 'I':
                                                            aClsFlds[iClsFldIdx].SetValue(objRow, frmMain.Convert2IntO(ob2, aMapInfo[iReaderFldIdx].objDefVal));
                                                            break;
                                                        case 'b':  // nullable type
                                                            aClsFlds[iClsFldIdx].SetValue(objRow, Convert.ToBoolean(ob2));
                                                            break;
                                                        //case 'E':
                                                        //    {
                                                        //        object objFldValTmp = Utils2.GetEnumItems781023(0, ob2, aClsFlds[iClsFldIdx].FieldType);
                                                        //        if (objFldValTmp != null) //So that Default value will be used.
                                                        //            aClsFlds[iClsFldIdx].SetValue(objRow, objFldValTmp);
                                                        //    }
                                                        //    break;
                                                        default:
                                                            break;
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        { // "ReaderFieldNames" Not Found in "ClassFieldName".
                                            if (iKeyFldIdxInReader == iReaderFldIdx)
                                                objFldVal = reader.GetValue(iReaderFldIdx); //Read the KeyNam, it may not be part of Dic.Value structs
                                        }
                                    }

                                    if (loadType == ObjectType.Dictionary)
                                    {
                                        if (bUpdateDicData == false)
                                            dicData.Add((string)objFldVal, objRow);
                                        else
                                            dicData[(string)objFldVal] = objRow;
                                    }
                                    else
                                        lstData.Add(objRow);
                                } // end of while reader
                            } // end of reader != null
                        } // end of using
                    } // end of Command
                } // end of Connection
            } // end of try
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                // Debug2.HandleException(255, "Get Data4DB", ref ex);
            }
            finally
            {
                //frmMain.dbLock.ExitWriteLock();
            }
            return true;
        }

        static public int MapDataRow2Struct<T>(T objDef, IDataReader reader, out FLD_INFO[] arrClsFldInfo, out int iKeyFldIdxInReader, string strKeyFldNm)
        {
            int iReaderFldCnt = reader.FieldCount;
            //   short[] aMapClsFldIdx = null;
            //   aMapClsFldIdx = new short[iReaderFldCnt];
            iKeyFldIdxInReader = -1;

            FieldInfo[] clsFldInfo = objDef.GetType().GetFields();// typeof(T).GetFields();
            int iClsFndCnt = clsFldInfo.Length;
            string[] arrClsFldNm = new string[iClsFndCnt];
            arrClsFldInfo = new FLD_INFO[iReaderFldCnt];
            short iClsFldIdx = 0;
            foreach (FieldInfo col in clsFldInfo)
            {
                arrClsFldNm[iClsFldIdx] = col.Name.ToUpper();
                iClsFldIdx++;
            }

            for (int iReaderFldIdx = 0; iReaderFldIdx < iReaderFldCnt; iReaderFldIdx++) // navigate thr reader field list for each row
            {
                //   aMapClsFldIdx[iReaderFldIdx] = -1;

                //Set Values
                arrClsFldInfo[iReaderFldIdx].iFldIdx = -1;
                arrClsFldInfo[iReaderFldIdx].cClsFIdType = ' ';
                arrClsFldInfo[iReaderFldIdx].cReaderFldType = ' ';

                //iClsFldIdx = 0;
                string strReaderFldNm = reader.GetName(iReaderFldIdx).ToUpper();

                if (iKeyFldIdxInReader == -1 && strReaderFldNm == strKeyFldNm)
                    iKeyFldIdxInReader = iReaderFldIdx;

                //foreach (FieldInfo col in objRow.GetType().GetFields())
                for (iClsFldIdx = 0; iClsFldIdx < iClsFndCnt; iClsFldIdx++)
                {
                    //if (col.Name.ToUpper() == strReaderFldNm) // optimize here by using array
                    if (arrClsFldNm[iClsFldIdx] != null && arrClsFldNm[iClsFldIdx] == strReaderFldNm) // optimize here by using array
                    {
                        arrClsFldNm[iClsFldIdx] = null;
                        //aMapClsFldIdx[iReaderFldIdx] = iClsFldIdx;
                        arrClsFldInfo[iReaderFldIdx].iFldIdx = iClsFldIdx;
                        arrClsFldInfo[iReaderFldIdx].cClsFIdType = GetFldDataType(clsFldInfo[iClsFldIdx].FieldType);
                        arrClsFldInfo[iReaderFldIdx].cReaderFldType = GetFldDataType(reader.GetName(iReaderFldIdx).GetType());
                        arrClsFldInfo[iReaderFldIdx].objDefVal = clsFldInfo[iClsFldIdx].GetValue(objDef);
                        break;
                    }
                    // iClsFldIdx++;
                } // end of struct fields
            } // end of for reader fields
            return iReaderFldCnt;
        }

        static public char GetFldDataType(Type ty)
        {
            if (ty == typeof(string))
                return 'S';
            if (ty == typeof(double?))
                return 'd';
            if (ty == typeof(int?))
                return 'i';
            if (ty == typeof(bool?))
                return 'b';
            if (ty == typeof(double))
                return 'D';
            if (ty == typeof(int))
                return 'I';
            if (ty == typeof(bool))
                return 'B';

            if (ty.IsEnum)
                return 'E';
            //return 'E'; for enum

            return ' ';
        }
    }

    public enum ObjectType
    {
        List = 1,
        Dictionary,
        DataTable //Display Recos, News, SectorNews mode
    }

    public struct FLD_INFO
    {
        public short iFldIdx;
        public char cClsFIdType;
        public char cReaderFldType;
        public object objDefVal;
    }

    public class Utils2
    {
        public static object InstantiateType2<T>()// where T : new()
        {
            try
            {
                if (typeof(T) == typeof(SdtmCLDtls))
                    return new SdtmCLDtls();

                return Activator.CreateInstance<T>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Generic object creation failure\nAdditional Info \n\n" + ex.Message);
            }
            MessageBox.Show("InstantiateType2");
            return null;
        }
    }

    public class frmMain
    {
        public static int Convert2Int(string Value2, int DefVal)
        {
            if (Value2.Length < 1)
                return DefVal;

            try
            {
                return Convert.ToInt32(Value2.Trim());
            }
            catch (Exception)
            {
                //Debug2.HandleException(0, "", ref ex2);
                return DefVal;
            }
        }

        public static int? Convert2Int_Nullable(object Value2, int DefVal)
        {
            if (Value2 == DBNull.Value)
                return null;

            try
            {
                int? iVal = Convert.ToInt32(Value2);
                return iVal;
            }
            catch (Exception)
            {
                //Debug2.HandleException(0, "", ref ex2);
                return DefVal;
            }
        }

        public static int Convert2Int23(object Value2, int DefVal)
        {
            if (Value2 == DBNull.Value)
                return DefVal;

            if (Value2 == null)
                return DefVal;

            try
            {
                return Convert.ToInt32(Value2);
            }
            catch (Exception)
            {
                return DefVal;
            }
        }

        public static int? Convert2Int_Nullable(object Value2, object DefVal)
        {
            if (Value2 == null)
                return null;

            if (Value2 == DBNull.Value)
                return null;

            try
            {
                int? iVal = Convert.ToInt32(Value2);
                return iVal;
            }
            catch (Exception)
            {
                //Debug2.HandleException(0, "", ref ex2);
                return Convert.ToInt32(DefVal);
            }
        }

        public static int Convert2IntO(object Value2, object oDefVal)
        {
            int DefVal = 0;
            if (oDefVal != null)
            {
                if (oDefVal.GetType() == typeof(int))
                    DefVal = Convert.ToInt32(oDefVal);
                if (oDefVal.GetType() == typeof(int?))
                {

                }
            }

            if (Value2 == null)
            {
                return DefVal;
            }

            if (Value2 == DBNull.Value)
                return DefVal;

            try
            {
                int iVal2 = Convert.ToInt32(Value2);
                return iVal2;
            }
            catch (Exception)
            {
                //Debug2.HandleException(0, "", ref ex2);
                return DefVal;
            }
        }

        public static double Convert2DoubleO(object Value2, double DefVal)
        {
            if (Value2 == null)
                return DefVal;

            if (Value2 == DBNull.Value)
                return DefVal;

            try
            {
                return Convert.ToDouble(Value2);
            }
            catch (Exception)
            {
                //Debug2.HandleException(0, "", ref ex2);
                return DefVal;
            }
        }

        public static bool Convert2Bool23(object Value2, bool DefVal)
        {
            if (Value2 == DBNull.Value)
                return DefVal;

            if (Value2 == null)
                return DefVal;

            try
            {
                return Convert.ToBoolean(Value2);
            }
            catch (Exception)
            {
                return DefVal;
            }
        }

        public static bool Convert2Bool(object Value2, bool DefVal)
        {
            try
            {
                string strV = Value2.ToString().Trim();
                if (strV.Length < 1)
                    return DefVal;
                return Convert.ToBoolean(strV);
            }
            catch (Exception)
            {
                //Debug2.HandleException(0, "", ref ex2);
                return DefVal;
            }
        }

        //reviewed_23 On Sucess returns true, on failure false
        public static bool TryConvert2Bool(ref object Value2)
        {
            try
            {
                if (Value2 == null)
                    return false;

                if (Value2 == DBNull.Value)
                    return false;

                string strV = Value2.ToString().Trim();
                if (strV.Length < 1)
                    return false;

                bool bVal;
                return bool.TryParse(strV, out bVal);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static double Convert2Double(string Value2, double DefVal)
        {
            if (Value2.Length < 1)
                return DefVal;
            try
            {
                return Convert.ToDouble(Value2.Trim());
            }
            catch (Exception)
            {
                //Debug2.HandleException(0, "", ref ex2);
                return DefVal;
            }
        }

        public static double? Convert2Double_Nullable(object Value2, double DefVal)
        {
            if (Value2 == DBNull.Value)
                return null;
            try
            {
                return Convert.ToDouble(Value2);
            }
            catch (Exception)
            {
                //Debug2.HandleException(0, "", ref ex2);
                return DefVal;
            }
        }
    }
}