<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CRFPrintPreview.aspx.cs" Inherits="Acceliant.CRF.CRFPrintPreview" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script language="javascript" src="..\scripts\Common.js" type="text/javascript"></script>
    <script language="javascript" src="..\scripts\CRF.js" type="text/javascript"></script>
    <script type="text/javascript" src="..\Scripts\jquery.min.js"></script>
    <div id="tooltipper" style="display: none" class="tooltip">
    </div>
    <style type="text/css">
        textarea {
                width: 100%!important;
                height: auto!important;
                min-height:5.8em!important;
        }
        .crfTextBox
{
    width:200px;
    height: auto!important;
}

.crfTextBoxModerate
{
    width:300px;
    height: auto!important;
}

.crfTextBoxLarge
{
    width:300px;
    height: auto!important;
}

.crfTextBoxSmall
{
    width:130px;
    height: auto!important;
}

        .pdfGridview {
	word-break: break-word;
    white-space: normal;
    width: 100%!important;
        }

.pdfGridview td{  
white-space: normal!important;
}
        .subjectHeader {
            float: left;
            width: 100%;
            height: 30px;
            background-color: #D3D3D3;
        }

        .pdfLoginCloumn {
            width: 200px!important;
            display:inline-block;
        }
        .pdfTimestampColumn {
            width: 200px!important;
            display:inline-block;
        }
        .pdfNotecolumn {
            width: 100%!important;
            display:inline-block;
        }
    </style>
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
<body style="font-size: <%=strFontsize%> !important;">
    <form id="hfrmCRFPrintOption" runat="server">
        <asp:Label ID="lblSectionJS" runat="server"></asp:Label>
        <table width="100%" cellpadding="0" cellspacing="0" border="0" runat="server" id="tblTrial">
            <tr>
                <td valign="top">
                    <table align="center" width="99%" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td colspan="3">&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td valign="bottom" colspan="3">
                                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td>TrialName: &nbsp;<asp:Label runat="server" ID="lblTrialName"></asp:Label>
                                            &nbsp; &nbsp;
                                        Protocol No: &nbsp;<asp:Label runat="server" ID="lblProtocolNo"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <%if (Convert.ToString(ViewState["CRFOBJECTID"]) == "000")
                          { %>
                        <tr>
                            <td valign="bottom" colspan="3">
                                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td><asp:Label runat="server" ID="lblCrfVersion"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <%} %>
                        <tr style="height: 10px">
                            <td colspan="3">&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3">&nbsp;
                            </td>
                        </tr>
                        <%if (Convert.ToString(ViewState["CRFOBJECTID"]) != "000")
                          { %>

                        <tr valign="top">

                            <td colspan="3" class="subheader dyn-color">
                                <table style="width: 100%" cellpadding="2" cellspacing="0" border="0">
                                    <tr>
                                        <td valign="top" style="width: 35%">
                                            <asp:Label ID="lblSubjectID" runat="server" SkinID="DashboardText"></asp:Label>
                                        </td>

                                        <td class="tdnowrap" style="width: 15%">
                                            <asp:Label ID="lblClinicalName" runat="server" SkinID="DashboardText"></asp:Label>
                                        </td>
                                        <td class="tdnowrap" style="width: 20%">
                                            <asp:Label ID="lblDBClinicalName" runat="server" SkinID="DashboardText"></asp:Label>
                                        </td>
                                        <td class="tdnowrap" style="width: 15%">
                                            <asp:Label ID="lblInitials" runat="server" SkinID="DashboardText"></asp:Label>
                                        </td>
                                        <td class="tdnowrap" style="width: 15%">
                                            <asp:Label ID="lblDBInitial" runat="server" SkinID="DashboardText"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>

                        </tr>
                        <tr>
                            <td colspan="3">
                                <table cellpadding="2" cellspacing="2" width="100%" border="0">
                                    <tr>
                                        <td style="width: 99%">
                                            <asp:Label ID="lblOptionsSeleted" runat="server" SkinID="FieldBoldText"></asp:Label>&nbsp;<asp:Label
                                                ID="lblSelectedOption" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                        <%} %>
                        <tr>
                            <td colspan="3">&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3">
                                <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                    <tr>
                                        <td style="width: 2%">&nbsp;
                                        </td>
                                        <td style="width: 100%">
                                            <asp:Label ID="lblSubjectLevelNotes" runat="server" SkinID="FieldBoldText"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3">
                                <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                         <td style="width: 2%">&nbsp;
                                        </td>
                                        <td style="width: 100%">
                                            <asp:GridView ID="dbgSubjectNotes" runat="server" SkinID="RegularGridView" 
                                                OnRowDataBound="dbgSubjectNotes_RowDataBound">
                                                <Columns>
                                                    <asp:TemplateField ControlStyle-CssClass="pdfLoginCloumn">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblUserName" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ControlStyle-CssClass="pdfTimestampColumn">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblPostedOn" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField ControlStyle-CssClass="pdfNotecolumn">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblNotes" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3">&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3">
                                <table cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td style="width: 2%">&nbsp;
                                        </td>
                                        <td>
                                            <asp:Panel ID="pnlEntireContent" runat="server">
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <asp:Panel ID="pnlSectionDetailsHide" runat="server" Visible="False">
                        <tr>
                            <td colspan="3">
                                <table cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td style="width: 2%">&nbsp;
                                        </td>
                                        <td>
                                            <asp:Panel ID="pnlSectionDetails" runat="server">
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                            </asp:Panel>
                            <asp:Panel ID="pnlAuditTrailHide" runat="server" Visible="False">
                        <tr>
                            <td colspan="3">&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3">
                                <table cellpadding="2" cellspacing="2" border="0">
                                    <tr>
                                        <td style="width: 1%">&nbsp;
                                        </td>
                                        <td style="width: 99%">
                                            <asp:GridView ID="dbgAuditTrail" runat="server" SkinID="RegularGridView"
                                                ShowHeaderWhenEmpty="True" OnRowDataBound="dbgAuditTrail_RowDataBound">
                                                <Columns>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblUserName" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTimeStamp" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDeviceType" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblVersionID" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblVisitName" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSectionLabel" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblFieldName" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblOldValue" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblValue" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle ForeColor="Red" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDescription" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblComments" runat="server"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                                </asp:Panel>
                        <asp:Panel ID="pnlEsignDetailsHide" runat="server" Visible="False">
                        <tr>
                            <td colspan="3">&nbsp;</td>
                        </tr>
                        <tr>
                            <td colspan="3">
                                <table cellpadding="0" cellspacing="0" border="0" width="100%" style="page-break-inside: avoid;">
                                    <tr>
                                        <td style="width: 2%">&nbsp;
                                        </td>
                                        <td>
                                            <asp:Panel ID="pnlEsignDetails" runat="server">
                                            </asp:Panel>
                                        </td>
                                        <td style="width: 2%">&nbsp;
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                            </asp:Panel>
                    </table>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
