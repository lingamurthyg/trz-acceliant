<%@ Page Title="" Language="C#" MasterPageFile="Import.master" AutoEventWireup="true" CodeBehind="ImportLogList.aspx.cs" Inherits="Acceliant.Import.ImportLogList" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="QueriesListContent" ContentPlaceHolderID="cphImport" runat="server">
    <script language="javascript" type="text/javascript">
        var TotalChkBx = "<%=intCheckBoxDisplayCount%>";
        var Counter = 0;
        //function ValidateSearch(txtUserName, strMsgUserSearchNoSpecialChars) {
        //    var ctlUserName;
        //    ctlUserName = document.getElementById(txtUserName);
        //    return IsValidWildCardSearch(ctlUserName, strMsgUserSearchNoSpecialChars);
        //}
        function ShowPrintFile(strUrl) {
            var obtemp = open(strUrl, '', 'width=400,height=400,screenX=50,screenY=150,left=50,top=150,toolbar=1,resizable=1,scrollbars=1');
            return false;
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
            //TotalChkBx = parseInt(grid.rows.length) - 1;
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
            //TotalChkBx = parseInt(TargetBaseControl.rows.length) - 1;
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

        function ValidateSearch(txtCreatedBy, txtSubmittedBy, strMsgFilterNoSpecialChars) {
            var ctlSearch;
            if (document.getElementById(txtCreatedBy).value != "")
                ctlSearch = document.getElementById(txtCreatedBy);
            else if (document.getElementById(txtSubmittedBy).value != "")
                ctlSearch = document.getElementById(txtSubmittedBy);
            return IsValidWildCardSearch(ctlSearch, strMsgFilterNoSpecialChars);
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
                                <asp:Label ID="lblListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                    <tr style="height:20px;">
                    <td>
                        <span>
                            <asp:Label ID="lblErrorMessage" runat="server" SkinId="MandatoryText"></asp:Label>
                        </span>
                    </td>
                    </tr>        
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td class="subheader dyn-color" align="right">
                            <table cellpadding="2" cellspacing="2">
                                <tr>
                                    <td>
                                        <asp:Button ID="cmdDeleteData" runat="server" onclick="cmdDeleteData_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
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
                            <asp:GridView ID="dbgList" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowDataBound="dbgList_RowDataBound" AllowSorting="True" OnSorting="SortGrid"
                                ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkHeader" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" />
                                            <asp:HiddenField ID="hinhImportID" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="4%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="IMPORTID">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkImportID" runat="server" CommandName="Sort" CommandArgument="IMPORTID" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lkbImportID" runat="server" SkinID="GridRowLink"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle Width="7%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="CREATIONDATE">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkCreatedDateTime" runat="server" CommandName="Sort" CommandArgument="CREATIONDATE" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCreatedDateTime" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="12%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="CREATEDBY">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtCreatedBy" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkCreatedBy" runat="server" CommandName="Sort" CommandArgument="CREATEDBY" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblCreatedBy" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="12%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SUBMITTEDBY">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtSubmittedBy" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkSubmittedBy" runat="server" CommandName="Sort" CommandArgument="SUBMITTEDBY" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSubmittedBy" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="12%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="STATUS">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkStatus" runat="server" CommandName="Sort" CommandArgument="STATUS" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="12%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="FILENAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkFileName" runat="server" CommandName="Sort" CommandArgument="FILENAME" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblFileName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="12%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="MAPNAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkMapName" runat="server" CommandName="Sort" CommandArgument="MAPNAME" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblMapName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="CTVERSION">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkVersion" runat="server" CommandName="Sort" CommandArgument="CTVERSION" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblVersion" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="7%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="COMMENTS">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkComments" runat="server" CommandName="Sort" CommandArgument="COMMENTS" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblComments" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="11%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lkbLoadLog" runat="server" SkinID="GridRowLink"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle Width="15%" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                    <td>
                        <div class="table_footer"></div>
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
