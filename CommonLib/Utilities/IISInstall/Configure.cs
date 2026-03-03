using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using Microsoft.Web.Administration;
using Microsoft.Web.Management;

namespace Acceliant.IISInstall
{
    public partial class Install : Form
    {
        public Install()
        {
            InitializeComponent();
        }

        private void frmPrerequisites_Load(object sender, EventArgs e)
        {

        }

        private void ProcessCommand(string strCommand)
        {


            Process process = new Process();


            process.StartInfo.UseShellExecute = false;


            process.StartInfo.RedirectStandardError = true;


            process.StartInfo.RedirectStandardOutput = true;


            process.StartInfo.Arguments = string.Format("/c {0}", strCommand);


            process.StartInfo.FileName = "cmd.exe";
            
            process.StartInfo.CreateNoWindow = true;

            process.Start();


            process.WaitForExit();

            process.Close(); 

        }

        private void frmPrerequisites_Shown(object sender, EventArgs e)
        {
            try
            {
               // ProcessCommand("start /w pkgmgr /iu:IIS-WebServerRole;IIS-WebServer;IIS-CommonHttpFeatures;IIS-StaticContent;IIS-DefaultDocument;IIS-HttpErrors;IIS-HttpRedirect;IIS-ApplicationDevelopment;IIS-ASPNET;IIS-NetFxExtensibility;IIS-ISAPIExtensions;IIS-ISAPIFilter;IIS-HealthAndDiagnostics;IIS-HttpLogging;IIS-RequestMonitor;IIS-HttpTracing;IIS-Security;IIS-BasicAuthentication;IIS-WindowsAuthentication;IIS-URLAuthorization;IIS-RequestFiltering;IIS-Performance;IIS-HttpCompressionStatic;IIS-WebServerManagementTools;IIS-ManagementConsole;IIS-ManagementScriptingTools;WAS-WindowsActivationService;WAS-ProcessModel;WAS-NetFxEnvironment;WAS-ConfigurationAPI");
               // ProcessCommand("servermanagercmd.exe -install MSMQ MSMQ-Services MSMQ-Server MSMQ-Http-Support");
                ConfigureIIS();
                SetApplicationPool();
                MessageBox.Show("IIS and MSMQ Configured successfully on this machine.", "Configured", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("IIS and MSMQ Configuration failed : " + ex.Message);
            }
        }

        private void ConfigureIIS()
        {
            try
            {
                ServerManager serverManager = new ServerManager();
                Configuration config = serverManager.GetApplicationHostConfiguration();
                ConfigurationSection isapiCgiRestrictionSection = config.GetSection("system.webServer/security/isapiCgiRestriction");
                ConfigurationElementCollection isapiCgiRestrictionCollection = isapiCgiRestrictionSection.GetCollection();
                foreach (ConfigurationElement element in isapiCgiRestrictionCollection)
                {
                    element.SetAttributeValue("allowed", true);
                }

                ConfigurationElement addElement = isapiCgiRestrictionCollection.CreateElement("add");

                serverManager.CommitChanges();
            }
            catch (Exception ex)
            {
               throw ex;
            }
        }

        private void SetApplicationPool()
        {
            try
            {
            ServerManager servMgr = new ServerManager();
            servMgr.ApplicationPools["DefaultAppPool"].ManagedPipelineMode = ManagedPipelineMode.Classic;
            servMgr.ApplicationPools["DefaultAppPool"].Enable32BitAppOnWin64 = true;
            servMgr.ApplicationPools["DefaultAppPool"].ManagedRuntimeVersion = "v4.0";
            servMgr.CommitChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }

    }
}
