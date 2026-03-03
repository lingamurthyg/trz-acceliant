<%@ OutputCache Location="None" %>
<%@ Page Title="Home Page" Language="C#"  MasterPageFile="~/AcceliantSite.Master" AutoEventWireup="true" 
    CodeBehind="LogConfig.aspx.cs" Inherits="Acceliant.Logging.LogConfig" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">

    <table width="100%">
        <tr>
            <td > <h5>Configure logging</h5>
                </td>
            <td align="right" > <asp:Button ID="btnAdd" runat="server" Text="Add New" onclick="btnAdd_Click" />
                </td>
        </tr>
         <tr>
            <td valign="top" colspan="2"> 
                <table border="0" width="100%" cellpadding="2" cellspacing="0">
                    <tr>
                        <td>
                            <asp:GridView ID="gvAppList" runat="server" AutoGenerateColumns="False" 
                                Width="100%" BorderStyle="None" CellPadding="2" 
                                CssClass="tableBorder">
                                <AlternatingRowStyle CssClass="trBgcolorFontBlue" />
                                <Columns>
                                    <asp:BoundField DataField="ApplicationName" HeaderText="Application Name">
                                    <HeaderStyle HorizontalAlign="Left" />
                                    <ItemStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:TemplateField HeaderText="Enable logging">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="cbEnable" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Log exceptions">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="cbExp" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Log SQL Statements">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="cbSQL" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Log custom messages">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="cbCustom" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Log Timestamp">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="cbTimestamp" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Log Line numbers">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="cbLinenumbers" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Log File names">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="cbFilenames" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Log class and method names">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="cbClassnames" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle CssClass="trheader" />
                            </asp:GridView>
                        </td>
                    </tr>
                    </table>

            </td>
        </tr>
        <tr>
        <td  valign="top" colspan="2">
        <table border="0" width="100%" cellpadding="2" cellspacing="0">
                    <tr>
                        <td colspan="2">&nbsp;</td>
                        </tr>
                        <tr><td>
                            Log files Directory : 
                            <asp:TextBox ID="txtLogFilePath" runat="server" Width="294px" 
                                CssClass="textBox"></asp:TextBox>
                        </td>
                        <td>
                            &nbsp;</td>
                        </tr>
                        <tr>
                        <td colspan="2">&nbsp;</td>
                        </tr>
                        <tr><td colspan="2">
                            <asp:Button ID="btnSubmit" runat="server" Text="Submit" 
                                onclick="btnSubmit_Click" />
                        </td>
                        </tr>
                        </table>
        </td>
        <td  valign="top">
            &nbsp;</td>
        </tr>
    </table>

</asp:Content>
