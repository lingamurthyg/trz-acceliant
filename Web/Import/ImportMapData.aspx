<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="Import.Master" CodeBehind="ImportMapData.aspx.cs" Inherits="Acceliant.Import.ImportMapData" %>

<asp:Content ID="ContentImportData" runat="server" ContentPlaceHolderID="cphImport">
    <asp:ScriptManager ID="SMImportData" runat="server"></asp:ScriptManager>
    <script type="text/javascript">
        function ClientValidationFlatfile(val, args) {
            var errorMessage = document.getElementById('<%=hinhflatfile.ClientID%>').value.split('|');
            var objFuFlatfile = document.getElementById('<%=fuFlatfile.ClientID%>');
            var file = objFuFlatfile.value.toLowerCase();
            var Index = -1;
            if (file.length != 0 && objFuFlatfile.disabled == false) {
                var sFileExt = file.substring(file.lastIndexOf('.') + 1).toLowerCase();
                if ((sFileExt != 'txt') && (sFileExt != 'csv')) {
                    Index = 0;
                }
                else if (file.length > 256) {
                    Index = 1;
                }
            }
            else if (objFuFlatfile.disabled == false) {
                Index = 1;
            }
            if (Index == -1) {
                args.IsValid = true;
                objFuFlatfile.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objFuFlatfile.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
        function ClientValidationMapname(val, args) {
            var errorMessage = document.getElementById('<%=hinhmapname.ClientID%>').value.split('|');
            var objMapName = document.getElementById('<%=cboMapname.ClientID%>');
            var Index = -1;
            var MapName = args.Value;

            if (MapName.length == 0 && MapName == "") {
                Index = 0;
            }
            //else if (!ValidateName(MapName))
            //    Index = 2;
            // alert(Index);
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
        function CheckPartialImport() {
            if (document.getElementById('<%=chkPartialImport.ClientID%>').checked) {
                document.getElementById('<%=cmdImportMap.ClientID%>').style.display = 'inherit';
                document.getElementById('<%=cmdImportData.ClientID%>').style.display = 'none';
                document.getElementById('<%=rblPartialImport.ClientID%>').style.display = 'inherit';
                var Selectedfilterid = document.getElementById('<%=rblPartialImport.ClientID%>').getElementsByTagName('input');
                Selectedfilterid[0].checked = false;
                Selectedfilterid[1].checked = false;
                document.getElementById('<%=txtRowFrom.ClientID%>').value = "";
                document.getElementById('<%=txtRowTo.ClientID%>').value = "";
            } else {
                document.getElementById('<%=cmdImportMap.ClientID%>').style.display = 'none';
                document.getElementById('<%=cmdImportData.ClientID%>').style.display = 'inherit';
                document.getElementById('<%=rblPartialImport.ClientID%>').style.display = 'none';
                document.getElementById('<%=txtRowFrom.ClientID%>').style.display = 'none';
                document.getElementById('<%=txtRowTo.ClientID%>').style.display = 'none';
                document.getElementById('<%=lblRowFrom.ClientID%>').style.display = 'none';
                document.getElementById('<%=lblRowTo.ClientID%>').style.display = 'none';
            }

        }
        function CheckDataFilter(filterid) {
            var Selectedfilterid = filterid.getElementsByTagName('input');
            for (var j = 0; j < Selectedfilterid.length; j++) {
                if (Selectedfilterid[j].checked) {
                    if (Selectedfilterid[j].value == 0) {
                        document.getElementById('<%=txtRowFrom.ClientID%>').style.display = 'inherit';
                        document.getElementById('<%=txtRowTo.ClientID%>').style.display = 'inherit';
                        document.getElementById('<%=lblRowFrom.ClientID%>').style.display = 'inherit';
                        document.getElementById('<%=lblRowTo.ClientID%>').style.display = 'inherit';
                        document.getElementById('<%=cmdImportMap.ClientID%>').style.display = 'none';
                        document.getElementById('<%=cmdImportData.ClientID%>').style.display = 'inherit';
                    }
                    else {
                        document.getElementById('<%=txtRowFrom.ClientID%>').style.display = 'none';
                        document.getElementById('<%=txtRowTo.ClientID%>').style.display = 'none';
                        document.getElementById('<%=lblRowFrom.ClientID%>').style.display = 'none';
                        document.getElementById('<%=lblRowTo.ClientID%>').style.display = 'none';
                        document.getElementById('<%=cmdImportMap.ClientID%>').style.display = 'inherit';
                        document.getElementById('<%=cmdImportData.ClientID%>').style.display = 'none';
                    }
                }
            }

        }
        function PartialImport(filename, MapId, MapName, VisitID) {
             var fieldtest;
            fieldtest = '../Import/PartialImport.aspx?Filename=' + filename + '&MapId=' + MapId + '&MapName=' + MapName + '&VisitID=' + VisitID + '&FromPage=ImportMapData';
            ShowPopup(1000, 400, fieldtest);
            return false;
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
                                                                <asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                    <td colspan="4" style="width: 45%" height="300px" valign="top">
                                        <table width="100%" cellpadding="0" border="0">
                                            <tr>
                                                <td style="width: 100%" valign="top">
                                                    <table width="100%" cellpadding="0" cellspacing="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblimportData" SkinID="DashboardText" runat="server"></asp:Label>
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

                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="width: 5%" align="right">
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 10%">
                                                                                        <asp:Label ID="lblMapName" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 30%">
                                                                                        <asp:DropDownList ID="cboMapname" runat="server" Height="24px" Width="212px" OnSelectedIndexChanged="cboMapname_SelectedIndexChanged" AutoPostBack="True">
                                                                                        </asp:DropDownList>
                                                                                        <asp:HiddenField ID="hinhmapname" runat="server" />
                                                                                        <asp:CustomValidator ID="vcstMapname" runat="server" ClientValidationFunction="ClientValidationMapname"
                                                                                            ControlToValidate="cboMapname" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                    <td style="width: 10%">
                                                                                        <asp:Label ID="lblDelimiter" runat="server" SkinID="FieldText"></asp:Label>
                                                                                    </td>
                                                                                    <td style="width: 30%" align="left">
                                                                                        <asp:TextBox ID="txtDelimiters" runat="server" Width="100px" MaxLength="1"></asp:TextBox></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 5%" align="right">
                                                                                        <span class="mandatory">*</span>
                                                                                    </td>
                                                                                    <td style="width: 10%">
                                                                                        <asp:Label ID="lblVisitName" runat="server" SkinID="FieldText"></asp:Label>

                                                                                    </td>
                                                                                    <td style="width: 30%">
                                                                                        <asp:DropDownList ID="cboVisitName" runat="server" Height="24px" Width="212px">
                                                                                        </asp:DropDownList>

                                                                                    </td>
                                                                                    <td style="width: 10%">
                                                                                        <asp:Label ID="lblFlatfile" runat="server" SkinID="FieldText"></asp:Label></td>
                                                                                    <td style="width: 30%">
                                                                                        <asp:FileUpload ID="fuFlatfile" runat="server" Width="210px" enctype="multipart/form-data" />
                                                                                        <asp:HiddenField ID="hinhflatfile" runat="server" />
                                                                                        <asp:CustomValidator ID="vcstFlatfile" runat="server" ClientValidationFunction="ClientValidationFlatfile"
                                                                                            ControlToValidate="fuFlatfile" CssClass="mandatory" ValidateEmptyText="True" Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 5%" align="right"></td>
                                                                                    <td style="width: 10%"></td>
                                                                                    <td style="width: 30%">
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:CheckBox ID="chkPartialImport" runat="server" Onclick="CheckPartialImport();" />
                                                                                                    <asp:Label ID="lblPartialImport" runat="server" SkinID="FieldText" Text="Partial Import"></asp:Label></td>
                                                                                                <td>
                                                                                                    <asp:RadioButtonList ID="rblPartialImport" runat="server" SkinID="RadioButtonList" RepeatDirection="Horizontal" onclick="CheckDataFilter(this);">
                                                                                                        <asp:ListItem Text="Row Filter" Value="0"></asp:ListItem>
                                                                                                        <asp:ListItem Text="Data Filter" Value="1"></asp:ListItem>
                                                                                                    </asp:RadioButtonList></td>
                                                                                            </tr>
                                                                                        </table>

                                                                                    </td>
                                                                                    <td style="width: 10%"></td>
                                                                                    <td style="width: 30%"></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 5%" align="right"></td>
                                                                                    <td style="width: 10%"></td>
                                                                                    <td style="width: 30%">
                                                                                        <table>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblRowFrom" runat="server" SkinID="FieldText" Text="From"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtRowFrom" runat="server" Width="50px"></asp:TextBox>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblRowTo" runat="server" SkinID="FieldText" Text="To"></asp:Label></td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtRowTo" runat="server" Width="50px"></asp:TextBox></td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                    <td style="width: 10%"></td>
                                                                                    <td style="width: 30%"></td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 5%" align="right"></td>
                                                                                    <td style="width: 10%"></td>
                                                                                    <td style="width: 30%">
                                                                                        <%-- <asp:Button ID="cmdVerify" runat="server" OnClick="cmdVerify_Click" />
                                                                                        <asp:Button ID="cmdSubmit" runat="server" OnClick="cmdSubmit_Click" />--%>
                                                                                        <asp:Button ID="cmdImportData" runat="server" OnClick="cmdImport_Click" />
                                                                                        <asp:Button ID="cmdImportMap" runat="server" OnClick="cmdImportMap_Click" />
                                                                                        <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" CausesValidation="false" />
                                                                                    </td>
                                                                                    <td style="width: 10%"></td>
                                                                                    <td style="width: 30%"></td>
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



