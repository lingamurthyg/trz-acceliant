using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Acceliant.Domain.Epro.Entities;

namespace Acceliant.Epro.Contracts
{
    public class LookupDataResponse : BaseWcfResponse
    {
        //private ListOfCodeListCollection codeListItems;

        //public ListOfCodeListCollection CodeListItems
        //{
        //    get { return codeListItems; }

        //    set { codeListItems = value; }
        //}

        private List<MenuItem> _menuItems;

        public List<MenuItem> MenuItems
        {
            get { return _menuItems; }

            set { _menuItems = value; }
        }
    }
}
