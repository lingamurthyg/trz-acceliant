using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Acceliant.Users
{
    public class TextBoxEx : System.Web.UI.WebControls.TextBox
    {
        TextBoxEx()
        {
            this.Attributes.Add("onblur", string.Format("ValidationSummaryOnSubmit('{0}')", this.ValidationGroup));
        }
    }
}