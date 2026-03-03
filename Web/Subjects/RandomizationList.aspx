<%@ Page Title="" Language="C#" MasterPageFile="Subjects.Master" AutoEventWireup="true" CodeBehind="RandomizationList.aspx.cs" Inherits="Acceliant.Subjects.RandomizationList" %>

<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>

<asp:Content ID="RandomizationList" ContentPlaceHolderID="cphSubjects" runat="server">
    <script type="text/javascript">   
        function btnEditShow(lblcomment, txtcomment, editBtn, saveBtn, CancelBtn) {
            document.getElementById(lblcomment).style.display = 'none';
            document.getElementById(editBtn).style.display = 'none';
            document.getElementById(CancelBtn).style.display = '';
            document.getElementById(saveBtn).style.display = '';
            document.getElementById(txtcomment).style.display = '';
            return false;
        }
        function btnCancel(lblcomment, txtcomment, editBtn, saveBtn, CancelBtn) {
            document.getElementById(lblcomment).style.display = '';
            document.getElementById(editBtn).style.display = '';
            document.getElementById(CancelBtn).style.display = 'none';
            document.getElementById(saveBtn).style.display = 'none';
            document.getElementById(txtcomment).style.display = 'none';
            return false;
        }
        function ShowAlert(message) {
            alert(message);
            return false;
        }
    </script>
    <table  style="width: 100%"  align="center" cellpadding="0" cellspacing="0" border="0">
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
                                        <asp:label id="lblTitle" runat="server" skinid="HeaderText"></asp:label>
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
                                    <td>&nbsp;&nbsp;<asp:label id="lblStatusMsg" runat="server" skinid="MandatoryText"></asp:label>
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
                            <asp:label id="lblMessage" runat="server" skinid="MandatoryText" visible="True"></asp:label>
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
                                        <asp:button id="cmdFilter" runat="server"  onclick="cmdFilter_Click" />
                                    </td>
                                    <td>
                                        <asp:button id="cmdReset" runat="server"  onclick="cmdReset_Click" />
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

                            <asp:gridview id="dbgGridDataList" runat="server" skinid="RegularGridView" width="100%"
                                onrowcommand="dbgGridDataList_RowCommand" allowsorting="True" onsorting="SortGrid"
                                onrowdatabound="dbgGridDataList_RowDataBound" showheaderwhenempty="True">
                                 <Columns>
                                     <asp:TemplateField SortExpression="RNDMSUBJECTLIST.RNDMNUM">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtRandomNumber" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lnkRandomNumberHeader" runat="server" CommandName="Sort" CommandArgument="RNDMNUM"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                             <asp:Label ID="lblRandomNumber" runat="server"></asp:Label>                                           
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                      <asp:TemplateField SortExpression="SITE.SITEIDENTIFIER">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtSiteIdentifier" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lnkSiteIdentifierHeader" runat="server" CommandName="Sort" CommandArgument="SITEIDENTIFIER"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblsiteidentifier" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                     <asp:TemplateField SortExpression="CRFDATA.SUBJECTID">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="TextSubjectID" runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lnksubjectIDHeader" runat="server" CommandName="Sort" CommandArgument="SUBJECTID"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>                                           
                                            <asp:Label ID="lblSubjectID" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                     <asp:TemplateField SortExpression="TreatmentName">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lbltrtnameHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lbltrtname" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                      <asp:TemplateField SortExpression="MODIFIEDDATE">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblDateHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDate" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                      <asp:TemplateField SortExpression="STATUS">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblstatusHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSatus" runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                      <asp:TemplateField SortExpression="COMMENT">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblCommentHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblComment" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtcomments" runat="server" style="display:none"></asp:TextBox>
                                        </ItemTemplate>
                                        <HeaderStyle Width="15%" />
                                    </asp:TemplateField>
                                     <asp:TemplateField SortExpression="CONTAINERID" Visible="false">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>&nbsp;                                              
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:Label ID="lblContainerID" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblcontainer" runat="server"></asp:Label>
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
                                            &nbsp;
                                            <asp:ImageButton ID="imgBtnEdit" runat="server" Height="20px"
                                                ImageAlign="AbsBottom" ImageUrl="../Images/editimg.png" ToolTip="Edit" />
                                            &nbsp;
                                            <asp:ImageButton ID="imgBtnCancel" runat="server" Height="20px"
                                                Style="display: none" ImageAlign="AbsBottom" ImageUrl="../Images/cancellimg.png" ToolTip="Cancel" />
                                            &nbsp; &nbsp;
                                            <asp:ImageButton ID="imgBtnSave" runat="server" Height="20px"
                                                Style="display: none" ImageAlign="AbsBottom" ImageUrl="../Images/updimage.png" ToolTip="Reject" CommandArgument='<%# Eval("RNDMID")%>' CommandName="REJECT" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="10%" />
                                    </asp:TemplateField>
                                 </Columns>
                            </asp:gridview>
                        </td>
                    </tr>

                </table>
            </td>
        </tr>
    </table>
</asp:Content>
