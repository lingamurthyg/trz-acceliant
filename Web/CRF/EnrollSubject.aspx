<%@ Page Title="" Language="C#" MasterPageFile="CRF.Master" AutoEventWireup="true" CodeBehind="EnrollSubject.aspx.cs" Inherits="Acceliant.CRF.EnrollSubject" %>
<asp:Content ID="TitleContent" ContentPlaceHolderID="cphPageContent" runat="server">
  <script language="javascript" src="..\scripts\calendar.js" type="text/javascript"></script>
    <script language="javascript" src="..\scripts\partialdatecalendar.js" type="text/javascript"></script>
    <link rel='stylesheet' href='../css/calendar.css' title='calendar'/>
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script language="javascript" type="text/javascript">
        function ShowHideDisQualifySpan(txtID,flag) {
            if (flag == "0") {
                document.getElementById(txtID).value = "";
                document.getElementById("spnDisQualify").style.display = "none";
            }
            if (flag == "1") {
                document.getElementById("spnDisQualify").style.display = "block";
            }
        }
        function ClientValidationComments(val, args) {                      
            if (document.getElementById('<%=radDisqualify.ClientID%>').checked == true) {
                var errorMessage = document.getElementById('<%=hinhCommentsErrMsg.ClientID%>').value;
                var objComments = document.getElementById('txtComments');
                if (args.Value.length == 0) {
                    val.errormessage = errorMessage;

                    args.IsValid = false;
                }
                else {
                    args.IsValid = true;
                }
                return;
            }           
        }
        function ClientValidationDate(val, args) {          
            var errorMessage = document.getElementById('<%=hinhEnrollDateErrMsg.ClientID%>').value.split('|'); 
             var objEnrollDate = document.getElementById('<%=txtEnrollDate.ClientID%>').value;             
             var Index = -1;
             var NewValue = args.Value;           
             document.getElementById('<%=hinhEnrollDate.ClientID%>').value = objEnrollDate;
             if (objEnrollDate == '' || objEnrollDate == 'DD/MM/YYYY' || objEnrollDate == 'YYYY/MM/DD' || objEnrollDate == 'MM/DD/YYYY' || objEnrollDate == 'DD-MON-YYYY') {                
                 Index = 3;
                 val.errormessage = errorMessage[0];
                 objEnrollDate.className = 'ValidtionStyle';
                 args.IsValid = false;
                 return false;
             }          
             var Isvalid = CheckWithDate(NewValue, val);            
             if ( Isvalid != 0) {
                 Index = 4;
                 if (Isvalid == 1) {                    
                     val.errormessage = errorMessage[1];
                 }
                 else if (Isvalid == 2)
                 {                    
                      val.errormessage = errorMessage[2];
                 }
                 objEnrollDate.className = 'ValidtionStyle';
                 args.IsValid = false;
                 return;
             }
             return false;
         }

        var month_name = new Array("Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec");

        function CheckWithDate(pNewValue, val) {
          
            pNewValue = document.getElementById('<%=hinhEnrollDate.ClientID%>').value;
            var objEnrollDate1 = document.getElementById('<%=txtEnrollDate.ClientID%>').value;   
                 var theInput = pNewValue;
                 var theDay = theInput.substring(0, theInput.indexOf("-"));
                 var theMon = theInput.substring(theInput.indexOf("-") + 1, theInput.lastIndexOf("-"));
                 var theYear = theInput.substring(theInput.lastIndexOf("-") + 1, theInput.length);
                 var monFlag = 0;
                 var monIndx = 0;
                 var Enrolldate = "";     
                 for (var i = 0; i < month_name.length; i++) {
                     if (theMon.toLowerCase() == month_name[i].toLowerCase()) {
                         monFlag = 1;
                         monIndx = i + 1;
                         if (monIndx <= 9)
                             monIndx = "0" + monIndx;
                         break;
                     }
                 }    
                 Enrolldate = monIndx + "/" + theDay + "/" + theYear;
                 var Enrdate = new Date(Enrolldate);
                 var dd1 = Enrdate.getDate();
                 var mm1 = Enrdate.getMonth() + 1;
                 var yy1 = Enrdate.getFullYear();
                 var Edate = mm1 + "-" + dd1 + "-" + yy1;
              
                //Current Date
                 var today = new Date(); 
                 var date2 = today;
                 var currDate = new Date(date2);
                 var dd = currDate.getDate();
                 var mm = currDate.getMonth() + 1;
                 var yy = currDate.getFullYear();
                 var cdate = mm + "-" + dd + "-" + yy;
               

                //screening Date
                pScreeningValue = document.getElementById('<%=hinhScreeningDate.ClientID%>').value;
                var theInput1 = pScreeningValue;
                var theDay1 = theInput1.substring(0, theInput1.indexOf("-"));
                var theMon1 = theInput1.substring(theInput1.indexOf("-") + 1, theInput1.lastIndexOf("-"));
                var theYear1 = theInput1.substring(theInput1.lastIndexOf("-") + 1, theInput1.length);
                var monFlag1 = 0;
                var monIndx1 = 0;
                var screendate = "";
                for (var i = 0; i < month_name.length; i++) {
                    if (theMon1.toLowerCase() == month_name[i].toLowerCase()) {
                        monFlag1 = 1;
                        monIndx1 = i + 1;
                        if (monIndx1 <= 9)
                            monIndx1 = "0" + monIndx1;
                        break;
                    }
                }

                    screendate = monIndx1 + "/" + theDay1 + "/" + theYear1;
                    var screningdate = new Date(screendate);
                    var dd2 = screningdate.getDate();
                    var mm2 = screningdate.getMonth() + 1;
                    var yy2 = screningdate.getFullYear();
                    var scrngdate = mm2 + "-" + dd2 + "-" + yy2;
                  

                    cdate = new Date(cdate);
                    Enrolldate = new Date(Edate);
                    screningdate = new Date(screendate);
                   
                    if (Enrolldate > cdate) {                     
                        return 1;
                    }
                    else if (screningdate > Enrolldate) {                       
                        return 2;
                    }
                    else
                    {
                        return 0;
                    }

        }
        function QueryValidation() {
            Page_ClientValidate();
            var AlertMsg = document.getElementById("<%=hinhAlertMsg.ClientID%>").value;
            var HasQueries = document.getElementById("<%=hinhHasQueries.ClientID%>").value;
            if (Page_IsValid) {
                if (document.getElementById("<%=radDisqualify.ClientID%>").checked) {
                    if (HasQueries == "1" && document.getElementById("<%=txtDisQualifyText.ClientID%>").value != "") {
                        return confirm(AlertMsg);
                    }
                }
            }
            return Page_IsValid;
        }
    </script>
    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="1" border="0">
                    <tr>
                        <td valign="bottom">
                            <table cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" alt="" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        &nbsp;<asp:Label ID="lblHeader" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td class="tdnowrap" align="right">
                            <asp:Label ID="lblMandatory" runat="server" SkinID="MandatoryText"></asp:Label>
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
                                    <td>
                                        <asp:ValidationSummary ID="vsumEnroll" runat="server" CssClass="mandatory" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <table style="width: 60%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 25%" align="left">
                                        <table style="width: 65%" align="left" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lblLegend" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                <td style="width: 85%">
                                                    <asp:label id="lblErrorMessage" Visible="False" SkinID="MandatoryText" runat="server"></asp:label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="tdnowrap">
                                                    <table class="userdetails_content" style="width: 100%; height: 150px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td>
                                                                <table style="width: 96%" cellpadding="5" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 1%;">
                                                                        </td>
                                                                        <td style="width: 1%">
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 35%">
                                                                            <asp:Label ID="lblScreeningID" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 63%">
                                                                            <asp:Label ID="lblScreeningIDVal" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;">
                                                                        </td>
                                                                        <td style="width: 1%">
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 35%">
                                                                            <asp:Label ID="lblSubjectID" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 63%">
                                                                            <asp:TextBox ID="txtSubjectID" runat="server" Width="150px"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhSubjectIDErrMsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstSubjectID" runat="server" CssClass="mandatory" ValidateEmptyText="True"
                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;">
                                                                        </td>
                                                                        <td style="width: 1%">
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 35%">
                                                                            <asp:Label ID="lblEnrollDate" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                                        </td>
                                                                        <td style="width: 63%">
                                                                            <asp:HiddenField ID="hinhEnrollDateErrMsg" runat="server" />
                                                                            <asp:TextBox ID="txtEnrollDate" runat="server"></asp:TextBox> &nbsp; &nbsp;
                                                                            <img src='../Images/cal.png' style="width: 16px; height: 16px" align="absmiddle"
                                                                                onmouseover="fnInitCalendar(this, '<%=txtEnrollDate.ClientID%>', 'instance=single,close=true', '5')">
                                                                            <asp:CustomValidator ID="vcstEnrollDate" runat="server" CssClass="mandatory" ValidateEmptyText="True"
                                                                             ClientValidationFunction="ClientValidationDate" ControlToValidate="txtEnrollDate"   Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td style="width: 1%;">
                                                                        </td>
                                                                        <td style="width: 1%">
                                                                        </td>
                                                                        <td class="tdnowrap" style="width: 35%">
                                                                        </td>
                                                                        <td style="width: 63%">
                                                                            <asp:RadioButton ID="radEnroll" runat="server" GroupName="Enroll" Checked="true"
                                                                                CssClass="Headerfont" />
                                                                            <asp:RadioButton ID="radDisqualify" runat="server" GroupName="Enroll" CssClass="Headerfont" />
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
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 98%;" align="center" cellpadding="2" cellspacing="0" border="0">
                    <tr>
                        <td>
                          
                            <Span id="spnDisQualify" style="display: none">
                                <table style="width: 60%" align="left" cellpadding="2" cellspacing="0" border="0">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblComments" runat="server" SkinID="FieldBoldText"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td> 
                                             <asp:HiddenField ID="hinhCommentsErrMsg" runat="server" Value="Comments are Mandatory" />                                          
                                            <asp:TextBox ID="txtDisQualifyText" runat="server" Height="91px" TextMode="MultiLine"
                                                Width="300px"></asp:TextBox>     
                                             <asp:CustomValidator ID="vcstComments" runat="server" ClientValidationFunction="ClientValidationComments" 
                                                 ControlToValidate="txtDisQualifyText" CssClass="mandatory" ValidateEmptyText="True"
                                                  Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>                                                                                                                    
                                        </td>
                                    </tr>
                                </table>
                            </Span>
                        </td>
                    </tr>
                    <tr>
                        <td align="left">
                            <asp:Button ID="cmdOK" runat="server" OnClientClick="javascript:return QueryValidation();" OnClick="cmdOK_Click"></asp:Button>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
     <asp:HiddenField ID="hinhEnrollDate" runat="server" />
     <asp:HiddenField ID="hinhScreeningDate" runat="server" />
    <asp:HiddenField ID="hinhHasQueries" runat="server" />
    <asp:HiddenField ID="hinhAlertMsg" runat="server" />
</asp:Content>
