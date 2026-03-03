<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MatchSDTMSectionVariable.aspx.cs" Inherits="Acceliant.SDTM.MatchSDTMSectionVariable" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript" src="../Scripts/jquery-2.1.3.js"></script>

    <script language="javascript" type="text/javascript">
        function DisplayTexts(txtDisplay, ddSelect, ddlSDTMSectionRole, hinhSDTMSecRole, ddlSDTMSectionCore, hinhSDTMSecCore) {
            var txtDisplay = document.getElementById(txtDisplay);
            var ddSelect = document.getElementById(ddSelect);
            var ddlSDTMSectionRole = document.getElementById(ddlSDTMSectionRole);
            var hinhSDTMSecRole = document.getElementById(hinhSDTMSecRole);
            var ddlSDTMSectionCore = document.getElementById(ddlSDTMSectionCore);
            var hinhSDTMSecCore = document.getElementById(hinhSDTMSecCore);
            var Role = ddSelect.value.split('|')[1];
            ddlSDTMSectionRole.value = Role;
            hinhSDTMSecRole.value = ddlSDTMSectionRole.value;
            var Core = ddSelect.value.split('|')[2];
            ddlSDTMSectionCore.value = Core;
            hinhSDTMSecCore.value = ddlSDTMSectionCore.value;
            txtDisplay.value = ddSelect.value.split('|')[0];
            txtDisplay.focus();
            ddlSDTMSectionRole.disabled = true;
            ddlSDTMSectionCore.disabled = true;
            AjaxCalling(txtDisplay.value,Core);
        }
        function EnableOriginRole(txtSdtmSecVariable, ddlSDTMSectionVariable, ddlSDTMSectionRole, hinhSDTMSecRole, ddlSDTMSectionCore, hinhSDTMSecCore) {
            var txtSdtmSecVariable = document.getElementById(txtSdtmSecVariable);
            var ddlSDTMSectionVariable = document.getElementById(ddlSDTMSectionVariable);
            var ddlSDTMSectionRole = document.getElementById(ddlSDTMSectionRole);
            var hinhSDTMSecRole = document.getElementById(hinhSDTMSecRole);
            var ddlSDTMSectionCore = document.getElementById(ddlSDTMSectionCore);
            var ddlCount = ddlSDTMSectionVariable.options.length;
            var hinhSDTMSecCore = document.getElementById(hinhSDTMSecCore);
            var bMatchcheck = false;
            var Role = "";
            var Core = "";
            for (var ddlIndex = 0; ddlIndex < ddlCount; ddlIndex++) {
                if (ddlSDTMSectionVariable.options[ddlIndex].text.toUpperCase() == txtSdtmSecVariable.value.toUpperCase() && txtSdtmSecVariable.value != "") {
                    Role = ddlSDTMSectionVariable.options[ddlIndex].value.split('|')[1];
                    Core = ddlSDTMSectionVariable.options[ddlIndex].value.split('|')[2];
                    bMatchcheck = true;
                    break;
                }
            }
            if (bMatchcheck) {
                ddlSDTMSectionRole.disabled = true;
                ddlSDTMSectionRole.value = Role;
                hinhSDTMSecRole.value = ddlSDTMSectionRole.value;
                ddlSDTMSectionCore.disabled = true;
                ddlSDTMSectionCore.value = Core;
                hinhSDTMSecCore.value = ddlSDTMSectionCore.value;
                AjaxCalling(txtSdtmSecVariable.value.toUpperCase(),Core);
            }
            else {
                ddlSDTMSectionRole.disabled = false;
                ddlSDTMSectionRole.value = "";
                hinhSDTMSecRole.value = ddlSDTMSectionRole.value;
                ddlSDTMSectionCore.disabled = false;
                ddlSDTMSectionCore.value = "";
                hinhSDTMSecCore.value = ddlSDTMSectionCore.value;
                myfunction();
            }
            return false;
        }
        function AjaxCalling(VaraiableName,Core) {
            if (VaraiableName != "") {
                $.ajax({
                    type: "POST",
                    url: "MatchSDTMSectionVariable.aspx/GetSectionVariableDetails",
                    data: '{SDTMVaraiableName: "' + VaraiableName + '",SDTMCore: "' + Core + '" }',
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: OnSuccess,
                    failure: function (response) {
                        alert(response.d);
                    }
                });
            }
            else
                myfunction();
        }
        function TextKeyPress(evt) {
            if (evt.charCode > 31 && (evt.charCode < 48 || evt.charCode > 57)) {
                alert("Allow Only Numbers");
                return false;
            }
        }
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
</head>
<body style="margin-top: 2px; margin-bottom: 2px; margin-left: 2px; margin-right: 2px;" onload="myfunction();ShowStatus();">
    <form id="hfrmMatchSDTMSectionVariable" runat="server">
        <asp:ScriptManager ID="sm" runat="server" />
        <script language="javascript" type="text/javascript">
            function myfunction() {
                var strVariableLabel = document.getElementById('<%=hinhVariableLabel.ClientID%>').value;
                var strTypeLabel = document.getElementById('<%=hinhTypeLabel.ClientID%>').value;
                var strControlledTermsLabel = document.getElementById('<%=hinhControlledTermsLabel.ClientID%>').value;
                var strDescriptionLabel = document.getElementById('<%=hinhDescriptionLabel.ClientID%>').value;
                var data = strVariableLabel + strTypeLabel+strControlledTermsLabel;
                var des = strDescriptionLabel;
                var crfTDLineStyle = parent.document.getElementsByClassName('crfTDLineStyle');
                if (crfTDLineStyle.length > 0)
                    crfTDLineStyle[0].innerHTML = "<td><table><tr><td>" + data + "</td></tr><tr><td>" + des + "</td></tr></table></td>";
                parent.document.getElementsByClassName("popuptable")[0].style.borderStyle = "solid";
                parent.document.getElementsByClassName("popuptable")[0].style.borderWidth = "thin";
            }
            function OnSuccess(response) {
                var VariableValue = document.getElementById('<%=hinhVariableLabel.ClientID%>').value;
                var TypeValue = document.getElementById('<%=hinhTypeLabel.ClientID%>').value;
                var ControlledTermsValue = document.getElementById('<%=hinhControlledTermsLabel.ClientID%>').value;
                var DescriptionValue = document.getElementById('<%=hinhDescriptionLabel.ClientID%>').value;
                var data = response.d;
                if (data.indexOf("|") >= 0) {
                    var Arrdata = data.split('|')
                    VariableValue += Arrdata[0];
                    TypeValue += Arrdata[1];
                    ControlledTermsValue += Arrdata[2];
                    DescriptionValue += Arrdata[3];
                    var data = VariableValue + TypeValue + ControlledTermsValue;
                    var des = DescriptionValue;
                    var crfTDLineStyle = parent.document.getElementsByClassName('crfTDLineStyle');
                    if (crfTDLineStyle.length > 0)
                        crfTDLineStyle[0].innerHTML = "<td><table><tr><td>" + data + "</td></tr><tr><td>" + des + "</td></tr></table></td>";
                }
                else {
                    var data = VariableValue + TypeValue + ControlledTermsValue;
                    var des = DescriptionValue;
                    var crfTDLineStyle = parent.document.getElementsByClassName('crfTDLineStyle');
                    if (crfTDLineStyle.length > 0)
                        crfTDLineStyle[0].innerHTML = "<td><table><tr><td>" + data + "</td></tr><tr><td>" + des + "</td></tr></table></td>";
                }
                parent.document.getElementsByClassName("popuptable")[0].style.borderStyle = "solid";
                parent.document.getElementsByClassName("popuptable")[0].style.borderWidth = "thin";
            }
            function fcnCheck(dbgGridDataList) {
                var grid = document.getElementById(dbgGridDataList);
                var arrSDTMVariableAndVerticalGroup = [];
                var arrSDTMVariable = [];
                var arrSDTMVerticalGroup = [];
                var arrSDTMCodelist = [];
                if (grid.rows.length - 1 > 0) {
                    for (i = 1; i <= grid.rows.length - 1; i++) {
                        var lblTrialSecVariable = grid.rows[i].cells[0].children[0];
                        var txtSdtmSecVariable = grid.rows[i].cells[1].children[0].children[1].children[0];
                        var hinhSDTMSecVariable = grid.rows[i].cells[1].children[2];
                        var ddlSDTMSVariableGroup = grid.rows[i].cells[4].children[0];
                        var ddlCodelistValue = grid.rows[i].cells[5].children[0].children[0];
                        var txtSDTMSVerticalGroup = grid.rows[i].cells[6].children[0];                        
                        //Value                        
                        var lblTrialSecVariableVal = lblTrialSecVariable.innerText.trim();
                        var txtSdtmSecVariableVal = txtSdtmSecVariable.value.trim();
                        var ddlSDTMSVariableGroupVal = ddlSDTMSVariableGroup.value.trim();
                        var ddlCodelistValueVal = ddlCodelistValue.value.trim();
                        var txtSDTMSVerticalGroupVal = txtSDTMSVerticalGroup.value.trim();
                        if (txtSdtmSecVariable.value.trim().length > 8) {
                            alert(document.getElementById('<%=hinhValidstringlength.ClientID%>').value);
                            return false;
                            break;
                        }
                        else 
                        {
                            if (txtSDTMSVerticalGroupVal=="")
                            {
                                alert(document.getElementById('<%=hinhValidGroupingLength.ClientID%>').value);
                                return false;
                                break;
                            }
                            var checktxtSdtmSecVariableVal;
                            if (txtSdtmSecVariableVal.length <= 8 && txtSdtmSecVariableVal.length != 0)
                                checktxtSdtmSecVariableVal = txtSdtmSecVariableVal.toUpperCase();
                            else if (txtSdtmSecVariableVal == 0)
                                checktxtSdtmSecVariableVal = lblTrialSecVariableVal.toUpperCase();
                            if (checktxtSdtmSecVariableVal != "") {
                                if (arrSDTMVariableAndVerticalGroup.length == 0) {
                                    var arrSDTMValues = [checktxtSdtmSecVariableVal, txtSDTMSVerticalGroupVal];
                                    arrSDTMVariable.push(checktxtSdtmSecVariableVal);
                                    arrSDTMVerticalGroup.push(txtSDTMSVerticalGroupVal);
                                    arrSDTMVariableAndVerticalGroup.push(arrSDTMValues);                                    
                                }
                                else {
                                    var index = arrSDTMVariable.indexOf(checktxtSdtmSecVariableVal);
                                    if (index == -1) {
                                        var arrSDTMValues = [checktxtSdtmSecVariableVal, txtSDTMSVerticalGroupVal];
                                        arrSDTMVariable.push(checktxtSdtmSecVariableVal);
                                        arrSDTMVerticalGroup.push(txtSDTMSVerticalGroupVal);
                                        arrSDTMVariableAndVerticalGroup.push(arrSDTMValues);
                                    }
                                    else if (index > -1) {
                                        if (txtSDTMSVerticalGroupVal == '0' || arrSDTMVariableAndVerticalGroup[index][1] == '0')
                                        {
                                            alert(document.getElementById('<%=hinhValidZeroGrouping.ClientID%>').value); 
                                            return false;
                                            break;
                                        }
                                    }
                                }
                            }
                            if (arrSDTMCodelist.length == 0 && ddlSDTMSVariableGroupVal != "") {
                                arrSDTMCodelist.push(ddlSDTMSVariableGroupVal.toUpperCase());
                            }
                            else {
                                if (ddlSDTMSVariableGroupVal != "") {
                                    var index = arrSDTMCodelist.indexOf(ddlSDTMSVariableGroupVal.toUpperCase());
                                    if (index == -1) {
                                        arrSDTMCodelist.push(ddlSDTMSVariableGroupVal.toUpperCase());
                                    }
                                }
                                var index = arrSDTMCodelist.indexOf(txtSdtmSecVariableVal.toUpperCase());
                                if (index > -1) {
                                    alert(document.getElementById('<%=hinhValidCodelist.ClientID%>').value);     
                                    return false;
                                    break;
                                }
                                var index = arrSDTMVariable.indexOf(ddlSDTMSVariableGroupVal.toUpperCase());
                                if (index > -1) {
                                    alert(document.getElementById('<%=hinhValidCodelist.ClientID%>').value); 
                                    return false;
                                    break;
                                }
                            }
                        }
                        var ddlSDTMSectionRole = grid.rows[i].cells[3].children[0];
                        var hinhSDTMSecRole = grid.rows[i].cells[3].children[1];
                        var hinhRoleUpdate = document.getElementById('<%=hinhRoleUpdate.ClientID%>');
                        if (ddlSDTMSectionRole.value != hinhSDTMSecRole.value) {
                            hinhSDTMSecRole.value = ddlSDTMSectionRole.value;
                            hinhRoleUpdate.value = hinhRoleUpdate.value == "" ? (i - 1).toString() : hinhRoleUpdate.value + "|" + (i - 1).toString();
                        }
                        var ddlSDTMSectionCore = grid.rows[i].cells[8].children[0];
                        var hinhSDTMSecCore = grid.rows[i].cells[8].children[1];
                        var hinhCoreUpdate = document.getElementById('<%=hinhCoreUpdate.ClientID%>');
                        if (ddlSDTMSectionCore.value != hinhSDTMSecCore.value) {
                            hinhSDTMSecCore.value = ddlSDTMSectionCore.value;
                            hinhCoreUpdate.value = hinhCoreUpdate.value == "" ? (i - 1).toString() : hinhCoreUpdate.value + "|" + (i - 1).toString();
                        }
                    }
                }
            }
            function GetTrigger(Row) {
                var rowIndex = $(Row).closest('tr').index();
                document.getElementById("<%=hinhTriggerRow.ClientID %>").value = rowIndex - 1;
                $(Row).closest('tr').find('input[type="submit"]').click();
            }
        </script>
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
                            OnRowCommand="dbgGridDataList_RowCommand"
                            OnRowDataBound="dbgGridDataList_RowDataBound" ShowHeaderWhenEmpty="True">
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <table cellspacing="4" border="0">
                                            <tr>
                                                <td>&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblTrialSecVariableHeader" runat="server" ForeColor="White"> </asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        &nbsp;&nbsp;<asp:Label ID="lblTrialSecVariable" runat="server" Style="color: red;"></asp:Label>&nbsp;<asp:Label ID="CodelistIdentify" runat="server" Style="color: red; display: none;">*</asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <table cellspacing="4" border="0">
                                            <tr>
                                                <td>&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblSDTMSecVariableHeader" runat="server" ForeColor="White"> </asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <div style="position: relative;">
                                            <asp:DropDownList ID="ddlSDTMSectionVariable" Style="width: 140px" runat="server"></asp:DropDownList>
                                            <div style="position: absolute">
                                                <asp:TextBox Style="width: 120px;" ID="txtSdtmSecVariable" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <asp:HiddenField ID="hinhSDTMSecVariable" runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <table cellspacing="4" border="0">
                                            <tr>
                                                <td>&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblSDTMSecOriginHeader" runat="server" ForeColor="White"> </asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlSDTMSectionOrigin" Style="width: 140px" runat="server"></asp:DropDownList>
                                        <asp:HiddenField ID="hinhSDTMSecOrigin" runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <table cellspacing="4" border="0">
                                            <tr>
                                                <td>&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblSDTMSecRoleHeader" runat="server" ForeColor="White"> </asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlSDTMSectionRole" Style="width: 140px" runat="server">
                                        </asp:DropDownList>
                                        <asp:HiddenField ID="hinhSDTMSecRole" runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <table cellspacing="4" border="0">
                                            <tr>
                                                <td>&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblSDTMVariableGroupHeader" runat="server" ForeColor="White"> </asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlSDTMSVariableGroup" Style="width: 140px" runat="server" onchange="GetTrigger(this);"></asp:DropDownList>
                                        <asp:HiddenField ID="hinhSDTMVariableGroup" runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <table cellspacing="4" border="0">
                                            <tr>
                                                <td>&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblCodeListValueHeader" runat="server" ForeColor="White"> </asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:UpdatePanel ID="pnlUpdate" runat="server">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlCodelistValue" Style="width: 140px" runat="server"></asp:DropDownList>
                                                <asp:Button ID="btnSubmit" runat="server" OnClick="ddlSDTMSVariableGroup_SelectedIndexChanged" Style="display: none" />
                                                <asp:HiddenField ID="hinhCodelistValue" runat="server" />
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </ItemTemplate>
                                    <HeaderStyle Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <table cellspacing="4" border="0">
                                            <tr>
                                                <td>&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblSDTMVerticalGroupHeader" runat="server" ForeColor="White"> </asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtSDTMSVerticalGroup" runat="server" MaxLength="3" onkeypress="return TextKeyPress(event);" Width="25px"></asp:TextBox>
                                        <asp:HiddenField ID="hinhSDTMVerticalGroup" runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle Width="10%" />
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <table cellspacing="4" border="0">
                                            <tr>
                                                <td>&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblSDTMSecCommentHeader" runat="server" ForeColor="White"> </asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtSdtmComment" runat="server" MaxLength="250"></asp:TextBox>
                                        <asp:HiddenField ID="hinhSDTMSecComment" runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <table cellspacing="4" border="0">
                                            <tr>
                                                <td>&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblSDTMSecCoreHeader" runat="server" ForeColor="White"> </asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ddlSDTMSectionCore" Style="width: 100px" runat="server"></asp:DropDownList>
                                        <asp:HiddenField ID="hinhSDTMSecCore" runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle Width="15%" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
            <asp:HiddenField ID="hinhValidstringlength" runat="server" />
            <asp:HiddenField ID="hinhValidCodelist" runat="server" />
            <asp:HiddenField ID="hinhValidZeroGrouping" runat="server" />
            <asp:HiddenField ID="hinhValidGroupingLength" runat="server" />
            <asp:HiddenField ID="hinhRoleUpdate" runat="server" />
            <asp:HiddenField ID="hinhCoreUpdate" runat="server" />
            <asp:HiddenField ID="hinhTriggerRow" runat="server" />
            <asp:HiddenField ID="hinhMappedStatusId" runat="server" />
            <asp:HiddenField ID="hinhbStatus" runat="server" />
            <asp:HiddenField ID="hinhVariableLabel" runat="server" />
            <asp:HiddenField ID="hinhTypeLabel" runat="server" />
            <asp:HiddenField ID="hinhControlledTermsLabel" runat="server" />
            <asp:HiddenField ID="hinhDescriptionLabel" runat="server" />
        </div>
    </form>
</body>
</html>
