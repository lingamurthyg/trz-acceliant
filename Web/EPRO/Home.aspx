<%--//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : Home.aspx
//   CLASS NAME(S)	    : 
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 18-Sep-2010
//   Current Version #	: <1.000>
//
/////////////////////////////////////// REVISIONS ////////////////////////////////
//
// Date		     Name			         Version#    Description
// -----------	----------------------- ----------  ------------------------------
// 
//////////////////////////////////////////////////////////////////////////////////--%>
<%@ Page Title="Home Page" Language="C#" MasterPageFile="EproSite.master" AutoEventWireup="true" Inherits="Acceliant.EPRO.Home" Codebehind="Home.aspx.cs" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
    <script language="javascript" src="http://code.jquery.com/jquery-1.4.3.min.js"></script>
    <script language="javascript" type="text/javascript">
    </script>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
    <div id="dvFlash" runat="server">
    </div>
    <table>
        <tr>
            <td>
                <hr style="width: 0" />
            </td>
        </tr>
        <tr>
            <td style="vertical-align: top">
                <table>
                    <tr>
                        <td width="50%" style="vertical-align: text-top">
                            <%--<h3>Welcome to EPRO</h3>--%>
                            <h3> <asp:Label ID="lblEproHeading" runat="server" Text=""></asp:Label></h3>
                        </td>
                        <td>&nbsp;&nbsp;</td>
                        <td width="50%" align="justify" style="vertical-align: text-top">
                            <%--<h3>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Our Value To You</h3>--%>
                            <h3>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblEproHeading1" runat="server" Text=""></asp:Label></h3>
                        </td>
                    </tr>
                    <tr>
                       <td style="text-align: justify">
                          <asp:Label ID="lblEproHome" runat="server"></asp:Label>
                        </td>
                        <td>&nbsp;&nbsp;</td>
                        <td style="vertical-align: top">
                        <asp:Label ID="lblEproValue" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
                <table width="100%">
                    <tr>
                        <td valign="top">
                            <!-- EXTERNAL LINKS -->
                            <table cellpadding="0" cellspacing="0">
                                <tr>
                                    <td style="width: 10px; height: 30px" class="LeftGrey">
                                    </td>
                                    <td style="width: 250px" class="MiddleGrey">
                                        <asp:Label ID="lblExternalLinks" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 10px" class="RightGrey">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" class="DataGrey">
                                        <asp:BulletedList ID="lstExternalLinks" BulletStyle="Square" runat="server" DisplayMode="LinkButton"
                                            OnClick="bltlstExternalLinks_Click">
                                        </asp:BulletedList>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 10px; height: 10px" class="LeftBottomGrey">
                                    </td>
                                    <td style="width: 250px" class="MiddleBottomGrey">
                                    </td>
                                    <td style="width: 10px" class="RightBottomGrey">
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td valign="top">
                            <table cellpadding="0" cellspacing="0">
                                <tr>
                                    <td style="width: 10px; height: 30px" class="LeftGrey">
                                    </td>
                                    <td style="width: 250px" class="MiddleGrey">
                                        <asp:Label ID="lblHow" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 10px" class="RightGrey">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" class="DataGrey">
                                        <p>
                                            <ul>
                                                <li id="lstButtin1" runat="server">
                                                    <asp:LinkButton ID="lkbRegister" runat="server" PostBackUrl="~/TermsAndCondition.aspx"></asp:LinkButton></li>
                                                <li>
                                                    <asp:LinkButton ID="lkbContactUs" runat="server" PostBackUrl="~/ContactUs.aspx"></asp:LinkButton></li>
                                                <li id="lstButtin2" runat="server">
                                                    <asp:LinkButton ID="lkbChangeProfile" runat="server" PostBackUrl="~/Registration/PatientRegistrationView.aspx"></asp:LinkButton></li>
                                            </ul>
                                        </p>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 10px; height: 10px" class="LeftBottomGrey">
                                    </td>
                                    <td style="width: 250px" class="MiddleBottomGrey">
                                    </td>
                                    <td style="width: 10px" class="RightBottomGrey">
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td valign="top">
                            <!-- I NEED TO... -->
                            <table cellpadding="0" cellspacing="0" style="display: none">
                                <tr>
                                    <td style="width: 10px; height: 30px" class="LeftGrey">
                                    </td>
                                    <td style="width: 250px" class="MiddleGrey">
                                        I Need To ...
                                    </td>
                                    <td style="width: 10px" class="RightGrey">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" class="DataGrey">
                                        <p>
                                            <ul>
                                                <li><a href="#">Know about ePro </a></li>
                                                <li><a href="#">Go through screening </a></li>
                                                <li><a href="#">Contact Site Investigator </a></li>
                                                <li><a href="#">Know the provider</a> </li>
                                            </ul>
                                        </p>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 10px; height: 10px" class="LeftBottomGrey">
                                    </td>
                                    <td style="width: 250px" class="MiddleBottomGrey">
                                    </td>
                                    <td style="width: 10px" class="RightBottomGrey">
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td valign="top" id="tdDocs" runat="server">
                            <!-- EXTERNAL LINKS -->
                            <table cellpadding="0" cellspacing="0">
                                <tr>
                                    <td style="width: 10px; height: 30px" class="LeftGrey">
                                    </td>
                                    <td style="width: 250px" class="MiddleGrey">
                                        <%-- Related Documents--%>
                                        <asp:Label ID="lblRelatedDoc" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 10px" class="RightGrey">
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" class="DataGrey">
                                        <asp:BulletedList ID="lstDocument" BulletStyle="CustomImage" BulletImageUrl="~/Images/pdf.JPG"
                                            runat="server" DisplayMode="LinkButton" OnClick="bltlstDocument_Click">
                                        </asp:BulletedList>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 10px; height: 10px" class="LeftBottomGrey">
                                    </td>
                                    <td style="width: 250px" class="MiddleBottomGrey">
                                    </td>
                                    <td style="width: 10px" class="RightBottomGrey">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
            <td width="1">
                <br>
            </td>
            <td valign="top" style="vertical-align: text-top">
                <asp:PlaceHolder ID="plhldVideo" runat="server"></asp:PlaceHolder>
            </td>
        </tr>
    </table>
</asp:Content>
