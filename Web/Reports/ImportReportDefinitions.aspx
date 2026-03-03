<%@ Page Title="" Language="C#" MasterPageFile="Reports.master" AutoEventWireup="true"
    CodeBehind="ImportReportDefinitions.aspx.cs" Inherits="Acceliant.Reports.ImportReportDefinitions" %>

<asp:Content ID="ReportListContent" ContentPlaceHolderID="cphAdmin" runat="server">
    <script language="javascript" type="text/javascript">
        function ClientValidationReportDefName(val, args) {
            var objDefName = document.getElementById('<%=txtDefinitionName.ClientID%>');
            var DefName = args.Value;
            var errorMessage = document.getElementById('<%=hinhDefnMsg.ClientID%>').value.split('|');
            var Index = -1;
            if (DefName.length == 0) {
                Index = 0;
            }
            else if (!IsAlphaNumeric(DefName))
                Index = 1;
            else if (!SpecialCharacterValidation(DefName))
                Index = 3;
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
            var RPTFileName = args.Value;
            var ext = RPTFileName.substring(RPTFileName.lastIndexOf('.') + 1);
            var Index = -1;
            if (RPTFileName.length == 0) {
                Index = 0;
            }
            else if (ext != "rpt") {
                Index = 1;
            }
            if (Index == -1) {
                args.IsValid = true;
            }    
            else {
                val.errormessage = '<%=strAlertRPTFile%>';
                objRPTName.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }

        function ClientValidationDescription(val, args) {
            var objValue = document.getElementById('<%=txtDescription.ClientID%>');
           var ControlName = args.Value;
           var errorMessage = document.getElementById('<%=hinhDescMsg.ClientID%>').value.split('|');
            var Index = -1;
            if (ControlName.length == 0) {
                Index = 0;
            }
            if (ControlName.length > 60)
                Index = 2;
            if (Index == -1) {
                args.IsValid = true;
                objValue.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objValue.className = 'ValidtionStyle';
                args.IsValid = false;
            }

            return;
        }
        function ClientValidationFilter1(val, args) {
            var objValue = document.getElementById('<%=txtFilter1.ClientID%>');
            var ControlName = args.Value;
            var errorMessage = document.getElementById('<%=hinhFilterMsg.ClientID%>').value.split('|');
            var Index = -1;
            if (ControlName.length != 0) {
                var splitstring = ControlName.split(".");

                if (splitstring.length != 2) {
                    Index = 2;
                }
            }

            if (!ValidateName(ControlName))
                Index = 1;
            else if (!HasSpecialCharactersAndNumbers(ControlName.charAt(0)))
                Index = 0;
            else if (ControlName.length > 60)
                Index = 1;
            if (Index == -1) {
                args.IsValid = true;
                objValue.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objValue.className = 'ValidtionStyle';
                args.IsValid = false;
            }

            return;
        }
        function ClientValidationFilter2(val, args) {
            var objValue = document.getElementById('<%=txtFilter2.ClientID%>');
            var ControlName = args.Value;
            var errorMessage = document.getElementById('<%=hinhFilterMsg.ClientID%>').value.split('|');
            var Index = -1;
            if (ControlName.length != 0) {
                var splitstring = ControlName.split(".");

                if (splitstring.length != 2) {
                    Index = 2;
                }
            }

            if (!ValidateName(ControlName))
                Index = 1;
            else if (!HasSpecialCharactersAndNumbers(ControlName.charAt(0)))
                Index = 0;
            else if (ControlName.length > 60)
                Index = 1;
            if (Index == -1) {
                args.IsValid = true;
                objValue.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objValue.className = 'ValidtionStyle';
                args.IsValid = false;
            }

            return;
        }
        function ClientValidationFilter3(val, args) {
            var objValue = document.getElementById('<%=txtFilter3.ClientID%>');
            var ControlName = args.Value;
            var errorMessage = document.getElementById('<%=hinhFilterMsg.ClientID%>').value.split('|');
            var Index = -1;
            if (ControlName.length != 0) {
                var splitstring = ControlName.split(".");

                if (splitstring.length != 2) {
                    Index = 2;
                }
            }

            if (!ValidateName(ControlName))
                Index = 1;
            else if (!HasSpecialCharactersAndNumbers(ControlName.charAt(0)))
                Index = 0;
            else if (ControlName.length > 60)
                Index = 1;
            if (Index == -1) {
                args.IsValid = true;
                objValue.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objValue.className = 'ValidtionStyle';
                args.IsValid = false;
            }

            return;
        }
        function ClientValidationFilter4(val, args) {
            var objValue = document.getElementById('<%=txtFilter4.ClientID%>');
            var ControlName = args.Value;
            var errorMessage = document.getElementById('<%=hinhFilterMsg.ClientID%>').value.split('|');
            var Index = -1;
            if (ControlName.length != 0) {
                var splitstring = ControlName.split(".");

                if (splitstring.length != 2) {
                    Index = 2;
                }
            }

            if (!ValidateName(ControlName))
                Index = 1;
            else if (!HasSpecialCharactersAndNumbers(ControlName.charAt(0)))
                Index = 0;
            else if (ControlName.length > 60)
                Index = 1;
            if (Index == -1) {
                args.IsValid = true;
                objValue.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objValue.className = 'ValidtionStyle';
                args.IsValid = false;
            }

            return;
        }
        function ClientValidationFilter5(val, args) {
            var objValue = document.getElementById('<%=txtFilter5.ClientID%>');
            var ControlName = args.Value;
            var errorMessage = document.getElementById('<%=hinhFilterMsg.ClientID%>').value.split('|');
            var Index = -1;
            if (ControlName.length != 0) {
                var splitstring = ControlName.split(".");

                if (splitstring.length != 2) {
                    Index = 2;
                }
            }

            if (!ValidateName(ControlName))
                Index = 1;
            else if (!HasSpecialCharactersAndNumbers(ControlName.charAt(0)))
                Index = 0;
            else if (ControlName.length > 60)
                Index = 1;
            if (Index == -1) {
                args.IsValid = true;
                objValue.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objValue.className = 'ValidtionStyle';
                args.IsValid = false;
            }

            return;
        }
        function ClientValidationFilter6(val, args) {
            var objValue = document.getElementById('<%=txtFilter6.ClientID%>');
            var ControlName = args.Value;
            var errorMessage = document.getElementById('<%=hinhFilterMsg.ClientID%>').value.split('|');
            var Index = -1;
            if (ControlName.length != 0) {
                var splitstring = ControlName.split(".");

                if (splitstring.length != 2) {
                    Index = 2;
                }
            }

            if (!ValidateName(ControlName))
                Index = 1;
            else if (!HasSpecialCharactersAndNumbers(ControlName.charAt(0)))
                Index = 0;
            else if (ControlName.length > 60)
                Index = 1;
            if (Index == -1) {
                args.IsValid = true;
                objValue.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objValue.className = 'ValidtionStyle';
                args.IsValid = false;
            }

            return;
        }
        function ClientValidationFilter7(val, args) {
            var objValue = document.getElementById('<%=txtFilter7.ClientID%>');
            var ControlName = args.Value;
            var errorMessage = document.getElementById('<%=hinhFilterMsg.ClientID%>').value.split('|');
            var Index = -1;
            if (ControlName.length != 0) {
                var splitstring = ControlName.split(".");

                if (splitstring.length != 2) {
                    Index = 2;
                }
            }

            if (!ValidateName(ControlName))
                Index = 1;
            else if (!HasSpecialCharactersAndNumbers(ControlName.charAt(0)))
                Index = 0;
            else if (ControlName.length > 60)
                Index = 1;
            if (Index == -1) {
                args.IsValid = true;
                objValue.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objValue.className = 'ValidtionStyle';
                args.IsValid = false;
            }

            return;
        }
        function ClientValidationFilter8(val, args) {
            var objValue = document.getElementById('<%=txtFilter8.ClientID%>');
            var ControlName = args.Value;
            var errorMessage = document.getElementById('<%=hinhFilterMsg.ClientID%>').value.split('|');
            var Index = -1;
            if (ControlName.length != 0) {
                var splitstring = ControlName.split(".");

                if (splitstring.length != 2) {
                    Index = 2;
                }
            }

            if (!ValidateName(ControlName))
                Index = 1;
            else if (!HasSpecialCharactersAndNumbers(ControlName.charAt(0)))
                Index = 0;
            else if (ControlName.length > 60)
                Index = 1;
            if (Index == -1) {
                args.IsValid = true;
                objValue.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objValue.className = 'ValidtionStyle';
                args.IsValid = false;
            }

            return;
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
                    <td class="pageImageIcon dyn-color">
                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                    </td>
                    <td colspan="3">
                        &nbsp;&nbsp;<asp:label id="lblImportDefinition" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                    </td>
                </table>
            </td>
        </tr>
        <tr style="height: 5px">
           <td>
                &nbsp;
            </td>
            <td colspan="7">
                <table border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td class="tdnowrap">
                            <asp:label id="lblErrorMessage" runat="server" visible="False" SkinID="MandatoryText"></asp:label>
                        </td>
                    </tr>
                    <tr>
                        <td class="tdnowrap">
                            <asp:validationsummary id="vsumImportDefinition" runat="server" cssclass="mandatory" />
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
            <td style="width: 2%">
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
                                    <td style="width: 20%; height: 25px" class="tdnowrap">
                                        <asp:label id="lblDefinitionName" runat="server" skinid="FieldText"></asp:label>
                                    </td>
                                    <td style="width: 2%">
                                    </td>
                                    <td>
                                        <asp:textbox id="txtDefinitionName" runat="server" width="200px"></asp:textbox>
                                    </td>
                                    <td style="width: 2%">
                                        <asp:customvalidator id="vcstRptDefName" runat="server" clientvalidationfunction="ClientValidationReportDefName"
                                            controltovalidate="txtDefinitionName" cssclass="mandatory" validateemptytext="True"
                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                    </td>
                                    <td style="width: 2%" colspan="2">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td style="width: 1%">
                                    </td>
                                    <td style="width: 20%; height: 25px" class="tdnowrap">
                                        <asp:label id="lblDescription" runat="server" skinid="FieldText"></asp:label>
                                    </td>
                                    <td style="width: 2%">
                                    </td>
                                    <td>
                                        <asp:textbox id="txtDescription" runat="server" width="200px"></asp:textbox>
                                    </td>
                                    <td style="width: 2%">
                                        <asp:customvalidator id="vcstRptDesc" runat="server" clientvalidationfunction="ClientValidationDescription"
                                            controltovalidate="txtDescription" cssclass="mandatory" validateemptytext="True"
                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                    </td>
                                    <td style="width: 2%" colspan="2">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td style="width: 1%">
                                    </td>
                                    <td style="width: 20%; height: 25px" class="tdnowrap">
                                        <asp:label id="lblFileToImport" runat="server" skinid="FieldText"></asp:label>
                                    </td>
                                    <td style="width: 2%">
                                    </td>
                                    <td class="tdnowrap">                                     
                                        <asp:fileupload id="fuReportFile" runat="server" width="290px" />                                            
                                    </td>
                                    <td style="width: 2%">
                                        <asp:customvalidator id="vcstRptFileName" runat="server" clientvalidationfunction="ClientValidationRPTFileName"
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
                                    <td class="tdnowrap">
                                        <asp:label id="lblFilters" runat="server" skinid="FieldText"></asp:label>
                                    </td>
                                    <td style="width: 2%">
                                    </td>
                                    <td>
                                        <asp:textbox id="txtFilter1" runat="server" width="200px"></asp:textbox>
                                    </td>
                                    <td style="width: 2%">
                                        <asp:customvalidator id="vcstFilter1" runat="server" clientvalidationfunction="ClientValidationFilter1"
                                            controltovalidate="txtFilter1" cssclass="mandatory" validateemptytext="True"
                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                    </td>
                                    <td style="width: 2%" colspan="2">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td style="width: 1%">
                                    </td>
                                    <td style="width: 20%; height: 25px" align="left">
                                    </td>
                                    <td style="width: 2%">
                                    </td>
                                    <td>
                                        <asp:textbox id="txtFilter2" runat="server" width="200px"></asp:textbox>
                                    </td>
                                    <td style="width: 2%">
                                        <asp:customvalidator id="vcstFilter2" runat="server" clientvalidationfunction="ClientValidationFilter2"
                                            controltovalidate="txtFilter2" cssclass="mandatory" validateemptytext="True"
                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                    </td>
                                    <td style="width: 2%" colspan="2">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td style="width: 1%">
                                    </td>
                                    <td style="width: 20%; height: 25px" align="left">
                                    </td>
                                    <td style="width: 2%">
                                    </td>
                                    <td>
                                        <asp:textbox id="txtFilter3" runat="server" width="200px"></asp:textbox>
                                    </td>
                                    <td style="width: 2%">
                                        <asp:customvalidator id="vcstFilter3" runat="server" clientvalidationfunction="ClientValidationFilter3"
                                            controltovalidate="txtFilter3" cssclass="mandatory" validateemptytext="True"
                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                    </td>
                                    <td style="width: 2%" colspan="2">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td style="width: 1%">
                                    </td>
                                    <td style="width: 20%; height: 25px" align="left">
                                    </td>
                                    <td style="width: 2%">
                                    </td>
                                    <td>
                                        <asp:textbox id="txtFilter4" runat="server" width="200px"></asp:textbox>
                                    </td>
                                    <td style="width: 2%">
                                        <asp:customvalidator id="vcstFilter4" runat="server" clientvalidationfunction="ClientValidationFilter4"
                                            controltovalidate="txtFilter4" cssclass="mandatory" validateemptytext="True"
                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                    </td>
                                    <td style="width: 2%" colspan="2">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td style="width: 1%">
                                    </td>
                                    <td style="width: 20%; height: 25px" align="left">
                                    </td>
                                    <td style="width: 2%">
                                    </td>
                                    <td>
                                        <asp:textbox id="txtFilter5" runat="server" width="200px"></asp:textbox>
                                    </td>
                                    <td style="width: 2%">
                                        <asp:customvalidator id="vcstFilter5" runat="server" clientvalidationfunction="ClientValidationFilter5"
                                            controltovalidate="txtFilter5" cssclass="mandatory" validateemptytext="True"
                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                    </td>
                                    <td style="width: 2%" colspan="2">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td style="width: 1%">
                                    </td>
                                    <td style="width: 20%; height: 25px" align="left">
                                    </td>
                                    <td style="width: 2%">
                                    </td>
                                    <td>
                                        <asp:textbox id="txtFilter6" runat="server" width="200px"></asp:textbox>
                                    </td>
                                    <td style="width: 2%">
                                        <asp:customvalidator id="vcstFilter6" runat="server" clientvalidationfunction="ClientValidationFilter6"
                                            controltovalidate="txtFilter6" cssclass="mandatory" validateemptytext="True"
                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                    </td>
                                    <td style="width: 2%" colspan="2">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td style="width: 1%">
                                    </td>
                                    <td style="width: 20%; height: 25px" align="left">
                                    </td>
                                    <td style="width: 2%">
                                    </td>
                                    <td>
                                        <asp:textbox id="txtFilter7" runat="server" width="200px"></asp:textbox>
                                    </td>
                                    <td style="width: 2%">
                                        <asp:customvalidator id="vcstFilter7" runat="server" clientvalidationfunction="ClientValidationFilter7"
                                            controltovalidate="txtFilter7" cssclass="mandatory" validateemptytext="True"
                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                    </td>
                                    <td style="width: 2%" colspan="2">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td style="width: 1%">
                                    </td>
                                    <td style="width: 20%; height: 25px" align="left">
                                    </td>
                                    <td style="width: 2%">
                                    </td>
                                    <td>
                                        <asp:textbox id="txtFilter8" runat="server" width="200px"></asp:textbox>
                                    </td>
                                    <td style="width: 2%">
                                        <asp:customvalidator id="vcstFilter8" runat="server" clientvalidationfunction="ClientValidationFilter8"
                                            controltovalidate="txtFilter8" cssclass="mandatory" validateemptytext="True"
                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                    </td>
                                    <td style="width: 2%" colspan="2">
                                        &nbsp;
                                    </td>
                                </tr>
                                <tr class="dashboard_content">
                                    <td style="width: 1%">
                                    </td>
                                    <td style="width: 20%; height: 25px" align="left">
                                    </td>
                                    <td style="width: 2%">
                                    </td>
                                    <td>
                                        <asp:label id="lblExample" runat="server" skinid="FieldText"></asp:label>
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
                        <td colspan="6">
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
           <tr style="height: 40px;">
            <td>&#160;
            </td>
        </tr>
    </table>
    <asp:hiddenfield id="hinhDefnMsg" runat="server" />
    <asp:hiddenfield id="hinhDescMsg" runat="server" />
    <asp:hiddenfield id="hinhFilterMsg" runat="server" />
</asp:Content>
