/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Coding
File Name : SubmitTerm.aspx.cs
Type : Coding Interface 
Description : This page is used to display the list of Terms
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 30-Nov-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date        Author          Change Description
0.01    16-Aug-2013   SaranyaDevi.G     Code Review Commentd fixed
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
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using System.Net;
using System.Xml;

namespace Acceliant
{
    public partial class SubmitTerm : System.Web.UI.Page
    {
        string strTrialName = string.Empty;        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["TrialName"] != null)
              strTrialName  = Request.QueryString["TrialName"].ToString();
            GetTermValueDetails();
        }
        private void GetTermValueDetails()
        {
            string strSQL = string.Empty;            
            string strTermValue = string.Empty;
            DataTable dtblJobList = new DataTable();
            DBHelper objDBHelper = null;
            string[] strarrTerms =null;
            string strTestVal = string.Empty;
            try
            {
                strSQL = "SELECT DISTINCT A.JOBID, A.CRFOBJECTID, A.SUBID, A.FIELDID, A.VISITID, A.TERM, A.SECTIONID, A.SUBNAME, A.FIELDNAME, A.VISITNAME, A.SECTIONNAME, A.MRROWID, " +
                        "B.DICTID, B.DICTNAME, C.SITEID, E.SITEIDENTIFIER, D.CONFIDENCELEVEL FROM TERMVALUE A, JOBLISTTRAN B, CRFDATA C, TBLJOBLIST D, SITE E " +
                        "WHERE A.JOBID = B.JOBID AND A.CRFOBJECTID = C.CRFOBJECTID AND A.JOBID = D.JOBID AND C.SITEID = E.SITEID AND A.JOBID = '" + Request.QueryString["JobId"].ToString() + "' " +
                        "ORDER BY SUBID";
                objDBHelper = new DBHelper(strTrialName);
                dtblJobList = objDBHelper.FillDataTable(strSQL.ToString());
                for (int i = 0; i < dtblJobList.Rows.Count; i++)
                {
                    strTermValue = strTermValue + dtblJobList.Rows[i]["JOBID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["CRFOBJECTID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["SUBID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["FIELDID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["VISITID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["TERM"].ToString().Trim() + "|" + dtblJobList.Rows[i]["SECTIONID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["SUBNAME"].ToString().Trim() + "|" + dtblJobList.Rows[i]["FIELDNAME"].ToString().Trim() + "|" + dtblJobList.Rows[i]["VISITNAME"].ToString().Trim() + "|" + dtblJobList.Rows[i]["SECTIONNAME"].ToString().Trim() + "|" + dtblJobList.Rows[i]["MRROWID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["DICTID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["DICTNAME"].ToString().Trim() + "|" + dtblJobList.Rows[i]["SITEID"].ToString().Trim() + "|" + dtblJobList.Rows[i]["SITEIDENTIFIER"].ToString().Trim() + "|" + dtblJobList.Rows[i]["CONFIDENCELEVEL"].ToString().Trim() + "~";

                }
                strTermValue = strTermValue.TrimEnd('~');
                string strTest = string.Empty;
                string[] strarrTermValue = strTermValue.Split('~');
                for (int j = 0; j < strarrTermValue.Length; j++)
                {
                    strarrTerms = strarrTermValue[j].Split('|');
                    strTest = "100" + "^" + strarrTerms[0] + "^" + strTrialName + "^" + strarrTerms[12] + "^" + strarrTerms[13] + "^" + strarrTerms[15] + "^" + strarrTerms[2] + "^" + strarrTerms[9] + "^" + strarrTerms[10] + "^" + strarrTerms[8] + "^" + strarrTerms[16] + "^" + strarrTerms[11] + "^" + strarrTerms[5];
                    strTest = strTest + "\r\n";
                    strTestVal = strTestVal + strTest;
                }
                Response.Write(strTestVal);
                Response.End();
            }
            catch (System.Threading.ThreadAbortException exThread)
            {
            }
            catch (Exception ExGetTermValueDetails)
            {
                AccLogHandler.LogException(strTrialName, ExGetTermValueDetails);
            }
            finally
            {
                if(objDBHelper != null)
                objDBHelper = null;
            }
        }
    }
}