<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EProSubjectList.aspx.cs" Inherits="Acceliant.AccePRO.EProSubjectList" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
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
<script language="javascript" type="text/javascript">
    function SelectSubjectID(pSubjectId, pCrfObjectId, pSiteId) {
        txtSubjectId = document.getElementById('hinhSubjectId').value;
        hinhCrfObjectId = document.getElementById('hinhCrfObjectId').value;
        hinhSiteID = document.getElementById('hinhSiteID').value;
        parent.document.getElementById(txtSubjectId).value = pSubjectId;
        parent.document.getElementById(hinhCrfObjectId).value = pCrfObjectId;
        parent.document.getElementById(hinhSiteID).value = pSiteId;
        ClosePopup();
    }
</script>
<body style="margin-top: 2px; margin-bottom: 2px; margin-left: 2px; margin-right: 2px">
    <form id="hfrmSubjectList" runat="server">
    <table cellspacing="0" cellpadding="2" width="100%" border="0">
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom"><br /></td>
                    </tr>
                    <tr>
                        <td valign="bottom"> 
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                            <tr>
                            <td class="pageImage dyn-color" style="width:1%" nowrap>
                            <img src="../images/ListPageIcon.png" style="width:20px;height:20px;" />
                            </td>
                            <td valign="bottom" align="left" style="width: 27%;">
                                <asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
            <td valign="top" colspan="3">
            <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
            <tr>
            <td>
                <asp:Label ID="lblEproSubjectAddToCopy" SkinID="Note" runat="server"></asp:Label>
            </td>
            </tr>
            </table>
            </td>
        </tr>
        <tr valign="top">
            <!-- Start - Added by SPerumal for CR#1187 for alphabetical search-->
            <td valign="top" colspan="3">
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0">
                <tr>
                <td>
                    <asp:Label ID="lblEproSubjects" runat="server" SkinId="PaginationText"></asp:Label>    
                </td>
                <td>
                    <asp:LinkButton runat="server" ID="lnkAButton" OnClick="lnkAButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                    <asp:LinkButton runat="server" ID="lnkBButton" OnClick="lnkBButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                    <asp:LinkButton runat="server" ID="lnkCButton" OnClick="lnkCButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                    <asp:LinkButton runat="server" ID="lnkDButton" OnClick="lnkDButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                    <asp:LinkButton runat="server" ID="lnkEButton" OnClick="lnkEButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                    <asp:LinkButton runat="server" ID="lnkFButton" OnClick="lnkFButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                    <asp:LinkButton runat="server" ID="lnkGButton" OnClick="lnkGButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                    <asp:LinkButton runat="server" ID="lnkHButton" OnClick="lnkHButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                    <asp:LinkButton runat="server" ID="lnkIButton" OnClick="lnkIButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkJButton" OnClick="lnkJButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkKButton" OnClick="lnkKButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkLButton" OnClick="lnkLButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkMButton" OnClick="lnkMButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkNButton" OnClick="lnkNButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkOButton" OnClick="lnkOButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkPButton" OnClick="lnkPButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkQButton" OnClick="lnkQButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkRButton" OnClick="lnkRButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkSButton" OnClick="lnkSButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkTButton" OnClick="lnkTButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkUButton" OnClick="lnkUButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkVButton" OnClick="lnkVButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkWButton" OnClick="lnkWButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkXButton" OnClick="lnkXButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkYButton" OnClick="lnkYButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                <td>
                <asp:LinkButton runat="server" ID="lnkZButton" OnClick="lnkZButton_Click" SkinID="PaginationLink"></asp:LinkButton>
                </td>
                </tr>
                </table>
            </td>
        </tr>
        <!-- End - Added by SPerumal for CR#1187 for alphabetical search -->
        <tr>
            <td class="font2" valign="top" colspan="3">
            <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td class="subheader dyn-color" align="right">
                            <table cellpadding="2" cellspacing="2">
                                <tr>
                                    <td>
                                        <asp:Button ID="cmdShowUp" runat="server" OnClick="cmdShowUp_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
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
                        <td valign="top" align="center"> 
                            <asp:GridView ID="dbgSubjectList" runat="server" SkinID="RegularGridView"
                                Width="100%" OnRowDataBound="dbgSubjectList_RowDataBound">
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtSearchSubject" runat="server" Width="75px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblSubjectHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSubjectID" runat="server" SkinId="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="14%" />
                                    </asp:TemplateField>  
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <table cellspacing="4">
                                                <tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblSiteHeader" runat="server" SkinID="GridHeaderText"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblSiteID" runat="server" SkinId="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="14%" />
                                    </asp:TemplateField>                                                                  
                                    <asp:TemplateField>
                                        <HeaderStyle Width="5%" />
                                        <ItemTemplate>
                                            <asp:Button ID="cmdAdd" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                    <td>
                        <div class="table_footer"></div>
                    </td>
                    </tr>
                    <tr style="height:30px;">
                        <td valign="middle">
                            <table style="width: 99%" align="center" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td align="left" valign="middle">
                                        <asp:Label ID="lblEproMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr style="height:30px;">
                        <td valign="middle">
                            <table style="width: 99%" align="center" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td align="left" valign="middle">
                                        <asp:Label ID="lblWildcardSearch" runat="server" SkinID="Note"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
			
    <asp:HiddenField ID="hinhTrialName" runat="server" />
    <asp:HiddenField ID="hinhLoginId" runat="server" />
    <asp:HiddenField ID="hinhSessionId" runat="server" />
    <asp:HiddenField ID="hinhTranId" runat="server" />
    <asp:HiddenField ID="hinhSubjectId" runat="server" />
    <asp:HiddenField ID="hinhCrfObjectId" runat="server" />
    <asp:HiddenField ID="hinhSiteID" runat="server" />
    </form>
    </body>
</html>
