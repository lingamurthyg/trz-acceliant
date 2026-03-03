//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : EproSite.master.cs
//   CLASS NAME(S)	    : EproSite
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 18-Sep-2010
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
using Acceliant.Epro.Presenters;
using System.Configuration;
using Acceliant.Infrastructure.CrossCutting.Core;
using System.Data;
using System.Globalization;
using System.Web.Security;
using EProCommonLib;
using Acceliant.LogHandler;
/// <summary>
/// This class is used to display the languages in dropdown to support internationalization, 
/// displaying menu items based on user and performs logout activities.
/// </summary>
namespace Acceliant.EPRO
{
    public partial class EproSite : System.Web.UI.MasterPage, IMasterPageView
    {
        private MasterPagePresenter masterpagePresenter;
        public string strLogOut = string.Empty;
        /// <summary>
        /// This method is used to get the  trial name from coockie when the session is expired.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Page_Init(object sender, System.EventArgs e)
        {
            if (Session["TrialName"] == null)
            {
                if (Request.Cookies["TrialName"] != null)
                {
                    string QualifiedApplicationPath = FullyQualifiedApplicationPath;
                    Session["TrialName"] = Request.Cookies["TrialName"].Value;
                    Session["Language"] = Request.Cookies["Language"].Value;
                    string strPath = QualifiedApplicationPath + "/Account/Login.aspx?SessionExpired=Yes&TrialName=" + Request.Cookies["TrialName"].Value;
                    if (Request.QueryString["LA"] == null)
                        Server.Transfer(strPath);                 

                }
            }
        }

        /// <summary>
        /// This method is using to set the response cache properties.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnInit(EventArgs e)
        {
            // Prevent caching
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            base.OnInit(e);
        }

        /// <summary>
        /// this method is used to fetch the available languages and dipslay in dropdown.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {

            masterpagePresenter = new MasterPagePresenter(this);
            this.Page.Title = "electronic Patient Reported Outcome";
            try
            {
                if (Session["TrialName"] != null)
                {
                    string errMsg = string.Empty;
                    EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                    Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);
                    LogoutConfirmMsg = resources["RES_VALMSG_LOGOUTCONFIRMMSG"];
                    hinhLogoutConfirmMsg.Value = LogoutConfirmMsg;
                    strLogOut = resources["RES_LBL_LOGOUT"];
                    lblTrialName.Text = Session["TrialName"].ToString();
                    Response.Cookies.Remove("TrialName");
                    HttpCookie cookieTrial = new HttpCookie("TrialName", Session["TrialName"].ToString());
                    Response.Cookies.Add(cookieTrial);
                    HttpCookie cookieLanguage = new HttpCookie("Language", Session["Language"].ToString());
                    Response.Cookies.Add(cookieLanguage);
                    if (resources.Count > 0)
                    {
                        if (Session["UserName"] != null)
                        {
                            ((LinkButton)HeadLoginView.FindControl("Help1")).Text = resources["RES_LBL_HELP"];
                            ((Label)HeadLoginView.FindControl("lblWelcome")).Text = resources["RES_LBL_WELCOME"];
                            ((LoginStatus)HeadLoginView.FindControl("HeadLoginStatus")).LogoutText = strLogOut;
                        }
                        else
                        {
                            ((Label)HeadLoginView.FindControl("lblLogin")).Text = resources["RES_LBL_LOGIN"];
                            ((Label)HeadLoginView.FindControl("lblRegister")).Text = resources["RES_LBL_REGISTER"];
                            ((LinkButton)HeadLoginView.FindControl("Help2")).Text = resources["RES_LBL_HELP"];
                        }
                    }
                }
                if (!IsPostBack)
                {
                    if (!Convert.ToBoolean(Session["FirstTimeLogin"]) && !Convert.ToBoolean(Session["PwdExp"]) && !Convert.ToBoolean(Session["PwdExpWarning"]))
                    {
                        GetMenuItems();
                    }
                }
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExPageLoad.Message);
                lblErrorMsg.Text = ExPageLoad.Message + "<br>" + ExPageLoad.StackTrace;
            }

        }

        public string LogoutConfirmMsg
        {
            get;
            set;
        }
        /// <summary>
        /// This method is used to Logs out the user and clears the session.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void LoggingOut_Click(object sender, LoginCancelEventArgs e)
        {
            string trialName = string.Empty;
            string loginName = string.Empty;
            string errorMsg = string.Empty;
            string language = string.Empty;
            bool lblnRedirect = false;
            try
            {

                if (Session["TrialName"] != null)
                {
                    trialName = Session["TrialName"].ToString();
                }
                if (Session["UserName"] != null)
                {
                    loginName = Session["UserName"].ToString();
                }
                if (Session["Language"] != null)
                {
                    language = Session["Language"].ToString();
                }
                Session.RemoveAll();
                Session.Clear();
                FormsAuthentication.SignOut();
                Session["TrialName"] = trialName;
                Session["Language"] = language;
                //EProCommon eProCommon = new EProCommon();
                //Response.Redirect("~/Account/Login.aspx?TrialName=" + trialName);
                lblnRedirect = true;
            }
            catch (Exception ExLoggingOut)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExLoggingOut.Message);
                lblErrorMsg.Text = ExLoggingOut.Message;
            }
            if (lblnRedirect)
            {
                Response.Redirect("~/Account/Login.aspx?TrialName=" + trialName);
            }
        }

        /// <summary>
        /// Get all Menu Items from Database and Create the dynamic menu and Its Items.
        /// </summary>
        public void GetMenuItems()
        {
            try
            {
                NavigationMenu.DynamicVerticalOffset = 10;
                NavigationMenu.Items.Clear();
                string userType = string.Empty;

                if (Session["UserType"] != null)
                {
                    userType = Session["UserType"].ToString();
                }
                //Get all menu Items from DataBase.
                List<Acceliant.Domain.Epro.Entities.MenuItem> lstmenuitems = masterpagePresenter.GetMenuItems(Session["TrialName"].ToString(), CultureInfo.CurrentUICulture.Name, userType);

                //Create new list that contains only main menu items only.
                List<Acceliant.Domain.Epro.Entities.MenuItem> lstParientMenu = lstmenuitems.FindAll(delegate(Acceliant.Domain.Epro.Entities.MenuItem sm1)
                {
                    return sm1.ParentItemId.Equals('\0');
                });

                //Sort new main menu list order by Ordinal data field so that the main menu items will be displayed acording to given in database order.
                lstParientMenu.Sort(delegate(Acceliant.Domain.Epro.Entities.MenuItem m1, Acceliant.Domain.Epro.Entities.MenuItem m2)
                {
                    return m1.Ordinal.CompareTo(m2.Ordinal);
                });

                string errMsg = string.Empty;
                EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);

                //Loop through Main menu and create main menu items.
                foreach (Acceliant.Domain.Epro.Entities.MenuItem mnuItem in lstParientMenu)
                {
                    if (!(Request.IsAuthenticated == false && mnuItem.IsPublic == false))
                    {
                        MenuItem mainMenu = null;
                        if (mnuItem.ItemUrl != "#")
                        {
                            mainMenu = new MenuItem(resources[mnuItem.Text], mnuItem.ItemId.ToString(), "", mnuItem.ItemUrl);
                        }
                        else
                        {
                            mainMenu = new MenuItem(resources[mnuItem.Text], mnuItem.ItemId.ToString(), "", Request.RawUrl + "#");
                        }

                        //Add main menu items to Menu asp.net control.
                        bool IsMenuAdded = false;
                        if (mnuItem.IsPublic)
                        {
                            NavigationMenu.Items.Add(mainMenu);
                            IsMenuAdded = true;
                        }
                        else if (Session["UserName"] != null)
                        {
                            if (Request.IsAuthenticated)
                            {
                                NavigationMenu.Items.Add(mainMenu);
                                IsMenuAdded = true;
                            }
                        }

                        if (IsMenuAdded)
                        {

                            //Create new list that contains only sub menu items only.
                            List<Acceliant.Domain.Epro.Entities.MenuItem> lstSubmenuItems = lstmenuitems.FindAll(delegate(Acceliant.Domain.Epro.Entities.MenuItem sm1)
                            {
                                return sm1.ParentItemId.Equals(mnuItem.ItemId);
                            });

                            //Sort new sub menu list order by Ordinal data field so that the sub menu items will be displayed acording to given in database order.
                            lstSubmenuItems.Sort(delegate(Acceliant.Domain.Epro.Entities.MenuItem sm1, Acceliant.Domain.Epro.Entities.MenuItem sm2)
                            {
                                return sm1.Ordinal.CompareTo(sm2.Ordinal);
                            });

                            //Loop through Main menu and add sub menu items to respective main menu item.
                            foreach (Acceliant.Domain.Epro.Entities.MenuItem submnuItem in lstSubmenuItems)
                            {
                                // Add only condition statisfied items to menu. //temp
                                if (submnuItem.IsPublic == true)
                                {

                                    if (submnuItem.Text == "RES_MENU_SUBJREGISTRATION")
                                    {
                                        if (Session["UserName"] == null)
                                        {
                                            mainMenu.ChildItems.Add(new MenuItem(resources[submnuItem.Text], submnuItem.ItemId.ToString(), "", submnuItem.ItemUrl));
                                        }
                                    }
                                    else
                                    {
                                        mainMenu.ChildItems.Add(new MenuItem(resources[submnuItem.Text], submnuItem.ItemId.ToString(), "", submnuItem.ItemUrl));
                                    }

                                }
                                else if (Session["UserName"] != null)
                                {
                                    if (Request.IsAuthenticated)
                                    {
                                        mainMenu.ChildItems.Add(new MenuItem(resources[submnuItem.Text], submnuItem.ItemId.ToString(), "", submnuItem.ItemUrl));
                                    }
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception ExGetMenuItems)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExGetMenuItems.Message);
                lblErrorMsg.Text = ExGetMenuItems.Message;
            }
        }

        /// <summary>
        /// Based on the selected language, page content will be changed to selected language.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void drpdnlLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Session["LanguageCode"] = drpdnlLanguage.SelectedValue;
                string strPath = this.Request.Url.AbsolutePath.ToString();
                Server.Transfer(strPath);
            }
            catch (Exception ExdrpdnlLanguage)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExdrpdnlLanguage.Message);
                lblErrorMsg.Text = ExdrpdnlLanguage.Message;
            }
        }

        /// <summary>
        /// This method is used open the Help page of respective page.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Help_Click(object sender, EventArgs e)
        {

            HttpContext context = HttpContext.Current;
            string strCRFImportUrl = context.Request.Url.Host;

            string helpLink = "http://" + strCRFImportUrl + "/epro/Help/ePRO Online Help/ePRO_Online_Help_System.htm";
            Page.ClientScript.RegisterStartupScript(typeof(Page), "OpenLink", "<script language=JavaScript> window.open('" + helpLink + "'); </script>");
        }

        public string FullyQualifiedApplicationPath
        {
            get
            {
                //Return variable declaration
                string appPath = null;

                //Getting the current context of HTTP request
                HttpContext context = HttpContext.Current;

                //Checking the current context content
                if (context != null)
                {
                    //Formatting the fully qualified website url/name
                    appPath = string.Format("{0}://{1}{2}{3}", context.Request.Url.Scheme, context.Request.Url.Host, context.Request.Url.Port == 80 ? string.Empty : ":" + context.Request.Url.Port, context.Request.ApplicationPath);
                }
                return appPath;
            }
        }
    }
}
