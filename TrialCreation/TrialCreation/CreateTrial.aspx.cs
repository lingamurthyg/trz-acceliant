/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Trial Creation
File Name : CreateTrial.aspx.cs
Type : Site Interface 
Description : This page is used to create the trial
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 11-Jun-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using System.IO;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;
using System.Diagnostics;

namespace TrialCreation
{
    public partial class CreateTrial : System.Web.UI.Page
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strTrialSetUpPath = string.Empty;

        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Blue";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            strTrialSetUpPath = System.Configuration.ConfigurationManager.AppSettings["TRIALSETUPPATH"];
           
            if (!IsPostBack)
            {
                GetInstallationPath();
                Localization();
            }
        }
        private void GetInstallationPath()
        {
            string strQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            string strInstanceName = string.Empty;
            DataTable dtblInstanceName = new DataTable();
            string strRemoveString = string.Empty;
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    string strConn = Configuration.ConnectionString;
                    string[] strarrValues = strConn.Split(';');
                    if (strarrValues.Length > 0)
                    {
                        foreach (string str in strarrValues)
                        {
                            if (str.ToUpper().IndexOf("DATA SOURCE") > -1)
                            {
                                string[] strarrTemp = str.Split('=');
                                txtInstanceName.Text = strarrTemp[1].Trim();
                            }
                        }
                    }
                    //strQuery = "SELECT NAME FROM V$CONTROLFILE WHERE ROWNUM=1 ";
                    //dtblInstanceName = objDBHelper.FillDataTable(strQuery.ToString());
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery = "SELECT SERVERPROPERTY('INSTANCEDEFAULTPATH') AS [INSTANCENAME]";
                    dtblInstanceName = objDBHelper.FillDataTable(strQuery.ToString());
                    if (dtblInstanceName.Rows.Count > 0)
                    {
                        strInstanceName = dtblInstanceName.Rows[0]["INSTANCENAME"].ToString();
                    }
                    strRemoveString = @"\MSSQL\DATA\";
                    strInstanceName = strInstanceName.Replace(strRemoveString, "");
                    int lintIndex = strInstanceName.LastIndexOf("\\");
                    txtInstanceName.Text = strInstanceName.Substring(lintIndex);
                    txtInstanceName.Text = txtInstanceName.Text.Trim('\\');
                    //txtPath.Text = strInstanceName.Replace(txtInstanceName.Text, "");
                    //txtPath.Text = txtPath.Text.Trim('\\');
                }
             
            }
            catch (Exception ExGetInstallationPath)
            {
                AccLogHandler.LogException("", ExGetInstallationPath);
            }
            finally
            {
            }
        }
        private void Localization()
        {
            DataTable dtblResources = new DataTable();
            GlobalizationManager objGlobalization = new GlobalizationManager();
            try
            {                
                string[] strarrResourceId = new string[29];
                strarrResourceId[0] = "RES_LBL_DBAUSERNAME";
                strarrResourceId[1] = "RES_LBL_DBAPASSWORD";
                strarrResourceId[2] = "RES_LBL_TRIALNAME";
                strarrResourceId[3] = "RES_LBL_PACESERVER";
                strarrResourceId[4] = "RES_LBL_QUEUESERVER";
                strarrResourceId[5] = "RES_LBL_ACCDATAFOLDERPATH";
                strarrResourceId[6] = "RES_LBL_ACCFOLDERPATH";
                strarrResourceId[7] = "RES_LBL_ORACLEPATH";
                strarrResourceId[8] = "RES_LBL_SQLPATH";
                strarrResourceId[9] = "RES_LBL_INSTANCENAME";
                strarrResourceId[10] = "RES_LBL_CREATE";
                strarrResourceId[11] = "RES_LBL_CANCEL";
                strarrResourceId[12] = "RES_LBL_INDICATESMANDATORY";
                strarrResourceId[13] = "RES_LBL_CREATETRIAL";
                strarrResourceId[14] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[15] = "RES_LBL_TRIALSUCCESS";
                strarrResourceId[16] = "RES_LBL_INVALIDACCDATAFOLDERPATH";
                strarrResourceId[17] = "RES_LBL_INVALIDACCFOLDERPATH";
                strarrResourceId[18] = "RES_LBL_ISTRIALCREATED";
                strarrResourceId[19] = "RES_LBL_DBAUSERNAMEEMPTY";
                strarrResourceId[20] = "RES_LBL_DBAPWDEMPTY";
                strarrResourceId[21] = "RES_LBL_TRIALNAMEEMPTY";
                strarrResourceId[22] = "RES_LBL_PACEEMPTY";
                strarrResourceId[23] = "RES_LBL_QUEUEEMPTY";
                strarrResourceId[24] = "RES_LBL_ACCDATAPATHEMPTY";
                strarrResourceId[25] = "RES_LBL_ACCFOLDERPATHEMPTY";
                strarrResourceId[26] = "RES_LBL_ORACLEPATHEMPTY";
                strarrResourceId[27] = "RES_LBL_SQLPATHEMPTY";
                strarrResourceId[28] = "RES_LBL_INSTANCEEMPTY";

                dtblResources = objGlobalization.GetMultipleResourceLabels("english", strarrResourceId);
                lblTitle.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lbllegend.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lblUserName.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblPassword.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblTrialName.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblPaceServer.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblQueueServer.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lblacceliantDataPath.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblAcceliantFolderPath.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)                    
                {
                    pnlOracle.Visible = true;
                    lblPath.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    hinhPathErrMsg.Value = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                    pathexample.Text = "e.g: D:\\app\\acceliantuser\\oradata";
                    txtInstanceName.ReadOnly = true;
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lblPath.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    hinhPathErrMsg.Value = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                    pathexample.Text = "e.g: C:\\Program Files\\Microsoft SQL Server";
                    txtInstanceName.ReadOnly = true;
                }
                lblInstanceName.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                cmdCreate.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lblMandatory.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                vsumGroups.HeaderText = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                ViewState["TrialSuccess"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["AccDataFolderPath"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["AccFolderPath"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                ViewState["TrialExist"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                hinhUserNameErrMsg.Value = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                hinhPasswordErrMsg.Value = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                hinhTrialNameErrMsg.Value = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                //hinhPaceServerErrMsg.Value = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                hinhQueueServerErrMsg.Value = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                hinhAccDataPathErrMsg.Value = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                hinhAccFolderPathErrMsg.Value = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                hinhInstanceErrMsg.Value = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                lblExample1.Text = "(e.g. SYS)";
                lblExample2.Text = "(e.g. SYS)";
                lblExample3.Text = "e.g: Enter System Name (or) IP";
                lblExample4.Text = "e.g: Enter System Name";
                lblExample5.Text = "e.g: \\\\ServerName\\ShareName";
                lblExample6.Text = "e.g: C:\\Program Files\\Trianz\\Acceliant\\CT-Runtime\\Publish";
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException("", ExLocalization);
            }
            finally
            {
                objGlobalization = null;
                dtblResources.Dispose();
            }
        }
        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            string strTrialExist = string.Empty;
            lblStatusMsg.Text = "";
            bool blnExecute = true;
            bool blnTrialExist = IsTrialExist(ref strTrialExist);
            if (blnTrialExist == true)
            {
                bool blnReadBatFile = ReadBatchFile("AddTrial");
                if (blnReadBatFile == true)
                {                        
                    bool blnReadSQLFile = ReadSQLFile();                    
                    if (blnReadSQLFile == true)
                    {                        
                        blnExecute = ExecuteScriptFile(strTrialSetUpPath + "\\" + txtTrialName.Text + @"\AddTrial.bat");
                        if (blnExecute == true)
                        {
                            bool blnvalidate = ValidateSharedData();
                            if (blnvalidate == true)
                            {
                                bool blnReplace = ReplaceDefaultTrail();
                                if (blnReplace == true)
                                {
                                    lblStatusMsg.Text = "";
                                    lblStatusMsg.Text = ViewState["TrialSuccess"].ToString();
                                }
                            }
                        }
                    }                    
                }
            }            
        }
        private bool ValidateSharedData()
        {
            string strFromDirectory = string.Empty;
            string strToDirectory = string.Empty;                
            try
            {
                lblStatusMsg.Text = "";
                if (Directory.Exists(txtAccDataPath.Text) == false)
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["AccDataFolderPath"].ToString();
                    return false;
                }
                if (Directory.Exists(txtAccFolderPath.Text) == false)
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["AccFolderPath"].ToString();
                    return false;
                }
                strFromDirectory = txtAccDataPath.Text + "\\DataFiles\\" + "DefaultTrial";
                strToDirectory = txtAccDataPath.Text + "\\DataFiles\\" + txtTrialName.Text;
                Directory.CreateDirectory(strToDirectory);
                bool blnCopy = CopyDirectory(strFromDirectory, strToDirectory);
                if (blnCopy != true)
                {
                    return false;
                }
                return true; 
            }
            catch (Exception ExValidateSharedData)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = "Failed while copying Datafiles";                    
                AccLogHandler.LogMessage("", "Failed while copying Datafiles : " + ExValidateSharedData);
                return false;
            }
        }
        private bool CopyDirectory(string pstrFromDirectory, string pstrToDirectory)
		{
            try
            {                
                DirectoryInfo dfCopy = new DirectoryInfo(pstrFromDirectory);
                foreach (FileInfo fCopy in dfCopy.GetFiles())
                {
                    fCopy.CopyTo(Path.Combine(pstrToDirectory, fCopy.Name));
                }
                foreach (DirectoryInfo dfInfo in dfCopy.GetDirectories())
                {
                    string strSubDirectory = Path.Combine(pstrToDirectory, dfInfo.Name);
                    Directory.CreateDirectory(strSubDirectory);
                    CopyDirectory(dfInfo.FullName, strSubDirectory);
                }
                return true;
            }
            catch(Exception ExCopyDirectory)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = "Failed while copying sub Datafiles";  
                AccLogHandler.LogMessage("", "Failed while copying sub files :" + ExCopyDirectory);
                return false;
            }
		}

        private bool ReplaceDefaultTrail()
        {
            try
            {
                string readcontents, readcontents1;
                if (Directory.Exists(txtAccFolderPath.Text))
                {
                    string filepath = txtAccFolderPath.Text + "\\defaulttrial.aspx";
                    StreamReader sr1 = new StreamReader(new FileStream(filepath, FileMode.Open, FileAccess.Read));
                    readcontents = sr1.ReadToEnd();
                    readcontents1 = readcontents.Replace("defaulttrial", txtTrialName.Text);
                    sr1.Close();
                    StreamWriter sw = File.AppendText(txtAccFolderPath.Text + "\\" + txtTrialName.Text + ".aspx");
                    sw.WriteLine(readcontents1);
                    sw.Close();
                }
                return true;
            }
            catch (Exception ExReplaceDefaultTrail)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = "Failed while updating DefaultTrial";  
                AccLogHandler.LogMessage("", "Failed while updating DefaultTrial :" + ExReplaceDefaultTrail);
                return false;
            }
        }
        private bool IsTrialExist(ref string pstrTrialExist)
        {
            string strQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                lblStatusMsg.Text = "";
                strQuery = "";
                strQuery = " SELECT COUNT(*) FROM CTTRIALS WHERE UPPER(TRIALNAME) LIKE UPPER('"+txtTrialName.Text+"')";
                int intResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                if (intResult > 0)
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = "'" + txtTrialName.Text + "' " + ViewState["TrialExist"].ToString();
                    return false;
                }
                return true;
            }
            catch(Exception ExIsTrialExist)
            {
                AccLogHandler.LogMessage("", "IsTrialExist failed :" + ExIsTrialExist);
                return false;
            }
            finally
            {
                objDBHelper = null;
            }
        }
        private bool ReadBatchFile(string pstrBatchFile)
        {
            string strFileName = string.Empty; 
            StreamReader srFileRead;
            try
            {
                string strTrialFolderPath = strTrialSetUpPath + "\\" + txtTrialName.Text;
                if (Directory.Exists(strTrialFolderPath))
                {
                    Directory.Delete(strTrialFolderPath, true);
                }
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    Directory.CreateDirectory(strTrialFolderPath);
                    CopyDirectory(strTrialSetUpPath + "\\DefaultTrialScript", strTrialFolderPath);

                    strFileName = strTrialFolderPath + "\\" + pstrBatchFile + ".bat";
                    srFileRead = new StreamReader(strFileName);
                    string strFileContent = srFileRead.ReadToEnd();
                    srFileRead.Close();

                    strFileContent = strFileContent.Replace("SYS", txtUserName.Text);
                    strFileContent = strFileContent.Replace("INSTANCE_NAME", txtInstanceName.Text);
                    strFileContent = strFileContent.Replace("SYSPWD", txtpassword.Text);

                    StreamWriter swFile = new StreamWriter(strTrialFolderPath + "\\" + pstrBatchFile + ".bat", false);
                    swFile.Write(strFileContent);
                    swFile.Close();                   
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    Directory.CreateDirectory(strTrialFolderPath);
                    CopyDirectory(strTrialSetUpPath+"\\DefaultTrialScript", strTrialFolderPath);                   

                    strFileName = strTrialFolderPath +"\\"+ pstrBatchFile + ".bat";
                    srFileRead = new StreamReader(strFileName);
                    string strFileContent = srFileRead.ReadToEnd();
                    srFileRead.Close();

                    string strConn = Configuration.ConnectionString;
                    string[] strarrValues = strConn.Split(';');
                    string strServerName = string.Empty;
                    string strPassword = string.Empty;
                    if (strarrValues.Length > 0)
                    {
                        foreach(string str in strarrValues)
                        {
                            if(str.ToUpper().IndexOf("DATA SOURCE") > -1)
                            {
                                string[] strarrTemp = str.Split('=');
                                strServerName = strarrTemp[1].Trim();
                            }
                            if (str.ToUpper().IndexOf("PASSWORD") > -1)
                            {
                                string[] strarrTemp = str.Split('=');
                                strPassword = strarrTemp[1].Trim();
                            }
                        }
                    }

                    strFileContent = strFileContent.Replace("<ServerName>", strServerName);
                    strFileContent = strFileContent.Replace("<Password>", strPassword);
                    strFileContent = strFileContent.Replace("<TRIALNAME>", txtTrialName.Text);

                    StreamWriter swFile = new StreamWriter(strTrialFolderPath +"\\"+ pstrBatchFile + ".bat",false);
                    swFile.Write(strFileContent);
                    swFile.Close();
                }
                return true;
            }
            catch(Exception ExReadBatchFile)            
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = "Failed while replacing values in batch files";   
                AccLogHandler.LogMessage("", "Failed while replacing values in batch files:"+ExReadBatchFile);
                return false;
            }           
        }        
        private bool ReadSQLFile()
        {
            string strFileName = string.Empty;
            try
            {
                strFileName = strTrialSetUpPath + "\\" + txtTrialName.Text;
                DirectoryInfo dirinfo = new DirectoryInfo(strFileName);
                FileInfo[] fname = dirinfo.GetFiles();

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    foreach (FileInfo f in fname)
                    {
                        if (f.Extension.ToUpper().Equals(".SQL"))
                        {
                            StreamReader srRead = new StreamReader(f.FullName);
                            string strFileContent = srRead.ReadToEnd();
                            srRead.Close();

                            strFileContent = strFileContent.Replace(@"D:\App", txtPath.Text);
                            strFileContent = strFileContent.Replace("<TRIALNAME>", txtTrialName.Text);
                            strFileContent = strFileContent.Replace("<INSTANCENAME>", txtInstanceName.Text);
                            strFileContent = strFileContent.Replace(@"\\ServerName\ShareName\datafiles\", "" + txtAccDataPath.Text + @"\datafiles\");
                            if (txtPaceServer.Text != "")
                            {
                                strFileContent = strFileContent.Replace(@"http://servername/pace/V2.0O/AIM", @"http://" + txtPaceServer.Text + @"/pace/V2.0O/AIM");
                            }
                            strFileContent = strFileContent.Replace("ACCELIANT_QUEUESERVER", txtQueueServer.Text);
                            StreamWriter srWrite = new StreamWriter(f.FullName);
                            srWrite.Write(strFileContent);
                            srWrite.Close();
                        }
                    }
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {                    
                    foreach (FileInfo f in fname)
                    {
                        if (f.Extension.ToUpper().Equals(".SQL"))
                        {
                            StreamReader srRead = new StreamReader(f.FullName);
                            string strFileContent = srRead.ReadToEnd();
                            srRead.Close();

                            strFileContent = strFileContent.Replace("<TRIALNAME>", txtTrialName.Text);
                            strFileContent = strFileContent.Replace("<INSTANCENAME>", txtInstanceName.Text);
                            strFileContent = strFileContent.Replace("c:\\program files\\microsoft sql server", txtPath.Text);
                            //strReadContents1 = strReadContents1.Replace(@"COMMON_STORAGE_DIR=\\ServerName\ShareName", "COMMON_STORAGE_DIR=" + txtAccDataPath.Text);
                            strFileContent = strFileContent.Replace(@"\\ServerName\ShareName\datafiles\", "" + txtAccDataPath.Text + @"\datafiles\");
                            if (txtPaceServer.Text != "")
                            {
                                strFileContent = strFileContent.Replace(@"http://servername/pace/V2.0O/AIM", @"http://" + txtPaceServer.Text + @"/pace/V2.0O/AIM");
                            }
                            strFileContent = strFileContent.Replace("ACCELIANT_QUEUESERVER", txtQueueServer.Text);

                            StreamWriter srWrite = new StreamWriter(f.FullName);
                            srWrite.Write(strFileContent);
                            srWrite.Close();
                        }
                    }
                }
                return true;
            }
            catch (Exception ExReadSQLFile)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = "Failed while updating values in SQL File ";                   
                AccLogHandler.LogMessage("", "Failed while updating values in SQL File :" + ExReadSQLFile);
                return false;
            }
        }
        public bool ExecuteScriptFile(string strFilePath)
        {
            try
            { 
                ProcessStartInfo processInfo;
                Process process;
                processInfo = new ProcessStartInfo(strFilePath);
                processInfo.CreateNoWindow = false;
                processInfo.UseShellExecute = false;
                processInfo.WorkingDirectory = Path.GetDirectoryName(strFilePath);
                processInfo.RedirectStandardError = true;
                processInfo.RedirectStandardOutput = true;

                process = Process.Start(processInfo);
                process.WaitForExit();
                string str = process.StandardOutput.ToString();
                // Close the process
                process.Close();                       
                return true;
            }
            catch (Exception ExExecute)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = "Failed while executing batch file ";
                AccLogHandler.LogMessage("", "Failed while executing batch file :" + ExExecute);
                return false;
            }
        }        

        protected void cmdCancel_Click(object sender, EventArgs e)
        {

        }
        private void WriteToLog(string logMessage)
        {
            StreamWriter logStreamWriter = null;
            try
            {
                logStreamWriter = File.AppendText("C:\\TrialCreation.txt");
                logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), logMessage);
                logStreamWriter.Close();
            }
            catch (Exception)
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
            }

        }
    }
}