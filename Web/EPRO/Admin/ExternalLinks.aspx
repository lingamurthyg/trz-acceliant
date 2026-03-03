<%@ Page Title="ExternalLinks" Language="C#" MasterPageFile="../EproSite.master" AutoEventWireup="true" Inherits="Acceliant.EPRO.Admin.ExternalLinks" Codebehind="ExternalLinks.aspx.cs" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
    <title>Trianz Acceliant(TM):: Manage External Links</title>
    <script language="javascript" type="text/javascript">
        var controlPrefix = "MainContent_";
        var LinkNameReq = '<%= LinkNameReq %>';
        var URLReq = '<%= URLReq %>';

        function Validate() 
        {
            var message = "";
            var blnFlag = false;
            var regEx;

            if (Trim(document.getElementById(controlPrefix + "txtLinkName").value) == "") 
            {
                if (message == "") 
                {
                    document.getElementById(controlPrefix + "txtLinkName").focus();
                }
                message = message + LinkNameReq + "\r\n";
            }
            if (Trim(document.getElementById(controlPrefix + "txtURL").value) == "") 
            {
                if (message == "") 
                {
                    document.getElementById(controlPrefix + "txtURL").focus();
                }
                message = message + URLReq + "\r\n";
            }

            if (message != "") 
            {
                alert(message);
                return false;
            }
        }

        function Trim(s) {
            var m = s.match(/^\s*(\S+(\s+\S+)*)\s*$/);
            return (m == null) ? "" : m[1];
        }
    </script>
    <style type="text/css">
        .style2
        {
            width: 80px;
        }
    </style>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <table width="100%">
        <tr>
            <td>
                <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <h2>
                    <asp:Label ID="lblPageHeading" runat="server"></asp:Label>
                </h2>
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%">
                    <tr>
                        <td width="5%">
                        </td>
                        <td>
                            <asp:GridView ID="gdbExtrnalLinks" runat="server" AlternatingRowStyle-BackColor="ControlLight"
                                AllowSorting="True" HeaderStyle-CssClass="EPROGridViewHeader" CellPadding="0"
                                AutoGenerateColumns="False" BorderWidth="1px" DataKeyNames="ID,LinkName,Url,LanguageCode,IsDeleted,LanguageID"
                                OnRowCommand="grdExtrnalLinks_OnRowCommand" FooterStyle-CssClass="EPROGridviewFooter"
                                OnRowDataBound="grdExtrnalLinks_OnRowDataBound">
<AlternatingRowStyle BackColor="ControlLight"></AlternatingRowStyle>
                                <Columns>
                                    <asp:TemplateField  HeaderStyle-BackColor="#2b8dbc">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnLinkName" runat="server" CommandName="lnkbtnLinkName" Text='<%# Bind("LinkName") %>'></asp:LinkButton>
                                        </ItemTemplate>

<HeaderStyle BackColor="#2B8DBC"></HeaderStyle>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Url"  HeaderStyle-BackColor="#2b8dbc" >
<HeaderStyle BackColor="#2B8DBC"></HeaderStyle>
                                    </asp:BoundField>
                                    <asp:BoundField DataField="LanguageCode"  HeaderStyle-BackColor="#2b8dbc" 
                                        Visible="False" >
<HeaderStyle BackColor="#2B8DBC"></HeaderStyle>
                                    </asp:BoundField>
                                    <asp:TemplateField  HeaderStyle-BackColor="#2b8dbc">
                                        <ItemTemplate>
                                            <asp:Label ID="lblActive" runat="server" Text='<%# Bind("IsDeleted") %>'></asp:Label>
                                        </ItemTemplate>

<HeaderStyle BackColor="#2B8DBC"></HeaderStyle>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-BackColor="#2b8dbc">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnDelete" runat="server" CommandName="imgbtnDelete" ToolTip="Delete Link"
                                                Text="Delete"></asp:LinkButton>
                                            &nbsp;&nbsp;&nbsp;&nbsp;
                                            <asp:LinkButton ID="lnkbtnActivate" runat="server" CommandName="imgbtnActivate" ToolTip="Activate Link"
                                                Text="Activate"></asp:LinkButton>
                                        </ItemTemplate>

<HeaderStyle BackColor="#2B8DBC"></HeaderStyle>
                                    </asp:TemplateField>
                                </Columns>

<FooterStyle CssClass="EPROGridviewFooter"></FooterStyle>

<HeaderStyle CssClass="EPROGridViewHeader"></HeaderStyle>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td width="5%">
                        </td>
                        <td>
                            <asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="btnAdd_Click" Width="76px" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <div id="dvAddEdit" runat="server" visible="false">
                    <asp:Label ID="lblSuccessMessage" runat="server" Visible="false"></asp:Label>
                    <fieldset>
                        <legend><asp:Label ID="spnAddEdit" runat="server"></asp:Label></legend>
                        <table id="tblAddEdit" runat="server" cellpadding="2">
                            <tr>
                                <td class="style2">
                                    <asp:Label ID="lblLinkName" runat="server" Text="Link Name" CssClass="label"></asp:Label>&nbsp;&nbsp;
                                </td>
                                <td style="width:1px">
                                    <span id="Span3" style="color:red;">*</span>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtLinkName" runat="server" CssClass="EPROTextBox" Width="293px"></asp:TextBox>
                                </td>
                            </tr>
                           
                                
                            
                            <tr>
                                <td class="style2">
                                    <asp:Label ID="lblURL" runat="server" Text="URL" CssClass="label"></asp:Label>&nbsp;&nbsp;
                                </td>
                                <td style="width:1px">
                                    <span id="Span1" style="color:red;">*</span>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtURL" runat="server" CssClass="EPROTextBox" Width="293px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr style="display:none">
                                <td class="style2">
                                    <asp:Label ID="lblLanguage" runat="server" Text="Language" CssClass="label"></asp:Label>
                                </td>
                                <td></td>
                                <td>
                                    <asp:DropDownList ID="drpdnlLanguage" runat="server" CssClass="EPRODropDownBox">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="style2">
                                    <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" OnClientClick="return Validate();" />
                                    
                                </td>
                                <td></td>
                                <td>
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                </div>
            </td>
        </tr>
    </table>
    <input type="hidden" id="hdnLinkID" runat="server" />
</asp:Content>
