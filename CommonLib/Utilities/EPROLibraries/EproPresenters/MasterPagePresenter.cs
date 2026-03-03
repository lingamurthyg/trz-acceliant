using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Acceliant.Epro.Gateways;
using Acceliant.Epro.Contracts;

namespace Acceliant.Epro.Presenters
{
    public class MasterPagePresenter
    {
        IMasterPageView _masterpageView;

        public MasterPagePresenter(IMasterPageView masterpageView)
        {
            _masterpageView = masterpageView; 
        }
        public List<Domain.Epro.Entities.MenuItem> GetMenuItems(string TrialName, string LanguageId, string UserType)
        {
            LookupDataResponse response = EproServiceGateway.GetMenuItems(TrialName, LanguageId, UserType);
                return response.MenuItems;                
        }

    }
}
