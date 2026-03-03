/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Database Export
File Name : DatabaseExportXLS.cs
Type : Business Object
Description : This class helps to export the data in XLS format.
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
using System.Data.Odbc;
using ICSharpCode.SharpZipLib.Zip;
using System.IO;
using System.Collections;
using Acceliant.DataHandler;

namespace Acceliant.DatabaseExport
{
    public class DatabaseExportXLS
    {
        string strXMLReadOnly = string.Empty;
        public bool ExportDataToXLS(DBHelper pobjDBHelper, string strPosition, string strSQL, string strSectionName, 
                                    string strPureMRE, string strDataFilePath, string strSplitString,string strXMLRead) 
        {
            try
            {
                strXMLReadOnly = strXMLRead;
                //Exporting data to excel
                ExportToExcel(pobjDBHelper, strSQL, strDataFilePath, strSectionName + strSplitString, strPosition);
                return true;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        private void ExportToExcel(DBHelper pobjDBHelper, string strQuery, string strFileNameWithPath, string strSecName, string Pos)
        {

            DataTable dtResult = null;
            try
            {
                //Fetching records for the input query
                dtResult = pobjDBHelper.FillDataTable(strQuery);                
                DataTableToExcel(dtResult, strFileNameWithPath, strSecName, Pos);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }

        private void DataTableToExcel(DataTable dtResult, string strFileNameWithPath, string strSecName, string strPos)
        {
            try
            {
                System.IO.StreamWriter excelDoc;

                excelDoc = new System.IO.StreamWriter(strFileNameWithPath, true);
                const string startExcelXML = "<xml>\r\n<Workbook " +
                          "xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\"\r\n" +
                          " xmlns:o=\"urn:schemas-microsoft-com:office:office\"\r\n " +
                          "xmlns:x=\"urn:schemas-microsoft-com:office:" +
                          "excel\"\r\n xmlns:ss=\"urn:schemas-microsoft-com:" +
                          "office:spreadsheet\">\r\n <Styles>\r\n " +
                          "<Style ss:ID=\"Default\" ss:Name=\"Normal\">\r\n " +
                          "<Alignment ss:Vertical=\"Bottom\"/>\r\n <Borders/>" +
                          "\r\n <Font/>\r\n <Interior/>\r\n <NumberFormat/>" +
                          "\r\n <Protection/>\r\n </Style>\r\n " +
                          "<Style ss:ID=\"BoldColumn\">\r\n <Font " +
                          "x:Family=\"Swiss\" ss:Bold=\"1\"/>\r\n </Style>\r\n " +
                          "<Style     ss:ID=\"StringLiteral\">\r\n <NumberFormat" +
                          " ss:Format=\"@\"/>\r\n </Style>\r\n <Style " +
                          "ss:ID=\"Decimal\">\r\n <NumberFormat " +
                          "ss:Format=\"0\"/>\r\n </Style>\r\n " +
                          "<Style ss:ID=\"Integer\">\r\n <NumberFormat " +
                          "ss:Format=\"0\"/>\r\n </Style>\r\n <Style " +
                          "ss:ID=\"DateLiteral\">\r\n <NumberFormat " +
                          "ss:Format=\"mm/dd/yyyy;@\"/>\r\n </Style>\r\n " +
                          "</Styles>\r\n ";
                const string endExcelXML = "</Workbook>";

                int rowCount = 0;
                int sheetCount = 1;
          
                if (strPos == "F" || strPos == "O")
                {
                    excelDoc.Write(startExcelXML);
                }
                //excelDoc.Write("<Worksheet ss:Name=\"Sheet" + sheetCount + "\">");
                if(strXMLReadOnly == "YES")
                    excelDoc.Write("<Worksheet ss:Name=\"" + strSecName + "\" ss:Protected=\"1\">");
                else
                    excelDoc.Write("<Worksheet ss:Name=\"" + strSecName + "\">");

                excelDoc.Write("<Table>");
                excelDoc.Write("<Row>");
                for (int x = 0; x < dtResult.Columns.Count; x++)
                {
                    excelDoc.Write("<Cell ss:StyleID=\"BoldColumn\"><Data ss:Type=\"String\">");
                    excelDoc.Write(dtResult.Columns[x].ColumnName);
                    excelDoc.Write("</Data></Cell>");
                }
                excelDoc.Write("</Row>");
                foreach (DataRow x in dtResult.Rows)
                {
                    rowCount++;
                    //if the number of rows is > 64000 create a new page to continue output
                    if (rowCount == 64000)
                    {
                        rowCount = 0;
                        sheetCount++;
                        excelDoc.Write("</Table>");
                        excelDoc.Write(" </Worksheet>");
                        excelDoc.Write("<Worksheet ss:Name=\"Sheet" + sheetCount + "\">");
                        excelDoc.Write("<Table>");
                    }
                    excelDoc.Write("<Row>"); //ID=" + rowCount + "
                    for (int y = 0; y < dtResult.Columns.Count; y++)
                    {
                        System.Type rowType;
                        rowType = x[y].GetType();
                        switch (rowType.ToString())
                        {
                            case "System.String":
                                string XMLstring = x[y].ToString();
                                XMLstring = XMLstring.Trim();
                                XMLstring = XMLstring.Replace("&", "&amp;");
                                XMLstring = XMLstring.Replace(">", "&gt;");
                                XMLstring = XMLstring.Replace("<", "&lt;");
                                XMLstring = XMLstring.Replace("'", "&apos;");
                                XMLstring = XMLstring.Replace("\"", "&quot;");
                                excelDoc.Write("<Cell ss:StyleID=\"StringLiteral\">" +
                                    "<Data ss:Type=\"String\">");
                                excelDoc.Write(XMLstring);
                                excelDoc.Write("</Data></Cell>");
                                break;
                            case "System.DateTime":
                                //Excel has a specific Date Format of YYYY-MM-DD followed by  
                                //the letter 'T' then hh:mm:sss.lll Example 2005-01-31T24:01:21.000
                                //The Following Code puts the date stored in XMLDate 
                                //to the format above
                                DateTime XMLDate = (DateTime)x[y];
                                string XMLDatetoString = ""; //Excel Converted Date
                                XMLDatetoString = XMLDate.Year.ToString() +
                                    "-" +
                                    (XMLDate.Month < 10 ? "0" +
                                    XMLDate.Month.ToString() : XMLDate.Month.ToString()) +
                                    "-" +
                                    (XMLDate.Day < 10 ? "0" +
                                    XMLDate.Day.ToString() : XMLDate.Day.ToString()) +
                                    "T" +
                                    (XMLDate.Hour < 10 ? "0" +
                                    XMLDate.Hour.ToString() : XMLDate.Hour.ToString()) +
                                    ":" +
                                    (XMLDate.Minute < 10 ? "0" +
                                    XMLDate.Minute.ToString() : XMLDate.Minute.ToString()) +
                                    ":" +
                                    (XMLDate.Second < 10 ? "0" +
                                    XMLDate.Second.ToString() : XMLDate.Second.ToString()) +
                                    ".000";
                                excelDoc.Write("<Cell ss:StyleID=\"DateLiteral\">" +
                                    "<Data ss:Type=\"DateTime\">");
                                excelDoc.Write(XMLDatetoString);
                                excelDoc.Write("</Data></Cell>");
                                break;
                            case "System.Boolean":
                                excelDoc.Write("<Cell ss:StyleID=\"StringLiteral\">" +
                                    "<Data ss:Type=\"String\">");
                                excelDoc.Write(x[y].ToString());
                                excelDoc.Write("</Data></Cell>");
                                break;
                            case "System.Int16":
                            case "System.Int32":
                            case "System.Int64":
                            case "System.Byte":
                                excelDoc.Write("<Cell ss:StyleID=\"Integer\">" +
                                    "<Data ss:Type=\"Number\">");
                                excelDoc.Write(x[y].ToString());
                                excelDoc.Write("</Data></Cell>");
                                break;
                            case "System.Decimal":
                            case "System.Double":
                                excelDoc.Write("<Cell ss:StyleID=\"Decimal\">" +
                                    "<Data ss:Type=\"Number\">");
                                excelDoc.Write(x[y].ToString());
                                excelDoc.Write("</Data></Cell>");
                                break;
                            case "System.DBNull":
                                excelDoc.Write("<Cell ss:StyleID=\"StringLiteral\">" +
                                    "<Data ss:Type=\"String\">");
                                excelDoc.Write("");
                                excelDoc.Write("</Data></Cell>");
                                break;
                            default:
                                throw (new Exception(rowType.ToString() + " not handled."));
                        }
                    }
                    excelDoc.Write("</Row>");
                }
                excelDoc.Write("</Table>");
                excelDoc.Write(" </Worksheet>");
                if (strPos == "L" || strPos == "O")
                {
                    excelDoc.Write(endExcelXML);
                }

                excelDoc.Close();
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }
    }
}
