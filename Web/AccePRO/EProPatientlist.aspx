<%@ Page Title="" Language="C#" MasterPageFile="AccePRO.master" AutoEventWireup="true" CodeBehind="EProPatientlist.aspx.cs" Inherits="Acceliant.AccePRO.EProPatientlist" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="EProPatientlistContent" ContentPlaceHolderID="cphePRO" runat="server">
<script language="javascript" type="text/javascript">
    function OpenCreateSubjectWindow(qryString) {
        //var servertime = parent.parent.frames[1].document.forms['serverform'].servertime.value;
        //qryString += "&servertime=" + servertime;
        //var retVal = window.open("createEproSubject.aspx?" + qryString, "create", "RESIZE=0,WIDTH=500,HEIGHT=350,Top=200,Left=300");
        var fieldtest;
        fieldtest = 'createEproSubject.aspx?' + qryString;
        //var retVal = window.open("createEproSubject.aspx?" + qryString, "create", "RESIZE=0,WIDTH=500,HEIGHT=350,Top=200,Left=300");
        ShowPopup(700, 400, fieldtest);
        return false;
    }
    function showPatientDet(qryString) {
        var fieldtest;
        fieldtest = 'EproPatientDet.aspx?' + qryString;
        ShowPopup(700, 400, fieldtest);
        //window.open("EproPatientDet.aspx?" + qryString, "patientDet", "RESIZE=0,WIDTH=400,HEIGHT=500,scrollbars=yes,Top=200,Left=200");

        return false;
    }
    // Added by SPerumal for CR#1415 - Start
    function validateFilters(txtFirstName, txtLastName, txtAddress, txtCity, txtState, txtMobile, txtSSN, txtSitename) {
        var objtxtMobile = document.getElementById(txtMobile);
        if (objtxtMobile.value != "") {
            if (ValidateMobile(objtxtMobile.value) == false) {
                alert("<%=stralertNumValMob%>");
                objtxtMobile.value = "";
                objtxtMobile.focus();
                return false;
            }
        }
        var objtxtFirstName = document.getElementById(txtFirstName);
        if (objtxtFirstName.value != "") {
            if (!ValidateName(objtxtFirstName.value)) {
                alert("<%=stralertAlphaFirName%>");
                objtxtFirstName.value = "";
                objtxtFirstName.focus();
                return false;
            }
        }
        var objtxtLastName = document.getElementById(txtLastName);
        if (objtxtLastName.value != "") {
            if (!ValidateName(objtxtLastName.value)) {
                alert("<%=stralertAlphaLastName%>");
                objtxtLastName.value = "";
                objtxtLastName.focus();
                return false;
            }
        }
        var objtxtAddress = document.getElementById(txtAddress);
        if (objtxtAddress.value != "") {
            if (IsStreetAlphaNumeric(objtxtAddress.value) == false) {
                alert("<%=stralertAlphaNumAdd%>");
                objtxtAddress.value = "";
                objtxtAddress.focus();
                return false;
            }
        }
        var objtxtCity = document.getElementById(txtCity);
        if (objtxtCity.value != "") {
            if (HasSpecialCharactersAndNumbers(objtxtCity.value) == false) {
                alert("<%=stralertAlphaCity%>");
                objtxtCity.value = "";
                objtxtCity.focus();
                return false;
            }
        }
        var objtxtState = document.getElementById(txtState);
        if (objtxtState.value != "") {
            if (HasSpecialCharactersAndNumbers(objtxtState.value) == false) {
                alert("<%=stralertAlphaState%>");
                objtxtState.value = "";
                objtxtState.focus();
                return false;
            }
        }
        var objtxtSitename = document.getElementById(txtSitename);
        if (objtxtSitename.value != "") {
            if (!ValidateName(objtxtSitename.value)) {
                alert("<%=stralertAlphaNumSite%>");
                objtxtSitename.value = "";
                objtxtSitename.focus();
                return false;
            }
        }
        var objtxtSSN = document.getElementById(txtSSN);
        if (objtxtSSN.value != "") {
            if (HasSpecialCharactersAndNumbers(objtxtSSN.value) == false) {
                alert("<%=stralertAlphaNumSSN%>");
                objtxtSSN.value = "";
                objtxtSSN.focus();
                return false;
            }
        }
        return true;
    }

    function IsNumeric(obj) {
        re = /[0-9*]/gi;
        var temp = obj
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
                            <img src="../images/ListPageIcon.png" style="width:22px;height:22px;" />
                            </td>
                            <td valign="bottom" align="left" style="width: 27%;">
                                <asp:Label ID="lblPatientListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                        <asp:Label ID="lblMessage" runat="server" SkinId="MandatoryText"></asp:Label>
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
                           <asp:GridView ID="dbgEproList" runat="server" SkinID="RegularGridView" Width="100%" 
                                OnRowDataBound="dbgEproList_RowDataBound" OnRowCommand="dbgEproList_RowCommand"
                                AllowSorting="True" OnRowUpdating="dbgEproList_RowUpdating" OnSorting="SortGrid"
                                ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField SortExpression="FirstName">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtFirstName" runat="server" Width="70%"></asp:TextBox>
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
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="Lastname">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtLastName" runat="server" Width="70%"></asp:TextBox>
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
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="Address">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtAddress" runat="server" Width="70%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbAddress" runat="server" CommandName="Sort" CommandArgument="Address" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                        </ItemTemplate>
                                        <HeaderStyle Width="14%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="City">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtCity" runat="server" Width="70%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbCity" runat="server" CommandName="Sort" CommandArgument="City" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                        </ItemTemplate>
                                        <HeaderStyle Width="9%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="State">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtState" runat="server" Width="80%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbState" runat="server" CommandName="Sort" CommandArgument="State" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                        </ItemTemplate>
                                        <HeaderStyle Width="9%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="Mobile">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtMobile" runat="server" Width="70%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbMobile" runat="server" CommandName="Sort" CommandArgument="Mobile" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblMobile" runat="server" SkinId="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="8%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SSN">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtSSN" runat="server" Width="70%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbSSN" runat="server" CommandName="Sort" CommandArgument="SSN" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSSN" runat="server" SkinId="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="8%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SITEID">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtSitename" runat="server" Width="80%"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbSitename" runat="server" CommandName="Sort" CommandArgument="SITEID" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSitename" runat="server" SkinId="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="STATUS">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbStatus" runat="server" CommandName="Sort" CommandArgument="STATUS" SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                        <table cellpadding="2">
                                        <tr>
                                        <td>
                                            <asp:ImageButton ID="imgPatientDet" runat="server" ImageAlign="AbsBottom" ImageUrl="..\images\icon_view.png" ToolTip="" />
                                        </td>
                                        <td>
                                            <asp:Button ID="btnAccept" runat="server" CommandName="ACCEPT" CommandArgument='<%# Eval("PatientID")%>' />
                                        </td>
                                        <td>
                                            <asp:Button ID="btnReject" runat="server" CommandName="REJECT" CommandArgument='<%# Eval("PatientID")%>' />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblReject" runat="server" SkinID="Mandatory" Visible="False"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblStatus" runat="server" Visible="False" Text='<%# Eval("Status")%>'></asp:Label>
                                            <asp:Label ID="lblPatientID" runat="server" Visible="False" Text='<%# Eval("PatientID")%>'></asp:Label>
                                        </td>
                                        </tr>
                                        </table>
                                        </ItemTemplate>
                                        <HeaderStyle Width="14%" />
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
       <input id="hdnRefreshFlag" type="hidden" runat="server"/>
       <input id="hinhSortFlag" type="hidden" runat="server"/>
</asp:Content>
