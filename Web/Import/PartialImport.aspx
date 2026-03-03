<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PartialImport.aspx.cs" Inherits="Acceliant.Import.PartialImport" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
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
        $(".dyn-color").css("background-color", "<%=mstrColor%>");
        $(".dyn-fore-color").css("color", "<%=mstrColor%>");
    });
    function ShowPanel(pnlData, btn) {
        var table = document.getElementById('dbgImportMapData');
        var pnlmapdata = document.getElementById('dbgImportMapData_' + pnlData);
        var header = table.getElementsByTagName('div');
       // alert(header.length);
        for (var i = 0; i < header.length; i++) {
           if (header[i].id == 'dbgImportMapData_' + pnlData) {
                pnlmapdata.style.display = (pnlmapdata.style.display == "none") ? 'Block' : 'none';
            }
            else {
             //   alert(header[i].id);
                var pnlheader = document.getElementById(header[i].id);
                pnlheader.style.display = 'none';
            }
        }
        
        return false;
    }
</script>
<body style="margin-top: 2px; margin-bottom: 2px; margin-left: 2px; margin-right: 2px">
    <form id="hfrmPartialImport" runat="server">
        <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
            <tr style="height: 30px;">
                <td>&nbsp;
                </td>
            </tr>
            <tr>
                <td>
                    <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td valign="bottom">
                                <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                            <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" />
                                        </td>
                                        <td valign="bottom" align="left" style="width: 27%;">
                                            <asp:Label ID="lblPartialImportHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        </td>
                                        <td valign="bottom" align="right" style="width: 70%;">
                                            <%--  <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>--%>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr style="height: 5px;">
                <td></td>
            </tr>
            <tr>
                <td>
                    <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                        border="0">
                        <tr>
                            <td class="subheader dyn-color" align="right"></td>
                        </tr>
                        <tr style="height: 3px;">
                            <td></td>
                        </tr>
                        <tr>
                            <td valign="top" align="center"></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>&nbsp;
                </td>
            </tr>
            <tr class="dashboard_content">
                <td valign="top" align="center">
                    <table border="0" width="100%" cellspacing="3" cellpadding="0">
                        <tr>
                            <td>
                                <asp:GridView ID="dbgImportMapData" runat="server" Width="100%" CellPadding="1" CellSpacing="1"
                                    BorderStyle="Solid" BorderWidth="0px" CssClass="GridViewStyle" GridLines="None" OnRowDataBound="dbgImportMapData_RowDataBound"
                                    HorizontalAlign="Left" ShowHeaderWhenEmpty="True">
                                    <AlternatingRowStyle CssClass="GridViewAlternatingRowStyle" />
                                    <HeaderStyle CssClass="GridViewHeaderStyle" HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <RowStyle CssClass="GridViewRowStyle" HorizontalAlign="Left" />
                                    
                                </asp:GridView>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr>

                            <td>
                                <asp:Button ID="cmdPartialImport" runat="server" OnClick="cmdPartialImport_Click" />
                                <asp:Button ID="cmdClear" runat="server" OnClick="cmdClear_Click" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
