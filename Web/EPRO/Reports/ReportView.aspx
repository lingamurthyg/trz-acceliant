<%@ Page Language="C#" AutoEventWireup="true" Inherits="Acceliant.EPRO.Reports.ReportView" Codebehind="ReportView.aspx.cs" %>

<%--<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304"
    Namespace="CrystalDecisions.Web" TagPrefix="CR" %>--%>

<%--<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>--%>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Patient Summery Report</title>
    <link href="../Styles/Site.css" rel="Stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <table>
        <tr>
            <td>
                <h3><asp:Label ID="lblHeader" runat="server"></asp:Label></h3>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <%--<rsweb:ReportViewer ID="ReportViewer1" runat="server">
                </rsweb:ReportViewer>--%>
                <%--<CR:CrystalReportViewer ID="rptvwrPatientSummery" runat="server" AutoDataBind="true" />--%>
            </td>
        </tr>
    </table>
    
    </form>
</body>
</html>
