<%@ Page Title="" Language="C#" MasterPageFile="Sites.Master" AutoEventWireup="true" CodeBehind="SiteList.aspx.cs" Inherits="Acceliant.Sites.SiteList" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="SiteListContent" ContentPlaceHolderID="cphSite" runat="server">
  <script language="javascript" type="text/javascript">
       
        function openOptionalSection(txtClientId, valClientId,imgBtnId) {
            var strSectionsIds;
            var strSectionNames;
            var fieldtest;
            strSectionNames = document.getElementById(txtClientId).innerText;           
            strSectionsIds = document.getElementById(valClientId).value;
            if (strSectionsIds == "") {
                strSectionNames = "";
            }
            fieldtest = 'OptionalSectionList.aspx?ctlId=' + valClientId + '&ctlTxt=' + txtClientId + '&SectionIds=' + strSectionsIds + '&SectionNames=' + strSectionNames + '&SelectionMode=M' + '&imgBtn=' + imgBtnId;
            ShowPopup(720, 400, fieldtest);
            return false;
        }
        function openStatusWindow(txtClientId, valClientId, imgBtnId) {
            var strStatus;
            var strStatusTxt;var strStatusExist;
            strStatusTxt = "";
            strStatus = document.getElementById(txtClientId);
            strStatusTxt = strStatus.options[strStatus.selectedIndex].innerHTML;
            strStatusExist = document.getElementById(valClientId).innerText;
            return false;         

        }
        function btnSaveCancelShow(lblOptions, lnkOptions, ddlStatus, lblStatus, txtInvName, lblInvName, saveBtn, cancelBtn, editBtn) {            
            document.getElementById(lnkOptions).style.display = '';
            document.getElementById(txtInvName).style.display = '';
            document.getElementById(ddlStatus).style.display = '';
            document.getElementById(saveBtn).style.display = '';
            document.getElementById(cancelBtn).style.display = '';
            document.getElementById(editBtn).style.display = 'none';
            document.getElementById(lblOptions).style.display = 'none';
            document.getElementById(lblInvName).style.display = 'none';
            document.getElementById(lblStatus).style.display = 'none';
            return false;
        }
        function btnEditShow(lblOptions, lnkOptions, ddlStatus, lblStatus, txtInvName, lblInvName, saveBtn, cancelBtn, editBtn) {
            document.getElementById(ddlStatus).style.display = 'none';
            document.getElementById(lnkOptions).style.display = 'none';
            document.getElementById(saveBtn).style.display = 'none';
            document.getElementById(cancelBtn).style.display = 'none';
            document.getElementById(txtInvName).style.display = 'none';
            document.getElementById(editBtn).style.display = '';
            document.getElementById(lblOptions).style.display = '';
            document.getElementById(lblInvName).style.display = '';
            document.getElementById(lblStatus).style.display = '';
            return false;
        }
        function getConfirmation()
        {
            var Decision = confirm("Are you sure want to delete this Site ?");
            if (Decision)
                return true;
            else
                return false;
        }
</script>   
    <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td align="left">
            <div class="filters" runat="server" id="divStatusFilter">
                <table style="width: 99%;" align="left" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td align="left" valign="bottom">
                                    <div class="filters-active">
                                        <asp:Label ID="lblStatus" runat="server" SkinId="ListStatus"></asp:Label></div>
                                    <div class="filters-border">
                                    </div>
                                    <div class="filters-active">
                                        <asp:CheckBox ID="chkAll" runat="server" 
                                            oncheckedchanged="chkAll_CheckedChanged" AutoPostBack="True" />
                                    </div>
                                    <div class="filters-border">
                                    </div>
                                    <div class="filters-active">
                                        <asp:CheckBox ID="chkOpen" runat="server" 
                                            oncheckedchanged="chkOpen_CheckedChanged" AutoPostBack="True" />
                                    </div>
                                    <div class="filters-border">
                                    </div>
                                    <div class="filters-active">
                                        <asp:CheckBox ID="chkActive" runat="server" 
                                            oncheckedchanged="chkActive_CheckedChanged" AutoPostBack="True" />
                                    </div>
                                    <div class="filters-border">
                                    </div>
                                    <div class="filters-active">
                                        <asp:CheckBox ID="chkEnrollmentClosed" runat="server" 
                                            oncheckedchanged="chkEnrollmentClosed_CheckedChanged" AutoPostBack="True" />
                                    </div>
                                    <div class="filters-border">
                                    </div>
                                    <div class="filters-active">
                                        <asp:CheckBox ID="chkSiteClosed" runat="server" 
                                            oncheckedchanged="chkSiteClosed_CheckedChanged" AutoPostBack="True" />
                                    </div>
                                    <div class="filters-border">
                                    </div>
                                
                        </td>
                    </tr>
                </table>
                </div>
            </td>
        </tr>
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
                                        <asp:Label ID="lblSiteListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
        <tr style="height: 10px;">
            <td>
                <asp:Label ID="lblMessage" runat="server" SkinID="Mandatory"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td class="subheader dyn-color" align="right">
                            <table border="0" cellpadding="0" cellspacing="3" style="width: 20%">
                                <tr valign="middle">
                                    <td align="right">
                                        <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click" />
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
                            <asp:GridView ID="dbgSiteList" runat="server" SkinID="RegularGridView" Width="100%" OnRowCommand="dbgSiteList_RowCommand"
                                OnRowDataBound="dbgSiteList_RowDataBound" AllowSorting="True" OnSorting="SortGrid"
                                ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField SortExpression="SITEIDENTIFIER">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtsiteid" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:LinkButton ID="lnkHeaderSiteID" runat="server" CommandName="Sort" CommandArgument="SITEIDENTIFIER"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSiteID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            <asp:HiddenField ID="hinhSiteID" runat="server" />    
                                            <asp:HyperLink ID="lnkSiteID" runat="server" SkinID="GridLink"></asp:HyperLink>                                                                              
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SITENAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtsitename" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:LinkButton ID="lnkHeaderSiteName" runat="server" CommandName="Sort" CommandArgument="SITENAME"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSiteName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SITECRFVERSION">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtversionid" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:LinkButton ID="lnkHeaderVersion" runat="server" CommandName="Sort" CommandArgument="SITECRFVERSION"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblVersionID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                          <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SITETYPE">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtSiteType" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:LinkButton ID="lnkHeaderType" runat="server" CommandName="Sort" CommandArgument="SITETYPE"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSiteType" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                         <HeaderStyle Width="10%" />
                                    </asp:TemplateField>                                                   

                                    <asp:TemplateField SortExpression="SITEOPTIONS">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderOptions" runat="server"  ForeColor="White"> </asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>                                                       
                                                        <asp:LinkButton ID="lnkOptions" runat="server" style="display:none"></asp:LinkButton>   
                                                         <asp:Label ID="lblOptions" runat="server"></asp:Label>                                                                                             
                                                        <asp:HiddenField ID="hinhOptions" runat="server" />  
                                                        <asp:HiddenField ID="hinhOptionalSections" runat="server" />        
                                                         <asp:HiddenField ID="hinhSubjectFlag" runat="server" />                                                                                          
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                          <HeaderStyle Width="20%" />
                                    </asp:TemplateField>
                                      <asp:TemplateField SortExpression="ISACTIVE">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:DropDownList ID="ddlStatusHeader" runat="server" Width="170px" ToolTip="">                                                           
                                                        </asp:DropDownList>

                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblHeaderStatus" runat="server"  ForeColor="White"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddlStatus" runat="server" Width="170px"  style="display:none">                                              
                                            </asp:DropDownList>                                           
                                             <asp:Label ID="lblSiteStatus" runat="server"></asp:Label>                               
                                        </ItemTemplate>
                                         <HeaderStyle Width="15%" />
                                    </asp:TemplateField> 
                                      <asp:TemplateField SortExpression="INVNAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtInvName" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:LinkButton ID="lnkHeaderInvName" runat="server" CommandName="Sort" CommandArgument="SITETYPE"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblInvestigatorName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            <asp:TextBox ID="txtInvestigatorName" runat="server" SkinID="GridRowLabel" style="display:none"></asp:TextBox>
                                        </ItemTemplate>
                                         <HeaderStyle Width="10%" />
                                    </asp:TemplateField>                                                    
                                    <asp:TemplateField SortExpression="SAVE">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderSave" runat="server" ForeColor="White"> </asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>   
                                              &nbsp; <asp:ImageButton ID="imgBtnEdit" runat="server"  Height="20px"
                                                ImageAlign="AbsBottom" ImageUrl="../Images/editimg.png" ToolTip="Edit"/>   
                                              &nbsp; <asp:ImageButton ID="imgBtnCancel" runat="server"  Height="20px"
                                              style="display:none" ImageAlign="AbsBottom" ImageUrl="../Images/cancellimg.png" ToolTip="Cancel"/>     
                                            &nbsp; &nbsp; <asp:ImageButton ID="imgBtnSave" runat="server"  Height="20px"
                                                style="display:none" ImageAlign="AbsBottom" ImageUrl="../Images/updimage.png" ToolTip="Save" CommandArgument='<%# Eval("SITEID")%>' CommandName="SAVESITE"/>                                                                             
                                        </ItemTemplate>
                                          <HeaderStyle Width="10%" />
                                    </asp:TemplateField>    
                                     <asp:TemplateField SortExpression="DELETE">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblHeaderDelete" runat="server"  ForeColor="White"> </asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>     
                                            &nbsp;<asp:ImageButton ID="imgBtnDelete" runat="server"  Height="20px" OnClientClick="return getConfirmation();"
                                                ImageAlign="AbsBottom" ImageUrl="../Images/delete.png" ToolTip="" CommandArgument='<%# Eval("SITEID")%>' CommandName="DELETESITE"/>                                                                             
                                        </ItemTemplate>
                                          <HeaderStyle Width="10%" />
                                    </asp:TemplateField>                                                   
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="table_footer">
                            </div>
                        </td>
                    </tr>
                    <tr style="height: 40px;">
                        <td valign="middle">
                            <table style="width: 99%" align="center" cellpadding="0" cellspacing="0" border="0">
                                <tr valign="middle">
                                    <td align="left" valign="middle">
                                        <asp:Label ID="lblSiteNameSearchResult" runat="server" SkinID="Note"></asp:Label><br />
                                        <asp:Label ID="lblConfigureSites" runat="server" SkinID="Note"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>   
     <asp:HiddenField ID="hinhSiteIds" runat="server" />   
</asp:Content>
