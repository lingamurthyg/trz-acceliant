<%@ Page Title="" Language="C#" MasterPageFile="DSM.Master" AutoEventWireup="true" CodeBehind="DSMDrugDispension.aspx.cs" Inherits="Acceliant.DSM.DrugDispension" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphDSM" runat="server">
    <script language="javascript" src="../Scripts/calendar.js" type="text/javascript"> </script>
    <script type="text/javascript">
        function ShowUnAllocatedContainers() {
            var radiobuttonlist = document.getElementById('<%=rblAsgnContDispensed.ClientID%>');
            var listItems = radiobuttonlist.getElementsByTagName("input");
            for (var i = 0; i < listItems.length; i++) {
                if (listItems[i].checked) {
                    if (listItems[i].value == "TRUE") {
                        document.getElementById('<%=divUnAllContNumsDispensed.ClientID%>').style.display = "none";
                    }
                    else if (listItems[i].value == "FALSE") {
                        document.getElementById('<%=divUnAllContNumsDispensed.ClientID%>').style.display = "";
                    }
            }
        }
        return false;
    }
        function openPopUpWindow(DrugDispensionID, ContainerNum, ContainerId, txtUnAllContNumsDispd) {
        var ContainerIds;
        var ContainerNums;
        var DrugDispensionIDValue;
        var fieldtest;

        ContainerNums = document.getElementById(ContainerNum).value;
        ContainerIds = document.getElementById(ContainerId).value;
        DrugDispensionIDValue = document.getElementById(DrugDispensionID).value;

        fieldtest = '../DSM/DrugContainerPopup.aspx?DrugDispensionID=' + DrugDispensionIDValue + '&ctl=' + txtUnAllContNumsDispd + '&ctlId=' + ContainerId + '&ctlTxt=' +
            ContainerNum + '&ContainerIds=' + ContainerIds + '&ContainerNums=' + ContainerNums + '&FromPage=DrugDispension';
        ShowPopup(720, 400, fieldtest);
        return false;
    }


    </script>


    <table style="width: 97%" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td></td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <table style="width: 97%;" align="center" cellpadding="5" cellspacing="1" border="0">
                    <tr>
                        <td valign="bottom">
                            <table cellpadding="0" cellspacing="0" border="0" style="width: 100%;">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%">
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" alt="" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">&nbsp;<asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;"></td>
                                </tr>
                            </table>
                        </td>
                        <td class="tdnowrap" align="right">
                            <asp:Label ID="lblMandatory" runat="server" SkinID="MandatoryText" Visible="false"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <table width="97%" cellpadding="5" border="0" align="right">
                    <tr>
                        <td style="width: 50%" valign="top">
                            <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td>
                                        <asp:ValidationSummary ID="vsumGroups" runat="server" CssClass="mandatory" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td style="width: 50%" valign="top">
                <table style="width:65%;" align="left" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 100%" align="left">
                                        <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblSubContainerDetails" SkinID="DashboardText" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height: 3px"></td>
                                            </tr>
                                            <tr>
                                                <td class="tdnowrap">
                                                    <table class="userdetails_content" style="width: 100%;" cellspacing="0" valign="top"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td>
                                                                <table style="width: 96%" cellpadding="5" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <%-- <span class="mandatory">*</span> --%>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblSubject" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:DropDownList ID="ddlSubject" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSubject_SelectedIndexChanged"></asp:DropDownList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <%-- <span class="mandatory">*</span> --%>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblVisitName" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:TextBox ID="txtVisitName" runat="server" MaxLength="50" Enabled="false"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <%-- <span class="mandatory">*</span> --%>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblContNumsAllct" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:TextBox ID="txtContNumsAllct" runat="server" Width="208px" TextMode="MultiLine" Enabled="false"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <%-- <span class="mandatory">*</span> --%>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblAsgnContDispensed" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:RadioButtonList ID="rblAsgnContDispensed" runat="server" SkinID="RadioButtonList" RepeatDirection="Horizontal">
                                                                                <asp:ListItem Text="Yes" Value="TRUE" Selected="True"></asp:ListItem>
                                                                                <asp:ListItem Text="No" Value="FALSE"></asp:ListItem>
                                                                            </asp:RadioButtonList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td colspan="3">
                                                                            <div runat="server" id="divUnAllContNumsDispensed" style="display:none">
                                                                                <table width="100%">
                                                                                    <tr>
                                                                                        <td style="width: 1%;"></td>
                                                                                        <td class="tdnowrap" style="width: 28%">
                                                                                            <asp:Label ID="lblUnAllContNumsDispd" runat="server" SkinID="FieldText"></asp:Label>
                                                                                        </td>
                                                                                        <td style="width: 70%">
                                                                                            <asp:TextBox ID="txtUnAllContNumsDispd" runat="server" Width="208px" TextMode="MultiLine" ReadOnly="true"></asp:TextBox>
                                                                                            &nbsp;&nbsp;&nbsp;&nbsp;<asp:Button ID="btnAddContainer" runat="server" Text="Add Container" />
                                                                                            <asp:HiddenField runat="server" ID="hinhSelectContNums" />
                                                                                            <asp:HiddenField runat="server" ID="hinhSelectContIDs" />
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </div>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <%-- <span class="mandatory">*</span> --%>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblDispenseRemarks" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:TextBox ID="txtDispenseRemarks" runat="server" MaxLength="500"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <%-- <span class="mandatory">*</span> --%>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblPartialDispense" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:RadioButtonList ID="rblPartialDispense" runat="server" SkinID="RadioButtonList" RepeatDirection="Horizontal">
                                                                                <asp:ListItem Text="Yes" Value="TRUE" Selected="True"></asp:ListItem>
                                                                                <asp:ListItem Text="No" Value="FALSE"></asp:ListItem>
                                                                            </asp:RadioButtonList>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <%-- <span class="mandatory">*</span> --%>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblPartialRemarks" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:TextBox ID="txtPartialRemarks" runat="server" MaxLength="500"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="box_footer"></td>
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
            <td style="height: 10px"></td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <asp:Button ID="cmdCreate" runat="server" OnClick="cmdCreate_Click" />
                            <asp:Button ID="cmdCancel" runat="server" CausesValidation="False" OnClick="cmdCancel_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td style="height: 50px"></td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhposint" runat="server" />
    <asp:HiddenField ID="hinhDrugDispensionID" runat="server" />
</asp:Content>
