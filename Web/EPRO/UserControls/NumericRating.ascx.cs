//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : NumericRating.ascx.cs
//   CLASS NAME(S)	    : NumericRating
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 18-Oct-2010
//   Current Version #	: <1.000>
//
/////////////////////////////////////// REVISIONS ////////////////////////////////
//
// Date		     Name			         Version#    Description
// -----------	----------------------- ----------  ------------------------------
// 
//
//////////////////////////////////////////////////////////////////////////////////
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// this class is used to create the NumericRating Control. 
/// </summary>
namespace Acceliant.EPRO.UserControls
{
    public partial class NumericRating : System.Web.UI.UserControl
    {
        private Int16 _rating;

        public Int16 Rating
        {
            get
            {
                Int16 rating;
                rating = (txtRating.Value.Length > 0) ? Convert.ToInt16(txtRating.Value) : Convert.ToInt16(-1);
                return rating;
            }
            set
            {
                _rating = value;
                txtRating.Value = value.ToString();
            }
        }

        public string MinValueText
        {
            set
            {
                lblMin.Text = value;
            }
        }

        public string MaxValueText
        {
            set
            {
                lblMax.Text = value;
            }
        }

        #region Properties

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            // Add Javascript attributes to the table cells
            tc9.Attributes.Add("onmouseover", "HighlightPain('" + tbRating.ClientID + "', '9')");
            tc9.Attributes.Add("onmouseout", "RemoveHighlightPain('" + tbRating.ClientID + "', '" + txtRating.ClientID + "')");
            tc9.Attributes.Add("onclick", "SetValue('" + tbRating.ClientID + "','" + txtRating.ClientID + "', '9')");

            tc8.Attributes.Add("onmouseover", "HighlightPain('" + tbRating.ClientID + "', '8')");
            tc8.Attributes.Add("onmouseout", "RemoveHighlightPain('" + tbRating.ClientID + "', '" + txtRating.ClientID + "')");
            tc8.Attributes.Add("onclick", "SetValue('" + tbRating.ClientID + "','" + txtRating.ClientID + "', '8')");

            tc7.Attributes.Add("onmouseover", "HighlightPain('" + tbRating.ClientID + "', '7')");
            tc7.Attributes.Add("onmouseout", "RemoveHighlightPain('" + tbRating.ClientID + "', '" + txtRating.ClientID + "')");
            tc7.Attributes.Add("onclick", "SetValue('" + tbRating.ClientID + "','" + txtRating.ClientID + "', '7')");

            tc6.Attributes.Add("onmouseover", "HighlightPain('" + tbRating.ClientID + "', '6')");
            tc6.Attributes.Add("onmouseout", "RemoveHighlightPain('" + tbRating.ClientID + "', '" + txtRating.ClientID + "')");
            tc6.Attributes.Add("onclick", "SetValue('" + tbRating.ClientID + "','" + txtRating.ClientID + "', '6')");

            tc5.Attributes.Add("onmouseover", "HighlightPain('" + tbRating.ClientID + "', '5')");
            tc5.Attributes.Add("onmouseout", "RemoveHighlightPain('" + tbRating.ClientID + "', '" + txtRating.ClientID + "')");
            tc5.Attributes.Add("onclick", "SetValue('" + tbRating.ClientID + "','" + txtRating.ClientID + "', '5')");

            tc4.Attributes.Add("onmouseover", "HighlightPain('" + tbRating.ClientID + "', '4')");
            tc4.Attributes.Add("onmouseout", "RemoveHighlightPain('" + tbRating.ClientID + "', '" + txtRating.ClientID + "')");
            tc4.Attributes.Add("onclick", "SetValue('" + tbRating.ClientID + "','" + txtRating.ClientID + "', '4')");

            tc3.Attributes.Add("onmouseover", "HighlightPain('" + tbRating.ClientID + "', '3')");
            tc3.Attributes.Add("onmouseout", "RemoveHighlightPain('" + tbRating.ClientID + "', '" + txtRating.ClientID + "')");
            tc3.Attributes.Add("onclick", "SetValue('" + tbRating.ClientID + "','" + txtRating.ClientID + "', '3')");

            tc2.Attributes.Add("onmouseover", "HighlightPain('" + tbRating.ClientID + "', '2')");
            tc2.Attributes.Add("onmouseout", "RemoveHighlightPain('" + tbRating.ClientID + "', '" + txtRating.ClientID + "')");
            tc2.Attributes.Add("onclick", "SetValue('" + tbRating.ClientID + "','" + txtRating.ClientID + "', '2')");

            tc1.Attributes.Add("onmouseover", "HighlightPain('" + tbRating.ClientID + "', '1')");
            tc1.Attributes.Add("onmouseout", "RemoveHighlightPain('" + tbRating.ClientID + "', '" + txtRating.ClientID + "')");
            tc1.Attributes.Add("onclick", "SetValue('" + tbRating.ClientID + "','" + txtRating.ClientID + "', '1')");

            tc0.Attributes.Add("onmouseover", "HighlightPain('" + tbRating.ClientID + "', '0')");
            tc0.Attributes.Add("onmouseout", "RemoveHighlightPain('" + tbRating.ClientID + "', '" + txtRating.ClientID + "')");
            tc0.Attributes.Add("onclick", "SetValue('" + tbRating.ClientID + "','" + txtRating.ClientID + "', '0')");

            // Attach CSS class
            String cssClass = "numeric-rating-";
            cssClass += txtRating.Value;

            tbRating.CssClass = cssClass;
        }
    }
}