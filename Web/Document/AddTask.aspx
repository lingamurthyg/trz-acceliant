<%@ Page Title="" Language="C#" MasterPageFile="Document.Master" AutoEventWireup="true"
    CodeBehind="AddTask.aspx.cs" Inherits="Acceliant.Documents.AddTask" %>

<asp:Content ID="AddTask" ContentPlaceHolderID="cphAdmin" runat="server">
    <script src='../Scripts/Common.js' language="javascript" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        function ClientValidationDescription(val, args) {
            var errorMessage = document.getElementById('<%=hinhErrorMesgForDesc.ClientID%>').value.split('|');
            var objTaskName = document.getElementById('<%=txtDescription.ClientID%>');
            var Index = -1;
            var Task = args.Value;
            if (Task.length == 0)
                Index = 0;
            else if (Task.length > 150)
                Index = 1;
            else if (!SpecialCharacterValidation(Task))
                Index = 2;
            if (Index == -1) {
                args.IsValid = true;
                objTaskName.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objTaskName.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }

        function ClientValidationTaskName(val, args) {
            var errorMessage = document.getElementById('<%=hinhErrorMesgForName.ClientID%>').value.split('|');
            var objTaskName = document.getElementById('<%=txtTaskName.ClientID%>');

            var Index = -1;
            var Task = args.Value;
            if (Task.length == 0)
                Index = 0;
            else if (Task.length > 30)
                Index = 1;
            else if (!SpecialCharacterValidation(Task))
                Index = 2;
            if (Index == -1) {
                args.IsValid = true;
                objTaskName.className = 'textBox';
            }
            else {
                val.errormessage = errorMessage[Index];
                objTaskName.className = 'ValidtionStyle';
                args.IsValid = false;
            }
            return;
        }
       
    </script>
     <table width="100%" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td valign="top">
                <table align="center" width="97%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom"><br /></td>
                    </tr>
                    <tr>
                        <td valign="bottom">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td style="width: 80%" valign="bottom">
                                        &nbsp;&nbsp;<asp:Label ID="lblHeader" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td align="right" style="width: 19%">
                            &nbsp;
                        </td>
                    </tr>
                    <tr style="height:10px;">
                    <td>
                    </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top">
                            <span>
                                <asp:ValidationSummary ID="vsumCRFUpLoad" runat="server" CssClass="mandatory" />
                            </span>
                        </td>
                    </tr>
                    <tr valign="top">
                        <td valign="top">
                            <span>
                                <asp:Label ID="lblErrorMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td colspan="3" height="100px" valign="top">
                                        <table style="width: 60%" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td>
                                                    <table style="width: 98%; height: 100px" cellspacing="0" cellpadding="0" border="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblAddTaskSubHeader" SkinID="DashboardText" runat="server"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="height: 3px">
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td>
                                                                <table class="userdetails_content" style="width: 100%; height: 80px" cellspacing="0"
                                                                    cellpadding="0" border="0">
                                                                    <tr class="dashboard_content">
                                                                        <td valign="top">
                                                                            <table style="width: 100%;" cellpadding="3" cellspacing="0" border="0">
                                                                                <tr>
                                                                                    <td style="height: 5px;">
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="width: 1%">
                                                                                            &nbsp;
                                                                                        </td>
                                                                                        <td style="width: 25%; height: 35px" align="left">
                                                                                            <asp:label id="lblName" runat="server"  SkinID="FieldText"></asp:label>
                                                                                        </td>
                                                                                        <td style="width: 1%" >
                                                                                            &nbsp;
                                                                                        </td>
                                                                                        <td align="left">
                                                                                                <asp:textbox id="txtTaskName" runat="server"></asp:textbox>
                                                                                        </td>
                                                                                        <td style="width: 2%">
                                                                                            <asp:customvalidator id="vcstFileName" runat="server" clientvalidationfunction="ClientValidationTaskName"
                                                                                                controltovalidate="txtTaskName" cssclass="mandatory" validateemptytext="True"
                                                                                                text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                                                        </td>
                                                                                        <td style="width: 2%">
                                                                                            &nbsp;
                                                                                        </td>
                                                                                </tr>
                                                                                <tr>
                                                                                 <td style="width: 1%">
                                                                                       &nbsp;
                                                                                    </td>
                                                                                    <td style="width: 25%; height: 35px" align="left">
                                                                                        <asp:label id="lblDescription" runat="server" SkinID="FieldText"></asp:label>
                                                                                    </td>
                                                                                    <td style="width: 1%" >
                                        
                                                                                    </td>
                                                                                    <td align="left">
                                                                                       <asp:textbox id="txtDescription" runat="server" width="300px" height="90px" textmode="MultiLine"></asp:textbox>
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                        <asp:customvalidator id="vcstImport" runat="server" clientvalidationfunction="ClientValidationDescription"
                                                                                            controltovalidate="txtDescription" cssclass="mandatory" validateemptytext="True"
                                                                                            text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:customvalidator>
                                                                                    </td>
                                                                                    <td style="width: 2%">
                                                                                        &nbsp;
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td style="height: 5px;">
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td class="box_footer">
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="height: 10px;" valign="top">
                                    <td>
                                    </td>
                                </tr>
                                <tr style="height: 20px;" valign="top">
                                    <td valign="top" align="left">
                                        <table width="10%" cellpadding="2" cellspacing="0" border="0">
                                            <tr valign="top">
                                                <td valign="top">
                                                    <asp:button id="cmdAddTask" runat="server" onclick="cmdAddTask_Click" />
                                                </td>
                                                <td valign="top">
                                                    <asp:button id="cmdAddMoreTask" runat="server" onclick="cmdAddMoreTask_Click" />
                                                </td>
                                                <td valign="top">
                                                 <asp:button id="cmdCancel" runat="server" causesvalidation="False" onclick="cmdCancel_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr style="height: 10px;" valign="top">
                                    <td>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:hiddenfield id="hinhErrorMesgForName" runat="server" />
    <asp:hiddenfield id="hinhErrorMesgForDesc" runat="server" />
</asp:Content>
