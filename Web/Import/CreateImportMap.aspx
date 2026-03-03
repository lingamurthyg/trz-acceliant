<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreateImportMap.aspx.cs" MasterPageFile="Import.Master" Inherits="Acceliant.Import.CreateImportMap" %>

<asp:Content ID="ContentCreateImport" runat="server" ContentPlaceHolderID="cphImport">

    <script type="text/javascript" language="javascript">

        function CheckSplitType(selectedid) {
            var radio = selectedid.getElementsByTagName("input");
            for (var i = 0; i < radio.length; i++) {
                if (radio[i].checked) {
                    if (radio[i].value == "0") {
                        document.getElementById('<%=cboDelimiters.ClientID%>').disabled = false;
                        document.getElementById('<%=fuFlatfile.ClientID%>').disabled = true;
                    }
                    else {
                        document.getElementById('<%=cboDelimiters.ClientID%>').disabled = true;
                        document.getElementById('<%=cboDelimiters.ClientID%>').value = "";
                        document.getElementById('<%=fuFlatfile.ClientID%>').disabled = false;
                    }
                }
            }
        }
        function getConfirmation() {
            var Decision = confirm("Are you sure want to remove this Map ?");
            if (Decision)
                return true;
            else
                return false;
        }
        function CheckDelimiter(delimiterid) {
            var selectedValue = delimiterid.value;
            if (selectedValue != "") {
                document.getElementById('<%=fuFlatfile.ClientID%>').disabled = false;
                document.getElementById('<%=fuFlatfile.ClientID%>').focus();
            }
            else {
                document.getElementById('<%=fuFlatfile.ClientID%>').disabled = true;
            }
        }
        function CheckFieldsselection() {
            if (document.getElementById('<%=lstFileheader.ClientID%>').value == '' && document.getElementById('<%=lstAcceliantlbl.ClientID%>').value == '') {
                return false;
            }
        }
        function ClientValidationFlatfile(val, args) {
            var errorMessage = document.getElementById('<%=hinhflatfile.ClientID%>').value;
            var objFuFlatfile = document.getElementById('<%=fuFlatfile.ClientID%>');
            var file = objFuFlatfile.value.toLowerCase();
            var Index = -1;
            if (file.length != 0) {
                var sFileExt = file.substring(file.lastIndexOf('.') + 1).toLowerCase();
                if ((sFileExt != 'txt') && (sFileExt != 'csv')) {
                    Index = 0;
                }
                else if (file.length > 256) {
                    Index = 1;
                }
            }
            if (Index == -1) {
                args.IsValid = true;
                objFuFlatfile.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage;
                objFuFlatfile.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationMapname(val, args) {
            var errorMessage = document.getElementById('<%=hinhmapname.ClientID%>').value.split('|');
            var objMapName = document.getElementById('<%=txtMapName.ClientID%>');
            var Index = -1;
            var MapName = args.Value;
            if (MapName.length == 0) {
                Index = 0;
            }
            else if (!ValidateName(MapName))
                Index = 2;
            if (Index == -1) {
                args.IsValid = true;
                objMapName.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objMapName.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function CheckAllowmissing(chkbox, cellindex) {
            var checked = chkbox.checked;
            var row = chkbox.parentNode.parentNode;
            var rowIndex = row.rowIndex - 1;
            if (checked) {
                row.cells[cellindex].getElementsByTagName("input")[1].value = "1";
            }
            else {
                row.cells[cellindex].getElementsByTagName("input")[1].value = "0";
            }
        }
    </script>
    <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                <table width="97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <%if (Convert.ToString(Session["ALLOWSCROLL"]) == "scroll")
                      {
                    %>
                    <tr style="height: 30px;">
                        <td></td>
                    </tr>
                    <%} %>
                    <tr>
                        <td valign="top">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="middle" align="left" style="width: 100%" colspan="4">
                                        <table style="width: 99%;" align="center" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td valign="bottom">
                                                    <br />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="bottom">
                                                    <table cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                                               <img src="../images/ListPageIcon.png" style="width: 22px; height: 22px;" />
                                                            </td>
                                                            <td valign="middle" align="left" style="width: 50%">
                                                                <asp:Label ID="lblTitle" runat="server"  CssClass="page-heading dyn-fore-color"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td align="left" style="width: 19%">
                                                    <asp:Label ID="lblMsgMandatory" runat="server" SkinID="MandatoryText"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <span>
                                            <asp:ValidationSummary ID="vsumimport" runat="server" CssClass="mandatory" />
                                        </span>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <span>
                                            <asp:Label ID="lblMsgStatus" runat="server" SkinID="MandatoryText"></asp:Label>&nbsp;
                                        </span>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4" style="width: 45%" valign="top">
                                        <table width="100%" cellpadding="0" border="0">
                                            <tr>
                                                <td style="width: 100%" valign="top">
                                                    <table width="100%" cellpadding="0" cellspacing="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblImportmapDetails" SkinID="DashboardText" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 3px"></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table class="userdetails_content" style="width: 100%;" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top">
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="height: 5px;"></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td align="right" style="width: 10%">
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblMapName" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtMapName" runat="server" Width="208px" MaxLength="100"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhmapname" runat="server" />

                                                                                    </td>
                                                                                    <td colspan="2" align="left">
                                                                                        <asp:CustomValidator ID="vcstMapname" runat="server" ClientValidationFunction="ClientValidationMapname"
                                                                                            ControlToValidate="txtMapName" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                    <td align="left">
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:RadioButtonList ID="rblDelimiters" runat="server" SkinID="RadioButtonList" RepeatDirection="Horizontal" Onchange="CheckSplitType(this);">
                                                                                            <asp:ListItem Text="Delimiters" Value="0"></asp:ListItem>
                                                                                            <asp:ListItem Text="Fixedlength" Value="1"></asp:ListItem>
                                                                                        </asp:RadioButtonList>

                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:DropDownList ID="cboDelimiters" runat="server" Height="24px" Width="50px" Onchange="CheckDelimiter(this);">
                                                                                           <%-- <asp:ListItem Value=""> </asp:ListItem>
                                                                                            <asp:ListItem Value="0">|</asp:ListItem>
                                                                                            <asp:ListItem Value="1">&</asp:ListItem>--%>
                                                                                        </asp:DropDownList>
                                                                                        <asp:HiddenField ID="hinhdelimiters" runat="server" />
                                                                                    </td>
                                                                                    <td colspan="2" align="left"></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td align="right" style="width: 10%">
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblDescription" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtDescription" runat="server" Width="208px" MaxLength="100"></asp:TextBox>
                                                                                        <asp:HiddenField ID="hinhdescription" runat="server" />

                                                                                    </td>

                                                                                    <td colspan="2" align="left"></td>
                                                                                    <td align="left">
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblFlatfile" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>

                                                                                    <td>

                                                                                        <asp:FileUpload ID="fuFlatfile" runat="server" Width="210px" onchange="this.form.submit()" enctype="multipart/form-data" />
                                                                                        <asp:HiddenField ID="hinhflatfile" runat="server" />


                                                                                    </td>
                                                                                    <td colspan="2" align="left">
                                                                                        <asp:CustomValidator ID="vcstFlatfile" runat="server" ClientValidationFunction="ClientValidationFlatfile"
                                                                                            ControlToValidate="fuFlatfile" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td>&nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="box_footer"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>

                                </tr>
                                <tr>
                                    <td colspan="4" style="width: 45%" valign="top">
                                        <table width="100%" cellpadding="0" border="0">
                                            <tr>
                                                <td style="width: 100%" valign="top">
                                                    <table width="100%" cellpadding="0" cellspacing="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblImportmap" SkinID="DashboardText" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 3px"></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table class="userdetails_content" style="width: 100%;" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top">
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="height: 5px;"></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 10%"></td>
                                                                                    <td style="width: 8%">
                                                                                        <asp:Label ID="lblSection" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 30%">
                                                                                        <asp:DropDownList ID="cboSection" runat="server" Height="24px" Width="212px" OnSelectedIndexChanged="cboSection_SelectedIndexChanged" AutoPostBack="True">
                                                                                        </asp:DropDownList>
                                                                                        <asp:HiddenField ID="hinhsection" runat="server" />
                                                                                    </td>
                                                                                    <td style="width: 20%">
                                                                                        <asp:CheckBox ID="chkCreatesubjecID" runat="server" OnCheckedChanged="chkCreatesubjecID_CheckedChanged" AutoPostBack="true" />
                                                                                        <asp:Label ID="lblCreatesubjectID" runat="server" SkinID="FieldText"></asp:Label>
                                                                                        <asp:CheckBox ID="chkMultivisit" runat="server" Visible="false" />
                                                                                        <asp:Label ID="lblMultivisit" runat="server" SkinID="FieldText" Visible="false"></asp:Label></td>
                                                                                    <td style="width: 30%"></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td></td>
                                                                                    <td style="width: 5%"></td>
                                                                                    <td style="width: 10%">
                                                                                        <asp:Label ID="lblFileheader" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 10%">
                                                                                        <asp:Label ID="lblAcceliantlbl" runat="server" SkinID="FieldText"></asp:Label></td>
                                                                                    <td style="width: 30%"></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td></td>
                                                                                    <td style="width: 5%"></td>
                                                                                    <td style="width: 30%">
                                                                                        <asp:ListBox ID="lstFileheader" runat="server" Width="210px" Height="180px"></asp:ListBox>
                                                                                    </td>
                                                                                    <td style="width: 10%">
                                                                                        <asp:ListBox ID="lstAcceliantlbl" runat="server" Width="210px" Height="180px"></asp:ListBox></td>
                                                                                    <td style="width: 50%"></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td></td>
                                                                                    <td style="width: 5%"></td>
                                                                                    <td style="width: 50%">
                                                                                        <asp:Button ID="cmdAdd" runat="server" OnClientClick="return CheckFieldsselection();" OnClick="cmdAdd_Click" /></td>
                                                                                    <td style="width: 10%"></td>
                                                                                    <td style="width: 40%"></td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>

                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="box_footer"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4" style="width: 45%" valign="top">
                                        <table width="100%" cellpadding="0" border="0">
                                            <tr>
                                                <td style="width: 100%" valign="top">
                                                    <table width="100%" cellpadding="0" cellspacing="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblMaplist" SkinID="DashboardText" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 3px"></td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table class="fielddetails_content" style="width: 100%;" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top" align="center">
                                                                            <asp:GridView ID="dbgFieldList" runat="server" SkinID="RegularGridView" Width="100%" OnRowDataBound="dbgFieldList_RowDataBound"
                                                                                AllowSorting="True" ShowHeaderWhenEmpty="True" EmptyDataText="No data found" OnRowCommand="dbgFieldList_RowCommand">
                                                                                <Columns>
                                                                                    <asp:TemplateField>
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblFieldIDHeader" runat="server" SkinID="GridHeaderLabel"></asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblFieldID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField>
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4">

                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblColumnHeader" runat="server" SkinID="GridHeaderLabel"></asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:Label ID="lblColumnname" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField>
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblAllowmissionHeader" runat="server" SkinID="GridHeaderLabel"></asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:CheckBox ID="chkAllowmission" runat="server" SkinID="GridRowLabel" onclick="javascript: CheckAllowmissing(this,2);" />
                                                                                            <asp:HiddenField ID="hinhAllowmission" runat="server" />
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField>
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4">
                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblKeyfieldsHeader" runat="server" SkinID="GridHeaderLabel"></asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:CheckBox ID="chkKeyfields" runat="server" SkinID="GridRowLabel" onclick="javascript: CheckAllowmissing(this,3);" />
                                                                                            <asp:HiddenField ID="hinhKeyfields" runat="server" />
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:TemplateField>
                                                                                        <HeaderTemplate>
                                                                                            <table cellspacing="4">

                                                                                                <tr>
                                                                                                    <td>
                                                                                                        <asp:Label ID="lblRemoveHeader" runat="server" SkinID="GridHeaderLabel"></asp:Label>
                                                                                                    </td>
                                                                                                </tr>
                                                                                            </table>
                                                                                        </HeaderTemplate>
                                                                                        <ItemTemplate>
                                                                                            <asp:ImageButton ID="imgBtnDelete" runat="server" Height="20px" OnClientClick="return getConfirmation();"
                                                                                                ImageAlign="AbsBottom" ImageUrl="../Images/delete.png" ToolTip="" CommandArgument='<%# Eval("AccLabel")%>' CommandName="DELETEMAPLIST" />
                                                                                        </ItemTemplate>
                                                                                    </asp:TemplateField>
                                                                                </Columns>
                                                                            </asp:GridView>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="box_footer"></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="height: 40px;">
                                    <td colspan="4">
                                        <table width="100%" cellpadding="2" cellspacing="0" border="0">
                                            <tr>
                                                <td style="height: 25px">
                                                    <asp:Button ID="cmdCreateImport" runat="server"  OnClick="cmdCreateImport_Click" />
                                                    <asp:Button ID="cmdCancel" runat="server"  CausesValidation="False" OnClick="cmdCancel_Click" />
                                                    <asp:HiddenField ID="hinhMessages" runat="server" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 30px;">
            <td></td>
        </tr>
    </table>
</asp:Content>


