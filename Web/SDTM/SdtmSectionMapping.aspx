<%@ Page Title="" Language="C#" MasterPageFile="SDTM.Master" AutoEventWireup="true" CodeBehind="SdtmSectionMapping.aspx.cs" Inherits="Acceliant.SDTM.SdtmSectionMapping" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="ContentSdtmSectionMapping" ContentPlaceHolderID="cphSDTM" runat="server">
    <script language="javascript" type="text/javascript">


        function btnSaveCancelShow(saveBtn, cancelBtn, editBtn, hinhSdtmSectionMapping, ddlSdtmMapping, txtSdtmMapping) {
            var txtSdtmMapping = document.getElementById(txtSdtmMapping);
            var hinhSdtmSectionMapping = document.getElementById(hinhSdtmSectionMapping);
            var ddlSdtmMapping = document.getElementById(ddlSdtmMapping);
            document.getElementById(saveBtn).style.display = '';
            document.getElementById(cancelBtn).style.display = '';
            document.getElementById(editBtn).style.display = 'none';
            hinhSdtmSectionMapping.value = txtSdtmMapping.value;
            txtSdtmMapping.disabled = false;
            txtSdtmMapping.style.color = 'black';
            ddlSdtmMapping.value = hinhSdtmSectionMapping.value;
            ddlSdtmMapping.disabled = false;
            return false;
        }
        function btnCanceltoEditShow(saveBtn, cancelBtn, editBtn, hinhSdtmSectionMapping, txtSdtmMapping, ddlSdtmMapping, lblSectionName) {
            var txtSdtmMapping = document.getElementById(txtSdtmMapping);
            var ddlSdtmMapping = document.getElementById(ddlSdtmMapping);
            document.getElementById(saveBtn).style.display = 'none';
            document.getElementById(cancelBtn).style.display = 'none';
            document.getElementById(editBtn).style.display = '';
            txtSdtmMapping.value = document.getElementById(hinhSdtmSectionMapping).value;
            txtSdtmMapping.disabled = true;
            txtSdtmMapping.style.color = document.getElementById(lblSectionName).style.color.toString();
            ddlSdtmMapping.disabled = true;
            return false;
        }
        function btnSavetoEditShow(txtSdtmMapping, hinhSdtmSectionMapping) {
            var txtSdtmMapping = document.getElementById(txtSdtmMapping);
            var hinhSdtmSectionMapping = document.getElementById(hinhSdtmSectionMapping);
            if (txtSdtmMapping.value.trim().length > 8) {
                alert(document.getElementById('<%=hinhValidstringlength.ClientID%>').value);
                return false;
            }
        }
        function DisplayTexts(txtDisplay, ddSelect) {
            var txtDisplay = document.getElementById(txtDisplay);
            var ddSelect = document.getElementById(ddSelect);
            txtDisplay.value = ddSelect.value;
            txtDisplay.focus();
        }
        function OpenCodeValue(lblSectionName, hinhSdtmSectionMapping, strCodeId, strSDTMMAPPEDSTATUS, strVersionId, lblMappedStatus) {
            var lblSectionName = document.getElementById(lblSectionName);
            var hinhSdtmSectionMapping = document.getElementById(hinhSdtmSectionMapping);
            fieldtest = '../SDTM/MatchSDTMSectionVariable.aspx?TrialSectionName=' + lblSectionName.innerText + '&SDTMSectionName=' + hinhSdtmSectionMapping.value + '&CodeID=' + strCodeId + '&SDTMMAPPEDSTATUS=' + strSDTMMAPPEDSTATUS + '&VersionId=' + strVersionId + '&FromPage=SdtmSectionMapping' + '&MappedStatusId=' + lblMappedStatus;
            ShowPopup(1200, 600, fieldtest);//700,400     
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
                                    <td>&nbsp;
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
                                    <asp:TemplateField SortExpression="SECTIONNAME">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblSectionNameHeader" runat="server" ForeColor="White"> </asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkSectionName" runat="server" Style="display: none;" SkinID="GridLink"></asp:LinkButton>
                                            &nbsp;&nbsp;<asp:Label ID="lblSectionName" runat="server" Style="color: red;"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="SDTMSECTIONMAPPING">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblSdtmSectionMapHeader" runat="server" ForeColor="White"> </asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div style="position: relative;">
                                                <asp:DropDownList ID="ddlSdtmMapping" Style="width: 140px" runat="server"></asp:DropDownList>
                                                <div style="position: absolute">
                                                    <asp:TextBox Style="width: 120px;" ID="txtSdtmMapping" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <asp:HiddenField ID="hinhSdtmSectionMapping" runat="server" />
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
</asp:Content>
