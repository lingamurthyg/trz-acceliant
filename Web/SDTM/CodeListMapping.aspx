<%@ Page Title="" Language="C#" MasterPageFile="SDTM.Master" AutoEventWireup="true" CodeBehind="CodeListMapping.aspx.cs" Inherits="Acceliant.SDTM.CodeListMapping" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="ContentCodeListMapping" ContentPlaceHolderID="cphSDTM" runat="server">
    <script language="javascript" type="text/javascript">
        function btnSaveCancelShow(saveBtn, cancelBtn, editBtn, hinhSdtmCodeMapping, ddlSdtmCodeMapping) {
            var ddlSdtmCodeMapping = document.getElementById(ddlSdtmCodeMapping);
            document.getElementById(saveBtn).style.display = '';
            document.getElementById(cancelBtn).style.display = '';
            document.getElementById(editBtn).style.display = 'none';
            document.getElementById(hinhSdtmCodeMapping).value = ddlSdtmCodeMapping.value;
            ddlSdtmCodeMapping.style.color = 'black';
            ddlSdtmCodeMapping.disabled = false;
            return false;
        }
        function btnCanceltoEditShow(saveBtn, cancelBtn, editBtn, hinhSdtmCodeMapping, ddlSdtmCodeMapping) {
            var ddlSdtmCodeMapping = document.getElementById(ddlSdtmCodeMapping);
            document.getElementById(saveBtn).style.display = 'none';
            document.getElementById(cancelBtn).style.display = 'none';
            document.getElementById(editBtn).style.display = '';
            ddlSdtmCodeMapping.value = document.getElementById(hinhSdtmCodeMapping).value;
            ddlSdtmCodeMapping.style.color = ddlSdtmCodeMapping.value.trim() != "" ? "green" : "";
            ddlSdtmCodeMapping.disabled = true;
            return false;
        }
        function btnSavetoEditShow(ddlSdtmCodeMapping, hinhSdtmCodeMapping) {
            var ddlSdtmCodeMapping = document.getElementById(ddlSdtmCodeMapping);
            var hinhSdtmCodeMapping = document.getElementById(hinhSdtmCodeMapping);
            if (ddlSdtmCodeMapping.value == hinhSdtmCodeMapping.value) {
                alert(document.getElementById('<%=hinhNoChangesMadeDot.ClientID%>').value);
                return false;
            }
        }
        function OpenCodeValue(lblCodeListName, hinhSDTMCodeMapping, strCodeId, lblMappedStatus, lblExtensibleStatus) {
            var lblCodeListName = document.getElementById(lblCodeListName);
            var hinhSDTMCodeMapping = document.getElementById(hinhSDTMCodeMapping);
            var lblExtensibleStatus = document.getElementById(lblExtensibleStatus); 
            fieldtest = '../SDTM/MatchSDTMCodeValue.aspx?TrialCodeListName=' + lblCodeListName.innerText + '&SDTMCodeListName=' + hinhSDTMCodeMapping.value + '&CodeID=' + strCodeId + '&MappedStatusId=' + lblMappedStatus + '&FromPage=CodeListMapping' + '&ExtensibleStatus=' + lblExtensibleStatus.innerText;
            ShowPopup(700, 400, fieldtest);
            return false;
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
                                    <td style="width: 1%" class="pageImage dyn-color">
                                        <img src="../images/ListPageIcon.png" style="width: 22px; height: 22px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblTitle" runat="server" SkinID="HeaderText"></asp:Label>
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
        <tr>
            <td valign="top">
                <table width="99%" cellpadding="0" border="0" align="right">
                    <tr>
                        <td style="width: 50%" valign="top">
                            <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td>&nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 10px;">
            <td></td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
                    <tr>
                        <td>
                            <asp:Label ID="lblMessage" runat="server" SkinID="MandatoryText" Visible="True"></asp:Label>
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
                        <td class="subheader dyn-color" align="right">
                            <table cellpadding="2" cellspacing="2">
                                <tr>
                                    <td>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 3px;">
                        <td></td>
                    </tr>
                    <tr>
                        <td valign="top" align="center">

                            <asp:GridView ID="dbgGridDataList" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowCommand="dbgGridDataList_RowCommand" AllowSorting="True"
                                OnRowDataBound="dbgGridDataList_RowDataBound" ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField SortExpression="CodeListName">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                 <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblCodeListNameHeader" runat="server" ForeColor="White"> </asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>                                            
                                            <asp:LinkButton ID="lnkCodeListName" runat="server" style="display:none;" SkinID="GridLink"></asp:LinkButton>
                                            &nbsp;&nbsp;<asp:Label ID="lblCodeListName" runat="server" Style="color: red;"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="CodeListMapping">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                 <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblSDTMCodeMapHeader" runat="server" ForeColor="White"> </asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddlSDTMCodeMapping" runat="server" />
                                            <asp:HiddenField ID="hinhSDTMCodeMapping" runat="server" />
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
                                            <asp:ImageButton ID="imgBtnEdit" runat="server" Height="20px"
                                                ImageAlign="AbsBottom" ImageUrl="../Images/editimg.png" ToolTip="Edit" />
                                            <asp:ImageButton ID="imgBtnCancel" runat="server" Height="20px"
                                                Style="display: none" ImageAlign="AbsBottom" ImageUrl="../Images/cancellimg.png" ToolTip="Cancel" />
                                            <asp:ImageButton ID="imgBtnSave" runat="server" Height="20px"
                                                Style="display: none" ImageAlign="AbsBottom" ImageUrl="../Images/updimage.png" ToolTip="Save" CommandName="ImgBtnSave" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="ExtensibleStatus">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                 <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblExtensibleStatusHeader" runat="server" ForeColor="White"> </asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            &nbsp;&nbsp;<asp:Label ID="lblExtensibleStatusName" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="MappedStatus">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                 <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblMappedStatusHeader" runat="server" ForeColor="White"> </asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            &nbsp;&nbsp;<asp:Label ID="lblMappedStatusName" runat="server" Style="color: red;"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                </Columns>
                                </asp:GridView>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>   
    <asp:HiddenField ID="hinhValidstringlength" runat="server" />
    <asp:HiddenField ID="hinhNoChangesMadeDot" runat="server" />
</asp:Content>