<%@ Page Title="" Language="C#" MasterPageFile="~/Users/Users.master" AutoEventWireup="true" CodeBehind="AddUpdateNotifyGroup.aspx.cs" Inherits="Acceliant.NotifyGroups.AddUpdateNotifyGroup" %>

<asp:Content ID="AddUpdateNotifyGroupContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        var TotalChkBx = 0;
        var Counter = '<%=intChecked%>';
        function HeaderClick(chkHeader, dbgList) {
            //Get target base & child control.
            var grid = document.getElementById(dbgList);
            TotalChkBx = parseInt(grid.rows.length) - 1;
            var CheckBox = document.getElementById(chkHeader);
            var TargetChildControl = "chkSelect";
            var cell;
            var cell1;
            var UserId;
            var UserName;
            //Get all the control of the type INPUT in the base control.
            if (grid.rows.length > 0) {
                //loop starts from 1. rows[0] points to the header.
                for (i = 1; i < grid.rows.length; i++) {
                    //get the reference of first column
                    cell = grid.rows[i].cells[0];
                    cell1 = grid.rows[i].cells[1];
                    //loop according to the number of childNodes in the cell
                    for (j = 0; j < cell.childNodes.length; j++) {
                        //if childNode type is CheckBox                 
                        if (cell.childNodes[j].type == "checkbox") {
                            //assign the status of the Select All checkbox to the cell checkbox within the grid
                            cell.childNodes[j].checked = CheckBox.checked;
                        }
                        //if (cell.childNodes[j].type == "hidden") {
                        //    UpdateUser(cell.childNodes[j].value, cell1.innerText, CheckBox.checked);
                        //}
                    }
                }
            }
            //Reset Counter
            Counter = CheckBox.checked ? TotalChkBx : 0;
        }

        function ChildClick(chkSelect, HCheckBox, dbgList) {
            var TargetBaseControl = document.getElementById(dbgList);
            TotalChkBx = parseInt(TargetBaseControl.rows.length) - 1;
            //get target control.
            var HeaderCheckBox = document.getElementById(HCheckBox);
            var CheckBox = document.getElementById(chkSelect);
            //Modifiy Counter;
            if (CheckBox.checked && Counter < TotalChkBx)
                Counter++;
            else if (Counter > 0)
                Counter--;
            //Change state of the header CheckBox.
            if (Counter < TotalChkBx)
                HeaderCheckBox.checked = false;
            else if (Counter == TotalChkBx)
                HeaderCheckBox.checked = true;
        }

        function AssignUsers(txtClientId, valClientId) {
            var UserIds;
            var UserNames;
            var fieldtest;
            UserIds = document.getElementById(valClientId).value;
            UserNames = document.getElementById(txtClientId).value;
            fieldtest = '../Users/Addressbook.aspx?ctlId=' + valClientId + '&ctlTxt=' + txtClientId;
            //var temp = open(fieldtest, '', 'width=550,height=400 ,screenX=50,screenY=150,left=50,top=150,toolbar=1,resizable=1,scrollbars=1');
            ShowPopup(700, 400, fieldtest);
            return false;
        }


        function ClientValidationGroupName(val, args) {
            var errorMessage = document.getElementById('<%=hinhGroupNameErrMsg.ClientID%>').value.split('|');
            var objGroupName = document.getElementById('<%=txtGroupName.ClientID%>');
            var Index = -1;
            var GroupName = args.Value;
            if (GroupName.length == 0)
                Index = 0;
            else if (!IsAlphaNumeric(GroupName))
                Index = 1;
            if (Index == -1) {
                args.IsValid = true;
                objGroupName.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objGroupName.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }



        function ClientValidationUsers(val, args) {
            var errorMessage = document.getElementById('<%=hinhUsersErrMsg.ClientID%>').value.split('|');
        var objUsers = document.getElementById('<%=txtUsers.ClientID%>');
        var Index = -1;
        var UserIds = args.Value;
        if (UserIds.length == 0)
            Index = 0;
        else if (!HasSpecialCharactersWithoutComma(UserIds))
            Index = 1;
        if (Index == -1) {
            args.IsValid = true;
            objUsers.className = 'textBox';
        }
        else {
            val.errormessage = errorMessage[Index];
            objUsers.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }
    </script>
    <table style="width: 100%;" cellpadding="0" cellspacing="0">
        <tr>
            <td>
                <table align="center" style="width: 97%;" cellpadding="0" cellspacing="0">
                    <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
                      {
                    %>
                    <tr style="height: 30px">
                        <td></td>
                    </tr>
                    <%} %>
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
                                        <table cellpadding="0" cellspacing="1" border="0">
                                            <tr>
                                                <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                                    <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                                </td>
                                                <td style="width: 80%" valign="bottom">&nbsp;&nbsp;<asp:label id="lblNotifyGroupHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td align="left" style="width: 19%">
                                        <asp:label id="lblMsgMandatory" runat="server" skinid="MandatoryText"></asp:label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td colspan="3">
                                        <span>
                                            <asp:validationsummary id="vsumNotifyGroup" runat="server" cssclass="mandatory" />
                                        </span>
                                    </td>
                                </tr>
                                <tr style="height: 20px;" valign="top">
                                    <td colspan="3" valign="top">
                                        <span>
                                            <asp:label id="lblMessage" runat="server" skinid="MandatoryText"></asp:label>
                                        </span>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" height="180px" valign="top" align="left">
                                        <table style="width: 50%" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td>
                                                    <table style="width: 100%; height: 200px" cellspacing="0" cellpadding="0" border="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:label id="lblTableHeading" skinid="DashboardText" runat="server"></asp:label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 3px"></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table class="userdetails_content" style="width: 100%; height: 180px" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top">
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="height: 5px;"></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 20%">
                                                                                        <asp:label id="lblGroupName" runat="server" skinid="FieldText"></asp:label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:textbox id="txtGroupName" runat="server" width="208px" maxlength="60"></asp:textbox>
                                                                                        <asp:hiddenfield id="hinhGroupNameErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:customvalidator id="vcstGroupName" runat="server" clientvalidationfunction="ClientValidationGroupName"
                                                                                            controltovalidate="txtGroupName" cssclass="mandatory" validateemptytext="True" text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 20%">
                                                                                        <asp:label id="lblUserIds" runat="server" skinid="FieldText"></asp:label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:hiddenfield id="hinhUsersErrMsg" runat="server" />
                                                                                        <asp:textbox id="txtUsers" runat="server" rows="5" textmode="MultiLine" width="210px"></asp:textbox>
                                                                                        <asp:hiddenfield id="hinhSelectUsersErrMsg" runat="server" />
                                                                                    </td>
                                                                                    <td valign="bottom" align="left">
                                                                                        <asp:customvalidator id="vcstUsers" runat="server" clientvalidationfunction="ClientValidationUsers"
                                                                                            controltovalidate="txtUsers" cssclass="mandatory" validateemptytext="True" text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                                                        <asp:hiddenfield id="hinhAddressID" runat="server" />
                                                                                        <asp:button id="cmdSelectUsers" runat="server" />
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td></td>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                    <td colspan="3">
                                                                                        <asp:checkbox id="chkPatient" runat="server" skinid="ChkBox"></asp:checkbox>
                                                                                        &nbsp;
                                                                <asp:checkbox id="chkVisit" runat="server" skinid="ChkBox"></asp:checkbox>
                                                                                        &nbsp;
                                                                <asp:checkbox id="chkSection" runat="server" skinid="ChkBox"></asp:checkbox>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td></td>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                    <td colspan="3">
                                                                                        <asp:checkbox id="chkMail" runat="server" skinid="ChkBox"></asp:checkbox>
                                                                                        &nbsp;
                                                                <asp:checkbox id="chkSMS" runat="server" skinid="ChkBox"></asp:checkbox>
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
                                <tr style="height: 10px;" valign="top">
                                    <td></td>
                                </tr>
                                <tr>
                                    <td colspan="3" height="180px" valign="top" align="left">
                                        <table style="width: 50%" cellpadding="0" cellspacing="0" border="0">
                                            <tr style="height: 20px;">
                                                <td class="box_header">
                                                    <table style="width: 98%;" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td>
                                                                <asp:label id="lblMsgRuleNotification" skinid="DashboardText" runat="server"></asp:label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table class="userdetails_content" border="0" width="100%" cellpadding="0" cellspacing="0">
                                                        <tr class="dashboard_content">
                                                            <td align="left">
                                                                <div style="overflow: auto; height: 210px; width: 100%">
                                                                    <asp:gridview id="dbgRule" runat="server" skinid="RegularGridView" width="100%"
                                                                        onrowdatabound="dbgRule_RowDataBound" allowsorting="True" onsorting="SortGrid">
                                                                                    <Columns>
                                                                                        <asp:TemplateField>
                                                                                            <HeaderTemplate>
                                                                                                    <asp:CheckBox ID="chkHeader" runat="server" />
                                                                                            </HeaderTemplate>
                                                                                            <ItemTemplate>
                                                                                                <asp:CheckBox ID="chkSelect" runat="server" />
                                                                                                <asp:HiddenField ID="hinhRuleId" runat="server" />
                                                                                            </ItemTemplate>
                                                                                            <HeaderStyle Width="4%" />
                                                                                        </asp:TemplateField>
                                                                                        <asp:TemplateField SortExpression="RULENAME">
                                                                                        <HeaderTemplate>
                                                                                        <table cellspacing="4">
                                                                                        <tr>
                                                                                        <td>
                                                                                            <asp:LinkButton ID="lkbRuleName" runat="server" CommandName="Sort" CommandArgument="RULENAME" SkinID="GridHeaderLink" CausesValidation="False"></asp:LinkButton>
                                                                                        </td>
                                                                                        </tr>
                                                                                        </table>
                                                                                        
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblRuleName" runat="server" CssClass="GridRowLabel"></asp:Label>
                                                                                        </ItemTemplate>
                                                                                        <HeaderStyle Width="20%" />
                                                                                        </asp:TemplateField>
                                                                                    </Columns>
                                                                                </asp:gridview>
                                                                </div>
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
                                <tr style="height: 10px;" valign="top">
                                    <td></td>
                                </tr>
                                <tr style="height: 35px;" valign="top">
                                    <td valign="top" align="left">
                                        <table width="10%" cellpadding="2" cellspacing="0" border="0">
                                            <tr valign="top">
                                                <td valign="top">
                                                    <asp:button id="cmdAdd" runat="server" onclick="cmdAdd_Click" />
                                                </td>
                                                <td valign="top">
                                                    <asp:button id="cmdCancel" runat="server" onclick="cmdCancel_Click" causesvalidation="False" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="height: 20px;" valign="top">
                                    <td></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
