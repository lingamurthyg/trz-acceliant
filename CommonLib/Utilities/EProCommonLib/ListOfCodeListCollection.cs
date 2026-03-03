using System;
using System.Collections.Generic;
using System.Text;

namespace EProCommonLib
{
    [Serializable]
    public class ListOfCodeListCollection
    {
        private List<ListOfCodeList> codeLists;

        public List<ListOfCodeList> CodeLists
        {
            get { return codeLists; }
            set { codeLists = value; }
        }
    }
}
