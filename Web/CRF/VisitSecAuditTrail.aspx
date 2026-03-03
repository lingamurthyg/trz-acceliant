<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="VisitSecAuditTrail.aspx.cs" Inherits="Acceliant.CRF.VisitSecAuditTrail" %>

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
<body>
    <form id="frmSectionAuditTrail" runat="server">
        <table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
            <tr style="height: 10px">
                <td></td>
            </tr>
            <tr>
                <td>
                    <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td class="tdnowrap" valign="bottom">
                                <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                            <img src="../images/ListPageIcon.png" style="width: 20px; height: 20px;" />
                                        </td>
                                        <td valign="bottom" align="left" style="width: 27%;">
                                            <asp:Label ID="lblHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        <%--</td>--%>
                                       <%-- <td valign="bottom" align="left" style="width: 27%;">--%>
                                            <asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>&nbsp;
                                        <asp:Label ID="lblSubjecID" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label><asp:Label
                                            ID="lblSubjectIDVal" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                            &nbsp;<asp:Label ID="lblInitials" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label><asp:Label
                                                ID="lblInitialsVal" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        </td>

                                        <td valign="bottom" align="right" style="width: 70%;">
                                            <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                    <%--<table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td class="page-heading dyn-fore-color" valign="bottom">
                                <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                                    <tr>
                                        <td valign="bottom" align="left" style="width: 27%;">
                                            <asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>&nbsp;
                                        <asp:Label ID="lblSubjecID" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label><asp:Label
                                            ID="lblSubjectIDVal" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                            &nbsp;<asp:Label ID="lblInitials" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label><asp:Label
                                                ID="lblInitialsVal" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>--%>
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
                                            <asp:ValidationSummary ID="vsumGroups" runat="server" CssClass="mandatory" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>&nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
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
                    <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                        border="0">
                        <tr>
                            <td class="subheader dyn-color" align="right">
                                <table border="0" cellpadding="2" cellspacing="1" style="width: 100%">
                                    <tr valign="middle">
                                        <td width="50%" align="left">
                                            <%-- <asp:Label ID="lblSubjecID" runat="server" SkinID="DashBoardText"></asp:Label>
                                        <asp:Label ID="lblSubjectIDVal" runat="server" SkinID="DashBoardText"></asp:Label>--%>
                                        &nbsp;<asp:Label ID="lblSiteID" runat="server" SkinID="DashBoardText"></asp:Label>
                                            <asp:Label ID="lblSiteIDVal" runat="server" SkinID="DashBoardText"></asp:Label>
                                            &nbsp;<%--<asp:Label ID="lblInitials" runat="server" SkinID="DashBoardText"></asp:Label>
                                        <asp:Label ID="lblInitialsVal" runat="server" SkinID="DashBoardText"></asp:Label>--%>
                                        </td>
                                        <td align="right">
                                            <asp:Button ID="cmdFilter" runat="server" OnClick="cmdFilter_Click" />
                                            <asp:Button ID="cmdReset" runat="server" OnClick="cmdReset_Click" />
                                            <asp:Button ID="cmdPrev" runat="server" Text="<<" OnClick="cmdPrev_Click" />
                                            <asp:Button ID="cmdNext" runat="server" Text=">>" OnClick="cmdNext_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr style="height: 3px;">
                            <td></td>
                        </tr>
                        <tr>
                            <td class="tdnowrap" valign="top" align="center">
                                <asp:GridView ID="dbgAuditList" runat="server" Width="100%" OnRowDataBound="dbgAuditList_RowDataBound"
                                    AllowSorting="True" OnSorting="SortGrid" ShowHeaderWhenEmpty="True" SkinID="RegularGridView">
                                    <Columns>
                                        <asp:TemplateField ItemStyle-Wrap="true" SortExpression="FIRSTNAME">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtLoginID" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:LinkButton ID="lnkHeaderUser" runat="server" CommandName="Sort" CommandArgument="FIRSTNAME"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblUser" runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="10%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-Wrap="false" SortExpression="CRFTIMESTAMP">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtDateTime" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:LinkButton ID="lnkHeaderTime" runat="server" CommandName="Sort" CommandArgument="CRFTIMESTAMP"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblTimeStamp" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="12%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="DEVICETYPE">
                                            <HeaderTemplate>
                                                <table cellspacing="4" border="0">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtDevice" runat="server" Width="80%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:LinkButton ID="lnkHeaderDevice" runat="server" CommandName="Sort" CommandArgument="DEVICETYPE"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblDevice" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="7%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="CRFAUDITTRAILS.VERSIONID" Visible="false">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtVersionID" runat="server" Width="80%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:LinkButton ID="lnkHeaderVersionID" runat="server" CommandName="Sort" CommandArgument="CRFAUDITTRAILS.VERSIONID"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblVersion" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="5%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="VISITNAME" Visible="false">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtVisitName" runat="server" Width="80%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:LinkButton ID="lnkHeaderVisitName" runat="server" CommandName="Sort" CommandArgument="VISITNAME"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblVisitName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="10%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="SECTIONLABEL">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtSectionName" runat="server" Width="80%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:LinkButton ID="lnkHeaderSectionName" runat="server" CommandName="Sort" CommandArgument="SECTIONLABEL"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblSectionName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="10%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="FIELDNAME">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtFieldName" runat="server" Width="80%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:LinkButton ID="lnkHeaderFieldName" runat="server" CommandName="Sort" CommandArgument="FIELDNAME"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblFieldName" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                <asp:HiddenField ID="hinhFieldName" runat="server" />
                                            </ItemTemplate>
                                            <HeaderStyle/>
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="OLDVALUE">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtOldValue" runat="server" Width="80%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:LinkButton ID="lnkHeaderOldValue" runat="server" CommandName="Sort" CommandArgument="OLDVALUE"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblOldValue" runat="server" SkinID="GridRowLabel"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="10%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="VALUE">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtNewValue" runat="server" Width="80%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:LinkButton ID="lnkHeaderNewValue" runat="server" CommandName="Sort" CommandArgument="VALUE"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblNewValue" runat="server" SkinID="MandatoryText"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle Width="10%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-Wrap="false" SortExpression="DESCRIPTION">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtDescription" runat="server" Width="80%"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:LinkButton ID="lnkHeaderDescription" runat="server" CommandName="Sort" CommandArgument="DESCRIPTION"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                <asp:HiddenField ID="hinhStatus" runat="server" />
                                            </ItemTemplate>
                                            <HeaderStyle Width="10%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-Wrap="true" SortExpression="COMMENTS">
                                            <HeaderTemplate>
                                                <table cellspacing="4">
                                                    <tr>
                                                        <td>
                                                            <asp:TextBox ID="txtComments" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:LinkButton ID="lnkHeaderComments" runat="server" CommandName="Sort" CommandArgument="COMMENTS"
                                                                SkinID="GridHeaderLink"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblComments" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                <asp:HiddenField ID="hinhMRRowID" runat="server" />
                                            </ItemTemplate>
                                            <HeaderStyle/>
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
                    </table>
                </td>
            </tr>
            <tr height="40px">
                <td></td>
            </tr>
        </table>
        <asp:HiddenField ID="hinhCRFObjectID" runat="server" />
        <asp:HiddenField ID="HinhVisitID" runat="server" />
        <asp:HiddenField ID="HinhSectionID" runat="server" />
    </form>
</body>
</html>
