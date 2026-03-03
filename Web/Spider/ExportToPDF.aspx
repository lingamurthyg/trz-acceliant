<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ExportToPDF.aspx.cs" Inherits="Acceliant.Spider.ExportToPDF" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../App_themes/Default/Default.css" rel="Stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:GridView ID="dbgList" runat="server" Width="100%" BorderStyle="Solid" BorderWidth="1px"
                                            CellPadding="3" Visible="true"
                                            HeaderStyle-CssClass="" CellSpacing="1" GridLines="None">
                                            <AlternatingRowStyle CssClass="GridViewAlternatingRowStyle" />
                                            <HeaderStyle CssClass="GridViewHeaderStyle"></HeaderStyle>
                                            <RowStyle CssClass="GridViewRowStyle" />
        </asp:GridView>
    </div>
    </form>
</body>
</html>
