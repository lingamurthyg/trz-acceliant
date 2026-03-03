<%@ Page Title="" Language="C#" MasterPageFile="Queries.master" AutoEventWireup="true" CodeBehind="QueryList.aspx.cs" Inherits="Acceliant.Queries.QueryList" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="QueriesListContent" ContentPlaceHolderID="cphPageContent" runat="server">
      <script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
    <script language="javascript" type="text/javascript">
        //function ValidateSearch(txtUserName, strMsgUserSearchNoSpecialChars) {
        //    var ctlUserName;
        //    ctlUserName = document.getElementById(txtUserName);
        //    return IsValidWildCardSearch(ctlUserName, strMsgUserSearchNoSpecialChars);
        //}
        function QueryWorkFlow(strQueryID, GlobalUpdateID) {
            var URLParams;
            URLParams = "../Queries/QueryWorkFlow.aspx?QueryId=" + strQueryID + "&GlobalUpdateID=" + GlobalUpdateID;
            //window.open(URLParams, "USERLIST", "scrollbars=yes,resizable=yes,toolbar=no,menubar=0");
            ShowPopup(1100, 550, URLParams);
            return false;
        }
        function ChangeStatus() {
            var URLParams;
            var SelectedQuerylist;
            SelectedQuerylist = "";
            var PageType;
            var ValueSelected = 0;
            var cboAction = document.getElementById('<%=cboAction.ClientID%>');
            PageType = cboAction.value;
            if (PageType == 'Select')
                return;
            var grid = document.getElementById('<%=dbgQueryList.ClientID%>');
            var lblMessage = document.getElementById('<%=lblMessage.ClientID%>');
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
                            if (cell.childNodes[j].checked) {
                                ValueSelected = 1;
                            }
                            else {
                                ValueSelected = 0;
                            }
                        }
                        if (cell.childNodes[j].type == "hidden" && ValueSelected == 1) {
                            SelectedQuerylist = SelectedQuerylist + cell.childNodes[j].value + ',';
                            ValueSelected = 0;
                        }
                    }
                }
            }
            if (SelectedQuerylist != "") {
                lblMessage.innerHTML = '';
                lblMessage.style.display = 'none';
                SelectedQuerylist = SelectedQuerylist.substr(0, SelectedQuerylist.length - 1);
                if (PageType == 'PrintDraft' || PageType == 'PrintFinal' || PageType == 'Fax')
                    URLParams = "../Queries/PrintDraftandFinal.aspx?SELETEDQUERYIDLIST=" + SelectedQuerylist + "&PageType=" + PageType;
                else
                    URLParams = "../Queries/ChangeQueryStatus.aspx?SELETEDQUERYIDLIST=" + SelectedQuerylist + "&PageType=" + PageType;
                ShowPopup(720, 400, URLParams);
                cboAction.selectedIndex = 0;
                return false;
            }
            else {
                lblMessage.style.display = 'block';
                lblMessage.innerHTML = '<%=strSelectatLeastOneQuery%>';
                cboAction.selectedIndex = 0;
            }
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
        window.onload = function () {
            window.scrollTo(0, 0);
        };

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
                            <table cellpadding="2" cellspacing="0">
                            <tr>
                            <td>
                                <asp:DropDownList ID="cboAction" runat="server">
                                </asp:DropDownList>
                            </td>
                            <td>
                               <%-- <asp:Label ID="lblScreening" runat="server" SkinId="Note"></asp:Label>--%>
                            </td>
                            </tr>
                            </table>
                            </td>
                            <td align="right">
                            <table cellpadding="2" cellspacing="0">
                                <tr>
                                    <td>
                                        <asp:Button ID="cmdFilter" runat="server" Text="Button" OnClick="cmdFilter_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdReset" runat="server" Text="Button" OnClick="cmdReset_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdBackToSection" runat="server" onclick="cmdBackToSection_Click" />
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
                                    <asp:TemplateField SortExpression="SITEIDENTIFIER">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtSite" runat="server" Width="60%"></asp:TextBox>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkSite" runat="server" SkinID="GridHeaderLink" CommandName="Sort" ></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSite" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="INVNAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtInvestigator" runat="server" Width="60%"></asp:TextBox>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkInvestigator" runat="server" SkinID="GridHeaderLink" CommandName="Sort" ></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>

                                        <ItemTemplate>
                                            <asp:Label ID="lblInvestogator" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="QUERYID">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtQueryID" runat="server" Width="60%"></asp:TextBox>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkQueryID" runat="server" SkinID="GridHeaderLink" CommandName="Sort"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lkbQueryID" runat="server" SkinID="GridRowLink"></asp:LinkButton>
                                            <asp:Image ID="imgGlobalUpdate" runat="server" />
                                            <asp:HiddenField ID="hinhGlobalUpdate" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="PATIENTID">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtPatientID" runat="server" Width="70%"></asp:TextBox>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkPatientID" runat="server" SkinID="GridHeaderLink" CommandName="Sort"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblPatientID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="12%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SUBJECTINITIALS">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtInitials" runat="server" Width="50%"></asp:TextBox>
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkInitials" runat="server" SkinID="GridHeaderLink" CommandName="Sort"></asp:LinkButton>                                                                   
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
                                                        <asp:LinkButton id="lnkStatus" runat="server" SkinID="GridHeaderLink" CommandName="Sort"></asp:LinkButton>                                                                   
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
                                                        <asp:LinkButton id="lnkRuleName" runat="server" SkinID="GridHeaderLink" CommandName="Sort"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblRuleName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="14%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="DAYSOPENDATAORDER">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkDaysOpen" runat="server" SkinID="GridHeaderLink" CommandName="Sort"></asp:LinkButton>                                                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDaysOpen" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="9%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="QUERYDESCRIPTION">
                                        <HeaderTemplate>
                                            <table cellspacing="4">                                                          
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>  <tr>
                                                    <td>
                                                        <asp:LinkButton id="lnkDescription" runat="server" SkinID="GridHeaderLink" CommandName="Sort"></asp:LinkButton>                                                                   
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
