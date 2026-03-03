<%@ Page Title="" Language="C#" MasterPageFile="AccePRO.master" AutoEventWireup="true" CodeBehind="EProUsers.aspx.cs" Inherits="Acceliant.AccePRO.EProUsers" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="EProUsersContent" ContentPlaceHolderID="cphePRO" runat="server">
<script language="javascript" type="text/javascript">
    function validateFilters(txtLoginID, txtFirstName, txtLastName, txtEmailID, txtSitename) {
        var objtxtLoginID = document.getElementById(txtLoginID);
        if (objtxtLoginID.length > 0) {
            if (SpecialCharacterValidation(objtxtLoginID.value) == true) {
                alert("<%=strLoginIDFilter%>");
                objtxtLoginID.value = "";
                objtxtLoginID.focus();
                return false;
            }
        }
        var objtxtFirstName = document.getElementById(txtFirstName);
        if (objtxtFirstName.length > 0) {
            if (SpecialCharacterValidation(objtxtFirstName.value) == true) {
                alert("<%=strFirstNameFilter%>");
                objtxtFirstName.value = "";
                objtxtFirstName.focus();
                return false;
            }
        }
        var objtxtLastName = document.getElementById(txtLastName);
        if (objtxtLastName.length > 0) {
            if (SpecialCharacterValidation(objtxtLastName.value) == true) {
                alert("<%=strLastNameFilter%>");
                objtxtLastName.value = "";
                objtxtLastName.focus();
                return false;
            }
        }
        var objtxtMailID = document.getElementById(txtEmailID);
        if (objtxtMailID.length > 0) {
            if (SpecialCharacterValidation(objtxtMailID.value) == true) {
                alert("<%=strEmailIDFilter%>");
                objtxtMailID.value = "";
                objtxtMailID.focus();
                return false;
            }
        }
        var objtxtSitename = document.getElementById(txtSitename);
        if (objtxtSitename.length > 0) {
            if (SpecialCharacterValidation(objtxtSitename.value) == true) {
                alert("<%=strSiteNameFilter%>");
                objtxtSitename.value = "";
                objtxtSitename.focus();
                return false;
            }
        }
    }

    //Addition ends
    function IsNumeric(obj) {
        re = /[0-9*]/gi;
        var temp = obj
        newstr = temp.replace(re, "");
        if (newstr.length == 0)
            return true;
        else
            return false;
    }
    function IsAlphaNumeric(pValue) {
        re = /[A-Za-z0-9-*_@.]/gi;
        var temp = pValue
        newstr = temp.replace(re, "");
        if (newstr.length == 0)
            return true;
        else
            return false;
    }
   
</script>
    <table style="width:100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
        {
        %>
        <tr style="height:30px">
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
                            <img src="../images/ListPageIcon.png" style="width:22px;height:22px;"/>
                            </td>
                            <td valign="bottom" align="left" style="width: 27%;">
                                <asp:Label ID="lblHeader" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                        <asp:Label ID="lblMessage" runat="server" SkinId="Mandatory"></asp:Label>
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
                        <asp:GridView ID="dbgEproList" runat="server" Width="100%" SkinID="RegularGridView"
                                OnRowDataBound="dbgEproList_RowDataBound" OnRowCommand="dbgEproList_RowCommand"
                                AllowSorting="True" OnRowUpdating="dbgEproList_RowUpdating" OnSorting="SortGrid" ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField SortExpression="LOGINID">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtLoginID" runat="server" Width="100px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbLoginID" runat="server" CommandName="Sort" CommandArgument="LOGINID" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <HeaderStyle Width="15%" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblLoginID" runat="server" SkinId="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="FirstName">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtFirstName" runat="server" Width="100px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbFirstName" runat="server" CommandName="Sort" CommandArgument="FirstName" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                        </ItemTemplate>
                                        <HeaderStyle Width="15%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="Lastname">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtLastName" runat="server" Width="100px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbLastName" runat="server" CommandName="Sort" CommandArgument="Lastname" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                        </ItemTemplate>
                                        <HeaderStyle Width="15%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="EMAILID">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtEmailID" runat="server" Width="100px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbEmailID" runat="server" CommandName="Sort" CommandArgument="EMAILID" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%" />
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Timezone" Visible="False">
                                    </asp:BoundField>
                                    <asp:TemplateField SortExpression="Sitename">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtSitename" runat="server" Width="100px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbSitename" runat="server" CommandName="Sort" CommandArgument="Sitename" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSitename" runat="server" SkinId="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="15%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="ISACTIVE">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:DropDownList ID="ddlStatusHeader" runat="server" Width="100px" ToolTip="">
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbStatus" runat="server" CommandName="Sort" CommandArgument="ISACTIVE" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddlStatus" runat="server">
                                            </asp:DropDownList>
                                            &nbsp;<asp:ImageButton ID="imgBtnUpdate" runat="server" CommandName="UPDATE" Height="20px"
                                                ImageAlign="AbsBottom" ImageUrl="../Images/updateimage.png" ToolTip="" CommandArgument='<%# Eval("LOGINID")%>' />
                                            <asp:Label ID="lblStatus" runat="server" Visible="False" Text='<%# Eval("ISACTIVE")%>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="20%" />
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
                    <tr style="height:30px;">
                        <td valign="middle">
                            <table style="width: 99%" align="center" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td align="left" valign="middle">
                                        <asp:Label ID="lblUserNameSearchResult" runat="server" SkinID="Note"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhSortFlag" runat="server" />
</asp:Content>
