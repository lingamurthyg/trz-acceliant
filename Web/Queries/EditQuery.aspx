<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditQuery.aspx.cs" Inherits="Acceliant.Queries.EditQuery" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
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
<script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
<script language="javascript" type="text/javascript">
    function fnClose() {
        ClosePopup();
        return false;
    }
    function ClientValidationDescription(val, args) {
        var errorMessage = document.getElementById('hinhDescriptionErrMsg').value;
        var objComments = '';
        var objComments = document.getElementById('txtDescription');
        if (args.Value.length == 0) {
            val.errormessage = errorMessage;
            objComments.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        else {
            args.IsValid = true;
            objComments.className = 'textBox';
        }
        return;
    }
</script>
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

<body style="margin-top:2px;margin-bottom:2px;margin-left:2px; margin-right:2px">
    <form id="frmGlobalUpdateDetail" runat="server">
    <table width="100%" cellpadding="0" cellspacing="0" style="height: 510px;">
        <tr>
            <td>
                <table align="center" width="97%" cellpadding="0" cellspacing="0" style="height: 510px;">
                    <tr>
                        <td valign="middle" align="left" style="width: 100%" colspan="4">
                            <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="bottom">
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="bottom">
                                        <table cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                                    <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                                </td>
                                                <td style="width: 80%" valign="bottom">
                                                    &nbsp;&nbsp;<asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td align="right" style="width: 19%">
                                        <asp:Label ID="lblMsgMandatory" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 5px;" valign="top">
                        <td>
                        </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top" align="center">
                        <table style="width: 100%" cellspacing="0" cellpadding="0" border="0">
                        <tr>
                        <td align="left">
                            <span>
                                <asp:ValidationSummary ID="vsumGlobalUpdate" runat="server" CssClass="mandatory" />
                            </span>
                            </td>
                            </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td colspan="3" height="180px" valign="top">
                                        <table style="width: 100%" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td>
                                                    <table style="width: 100%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblSubHeading" SkinID="DashboardText" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 3px">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table class="userdetails_content" style="width: 100%; height: 180px" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top">
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="height: 5px;">
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <table border="0" cellspacing="0" cellpadding="2" width="100%">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:GridView ID="dbgFieldList" runat="server" Width="100%" SkinID="RegularGridView"
                                                                                                        OnRowDataBound="dbgFieldList_RowDataBound" ShowHeaderWhenEmpty="True">
                                                                                                        <Columns>
                                                                                                            <asp:TemplateField>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:Label ID="lblFields" runat="server"></asp:Label>
                                                                                                                </ItemTemplate>
                                                                                                                <HeaderStyle Width="30%" />
                                                                                                            </asp:TemplateField>
                                                                                                            <asp:TemplateField>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:Label ID="lblOriginalValue" runat="server"></asp:Label>
                                                                                                                </ItemTemplate>
                                                                                                                <HeaderStyle Width="30%" />
                                                                                                            </asp:TemplateField>
                                                                                                            <asp:TemplateField>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:Label ID="lblNewValue" runat="server"></asp:Label>
                                                                                                                </ItemTemplate>
                                                                                                                <HeaderStyle Width="40%" />
                                                                                                            </asp:TemplateField>
                                                                                                        </Columns>
                                                                                                    </asp:GridView>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <table border="0" cellspacing="0" cellpadding="2" width="100%">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblDescription" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:HiddenField ID="hinhDescriptionErrMsg" runat="server" />
                                                                                                    <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" Width="50%"></asp:TextBox>
                                                                                                    <asp:CustomValidator ID="vcstDescription" runat="server" ClientValidationFunction="ClientValidationDescription"
                                                                                                        ControlToValidate="txtDescription" CssClass="mandatory" ValidateEmptyText="True"
                                                                                                        Display="Dynamic" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td align="left">
                                                                                                    <table border="0" cellspacing="0" cellpadding="2" width="10%">
                                                                                                    <tr>
                                                                                                    <td valign="top">
                                                                                                        <asp:Button ID="cmdSubmit" runat="server" OnClick="cmdSubmit_Click" />&nbsp;
                                                                                                    </td>
                                                                                                    <td valign="top">
                                                                                                        <asp:Button ID="cmdCancel" runat="server" CausesValidation="False" onclick="cmdCancel_Click" />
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
                                                                                            <table border="0" cellspacing="0" cellpadding="2" width="100%">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblAuditTrial" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                                                    </td>
                                                                                </tr>
                                                                                 </table>           
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <table border="0" cellspacing="0" cellpadding="2" width="100%">
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:GridView ID="dbgAuditTrial" runat="server" Width="100%" SkinID="RegularGridView"
                                                                                                        OnRowDataBound="dbgAuditTrial_RowDataBound" ShowHeaderWhenEmpty="True">
                                                                                                        <Columns>
                                                                                                            <asp:TemplateField>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:Label ID="lblUserName" runat="server"></asp:Label>
                                                                                                                </ItemTemplate>
                                                                                                                <HeaderStyle Width="20%" />
                                                                                                            </asp:TemplateField>
                                                                                                            <asp:TemplateField>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:Label ID="lblAction" runat="server"></asp:Label>
                                                                                                                </ItemTemplate>
                                                                                                                <HeaderStyle Width="20%" />
                                                                                                            </asp:TemplateField>
                                                                                                            <asp:TemplateField>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:Label ID="lblDateTime" runat="server"></asp:Label>
                                                                                                                </ItemTemplate>
                                                                                                                <HeaderStyle Width="25%" />
                                                                                                            </asp:TemplateField>
                                                                                                            <asp:TemplateField>
                                                                                                                <ItemTemplate>
                                                                                                                    <asp:Label ID="lblComment" runat="server"></asp:Label>
                                                                                                                </ItemTemplate>
                                                                                                                <HeaderStyle Width="12%" />
                                                                                                            </asp:TemplateField>
                                                                                                        </Columns>
                                                                                                    </asp:GridView>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr style="height: 10px;" valign="top">
                                                                                    <td>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="box_footer">
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="height: 10px;" valign="top">
                                    <td>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    </form>
</body>
</html>
