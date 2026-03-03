using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Acceliant.Domain.Epro.Entities
{
    [Serializable]
    public class MenuItem
    {

        #region private members
        
        private int itemId;
        string itemName;
        string text;
        string itemUrl;
        bool isPublic;
        int parentItemId;
        int ordinal;
        bool isOnMobile;
        
        #endregion

        #region public members

        public int ItemId
        {
            get { return itemId; }
            set { itemId = value; }
        }

        public string ItemName
        {
            get { return itemName; }
            set { itemName = value; }
        }

        public string Text
        {
            get { return text; }
            set { text = value; }
        }

        public string ItemUrl
        {
            get { return itemUrl; }
            set { itemUrl = value; }
        }

        public int Ordinal
        {
            get { return ordinal; }
            set { ordinal = value; }
        }
        
        public bool IsPublic
        {
            get { return isPublic; }
            set { isPublic = value; }
        }
        
        public int ParentItemId
        {
            get { return parentItemId; }
            set { parentItemId = value; }
        }

        public bool IsOnMobile
        {
            get { return isOnMobile; }
            set { isOnMobile = value; }
        }
        #endregion

    }
}
