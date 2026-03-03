<%@ Page Title="" Language="C#" MasterPageFile="DSM.Master" AutoEventWireup="true" CodeBehind="DSMDrugDispension.aspx.cs" Inherits="Acceliant.DSM.DrugDispension" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphDSM" runat="server">
    <script language="javascript" src="../Scripts/calendar.js" type="text/javascript"> </script>
    <script type="text/javascript">
        function onlyNos(e, t) {
            try {
                if (window.event) {
                    var charCode = window.event.keyCode;
                }
                else if (e) {
                    var charCode = e.which;
                }
                else { return true; }
                if (charCode != 46 && charCode > 31
              && (charCode < 48 || charCode > 57)) {
                    document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = document.getElementById("<%=hinhposint.ClientID%>").value;
                    return false;
                }
                document.getElementById("<%=lblStatusMsg.ClientID %>").innerHTML = "";
                return true;
            }
            catch (err) {
                alert(err.Description);
            }
        }
        function ShowUnAllocatedContainers() {
            var radiobuttonlist = document.getElementById('<%=rblAsgnContDispensed.ClientID%>');
            var listItems = radiobuttonlist.getElementsByTagName("input");
            for (var i = 0; i < listItems.length; i++) {
                if (listItems[i].checked) {
                    if (listItems[i].value == "TRUE") {

                    }
                    else if (listItems[i].value == "FALSE") {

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
        function CalculateRemaining(status, remaining, remainingvalue) {
            var statusdropdown = document.getElementById(status);
            var remainingtextbox = document.getElementById(remaining);

            if (statusdropdown.options[statusdropdown.selectedIndex].value == "ALLOCATED") {

                remainingtextbox.setAttribute("readonly", "readonly"); remainingtextbox.value = "";

            } else if (statusdropdown.options[statusdropdown.selectedIndex].value == "DISPENSED") {

                remainingtextbox.removeAttribute("readonly"); remainingtextbox.value = remainingvalue;
            }
            else if (statusdropdown.options[statusdropdown.selectedIndex].value == "NOTUSED") {

                remainingtextbox.setAttribute("readonly", "readonly"); remainingtextbox.value = "25";
            }
            else if (statusdropdown.options[statusdropdown.selectedIndex].value == "RETURNED") {

                remainingtextbox.setAttribute("readonly", "readonly"); remainingtextbox.value = remainingvalue;
            }
            SumRemaining();
        }
        function SumRemaining() {
            sum = parseInt(0);
            var remainingtextbox = document.getElementById('<%=txtCapsulesRemaining.ClientID%>');
            var grid = document.getElementById('<%=dbgContainersList.ClientID%>');
            //Get all the control of the type INPUT in the base control.
            if (grid.rows.length > 0) {
                //loop starts from 1. rows[0] points to the header.
                for (i = 1; i < grid.rows.length; i++) {
                    var selectElements = grid.rows[i].getElementsByTagName("select");
                    cel = selectElements[0];
                    var inputElements = grid.rows[i].getElementsByTagName("input");
                    var ctrl = inputElements[1];
                    if (ctrl.value.length > 0 && isFinite(ctrl.value)) {

                        if (cel.selectedIndex == 1) {
                            if (parseInt(ctrl.value) > 24) {
                                ctrl.value = "";
                                alert("Remaining value cannot be greater than  24.Instead choose Not Used!");
                                ctrl.focus();
                                return false;

                            }
                        } else {
                            if (parseInt(ctrl.value) > 25) {
                                ctrl.value = "";
                                alert("Remaining value cannot be greater than  25!");
                                ctrl.focus();
                                return false;
                            }
                        }
                        sum = parseInt(sum) + parseInt(ctrl.value);
                    }

                    remainingtextbox.value = sum;
                }
            }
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
                <table style="width: 65%;" align="left" cellpadding="0" cellspacing="0" border="0">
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
                                                                            <%--<asp:DropDownList ID="ddlSubject" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlSubject_SelectedIndexChanged"></asp:DropDownList>--%>
                                                                            <asp:TextBox ID="txtSubject" runat="server" MaxLength="50" Enabled="false"></asp:TextBox>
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
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblCapsulesNeeded" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:TextBox ID="txtCapsulesNeeded" runat="server" MaxLength="50" onkeypress="return onlyNos(event,this);" Enabled="false"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblCapsulesGiven" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:TextBox ID="txtCapsulesGiven" runat="server" MaxLength="50" onkeypress="return onlyNos(event,this);" Enabled="false"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%"></td>
                                                                        <td class="tdnowrap" style="width: 28%">
                                                                            <asp:Label ID="lblCapsulesRemaining" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:TextBox ID="txtCapsulesRemaining" runat="server" MaxLength="50" onkeypress="return onlyNos(event,this);"></asp:TextBox>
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
                                                                            <asp:RadioButtonList ID="rblAsgnContDispensed" runat="server" Enabled="false" SkinID="RadioButtonList" RepeatDirection="Horizontal">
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
                                                                            <asp:Label ID="lblContNumsDispend" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 70%">
                                                                            <asp:TextBox ID="txtContNumsDispend" runat="server" Width="208px" TextMode="MultiLine" Enabled="false"></asp:TextBox>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;"></td>
                                                                        <td style="width: 1%">
                                                                            <%-- <span class="mandatory">*</span> --%>
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 28%"></td>
                                                                        <td style="width: 70%">
                                                                            <div runat="server" id="divtable">
                                                                                <table cellspacing="0" cellpadding="0" width="250px" border="0">
                                                                                    <tr>
                                                                                        <td>
                                                                                            <asp:GridView ID="dbgContainersList" runat="server" SkinID="RegularGridView" Width="100%"
                                                                                                OnRowDataBound="dbgContainersList_RowDataBound" ShowHeaderWhenEmpty="True">
                                                                                                <Columns>
                                                                                                    <asp:TemplateField>
                                                                                                        <HeaderTemplate>
                                                                                                            <asp:Label ID="lblHeaderSNum" runat="server" SkinID="GridLink"></asp:Label>
                                                                                                        </HeaderTemplate>
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblSNum" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField>
                                                                                                        <HeaderTemplate>
                                                                                                            <asp:Label ID="lblHeaderContainerNum" runat="server" SkinID="GridLink"></asp:Label>
                                                                                                        </HeaderTemplate>
                                                                                                        <ItemTemplate>
                                                                                                            <asp:Label ID="lblContainerNum" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                                                            <asp:HiddenField ID="hdnContainerID" runat="server"></asp:HiddenField>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField>
                                                                                                        <HeaderTemplate>
                                                                                                            <asp:Label ID="lblHeaderContainerStatus" runat="server" SkinID="GridLink"></asp:Label>
                                                                                                        </HeaderTemplate>
                                                                                                        <ItemTemplate>
                                                                                                            <asp:DropDownList ID="ddlContainerStatus" runat="server" AutoPostBack="False">
                                                                                                                <asp:ListItem Value="ALLOCATED">Select Status</asp:ListItem>
                                                                                                                <asp:ListItem Value="DISPENSED">Completely/Partly Used</asp:ListItem>
                                                                                                                <asp:ListItem Value="NOTUSED">Not Used</asp:ListItem>
                                                                                                                <asp:ListItem Value="RETURNED">Returned</asp:ListItem>
                                                                                                            </asp:DropDownList>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>
                                                                                                    <asp:TemplateField>
                                                                                                        <HeaderTemplate>
                                                                                                            <asp:Label ID="lblHeaderRemainingCapsule" runat="server" SkinID="GridLink"></asp:Label>
                                                                                                        </HeaderTemplate>
                                                                                                        <ItemTemplate>
                                                                                                            <asp:TextBox ID="txtRemainingCapsule" onkeypress="return onlyNos(event,this);" onChange="SumRemaining();" runat="server" SkinID="GridRowLabel"></asp:TextBox>
                                                                                                        </ItemTemplate>
                                                                                                    </asp:TemplateField>

                                                                                                </Columns>
                                                                                            </asp:GridView>
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </div>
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
                            <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" />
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
    <asp:HiddenField ID="hinhContIdsAllct" runat="server" />
    <asp:HiddenField ID="hinhContIdsDispd" runat="server" />

</asp:Content>
