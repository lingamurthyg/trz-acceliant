<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="WUCCustomPaging.ascx.cs" Inherits="Acceliant.AcceliantMaster.UserControls.ctlCustomPaging" %>
        <table cellpadding="0" cellspacing="2">
            <tr>
                <td>
                    <asp:Label ID="lblPages" runat="server" Text="Pages:" Visible="false" SkinId="PaginationText"></asp:Label></td>
                <td valign="bottom"><asp:DropDownList ID="ddlPageSet" runat="server" AutoPostBack="True" 
                        onselectedindexchanged="ddlPageSet_SelectedIndexChanged" SkinID="PageDropDown"></asp:DropDownList></td>
                <td><asp:LinkButton ID="lbtn1" runat="server" onclick="lbtn_Click" SkinID="PaginationLink"></asp:LinkButton></td>
                <td><asp:LinkButton ID="lbtn2" runat="server" onclick="lbtn_Click" SkinID="PaginationLink"></asp:LinkButton></td>
                <td><asp:LinkButton ID="lbtn3" runat="server" onclick="lbtn_Click" SkinID="PaginationLink"></asp:LinkButton></td>
                <td><asp:LinkButton ID="lbtn4" runat="server" onclick="lbtn_Click" SkinID="PaginationLink"></asp:LinkButton></td>
                <td><asp:LinkButton ID="lbtn5" runat="server" onclick="lbtn_Click" SkinID="PaginationLink"></asp:LinkButton></td>
                <td><asp:LinkButton ID="lbtn6" runat="server" onclick="lbtn_Click" SkinID="PaginationLink"></asp:LinkButton></td>
                <td><asp:LinkButton ID="lbtn7" runat="server" onclick="lbtn_Click" SkinID="PaginationLink"></asp:LinkButton></td>
                <td><asp:LinkButton ID="lbtn8" runat="server" onclick="lbtn_Click" SkinID="PaginationLink"></asp:LinkButton></td>
                <td><asp:LinkButton ID="lbtn9" runat="server" onclick="lbtn_Click" SkinID="PaginationLink"></asp:LinkButton></td>
                <td><asp:LinkButton ID="lbtn10" runat="server" onclick="lbtn_Click" SkinID="PaginationLink"></asp:LinkButton></td>
                <td><asp:LinkButton ID="lbtnPrev" runat="server" onclick="lbtnPrev_Click" SkinID="PaginationLink"></asp:LinkButton></td>
                <td><asp:Label ID="lblSep" runat="server" Text="|" Visible="false"></asp:Label></td>
                <td><asp:LinkButton ID="lbtnNext" runat="server" onclick="lbtnNext_Click" SkinID="PaginationLink"></asp:LinkButton></td>
            </tr>
        </table>