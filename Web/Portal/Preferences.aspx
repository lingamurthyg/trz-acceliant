<%@ Page Title="" Language="C#" MasterPageFile="~/MasterFiles/Main.Master" AutoEventWireup="true"
    CodeBehind="Preferences.aspx.cs" Inherits="Acceliant.Portal.Preferences" %>

<%@ Register Src="~/UserControls/HeaderControl.ascx" TagName="HeaderControl" TagPrefix="uc1" %>
<asp:Content ID="HomeContent" ContentPlaceHolderID="cphMain" runat="server">
    <script type="text/javascript">
        var lstrSelectedColor;
        lstrSelectedColor = "<%=strColor%>";
        lstrSelectedColor = lstrSelectedColor.slice(1, 7);
    </script>    
     <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script type="text/javascript" src="../Scripts/jquery.miniColors.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {           
            /*dialogue box center align code*/
            jQuery.fn.center = function () {
                this.css("position", "absolute");
                this.css("top", Math.max(0, (($(window).height() - $(this).outerHeight()) / 2) + $(window).scrollTop()) + "px");
                this.css("left", Math.max(0, (($(window).width() - $(this).outerWidth()) / 2) + $(window).scrollLeft()) + "px");
                return this;
            }

            $(document).ready(function () {
                $(".dyn-color").css("background-color", "<%=strColor%>");
            });
            $("#cboChangeColor").change(function () {

                if ($("#cboChangeColor>option:selected").val() == "1") {
                    $(".dyn-color").css("background-color", "#4a8bc3");
                    $("#titleTxt").css('color', '#4a8bc3');
                } else if ($("#cboChangeColor>option:selected").val() == "2") {
                    $(".dyn-color").css('background-color', '#6f8745');
                    $("#titleTxt").css('color', '#6f8745');
                } else if ($("#cboChangeColor>option:selected").val() == "3") {
                    $(".dyn-color").css('background-color', '#86618f');
                    $("#titleTxt").css('color', '#86618f');
                }
            });

           
            $(".color-picker").miniColors({
                letterCase: 'uppercase',
                change: function (hex, rgb) {
                    logData: ('change', hex, rgb);
                },
                open: function (hex, rgb) {
                    logData: ('open', hex, rgb);
                },
                close: function (hex, rgb) {
                    logData: ('close', hex, rgb);
                }
            });          
        });
      
        function ChangeTheme()
        {
            $('#theamsDialogue').fadeIn('fast');
            $("#theamsDialogue #add-job-dialog").center();
            $('#theamsDialogue').css('height', $(document).height());
            return false;
        }       
    </script>
    <script type="text/javascript" language="javascript">

        function colorToHex(color) {
            if (color.substr(0, 1) === '#') {
                return color;
            }
            var digits = /(.*?)rgb\((\d+), (\d+), (\d+)\)/.exec(color);

            var red = parseInt(digits[2]);
            var green = parseInt(digits[3]);
            var blue = parseInt(digits[4]);

            var rgb = blue | (green << 8) | (red << 16);
            return digits[1] + '#' + rgb.toString(16);
        }

        function Call(val) {        
            $('#theamsDialogue').fadeOut('fast');
            var strChosenColor = colorToHex($(".dyn-color").css("background-color"));
            document.getElementById('<%=hinhSelectedColor.ClientID%>').value = strChosenColor;
        }

    </script>
    <table style="width: 100%;" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td class="header dyn-color">
                <table style="width: 100%; margin-top: 0px;" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td align="right" valign="top" style="width: 75%">&#160;
                        </td>
                        <td style="height: 50px; width: 12%">&#160;
                        </td>
                        <td align="left" style="width: 20%">
                            <uc1:HeaderControl ID="HeaderControl1" runat="server" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <!----------canvas dialogue start------------->
    <div id="theamsDialogue" class="canvas" style="width: 50%">
        <div class="dialog" id="add-job-dialog">
            <div class="dialog-content">
                <h1 class="canvas_mainheading">
                    <%=strColorThemes%></h1>
                <div class="mainsubContent">
                    <span class="leftCol">
                        <%=strPrimaryColor%></span><span>
                            <input id="color1" type="hidden" name="color1" class="color-picker" /></span>
                </div>
                <div align="left">
                    <input type="button" id="submitBtn" value="OK" onclick="javascript: Call(this);" />
                </div>
            </div>
        </div>
    </div>
    <!----------canvas dialogue end------------->
    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 20px">
            <td style="width: 2%">&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td style="width: 2%">&nbsp;</td>
            <td>
                <table style="width: 80%" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <table cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 1%" class="pageImage dyn-color">
                                        <img src="../images/preference.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td style="width: 99%">&nbsp;&nbsp;<asp:Label ID="lblUserPreferences" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 20px">
                        <td style="width: 2%">&nbsp;</td>
                        <td>&nbsp;</td>
                    </tr>
                    <tr style="height: 2px">
                        <td colspan="2">
                            <asp:ValidationSummary ID="vsumPreferences" runat="server" CssClass="mandatory" />
                        </td>
                    </tr>
                    <tr valign="top" style="height: 350px">

                        <td colspan="2">
                            <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 50%" align="left" valign="top">
                                        <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                            <tr class="box_header">
                                                <td>
                                                    <asp:Label ID="lblTimeZoneHeader" SkinID="DashboardText" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr style="height: 3px">
                                                <td></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table style="width: 100%" class="userdetails_content" cellpadding="2" cellspacing="0" border="0">

                                                        <tr style="height: 3px" class="dashboard_content">
                                                            <td colspan="3"></td>
                                                        </tr>
                                                        <tr class="dashboard_content">
                                                            <td>&nbsp;
                                                            </td>
                                                            <td style="width: 35%">
                                                                <asp:Label ID="lblTimeZone" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td>&nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr class="dashboard_content">
                                                            <td>&#160;
                                                            </td>
                                                            <td colspan="2">
                                                                <asp:DropDownList ID="cboTimeZone" runat="server" Width="402px" OnSelectedIndexChanged="cboTimeZone_SelectedIndexChanged"
                                                                    AutoPostBack="True">
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr class="dashboard_content">
                                                            <td>&#160;
                                                            </td>
                                                            <td style="width: 35%">&nbsp;
                                                            </td>
                                                            <td>&nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr class="dashboard_content" style="height: 50px">
                                                            <td colspan="3">&nbsp;
                                                            </td>
                                                        </tr>

                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="box_footer">&nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td style="width: 2%">&nbsp;
                                    </td>
                                    <td style="width: 50%" valign="top">
                                        <asp:Panel ID="pnlDefaultPageLayout" runat="server">
                                            <table style="width: 70%" cellpadding="0" cellspacing="0" align="left">
                                                <tr class="box_header">
                                                    <td colspan="5">
                                                        <asp:Label ID="lblDefaultHomePageLayout" runat="server" SkinID="DashboardText"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr style="height: 3px">
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <table style="width: 100%" class="userdetails_content" cellpadding="2" cellspacing="0" align="left">

                                                            <tr style="height: 3px" class="dashboard_content">
                                                                <td colspan="5"></td>
                                                            </tr>
                                                            <tr class="dashboard_content">
                                                                <td>&nbsp;
                                                                </td>
                                                                <td style="width: 35%">
                                                                    <asp:Label ID="lblQueries" runat="server" SkinID="FieldText"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:RadioButton ID="radQueriesShow" runat="server" GroupName="Clinical" />
                                                                </td>
                                                                <td>
                                                                    <asp:RadioButton ID="radQueriesHide" runat="server" GroupName="Clinical" />
                                                                </td>
                                                                <td>&nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr class="dashboard_content">
                                                                <td>&nbsp;
                                                                </td>
                                                                <td style="width: 35%">
                                                                    <asp:Label ID="lblInbox" runat="server" SkinID="FieldText"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:RadioButton ID="radInboxShow" runat="server" GroupName="Forum" />
                                                                </td>
                                                                <td>
                                                                    <asp:RadioButton ID="radInboxHide" runat="server" GroupName="Forum" />
                                                                </td>
                                                                <td>&nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr class="dashboard_content">
                                                                <td>&nbsp;
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblSubjects" runat="server" SkinID="FieldText"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:RadioButton ID="radSubjectsShow" runat="server" GroupName="News" />
                                                                </td>
                                                                <td>
                                                                    <asp:RadioButton ID="radSubjectsHide" runat="server" GroupName="News" />
                                                                </td>
                                                                <td>&nbsp;
                                                                </td>
                                                            </tr>
                                                              <tr class="dashboard_content">
                                                                <td>&nbsp;
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblIPM" runat="server" SkinID="FieldText"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:RadioButton ID="radIPMShow" runat="server" GroupName="IPM" />
                                                                </td>
                                                                <td>
                                                                    <asp:RadioButton ID="radIPMHide" runat="server" GroupName="IPM" />
                                                                </td>
                                                                <td>&nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr class="dashboard_content">
                                                                <td colspan="5">&nbsp;
                                                                </td>
                                                            </tr>

                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="box_footer">&#160;
                                                    </td>

                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </td>
                                </tr>
                                <tr>
                                    <td>&#160;
                                    </td>
                                    <td>&#160;
                                    </td>
                                    <td>&#160;
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 150px" align="left" valign="top">
                                        <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                            <tr class="box_header">
                                                <td>
                                                    <asp:Label ID="lblSecretQuestionAnswerHeader" runat="server" SkinID="DashboardText"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height: 3px"></td>
                                            </tr>
                                            <tr>

                                                <td>
                                                    <table style="width: 100%" class="userdetails_content" cellpadding="2" cellspacing="0" border="0">


                                                        <tr style="height: 3px" class="dashboard_content">
                                                            <td colspan="5"></td>
                                                        </tr>
                                                        <tr class="dashboard_content">
                                                            <td>&nbsp;
                                                            </td>
                                                            <td style="width: 35%">
                                                                <asp:Label ID="lblSecretQuestion1" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="cboSecretQuestion1" runat="server" Width="145px" Height="22px"
                                                                    OnSelectedIndexChanged="cboSecretQuestion1_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td style="width: 2%">&nbsp;
                                                            </td>
                                                            <td valign="bottom">&nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr class="dashboard_content">
                                                            <td>&nbsp;
                                                            </td>
                                                            <td style="width: 35%">
                                                                <asp:Label ID="lblSecretAnswer1" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtSecretAnswer1" runat="server" MaxLength="20" Width="141px"></asp:TextBox>
                                                            </td>
                                                            <td style="width: 2%" colspan="2">
                                                               &nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr class="dashboard_content">
                                                            <td>&nbsp;
                                                            </td>
                                                            <td style="width: 35%">
                                                                <asp:Label ID="lblSecretQuestion2" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="cboSecretQuestion2" runat="server" Width="145px" Height="22px"
                                                                    OnSelectedIndexChanged="cboSecretQuestion2_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td style="width: 2%" colspan="2">&nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr class="dashboard_content">
                                                            <td>&nbsp;
                                                            </td>
                                                            <td style="width: 35%">
                                                                <asp:Label ID="lblSecretAnswer2" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtSecretAnswer2" runat="server" MaxLength="20" Width="141px"></asp:TextBox>
                                                            </td>
                                                            <td style="width: 2%" colspan="2">
                                                              &nbsp;
                                                            </td>
                                                        </tr>
                                                        <tr class="dashboard_content">
                                                            <td colspan="5">&nbsp;
                                                            </td>
                                                        </tr>


                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="box_footer">&#160;
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td style="width: 2%; height: 150px;">&#160;
                                    </td>
                                    <td style="height: 150px" align="left" valign="top">
                                        <table style="width: 70%" cellpadding="0" cellspacing="0">
                                            <tr class="box_header">
                                                <td>
                                                    <asp:Label ID="lblThemeHeader" runat="server" SkinID="DashboardText"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height: 3px"></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <table class="userdetails_content" style="width: 100%" cellpadding="2" cellspacing="0">
                                                        <tr style="height: 3px" class="dashboard_content">
                                                            <td colspan="5"></td>
                                                        </tr>
                                                        <tr class="dashboard_content">
                                                            <td>&nbsp;
                                                            </td>
                                                            <td style="width: 35%">
                                                                <asp:Label ID="lblSelectTheme" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td style="width: 2%"></td>
                                                            <td>&#160;
                                                            </td>
                                                            <td colspan="2" valign="middle">
                                                                <asp:ImageButton ImageUrl="../images/ColorPicker.png" CssClass="color_picker" ID="theamsBtn"
                                                                    CausesValidation="False" runat="server"  OnClientClick="return ChangeTheme();"/>
                                                            </td>
                                                        </tr>
                                                        <tr class="dashboard_content">
                                                            <td>&nbsp;
                                                            </td>
                                                            <td style="width: 35%">
                                                                <asp:Label ID="lblScroll" runat="server" SkinID="FieldText"></asp:Label>
                                                            </td>
                                                            <td style="width: 2%"></td>
                                                            <td>&#160;
                                                            </td>
                                                            <td>
                                                                <asp:RadioButton ID="radScrollYes" runat="server" GroupName="Scroll" />
                                                                <asp:RadioButton ID="radScrollNo" runat="server" GroupName="Scroll" />
                                                            </td>
                                                        </tr>
                                                        <tr class="dashboard_content">
                                                            <td colspan="5">&nbsp;
                                                            </td>
                                                        </tr>

                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="box_footer">&#160;
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="width: 50%" valign="top">

                        <td colspan="2">
                            <table style="width: 10%" cellpadding="0" cellspacing="2" border="0">
                                <tr>
                                    <td align="left">
                                        <asp:Button ID="cmdSaveChanges" runat="server" OnClick="cmdSaveChanges_Click" />
                                    </td>
                                    <td align="left">
                                        <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" CausesValidation="False" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 40px;">
            <td></td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhSecretQuestion1" runat="server" />
    <asp:HiddenField ID="hinhSecretQuestion2" runat="server" />
    <asp:HiddenField ID="hinhLayoutControl" runat="server" />
    <asp:HiddenField ID="hinhSelectedColor" runat="server" />
</asp:Content>
