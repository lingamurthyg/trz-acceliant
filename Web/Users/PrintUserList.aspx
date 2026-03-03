<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrintUserList.aspx.cs" Inherits="Users.PrintUserList" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
<script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
<script language="javascript" type="text/javascript">
    function fnPrint() {
        window.print();
        return false;
    }
    function fnClose() {
        //window.close();
        ClosePopup();
        return false;
    }
</script>
</head>
<body style="margin-top:2px;margin-bottom:2px;margin-left:2px; margin-right:2px">
    <form id="frmPrintUserList" runat="server">
    <table border="0" cellspacing="0" cellpadding="2" width="100%" class="TableBorder">
        <tr style="height: 28px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);" valign="middle">
            <td colspan="2">
                <table width="100%" cellpadding="3" cellspacing="0" border="0">
                    <tr>
                        <td valign="middle" class="ImageColumnWidth">
                            &nbsp;<img style="vertical-align: bottom" alt="" height="20px" src="../Images/lnb_users_n.png" />
                        </td>
                        <td valign="middle" align="left" style="width:97%" class="RightTableHeaderTop">
                            <asp:Label ID="lblUserListHeading" runat="server" SkinID="HeaderText"></asp:Label>
                           &nbsp;<asp:Label ID="lblUsersFound" runat="server" SkinID="SubHeaderText"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <%if (blnShowSearch)
          {%>
        <tr style="height: 28px;" valign="middle">
            <td colspan="2">
                <asp:Label ID="lblSearchInfo" runat="server" SkinID="HeaderText"></asp:Label>
            </td>
        </tr>
        <%} %>
        <tr style="height: 28px;" valign="middle">
            <td class="FilterTableBgColor"  colspan="2">
                <table border="0" cellspacing="0" cellpadding="2" width="20%">
                    <tr>
                        <td>
                            <asp:Button ID="cmdPrint" runat="server" />
                        </td>
                        <td>
                            <asp:Button ID="cmdClose" runat="server" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr valign="top">
            <td  colspan="2">
                <asp:GridView ID="dbgUserList" runat="server" Width="100%" SkinID="RegularGridView" 
                    OnRowDataBound="dbgUserList_RowDataBound"  ShowHeaderWhenEmpty="True">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblUserName" runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="20%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblRole" runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="20%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblSites" runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="25%" />
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Label ID="lblStatus" runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle Width="12%" />
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
