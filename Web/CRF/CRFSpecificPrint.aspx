<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CRFPrint.aspx.cs" Inherits="Acceliant.CRF.CRFSpecificPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style type="text/css">
        .boxheader {
            height: 20px;
            width: 100%;
            background: #333333;
            border: thin solid;
            color: #d5d5d5;
            border-top-left-radius: 5px;
            border-top-right-radius: 5px;
        }
    </style>
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
</head>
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
<body>
    <form id="hfrmCRFPrint" runat="server">
        <table width="100%" cellpadding="0" cellspacing="0" border="0">
            <tr>
                <td valign="top">
                    <table align="center" width="97%" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td valign="bottom">
                                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="pageImage dyn-color" style="width: 1%">
                                            <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                        </td>
                                        <td style="width: 99%" valign="bottom">&nbsp;&nbsp;<asp:Label ID="lblPrintCRFOption" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td align="right" style="width: 19%" colspan="2">&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <asp:Panel ID="pnlNoDefinition" runat="server">
                                <td>
                                    <table cellpadding="5" cellspacing="2" width="100%" border="0">
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblNoDefinitionFound" runat="server" SkinID="FieldBoldText"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </asp:Panel>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <asp:Panel ID="pnlTemplates" runat="server">
                            <tr style="height: 15px">
                                <td>&nbsp;&nbsp;<asp:Button ID="cmdPrint" runat="server" OnClick="cmdPrint_Click" />&nbsp;<asp:Button
                                    ID="cmdCancel" runat="server" />
                                </td>
                            </tr>
                            <tr style="height: 10px">
                                <td>&nbsp;
                                </td>
                            </tr>
                            <tr style="height: 10px">
                                <td>&nbsp;&nbsp;<asp:Label ID="lblSubjectID" runat="server" SkinID="FieldText"></asp:Label>
                                </td>
                            </tr>
                            <tr style="height: 10px">
                                <td>&nbsp;&nbsp;<asp:Label ID="lblErrorMsg" runat="server" SkinID="Mandatory"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="left">
                                    <table cellpadding="4" cellspacing="2" width="100%" border="0">
                                        <tr>
                                            <td>
                                                <table style="width: 60%" cellpadding="1" cellspacing="1" border="0">
                                                    <tr class="ContentHeader" style="height: 15px">
                                                        <td style="width: 10%" class="boxheader">
                                                            <asp:Label ID="lblClinicalName" runat="server" SkinID="DashboardText"></asp:Label>
                                                        </td>
                                                        <td style="width: 10%" class="boxheader">
                                                            <asp:Label ID="lblInitials" runat="server" SkinID="DashboardText"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td style="width: 10%">&nbsp;&nbsp;
                                                            <asp:Label ID="lblDBClinicalName" runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>
                                                        <td style="width: 10%">&nbsp;&nbsp;
                                                            <asp:Label ID="lblDBInitial" runat="server" SkinID="FieldText"></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="left">
                                    <table cellpadding="4" cellspacing="2" width="100%" border="0">
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblAvailableTemplates" runat="server" SkinID="Legend"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:DropDownList ID="cboTemplates" runat="server" OnSelectedIndexChanged="cboTemplates_SelectedIndexChanged"
                                                    AutoPostBack="True">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblFilterOptional" runat="server" SkinID="FieldText"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <table cellpadding="0" style="margin-top: 1px;" width="700px" cellspacing="0" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:GridView ID="dbgReportFilter" runat="server" SkinID="RegularGridView" Width="100%"
                                                                EmptyDataRowStyle-CssClass="SearchMsg" OnRowDataBound="dbgReportFilter_RowDataBound"
                                                                ShowHeader="False">
                                                                <Columns>
                                                                    <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblField" runat="server"></asp:Label>
                                                                        </ItemTemplate>
                                                                        <HeaderStyle Width="25%" HorizontalAlign="Left" CssClass="ContentHeader" />
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtFilter" Width="250" runat="server"></asp:TextBox><asp:HiddenField
                                                                                ID="hinhParameterID" runat="server" />
                                                                        </ItemTemplate>
                                                                        <HeaderStyle Width="45%" HorizontalAlign="Left" CssClass="ContentHeader" />
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                            <asp:DropDownList ID="cboDataType" runat="server">
                                                                            </asp:DropDownList>
                                                                        </ItemTemplate>
                                                                        <HeaderStyle Width="10%" HorizontalAlign="Left" CssClass="ContentHeader" />
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                            <asp:DropDownList ID="cboOperator" runat="server">
                                                                            </asp:DropDownList>
                                                                        </ItemTemplate>
                                                                        <HeaderStyle Width="10%" HorizontalAlign="Left" CssClass="ContentHeader" />
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblValue" runat="server" Text="Label"></asp:Label>
                                                                        </ItemTemplate>
                                                                        <HeaderStyle Width="4%" HorizontalAlign="Left" CssClass="ContentHeader" />
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField>
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="txtValue" Width="150" runat="server"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                        <HeaderStyle Width="25%" HorizontalAlign="Left" CssClass="ContentHeader" />
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                                <FooterStyle BorderStyle="None" />
                                                                <RowStyle CssClass="RowColor1" />
                                                            </asp:GridView>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </asp:Panel>
                    </table>
                </td>
            </tr>
         
            <tr>
                <td style="height: 376px; width: 100%">&nbsp;<asp:PlaceHolder ID="plcHolder" runat="server"></asp:PlaceHolder>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
