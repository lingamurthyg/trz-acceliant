<%@ Page Title="" Language="C#" MasterPageFile="Document.Master" AutoEventWireup="true"
    CodeBehind="MasterContent.aspx.cs" Inherits="Acceliant.Documents.MasterContent" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<%@ MasterType VirtualPath="Document.Master" %>
<asp:Content ID="MasterContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function ValidateDocSubFolderChange(strcboStatusClientID, strMsgDeleteConfirmation, checkstate, strMsgLockDelete) {
            var SelectedStatus;
            var objcboStatus;
            objcboStatus = document.getElementById(strcboStatusClientID);
            SelectedStatus = objcboStatus.value;
            var strMsg = SelectedStatus.split('*');
            if (strMsg[0] == "6") {
                if (confirm(strMsgDeleteConfirmation)) {
                    if (checkstate == "O") {
                        alert(strMsgLockDelete);
                        objcboStatus.selectedIndex = "-1";
                        return false;
                    }
                    else {
                        return true;
                    }
                }
                else {
                    objcboStatus.selectedIndex = "-1";
                    return false;
                }
            }
            else
                return true;
        }
          function ClientCheck(pstrType, gridView, strMsgCheckBox) {
              var valid = false;
              var strMsg = strMsgCheckBox.split("*");
              var gv = document.getElementById(gridView);
              var inputList = gv.getElementsByTagName("input");
              for (var i = 0; i < inputList.length; i++) {
                  if (inputList[i].type == "checkbox" && inputList[i].checked) {
                      valid = true;
                      break;
                  }
              }
            if (!valid) {
                document.getElementById('<%=lblErrorMessage.ClientID%>').innerHTML = strMsg[0];
            }
            if (pstrType == "Delete") {
                var objMsg;
                if (valid) {
                    objMsg = confirm(strMsg[1]);
                    if (objMsg == false) {
                        valid = false;
                    }
                    else {
                        valid = true;
                    }
                }
            }
            return valid;
        }
        var TotalChkBx = 0;
        var Counter = 0;
        function HeaderClick(chkHeader, dbgMasterContent) {
            var grid = document.getElementById(dbgMasterContent);
            TotalChkBx = parseInt(grid.rows.length) - 1;
            var CheckBox = document.getElementById(chkHeader);
            var TargetChildControl = "chkSelect";
            var cell;
            var cell1;
            var UserId;
            var UserName;
            if (grid.rows.length > 0) {
                for (i = 1; i < grid.rows.length; i++) {
                    cell = grid.rows[i].cells[0];
                    cell1 = grid.rows[i].cells[1];
                    for (j = 0; j < cell.childNodes.length; j++) {
                        if (cell.childNodes[j].type == "checkbox") {
                            cell.childNodes[j].checked = CheckBox.checked;
                        }
                    }
                }
            }
            Counter = CheckBox.checked ? TotalChkBx : 0;
        }
        function divexpandcollapse(divname, imgname) {
            var div = document.getElementById(divname);
            var img = document.getElementById(imgname);
            if (div.style.display == "none") {
                div.style.display = "inline";
                img.src = "../Images/nodeopen.png";
            } else {
                div.style.display = "none";
                img.src = "../Images/nodeclose.png";
            }
        }

        function NodeExpand(imgName, strRowId, strCount) {
            var strRow;
            for (i = 1; i <= parseInt(strCount) ; i++) {
                strRow = strRowId + i;
                if (document.getElementById(imgName).style.display == "none") {
                    document.getElementById(imgName).style.display = "block";
                    document.getElementById(imgName).src = "../Images/nodeopen.png";
                } else {
                    document.getElementById(strRow).style.display = "none";
                    document.getElementById(imgName).src = "../Images/nodeclose.png";
                }
            }
        }

        function checkAll(chkid) {
            var chk = document.getElementById(chkid);
            var allchk = document.getElementsByName("contacts");
            for (var i = 0; i < allchk.length; i++) {
                allchk[i].checked = chk.checked;
            }
        }


        function doFolderAction(val) {
            if (val.value == "6*") {
                var gv;
                gv = document.getElementById('<%=dbgMasterContent.ClientID%>')
                for (var i = 0; i < gv.all.length; i++) {
                    var node = gv.all[i];
                    if (node != null && node.type == "checkbox") {
                        node.checked = true;
                    }
                }
                if (confirm('<%=strDeleteConfirmMsg%>')) {
                    document.getElementById('<%=hinhDeletedVal.ClientID%>').value = "1";
                    return true;
                }
                else {
                    document.getElementById('<%=hinhDeletedVal.ClientID%>').value = "0";
                    gv = document.getElementById('<%=dbgMasterContent.ClientID%>')
                    for (var i = 0; i < gv.all.length; i++) {
                        var node = gv.all[i];
                        if (node != null && node.type == "checkbox") {
                            node.checked = false;
                        }
                    }

                    return false;
                }
            }
        }
        function PasteFolder(siteid, ErrMsg) {
            if (siteid == "" || siteid == "0") {
                alert(ErrMsg);
                return false;
            }
            return true;
        }

    </script>
    <%if ((Convert.ToString(ViewState["GFNonePermission"]) == "1" && strSiteID != null && strSiteID != "0") || ((Convert.ToString(ViewState["GFNonePermission"]) == "0" && Convert.ToString(ViewState["SiteNonePermission"]) == "1") && (strSiteID == null || strSiteID == "0")) || (Convert.ToString(ViewState["GFNonePermission"]) == "0" && Convert.ToString(ViewState["SiteNonePermission"]) == "0"))
      { %>
    <table style="width: 100%" border="0" cellpadding="0" cellspacing="0" align="center">
        <!-- Added for Top Menu start -->
        <tr>
            <td align="left" colspan="6">
                <div class="filters">
                    <table style="width: 100%;" align="left" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td align="left" valign="bottom" class="tdnowrap">
                                <div class="filters-active">
                                    <asp:Label ID="lblShowBy" runat="server" SkinID="ListStatus"></asp:Label>
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:RadioButton ID="radSite" runat="server" GroupName="CheckList" AutoPostBack="True"
                                        OnCheckedChanged="radSite_CheckedChanged" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:RadioButton ID="radInvestigator" runat="server" GroupName="CheckList" AutoPostBack="True"
                                        OnCheckedChanged="radInvestigator_CheckedChanged" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-label">
                                    <asp:Label ID="lblFilterName" SkinID="ListStatus" runat="server"></asp:Label>
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-label">
                                    <asp:TextBox ID="txtFilter" runat="server" Width="110"></asp:TextBox>
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-label">
                                    <asp:ImageButton ID="imbFilter" runat="server" OnClick="imbFilter_Click" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-label">
                                    <asp:Label ID="lblTotal" runat="server" SkinID="ListStatus"></asp:Label>
                                    <asp:Label ID="lblCount" runat="server" SkinID="ListStatus"></asp:Label>
                                </div>
                                <div class="filters-border">
                                </div>
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
        <tr style="height: 20px">
            <td colspan="6">&#160;
            </td>
        </tr>
        <tr>
            <td align="left" colspan="5">
                <table style="width: 97%" align="center" cellpadding="3" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 3%">
                                        <img src="../images/document.png" class="pageImage dyn-color" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 15%;" class="tdnowrap">
                                        <asp:Label ID="lblModuleName" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td style="width: 10%" class="tdnowrap" align="right">
                                        <asp:Label ID="lblSelectedOption" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="left" style="width: 75%;" colspan="3">
                                        <asp:DropDownList ID="cboSiteList" runat="server" Width="100px" AutoPostBack="True"
                                            OnSelectedIndexChanged="cboSiteList_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>

                    </tr>
                    <tr style="height: 20px">
                        <td colspan="6">&#160;
                        </td>
                    </tr>
                    <!-- Added for Top Menu End -->
                    <tr>
                        <td colspan="4">
                            <table style="width: 100%" cellpadding="0" cellspacing="0" border="0" align="center"
                                class="table_border">
                                <tr>
                                    <td colspan="2" style="width: 50%">
                                        <asp:Label ID="lblErrorMessage"  runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                                <tr class="subheader dyn-color">
                                    <td>
                                        <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="tdnowrap" align="left" style="width: 5%">
                                                    <asp:Label ID="lblFolder" SkinID="DashboardText" runat="server"></asp:Label>
                                                </td>
                                                <td valign="middle" align="center" style="width: 10%">
                                                    <asp:DropDownList ID="cboGlobalOptions" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboGlobalOptions_SelectedIndexChanged"
                                                        onchange="javascript: doFolderAction(this)">
                                                    </asp:DropDownList>
                                                </td>
                                                <td valign="middle" align="center" class="tdnowrap" style="width: 5%">
                                                    <asp:Label ID="lblPath" runat="server" SkinID="DashboardText"></asp:Label>
                                                </td>
                                                <td align="left" class="tdnowrap" style="width: 30%">
                                                    <asp:Panel ID="pnlPath" runat="server" Width="250px">
                                                    </asp:Panel>
                                                </td>
                                                <td style="width: 40%">&nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td style="width: 47%">&nbsp;
                                    </td>
                                    <td>
                                        <table style="width: 100%" cellpadding="2" cellspacing="0" border="0" align="right">
                                            <tr>
                                                <td>
                                                    <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="cmdCopy" runat="server" OnClick="cmdCopy_Click" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="cmdMove" runat="server" OnClick="cmdMove_Click" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="cmdDelete" runat="server" OnClick="cmdDelete_Click" />
                                                </td>
                                                <td>
                                                    <asp:Button ID="cmdPaste" runat="server" OnClick="cmdPaste_Click" />
                                                </td>
                                                <td>
                                                    <asp:ImageButton ID="imbClipbpoard" runat="server" Height="17px" OnClick="imbClipbpoard_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="height: 3px;">
                                    <td></td>
                                </tr>
                                <!-- Grid to display Folder details -->
                                <tr>
                                    <td colspan="4" align="center">
                                        <asp:GridView ID="dbgMasterContent" runat="server" SkinID="RegularGridView" Width="100%"
                                            OnRowDataBound="dbgMasterContent_RowDataBound" ShowHeaderWhenEmpty="True">
                                            <Columns>
                                                <asp:TemplateField ItemStyle-Width="3%" ItemStyle-HorizontalAlign="Center">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4" border="0" align="center">
                                                            <tr>
                                                                <td>
                                                                    <asp:CheckBox ID="chkHeader" runat="server" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td></td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkSelect" runat="server" /><asp:HiddenField ID="hinhSelectID"
                                                            runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-Width="25%">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtFilter" runat="server"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:LinkButton ID="lnkHeaderName" runat="server" CommandName="Sort" CommandArgument="REPORTNAME"
                                                                        SkinID="GridHeaderLink"></asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Image ID="imgFolder" runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:HyperLink ID="lnkName" runat="server"></asp:HyperLink>
                                                                </td>
                                                                <td>
                                                                    <asp:Image ID="imgLock" runat="server" Visible="false" />
                                                                </td>
                                                                <td>
                                                                    <asp:HiddenField ID="hinhFolderID" runat="server" />
                                                                    <asp:HiddenField ID="hinhSiteID" runat="server" />
                                                                    <asp:HiddenField ID="hinhDispType" runat="server" />
                                                                    <asp:HiddenField ID="hinhDocId" runat="server" />
                                                                    <asp:HiddenField ID="hinhLatestVerID" runat="server" />
                                                                    <asp:HiddenField ID="hinhDocName" runat="server" />
                                                                    <asp:HiddenField ID="hinhCheckState" runat="server" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-Width="10%">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>&nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblHeaderVersion" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Image ID="imgDiv" runat="server" />
                                                                    <asp:Label ID="lblVersion" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-Width="15%">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>&nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblHeaderOptions" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:DropDownList ID="cboSubFolderOptions" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboSubFolderOptions_SelectedIndexChanged">
                                                                    </asp:DropDownList>
                                                                    <asp:DropDownList ID="cboDocSubFolderOptions" runat="server" AutoPostBack="True"
                                                                        OnSelectedIndexChanged="cboDocSubFolderOptions_SelectedIndexChanged">
                                                                    </asp:DropDownList>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-Width="23%">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>&nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblHeaderDescription" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblDescription" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-Width="24%">
                                                    <HeaderTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>&nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblHeaderDateTime" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <table cellspacing="4" border="0">
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblDateTimeUser" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>

                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-Width="0.1%">
                                                    <ItemTemplate>
                                                        <tr>
                                                            <td colspan="100%">
                                                                <div id="div<%# Eval("DOCID") %>" style="display: none; position: relative; left: -20px; overflow: auto">
                                                                    <asp:GridView ID="dbgDocVersions" HorizontalAlign="Right" runat="server" OnRowDataBound="dbgDocVersions_RowDataBound"
                                                                        OnRowCommand="dbgDocVersions_RowCommand" SkinID="RegularGridView" Width="70%" CellPadding="2">
                                                                        <Columns>
                                                                            <asp:TemplateField ItemStyle-Width="2%" ItemStyle-HorizontalAlign="Center">
                                                                                <ItemTemplate>
                                                                                    <asp:CheckBox ID="chkDocVersionSelect" runat="server" /><asp:HiddenField ID="hinhSelectIDFile"
                                                                                        runat="server" />
                                                                                </ItemTemplate>
                                                                                <ItemStyle Width="2%"></ItemStyle>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField ItemStyle-Width="5%">
                                                                                <HeaderTemplate>
                                                                                    <table cellspacing="4" border="0">
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Label ID="lblDocName" runat="server"></asp:Label>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <table cellspacing="4" border="0">
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Image ID="imgDocVersion" runat="server" />
                                                                                                <asp:HyperLink ID="lnkDocVersionName" runat="server" Font-Underline="True"></asp:HyperLink>
                                                                                                <asp:Image ID="imgDocVersionLock" runat="server" Visible="false" />
                                                                                                <asp:HiddenField ID="hinhDocVersionDocId" runat="server" />
                                                                                                <asp:HiddenField ID="hinhDocVersionLatestVerID" runat="server" />
                                                                                                <asp:HiddenField ID="hinhDocVersionCheckState" runat="server" />
                                                                                                <asp:HiddenField ID="hinhDocVersionName" runat="server" />
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>

                                                                                </ItemTemplate>
                                                                                <ItemStyle Width="10%"></ItemStyle>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField ItemStyle-Width="5%">
                                                                                <HeaderTemplate>
                                                                                    <table cellspacing="4" border="0">
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Label ID="lblDocVersionNumber" runat="server"></asp:Label>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <table cellspacing="4" border="0">
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Label ID="lblDocumentVersion" runat="server"></asp:Label>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>

                                                                                </ItemTemplate>
                                                                                <ItemStyle Width="10%"></ItemStyle>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField ItemStyle-Width="10%">
                                                                                <HeaderTemplate>
                                                                                    <table cellspacing="4" border="0">
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Label ID="lblDocCopy" runat="server"></asp:Label>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <table cellspacing="4" border="0">
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:ImageButton ID="imbCopy" CommandName="Copy" CommandArgument='<%# Eval("DOCID")%>'
                                                                                                    runat="server" />
                                                                                                <asp:HiddenField ID="hinhCopyValue" runat="server" />
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>

                                                                                </ItemTemplate>
                                                                                <ItemStyle Width="5%"></ItemStyle>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField ItemStyle-Width="10%">
                                                                                <HeaderTemplate>
                                                                                    <table cellspacing="4" border="0">
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Label ID="lblDocDescription" runat="server"></asp:Label>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <table cellspacing="4" border="0">
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Label ID="lblDocVersionDescription" runat="server"></asp:Label>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </ItemTemplate>
                                                                                <ItemStyle Width="10%"></ItemStyle>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField ItemStyle-Width="10%">
                                                                                <HeaderTemplate>
                                                                                    <table cellspacing="4" border="0">
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Label ID="lblDocDateTime" runat="server"></asp:Label>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <table cellspacing="4" border="0">
                                                                                        <tr>
                                                                                            <td>
                                                                                                <asp:Label ID="lblDocVersionDateTimeUser" runat="server"></asp:Label>
                                                                                            </td>
                                                                                        </tr>
                                                                                    </table>

                                                                                </ItemTemplate>
                                                                                <ItemStyle Width="10%"></ItemStyle>
                                                                            </asp:TemplateField>
                                                                        </Columns>
                                                                    </asp:GridView>
                                                                </div>
                                                            </td>
                                                        </tr>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <!-- Grid for folder display ends here -->
                                <tr>
                                    <td colspan="4">
                                        <table width="100%" cellpadding="2" cellspacing="0" align="center">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblReportNameSearchResult" SkinID="Note" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">&nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <% 
      }
      else
      {
        %>
        <tr>
            <td align="center">
                <asp:Label ID="lblGlobalPermission" runat="server"></asp:Label>
            </td>
        </tr>
        <% } %>
    </table>
    <asp:HiddenField ID="hinhFolderPath" runat="server" />
    <asp:HiddenField ID="hinhDocVersion" runat="server" />
    <asp:HiddenField ID="hinhDeletedVal" runat="server" />
</asp:Content>
