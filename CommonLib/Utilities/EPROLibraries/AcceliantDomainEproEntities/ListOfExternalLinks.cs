using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Acceliant.Domain.Epro.Entities
{
    [Serializable]
    public class ListOfExternalLinks
    {
        private List<ExternalLink> externalLinks = new List<ExternalLink>();

        public List<ExternalLink> ExternalLinks
        {
            get { return externalLinks; }
            set { externalLinks = value; }
        }

    }
}
