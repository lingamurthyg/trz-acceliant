using System;
using System.Collections.Generic;
using System.Text;

namespace EProCommonLib
{
    [Serializable]
    public class ListOfCodeList
    {
        #region private members
        private string codeListName;
        private List<CodeList> codeListCollection = new List<CodeList>();
        
        #endregion

        #region public members

        public string CodeListName
        {
            get { return codeListName; }
            set { codeListName = value; }
        }

        public List<CodeList> CodeListCollection
        {
            get { return codeListCollection; }
            set { codeListCollection = value; }
        }

        #endregion
    }
}
