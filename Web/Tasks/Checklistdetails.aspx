<%@ Page Title="" Language="C#" MasterPageFile="~/Mail/TeamSite.master" AutoEventWireup="true" CodeBehind="Checklistdetails.aspx.cs" Inherits="Acceliant.Tasks.Checklistdetails" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="FolderdetailsContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        var TotalChkBx = 0;
        var Counter = 0;
        function popnew(strUrl) {
            var obtemp = open(strUrl, '', 'width=400,height=400,screenX=50,screenY=150,left=50,top=150,toolbar=1,resizable=1,scrollbars=1');
            return false;
        }

        function checkEditBoxStatus(lblMessage, strSelectAtleaseOne, strSelectOnlyOne) {
            if (Counter == 0) {
                document.getElementById(lblMessage).style.visibility = 'visible';
                document.getElementById(lblMessage).innerHTML = strSelectAtleaseOne;
                return false;
            }
            else {
                if (Counter > 1) {
                    document.getElementById(lblMessage).style.visibility = 'visible';
                    document.getElementById(lblMessage).innerHTML = strSelectOnlyOne;
                    return false;
                }
                else {
                    document.getElementById(lblMessage).innerHTML = '';
                    document.getElementById(lblMessage).style.visibility = 'hidden';
                    return true;
                }
            }
        }

        function ValidateFolderMove(objMailFolderId, strMsgSelectFolderToMove, strMsgSelectAtleastOne) {
            var objMailFolder = document.getElementById(objMailFolderId);
            var objlblMessage = document.getElementById('<%=lblErrorMessage.ClientID%>');
            if (objMailFolder.value == '0') {
                objlblMessage.style.visibility = 'visible';
                objlblMessage.innerHTML = strMsgSelectFolderToMove;
                return false;
            }
            else if (Counter == 0) {
                objlblMessage.style.visibility = 'visible';
                objlblMessage.innerHTML = strMsgSelectAtleastOne;
                return false;
            }
            else {
                objlblMessage.value = '';
                objlblMessage.style.visibility = 'hidden';
                return true;
            }
        }
        function ValidateDelete(strMsgSelectAtleastOne, strDeleteConfirmation) {
            var objlblMessage = document.getElementById('<%=lblErrorMessage.ClientID%>');
            if (Counter == 0) {
                objlblMessage.style.visibility = 'visible';
                objlblMessage.innerHTML = strMsgSelectAtleastOne;
                return false;
            }
            else {
                objlblMessage.style.visibility = 'hidden';
                objlblMessage.innerHTML = '';
                var t = confirm(strDeleteConfirmation);
                if (t == true) {
                    return true;
                }
                else {
                    return false;
                }
            }
        }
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
    </script>
 
    <table style="width:100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom"><br /></td>
                    </tr>
                    <tr>
                        <td valign="bottom"> 
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                            <tr>
                            <td class="pageImage dyn-color" style="width:1%" nowrap>
                            <img src="../images/ListPageIcon.png" style="width:22px;height:22px;" />
                            </td>
                            <td valign="bottom" align="left" style="width: 27%;">
                                <asp:Label ID="lblTaskListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                            </td>
                            <td valign="bottom" align="right" style="width: 70%;">
                                <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
                            </td>
                            </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
                    <tr style="height:10px;">
                    <td>
                    </td>
                    </tr> 
                    <tr>
                    <td>
                    <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                        <asp:Label ID="lblErrorMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                        </td>
                    </tr>
                    </table>  

                    </td>
                    </tr>                           
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td class="subheader dyn-color">
                            <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0">
                            <tr>
                            <td align="left">
                                <table cellpadding="2" cellspacing="0">
                                <tr>
                                    <td>
                                        <asp:DropDownList ID="cboFolders" runat="server" Width="150px" 
                                            AutoPostBack="True" onselectedindexchanged="cboFolders_SelectedIndexChanged"></asp:DropDownList>
                                    </td>
                                </tr>
                                </table>
                            </td>
                            <td align="right">
                                <table cellpadding="2" cellspacing="0">
                                <tr>
                                    <td>
                                        <asp:Button ID="cmdForwardList" runat="server" onclick="cmdForwardList_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdDeleteList" runat="server" onclick="cmdDeleteList_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdFilter" runat="server" onclick="cmdFilter_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdReset" runat="server" onclick="cmdReset_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdCheckNewTask" runat="server" onclick="cmdCheckNewTask_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdAssignTask" runat="server" PostBackUrl="~/Tasks/Newtask.aspx?PageSelected=Tasks" />
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboTaskFolder" runat="server" Width="150px"></asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdMoveTo" runat="server" onclick="cmdMoveTo_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdManageFolder" runat="server" PostBackUrl="~/Tasks/Checklist.aspx?PageSelected=Tasks" />
                                    </td>
                                </tr>
                            </table>
                            </td>
                            </tr>
                            </table>
                            
                        </td>
                    </tr>
                    <tr style="height: 3px;">
                    <td>
                    </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center">
                            <div style="overflow: auto; height: 300px;">
                            <asp:GridView ID="dbgTaskList" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowDataBound="dbgTaskList_RowDataBound" AllowSorting="True" OnSorting="SortGrid" ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="0" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chkHeader" runat="server" />            
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        &#160;
                                                    </td>
                                                </tr>
                                            </table>
                                            
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" />
                                            <asp:HiddenField ID="hinhTaskId" runat="server" />
                                            <asp:HiddenField ID="hinhCheckListId" runat="server" />
                                            <asp:HiddenField ID="hinhOriginalCheckListId" runat="server" />
                                            <asp:HiddenField ID="hinhTaskStatus" runat="server" />
                                            <asp:HiddenField ID="hinhAssignee" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="4%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                        </ItemTemplate>
                                        <HeaderStyle Width="5%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="PRIORITY">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        &#160;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbPriority" runat="server" CommandName="Sort" CommandArgument="PRIORITY"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblPriority" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="assigneeloginid">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtAssigneeLoginId" runat="server" Width="180px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbAssigneeLoginId" runat="server" CommandName="Sort" CommandArgument="assigneeloginid"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblAssigneeLoginId" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="ASSIGNERLOGINID">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtAssignerLoginId" runat="server" Width="180px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbAssignerLoginId" runat="server" CommandName="Sort" CommandArgument="ASSIGNERLOGINID"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblAssignerLoginId" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="TASKNAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtTaskName" runat="server" Width="180px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbTaskName" runat="server" CommandName="Sort" CommandArgument="TASKNAME"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:HyperLink ID="lnkTaskName" runat="server"></asp:HyperLink>
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="datecreated">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        &#160;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbDateCreated" runat="server" CommandName="Sort" CommandArgument="datecreated"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDateCreated" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="DUEDATE">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        &#160;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbDueDate" runat="server" CommandName="Sort" CommandArgument="DUEDATE"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDueDate" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="STATUS">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        &#160;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbTaskStatus" runat="server" CommandName="Sort" CommandArgument="STATUS"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTaskStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="COMPLETEDDATE">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        &#160;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbCompletedDate" runat="server" CommandName="Sort" CommandArgument="COMPLETEDDATE"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCompletedDate" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                 </Columns>
                            </asp:GridView>
                            </div>
                        </td>
                    </tr>
                    <tr>
                    <td>
                        <div class="table_footer"></div>
                    </td>
                    </tr>
                    <tr style="height:5px;">
                        <td>
                        </td>
                    </tr>
                    <tr>
                    <td>
                        <asp:Panel ID="pnlTaskDetail" runat="server">
                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                            <tr>
                            <td>
                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                    <tr style="height:28px; valign="middle">
                                        <td  valign="middle" class="box_header">
                                            <asp:Label ID="lblTaskDetailsTitle" runat="server" SkinID="DashboardText"></asp:Label>
                                            <asp:HiddenField ID="hinhSelectedTaskId" runat="server" />
                                            <asp:HiddenField ID="hinhChecklistIdToPass" runat="server" />
                                        </td>
                                    </tr>                            
                            </table>
                            </td>
                            </tr>
                            <tr>
                            <td>
                                <div style="overflow: auto; height: 180px;">
                                <table border="0" cellspacing="0" cellpadding="2" width="100%">
                                    <tr valign="top">
                                        <td valign="middle">
                                            <asp:Panel ID="pnlTaskCommands" runat="server">
                                                <table border="0" cellspacing="0" cellpadding="2" width="20%">
                                                    <tr>
                                                        <td>
                                                            <asp:Button ID="cmdAccept" runat="server" onclick="cmdAccept_Click"></asp:Button>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="cmdDecline" runat="server" onclick="cmdDecline_Click"></asp:Button>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="cmdComplete" runat="server" onclick="cmdComplete_Click"></asp:Button>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="cmdForward" runat="server" onclick="cmdForward_Click"></asp:Button>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="cmdDelete" runat="server" onclick="cmdDelete_Click"></asp:Button>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="cboTaskDetailFolder" runat="server" Width="150px"></asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="cmdTaskMoveTo" runat="server" onclick="cmdTaskMoveTo_Click"/>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="cmdStopRecurring" runat="server" onclick="cmdStopRecurring_Click"/>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                         </td>
                                    </tr>
                                    <tr>
                                        <td valign="top">
                                            <table border="0" cellspacing="1" cellpadding="5" width="100%">
                                                <tr valign="top">
                                                    <td width="10%" align="left">
                                                        <asp:Label ID="lblFromLabel" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                    </td>
                                                    <td width="2%" align="left">
                                                        <b>:</b>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblFrom" runat="server" SkinID="FieldText"></asp:Label>
                                                    </td>
                                                    <td width="10%" align="left">
                                                        <asp:Label ID="lblStatusLabel" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                    </td>
                                                    <td width="2%" align="left">
                                                        <b>:</b>
                                                    </td>
                                                    <td width="35%">
                                                        <asp:Label ID="lblStatus" runat="server" SkinID="FieldText"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr valign="top">
                                                    <td width="10%" align="left">
                                                        <asp:Label ID="lblDateSentLabel" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                    </td>
                                                    <td width="2%" align="left">
                                                        <b>:</b>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblDateSent" runat="server" SkinID="FieldText"></asp:Label>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lblPriorityLabel" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                    </td>
                                                    <td width="2%" align="left">
                                                        <asp:Label ID="lblColon" runat="server" Text=":" SkinID="FieldText"></asp:Label>
                                                    </td>
                                                    <td valign="top">
                                                        <asp:Label ID="lblPriority" runat="server" SkinID="FieldText"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr valign="top">
                                                    <td align="left" width="10%">
                                                        <asp:Label ID="lblDueDateLabel" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                    </td>
                                                    <td align="left" width="2%">
                                                        <b>:</b>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblDueDate" runat="server" SkinID="FieldText"></asp:Label>
                                                    </td>
                                                    <td align="left" width="10%">
                                                        <asp:Label ID="lblRepeatLabel" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                    </td>
                                                    <td align="left" width="2%">
                                                        <b>:</b>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblRepeat" runat="server" SkinID="FieldText"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr valign="top">
                                                    <td width="10%" align="left">
                                                        <asp:Label ID="lblTaskTileLabel" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                    </td>
                                                    <td width="2%" align="left">
                                                        <b>:</b>
                                                    </td>
                                                    <td colspan="4">
                                                        <asp:Label ID="lblTaskTile" runat="server" SkinID="FieldText"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr valign="top">
                                                    <td colspan="6" height="5">
                                                        <asp:Label ID="lblMsgBody" runat="server" SkinID="FieldText"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr valign="top">
                                                    <td colspan="6">
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>  
                                </div>                          
                            </td>
                            </tr>
                            </table>
                            </asp:Panel>
                    </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height:10px;">
        <td>
        </td>
        </tr> 
    </table>
</asp:Content>
