<%@ Page Title="Patient Home" Language="C#" MasterPageFile="EproSite.master" AutoEventWireup="true" Inherits="Acceliant.EPRO.PatientHome" Codebehind="PatientHome.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <h2>
        <asp:Label ID="lblDashboard" runat="server"></asp:Label></h2>
        <br />
    <!-- Outer Table -->
    <table cellpadding="0" cellspacing="0" style="width: 100%; height: 300px;">
        <tr>
            <td colspan="3">
                <asp:Label ID="lblErrorMsg" runat="server" Visible="false"></asp:Label>
            </td>
        </tr>
        <tr>
            <!-- Left Column -->
            <td style="width: 70%; vertical-align: top;">
                <!-- Profile, What's New? Table -->
                <table style="width: 100%; height: 80px;">
                    <tr>
                        <td style="width: 35%; vertical-align: top">
                            <!-- Profile Table -->
                            <table style="width: 100%; height: 100px;" cellpadding="0" cellspacing="0">
                                <tr>
                                    <td style="width: 12px; height: 12px" class="rounded-box-top-left">
                                    </td>
                                    <td style="width: 250px" class="rounded-box-top-middle">
                                    </td>
                                    <td style="width:12px;" class="rounded-box-top-right">
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" class="rounded-box-content" colspan="3">
                                        <table width="90%">
                                            <tr>
                                                <td align="left">
                                                    <img src="Images/user_photo.jpg" border="1" style="width: 40px; height: 50px" />
                                                </td>
                                                <td>
                                                    <span class="sub-header"><asp:HyperLink ID="lbtName" runat="server" NavigateUrl="Registration/PatientRegistrationView.aspx"></asp:HyperLink>
                                                    </span><br />
                                                    <span class="sub-header-content"><%--<asp:Label ID= "lblAddress" runat="server"></asp:Label>--%>
                                                     <asp:TextBox ID="lblAddress" runat="server" Wrap="true" ReadOnly="true" BorderStyle="None" BorderWidth="0" ></asp:TextBox>
                                                    </span>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 12px; height: 12px" class="rounded-box-bottom-left">
                                    </td>
                                    <td style="width: 250px;" class="rounded-box-content-bottom">
                                    </td>
                                    <td style="width: 12px; height: 12px" class="rounded-box-bottom-right">
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <!-- Space Column -->
                        <td style="width: 2%">
                        </td>
                        <!-- What's New? Table -->
                        <td style="width: 63%; vertical-align: top;">
                            <table cellpadding="0" cellspacing="0" style="width: 100%; display:none">
                                <tr>
                                    <td class="section-head">
                                        What's New?
                                    </td>
                                </tr>
                                <tr>
                                    <td class="section-head-base">
                                    </td>
                                </tr>
                                <tr>
                                    <td class="section-content" style="vertical-align: top">
                                        <a href="#">Get discounts on Yearly Subscriptions</a><br />
                                        <a href="#">Pay bills on-line and get 5% discount</a><br />
                                        <a href="#">New Health Cards for privilege customers</a><br />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
                <!-- Spacer -->
                <div class="spacer">
                </div>
                <!-- Upcoming Visits Table -->
                <table style="width: 100%;" cellpadding="0" cellspacing="0">
                    <tr>
                        <td class="section-head">
                            <asp:Label ID="lblUpComingVisits" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="section-head-base">
                        </td>
                    </tr>
                    <tr>
                        <td class="section-content" style="vertical-align: top">
                            <div style="height: 20px">
                                <span class="message">
                                <asp:Label ID="lblCurrentScheduledVisit" runat="server"></asp:Label></span>
                                
                            </div>

                        
                            <!-- Upcoming Visits Table -->

                           <table style="width: 100%;" cellpadding="5px" cellspacing="5px" border="0">
                                <tr>
                                    <td>
                                    <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                    <asp:GridView ID="GridView1" runat="server" Width="654px"  AutoGenerateColumns="False" CssClass="GridView">
                                    <AlternatingRowStyle CssClass="AltRowStyle" />
                                        <Columns>
                                             <asp:BoundField DataField="VISITDATE" DataFormatString="{0:dd-MMM-yyyy}" HeaderText="Visit Date" >
                                                
                                             </asp:BoundField>
                                             <asp:BoundField DataField="VISITNAME" HeaderText="Visit Name">
                                                
                                             </asp:BoundField>
                                             <asp:BoundField DataField="SECTIONNAME" HeaderText="Section Name">
                                               
                                             </asp:BoundField>
                                             <asp:BoundField DataField="SECTIONSTATUS" HeaderText="Section Status">
                                               
                                             </asp:BoundField>

                                         </Columns>
                                                                
                               
                                </asp:GridView>

                                    
                                    </td>
                                </tr>
                                </table>

                        </td>
                    </tr>
                </table>
            </td>
            <!-- Space Column -->
            <td style="width: 2%">
                &nbsp;
            </td>
            <!-- Right Column -->
            <td style="width: 28%; vertical-align: top">
                <table style="width: 100%; display:none" cellpadding="0" cellspacing="0">
                    <tr>
                        <td class="links-section1-head">
                            I Need to..
                        </td>
                    </tr>
                    <tr>
                        <td class="links-section1-content">
                            <ul>
                                <li><a href="#">Know about Epro</a></li>
                                <li><a href="#">Go through screening</a></li>
                                <li><a href="#">Contact Site Investigator</a></li>
                                <li><a href="#">Know the provider</a></li>
                            </ul>
                        </td>
                    </tr>
                </table>
                <div class="spacer2">
                </div>
                <table style="width: 100%;" cellpadding="0" cellspacing="0">
                    <tr>
                        <td class="links-section1-head">
                            Inbox
                        </td>
                    </tr>
                    <tr>
                        <td class="links-section1-content">
                            <table width="100%" cellpadding="1" cellspacing="0">
                                <tr>
                                    <th colspan="2">
                                        <asp:Label ID="lblnewMsg" runat="server" Text=""></asp:Label>
                                    </th>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblInbox" runat="server" Visible="false"></asp:Label>
                                    </td>
                                </tr>
                                <tr class="inbox-content">
                                    <td>
                                        <asp:GridView ID="InboxGrid" runat="server" AutoGenerateColumns="False" ShowHeader="False"
                                            Width="100%">
                                            <Columns>
                                                <asp:BoundField DataField="FROMLOGINID"></asp:BoundField>
                                                <asp:HyperLinkField DataNavigateUrlFormatString="Messages.aspx?id={0}" DataTextField="MESSAGESUBJECT"
                                                    NavigateUrl="Messages.aspx"></asp:HyperLinkField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <!-- <td></asp:Label>Jim Smith</td><td><a href="#">Patient Approval</a></td></tr>
                           <tr class="inbox-content"><td>John Thompson</td><td><a href="#">Screening Notice</a></td></tr>
                           <tr class="inbox-content"><td>Tom Perkins</td><td><a href="#">Approval</a></td></tr>
                           <tr class="inbox-content"><td>David Mirike</td><td><a href="#">Visit Notification</a></td></tr>
                           <tr class="inbox-content"><td>Doug McCall</td><td><a href="#">Urgent Visit</a></td></tr> -->
                            </table>
                        </td>
                    </tr>
                </table>
                <div class="spacer2">
                </div>
                <table style="width: 100%; display:none" cellpadding="0" cellspacing="0">
                    <tr>
                        <td class="links-section1-head">
                            How May We Help You?
                                    </td>
                    </tr>
                    <tr>
                        <td class="links-section1-content">
                            <ul>
                                <li><a href="#">Request an appointment</a></li>
                                <li><a href="#">Renew my subscription</a></li>
                                <li><a href="#">Pay My Bill</a></li>
                            </ul>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
