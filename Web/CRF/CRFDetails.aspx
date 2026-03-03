<%@ Page Title="" Language="C#" MasterPageFile="CRFAddOn.Master" AutoEventWireup="true" CodeBehind="CRFDetails.aspx.cs" Inherits="Acceliant.CRF.CRFDetails" %>
<asp:Content ID="CRFDetailsContent" ContentPlaceHolderID="cphPageContent" runat="server">
<script language="javascript" type="text/javascript">
    function showHideSpan(pnlSectionsClientID, imgShowHideClientID) {
        imgShowHide = document.getElementById(imgShowHideClientID);
        objSpan = document.getElementById(pnlSectionsClientID);
        if (objSpan.style.display == "none") {
            objSpan.style.display = "";
            imgShowHide.src = "../Images/CloseDiv.png";
        }
        else {
            objSpan.style.display = "none";
            imgShowHide.src = "../Images/OpenDiv.png";
        }
    }
</script>

<table width="99%" cellpadding="0" cellspacing="0" style="height: 480px;" border="0">
    <tr>
    <td>
        <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
        <td>
        <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
            <tr>
                <td align="left" style="width: 80%" valign="bottom">
                    <asp:label id="lblHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                </td>
            </tr>
        </table>
        </td>
        </tr>
        </table>
    </td>
    </tr>
    <tr style="height: 18px;">
    <td>
    </td>
    </tr>
    <tr>
        <td>
            <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0"
                class="table_border">
                <tr style="height:28px;">
                    <td class="subheader dyn-color" align="left">
                        <table style="width: 70%" align="left" cellpadding="0" cellspacing="0" border="0">
                            <tr>
                                <td style="width: 2%">
                                    &#160;
                                </td>
                                <td>
                                    <asp:Image ID="imgUserList" runat="server" ImageAlign="AbsMiddle" ImageUrl="../images/user-list-icon.png" />
                                </td>
                                <td>
                                    <asp:Label ID="lblSubjectID" runat="server" CssClass="bg-itxt"></asp:Label>
                                </td>
                               <td>
                                    <div class="subheader-splitter">
                                    </div>
                               </td>
                                <td>
                                    <asp:Label ID="lblInitials" runat="server" CssClass="bg-itxt"></asp:Label>
                                </td>
                               <td>
                                    <div class="subheader-splitter">
                                    </div>
                               </td>
                                <td>
                                    <asp:Label ID="lblSiteInfo" runat="server" CssClass="bg-itxt"></asp:Label>
                                </td>
                               <td>
                                    <div class="subheader-splitter">
                                    </div>
                               </td>
                                <td>
                                    <asp:Label ID="lblEnrollment" runat="server" CssClass="bg-itxt"></asp:Label>
                                </td>
                               <td>
                                    <div class="subheader-splitter">
                                    </div>
                               </td>
                                <td>
                                    <asp:Label ID="lblStatus" runat="server" CssClass="bg-itxt"></asp:Label>
                                </td>
                               <td>
                                    <div class="subheader-splitter">
                                    </div>
                               </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="center" valign="top">
                    <table style="width: 99%; vertical-align:top;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                    <td valign="top" align="center">
                        <div style="overflow: auto; height: 430px;">
                            <asp:DataList ID="dtlVisits" runat="server" RepeatColumns="3" 
                            RepeatDirection="Horizontal" ItemStyle-VerticalAlign="Top" onitemdatabound="dtlVisits_ItemDataBound"  OnItemCommand="dtlVisits_ItemCommand"
                            Width="99%">
                            <ItemTemplate>
                                            <table style="width: 360px; vertical-align:top;" cellpadding="2" cellspacing="0" border="0">
                                                <tr>
                                                    <td align="left" valign="top">
                                                        <table cellpadding="0" align="left" cellspacing="0" width="100%" border="0">
                                                            <tr>
                                                                <td class="subheader dyn-color">
                                                                    <%--<asp:Image ID="imgShowHide" runat="server" CommandName="ShowHide"  CommandArgument='<%# Eval("VISITID")%>'/>--%>
                                                                    <asp:ImageButton ID="imgShowHide" runat="server" CommandName="ShowHide" CommandArgument='<%# Eval("VISITID")%>'/>
                                                                </td>
                                                                <td align="left" valign="middle" style="width:96%" class="box_headerWithoutBorder">
                                                                    <asp:Label ID="lblVisitName" runat="server" SkinID="DashboardText"></asp:Label>
                                                                </td>
                                                                <td style="width:2%" class="box_headerWithoutBorder">
                                                                <img src="../images/settings.png" style="cursor:hand;" alt="dropdown_img"
                                                                            width="22" height="22" align="middle" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        </td>
                                                    </tr>
                                                <tr>
                                                   <td>
                                                        <asp:Panel ID="pnlSections" runat="server">
                                                            <table cellpadding="0" cellspacing="0" width="100%" class="userdetails_content">
                                                                <tr style="height: 18px;" class="dashboard_content">
                                                                    <td>
                                                                        <asp:Repeater ID="rptSections" runat="server" OnItemDataBound="rptSections_ItemDataBound">
                                                                            <HeaderTemplate>
                                                                                <table border="0" width="100%">
                                                                            </HeaderTemplate>
                                                                            <ItemTemplate>
                                                                                <tr style="height: 18px;">
                                                                                    <td valign="top" align="left">
                                                                                        <table cellpadding="0" cellspacing="0" width="100%" border="0">
                                                                                            <tr>
                                                                                                <td>
                                                                                                <table cellpadding="0" cellspacing="1" width="100%">
                                                                                                <tr>
                                                                                                <td style="width: 15px;">
                                                                                                    &#160;
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:Image ID="imgSectionStatus" runat="server" />    
                                                                                                    <asp:HyperLink ID="lnkSection" runat="server" SkinId="HomeLink"></asp:HyperLink>
                                                                                                    <asp:PlaceHolder ID="plhImages" runat="server"></asp:PlaceHolder>
                                                                                                </td>
                                                                                                </tr>
                                                                                                </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <hr />
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </td>
                                                                                </tr>
                                                                            </ItemTemplate>
                                                                            <FooterTemplate>
                                                                                     <tr style="height: 18px;">
                                                                                     <td></td>
                                                                                     </tr>
                                                                                    <tr>
                                                                                        <td class="box_footer">
                                                                                        </td>
                                                                                    </tr>
                                                                                </table>
                                                                            </FooterTemplate>
                                                                        </asp:Repeater>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                            </table>
                             </ItemTemplate>
                        </asp:DataList>
                        </div>
                    </td>
                    </tr>
                    </table>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>
</asp:Content>
