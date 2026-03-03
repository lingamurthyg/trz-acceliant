using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.IO;
using System.Messaging;
using Microsoft.Win32;
using System.Diagnostics;
using System.Security.AccessControl;
using System.Management;
using System.Security.Principal;
using Microsoft.Web.Administration;
using System.ServiceProcess;
using System.Security;
using System.Net;
using System.Text.RegularExpressions;
using System.Data.OleDb;

using System.Data.SqlClient;

namespace Acceliant.AppSettings
{
    public partial class AppSettings : Form
    {
        private string strInstallDir = string.Empty;
        private string strSQLInstalledPath = string.Empty;
        private string strInstanceName = string.Empty;
        private string strFrameworkPath = @"C:\Windows\Microsoft.NET\Framework\v4.0.30319\";
        private string strFramework20Path = @"C:\Windows\Microsoft.NET\Framework\v2.0.50727\";
        private string strInstallationServerType = string.Empty;
        private string strDataFilesPath = string.Empty;
        public AppSettings()
        {
            InitializeComponent();
        }

        private void cbDBList_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtDataSourcename.Text = "";
            txtPassword.Text = "";
            if (cbDBList.SelectedIndex == 0)
            {
                //txtUserID.Text = "CTAdmin";
                txtUserID.Text = "";
                txtUserID.Enabled = true;
                lblsample1.Visible = true;
                lblsample2.Visible = true;
                lblOrcPath.Visible = true;
                txtOrcPath.Visible = true;
                BtnBrowseOrcPath.Visible = true;
                lblOrEgPath.Visible = true;
            }
            else if (cbDBList.SelectedIndex == 1)
            {
                txtUserID.Text = "sa";
                lblsample1.Visible = false;
                lblsample2.Visible = false;
                lblOrcPath.Visible = false;
                txtOrcPath.Visible = false;
                BtnBrowseOrcPath.Visible = false;
                lblOrEgPath.Visible = false;
            }
            //LoadDBStrings();
        }

        private void CreateApplication(string strAppName, string strPhysicalPath)
        {
            try
            {
                using (ServerManager mgr = new ServerManager())
                {

                    mgr.Sites["Default Web Site"].Applications.Add("/" + strAppName + "", @"" + strPhysicalPath + "");

                    mgr.CommitChanges();
                }
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
            }
        }

        private void AddApplicationInIIS(string strInstallPath)
        {
            CreateApplication("Acceliant", strInstallPath + "Publish");
            CreateApplication("EPRO", strInstallPath + "EPRO");
            CreateApplication("webhelp", strInstallPath + "webhelp");
            CreateApplication("CodingEngine", strInstallPath + "Publish\\CodingEngine");
        }

        private void GetInstallationServerType()
        {
            ServiceController[] scarrServices = ServiceController.GetServices();
            bool lblnDBServer = false;
            foreach (ServiceController scService in scarrServices)
            {

                //if (scService.DisplayName.ToUpper().IndexOf("ORACLESERVICE") > -1 || scService.DisplayName.ToUpper().IndexOf("MSSQL$") > -1)
                if (scService.DisplayName.ToUpper().IndexOf("ORACLESERVICE") > -1 || scService.DisplayName.ToUpper().IndexOf("MSSQL$") > -1 || scService.ServiceName.ToUpper().IndexOf("ORACLESERVICE") > -1 || scService.ServiceName.ToUpper().IndexOf("MSSQL$") > -1)
                {
                    strInstallationServerType = "DB";
                    lblnDBServer = true;
                }
                else if (!lblnDBServer)
                    strInstallationServerType = "APP";

            }
        }

        private void AppConfig_Load(object sender, EventArgs e)
        {
            try
            {

                ClearLogFile();

                //LogMessage("============================== Configuration Load Started ===========================================",false);
                strInstallDir = GetInstallDir();
                //LogMessage("Success - Getting Install Directory",true);
                GetInstallationServerType();
                //LogMessage("Success - Getting Installation server type",true);

                txtAppPath.Text = strInstallDir + "CT-Runtime\\Publish";

                AddApplicationInIIS(strInstallDir + "CT-Runtime\\");

                //txtAppPath.Text = GetDataFilePath();
                // LogMessage("Success - Getting DataFilePath");

                LoadAppStrings();
                LogMessage("Success - Loading Application config values", true);

                LoadDBStrings();
                LogMessage("Success - Loading Web config values", true);
                LogMessage("============================== Configuration Load Ended ===========================================", false);
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
            }
        }

        private string GetInstallDir()
        {
            try
            {

                string strTempInstallDir = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                strTempInstallDir = Directory.GetParent(strTempInstallDir).Parent.FullName + "\\";
                //string strTempInstallDir = string.Empty;
                //RegistryKey regKey = Registry.LocalMachine;
                //regKey = regKey.OpenSubKey("SOFTWARE\\Acceliant");
                //string strDataFilesPath = string.Empty;
                //if (regKey != null)
                //    strTempInstallDir = regKey.GetValue("INSTALLDIR").ToString();
                //regKey.Close();
                return strTempInstallDir;
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
                throw ex;
            }
        }

        private void LoadAppStrings()
        {
            try
            {
                XmlDocument xdoc = new XmlDocument();
                xdoc.Load(txtAppPath.Text + "\\Acceliant.config");

                //Notify settings part
                XmlNode xnode = xdoc.SelectSingleNode("configuration/notifysettings");
                foreach (XmlNode xTempNode in xnode.ChildNodes)
                {
                    switch (xTempNode.Name.ToUpper())
                    {
                        case "TRIALNAMES":
                            txtNotifyTrials.Text = xTempNode.InnerText.Trim();
                            break;
                        case "ATTEMPTS":
                            txtNotifyNoOfAtt.Text = xTempNode.InnerText.Trim();
                            break;
                        case "WEEKDAY":
                            cbNotifyDay.SelectedText = xTempNode.InnerText.Trim();
                            break;
                        case "NOTIFYTIME":
                            txtNotifyTime.Text = xTempNode.InnerText.Trim();
                            break;
                    }
                }

                //SMTP Part
                xnode = xdoc.SelectSingleNode("configuration/smtpsettings");
                foreach (XmlNode xTempNode in xnode.ChildNodes)
                {
                    switch (xTempNode.Name.ToUpper())
                    {
                        case "SERVER":
                            txtSMTPServer.Text = xTempNode.InnerText.Trim();
                            break;
                        case "USERNAME":
                            txtSMTPUser.Text = xTempNode.InnerText.Trim();
                            break;
                        case "PASSWORD":
                            txtSMTPPWD.Text = xTempNode.InnerText.Trim();
                            break;
                        case "FROMADDRESS":
                            txtSMTPFromAddress.Text = xTempNode.InnerText.Trim();
                            break;
                    }
                }

                //FAX part
                xnode = xdoc.SelectSingleNode("configuration/rightfaxserversettings");
                foreach (XmlNode xTempNode in xnode.ChildNodes)
                {
                    switch (xTempNode.Name.ToUpper())
                    {
                        case "FAXSERVER":
                            txtFaxServer.Text = xTempNode.InnerText.Trim();
                            break;
                        case "AUTHORIZATIONUSERID":
                            txtFaxAuthUser.Text = xTempNode.InnerText.Trim();
                            break;
                        case "AUTHORIZATIONPASSWORD":
                            txtFaxAuthPWD.Text = xTempNode.InnerText.Trim();
                            break;
                        case "FROMNAME":
                            txtFaxFromName.Text = xTempNode.InnerText.Trim();
                            break;
                        case "FROMFAXNUMBER":
                            txtFaxFromFaxNo.Text = xTempNode.InnerText.Trim();
                            break;
                        case "HASCOVERSHEET":
                            if (Convert.ToBoolean(xTempNode.InnerText))
                                rbCover1.Checked = true;
                            else
                                rbCover2.Checked = true;
                            break;
                    }
                }

                xdoc = null;
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ex.Message;
            }
        }

        private void LoadDBStrings()
        {
            try
            {
                XmlDocument xdoc = new XmlDocument();
                xdoc.Load(txtAppPath.Text + "\\Web.config");
                XmlNode xnode = xdoc.SelectSingleNode("configuration/appSettings/add");
                string strDefaultConn = xnode.Attributes["value"].Value;
                cbDBList.SelectedItem = strDefaultConn;

                xnode = xdoc.SelectSingleNode("configuration/connectionStrings");
                foreach (XmlNode xtempnode in xnode.ChildNodes)
                {
                    if (xtempnode.Attributes["name"].Value == strDefaultConn)
                    {
                        string strConnString = xtempnode.Attributes["connectionString"].Value;
                        string[] strArrConnString = strConnString.Split(';');
                        foreach (string strTemp in strArrConnString)
                        {
                            if (strTemp.ToUpper().IndexOf("DATA SOURCE") > -1)
                            {
                                string[] strSplt = strTemp.Split('=');
                                txtDataSourcename.Text = strSplt[1];
                            }
                            if (strTemp.ToUpper().IndexOf("PASSWORD") > -1)
                            {
                                string[] strSplt = strTemp.Split('=');
                                txtPassword.Text = strSplt[1];
                            }
                        }
                    }
                }
                xdoc = null;
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ex.Message;
            }
        }


        private void InstallingWithoutCTAdmin()
        {
            try
            {
                lblConfig.Text = "Configuring...";
                string strPassword = string.Empty;
                Password pwdform = new Password();
                pwdform.ShowDialog(this);
                if (pwdform.strPassword != "")
                {
                    strPassword = pwdform.strPassword;
                }
                else
                {
                    return;
                }
                LogMessage("============================== Configuration Save Started ===========================================", false);
                pbProgress.Visible = true;
                lblConfig.Visible = true;
                lblConfig.Text = "Updating Regional Settings in Registry...";
                UpdateRegionalSettingsInRegistry();
                LogMessage("Success - Updating Regional Settings in Registry", true);

                lblConfig.Text = "Creating Queues...";
                CreateQueue();
                LogMessage("Success - Creating Queues", true);

                lblConfig.Text = "Creating Services...";
                if (chkInstallService.Checked)
                    CreateServices(strPassword);

                lblConfig.Text = "Updating Application Configuration Values...";
                SaveApp();
                LogMessage("Success - Saving Application config values", true);

                lblConfig.Text = "Updating Web Configuration Values...";
                SaveDB();
                LogMessage("Success - Saving Web config values", true);
                if (cbDBList.SelectedIndex == 0)
                {
                    //SetOracleFolderAccess();
                    //LogMessage("Success -Setting Oracle folder access", true);
                }
                if (txtDataFilesPath.Text.Trim() != string.Empty)
                {
                    LogMessage("Copying DataFiles", true);
                    CopyDataFiles();
                    lblConfig.Text = "Sharing DataFiles directory...";
                    ShareDataFilesFolder();
                    LogMessage("Success -Sharing DataFiles directory", true);
                    //LogMessage("Setting DataFilePath",true);
                    //SetDataFilePath();
                }
                lblConfig.Text = "Acceliant configured successfully...";
                tmrProgress.Enabled = true;

            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ex.Message;
            }
        }


        private void btnSaveDB_Click(object sender, EventArgs e)
        {
            try
            {                
                lblConfig.Text = "Configuring...";
                string strPassword = string.Empty;
                Password pwdform = new Password();
                pwdform.ShowDialog(this);
                if (pwdform.strPassword != "")
                {
                    strPassword = pwdform.strPassword;
                }
                else
                {
                    return;
                }
                InstanceName();
                if (strInstanceName != "")
                {
                    string strCTAdmin = CTAdminDBExist();
                    if (strCTAdmin == "False")
                    {
                        CreateCTAdmin();
                    }
                    else
                    {
                        DialogResult dialogResult = MessageBox.Show("CTAdmin DB Already created,Do u want to  Proceed with Installation", "Confirmation", MessageBoxButtons.YesNo);
                        if (dialogResult == DialogResult.Yes)
                        {
                            ChkCTAdmin.Checked = false;
                        }
                    }

                    LogMessage("============================== Configuration Save Started ===========================================", false);
                    pbProgress.Visible = true;
                    lblConfig.Visible = true;
                    lblConfig.Text = "Updating Regional Settings in Registry...";
                    UpdateRegionalSettingsInRegistry();
                    LogMessage("Success - Updating Regional Settings in Registry", true);

                    lblConfig.Text = "Creating Queues...";
                    CreateQueue();
                    LogMessage("Success - Creating Queues", true);

                    lblConfig.Text = "Creating Services...";
                    if (chkInstallService.Checked)
                        CreateServices(strPassword);

                    lblConfig.Text = "Updating Application Configuration Values...";
                    SaveApp();
                    LogMessage("Success - Saving Application config values", true);

                    lblConfig.Text = "Updating Web Configuration Values...";
                    SaveDB();
                    LogMessage("Success - Saving Web config values", true);
                    if (cbDBList.SelectedIndex == 0)
                    {
                        //SetOracleFolderAccess();
                        //LogMessage("Success -Setting Oracle folder access", true);
                    }
                    if (txtDataFilesPath.Text.Trim() != string.Empty)
                    {
                        LogMessage("Copying DataFiles", true);
                        CopyDataFiles();
                        lblConfig.Text = "Sharing DataFiles directory...";
                        ShareDataFilesFolder();
                        LogMessage("Success -Sharing DataFiles directory", true);
                        //LogMessage("Setting DataFilePath",true);
                        //SetDataFilePath();
                    }
                    lblConfig.Text = "Acceliant configured successfully...";
                    tmrProgress.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ex.Message;
            }
        }

        private void ShareDataFilesFolder()
        {
            try
            {
                //string strDirPath = GetDataFilePath();
                string strDirPath = txtDataFilesPath.Text.Trim();
                strDirPath = strDirPath + "\\" + "AcceliantData";
                if (strDirPath != string.Empty)
                {
                    DirectoryInfo dInfo = new DirectoryInfo(strDirPath);
                    DirectorySecurity dSecurity = dInfo.GetAccessControl();
                    FileSystemAccessRule fsRule = new FileSystemAccessRule("users", FileSystemRights.FullControl, InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit, PropagationFlags.NoPropagateInherit, AccessControlType.Allow);
                    dSecurity.AddAccessRule(fsRule);
                    dInfo.SetAccessControl(dSecurity);

                    ManagementClass managementClass = new ManagementClass("Win32_Share");

                    // Create ManagementBaseObjects for in and out parameters

                    ManagementBaseObject inParams = managementClass.GetMethodParameters("Create");

                    ManagementBaseObject outParams;

                    // Set the input parameters

                    inParams["Description"] = "AcceliantData";

                    inParams["Name"] = "AcceliantData";

                    inParams["Path"] = strDirPath;

                    inParams["Type"] = 0x0; // Disk Drive

                    outParams = managementClass.InvokeMethod("Create", inParams, null);

                    if ((uint)(outParams.Properties["ReturnValue"].Value) != 0)
                    {
                        //MessageBox.Show("Folder might be already in share or unable to share the directory");
                        LogMessage("Folder might be already in share or unable to share the directory", true);
                    }

                }
            }
            catch (Exception ExShareDataFilesFolder)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ExShareDataFilesFolder.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ExShareDataFilesFolder.Message;
            }

        }
        private void CopyDataFiles()
        {
            try
            {
                if (txtAppPath.Text.Trim() == "")
                    return;
                if (!Directory.Exists(txtAppPath.Text.Trim()))
                    return;
                DirectoryInfo source = new DirectoryInfo(strInstallDir + "CT-Runtime\\" + "AcceliantData");
                //DirectoryInfo destination = new DirectoryInfo(txtAppPath.Text.Trim() + "AcceliantData");
                strDataFilesPath = txtDataFilesPath.Text.Trim();
                strDataFilesPath = strDataFilesPath + "\\" + "AcceliantData";
                strDataFilesPath = strDataFilesPath.Replace("\\\\", "\\");
                DirectoryInfo destination = new DirectoryInfo(strDataFilesPath);
                CopyDirectory(source, destination);
                if (txtDataFilesPath.Text.Trim() != string.Empty)
                {
                    strDataFilesPath = strDataFilesPath + "\\DataFiles";
                    CreateApplication("DataFiles", strDataFilesPath);
                }
            }
            catch (Exception ExCopyDataFiles)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ExCopyDataFiles.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ExCopyDataFiles.Message;
            }

        }

        private void CopyDirectory(DirectoryInfo source, DirectoryInfo destination)
        {
            try
            {
                // Copy all files.
                FileInfo[] files = source.GetFiles();
                foreach (FileInfo file in files)
                {
                    file.CopyTo(Path.Combine(destination.FullName,
                        file.Name), true);
                }

                // Process subdirectories.
                DirectoryInfo[] dirs = source.GetDirectories();
                foreach (DirectoryInfo dir in dirs)
                {
                    // Get destination directory.
                    string destinationDir = Path.Combine(destination.FullName, dir.Name);

                    if (!Directory.Exists(destinationDir))
                        Directory.CreateDirectory(destinationDir);
                    // Call CopyDirectory() recursively.
                    CopyDirectory(dir, new DirectoryInfo(destinationDir));
                }
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ex.Message;
            }
        }
        private void SetOracleFolderAccess()
        {
            try
            {
                RegistryKey regKey = Registry.LocalMachine;
                regKey = regKey.OpenSubKey("SOFTWARE\\ORACLE");
                string strOracleHomeDir = string.Empty;
                foreach (string str in regKey.GetSubKeyNames())
                {
                    object obj = regKey.OpenSubKey(str).GetValue("ORACLE_HOME");
                    if (obj != null)
                    {
                        strOracleHomeDir = obj.ToString();
                        string[] strTemp = strOracleHomeDir.Split('\\');
                        strOracleHomeDir = strTemp[0] + "\\" + strTemp[1];
                        break;
                    }
                }
                string dirName1 = strOracleHomeDir;
                string userName = "NETWORK SERVICE";
                DirectoryInfo dInfo1 = new DirectoryInfo(dirName1);
                DirectorySecurity dSecurity1 = dInfo1.GetAccessControl();
                dSecurity1.AddAccessRule(new FileSystemAccessRule(userName, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
                dInfo1.SetAccessControl(dSecurity1);
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ex.Message;
            }
        }

        private void SetDataFilePath()
        {
            try
            {
                RegistryKey regKey = Registry.LocalMachine;
                regKey = regKey.OpenSubKey("SOFTWARE\\Acceliant", true);
                if (regKey != null)
                    regKey.SetValue("DataFilesDir", txtAppPath.Text.Trim());
                regKey.Close();
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ex.Message;
            }
        }

        private string GetDataFilePath()
        {
            string strDataFilesPath = string.Empty;
            try
            {
                RegistryKey regKey = Registry.LocalMachine;
                regKey = regKey.OpenSubKey("SOFTWARE\\Acceliant");
                if (regKey != null)
                    strDataFilesPath = regKey.GetValue("DataFilesDir").ToString();
                regKey.Close();
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ex.Message;
            }
            return strDataFilesPath;
        }

        private void UpdateRegionalSettingsInRegistry()
        {
            try
            {
                RegistryKey regkey = Registry.CurrentUser;
                regkey = regkey.OpenSubKey("Control Panel\\International", true);
                if (regkey != null)
                    regkey.SetValue("sShortDate", "MM/dd/yyyy");
                regkey.Close();
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ex.Message;
            }
        }

        private void SaveApp()
        {
            try
            {
                XmlDocument xdoc = new XmlDocument();
                xdoc.Load(txtAppPath.Text + "\\Acceliant.config");

                //Notify settings part
                XmlNode xnode = xdoc.SelectSingleNode("configuration/notifysettings");
                foreach (XmlNode xTempNode in xnode.ChildNodes)
                {
                    switch (xTempNode.Name.ToUpper())
                    {
                        case "TRIALNAMES":
                            xTempNode.InnerText = txtNotifyTrials.Text.Trim();
                            break;
                        case "ATTEMPTS":
                            xTempNode.InnerText = txtNotifyNoOfAtt.Text.Trim();
                            break;
                        case "WEEKDAY":
                            xTempNode.InnerText = cbNotifyDay.Text.Trim();
                            break;
                        case "NOTIFYTIME":
                            xTempNode.InnerText = txtNotifyTime.Text.Trim();
                            break;
                    }
                }

                //SMTP Part
                xnode = xdoc.SelectSingleNode("configuration/smtpsettings");
                foreach (XmlNode xTempNode in xnode.ChildNodes)
                {
                    switch (xTempNode.Name.ToUpper())
                    {
                        case "SERVER":
                            xTempNode.InnerText = txtSMTPServer.Text.Trim();
                            break;
                        case "USERNAME":
                            xTempNode.InnerText = txtSMTPUser.Text.Trim();
                            break;
                        case "PASSWORD":
                            xTempNode.InnerText = txtSMTPPWD.Text.Trim();
                            break;
                        case "FROMADDRESS":
                            xTempNode.InnerText = txtSMTPFromAddress.Text.Trim();
                            break;
                    }
                }

                //FAX part
                xnode = xdoc.SelectSingleNode("configuration/rightfaxserversettings");
                foreach (XmlNode xTempNode in xnode.ChildNodes)
                {
                    switch (xTempNode.Name.ToUpper())
                    {
                        case "FAXSERVER":
                            xTempNode.InnerText = txtFaxServer.Text.Trim();
                            break;
                        case "AUTHORIZATIONUSERID":
                            xTempNode.InnerText = txtFaxAuthUser.Text.Trim();
                            break;
                        case "AUTHORIZATIONPASSWORD":
                            xTempNode.InnerText = txtFaxAuthPWD.Text.Trim();
                            break;
                        case "FROMNAME":
                            xTempNode.InnerText = txtFaxFromName.Text.Trim();
                            break;
                        case "FROMFAXNUMBER":
                            xTempNode.InnerText = txtFaxFromFaxNo.Text.Trim();
                            break;
                        case "HASCOVERSHEET":
                            if (rbCover1.Checked)
                                xTempNode.InnerText = "true";
                            else
                                xTempNode.InnerText = "false";
                            break;
                    }
                }
                xdoc.Save(txtAppPath.Text + "\\Acceliant.config");
                xdoc = null;
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ex.Message;
            }
        }

        private void CreateCTAdmin()
        {
            LogMessage("============================== Creating  CTAdmin DB===========================================", false);
            pbProgress.Visible = true;
            string strFileName = string.Empty;
            StreamReader srFileRead;
            //strInstallDir = "C:\\Program Files (x86)\\Trianz\\Acceliant\\";

            try
            {
                if (cbDBList.SelectedItem.ToString() == "SQLSERVER")
                {
                    strFileName = Convert.ToString(strInstallDir) + "CT-Runtime\\AcceliantData\\Datafiles\\DefaultTrialScript\\SQLServer";
                    DirectoryInfo dirinfo = new DirectoryInfo(strFileName);
                    FileInfo[] fname = dirinfo.GetFiles();
                    strFileName = strInstallDir + "CT-Runtime\\AcceliantData\\Datafiles\\DefaultTrialScript\\SQLServer" + "\\" + "BuildCTAdmin.bat";
                    srFileRead = new StreamReader(strFileName);
                    string strFileContent = srFileRead.ReadToEnd();
                    srFileRead.Close();
                    strFileContent = strFileContent.Replace("<SQLSERVER>", txtDataSourcename.Text.ToString());
                    strFileContent = strFileContent.Replace("<PWD>", txtPassword.Text.ToString());
                    strFileContent = strFileContent.Replace("<TRIALNAME>", "CTADMIN");
                    StreamWriter swFile = new StreamWriter(strInstallDir + "CT-Runtime\\AcceliantData\\Datafiles\\DefaultTrialScript\\SQLServer" + "\\" + "BuildCTAdmin.bat", false);
                    swFile.Write(strFileContent);
                    swFile.Close();

                    foreach (FileInfo f in fname)
                    {
                        if (f.Extension.ToUpper().Equals(".SQL"))
                        {
                            StreamReader srRead = new StreamReader(f.FullName);
                            string strFileContentsql = srRead.ReadToEnd();
                            srRead.Close();

                            strFileContentsql = strFileContentsql.Replace("<INSTANCENAME>", strInstanceName);
                            strFileContentsql = strFileContentsql.Replace("<CTADMINQUEUEPATH>", txtQueueServer.Text.ToString());
                            strFileContentsql = strFileContentsql.Replace("c:\\program files\\microsoft sql server", strSQLInstalledPath);
                            StreamWriter srWrite = new StreamWriter(f.FullName);
                            srWrite.Write(strFileContentsql);
                            srWrite.Close();
                        }
                    }

                    CTAdminCreation(strInstallDir + "CT-Runtime\\AcceliantData\\Datafiles\\DefaultTrialScript\\SQLServer" + "\\" + "BuildCTAdmin.bat");
                }
                else if (cbDBList.SelectedItem.ToString() == "ORACLE")
                {

                    strFileName = Convert.ToString(strInstallDir) + "CT-Runtime\\AcceliantData\\Datafiles\\DefaultTrialScript\\Oracle";
                    DirectoryInfo dirinfo = new DirectoryInfo(strFileName);
                    FileInfo[] fname = dirinfo.GetFiles();
                    strFileName = strInstallDir + "CT-Runtime\\AcceliantData\\Datafiles\\DefaultTrialScript\\Oracle" + "\\" + "BuildCTAdmin.bat";
                    srFileRead = new StreamReader(strFileName);
                    string strFileContent = srFileRead.ReadToEnd();
                    srFileRead.Close();
                    strFileContent = strFileContent.Replace("SYSPWD", txtPassword.Text.Trim());
                    strFileContent = strFileContent.Replace("SYS", txtUserID.Text.Trim());
                    strFileContent = strFileContent.Replace("INSTANCE_NAME", txtDataSourcename.Text.Trim());

                    StreamWriter swFile = new StreamWriter(strInstallDir + "CT-Runtime\\AcceliantData\\Datafiles\\DefaultTrialScript\\Oracle" + "\\" + "BuildCTAdmin.bat", false);
                    swFile.Write(strFileContent);
                    swFile.Close();

                    foreach (FileInfo f in fname)
                    {
                        if (f.Name == "CreateCTAdmin.sql")
                        {
                            StreamReader srRead = new StreamReader(f.FullName);
                            string strFileContentsql = srRead.ReadToEnd();
                            srRead.Close();
                            strFileContentsql = strFileContentsql.Replace(@"D:\App", txtOrcPath.Text.Trim());
                            strFileContentsql = strFileContentsql.Replace("<INSTANCENAME>", txtDataSourcename.Text.ToString());
                            strFileContent = strFileContent.Replace("<CTADMINQUEUEPATH>", txtQueueServer.Text.ToString());
                            StreamWriter srWrite = new StreamWriter(f.FullName);
                            srWrite.Write(strFileContentsql);
                            srWrite.Close();
                        }
                    }
                    CTAdminCreation(strInstallDir + "CT-Runtime\\AcceliantData\\Datafiles\\DefaultTrialScript\\Oracle" + "\\" + "BuildCTAdmin.bat");
                }
            }
            catch (Exception EXCreateCTAdmin)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + EXCreateCTAdmin.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + EXCreateCTAdmin.Message;
            }
        }



        private void ChangeOldValues()
        {
            string strFileName = string.Empty;
            StreamReader srFileRead;

            try
            {
                if (cbDBList.SelectedItem.ToString() == "SQLSERVER")
                {
                    strFileName = Convert.ToString(strInstallDir) + "CT-Runtime\\AcceliantData\\Datafiles\\DefaultTrialScript\\SQLServer";
                    DirectoryInfo dirinfo = new DirectoryInfo(strFileName);
                    FileInfo[] fname = dirinfo.GetFiles();

                    strFileName = strInstallDir + "CT-Runtime\\AcceliantData\\Datafiles\\DefaultTrialScript\\SQLServer" + "\\" + "BuildCTAdmin.bat";
                    srFileRead = new StreamReader(strFileName);
                    string strFileContent = srFileRead.ReadToEnd();
                    srFileRead.Close();
                    strFileContent = strFileContent.Replace(txtDataSourcename.Text.ToString(), "<SQLSERVER>");
                    strFileContent = strFileContent.Replace(txtPassword.Text.ToString(), "<PWD>");
                    strFileContent = strFileContent.Replace("CTADMIN", "<TRIALNAME>");
                    StreamWriter swFile = new StreamWriter(strInstallDir + "CT-Runtime\\AcceliantData\\Datafiles\\DefaultTrialScript\\SQLServer" + "\\" + "BuildCTAdmin.bat", false);
                    swFile.Write(strFileContent);
                    swFile.Close();

                    foreach (FileInfo f in fname)
                    {
                        if (f.Extension.ToUpper().Equals(".SQL"))
                        {
                            StreamReader srRead = new StreamReader(f.FullName);
                            string strFileContentsql = srRead.ReadToEnd();
                            srRead.Close();

                            strFileContentsql = strFileContentsql.Replace(strInstanceName, "<INSTANCENAME>");
                            strFileContentsql = strFileContentsql.Replace(strSQLInstalledPath, "c:\\program files\\microsoft sql server");
                            StreamWriter srWrite = new StreamWriter(f.FullName);
                            srWrite.Write(strFileContentsql);
                            srWrite.Close();
                        }
                    }

                }
                else if (cbDBList.SelectedItem.ToString() == "ORACLE")
                {
                    strFileName = Convert.ToString(strInstallDir) + "CT-Runtime\\AcceliantData\\Datafiles\\DefaultTrialScript\\Oracle";
                    DirectoryInfo dirinfo = new DirectoryInfo(strFileName);
                    FileInfo[] fname = dirinfo.GetFiles();

                    strFileName = strInstallDir + "CT-Runtime\\AcceliantData\\Datafiles\\DefaultTrialScript\\Oracle" + "\\" + "BuildCTAdmin.bat";
                    srFileRead = new StreamReader(strFileName);
                    string strFileContent = srFileRead.ReadToEnd();
                    srFileRead.Close();
                    strFileContent = strFileContent.Replace(txtPassword.Text.ToString(), "SYSPWD");
                    strFileContent = strFileContent.Replace(txtUserID.Text, "SYS");
                    strFileContent = strFileContent.Replace(txtDataSourcename.Text.ToString(), "INSTANCE_NAME");
                    StreamWriter swFile = new StreamWriter(strInstallDir + "CT-Runtime\\AcceliantData\\Datafiles\\DefaultTrialScript\\Oracle" + "\\" + "BuildCTAdmin.bat", false);
                    swFile.Write(strFileContent);
                    swFile.Close();

                    foreach (FileInfo f in fname)
                    {
                        if (f.Name == "CreateCTAdmin.sql")
                        {
                            StreamReader srRead = new StreamReader(f.FullName);
                            string strFileContentsql = srRead.ReadToEnd();
                            srRead.Close();

                            strFileContentsql = strFileContentsql.Replace(txtOrcPath.Text.Trim(), @"D:\App");
                            strFileContentsql = strFileContentsql.Replace(txtDataSourcename.Text.ToString(), "<INSTANCENAME>");
                            strFileContentsql = strFileContentsql.Replace(txtQueueServer.Text.ToString(), "<CTADMINQUEUEPATH>");
                            StreamWriter srWrite = new StreamWriter(f.FullName);
                            srWrite.Write(strFileContentsql);
                            srWrite.Close();
                        }
                    }
                }
                System.IO.DirectoryInfo di = new DirectoryInfo(Convert.ToString(strInstallDir) + "CT-Runtime\\AcceliantData\\Datafiles\\DefaultTrialScript\\SQLServer\\Log");
                foreach (FileInfo file in di.GetFiles())
                {
                    file.Delete();
                }
            }
            catch (Exception EXCreateCTAdmin)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + EXCreateCTAdmin.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + EXCreateCTAdmin.Message;
            }
        }

        private void CTAdminCreation(string pstrPath)
        {
            lblConfig.Text = "Creating CTAdmin...";
            int status = 0;
            try
            {
                if (File.Exists(pstrPath))
                {
                    ProcessStartInfo processInfo;
                    Process process;
                    processInfo = new ProcessStartInfo(pstrPath);
                    processInfo.CreateNoWindow = false;
                    processInfo.UseShellExecute = false;
                    processInfo.WorkingDirectory = Path.GetDirectoryName(pstrPath);
                    processInfo.RedirectStandardError = true;
                    processInfo.RedirectStandardOutput = true;
                    process = Process.Start(processInfo);
                    process.WaitForExit();
                    process.Close();
                    status = process.ExitCode;
                    ChangeOldValues();
                }
                else
                {
                    status = 0;
                    LogMessage("status - " + status, true);
                }

            }
            catch (Exception exCTAdminCreation)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + exCTAdminCreation.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + exCTAdminCreation.Message;

            }

        }

        private string CTAdminDBExist()
        {
            LogMessage("============================== Veryfying CTAdmin ===========================================", false);
            pbProgress.Visible = true;
            string strExist = string.Empty;
            string strQuery = string.Empty;
            try
            {
                if (cbDBList.SelectedItem.ToString() == "SQLSERVER")
                {
                    DataTable dtblCTAdminDBExist = new DataTable();
                    strQuery = "SELECT name FROM master.dbo.sysdatabases WHERE name = 'CTADMIN'";
                    SqlConnection conn = new SqlConnection("Data Source=" + txtDataSourcename.Text + ";Initial Catalog=master;User Id=" + txtUserID.Text + ";Password=" + txtPassword.Text + ";Pooling=false");
                    conn.Open();
                    SqlCommand command = new SqlCommand(strQuery, conn);
                    SqlDataAdapter adap = new SqlDataAdapter(command);
                    adap.Fill(dtblCTAdminDBExist);
                    if (dtblCTAdminDBExist.Rows.Count > 0)
                        strExist = "True";
                    else
                        strExist = "False";
                }
                else
                {
                    DataSet dataSet = new DataSet();
                    string connstr = "Provider=OraOLEDB.Oracle;User Id=CTAdmin;Password=raja;Data Source=" + txtDataSourcename.Text + "";
                    string query = "SELECT TABLESPACE_NAME FROM USER_TABLESPACES where TABLESPACE_NAME='CTADMIN01'";
                    using (OleDbConnection connection = new OleDbConnection(connstr))
                    {
                        connection.Open();
                        using (OleDbDataAdapter adapter = new OleDbDataAdapter(query, connection))
                        {
                            adapter.Fill(dataSet, "CUSTOMER");
                            strExist = "True";
                        }
                    }
                }

            }
            catch (Exception EXCTAdminDBExist)
            {
                strExist = "False";
            }
            return strExist;
        }

        private string InstanceName()
        {
            LogMessage("============================== Getting Server Instance ===========================================", false);
            pbProgress.Visible = true;
            string strinsname = string.Empty;
            string strQuery = string.Empty;
            string strRemoveString = string.Empty;
            try
            {
                if (cbDBList.SelectedItem.ToString() == "SQLSERVER")
                {
                    DataTable dtblInstanceName = new DataTable();
                    strQuery = "SELECT SERVERPROPERTY('INSTANCEDEFAULTPATH') AS [INSTANCENAME]";
                    SqlConnection conn = new SqlConnection("Data Source=" + txtDataSourcename.Text + ";Initial Catalog=master;User Id=" + txtUserID.Text + ";Password=" + txtPassword.Text + ";Pooling=false");
                    conn.Open();
                    SqlCommand command = new SqlCommand(strQuery, conn);
                    SqlDataAdapter adap = new SqlDataAdapter(command);
                    adap.Fill(dtblInstanceName);
                    if (dtblInstanceName.Rows.Count > 0)
                    {
                        strinsname = dtblInstanceName.Rows[0]["INSTANCENAME"].ToString();
                    }
                    strRemoveString = @"\MSSQL\DATA\";
                    strinsname = strinsname.Replace(strRemoveString, "");
                    int lintIndex = strinsname.LastIndexOf("\\");
                    strInstanceName = strinsname.Substring(lintIndex).ToString().Trim('\\');
                    strSQLInstalledPath = strinsname.Substring(0, lintIndex).ToString().Trim();
                }
                else if (cbDBList.SelectedItem.ToString() == "ORACLE")
                {
                    strInstanceName = txtDataSourcename.Text;
                    //string constr = "User ID=CTAdmin;Data Source=accdb7011;Password=raja";
                    //OracleConnection con = new OracleConnection(constr);
                    //con.Open();                 
                }
            }
            catch (Exception ExConnection)
            {
                DialogResult dialogResult = MessageBox.Show("Connection Fails Are You Sure Want To Proceed With Installation", "Confirmation", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    InstallingWithoutCTAdmin();
                }
                else if (dialogResult == DialogResult.No)
                {

                }
            }
            return strInstanceName;
        }

        private void SaveDB()
        {
            try
            {
                XmlDocument xdoc = new XmlDocument();
                xdoc.Load(txtAppPath.Text + "\\Web.config");
                XmlNode xnode = xdoc.SelectSingleNode("configuration/appSettings/add");
                xnode.Attributes["value"].Value = cbDBList.SelectedItem.ToString();

                xnode = xdoc.SelectSingleNode("configuration/connectionStrings");
                XmlNodeList xnodelist = xnode.ChildNodes;
                foreach (XmlNode xtempnode in xnodelist)
                {
                    if (xtempnode.Attributes["name"].Value == cbDBList.SelectedItem.ToString())
                    {
                        if (cbDBList.SelectedItem.ToString() == "ORACLE")
                        {
                            string strConnString = "User ID=CTAdmin;Data Source=" + txtDataSourcename.Text.Trim() + ";Password=raja";
                            xtempnode.Attributes["connectionString"].Value = strConnString;
                        }
                        else if (cbDBList.SelectedItem.ToString() == "SQLSERVER")
                        {
                            string strConnString = "Data Source=" + txtDataSourcename.Text.Trim() + ";Initial Catalog=CTADMIN;User ID=sa;Password=" + txtPassword.Text.Trim();
                            xtempnode.Attributes["connectionString"].Value = strConnString;
                        }
                    }
                }
                xdoc.Save(txtAppPath.Text + "\\Web.config");
                xdoc = null;

                ////App Configuration
                xdoc = new XmlDocument();
                xdoc.Load(txtAppPath.Text + "\\Web.config");
                XmlNode xnodeapp = xdoc.SelectSingleNode("configuration/appSettings");
                string strIP = txtAppServerIP.Text.Trim();
                string strdatapath = "\\\\" + txtAppServerIP.Text.Trim() + "\\" + "AcceliantData";
                XmlNodeList xnodelistapp = xnodeapp.ChildNodes;
                foreach (XmlNode xconnnode in xnodelistapp)
                {
                    if (xconnnode.Attributes[0].InnerText == "AppServerIP")
                        xconnnode.Attributes["value"].Value = Convert.ToString(strIP);

                    if (xconnnode.Attributes[0].InnerText == "DataFolderPath")
                        xconnnode.Attributes["value"].Value = Convert.ToString(strdatapath);

                    if (xconnnode.Attributes[0].InnerText == "AcceliantInstallationPath")
                        xconnnode.Attributes["value"].Value = Convert.ToString(txtAppPath.Text);

                    if (xconnnode.Attributes[0].InnerText == "SharedDrive")
                        xconnnode.Attributes["value"].Value = Convert.ToString(txtDataFilesPath.Text);

                    if (txtOrcPath.Text != "")
                    {
                        if (xconnnode.Attributes[0].InnerText == "OracleInstalledPath")
                            xconnnode.Attributes["value"].Value = Convert.ToString(txtOrcPath.Text);
                    }

                }

                xdoc.Save(txtAppPath.Text + "\\Web.config");
                xdoc = null;

                ////http Configuration
                xdoc = new XmlDocument();
                xdoc.Load(txtAppPath.Text + "\\Web.config");
                XmlNode xnodehttperrors = xdoc.SelectSingleNode("configuration/system.webServer/httpErrors");
                XmlNodeList xnodelistHttp = xnodehttperrors.ChildNodes;
                foreach (XmlNode xhttpNode in xnodelistHttp)
                {
                    if (xhttpNode.Attributes[1].Name == "path" && xhttpNode.Attributes[0].InnerText == "401")
                        xhttpNode.Attributes[1].Value = "http://" + txtAppServerIP.Text.Trim() + "/acceliant/portal/SessionExpiry.aspx";

                    if (xhttpNode.Attributes[1].Name == "path" && xhttpNode.Attributes[0].InnerText == "403")
                        xhttpNode.Attributes[1].Value = "http://" + txtAppServerIP.Text.Trim() + "/acceliant/portal/SessionExpiry.aspx";

                    if (xhttpNode.Attributes[1].Name == "path" && xhttpNode.Attributes[0].InnerText == "404")
                        xhttpNode.Attributes[1].Value = "http://" + txtAppServerIP.Text.Trim() + "/acceliant/portal/SessionExpiry.aspx";

                    if (xhttpNode.Attributes[1].Name == "path" && xhttpNode.Attributes[0].InnerText == "500")
                        xhttpNode.Attributes[1].Value = "http://" + txtAppServerIP.Text.Trim() + "/acceliant/portal/SessionExpiry.aspx"; 
                  
                }

                xdoc.Save(txtAppPath.Text + "\\Web.config");
                xdoc = null;
                //Service configuration
                xdoc = new XmlDocument();

                string[] fileNames = Directory.GetFiles(txtAppPath.Text + "\\bin\\", "*.exe.config");

                foreach (string strFileName in fileNames)
                {
                    xdoc.Load(strFileName);
                    string strexename = strFileName.Substring(strFileName.LastIndexOf('\\') + 1);
                    xnode = xdoc.SelectSingleNode("configuration/appSettings/add");
                    if (xnode == null)
                        continue;

                    foreach (XmlNode xconnnode in xnode.ChildNodes)
                    {
                        if (xconnnode.Attributes[0].InnerText == "defaultConnection")
                            xconnnode.Attributes["value"].Value = cbDBList.SelectedItem.ToString();

                    }
                    xnode = xdoc.SelectSingleNode("configuration/connectionStrings");
                    if (xnode == null)
                        continue;
                    xnodelist = xnode.ChildNodes;
                    string strConnString = string.Empty;
                    foreach (XmlNode xtempnode in xnodelist)
                    {
                        if (xtempnode.Attributes["name"].Value == cbDBList.SelectedItem.ToString())
                        {
                            if (cbDBList.SelectedItem.ToString() == "ORACLE")
                            {
                                strConnString = "User ID=CTAdmin;Data Source=" + txtDataSourcename.Text.Trim() + ";Password=" + txtPassword.Text.Trim();
                                xtempnode.Attributes["connectionString"].Value = strConnString;
                            }
                            else if (cbDBList.SelectedItem.ToString() == "SQLSERVER")
                            {
                                strConnString = "Data Source=" + txtDataSourcename.Text.Trim() + ";Initial Catalog=";
                                if (strexename.ToUpper() == "CODINGSCHEDULER.EXE.CONFIG")
                                    strConnString = strConnString + "CODINGTRANSACTION";
                                else
                                    strConnString = strConnString + "CTADMIN";
                                strConnString = strConnString + ";User ID=sa;Password=" + txtPassword.Text.Trim();
                                xtempnode.Attributes["connectionString"].Value = strConnString;
                            }
                        }
                    }
                    xdoc.Save(strFileName);
                }
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ex.Message;
            }
        }

        private void CreateQueue()
        {
            try
            {
                StreamReader strmReader = new StreamReader(strInstallDir + "CT-Runtime\\Automation\\QCreate.ini");
                while (strmReader.Peek() != -1)
                {
                    string strQueueName = strmReader.ReadLine();
                    if (!MessageQueue.Exists(strQueueName))
                        MessageQueue.Create(strQueueName, true);
                    MessageQueue queue = new MessageQueue(strQueueName);
                    queue.SetPermissions("Everyone", MessageQueueAccessRights.FullControl, AccessControlEntryType.Allow);
                    queue.SetPermissions("ANONYMOUS LOGON", MessageQueueAccessRights.FullControl, AccessControlEntryType.Allow);
                }
                strmReader.Close();
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ex.Message;
            }
        }

        private void CreateServices(string strPassword)
        {
            //strInstallationServerType
            try
            {
                string strUser = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
                string lstrSystemName = Environment.MachineName;
                strUser = strUser.Replace(lstrSystemName + "\\", "");
                StreamReader strmReader = new StreamReader(strInstallDir + "CT-Runtime\\Automation\\Services.ini");
                while (strmReader.Peek() != -1)
                {
                    string strServiceName = strmReader.ReadLine();
                    ProcessCommand(strFrameworkPath + "installutil -i /username=.\\" + strUser + " /password=" + strPassword + " \"" + txtAppPath.Text + "\\bin\\" + strServiceName + "\"");
                }
                strmReader.Close();


                StreamReader strmReader20 = new StreamReader(strInstallDir + "CT-Runtime\\Automation\\Services20.ini");
                while (strmReader20.Peek() != -1)
                {
                    string strServiceName = strmReader20.ReadLine();
                    ProcessCommand(strFramework20Path + "installutil -i /username=.\\" + strUser + " /password=" + strPassword + " \"" + txtAppPath.Text + "\\bin\\" + strServiceName + "\"");
                }
                strmReader20.Close();
                StartServices();
                LogMessage("Services Created Successfully", true);
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ex.Message;
            }
        }

        private void StartServices()
        {

            try
            {
                StreamReader strmReader = new StreamReader(strInstallDir + "CT-Runtime\\Automation\\ServiceDisplayNames.ini");
                string[] strServices = new string[50];
                int count = 0;
                while (strmReader.Peek() != -1)
                {
                    strServices[count++] = strmReader.ReadLine().Trim().ToUpper();
                }
                strmReader.Close();
                ServiceController[] scarrServices = ServiceController.GetServices();

                foreach (ServiceController scService in scarrServices)
                {
                    if (Array.IndexOf(strServices, scService.DisplayName.Trim().ToUpper()) > -1)
                    {
                        scService.Start();
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ex.Message;
            }
        }

        private void ProcessCommand(string strCommand)
        {
            try
            {
                LogMessage("strCommand = " + strCommand, true);
                Process process = new Process();
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardError = true;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.Arguments = string.Format("/c {0}", strCommand);
                process.StartInfo.FileName = "cmd.exe";
                //process.StartInfo.UserName = @"TRI04ACC5\Administrator";

                //var sspw = new SecureString();
                //foreach (var c in "trianz321$") sspw.AppendChar(c);
                //process.StartInfo.Password = sspw;

                if (System.Environment.OSVersion.Version.Major >= 6)
                {
                    process.StartInfo.Verb = "runas";
                }
                process.StartInfo.CreateNoWindow = true;
                process.Start();
                process.WaitForExit();
                process.Close();
            }
            catch (Exception ex)
            {
                LogMessage("========================================================", false);
                LogMessage("Error : " + ex.ToString(), true);
                LogMessage("========================================================", false);
                lblConfig.Text = "Error : " + ex.Message;
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tmrProgress_Tick(object sender, EventArgs e)
        {
            tmrProgress.Enabled = false;
            pbProgress.Visible = false;
            lblConfig.Visible = false;
            DialogResult dr = MessageBox.Show("Acceliant configured successfully. Do you want to view the log file?", "Success", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == System.Windows.Forms.DialogResult.Yes)
            {
                string strExecutingPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.FileName = "notepad.exe";
                startInfo.Arguments = strExecutingPath + "\\Installation.txt";
                Process.Start(startInfo);
            }
            LogMessage("Configured Successfully.", true);
            LogMessage("============================== Configuration Save Ended ===========================================", false);
            this.Close();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK == fbDialog.ShowDialog())
            {
                txtAppPath.Text = fbDialog.SelectedPath;
            }
        }

        private void ClearLogFile()
        {
            try
            {
                string strExecutingPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                StreamWriter strmWriter = new StreamWriter(strExecutingPath + "\\Installation.txt", false);
                strmWriter.Write(string.Empty);
                strmWriter.Flush();
                strmWriter.Close();
            }
            catch { }
        }

        private void LogMessage(string strText, bool flag)
        {
            try
            {
                string strExecutingPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                StreamWriter strmWriter = new StreamWriter(strExecutingPath + "\\Installation.txt", true);
                if (flag)
                {
                    strmWriter.WriteLine(DateTime.Now.ToString() + " : " + strText);
                    strmWriter.WriteLine("-------------------------------------------------------------------");
                }
                else
                    strmWriter.WriteLine(strText);

                strmWriter.Flush();
                strmWriter.Close();
            }
            catch { }
        }

        private void btnBrowseDataFilesPath_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK == fbDialog.ShowDialog())
            {
                txtDataFilesPath.Text = fbDialog.SelectedPath;
            }
        }

        private void BtnBrowseOrcPath_Click(object sender, EventArgs e)
        {
            if (DialogResult.OK == fbDialog.ShowDialog())
            {
                txtOrcPath.Text = fbDialog.SelectedPath;
            }
        }
        


    }
}
