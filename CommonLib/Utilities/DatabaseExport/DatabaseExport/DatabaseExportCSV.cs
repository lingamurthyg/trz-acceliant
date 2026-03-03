/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Database Export
File Name : DatabaseExportCSV.cs
Type : Business Object
Description : This class helps to export the data in CSV format.
Author : Prabhakaran
Copyright : Trianz
Current Version : 1.0
Created on : 09-Feb-2011
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         09-Feb-2011     Prabhakaran     Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */
using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.IO;
using Acceliant.DataHandler;

namespace Acceliant.DatabaseExport
{
    public class DatabaseExportCSV
    {
        public bool ExportDataToCSV(DBHelper pobjDBHelper, string strSQL, string strFileNameWithPath, string strSecName) 
        {
            DataTable dtData = null;
            string strDataToDump = string.Empty;
            StreamWriter objStrmWriter = new StreamWriter(strFileNameWithPath,true,Encoding.UTF8);
            try
            {
                dtData = new DataTable();
                dtData = pobjDBHelper.FillDataTable(strSQL);
                objStrmWriter.WriteLine(strSecName);
                for (int colCount = 0; colCount < dtData.Columns.Count; colCount++)
                {
                    //Fix Related splitting up the comma and other spl characters in CSV FILE, bvelu, Jan 2nd,2015.
                    if (dtData.Columns[colCount].ToString().Contains("\"") == true)
                    {
                        string strTemp = string.Empty;
                        strTemp = dtData.Columns[colCount].ToString().Replace("\"", "\"\"");
                        strDataToDump += '"' + strTemp + '"';
                    }
                    else
                        strDataToDump += '"' + dtData.Columns[colCount].ToString() + '"' + ",";
                    //  strDataToDump += dtData.Columns[colCount].ToString() + ",";
                }
                if (strDataToDump != string.Empty)
                    objStrmWriter.WriteLine(strDataToDump);
                strDataToDump = string.Empty;

                for (int recCount = 0; recCount < dtData.Rows.Count; recCount++)
                {
                    for (int colCount = 0; colCount < dtData.Columns.Count; colCount++)
                    {
                        //Fix Related splitting up the comma and other spl characters in CSV FILE, bvelu, Jan 2nd,2015.
                        if (dtData.Rows[recCount][colCount].ToString().Contains("\"") == true)
                        {
                            string strTemp = string.Empty;
                            strTemp = dtData.Rows[recCount][colCount].ToString().Replace("\"", "\"\"");
                            strDataToDump += '"' + strTemp + '"';
                        }
                        else
                            strDataToDump += '"' + dtData.Rows[recCount][colCount].ToString() + '"';
                        //strDataToDump += dtData.Rows[recCount][colCount].ToString();
                        if(colCount <dtData.Columns.Count)
                            strDataToDump += ",";
                    }
                    if (strDataToDump != string.Empty)
                        objStrmWriter.WriteLine(strDataToDump);
                    strDataToDump = string.Empty;
                }

                objStrmWriter.Flush();
                objStrmWriter.Close();
                return true;
            }
            catch(Exception objEx)
            {
                objStrmWriter.Flush();
                objStrmWriter.Close();
                throw objEx;
            }
        }
    }
}
