<%@ Page Title="" Language="C#" MasterPageFile="Reports.master" AutoEventWireup="true"
    CodeBehind="UploadCRFReport.aspx.cs" Inherits="Acceliant.Reports.UploadCRFReport" %>

<asp:Content ID="ReportListContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function ClientValidationReportDefName(val, args) {
            var objDefName = document.getElementById('<%=txtReportDefinitionName.ClientID%>');
            var DefName = args.Value;
            var errorMessage = document.getElementById('<%=hinhDefnMsg.ClientID%>').value.split('|');
            var Index = -1;
            if (DefName.length == 0) {
                Index = 0;
            }
            else if (!IsAlphaNumeric(DefName))
                Index = 1;
            else if (DefName.length > 30)
                Index = 4;
            if (Index == -1) {
                args.IsValid = true;
                objDefName.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objDefName.className = 'ValidtionStyle';
                args.IsValid = false;
            }

            return;
        }
        function ClientValidationRPTFileName(val, args) {
            var objRPTName = document.getElementById('<%=fuReportFile.ClientID%>');
            var errorMessage = document.getElementById('<%=hinhRPTAlert.ClientID%>').value.split('|');          
            var RPTFileName = args.Value;
            var ext = RPTFileName.substring(RPTFileName.lastIndexOf('.') + 1);
            var Index = -1;
            if (RPTFileName.length != 0) {
                if (ext != "rpt") {
                    Index = 1;
                    val.errormessage = errorMessage[Index];
                    objRPTName.className = 'ValidtionStyle';
                    args.IsValid = false;
                }              
            }
            else {
                Index = 0;
                val.errormessage = errorMessage[Index];
                objRPTName.className = 'ValidtionStyle';
                args.IsValid = false;
            }
           
            return;
        }
        function ClientValidationViewName(val, args) {
            var objViewName = document.getElementById('<%=txtViewName.ClientID%>');
            var ViewName = args.Value;
            var errorMessage = document.getElementById('<%=hinhViewAlert.ClientID%>').value.split('|');
            var Index = -1;
            if (ViewName.length != 0) {

                args.IsValid = true;
                objViewName.className = 'textBox';
            }
            else {
                Index = 0;
                val.errormessage = errorMessage[Index];
                objViewName.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
            if (parseInt(ViewName.length) < parseInt(30)) {
                args.IsValid = true;
                objViewName.className = 'textBox';
            }
            else {
                Index = 1;
                val.errormessage = errorMessage[Index];
                objViewName.className = 'ValidtionStyle';
                args.IsValid = false;
                return;
            }
        }
   
    </script>
    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td align="left" colspan="6">
                <div class="filters">
                    <table style="width: 99%;" align="left" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td align="left" valign="bottom" class="tdnowrap">
                                <div class="filters-active">
                                    <asp:label id="lblReportTemplate" runat="server" skinid="ListStatus"></asp:label>
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:radiobutton id="radReportTemplate" runat="server" groupname="Templates" autopostback="True"
                                        oncheckedchanged="radReportTemplate_CheckedChanged" />
                                </div>
                                <div class="filters-border">
                                </div>
                                <div class="filters-active">
                                    <asp:radiobutton id="radCRFTemplate" runat="server" groupname="Templates" autopostback="True"
                                        oncheckedchanged="radCRFTemplate_CheckedChanged" />
                                </div>
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
        <tr style="height: 20px">
            <td colspan="6">
                &#160;
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
            <td align="left">
                <table cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td style="width:3%">&nbsp;</td>
                        <td class="pageImageIcon dyn-color">
                            <img src="../images/importdefinition.png" style="width: 20px; height: 20px;" />
                        </td>
                        <td colspan="3" class="tdnowrap">
                            &nbsp;&nbsp;<asp:label id="lblUploadCRF" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
           <td style="width: 2%">
                &nbsp;
            </td>
            <td align="left" valign="top">
                <table style="width: 50%" border="0" cellspacing="0" cellpadding="0" align="left">
                    <tr style="height: 5px">
                        <td colspan="7">
                            <table border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td class="tdnowrap">
                                        <asp:label id="lblErrorMessage" runat="server" visible="False" SkinID="MandatoryText"></asp:label>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="tdnowrap">
                                        <asp:validationsummary id="vsumCRFUpLoad" runat="server" cssclass="mandatory" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 20px">
                        <td colspan="6">
                            &#160;
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 1%">
                            &nbsp;
                        </td>
                        <td align="left" valign="top">
                            <table style="width: 50%" border="0" cellspacing="0" cellpadding="0" align="left">
                                <tr>
                                    <td class="box_header">
                                        <asp:label id="lblDefinitionDetails" skinid="DashboardText" runat="server"></asp:label>
                                    </td>
                                </tr>
                                <tr style="height: 3px">
                                    <td>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table style="width: 100%" class="userdetails_content" border="0" cellspacing="0"
                                            cellpadding="0" align="left">
                                            <tr style="height: 3px" class="dashboard_content">
                                                <td colspan="7">
                                                </td>
                                            </tr>
                                            <tr class="dashboard_content">
                                                <td style="width: 1%">
                                                    &nbsp;
                                                </td>
                                                <td style="width: 25%; height: 25px" class="tdnowrap">
                                                    <asp:label id="lblReportDefinitionName" runat="server" skinid="FieldText"></asp:label> &nbsp; &nbsp;
                                                </td>
                                                <td style="width: 1%">
                                                </td>
                                                <td align="left">
                                                    &nbsp;
                                                    <asp:textbox id="txtReportDefinitionName" runat="server" width="200px"></asp:textbox>
                                                </td>
                                                <td style="width: 2%">
                                                    <asp:customvalidator id="vcstRptDefName" runat="server" clientvalidationfunction="ClientValidationReportDefName"
                                                        controltovalidate="txtReportDefinitionName" cssclass="mandatory" validateemptytext="True"
                                                        text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                </td>
                                                <td style="width: 2%" colspan="2">
                                                    &nbsp;
                                                </td>
                                            </tr>                                         
                                            <tr class="dashboard_content">
                                                <td style="width: 1%">
                                                </td>
                                                <td style="width: 25%; height: 25px" align="left">
                                                    <asp:label id="lblSection" runat="server" skinid="FieldText"></asp:label>
                                                </td>
                                                <td style="width: 1%" class="PageText">
                                                </td>
                                                <td align="left">
                                                    &nbsp;&nbsp;<asp:dropdownlist id="cboSectionList" runat="server">
                                                 </asp:dropdownlist>
                                                </td>
                                                <td style="width: 2%">
                                                    &nbsp;
                                                </td>
                                                <td style="width: 2%" colspan="2">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr class="dashboard_content">
                                                <td style="width: 1%">
                                                </td>
                                                <td style="width: 25%; height: 25px">
                                                    <asp:label id="lblFileLocation" runat="server" skinid="FieldText"></asp:label>
                                                </td>
                                                <td style="width: 1%" class="PageText">
                                                </td>
                                                <td>
                                                    <asp:fileupload id="fuReportFile" runat="server" width="290px" />
                                                </td>
                                                <td style="width: 2%">
                                                    <asp:customvalidator id="vcstRPTFileName" runat="server" clientvalidationfunction="ClientValidationRPTFileName"
                                                        controltovalidate="fuReportFile" cssclass="mandatory" validateemptytext="True"
                                                        text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                </td>
                                                <td class="tdnowrap">
                                                    <asp:label id="lblOnlyRpt" runat="server" skinid="FieldText"></asp:label>
                                                </td>
                                                <td style="width: 2%">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr class="dashboard_content">
                                                <td style="width: 1%">
                                                </td>
                                                <td style="width: 25%; height: 25px">
                                                    <asp:label id="lblViewName" runat="server" skinid="FieldText"></asp:label>
                                                </td>
                                                <td style="width: 1%" class="PageText">
                                                </td>
                                                <td align="left">
                                                     <asp:textbox id="txtViewName" runat="server" width="200px"></asp:textbox>
                                                </td>
                                                <td style="width: 2%">
                                                    <asp:customvalidator id="vcstViewName" runat="server" clientvalidationfunction="ClientValidationViewName"
                                                        controltovalidate="txtViewName" cssclass="mandatory" validateemptytext="True"
                                                        text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                </td>
                                                <td style="width: 2%" colspan="2">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr class="dashboard_content">
                                                <td style="width: 1%">
                                                </td>
                                                <td style="width: 25%; height: 25px">
                                                    <asp:label id="lblDescription" runat="server" skinid="FieldText"></asp:label>
                                                </td>
                                                <td style="width: 1%" class="PageText">
                                                </td>
                                                <td align="left">
                                                    <asp:textbox id="txtDescription" runat="server" width="200px"></asp:textbox>
                                                </td>
                                                <td style="width: 2%">
                                                    &nbsp;
                                                </td>
                                                <td style="width: 2%" colspan="2">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr class="dashboard_content">
                                                <td style="width: 1%">
                                                </td>
                                                <td colspan="6" style="width: 20%; height: 25px">
                                                    <asp:button id="cmdAddFilters" runat="server" onclick="cmdAddFilters_Click" causesvalidation="False" />
                                                    &nbsp;
                                                    <asp:label id="lblExample" runat="server" skinid="FieldText"></asp:label>
                                                </td>
                                            </tr>
                                            <tr class="dashboard_content">
                                                <td style="width: 1%">
                                                </td>
                                                <td colspan="3">
                                                    <asp:gridview id="dbgReportFilter" runat="server" skinid="RegularGridView" width="80%"
                                                        onrowdatabound="dbgReportFilter_RowDataBound" showheader="False">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:Label ID="lblFieldName" Width="140" runat="server" SkinId="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFilter" Width="250" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:gridview>
                                                </td>
                                                <td style="width: 2%">
                                                    &nbsp;
                                                </td>
                                                <td style="width: 2%" colspan="2">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr class="dashboard_content">
                                                <td colspan="7">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="7">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="box_footer">
                                        &#160;
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 5px">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr valign="top">
                                    <td style="width: 20%">
                                        <asp:button id="cmdSubmit" runat="server" onclick="cmdSubmit_Click" />
                                        <asp:button id="cmdCancel" runat="server" onclick="cmdCancel_Click" causesvalidation="False" />
                                    </td>
                                    <td colspan="5">
                                        &nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:hiddenfield id="hinhViewAlert" runat="server" />
    <asp:hiddenfield id="hinhDefnMsg" runat="server" />
    <asp:hiddenfield id="hinhRPTAlert" runat="server" />
</asp:Content>
