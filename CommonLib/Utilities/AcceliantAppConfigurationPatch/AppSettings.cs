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

namespace AcceliantPatch.AppSettings
{
    public partial class AppSettings : Form
    {
        private string strInstallDir = string.Empty;
        private string strFrameworkPath = @"C:\Windows\Microsoft.NET\Framework\v4.0.30319\";
        private string strFramework20Path = @"C:\Windows\Microsoft.NET\Framework\v2.0.50727\";
        private string strInstallationServerType = string.Empty;
        private string strDataFilesPath = string.Empty;
        public AppSettings()
        {
            InitializeComponent();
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
            CreateApplication("CodingEngine", strInstallPath + "Publish\\CodingEngine");           
        }
        private void AppConfig_Load(object sender, EventArgs e)
        {
            try
            {
                ClearLogFile();

                //LogMessage("============================== Configuration Load Started ===========================================",false);
                strInstallDir = GetInstallDir();
                //LogMessage("Success - Getting Install Directory",true);                       

                txtAppPath.Text = strInstallDir + "CT-Runtime\\Publish";

                AddApplicationInIIS(strInstallDir + "CT-Runtime\\");

               // txtAppPath.Text = GetDataFilePath(); 
              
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
                LogMessage("============================== Configuration Save Started ===========================================", false);
                pbProgress.Visible = true;
                lblConfig.Visible = true;
                lblConfig.Text = "Updating Regional Settings in Registry...";
                UpdateRegionalSettingsInRegistry();
                LogMessage("Success - Updating Regional Settings in Registry", true);              

                lblConfig.Text = "Creating Services...";
                if (chkInstallService.Checked)
                    CreateServices(strPassword);                               
               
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

        private void CreateServices(string strPassword)
        {            
            try
            {
                LogMessage("Services Created Started", true);
                LogMessage(strInstallDir, true);
                string strUser = System.Security.Principal.WindowsIdentity.GetCurrent().Name;
                string lstrSystemName = Environment.MachineName;
                strUser = strUser.Replace(lstrSystemName + "\\", "");
                StreamReader strmReader = new StreamReader(strInstallDir + "CT-Runtime\\Automation-Patch\\Services.ini");
                while (strmReader.Peek() != -1)
                {
                    string strServiceName = strmReader.ReadLine();
                    ProcessCommand(strFrameworkPath + "installutil -i /username=.\\" + strUser + " /password=" + strPassword + " \"" + txtAppPath.Text + "\\bin\\" + strServiceName + "\"");
                }
                strmReader.Close();               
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
                StreamReader strmReader = new StreamReader(strInstallDir + "CT-Runtime\\Automation-Patch\\ServiceDisplayNames.ini");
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
               // LogMessage("strCommand = " + strCommand, true);
                Process process = new Process();
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardError = true;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.Arguments = string.Format("/c {0}", strCommand);
                process.StartInfo.FileName = "cmd.exe";             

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
               // txtDataFilesPath.Text = fbDialog.SelectedPath;
            }
        }

        private void txtDataFilesPath_TextChanged(object sender, EventArgs e)
        {

        }  
    }
}
