<%@ Page Language="C#" MasterPageFile="MobilePage.master" AutoEventWireup="true" CodeBehind="Error.aspx.cs" Inherits="Acceliant.EPRO.Mobile.Error" %>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
      <table width="100%" border="0"  cellspacing="0" cellpadding="0" style="height:490px">
        <tr>
            <td>
                <table width="100%" cellpadding="0" cellspacing="0" class="TableBorder">
                    <tr>
                        <td class="leftTableHeaderTop" valign="top">
                             <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr style="height:28px; background-image:url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);" valign="middle">
                                    <td valign="bottom" align="left" style="width:2%">&nbsp;<img alt="" height="25px" src="../Images/error.png"/></td>
                                    <td valign="middle">&nbsp;<b><asp:Label ID="lblErrorOcurred" runat="server"></asp:Label></b></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr><td>&nbsp;</td></tr>
                    <tr><td>&nbsp;</td></tr>
                    <tr>
                        <td valign="top" class="PageText" style="height:490px">
                            <table width="80%" align="center" cellpadding="0" cellspacing="10" border="0">
                                <tr>
                                    <td valign="top">
                                        <table width="100%" cellpadding="2" cellspacing="2" class="TableContent" align="center" style="border-radius:5px">
                                            <tr class="ContentHeader">
                                                <td>
                                                    <asp:Label ID="lblMessage" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr class="RowColor1">
                                                <td align="center">
                                                    <asp:Label ID="lblErrorMessage" CssClass="ErrorMessage" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                              <td align="center">
                                                    <asp:Label ID="lblCustomerCareInfo" CssClass="CustomerCareInfo" runat="server"></asp:Label>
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