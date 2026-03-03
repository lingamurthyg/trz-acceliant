//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : SmileyControl.ascx.cs
//   CLASS NAME(S)	    : SmileyControl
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
/// this class is used to create the Smiley Control. 
/// </summary>
namespace Acceliant.EPRO.UserControls
{
    public partial class SmileyControl : System.Web.UI.UserControl
    {
        private Int16 _rating;

        #region Properties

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

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            // Add Javascript attributes to the table cells


            imgPain0.Attributes.Add("onmouseover", "HighlightPainImage('" + imgPain0.ClientID + "', '0')");
            imgPain0.Attributes.Add("onmouseout", "NoHighlightPainImage('" + imgPain0.ClientID + "', '" + txtRating.ClientID + "')");
            imgPain0.Attributes.Add("onclick", "SetPainImageValue('" + imgPain0.ClientID + "','" + txtRating.ClientID + "', '0')");

            imgPain1.Attributes.Add("onmouseover", "HighlightPainImage('" + imgPain1.ClientID + "', '1')");
            imgPain1.Attributes.Add("onmouseout", "NoHighlightPainImage('" + imgPain1.ClientID + "', '" + txtRating.ClientID + "')");
            imgPain1.Attributes.Add("onclick", "SetPainImageValue('" + imgPain1.ClientID + "','" + txtRating.ClientID + "', '1')");

            imgPain2.Attributes.Add("onmouseover", "HighlightPainImage('" + imgPain2.ClientID + "', '2')");
            imgPain2.Attributes.Add("onmouseout", "NoHighlightPainImage('" + imgPain2.ClientID + "', '" + txtRating.ClientID + "')");
            imgPain2.Attributes.Add("onclick", "SetPainImageValue('" + imgPain2.ClientID + "','" + txtRating.ClientID + "', '2')");

            imgPain3.Attributes.Add("onmouseover", "HighlightPainImage('" + imgPain3.ClientID + "', '3')");
            imgPain3.Attributes.Add("onmouseout", "NoHighlightPainImage('" + imgPain3.ClientID + "', '" + txtRating.ClientID + "')");
            imgPain3.Attributes.Add("onclick", "SetPainImageValue('" + imgPain3.ClientID + "','" + txtRating.ClientID + "', '3')");

            // Attach CSS class
            UpdateCSSForSelectedImage();
        }

        /// <summary>
        /// this method is used to update the images while selected
        /// </summary>
        private void UpdateCSSForSelectedImage()
        {
            // Get the rating value
            Int16 selectedRating = 0;
            Boolean success = Int16.TryParse(txtRating.Value, out selectedRating);
            String defaultImageCSSClass = "transparent-mapping-image";
            String imageCSSClass = "image-mapping-table";

            imgPain0.CssClass = defaultImageCSSClass;
            imgPain1.CssClass = defaultImageCSSClass;
            imgPain2.CssClass = defaultImageCSSClass;
            imgPain3.CssClass = defaultImageCSSClass;

            if (success)
            {
                switch (selectedRating)
                {
                    case 0:
                        imgPain0.CssClass = imageCSSClass;
                        break;
                    case 1:
                        imgPain1.CssClass = imageCSSClass;
                        break;
                    case 2:
                        imgPain2.CssClass = imageCSSClass;
                        break;
                    case 3:
                        imgPain3.CssClass = imageCSSClass;
                        break;
                    default:
                        break;
                }
            }
        }
    }
}