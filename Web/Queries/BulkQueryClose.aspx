
<%@ Page Title="" Language="C#" MasterPageFile="Queries.master" AutoEventWireup="true" CodeBehind="BulkQueryClose.aspx.cs" Inherits="Acceliant.Queries.BulkQueryClose" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="QueriesListContent" ContentPlaceHolderID="cphPageContent" runat="server">
    <script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
       <script language="javascript" type="text/javascript">
           function ClientValidationComments(val, args) {
               var errorMessage = document.getElementById('<%=hinhCommentsErrMsg.ClientID%>').value;
               var objComments = document.getElementById('txtComments');
               if (args.Value.length == 0) {
                   val.errormessage = errorMessage;
                   objComments.className = 'ValidtionStyle';
                   args.IsValid = false;
               }
               else {
                   args.IsValid = true;
                   objComments.className = 'textBox';
                   parent.document.getElementById("hinhRefreshWindow").value = "1";
               }
               return;
           }
           function ValidateSearch(txtUserName, strMsgUserSearchNoSpecialChars) {
               var ctlUserName;
               ctlUserName = document.getElementById(txtUserName);
               return IsValidWildCardSearch(ctlUserName, strMsgUserSearchNoSpecialChars);
           }
           function QueryWorkFlow(strQueryID, GlobalUpdateID) {
               var URLParams;
               URLParams = "../Queries/QueryWorkFlow.aspx?QueryId=" + strQueryID + "&GlobalUpdateID=" + GlobalUpdateID;
               //window.open(URLParams, "USERLIST", "scrollbars=yes,resizable=yes,toolbar=no,menubar=0");
               ShowPopup(1100, 600, URLParams);
               return false;
           }
        var TotalChkBx = 0;
        var Counter = 0;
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
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/ListPageIcon.png" style="width:22px;height:22px;"  />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblQueryListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                        <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td valign="bottom">
                            <br />
                        </td>
                    </tr>
                    <!--
                     <tr>
                         <td valign="bottom">
                             &nbsp;&nbsp;<asp:label id="lblScreening" runat="server" SkinID="MandatoryText" Font-Bold="true"></asp:label>
                         </td>
                    </tr>-->
                </table>
            </td>
        </tr>
        <tr style="height: 10px;">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <span>
                    <asp:ValidationSummary ID="vsumBulkClose" runat="server" CssClass="mandatory" />
                </span>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText"></asp:Label>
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
                        <td class="subheader dyn-color" align="left">
                            <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                            <tr>
                            <td align="left">
                            <table style="width: 100%;" cellpadding="2" cellspacing="0">
                            <tr>
                            <td>
                                <asp:Label ID="lblComments" runat="server" SkinID="FieldBoldText"></asp:Label>   
                            </td>
                            <td>
                                <asp:HiddenField ID="hinhCommentsErrMsg" runat="server" />
                                <asp:TextBox ID="txtComments" runat="server" Width="70%" MaxLength="1024"></asp:TextBox>
                                <asp:CustomValidator ID="vcstComments" runat="server" ClientValidationFunction="ClientValidationComments" ControlToValidate="txtComments" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>                                                                            </td>
                            </tr>
                            </table>
                            </td>
                            <td align="right">
                            <table cellpadding="2" cellspacing="0">
                                <tr>
                                    <td>
                                        <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click" CausesValidation="False" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" CausesValidation="False" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdBulkQueryClose" runat="server" CausesValidation="True" OnClick="cmdBulkQueryClose_Click"/>
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdAuditTrial" runat="server" CausesValidation="False" OnClick="cmdAuditTrial_Click"/>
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
                            <div style="overflow: auto;">
                                <asp:GridView ID="dbgQueryList" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowDataBound="dbgQueryList_RowDataBound" AllowSorting="True" OnSorting="SortGrid"
                                ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkHeader" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" />
                                            <asp:HiddenField ID="hinhQueryId" runat="server" />
                                            
                                        </ItemTemplate>
                                        <HeaderStyle Width="3%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SITE">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtSite" runat="server" Width="60%"></asp:TextBox>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkSite" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="SITE"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSite" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="QueryID">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtQueryID" runat="server" Width="60%"></asp:TextBox>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkQueryID" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="QueryID"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblQueryID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            <asp:Image ID="imgGlobalUpdate" runat="server" />
                                            <asp:HiddenField ID="hinhGlobalUpdate" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="PatientID">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtPatientID" runat="server" Width="70%"></asp:TextBox>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkPatientID" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="PatientID"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblPatientID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="12%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="Initials">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtInitials" runat="server" Width="50%"></asp:TextBox>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkInitials" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="Initials"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblInitials" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="8%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="STATUS">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:DropDownList ID="cboStatus" runat="server">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkStatus" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="STATUS"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hinhStatusValue" runat="server" />
                                            <asp:Label ID="lblStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="RULENAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtRuleName" runat="server" Width="80%"></asp:TextBox>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkRuleName" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="RULENAME"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblRuleName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="14%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="VISIT">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkVisit" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="VISIT"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblVisit" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="9%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SECTION">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkSection" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="SECTION"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSection" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="9%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="DESCRIPTION">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkDescription" runat="server" SkinID="GridHeaderLink" CommandName="Sort" CommandArgument="DESCRIPTION"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDescription" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="18%" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            </div>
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
        <tr style="height: 40px;">
            <td>
            </td>
        </tr>
    </table>
    <input id="hinhRefreshWindow" type="hidden" />
    <input id="hinhRefreshURL" type="hidden" value="<%=strRefreshURL %>" />
</asp:Content>
