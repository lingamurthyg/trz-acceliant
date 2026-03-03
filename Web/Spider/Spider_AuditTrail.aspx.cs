using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;

namespace Acceliant.Spider
{
	/// <summary>
	/// Summary description for main_frame.
	/// </summary>
    public partial class Spider_AuditTrail : System.Web.UI.Page
	{
		protected DataLayer DataLayerObject;
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

		protected void Page_Load(object sender, System.EventArgs e)
		{
            strLoginID = Session["LoginID"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLanguage = Session["Language"].ToString();
            Localization();
			loadDetails();
		}

        private void Localization()
        {
            string lstrResourceDesc = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                this.Page.Title = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_AUDITTRAIL", ref lstrResourceDesc);
                lblHeading.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_AUDITTRAIL", ref lstrResourceDesc);
                //UserMsg.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_NOENTRIESFOUNDINAUDITTRIAL", ref lstrResourceDesc); 

                dbgAuditList.Columns[0].HeaderText = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_USER", ref lstrResourceDesc);
                dbgAuditList.Columns[1].HeaderText = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ACTION", ref lstrResourceDesc);
                dbgAuditList.Columns[2].HeaderText = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SQLNAME", ref lstrResourceDesc);
                dbgAuditList.Columns[3].HeaderText = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DATEANDTIME", ref lstrResourceDesc);
                dbgAuditList.Columns[4].HeaderText = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DESCRIPTION", ref lstrResourceDesc);
                dbgAuditList.EmptyDataText = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_NOENTRIESFOUNDINAUDITTRIAL", ref lstrResourceDesc);

                ViewState["RES_LBL_EXPORTTOEXCEL"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DESCRIPTION", ref lstrResourceDesc);
                ViewState["RES_LBL_EXPORTTOPDF"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DESCRIPTION", ref lstrResourceDesc); 
                ViewState["RES_LBL_SAVE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DESCRIPTION", ref lstrResourceDesc); 
                ViewState["RES_LBL_SAVEOVERWRITE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DESCRIPTION", ref lstrResourceDesc);
                ViewState["RES_LBL_EXECUTE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DESCRIPTION", ref lstrResourceDesc);
                ViewState["RES_LBL_ERROROCCUREDWHILENAVIGATING"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ERROROCCUREDWHILENAVIGATING", ref lstrResourceDesc); 
                
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogMessage(strTrialName, ExLocalization.ToString());
            }
            finally
            {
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
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{    

		}
		#endregion
		private void loadDetails()
		{
			try{
				DataLayerObject = new DataLayer(strTrialName);

				DataSet DS = new DataSet();
                string strSQL = string.Empty;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = "Select LOGINID, DECODE(OPRFLAG,'EX','" + Convert.ToString(ViewState["RES_LBL_EXPORTTOEXCEL"]) + "','EP', '" + Convert.ToString(ViewState["RES_LBL_EXPORTTOPDF"]) + "','SA','" + Convert.ToString(ViewState["RES_LBL_SAVE"]) + "','OW','" + Convert.ToString(ViewState["RES_LBL_SAVEOVERWRITE"]) + "','EQ','" + Convert.ToString(ViewState["RES_LBL_EXECUTE"]) + "') ACTION, nvl(SQLNAME,'-') SQLNAME, to_char(TIMESTAMP,'dd-MON-YYYY HH:MI:SS') TIMESTAMP, DESCRIPTION FROM SPIDERAUDITTRAIL WHERE LOGINID='" +strLoginID + "' order by TIMESTAMP desc";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = "SELECT LOGINID,	CASE OPRFLAG " +
                        " WHEN 'EX' THEN '" + Convert.ToString(ViewState["RES_LBL_EXPORTTOEXCEL"]) + "' " +
                        " WHEN 'EP' THEN '" + Convert.ToString(ViewState["RES_LBL_EXPORTTOPDF"]) + "' " +
                        " WHEN 'SA' THEN '" + Convert.ToString(ViewState["RES_LBL_SAVE"]) + "' " +
                        " WHEN 'OW' THEN '" + Convert.ToString(ViewState["RES_LBL_SAVEOVERWRITE"]) + "' " +
                        " WHEN 'EQ' THEN '" + Convert.ToString(ViewState["RES_LBL_EXECUTE"]) + "' " +
                        " END ACTION," +
                        " ISNULL(SQLNAME, '-') SQLNAME," +
                        " CONVERT(VARCHAR(23), TIMESTAMP) TIMESTAMP," +
                        " DESCRIPTION" +
                        " FROM  SPIDERAUDITTRAIL " +
                        " WHERE	 LOGINID  = '" + Convert.ToString(Session["LoginID"]) + "'" +
                        " ORDER BY TIMESTAMP DESC ";
                }
                DS = DataLayerObject.Select(strSQL);
				DataSet newDS = new DataSet();
				newDS.Merge(DS.Tables[1]);
                dbgAuditList.DataSource = newDS;
                dbgAuditList.DataBind();
                if (DS.Tables[1].Rows.Count == 0)
				{
                    //UserMsg.Visible=true;
                    //dbgAuditList.ShowHeader = false;
					lnkFirst.Visible = false;
					lnkPrevious.Visible= false;
					lnkNext.Visible= false;
					lnkLast.Visible = false;
					return;
				}
				lnkFirst.Visible = true;
				lnkPrevious.Visible= true;
				lnkNext.Visible= true;
				lnkLast.Visible = true;
				fnChangeVisibility();
			}
            catch (Exception ExloadDetails)
			{
                AccLogHandler.LogException(strTrialName, ExloadDetails);
			}
		}

		public void Navigate(object sender , System.Web.UI.WebControls.CommandEventArgs e )
		{
			try
			{
				switch (e.CommandName)
				{
					case "First"  : 
					{
                        dbgAuditList.PageIndex = 0;
						break;
					}
					case "Previous" : 
					{
                        dbgAuditList.PageIndex = Math.Max(0, dbgAuditList.PageIndex - 1);
						break;
					}

					case "Next" : 
					{
                        dbgAuditList.PageIndex = Math.Min(dbgAuditList.PageCount - 1, dbgAuditList.PageIndex + 1);
						break;
					}

					case "Last" :
					{
                        dbgAuditList.PageIndex = dbgAuditList.PageCount - 1;
						break;
					}
				}
                dbgAuditList.DataBind();
				fnChangeVisibility();
			}
			catch (Exception ExNavigate)
			{
                AccLogHandler.LogException(strTrialName, ExNavigate);
			}
		}
		private void fnChangeVisibility()
		{
            if (dbgAuditList.Rows.Count > 0)
			{

                if (dbgAuditList.PageIndex == 0)
				{
                    if (dbgAuditList.PageCount == 1)
					{
						lnkFirst.Enabled = false;
						lnkPrevious.Enabled = false;
						lnkNext.Enabled = false;
						lnkLast.Enabled = false;
					}
					else
					{
						lnkFirst.Enabled = false;
						lnkPrevious.Enabled = false;
						lnkNext.Enabled = true;
						lnkLast.Enabled = true;
					}
				}
				else 
				{

                    if (dbgAuditList.PageIndex == (dbgAuditList.PageCount - 1))
					{
						lnkFirst.Enabled = true;
						lnkPrevious.Enabled = true;
						lnkNext.Enabled = false;
						lnkLast.Enabled = false;
					}
					else
					{
						lnkFirst.Enabled = true;
						lnkPrevious.Enabled = true;
						lnkNext.Enabled = true;
						lnkLast.Enabled = true;
					}
				}
			}
			else
			{
				lnkFirst.Enabled = false;
				lnkPrevious.Enabled = false;
				lnkNext.Enabled = false;
				lnkLast.Enabled = false;
			}
		}
	}
}


