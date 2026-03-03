<%@ Page Title="" Language="C#" MasterPageFile="Document.Master" AutoEventWireup="true"
    CodeBehind="CheckOut.aspx.cs" Inherits="Acceliant.Documents.CheckOut" %>

<asp:Content ID="CheckOut" ContentPlaceHolderID="cphAdmin" runat="server">
<script type="text/javascript" language="javascript">
    function DownloadFile() {
        var _objPath;
        _objPath = document.getElementById('<%=hinhFilePath.ClientID%>').value;
        window.open('../DownloadFile.aspx?FilePath=' + _objPath, 'DownloadWindow', 'width=530,height=450,scrollbars,resizable');
        window.location.href = "MasterContent.aspx?SiteID=0";
        return;
    }
</script>
    <table width="100%" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td valign="top">
                <table align="center" width="97%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom"><br /></td>
                    </tr>
                    <tr>
                        <td valign="bottom">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                      <%--  <img src="../images/checkout.png" style="width: 20px; height: 20px;" />--%>
                                         <img src="../images/AddPageIcon1.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td style="width: 80%" valign="bottom">
                                        &nbsp;&nbsp;<asp:Label ID="lblHeader" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td align="right" style="width: 19%">
                            <asp:Label ID="lblMsgMandatory" runat="server" SkinID="MandatoryText"></asp:Label>
                        </td>
                    </tr>
                    <tr style="height:10px;">
                    <td>
                    </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top">
                            <span>
                                <asp:ValidationSummary ID="vsumCreateFolder" runat="server" CssClass="mandatory" />
                            </span>
                        </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top">
                            <span>
                                <asp:Label ID="lblErrorMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td colspan="3" height="100px" valign="top">
                                        <table style="width: 60%" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td>
                                                    <table style="width: 98%; height: 100px" cellspacing="0" cellpadding="0" border="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblCheckOutDocumentName" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                <table class="userdetails_content" style="width: 100%; height: 80px" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top">
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="height: 5px;">
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 1%">
                                                                                        &nbsp;
                                                                                    </td>
                                                                                    <td style="height: 25px" align="left">
                                                                                        <asp:label id="lblClick" runat="server" skinid="FieldText"></asp:label>&nbsp;
                                                                                        <asp:label id="lblConfirmCheckOut" runat="server" class="fontboldblack"></asp:label>
                                                                                        <asp:label id="lblConfirm" runat="server" skinid="FieldText"></asp:label>
                                                                                    </td>
                                                                                    <td style="width: 1%">
                                                                                        &nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                <td style="width: 1%">
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td style="height: 25px" align="left">
                                                                                    &nbsp;<asp:label id="lblClickC" runat="server" skinid="FieldText"></asp:label>
                                                                                    &nbsp;<asp:label id="lblClickCancel" runat="server" class="fontboldblack"></asp:label>
                                                                                    &nbsp;
                                                                                    <asp:label id="lblCancelCont" runat="server" skinid="FieldText"></asp:label>
                                                                                    &nbsp;
                                                                                </td>
                                                                                <td style="width: 1%">
                                                                                    &nbsp;
                                                                                </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="height: 5px;">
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
                                <tr style="height: 20px;" valign="top">
                                    <td valign="top" align="left">
                                        <table width="10%" cellpadding="2" cellspacing="0" border="0">
                                            <tr valign="top">
                                                <td valign="top">
                                                     <asp:button id="cmdConfirmCheckOut" runat="server" onclick="cmdConfirmCheckOut_Click" />
                                                </td>
                                                <td valign="top">
                                                   <asp:button id="cmdCancel" runat="server" causesvalidation="False" onclick="cmdCancel_Click" />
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
    <asp:hiddenfield id="hinhErrorMesg" runat="server" />
    <asp:hiddenfield id="hinhFilePath" runat="server" />
</asp:Content>
