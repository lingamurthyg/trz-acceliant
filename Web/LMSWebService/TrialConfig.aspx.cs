using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.IO;
using Acceliant.CoreLibrary;

namespace Acceliant.LMSWebService
{
    public partial class TrialConfig : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Common objCommon = null;
            gyaansolLMS.GyaanEduTRIANZServices objLMS = null;
            string lstrReturn = string.Empty;
            try
            {
                objLMS = new gyaansolLMS.GyaanEduTRIANZServices();
                objCommon = new Common();
                XmlDocument xmlConfigFile = new XmlDocument();
                objCommon.GetDataFromConfig(txtTrialname.Text.Trim(), ref xmlConfigFile);
                string strConfigFilePath = xmlConfigFile.SelectSingleNode("configuration/lms/webservice").InnerText;
                //string strConfigFilePath = "http://172.16.50.61/GyaanService/gyaanservices/gyaanservice.asmx";
                if(strConfigFilePath!=string.Empty)
                {
                    objLMS.Url = strConfigFilePath;
                    string strResult = objLMS.SaveUpdateTrial(txtTrialcode.Text.Trim(), txtTrialname.Text.Trim(),
                                               txtUsername.Text.Trim(), txtPassword.Text.Trim());
                    Response.Write("<script> alert('Trial configured successfully.');</script>");
                }
                else
                {
                    Response.Write("<script> alert('Trial configuration failed.');</script>");
                }
                txtTrialcode.Text = "";
                txtTrialname.Text = "";
                txtUsername.Text = "";
                txtPassword.Text = "";
            }
            catch (Exception objEx)
            {
                Response.Write("<script> alert('" + objEx.Message + "');</script>");
            }
        }
    }
}