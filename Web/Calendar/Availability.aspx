<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Availability.aspx.cs" Inherits="Acceliant.Calendar.Availability" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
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
<script language="javascript" src="../Scripts/Common.js" type="text/javascript"> </script>
<body>
    <form id="frmAvailability" runat="server">
<table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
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
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        <asp:Label ID="lblViewUserCalendar" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                    </td>
                                    <td valign="bottom" align="right" style="width: 70%;">
                                        &#160;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 10px;">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td class="subheader dyn-color" align="left">
                            <table style="width: 60%;" cellpadding="2" cellspacing="0" border="0">
                                <tr>
                                    <td>
                                        <asp:Label ID="lblShowCalendar" runat="server" SkinID="FieldBoldText"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlAvailDay" runat="server">
                                            <asp:ListItem Value="01">1</asp:ListItem>
                                            <asp:ListItem Value="02">2</asp:ListItem>
                                            <asp:ListItem Value="03">3</asp:ListItem>
                                            <asp:ListItem Value="04">4</asp:ListItem>
                                            <asp:ListItem Value="05">5</asp:ListItem>
                                            <asp:ListItem Value="06">6</asp:ListItem>
                                            <asp:ListItem Value="07">7</asp:ListItem>
                                            <asp:ListItem Value="08">8</asp:ListItem>
                                            <asp:ListItem Value="09">9</asp:ListItem>
                                            <asp:ListItem Value="10">10</asp:ListItem>
                                            <asp:ListItem Value="11">11</asp:ListItem>
                                            <asp:ListItem Value="12">12</asp:ListItem>
                                            <asp:ListItem Value="13">13</asp:ListItem>
                                            <asp:ListItem Value="14">14</asp:ListItem>
                                            <asp:ListItem Value="15">15</asp:ListItem>
                                            <asp:ListItem Value="16">16</asp:ListItem>
                                            <asp:ListItem Value="17">17</asp:ListItem>
                                            <asp:ListItem Value="18">18</asp:ListItem>
                                            <asp:ListItem Value="19">19</asp:ListItem>
                                            <asp:ListItem Value="20">20</asp:ListItem>
                                            <asp:ListItem Value="21">21</asp:ListItem>
                                            <asp:ListItem Value="22">22</asp:ListItem>
                                            <asp:ListItem Value="23">23</asp:ListItem>
                                            <asp:ListItem Value="24">24</asp:ListItem>
                                            <asp:ListItem Value="25">25</asp:ListItem>
                                            <asp:ListItem Value="26">26</asp:ListItem>
                                            <asp:ListItem Value="27">27</asp:ListItem>
                                            <asp:ListItem Value="28">28</asp:ListItem>
                                            <asp:ListItem Value="29">29</asp:ListItem>
                                            <asp:ListItem Value="30">30</asp:ListItem>
                                            <asp:ListItem Value="31">31</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlAvailMon" runat="server">
                                            <asp:ListItem Value="01">January</asp:ListItem>
                                            <asp:ListItem Value="02">February</asp:ListItem>
                                            <asp:ListItem Value="03">March</asp:ListItem>
                                            <asp:ListItem Value="04">April</asp:ListItem>
                                            <asp:ListItem Value="05">May</asp:ListItem>
                                            <asp:ListItem Value="06">June</asp:ListItem>
                                            <asp:ListItem Value="07">July</asp:ListItem>
                                            <asp:ListItem Value="08">August</asp:ListItem>
                                            <asp:ListItem Value="09">September</asp:ListItem>
                                            <asp:ListItem Value="10">October</asp:ListItem>
                                            <asp:ListItem Value="11">November</asp:ListItem>
                                            <asp:ListItem Value="12">December</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlAvailYear" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdShow" runat="server" Width="50px" OnClick="cmdShow_Click"></asp:Button>
                                    </td>
                                    <td>
                                        <asp:ImageButton Style="z-index: 0" ID="imbPrev" runat="server" ImageUrl="../Images/medPrev1.png"
                                            OnClick="imbPrev_Click"></asp:ImageButton>
                                    </td>
                                    <td>
                                        <asp:ImageButton Style="z-index: 0" ID="imbNext" runat="server" ImageUrl="../Images/medNext1.png"
                                            OnClick="imbNext_Click"></asp:ImageButton>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height: 3px;">
                        <td>
                        </td>
                    </tr>
                    <tr>
                    <td>
                        <table style="width: 60%;" cellpadding="2" cellspacing="0" border="0">
                        <tr>
                        <td>
                            <asp:Label ID="lblShowingTime" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        </tr>
                        </table>
                        
                    </td>
                    </tr>
                    <tr>
                    <td>
                        <table style="width: 60%;" cellpadding="2" cellspacing="0" border="0">
                        <tr>
                        <td>
                            <asp:Label ID="lblMouseOver" runat="server" SkinID="FieldText"></asp:Label>
                        </td>
                        </tr>
                        </table>
                        
                    </td>
                    </tr>
                    <tr>
                        <td valign="top" align="center">
                        <div style="overflow: auto; height: 100px;">
                            <table border="0" cellspacing="1" cellpadding="1" width="100%">
                                <tr class="GridViewHeaderStyle">
                                    <td width="10%">
                                        <asp:Label ID="lblName" runat="server" SkinID="FieldBoldText"></asp:Label>
                                    </td>
                                    <td width="2%">
                                        00
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        01
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        02
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        03
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        04
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        05
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        06
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        07
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        08
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        09
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        10
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        11
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        12
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        01
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        02
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        03
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        04
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        05
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        06
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        07
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        08
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        09
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        10
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                    <td width="2%">
                                        11
                                    </td>
                                    <td width="2%">
                                        &#160;
                                    </td>
                                </tr>
                                <asp:Label ID="lblAvailDetail" runat="server"></asp:Label>
                            </table>
                        </div>
                        </td>
                    </tr>
                    <tr style="height: 10px;">
                        <td>
                        </td>
                    </tr>
                    <tr>
                    <td>
                    <table style="width: 20%;" align="left" cellpadding="2" cellspacing="0">
                    <tr>
                        <td style="width: 10%; height: 15px;" class="scheduleTimeBusy">
                            &#160;
                        </td>
                        <td>
                            <asp:Label ID="lblBusy" runat="server"></asp:Label>
                        </td>
                        <td style="width: 10%; height: 15px;" class="GridViewAlternatingRowStyle">
                            &#160;
                        </td>
                        <td>
                            <asp:Label ID="lblFree" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr style="height:10px;">
                    <td>
                    </td>
                    </tr>
                </table>
                    </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="table_footer">
                            </div>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height: 10px;">
            <td>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hinhDate" runat="server" />
    <asp:HiddenField ID="hinhaddrlist" runat="server" />
    </form>
</body>
</html>
