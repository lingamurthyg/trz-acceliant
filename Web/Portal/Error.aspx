<%@ Page Language="C#" MasterPageFile="~/MasterFiles/Main.Master" AutoEventWireup="true" CodeBehind="Error.aspx.cs" Inherits="Acceliant.Portal.Error" %>
<asp:Content ID="HomeContent" ContentPlaceHolderID="cphMain" runat="server">
      <table width="100%" border="0"  cellspacing="0" cellpadding="0" style="height:490px">
        <tr>
            <td>
                <table width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td valign="top">
                             <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr class="box_header">
                                   <td valign="middle">&nbsp;<b><asp:Label ID="lblErrorOcurred" SkinID="DashboardText" runat="server"></asp:Label></b></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr><td>&nbsp;</td></tr>
                    <tr><td>&nbsp;</td></tr>
                    <tr>
                        <td valign="top" style="height:490px">
                            <table width="80%" align="center" cellpadding="0" cellspacing="10" border="0">
                                <tr>
                                    <td valign="top">
                                        <table width="100%" cellpadding="2" cellspacing="2" align="center">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblMessage" runat="server" SkinID="FieldText"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center">
                                                    <asp:Label ID="lblErrorMessage" SkinID="FieldText" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                              <td align="center">
                                                    <asp:Label ID="lblCustomerCareInfo" SkinID="FieldText" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
      </table>
</asp:Content>