<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ADUserList.aspx.cs" Inherits="Acceliant.Users.ADUserList" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
</head>
 <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            /*dialogue box center align code*/
            jQuery.fn.center = function () {

                this.css("position", "absolute");
                this.css("top", Math.max(0, (($(window).height() - $(this).outerHeight()) / 2) + $(window).scrollTop()) + "px");
                this.css("left", Math.max(0, (($(window).width() - $(this).outerWidth()) / 2) + $(window).scrollLeft()) + "px");
                return this;
            }
            $(".dyn-color").css("background-color", "<%=strColor%>");
            $(".dyn-fore-color").css("color", "<%=strColor%>");
        });
    </script>
<script type="text/javascript" language="javascript" src="../Scripts/Common.js"></script>
<script type="text/javascript" language="javascript">

    function CheckOtherIsCheckedByGVID(spanChk) {
        var CurrentRdbID = spanChk.id;
        var Chk = spanChk;
        Parent = document.getElementById("<%=dbgADUserList.ClientID%>");
        var items = Parent.getElementsByTagName('input');
        for (i = 0; i < items.length; i++) {
            if (items[i].id != CurrentRdbID && items[i].type == "radio") {
                if (items[i].checked) {
                    items[i].checked = false;
                }
            }
        }
    }
    function fnAddUser(userDet) {
        var strDet = userDet.split('|');
        var ctlIDFirstName = document.getElementById("hinhFirstName").value;
        parent.document.getElementById(ctlIDFirstName).value = strDet[1];
        parent.document.getElementById(ctlIDFirstName).readOnly = true;

        var ctlIDLastName = document.getElementById("hinhLastName").value;
        parent.document.getElementById(ctlIDLastName).value = strDet[2];
        parent.document.getElementById(ctlIDLastName).readOnly = true;

        var ctlIDLogin = document.getElementById("hinhLoginId").value;
        parent.document.getElementById(ctlIDLogin).value = strDet[0];
        parent.document.getElementById(ctlIDLogin).readOnly = true;

        var ctlIDEmail = document.getElementById("hinhEmailId").value;
        parent.document.getElementById(ctlIDEmail).value = strDet[3];
        parent.document.getElementById(ctlIDEmail).readOnly = true;

        var ctlIDPhone = document.getElementById("hinhPhone").value;
        parent.document.getElementById(ctlIDPhone).value = strDet[4];

        var ctlIDFax = document.getElementById("hinhFax").value;
        parent.document.getElementById(ctlIDFax).value = strDet[5];

        var ctlIDPassword = document.getElementById("hinhPassword").value.split('|');
        parent.document.getElementById(ctlIDPassword[0]).style.display = 'none';
        parent.document.getElementById(ctlIDPassword[1]).style.display = 'none';
        parent.document.getElementById(ctlIDPassword[2]).style.display = 'none';
        parent.document.getElementById(ctlIDPassword[2]).value = strDet[1] + '12345678';
        parent.document.getElementById(ctlIDPassword[2]).readOnly = true;

        var ctlIDConPwd = document.getElementById("hinhConfPwd").value.split('|');
        parent.document.getElementById(ctlIDConPwd[0]).style.display = 'none';
        parent.document.getElementById(ctlIDConPwd[1]).style.display = 'none';
        parent.document.getElementById(ctlIDConPwd[2]).style.display = 'none';
        parent.document.getElementById(ctlIDConPwd[2]).value = strDet[1] + '12345678';
        parent.document.getElementById(ctlIDConPwd[2]).readOnly = true;

        var ctlIDUserType = document.getElementById("hinhUserType").value;
        parent.document.getElementById(ctlIDUserType).value = "1";

        ClosePopup();
        return true;
    }

</script>
<body style="margin-top: 2px; margin-bottom: 2px; margin-left: 2px; margin-right: 2px">
    <form id="frmSelectOperations" runat="server">
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 30px;">
            <td>
                &nbsp;
            </td>
        </tr>
        <tr style="height: 28px;" valign="middle">
            <td class="RightTableHeaderTop" valign="top" colspan="2">
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" class="tdnowrap">
                                        <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;" class="tdnowrap">
                                        <asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                        <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="lblSearchMsg" runat="server"></asp:Label>
            </td>
        </tr>
        <tr style="height: 28px;" valign="middle">
            <td class="FilterTableBgColor" valign="top" colspan="2">
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border" border="0">
                    <tr>
                        <td class="subheader dyn-color" align="right">
                            <table cellpadding="2" cellspacing="2">
                                <tr>
                                    <td>
                                        <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdClose" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 3px;">
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <table width="100%" cellpadding="2" cellspacing="1" align="center">
                                <tr>
                                    <td>
                                        <asp:GridView ID="dbgADUserList" runat="server" SkinID="RegularGridView" Width="100%"
                                            OnRowDataBound="dbgADUserList_RowDataBound" ShowHeaderWhenEmpty="True" AutoGenerateColumns="False">
                                            <AlternatingRowStyle CssClass="RowColor2" />
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:RadioButton ID="rbUserId" GroupName="radUser" runat="server" onclick="javascript:CheckOtherIsCheckedByGVID(this);" />
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="3%" HorizontalAlign="Left" />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtUserName" runat="server" Width="180px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="left" valign="baseline">
                                                                    <asp:Label ID="lblADUserNameHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblADUserName" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="20%" HorizontalAlign="Left" />
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="RowID" HeaderText="RowID" Visible="False" />
                                                <asp:BoundField HeaderText="First Name" DataField="FIRSTNAME">
                                                    <HeaderStyle Width="20%" />
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="Last Name" DataField="LASTNAME">
                                                    <HeaderStyle Width="20%" />
                                                </asp:BoundField>
                                                <asp:BoundField HeaderText="MailID" DataField="MailID"  />
                                                <asp:BoundField HeaderText="Phone" DataField="Phone" Visible="false" />
                                                <asp:BoundField HeaderText="Fax" DataField="Fax" Visible="false" />
                                            </Columns>
                                            <EmptyDataRowStyle CssClass="SearchMsg" />
                                            <FooterStyle BorderStyle="None" />
                                            <HeaderStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td class="NoteText">
                            &nbsp;<asp:Label ID="lblWildcardSearch" runat="server"></asp:Label>
                        </td>
                    </tr>
                   
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhFirstName" runat="server" />
    <asp:HiddenField ID="hinhLastName" runat="server" />
    <asp:HiddenField ID="hinhLoginId" runat="server" />
    <asp:HiddenField ID="hinhEmailId" runat="server" />
    <asp:HiddenField ID="hinhPhone" runat="server" />
    <asp:HiddenField ID="hinhFax" runat="server" />
    <asp:HiddenField ID="hinhPassword" runat="server" />
    <asp:HiddenField ID="hinhConfPwd" runat="server" />
    <asp:HiddenField ID="hinhUserType" runat="server" />
    </form>
</body>
</html>
