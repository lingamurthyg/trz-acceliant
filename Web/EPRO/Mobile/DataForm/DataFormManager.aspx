<%@ Page Language="C#" AutoEventWireup="true"
    MasterPageFile="../MobilePage.master" Inherits="Acceliant.EPRO.Mobile.DataForm.DataFormManager" Codebehind="DataFormManager.aspx.cs" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <h3>
        <asp:Label ID="lblVisits" runat="server"></asp:Label>
    </h3>
    <table width="100%">
        <tr>
            <td>
                <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
            </td>
        </tr>
        <tr valign="top">
            <td>
                <table>
                    <tr>
                        <td><asp:Label ID="lblCurrentVisits" runat="server"></asp:Label></td>
                        <td valign="bottom" align="left"><asp:Label ID="lblVisitName" runat="server"></asp:Label></td>
                    </tr>
                </table>
            </td>
            <%--<td><h3>Missed Visits</h3></td><td><h3>Future Visits</h3></td>--%></tr>
        <tr>
            <td>
                <asp:BulletedList ID="BulletedList1" BulletStyle="Square" OnClick="BulletedList1_Click"
                    runat="server" DisplayMode="LinkButton">
                </asp:BulletedList>
            </td>
            
        </tr>
    </table>
</asp:Content>
