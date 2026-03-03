//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : VisualAnalogScale.ascx.cs
//   CLASS NAME(S)	    : VisualAnalogScale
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
    public partial class VisualAnalogScale : System.Web.UI.UserControl
    {
        private int minValue = 0, maxValue = 10, cursorWidth = 32;
        private string callbackFnName = "";
        private int tbl_width;


        private void Page_Load(object sender, System.EventArgs e)
        {
            //if width is not specified then use default value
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

            if (Page.IsPostBack)
            {
                if (txtSliderPos.Value != string.Empty)
                    imgSlider.Style.Add("LEFT", (Int32.Parse(txtSliderPos.Value)).ToString() + "px");

            }
            else
            {
                //    throw new Exception("CurrentValue cannot be greater than MaxValue and less than MinValue");
                ResetSlider();
            }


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

        /// <summary>
        /// Sets the width of slider .Basically it directly subtitutes value of 
        /// WIDTH attribute of style , with supplied string value
        /// </summary>
        /// <value>string</value>
        /// <remarks>No remarks at this point of time</remarks>
        public string SliderWidth
        {

            set
            {
                try
                {
                    tblMain.Style.Add("WIDTH", value);
                    tbl_width = UnitStrToInt(value);
                }
                catch (Exception e)
                { throw new Exception("Invalid value specified for SliderWidth. " + e.ToString()); }
            }
        }

        /// <summary>
        /// Sets the width of slider .Basically it directly subtitutes value of 
        /// HEIGHT attribute of style , with supplied string value
        /// </summary>
        /// <value>string</value>
        /// <remarks>No remarks at this point of time</remarks>
        public string SliderHeight
        {
            set { tdSliderImg.Style.Add("HEIGHT", value); }
        }

        /// <summary>
        /// Sets the URL of image that will be used as Slider.
        /// This property MUST ALWAYS BE SET to some valid URL 
        /// </summary>
        /// <value>string</value>
        /// <remarks>No remarks at this point of time</remarks>
        public string SliderImageURL
        {
            set { imgSlider.ImageUrl = value; }

        }

        /// <summary>
        /// Sets the URL of image that will be used as background for the
        /// Slider's scale.
        /// </summary>
        /// <value>string</value>
        /// <remarks>No remarks at this point of time</remarks>
        public string ScaleBgImageURL
        {
            set { tdSliderImg.Attributes.Add("background", value); }
        }

        /// <summary>
        /// Sets the  background color of the Slider's scale.
        /// </summary>
        /// <value>string</value>
        /// <remarks>No remarks at this point of time</remarks>
        public string ScaleBgColor
        {
            set { tdSliderImg.Attributes.Add("bgcolor", value); }
        }

        /// <summary>
        /// Sets the  styleheet class of the text used to display 
        /// the minium value(extreme left) and maximum value (extreme right) 
        /// </summary>
        /// <value>string</value>
        /// <remarks>No remarks at this point of time</remarks>
        public string ValueLabelClass
        {
            set
            {

                tdMin.Attributes.Add("class", value);
                tdMax.Attributes.Add("class", value);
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
        /// Sets the border color for the entire Slider control.Supports both,
        /// hexadecimal and named string .
        /// </summary>
        /// <value>string</value>
        /// <remarks>No remarks at this point of time</remarks>
        public string SliderBorderColor
        {
            set { tblMain.Attributes.Add("borderColor", value); }
        }

        /// <summary>
        /// Sets the border size for the entire Slider control.
        /// </summary>
        /// <value>string</value>
        /// <remarks>No remarks at this point of time</remarks>
        public string SliderBorderSize
        {
            set { tblMain.Attributes.Add("border", value); }
        }

        //		/// <summary>
        //		/// Sets the color of text used to display minimum and maximum value.
        //		/// </summary>
        //		/// <value>string</value>
        //		/// <remarks>No remarks at this point of time</remarks>
        //		public string SliderTextColor
        //		{
        //			set{trSliderText.Attributes.Add("bgcolor",value);}
        //		}

        /// <summary>
        /// The value of this property is a string , representing name of a client side
        /// javascript function, that will be called on change of slider control's value.
        /// Also a parameter , denoting current Slider position is passed to it when called.
        /// Please refer to examples for mpre details.
        /// </summary>
        /// <value>string</value>
        /// <remarks>No remarks at this point of time</remarks>
        public string OnChangeClientCallBack
        {
            set { callbackFnName = value; }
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
                ResetSlider();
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
            StringBuilder scriptText = new StringBuilder();

            //Create unique function names for client side script.
            string divMouseOver_fnName = "divMouseOver" + this.ClientID;
            string toggleMouseFlag_fnName = "toggleMouseFlag" + this.ClientID;
            string varOldMousepos = "oldmousepos" + this.ClientID;

            //Build the client side script
            scriptText.Append("<script>");
            scriptText.Append("var mouseDown" + this.ClientID + " =false;");
            scriptText.Append("var " + varOldMousepos + "=0;");
            scriptText.Append("function " + divMouseOver_fnName + "()");
            scriptText.Append("{var cursorWidth=" + cursorWidth.ToString() + ";");
            scriptText.Append("var cursorOffest = cursorWidth/2;");
            scriptText.Append("var maxValue=" + maxValue.ToString() + ";");
            scriptText.Append("var minValue=" + minValue.ToString() + ";");
            scriptText.Append("var mainTdWidth = parseInt(document.getElementById('" + tblMain.ClientID + "').style.width);");
            scriptText.Append("var baseLeft= parseInt(document.getElementById('" + tblMain.ClientID + "').style.posLeft);");
            scriptText.Append("var baseRight =parseInt(document.getElementById('" + tblMain.ClientID + "').style.posLeft)+mainTdWidth;");
            scriptText.Append("if(mouseDown" + this.ClientID + "==true && ( (baseLeft+cursorOffest) <= event.x)&& (event.x <= (baseRight)) )");
            scriptText.Append("{var diff = Math.abs(event.x-" + varOldMousepos + ");");
            scriptText.Append("if(event.x>=" + varOldMousepos + ") ");
            scriptText.Append("document.getElementById('" + imgSlider.ClientID + "').style.posLeft=event.x-cursorOffest ;");
            scriptText.Append("else ");
            scriptText.Append("if(event.x<" + varOldMousepos + ") ");
            scriptText.Append("document.getElementById('" + imgSlider.ClientID + "').style.posLeft=document.getElementById('" + imgSlider.ClientID + "').style.posLeft-diff;");
            scriptText.Append("if(parseInt(document.getElementById('" + imgSlider.ClientID + "').style.posLeft)<baseLeft)");
            scriptText.Append("{document.getElementById('" + imgSlider.ClientID + "').style.posLeft=baseLeft;");
            scriptText.Append("" + varOldMousepos + "=baseLeft;}");
            scriptText.Append("else ");
            scriptText.Append("" + varOldMousepos + "=event.x;");
            scriptText.Append("if(document.getElementById('" + TextBox1.ClientID + "')!=null)");
            scriptText.Append("{document.getElementById('" + TextBox1.ClientID + "').value = Math.ceil((parseInt(document.getElementById('" + imgSlider.ClientID + "').style.posLeft)*(maxValue-minValue))/(mainTdWidth-cursorOffest-1))+minValue;}");
            scriptText.Append("document.getElementById('" + txtSliderPos.ClientID + "').value=document.getElementById('" + imgSlider.ClientID + "').style.posLeft;");
            if (callbackFnName == "")
                scriptText.Append("}}");
            else
            {
                scriptText.Append("}eval(\"" + callbackFnName + "(document.getElementById('" + TextBox1.ClientID + "').value)\");}");
            }

            scriptText.Append("function " + toggleMouseFlag_fnName + "()");
            scriptText.Append("{mouseDown" + this.ClientID + "=!mouseDown" + this.ClientID + ";}");
            scriptText.Append("</script>");

            //Associate event handlers to HTML elements
            tdSliderImg.Attributes["onmousemove"] = divMouseOver_fnName + "()";
            tblMain.Attributes["onmousemove"] = divMouseOver_fnName + "()";
            tblMain.Attributes["onclick"] = toggleMouseFlag_fnName + "()";

            //Write script, minium value and maximum value
            Literal1.Text = scriptText.ToString();
            tdMin.InnerText = "Min";
            tdMax.InnerText = "Max";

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

        private void ResetSlider()
        {
            int initialPos = ((tbl_width - 16) * (Convert.ToInt32(Session["currentValue"]) - MinValue)) / Math.Abs(MaxValue - MinValue);
            imgSlider.Style.Add("LEFT", initialPos.ToString() + "px");
            txtSliderPos.Value = initialPos.ToString();
            TextBox1.Text = Session["currentValue"].ToString();
        }
    }
}