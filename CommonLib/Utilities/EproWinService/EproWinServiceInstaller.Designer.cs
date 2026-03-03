//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : EproWinServiceInstaller.designer.cs
//   CLASS NAME(S)	    : EproWinServiceInstaller
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 17-Jan-2011
//   Current Version #	: <1.000>
//
/////////////////////////////////////// REVISIONS ////////////////////////////////
//
// Date		     Name			         Version#    Description
// -----------	----------------------- ----------  ------------------------------
// 
//
//////////////////////////////////////////////////////////////////////////////////
namespace EproWinService
{
    partial class EproWinServiceInstaller
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            try
            {
                this.serviceProcessInstaller1 = new System.ServiceProcess.ServiceProcessInstaller();
                this.XMLServiceInstaller = new System.ServiceProcess.ServiceInstaller();
                // 
                // serviceProcessInstaller1
                // 
                this.serviceProcessInstaller1.Account = System.ServiceProcess.ServiceAccount.LocalService;
                this.serviceProcessInstaller1.Password = null;
                this.serviceProcessInstaller1.Username = null;
                // 
                // XMLServiceInstaller
                // 
                this.XMLServiceInstaller.Description = "EPRO Windows Service";
                this.XMLServiceInstaller.DisplayName = "EPROWindowsService";
                this.XMLServiceInstaller.ServiceName = "EPROWindowsService";
                this.XMLServiceInstaller.StartType = System.ServiceProcess.ServiceStartMode.Automatic;
                // 
                // CatlinServiceInstaller
                // 
                this.Installers.AddRange(new System.Configuration.Install.Installer[] { this.serviceProcessInstaller1, this.XMLServiceInstaller });
            }
            catch (System.Security.SecurityException ex)
            {
            
            }

        }

        #endregion

        private System.ServiceProcess.ServiceProcessInstaller serviceProcessInstaller1;
        private System.ServiceProcess.ServiceInstaller XMLServiceInstaller;
    }
}