using System;
using System.IO;
using System.Data.OleDb;
using System.Data;
using System.Web.UI.WebControls;
using System.Drawing;
using Acceliant.LogHandler;

namespace Acceliant.Spider
{
	/// <summary>
	/// Summary description for ExportUtil.
	/// </summary>
	public class ExportUtil
	{
		public static void fn_ExcelExport(System.Data.DataSet ds, int index,System.Web.HttpResponse response, string fileName)
		{
			DataGrid dg = new DataGrid();
            try
            {
                dg.HeaderStyle.Font.Bold = true;
                dg.BorderColor = System.Drawing.Color.LightGray;
                dg.DataSource = ds.Tables[index];
                dg.DataBind();
                response.Clear();
                response.Buffer = true;
                response.ContentType = "application/vnd.ms-excel";
                response.AddHeader("Content-Disposition", "attachement; filename=" + fileName);
                response.Charset = "utf-8";
                response.Write("<html xmlns:x=\"urn:schemas-microsoft-com:office:excel\">");
                response.Write("\r\n");
                response.Write("<meta charset=\"utf-8\">");
                response.Write("\r\n");
                response.Write("<style> td {mso-number-format:\\@;} </style>");
                System.IO.StringWriter oStringWriter = new System.IO.StringWriter();
                System.Web.UI.HtmlTextWriter oHtmlTextWriter = new System.Web.UI.HtmlTextWriter(oStringWriter);
                dg.RenderControl(oHtmlTextWriter);
                response.Write(oStringWriter.ToString());
                dg.Dispose();
                dg = null;
                oHtmlTextWriter.Flush();
                oHtmlTextWriter = null;
                oStringWriter.Flush();
                oStringWriter = null;
                System.GC.Collect(GC.MaxGeneration);
                System.GC.WaitForPendingFinalizers();
                response.End();
            }
            catch (Exception ExExcelExport)
            {
                AccLogHandler.LogMessage("", ExExcelExport.ToString());
            }
		}
	}
}
