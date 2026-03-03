<%@ Page Title="" Language="C#" MasterPageFile="~/Users/Users.master" AutoEventWireup="true" CodeBehind="CreateUpdateRole.aspx.cs" Inherits="Acceliant.Roles.CreateUpdateRole" %>
<asp:Content ID="CreateUpdateRoleContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function SelectChildItems(chkParentID, ChildIDs) {
            var strarrChildIDs = ChildIDs.split(",");
            var hdnID;
            var chkChildID;
            var objChkChild;
            objChkParent = document.getElementById(chkParentID);
            var hdnList = document.getElementsByTagName("input");
            for (i = 0; i < hdnList.length; i++) {
                if (hdnList[i].type == "hidden") {
                    for (j = 0; j < strarrChildIDs.length; j++) {
                        if (hdnList[i].value == strarrChildIDs[j]) {
                            hdnID = hdnList[i].id;
                            chkChildID = hdnID.replace("hinhPrivilegeId", "chkSelect");
                            objChkChild = document.getElementById(chkChildID);
                            if (objChkParent.checked) {
                                objChkChild.checked = true;
                                objChkChild.disabled = false;
                            }
                            else {
                                objChkChild.checked = false;
                                objChkChild.disabled = false;
                            }
                        }
                    }
                }
            }
        }
        function toggleChk(chkClientId) {
            objChk = document.getElementById(chkClientId);
            var chkList = document.getElementsByTagName("input");
            for (i = 0; i < chkList.length; i++) {
                if (chkList[i].type == "checkbox" && (chkList[i].id != objChk.id && chkList[i].value == objChk.value)) {
                    chkList[i].checked = false;
                }
            }
        }
        function showSpan(spanID) {
            var objSpan;
            spanID = parseInt(spanID) + 1;
            objSpan = document.getElementById(spanID);
            if (objSpan.style.display == "none")
                objSpan.style.display = "";
            else
                objSpan.style.display = "none";
        }
        function SelectSingleRadiobutton(radid, radvalue) {
            var radBtn = document.getElementById(radid);

            var rdBtnList = document.getElementsByTagName("input");
            for (i = 0; i < rdBtnList.length; i++) {
                if (rdBtnList[i].type == "radio" && (rdBtnList[i].id != radBtn.id && rdBtnList[i].value == radBtn.value)) {
                    rdBtnList[i].checked = false;
                }
            }
        }
        function CreateNewRole(txtRoleName, MsgBlank, MsgInvalidChars, MsgInvalidLength) {
            var objRoleName = document.getElementById(txtRoleName);
            RoleName = objRoleName.value;
            if (!IsFieldEmpty(objRoleName)) {
                alert(MsgBlank);
                return false;
            }
            if (!SpecialCharacterValidation(RoleName)) {
                alert(MsgInvalidChars);
                return false;
            }
            if (RoleName.length < 2 || RoleName.length > 50) {
                alert(MsgInvalidLength);
                objRoleName.focus();
                return false;
            }
            return true;
        }

        function ClientValidationRole(val, args) {
            var errorMessage = document.getElementById('<%=hinhRoleNameErrMsg.ClientID%>').value.split('|');
            var objRoleName = document.getElementById('<%=txtRoleName.ClientID%>');
            var Index = -1;
            var RoleName = args.Value;
            if (RoleName.length == 0) {
                Index = 0;
            }
            else if (!HasSpecialCharactersAndNumbers(RoleName)) {
                Index = 1;
            }
            else if (RoleName.length < 2 || RoleName.length > 30) {
                Index = 2;
            }
            if (Index == -1) {
                args.IsValid = true;
                objRoleName.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objRoleName.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }

        function fnPrint() {
            window.print();
            return false;
        }
        function DeleteRole(MsgDeleteConfirmation) {
            if (confirm(MsgDeleteConfirmation)) {
                return true;
            }
            else {
                return false;
            }
        }
        function SaveAsRole(txtRoleNameClientID, MsgSaveCopy, MsgSpecifyRoleName, MsgRoleNameNoSpace) {
            var theResponse = window.prompt(MsgSaveCopy, "");
            if (theResponse != null) {
                if (theResponse == "") {
                    alert(MsgSpecifyRoleName);
                    return false;
                }
            }
            document.getElementById(txtRoleNameClientID).value = theResponse;
            return true;
        }
</script>
    <table style="width:100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
        {
        %>
        <tr style="height:30px;">
        <td>
            &nbsp;
        </td>
        </tr>
        <%} %>
        <tr>
        <td>
    <table align="center" width="100%" cellpadding="0" cellspacing="0">
        <tr>
            <td valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr style="height: 28px; valign="middle">
                        <td colspan="4" align="center">
                           <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="bottom"><br /></td>
                                </tr>
                                <tr>
                                    <td valign="bottom">
                                        <table align="left" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="pageImage dyn-color" style="width:1%" nowrap>
                                                <img src="../images/AddPageIcon.png" style="width:20px;height:20px;" />
                                                </td>
                                                <td align="left" style="width: 80%" valign="bottom">
                                                    &nbsp;&nbsp;<asp:label id="lblRoleHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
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
                        <td valign="bottom"><br /></td>
                    </tr>
                    <tr style="height: 28px;">
                        <td colspan="4" align="center">
                            <table width="98%" cellpadding="4" cellspacing="0" border="0">
                                <tr>
                                    <td align="left" valign="middle">
                                    <table cellpadding="1" cellspacing="0" border="0">
                                    <tr>
                                    <td>
                                        <asp:Label ID="lblRoleName" runat="server" SkinId="TotalCount"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtRoleName" runat="server" MaxLength="50"></asp:TextBox>
                                        <asp:CustomValidator ID="vcstRoleName" runat="server" ClientValidationFunction="ClientValidationRole"
                                            ControlToValidate="txtRoleName" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdCreate" runat="server" OnClick="cmdCreate_Click" />
                                        <asp:Label ID="lblSpacerUpdate" runat="server" Text=" "></asp:Label>
                                        <asp:Button ID="cmdUpdate" runat="server" OnClick="cmdUpdate_Click" />
                                        <asp:Label ID="lblSpacerCopy" runat="server" Text=" "></asp:Label>
                                        <asp:Button ID="cmdCopy" runat="server" OnClick="cmdCopy_Click" CausesValidation="False" />
                                        <asp:Label ID="lblSpacerPrint" runat="server" Text=" "></asp:Label>
                                        <asp:Button ID="cmdPrint" runat="server" CausesValidation="False" />
                                        <asp:Label ID="lblSpacerDelete" runat="server" Text=" "></asp:Label>
                                        <asp:Button ID="cmdDelete" runat="server" OnClick="cmdDelete_Click" CausesValidation="False" />
                                        <asp:Label ID="lblSpacerCancel" runat="server" Text=" "></asp:Label>
                                        <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" CausesValidation="False" />
                                        <asp:HiddenField ID="hinhRoleNameErrMsg" runat="server" />
                                    </td>
                                    </tr>
                                    </table>

                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center">
                            <table width="98%" cellpadding="4" cellspacing="0" border="0">
                                <tr>
                                    <td align="left" valign="middle">
                                        <asp:ValidationSummary ID="vsumRole" runat="server" CssClass="mandatory" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center">
                            <table width="98%" cellpadding="4" cellspacing="0" border="0">
                                <tr>
                                    <td align="left" valign="middle">
                                        <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center">
                            <table width="98%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td align="left" valign="middle">
                                        <div style="overflow: auto; height: 550px;">
                                            <asp:Repeater ID="rptGroup" runat="server" OnItemDataBound="rptGroup_ItemDataBound">
                                                <HeaderTemplate>
                                                    <table border="0" width="100%">
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td valign="top" align="left" style="word-wrap: break-word;">
                                                            <table cellpadding="0" cellspacing="0" width="100%">
                                                                <tr>
                                                                    <td align="left" valign="middle" class="box_header">
                                                                    <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                                                    <tr>
                                                                    <td style="width: 2%">
                                                                        <img src="../images/dropdown_createrole.png" style="cursor:hand;" alt="dropdown_img"
                                                                            width="28" height="24" align="middle" onclick="javascript:showSpan('<%=intSpanId++%>')" />
                                                                    </td>
                                                                    <td>
                                                                        <asp:Label ID="lblGroup" runat="server" SkinID="DashboardText" ></asp:Label>
                                                                    </td>
                                                                    </tr>
                                                                    </table>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                            <span id="<%=intSpanId++%>" style="display: none;">
                                                                <table cellpadding="0" cellspacing="0" width="100%" class="userdetails_content">
                                                                    <tr style="height:18px;" class="dashboard_content">
                                                                        <td>
                                                                            <asp:Repeater ID="rptPrivilege" runat="server" OnItemDataBound="rptPrivilege_ItemDataBound">
                                                                                <HeaderTemplate>
                                                                                    <table border="0" width="100%">
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <tr style="height:18px;">
                                                                                        <td valign="top" align="left" style="word-wrap: break-word;">
                                                                                            <asp:Label ID="lblGroupSpacer" runat="server"></asp:Label>
                                                                                            <asp:Label ID="lblGroup" runat="server" SkinID="DashboardText" ></asp:Label>
                                                                                            <asp:Label ID="lblSubGroup" runat="server" SkinId="FieldBoldText" ></asp:Label>
                                                                                            <asp:HiddenField ID="hinhPrivilegeId" runat="server" />
                                                                                            <asp:HiddenField ID="hinhControlType" runat="server" />
                                                                                            <table border="0" width="100%" cellpadding="0" cellspacing="0">
                                                                                            <tr style="height:18px;">
                                                                                            <td valign="top" align="left" style="width:4%">
                                                                                            &nbsp;
                                                                                            </td>
                                                                                            <td valign="top" align="left" style="width:4%">
                                                                                            <asp:Label ID="lblSpacer" runat="server"></asp:Label>
                                                                                            <asp:CheckBox ID="chkSelect" runat="server" />
                                                                                            <asp:RadioButton ID="radSelect" runat="server" />
                                                                                            </td>
                                                                                            <td valign="top" align="left" style="word-wrap: break-word;" style="width:99%">
                                                                                            <asp:Label ID="lblDescriotion" runat="server" SkinID="FieldText"></asp:Label>
                                                                                            </td>
                                                                                            </tr>
                                                                                            </table>
                                                                                        </td>
                                                                                    </tr>
                                                                                </ItemTemplate>
                                                                                <FooterTemplate>
                                                                                    </table>
                                                                                </FooterTemplate>
                                                                            </asp:Repeater>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </span>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    </table>
                                                </FooterTemplate>
                                            </asp:Repeater>
                                        </div>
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
        <tr style="height:40px;">
        <td>
        </td>
        </tr>
    </table>
</asp:Content>
