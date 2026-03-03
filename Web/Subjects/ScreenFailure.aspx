<%@ Page Title="" Language="C#" MasterPageFile="Subjects.Master" AutoEventWireup="true" CodeBehind="ScreenFailure.aspx.cs" Inherits="Acceliant.Subjects.ScreenFailure" %>
<asp:Content ID="ScreenFailureContent" ContentPlaceHolderID="cphSubjects" runat="server">
    <script type="text/javascript" language="javascript">
        function ClientValidation() {
            var errorMessage = document.getElementById('<%=hinhErrMsg.ClientID%>').value.split('|');
            var objReason = document.getElementById('<%=txtResonValue.ClientID%>');
            var AlertMsg = document.getElementById("<%=hinhAlertMsg.ClientID%>").value;
            var objStatusMsg = document.getElementById("<%=lblStatusMsg.ClientID%>");
            var imgAlert = document.getElementById("<%=imgAlert.ClientID%>");
            var Index = -1;
            var Reason = objReason.value;
            if (Reason.length == 0) {
                objStatusMsg.innerHTML = errorMessage[0];
                objReason.className = 'ValidtionStyle';
                imgAlert.style.display = "block";
                return false;
            }
            else {
                objReason.className = 'textBox';
                objStatusMsg.innerHTML = "";
                imgAlert.style.display = "none";
            }
            var HasQueries = document.getElementById("<%=hinhHasQueries.ClientID%>").value;
            var strStatus = document.getElementById("<%=hinhStatus.ClientID%>").value;
            var strFromPage = document.getElementById("<%=hinhFromPage.ClientID%>").value;
            if (strStatus != "T" && strFromPage == "SubjectList") {
                if (HasQueries == "1") {
                    if (confirm(AlertMsg))
                        return true;
                    else
                        return false;
                }
            }
            else
            if (strStatus == "S") {
                if (HasQueries == "1") {
                    if (confirm(AlertMsg))
                        return true;
                    else
                        return false;
                }
            }
            return true;
        }

</script>
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td valign="bottom" style="width: 99%" align="left">
                                        <asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        <asp:Label ID="lblScreening" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        <asp:Label ID="lblScreeningIDVal" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        <asp:Label ID="lblInitial" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        <asp:Label ID="lblInitialVal" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table width="99%" cellpadding="0" border="0" align="right">
                    <tr>
                        <td style="width: 50%" valign="top">
                            <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td>
                                        &nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr style="height: 10px;">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <table style="width: 45%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="tdnowrap" style="width: 25%" align="left">
                                        <table style="width: 70%" align="left" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblResonHeading" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                <td class="tdnowrap">
                                                    <table class="userdetails_content" style="width: 100%; height: 100px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td class="tdnowrap">
                                                                <table style="width: 100%" cellpadding="5" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td class="tdnowrap">
                                                                            <asp:TextBox ID="txtResonValue" runat="server" TextMode="MultiLine" Rows="5" Width="279px" MaxLength="1024"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhErrMsg" runat="server" />
                                                                        </td>
                                                                        <td>
                                                                            <asp:Image ID="imgAlert" runat="server" />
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
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%" cellpadding="5" cellspacing="1" border="0">
                    <tr>
                        <td style="width: 1%">
                        </td>
                        <td>
                            <asp:Button ID="cmdFail" runat="server" OnClick="cmdFail_Click" />
                            <asp:Button ID="cmdReinstate" runat="server" OnClick="cmdReinstate_Click" />
                            <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr style="height: 3px;">
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center">
                            <asp:GridView ID="dbgAuditList" runat="server" Width="100%" OnRowDataBound="dbgAuditList_RowDataBound"
                                ShowHeaderWhenEmpty="True" SkinID="RegularGridView">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblUser" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblAction" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTimeStamp" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            <asp:Label ID="lblUserTimeZone" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblComments" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="table_footer">
                            </div>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="height: 30px">
            </td>
        </tr>
    </table>
<asp:HiddenField ID="hinhCRFObjectID" runat="server" />
<asp:HiddenField ID="hinhStatus" runat="server" />
<asp:HiddenField ID="hinhVersionID" runat="server" />
<asp:HiddenField ID="hinhAlertMsg" runat="server" />
<asp:HiddenField ID="hinhHasQueries" runat="server" />    
<asp:HiddenField ID="hinhFromPage" runat="server" />
</asp:Content>
