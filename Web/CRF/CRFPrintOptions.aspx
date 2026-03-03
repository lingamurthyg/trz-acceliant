<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CRFPrintOptions.aspx.cs"
    Inherits="Acceliant.CRF.CRFPrintOptions" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script type="text/javascript" language="javascript">
        function CheckPrintOption(FieldInfo, FieldTypeandMaxLen, FieldCodeList) {
            var chkFieldInfo;
            var chkFieldTypeandMaxLen;
            var chkFieldCodeList;
            chkFieldInfo = document.getElementById(FieldInfo);
            chkFieldTypeandMaxLen = document.getElementById(FieldTypeandMaxLen);
            chkFieldCodeList = document.getElementById(FieldCodeList);
            if (chkFieldInfo.checked) {
                chkFieldTypeandMaxLen.disabled = false;
                chkFieldCodeList.disabled = false;
                chkFieldTypeandMaxLen.checked = true;
                chkFieldCodeList.checked = true;

            }
            else {
                chkFieldTypeandMaxLen.disabled = true;
                chkFieldCodeList.disabled = true;
                chkFieldTypeandMaxLen.checked = false;
                chkFieldCodeList.checked = false;
            }
        }

        function ClientValidation(val) {
            var errorMessage = val.split('|');
            var Index = -1;
            if (document.getElementById('radEntireCRF').checked == false &&
           document.getElementById('radVisit').checked == false &&
           document.getElementById('radSection').checked == false)
                Index = 0;
            else if (document.getElementById('radVisit').checked) {
                var x = document.getElementById("lstVisits");
                Index = 1;
                for (var i = 0; i < x.options.length; i++) {
                    if (x.options[i].selected == true) {
                        Index = -1;
                    }
                }

            }
            else if (document.getElementById('radSection').checked) {
                Index = 2;
                var treeView = document.getElementById('tvwVisitSectionList');
                var checkBoxes = treeView.getElementsByTagName("input");
                var checkedCount = 0;
                for (var i = 0; i < checkBoxes.length; i++) {
                    if (checkBoxes[i].checked) {
                        checkedCount++;
                    }
                }
                if (checkedCount > 0)
                    Index = -1;
            }
            if (Index != -1) {
                document.getElementById('lblErrorMsg').innerHTML = errorMessage[Index];
                return false;
            }

            return;
        }
        function fnClose() {
            ClosePopup();
            return false;
        }

    </script>
</head>
<script type="text/javascript">
    $(document).ready(function () {
        /*dialogue box center align code*/
        jQuery.fn.center = function () {

            this.css("position", "absolute");
            this.css("top", Math.max(0, (($(window).height() - $(this).outerHeight()) / 2) + $(window).scrollTop()) + "px");
            this.css("left", Math.max(0, (($(window).width() - $(this).outerWidth()) / 2) + $(window).scrollLeft()) + "px");
            return this;
        }
        $(".dyn-color").css("background-color", "<%=strColor%>");
        $(".dyn-fore-color").css("color", "<%=strColor%>");
    });
</script>
<body>
    <form id="hfrmCRFPrintOption" runat="server">
    <table width="100%" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td valign="top">
                <table align="center" width="97%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%">
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td style="width: 99%" valign="bottom">
                                        &nbsp;&nbsp;<asp:Label ID="lblPrintCRFOption" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td align="right" style="width: 19%" colspan="2">
                            <asp:Label ID="lblMsgMandatory" runat="server" SkinID="MandatoryText"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                        &nbsp;
                        </td>
                    </tr>
                    <tr valign="top">
                       
                        <td colspan="3" class="subheader dyn-color">
                            <table style="width: 100%" cellpadding="2" cellspacing="0" border="0">
                            <tr>
                                <td valign="top" class="tdnowrap" style="width: 35%">
                                    <asp:Label ID="lblSubjectID" runat="server" skinid="DashboardText"></asp:Label>
                                </td>
                                
                                    <td class="tdnowrap" style="width: 15%">
                                        <asp:Label ID="lblClinicalName" runat="server" skinid="DashboardText"></asp:Label>
                                    </td>
                                    <td class="tdnowrap" style="width: 10%">
                                        <asp:Label ID="lblDBClinicalName" runat="server" skinid="DashboardText"></asp:Label> 
                                    </td>
                                    <td class="tdnowrap" style="width: 10%">
                                        <asp:Label ID="lblInitials" runat="server" skinid="DashboardText"></asp:Label>
                                    </td>
                                    <td class="tdnowrap" style="width: 10%">
                                        <asp:Label ID="lblDBInitial" runat="server" skinid="DashboardText"></asp:Label>
                                    </td>
                                    <td valign="top" class="tdnowrap" align="right" style="width: 20%">
                                        <asp:Button ID="cmdPrint" runat="server" OnClick="cmdPrint_Click" />&nbsp; 
                                        <asp:Button ID="cmdGeneratePdf" runat="server" onclick="cmdGeneratePdf_Click" />&nbsp;<asp:Button
                                            ID="cmdCancel" runat="server" />
                                    </td>
                               </tr>
                            </table>
                        </td>
                        
                    </tr>

                    <tr valign="top" style="height:20px">
                        <td valign="top" colspan="3">
                            <span>
                                <asp:Label ID="lblErrorMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                            </span>
                        </td>
                    </tr>
                     <tr>
                        <td valign="top" colspan="3">
                            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td colspan="3" height="100px" valign="top">
                                        <table style="width: 100%" cellspacing="0" cellpadding="0" border="0">
                                            <tr>
                                                <td>
                                                    <table style="width: 98%; height: 100px" cellspacing="0" cellpadding="0" border="0">
                                                        <tr>
                                                            <td class="box_header">
                                                                <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td style="width: 85%">
                                                                            <asp:Label ID="lblPrintOptions" SkinID="DashboardText" runat="server"></asp:Label>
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
                                                                                    <td>
                                                                                        <table style="width: 100%;">
                                                                                            <tr>
                                                                                                <td class="tdnowrap">
                                                                                                    <asp:RadioButton ID="radEntireCRF" runat="server" GroupName="radPrintOptions" />
                                                                                                </td>
                                                                                                <td style="width: 55%">
                                                                                                    &nbsp;
                                                                                                </td>
                                                                                             <% if (Convert.ToString(ViewState["CRFOBJECTID"]) != "000" )
                                                                                             {%>
                                                                                                <td style="width: 40%" >
                                                                                                     <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
                                                                                                          <tr>
                                                                                                            <td style="width: 85%">
                                                                                                                <asp:Label ID="lblDataOptions" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                                                                                            </td>
                                                                                                          </tr>
                                                                                                          <tr>
                                                                                                            <td >
                                                                                                                <asp:RadioButton ID="radPrintWithData" runat="server" GroupName="radDataOption" />
                                                                                                            </td>
                                                                                                          </tr>
                                                                                                          <tr>
                                                                                                                <td >
                                                                                                                    <asp:RadioButton ID="radPrintBlankPages" runat="server" GroupName="radDataOption" />
                                                                                                                 </td>
                                                                                                         </tr>
                                                                                                    </table>   
                                                                                                </td>   
                                                                                             <%} %>                                                                                              
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:RadioButton ID="radVisit" runat="server" GroupName="radPrintOptions" />
                                                                                                </td>
                                                                                                <td style="width: 35%">
                                                                                                    <asp:ListBox ID="lstVisits" runat="server" Width="100px" SelectionMode="Multiple">
                                                                                                    </asp:ListBox>
                                                                                                </td> 
                                                                                             <% if (Convert.ToString(ViewState["CRFOBJECTID"]) != "000" )
                                                                                             {%>
                                                                                                  <td style="width: 40%" >
                                                                                                      <table style="width: 100%" cellpadding="2" cellspacing="0" border="0">
                                                                                                           <tr class="dashboard_content" style="height: 10%">
                                                                                                                        <td>
                                                                                                                            <asp:Label ID="lblNotesOptions" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                                                                                                        </td>
                                                                                                                    </tr>
                                                                                                                    <tr>
                                                                                                                        <td>
                                                                                                                            <asp:RadioButton ID="radPrintNotes" runat="server" GroupName="radNotesOption"
                                                                                                                                 />
                                                                                                                        </td>
                                                                                                                    </tr>
                                                                                                                    <tr>
                                                                                                                        <td>
                                                                                                                            <asp:RadioButton ID="radNoNotes" runat="server" GroupName="radNotesOption"
                                                                                                                                 />
                                                                                                                        </td>
                                                                                                                    </tr>
                                                                                                          </table>
                                                                                                </td>
                                                                                             <%} %>      
                                                                                            </tr>
                                                                                            <tr>
                                                                                           
                                                                                                <td>
                                                                                                    <asp:RadioButton ID="radSection" runat="server" GroupName="radPrintOptions" />
                                                                                                </td>
                                                                                                <td style="width: 35%">
                                                                                                    &nbsp;
                                                                                                </td>
                                                                                                 <% if (Convert.ToString(ViewState["CRFOBJECTID"]) != "000" )
                                                                                             {%>
                                                                                                 <td style="width: 40%" rowspan="3">
                                                                                                    <table style="width: 100%;display:none;" cellpadding="2" cellspacing="0" border="0">
                                                                                                                   
                                                                                                        <tr class="dashboard_content" style="height: 10%">
                                                                                                                        <td>
                                                                                                                            <asp:Label ID="lblDisplayOptions" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                                                                                                        </td>
                                                                                                                    </tr>
                                                                                                                    <tr>
                                                                                                                        <td>
                                                                                                                            <asp:CheckBox ID="chkMREAsSRE" runat="server" CssClass="checkbox" />
                                                                                                                        </td>
                                                                                                                    </tr>
                                                                                                                </table>
                                                                                                </td>
                                                                                                  <%} %> 
                                                                                                <%else %>   
                                                                                                <%{%>  
                                                                                                 <td style="width: 40%" rowspan="3">
                                                                                                    <table style="width: 100%" cellpadding="2" cellspacing="0" border="0">
                                                                                                                   
                                                                                                        <tr class="dashboard_content" style="height: 10%">
                                                                                                                        <td>
                                                                                                                            <asp:Label ID="lblDisplayOptionsBlankCRF" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                                                                                                        </td>
                                                                                                                    </tr>
                                                                                                                    <tr>
                                                                                                                        <td>
                                                                                                                            <asp:CheckBox ID="chkFieldInfo" runat="server" CssClass="checkbox" />
                                                                                                                        </td>
                                                                                                                    </tr>
                                                                                                                    <tr>
                                                                                                                        <td>
                                                                                                                            <asp:CheckBox ID="chkFieldTypeandMaxLen" runat="server" CssClass="checkbox" />
                                                                                                                        </td>
                                                                                                                    </tr>
                                                                                                                    <tr>
                                                                                                                        <td>
                                                                                                                            <asp:CheckBox ID="chkFieldCodeList" runat="server" CssClass="checkbox" />
                                                                                                                        </td>
                                                                                                                    </tr>
                                                                                                                </table>
                                                                                                </td>                                                                                                   
                                                                                                <%} %>   
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                                 <tr style="height: 20px;" valign="top">
                                                                                    <td>
                                                                                        <table cellpadding="4" cellspacing="2" width="100%" border="0">
                                                                                            <tr>
                                                                                                <td style="width: 96px">
                                                                                                    <asp:TreeView ID="tvwVisitSectionList" runat="server">
                                                                                                    </asp:TreeView>
                                                                                                </td>
                                                                                                <td style="width: 128px">
                                                                                                    &nbsp;
                                                                                                </td>
                                                                                                <td>
                                                                                                    &nbsp;
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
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
    </form>
</body>
</html>
