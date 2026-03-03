<%@ Page Title="" Language="C#" MasterPageFile="Subjects.Master" AutoEventWireup="true" CodeBehind="TrackList.aspx.cs" Inherits="Acceliant.Subjects.TrackList" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cphSubjects" runat="server">
<link rel='stylesheet' href='../css/calendar.css' title='calendar'/>
<script language="javascript" src="../Scripts/calendar.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">       
        function fnSetDateFormat(oDateFormat) {
            oDateFormat['FullYear']; 	//Example = 2007
            oDateFormat['Year']; 		//Example = 07
            oDateFormat['FullMonthName']; //Example = January
            oDateFormat['MonthName']; 	//Example = Jan
            oDateFormat['Month']; 		//Example = 01
            oDateFormat['Date']; 		//Example = 01
            oDateFormat['FullDay']; 		//Example = Sunday
            oDateFormat['Day']; 			//Example = Sun
            oDateFormat['Hours']; 		//Example = 01
            oDateFormat['Minutes']; 		//Example = 01
            oDateFormat['Seconds']; 		//Example = 01
            //alert(oGlobalDateFormat);
            var sDateString;

            //Example = 01/01/0000  dd/mm/yyyy

            if (oGlobalDateFormat == "1") {
                sDateString = oDateFormat['Date'] + "/" + oDateFormat['Month'] + "/" + oDateFormat['FullYear'];
            }
            //Example = 0000-01-01 yyyy/mm/dd
            if (oGlobalDateFormat == "2") {
                sDateString = oDateFormat['FullYear'] + "/" + oDateFormat['Month'] + "/" + oDateFormat['Date'];
            }
            //Example = Jan-01-0000 mm/dd/yyyy
            if (oGlobalDateFormat == "3") {
                sDateString = oDateFormat['Month'] + "/" + oDateFormat['Date'] + "/" + oDateFormat['FullYear'];
            }
            if (oGlobalDateFormat == "4") {
                sDateString = oDateFormat['Date'] + "-" + oDateFormat['MonthName'] + "-" + oDateFormat['FullYear'];
            }

            return sDateString;
        }
        var month_name = new Array("Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec");

        function SelectedValue(strValue) {
            var t = true;
            if (strValue == "2") {
                if (ClientValidationDate() == true) {
                    t = true;
                }
                else {
                    t = false;
                }
            }
            document.getElementById('<%=hinhSelectedValue.ClientID%>').value = strValue;
            return t;
        }
        function RowClick(chkRow, RowNum, SectionListCount) {
            var CheckBox = document.getElementById(chkRow);
            var chkSelect = "checkbox_" + RowNum + "_";
            for (i = 0; i < SectionListCount; i++) {
                document.getElementById(chkSelect + i).checked = CheckBox.checked;
            }
        }
        function ColumnClick(chkColumnHeader, ColumnID, SubjectsCount) {
            var CheckBox = document.getElementById(chkColumnHeader);
            var chkSelect;
            for (i = 0; i < SubjectsCount; i++) {
                chkSelect = "checkbox_" + i + "_" + ColumnID;
                document.getElementById(chkSelect).checked = CheckBox.checked;
            }
        }
        function SectionClick(chkSectionClick, chkColumnHeader, chkRow, RowNum, SectionListCount) {
            if (document.getElementById(chkSectionClick).checked == false) {
                document.getElementById(chkRow).checked = false;
                document.getElementById(chkColumnHeader).checked = false;
            }
        }

        function OpenUnschedulePage(URL) {
            ShowPopup(800, 500, URL)
            //window.open(URL, '', 'width=700,height=400 ,screenX=100,screenY=150,left=50,top=150,toolbar=1,scrollbars=1');
            return false;
        }
        function OpenCRFHeader(URL) {
            ShowPopup(800, 500, URL)
            return false;
        }
        function ClientValidationDate() {
            var errorMessage = document.getElementById('<%=hinhErrMsg.ClientID%>').value.split('|');
            var objDate = document.getElementById('<%=txtDate.ClientID%>');
            var objlblMessage = document.getElementById('<%=lblStatusMsg.ClientID%>');
            var objimgDateAlert = document.getElementById('<%=imgDateAlert.ClientID%>');
            var objStatus = document.getElementById('<%=ddlStatus.ClientID%>');
            var objimgStatusAlert = document.getElementById('<%=imgStatusAlert.ClientID%>');
            var Status = objStatus.value;         
            var Index = -1;
            var Date = objDate.value;
            if (Date.length == 0)
                Index = 0;
            else if (CheckWithDate(Date, 1) == false) {
                Index = 2;
            }
            else if (Status.length == 0) {
                Index = 1
            }

            if (Index == -1) {
                objDate.className = 'textBox';
                objlblMessage.value = '';
                objlblMessage.style.visibility = 'hidden';
                objimgDateAlert.style.visibility = 'hidden';
                objimgStatusAlert.style.visibility = 'hidden';
                return true;
            }
            else {
                objlblMessage.style.visibility = 'visible';
                objimgDateAlert.style.visibility = 'visible';
                objlblMessage.innerHTML = errorMessage[Index];
                objDate.className = 'ValidtionStyle';
                return false;
            }

            if (Status.length == 0) {
                Index = 1;
            }
            if (Index == -1) {
                objStatus.className = 'textBox';
                objlblMessage.value = '';
                objlblMessage.style.visibility = 'hidden';
                objimgStatusAlert.style.visibility = 'hidden';
                return true;
            }
            else {              
                objlblMessage.style.visibility = 'visible';
                objlblMessage.innerHTML = errorMessage[Index];
                objStatus.className = 'ValidtionStyle';
                alert(Index);
                if (Index == 1)
                    objimgStatusAlert.style.visibility = 'visible';
                else
                    objimgDateAlert.style.visibility = 'visible';

                return false;
            }
        }
        function CheckWithDate(pNewValue, val) {
            pNewValue = document.getElementById('<%=txtDate.ClientID%>').value;
            var theInput = pNewValue;
            var theDay = theInput.substring(0, theInput.indexOf("-"));
            var theMon = theInput.substring(theInput.indexOf("-") + 1, theInput.lastIndexOf("-"));
            var theYear = theInput.substring(theInput.lastIndexOf("-") + 1, theInput.length);
            var monFlag = 0;
            var monIndx = 0;
            var scrdate = "";
            for (var i = 0; i < month_name.length; i++) {
                if (theMon.toLowerCase() == month_name[i].toLowerCase()) {
                    monFlag = 1;
                    monIndx = i + 1;
                    if (monIndx <= 9)
                        monIndx = "0" + monIndx;
                    break;
                }
            }
            scrdate = monIndx + "/" + theDay + "/" + theYear;
            var snrdate = new Date(scrdate);

            var date2 = document.getElementById('<%=hinhDate.ClientID%>').value;
            var currDate = new Date(date2);
            var dd = currDate.getDate();
            var mm = currDate.getMonth() + 1;
            var yy = currDate.getFullYear();

            var dd1 = snrdate.getDate();
            var mm1 = snrdate.getMonth() + 1;
            var yy1 = snrdate.getFullYear();

            var cdate = mm + "-" + dd + "-" + yy;
            var sdate = mm1 + "-" + dd1 + "-" + yy1;

            enrdate = new Date(cdate);
            snrdate = new Date(sdate);
            if (snrdate > enrdate) {
                return false;
            }
        }
       
</script>
<table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td>
            </td>
        </tr>       
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td class="tdnowrap" valign="bottom">
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
									<td class="pageImage dyn-color" style="width:1%" nowrap>
									<img src="../images/ListPageIcon.png" class="imgListPageIcon" />
									</td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblSubjectListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
                                    <td>
                                        <asp:ValidationSummary ID="vsumMessage" runat="server" CssClass="mandatory" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="tdnowrap"> 
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <asp:Panel ID="pnlNoPrivilege" runat="server">
                    <tr>
                        <td class="subheader dyn-color" align="right">
                            <table border="0" cellpadding="1" cellspacing="1" style="width: 100%">
                                <tr valign="middle">
                                    <td class="tdnowrap" width="25%" align="left">
                                        <asp:Label ID="lblVisitName" runat="server" SkinID="DashBoardText"></asp:Label>
                                        &nbsp;<asp:DropDownList ID="ddlVisits" runat="server" CssClass="dropDownStyle" style="float:none"  OnSelectedIndexChanged="ddlVisits_SelectedIndexChanged"
                                        AutoPostBack="true">
                                        </asp:DropDownList>
                                    </td>
                                    <td class="tdnowrap" width="25%" align="left">
                                        <asp:Label ID="lblDate" runat="server" SkinID="DashBoardText"></asp:Label>
                                        &nbsp;&nbsp;<asp:TextBox ID="txtDate" style="float:none" runat="server"></asp:TextBox> 										
                                        <img src='../Images/cal.png' alt="" height="16px" align="top" onmouseover="fnInitCalendar(this, '<%=txtDate.ClientID%>', 'style=../css/calendar_blue.css,instance=single,close=true', '4')"/>       
                                        <asp:Image ID="imgDateAlert" runat="server" Height="15px" Width="15px" />                                                                         
                                    </td>
                                    <td class="tdnowrap" width="20%" align="left">
                                        <asp:Label ID="lblMark" runat="server" SkinID="DashBoardText"></asp:Label>
                                        &nbsp;<asp:DropDownList ID="ddlStatus" runat="server" style="float:none" CssClass="dropDownStyle">
                                        </asp:DropDownList>&nbsp;
                                        <asp:Image ID="imgStatusAlert" runat="server" Height="15px" Width="15px" /> 
                                        <asp:Button ID="cmdApply" runat="server"  onclick="cmdApply_Click" />
                                    </td>                                   
                                    <td class="tdnowrap" width="40%" align="right">
                                        <asp:Button ID="cmdFilter" runat="server" onclick="cmdFilter_Click" CausesValidation="false"/>
                                        <asp:Button ID="cmdReset" runat="server" onclick="cmdReset_Click" CausesValidation="false"/>
                                    </td>                                    
                                </tr>
                            </table>
                        </td>
                    </tr>
                    </asp:Panel>
					<tr style="height: 3px;">
                    <td>
                    </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center" style="overflow:scroll">
                                        <asp:GridView ID="dbgTrackList" runat="server" Width="100%" OnRowCommand="dbgTrackList_RowCommand"                                                                                  
                                            OnRowDataBound="dbgTrackList_RowDataBound" AllowSorting="True"
                                            ShowHeaderWhenEmpty="True"  SkinID="RegularGridView">                                           
                                            <Columns>                                                
                                                <asp:TemplateField SortExpression="SITE"> 
                                                    <HeaderTemplate>
                                                        <table cellspacing="4">                                                          
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtsite" runat="server"></asp:TextBox>
                                                                </td>
                                                            </tr>  <tr>
                                                                <td>
                                                                   <asp:LinkButton id="lnkSite" runat="server" SkinID="GridHeaderLink"></asp:LinkButton>                                                                   
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>                                                   
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSite" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                        <asp:HiddenField ID="hinhCRFObjectID" runat="server" />
                                                        <asp:HiddenField ID="hinhSiteType" runat="server" />
                                                        <asp:HiddenField ID="hinhSiteID" runat="server" />
                                                        <asp:HiddenField ID="hinhTrackPageStatus" runat="server" />
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="10%"/>
                                                </asp:TemplateField>                                                
                                                <asp:TemplateField SortExpression="SUBJECTID"> 
                                                    <HeaderTemplate>
                                                        <table cellspacing="4">                                                          
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtsubjectid" runat="server"></asp:TextBox>
                                                                </td>
                                                            </tr>  <tr>
                                                                <td>
                                                                   <asp:LinkButton id="lnkSubjectID" runat="server" CausesValidation="false" SkinID="GridHeaderLink"></asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </HeaderTemplate>                                                   
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkSubjectID" runat="server" CommandName="NAVIGATE" CommandArgument='<%# Eval("CRFOBJECTID")%>' SkinID="GridLink"></asp:LinkButton>
                                                        <asp:Label ID="lblVersionID" runat="server" Font-Size="X-Small" ></asp:Label>
                                                        <asp:HiddenField ID="hinhScreeningID" runat="server" />
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="10%"/>
                                                </asp:TemplateField> 
                                                <asp:TemplateField>                                                    
                                                    <ItemTemplate>
                                                    <table width="100%" cellspacing="2" cellpadding="0" border="0">
                                                    <tr>
                                                    <td>
														<asp:ImageButton ID="imgHeader" runat="server" ImageAlign="Left" CommandName="Header" CommandArgument='<%# Eval("CRFOBJECTID")%>' ToolTip="CRF Header" />
                                                     </td>
													 <td>
                                                        <asp:ImageButton ID="imgUnschedule" runat="server" ImageAlign="Left" CommandName="Unschdeule" CommandArgument='<%# Eval("CRFOBJECTID")%>' ToolTip="Followup/UnSchedule Visit" />
                                                     </td>
													<td>
                                                        <asp:ImageButton ID="imgAuditTrail" runat="server" ImageAlign="Left" CommandName="AuditTrail" CommandArgument='<%# Eval("CRFOBJECTID")%>' />														
														<asp:HiddenField ID="hinhNotes" runat="server" />
                                                        <asp:HiddenField ID="hinhAttachments" runat="server" />  													
                                                    </td>
													<td>
														<asp:CheckBox ID="chkRowCheck" runat="server" />       
													</td>
                                                    </tr>
                                                    </table>              
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="8%"/>
                                                </asp:TemplateField> 
                                                    <asp:TemplateField>
                                                    <HeaderTemplate>     
                                                        <asp:Label ID="lblHeader" runat="server" SkinID="GridHeaderLink"></asp:Label>                           
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRowCheck" runat="server" SkinID="GridRowLabel"></asp:Label>                                                        
                                                    </ItemTemplate>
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
					<tr>
                            <td style="background-color: white" height="5px" valign="top">
                                <table width="100%" cellpadding="5" border="0">
                                    <tr>
                                        <td style="width: 50%" valign="top">
                                            <table width="100%" cellpadding="0" cellspacing="5" border="0">
                                                <tr>
                                                    <td class="TrackReceive" style="width: 15px">
                                                    </td>
                                                    <td style="width: 50px">
                                                        <asp:Label ID="lblReceive" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </td>
                                                    <td class="TrackDuplicate" style="width: 15px">
                                                    </td>
                                                    <td style="width: 60px">
                                                        <asp:Label ID="lblDuplicate" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </td>
                                                    <td class="TrackMissing" style="width: 15px">
                                                    </td>
                                                    <td style="width: 50px">
                                                        <asp:Label ID="lblMissing" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </td>
                                                    <td class="TrackNoEntry" style="width: 15px">
                                                    </td>
                                                    <td style="width: 60px">
                                                        <asp:Label ID="lblNoEntry" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </td>
                                                    <td class="TrackEntry" style="width: 15px">
                                                    </td>
                                                    <td style="width: 50px">
                                                        <asp:Label ID="lblEntry" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </td>
                                                    <td class="TrackEntered" style="width: 15px">
                                                    </td>
                                                    <td style="width: 60px">
                                                        <asp:Label ID="lblEntered" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </td>
                                                    <td class="TrackArchived" style="width: 15px">
                                                    </td>
                                                    <td style="width: 60px">
                                                        <asp:Label ID="lblArchived" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </td>
                                                    <td class="TrackDeleted" style="width: 15px">
                                                    </td>
                                                    <td style="width: 60px">
                                                        <asp:Label ID="lblDeleted" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </td>
													<td style="width: 300px">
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
        <tr style="height:50px;">
        <td>
        </td>
        </tr>
</table>            
 <asp:HiddenField ID="hinhErrMsg" runat="server" />
 <asp:HiddenField ID="hinhSelectedValue" runat="server" />
 <asp:HiddenField ID="hinhDate" runat="server" />
</asp:Content>
