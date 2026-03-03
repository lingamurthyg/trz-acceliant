using System;
using System.Collections.Generic;
using System.Text;

namespace EProCommonLib
{
    [Serializable]
    public class CodeList
    {
        #region private members
        private string codeListName;
        private Int32 codeValue;
        private string codeName;
        private Int32 displayOrder;
        private int libraryId;
        #endregion

        #region public members
        public string CodeListName
        {
            get { return codeListName; }
            set { codeListName = value; }
        }

        public Int32 CodeValue
        {
            get { return codeValue; }
            set { codeValue = value; }
        }

        public string CodeName
        {
            get { return codeName; }
            set { codeName = value; }
        }

        public Int32 DisplayOrder
        {
            get { return displayOrder; }
            set { displayOrder = value; }
        }

        public int LibraryId
        {
            get { return libraryId; }
            set { libraryId = value; }
        }
        #endregion
    }
}
