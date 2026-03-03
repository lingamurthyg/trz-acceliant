<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MatchSDTMCodeValue.aspx.cs" Inherits="Acceliant.SDTM.MatchSDTMCodeValue" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<script language="javascript" type="text/javascript">
    function ShowStatus() {
        var hinhMappedStatusId = document.getElementById('hinhMappedStatusId').value;
        objtxtField = parent.document.getElementById(hinhMappedStatusId);
        var hinhbStatus = document.getElementById('hinhbStatus').value;
        if (hinhbStatus == "true") {
            objtxtField.innerText = "Mapped";
            objtxtField.style.color = "green";
        }
        else {
            objtxtField.innerText = "Not Mapped";
            objtxtField.style.color = "red";
        }
    }
</script>
<body style="margin-top: 2px; margin-bottom: 2px; margin-left: 2px; margin-right: 2px"
    onload="javascript:ShowStatus();">
    <form id="hfrmMatchSDTMCodeValue" runat="server">
        <div>
            <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                border="0">
                <tr>
                    <td class="subheader dyn-color" align="right">
                        <table cellpadding="2" cellspacing="2">
                            <tr>
                                <td>
                                    <asp:Button ID="cmdUpdate" runat="server" OnClick="cmdUpdate_Click" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr style="height: 3px;">
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td>
                                    <asp:Label ID="lblCodeValTitle" runat="server" SkinID="HeaderText"></asp:Label>
                                </td>
                                <td>&nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>

                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="dbgGridDataList" runat="server" SkinID="RegularGridView" Width="100%"
                            AllowSorting="True"
                            OnRowDataBound="dbgGridDataList_RowDataBound" ShowHeaderWhenEmpty="True">
                            <Columns>
                                <asp:TemplateField SortExpression="TrialCodeListValue">
                                    <HeaderTemplate>
                                        <table cellspacing="4" border="0">
                                            <tr>
                                                <td>&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblTrialCodeListValueHeader" runat="server" ForeColor="White"> </asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        &nbsp;&nbsp;<asp:Label ID="lblTrialCodeListValue" runat="server" Style="color: red;"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="10%" />
                                </asp:TemplateField>
                                <asp:TemplateField SortExpression="SDTMCodeListValue">
                                    <HeaderTemplate>
                                        <table cellspacing="4" border="0">
                                            <tr>
                                                <td>&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblSDTMCodeListValueHeader" runat="server" ForeColor="White"> </asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlSDTMCodeListValue" runat="server" />
                                        <asp:HiddenField ID="hinhSDTMCodeListValue" runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle Width="10%" />
                                </asp:TemplateField>                                
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
            <asp:HiddenField ID="hinhMappedStatusId" runat="server" />
            <asp:HiddenField ID="hinhbStatus" runat="server" />
        </div>
    </form>
</body>
</html>
