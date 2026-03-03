/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Coding
File Name : ViewAllTerms.aspx.cs
Type : Coding Interface 
Description : This page is used to display the list of Terms
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 30-Nov-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Net;
using System.Xml;

namespace Acceliant
{
    public partial class submitterm : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strPacePath = string.Empty;
        string strXMLRequest = string.Empty;
        string strXMLPaceResponse = string.Empty;
        string filecontent = string.Empty;
        string strReponseStatus = string.Empty;
        string[] strarrValue = null;
        string strFromPage = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            strLoginID = Convert.ToString(Session["LoginID"]);
            strTrialName = Convert.ToString(Session["TrialName"]);
            strLanguage = Convert.ToString(Session["Language"]);

            //strLoginID = "Admin";
            //strTrialName = "Trial7";
            //strLanguage = "english";

            if (Request.QueryString["JobID"] != null)
                hinhJobID.Value = Request.QueryString["JobID"].ToString();
            if (hinhJobID.Value != string.Empty)
                hinhJobID.Value = Request.QueryString["JobID"].ToString();

            GetTermValueDetails();

        }
        private void GetTermValueDetails()
        {
            string strSQL = string.Empty;            
            string strTermValue = string.Empty;
            DataTable dtblJobList = new DataTable();
            DBHelper objDBHelper = new DBHelper(strTrialName);
            string[] strarrTerms =null;
            try
            {
                strSQL = "SELECT " +
                        "DISTINCT A.JOBID, A.CRFOBJECTID, A.SUBID, A.FIELDID, A.VISITID, A.TERM, " +
                        "A.SECTIONID, A.SUBNAME, A.FIELDNAME, A.VISITNAME, A.SECTIONNAME, A.MRROWID, " +
                        "B.DICTID, B.DICTNAME, C.SITEID, E.SITEIDENTIFIER, D.CONFIDENCELEVEL " +
                        "FROM TERMVALUE A, JOBLISTTRAN B, CRFDATA C, TBLJOBLIST D, SITE E " +
                        "WHERE A.JOBID = B.JOBID AND A.CRFOBJECTID = C.CRFOBJECTID AND " +
                        "A.JOBID = D.JOBID AND C.SITEID = E.SITEID AND A.JOBID = '" + hinhJobID.Value + "' " +
                        "ORDER BY SUBID";
                dtblJobList = objDBHelper.FillDataTable(strSQL.ToString());
                for (int i = 0; i < dtblJobList.Rows.Count; i++)
                {
                    strTermValue = strTermValue + dtblJobList.Rows[i]["JOBID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["CRFOBJECTID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["SUBID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["FIELDID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["VISITID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["TERM"].ToString().Trim() + "|" + dtblJobList.Rows[i]["SECTIONID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["SUBNAME"].ToString().Trim() + "|" + dtblJobList.Rows[i]["FIELDNAME"].ToString().Trim() + "|" + dtblJobList.Rows[i]["VISITNAME"].ToString().Trim() + "|" + dtblJobList.Rows[i]["SECTIONNAME"].ToString().Trim() + "|" + dtblJobList.Rows[i]["MRROWID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["DICTID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["DICTNAME"].ToString().Trim() + "|" + dtblJobList.Rows[i]["SITEID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["SITEIDENTIFIER"].ToString().Trim() + "|" + dtblJobList.Rows[i]["CONFIDENCELEVEL"].ToString().Trim() + "~";
                }
                string[] strarrTermValue = strTermValue.Split('~');
                for (int j = 0; j < strarrTermValue.Length; j++)
                {
                    strarrTerms = strarrTermValue[j].Split('|');
                    string vbcrlf = string.Empty;
                    Response.Write("100" + "^" + strarrTermValue[0] + "^" + strTrialName + "^" + strarrTermValue[12] + "^" + strarrTermValue[13] + "^" + strarrTermValue[15] + "^" + strarrTermValue[2] + "^" + strarrTermValue[9] + "^" + strarrTermValue[10] + "^" + strarrTermValue[8] + "^" + strarrTermValue[16] + "^1^" + strarrTermValue[5] + vbcrlf);
                }
            }
            catch (Exception ExGetTermValueDetails)
            {
                AccLogHandler.LogException(strTrialName, ExGetTermValueDetails);
            }
            finally
            {
                objDBHelper = null;
            }

        }
    }
}