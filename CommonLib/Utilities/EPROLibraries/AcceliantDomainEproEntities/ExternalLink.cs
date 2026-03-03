using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Acceliant.Domain.Epro.Entities
{
    public class ExternalLink
    {
        #region private properties

        private int id;       

        private int languageID;

        private string languageCode;
        
        private string linkName;
       
        private string url;
       
        private bool isDeleted;
        
        private string createdBy;

        private string updatedBy;

        #endregion

        #region public properties

        public int ID
        {
            get { return id; }
            set { id = value; }
        }

        public int LanguageID
        {
            get { return languageID; }
            set { languageID = value; }
        }

        public string LanguageCode
        {
            get { return languageCode; }
            set { languageCode = value; }
        }

        public string LinkName
        {
            get { return linkName; }
            set { linkName = value; }
        }

        public string Url
        {
            get { return url; }
            set { url = value; }
        }

        public bool IsDeleted
        {
            get { return isDeleted; }
            set { isDeleted = value; }
        }

        public string CreatedBy
        {
            get { return createdBy; }
            set { createdBy = value; }
        }

        public string UpdatedBy
        {
            get { return updatedBy; }
            set { updatedBy = value; }
        }
    }

    #endregion
}
