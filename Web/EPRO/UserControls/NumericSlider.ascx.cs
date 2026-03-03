//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : NumericScale.ascx.cs
//   CLASS NAME(S)	    : NumericScale
//   ORIGINATOR		    : GOWRISHANKAR S
//   DATE OF ORIGIN	    : 31-Jan-2012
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using System.Drawing;

/// <summary>
/// this class is used to create the Visual analog scale control
/// </summary>
namespace Acceliant.EPRO.UserControls
{
    public partial class NumericSlider : System.Web.UI.UserControl
    {

        public string strMaxValue = string.Empty;
        public string strMinValue = string.Empty;
        public string strCurrentValue = "0";
        private int minValue = 0, maxValue = 10;
        public string strMin = "Min";
        public string strMax = "Max";
        public string strSkin = string.Empty;
        public string strCodeListName = string.Empty;
        public string strCodeDiffPercentage = string.Empty;
        public string strTable = string.Empty;
        private void Page_Load(object sender, System.EventArgs e)
        {
            //if width is not specified then use default value
            string[] strarrCodeListNames = strCodeListName.TrimStart(',').Split(',');
            string[] strarrCodeDiffPercentage = strCodeDiffPercentage.Split(',');
            int intWidth = 0;
            strTable = string.Empty;

            for (int intLoop = MinValue; intLoop < strCodeListName.Length; intLoop++)
            {
                intWidth = (100 / MaxValue) * Convert.ToInt32(strarrCodeDiffPercentage[intLoop]);
                strTable = strTable + "<td align='center' style='font-size:7px;word-wrap: break-word;' width='" + intWidth + "%' >" + strarrCodeListNames[intLoop].ToString() + "&nbsp;&nbsp;&nbsp;&nbsp;</td>";
            }
            strTable = "<table width='100%' border='1'><tr>" + strTable + "<tr></table>";
            if (tblMain.Width == "")
                tblMain.Width = "200px";

            if (TextBox1.Text == "")
            {
                Session["currentValue"] = MinValue;
            }
            else
            {
                Session["currentValue"] = Convert.ToInt32(TextBox1.Text);
            }
            strMinValue = MinValue.ToString();
            strMaxValue = MaxValue.ToString();
            strCurrentValue = CurrentValue.ToString();
            TextBox1.Attributes.Add("min", strMinValue);
            TextBox1.Attributes.Add("max", strMaxValue);
            TextBox1.Attributes.Add("step", "1");
            TextBox1.Attributes.Add("skin", strSkin);
            TextBox1.Attributes.Add("value", strCurrentValue);
        }

        #region Web Form Designer generated code

        override protected void OnInit(EventArgs e)
        {
            //
            // CODEGEN: This call is required by the ASP.NET Web Form Designer.
            //
            InitializeComponent();
            base.OnInit(e);
        }

        /// <summary>
        ///		Required method for Designer support - do not modify
        ///		the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Load += new System.EventHandler(this.Page_Load);
            this.PreRender += new System.EventHandler(this.ASPSlider_PreRender);

        }
        #endregion

        /// <summary>
        /// Sets the minimun value.
        /// </summary>
        /// <value>integer</value>
        /// <remarks>In future ,may also support floating point values</remarks>
        public int MinValue
        {
            get { return minValue; }
            set { minValue = value; }
        }

        /// <summary>
        /// Sets the maximum value
        /// </summary>
        /// <value>integer</value>
        /// <remarks>In future ,may also support floating point values</remarks>
        public int MaxValue
        {
            get { return maxValue; }
            set { maxValue = value; }
        }

        public string SkinValue
        {
            get { return strSkin; }
            set { strSkin = value; }
        }

        public string CodeListName
        {
            set { strCodeListName = value; }
        }

        public string CodeListDiffPercentage
        {
            set { strCodeDiffPercentage = value; }
        }

        public string ValueLabelClass
        {
            set
            {

            }
        }


        /// <summary>
        /// Sets the  styleheet class of the TextBox  used to display 
        /// the currently selected value of the slider.
        /// </summary>
        /// <value>string</value>
        /// <remarks>No remarks at this point of time</remarks>
        public string MiddleTextClass
        {
            set { TextBox1.CssClass = value; }
        }


        /// <summary>
        /// Returns currently selected value
        /// </summary>
        /// <value>integer</value>
        /// <remarks>No remarks at this point of time</remarks>

        private string _currentVale;

        public string CurrentValue
        {
            get
            {
                string currentValue;
                currentValue = (TextBox1.Text.Length > 0) ? TextBox1.Text : ("0");
                return currentValue;
            }
            set
            {
                _currentVale = value;
                TextBox1.Text = value.ToString();
                Session["currentValue"] = value;
            }
        }


        /// <summary>
        /// The javascript that delivers the core functionality is rendered in this
        /// function.
        /// </summary>
        /// <value>string</value>
        /// <remarks>No remarks at this point of time</remarks>
        private void ASPSlider_PreRender(object sender, System.EventArgs e)
        {

        }

        private int UnitStrToInt(string unitstr)
        {
            string temp = "";
            for (int i = 0; i < unitstr.Length; i++)
                if (Char.IsNumber(unitstr[i]))
                    temp += unitstr[i];
                else return Int32.Parse(temp);
            return Int32.Parse(temp);
        }
    }
}