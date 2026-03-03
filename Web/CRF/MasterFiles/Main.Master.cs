/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Main
File Name : Main.Master.cs
Type : Master Page 
Description : Top menu buttons master page.
Author : Satya Bhushana Reddy Alla 
Copyright : Trianz
Current Version : 0.00
Created on : 27-Aug-2012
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
using System.Xml;
using System.IO;
using Acceliant.GlobalizationHandler;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;
using System.Text;

namespace Acceliant.CRF
{
    public enum Permission
    {
        Teamsite = 101,
        Subjects = 201,
        Queries = 200,
        Coding = 207,
        Export = 206,
        Spider = 400,
        Reports = 204,
        Docs = 205,
        Sites = 300,
        Users = 303,
        ePRo = 304,
        LMS = 305
    };
    public partial class MainMaster : System.Web.UI.MasterPage
    {
        public string strImgFolder = "";
        public string strTrialName = string.Empty;
        public string strLoginID = string.Empty;
        public string strLanguage = string.Empty;
        public string strUserTimeZone = string.Empty;
        public string strUserImagePath = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strTranID = string.Empty;
        string strActualTimeZone = string.Empty;
        string strTrialType = string.Empty;
        string strFilePath = string.Empty;
        int intUserRoleID = 0;
        public string strFormName = string.Empty;
       
        protected void Page_PreInit(object sender, EventArgs e)
        {
          
        }

        protected void Page_Load(object sender, EventArgs e)
        {

       }
    }
}
