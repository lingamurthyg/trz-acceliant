<%@ Page Title="" Language="C#" MasterPageFile="~/CRF.Master" AutoEventWireup="true" CodeBehind="AdjudicationLog.aspx.cs" Inherits="Acceliant.CRF.AdjudicationLog" %>
<asp:Content ID="TitleContent" ContentPlaceHolderID="cphPageContent" runat="server">
    <link rel='stylesheet' href='../css/calendar.css' title='calendar'/>
    <table width="100%" border="0" cellspacing="0" cellpadding="0" class="TableBorder" style="height:510px">
        <tr>
            <td valign="top">
              <asp:UpdatePanel ID="pnlUpdate" runat="server">
                                                   <ContentTemplate>
                <table width="100%" border="0" cellspacing="0" cellpadding="4">
                    <tr style="background-image:  url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);" valign="middle">
                    <td style="width:10px">
                           <asp:Image ID="imgSubIcon" runat="server" ImageUrl="~/images/subject.png" />
                       </td>
                        <td style="width:99%">
                            <asp:Label ID="lblHeader" runat="server" SkinID="HeaderText"></asp:Label>
                        </td>
                    </tr> 
                     <tr>
                                    <td align="left" colspan="3">
                                        <asp:Label ID="lblMessage" runat="server" SkinID="Mandatory"></asp:Label>
                                    </td>
                                </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Panel ID="pnlSubjects" runat="server" Visible="false">
                         
                            <table cellpadding="3" width="100%" cellspacing="5" border="0">
                              
                                <tr>
                                    <td align="left" style="width:10%">
                                        <asp:Label ID="lblSubject" runat="server" SkinID="HeaderText"></asp:Label>
                                    </td>
                                    <td align="left" style="width:3%">
                                        :
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="cboSubjects" runat="server" AutoPostBack="True" 
                                            onselectedindexchanged="cboSubjects_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" style="height:15px">
                                        </td>
                                </tr>

                                 <tr>
                                    <td colspan="3" style="height:15px">
                                     <asp:Panel ID="pnlSubjectInfo" runat="server" Visible="false">
                                          <table cellpadding="3" width="75%" cellspacing="1" border="0" 
                                              class="GridViewStyle">
                                            <tr class="crftreetopbg">
                                                <td style="width:10%" align="left">
                                                    <asp:Label ID="lblSubjectID" runat="server" SkinID="HeaderText"></asp:Label>
                                                </td>
                                                 <td style="width:10%" align="left">
                                                     <asp:Label ID="lblSiteID" runat="server" SkinID="HeaderText"></asp:Label>
                                                </td>
                                                 <td style="width:10%" align="left">
                                                     <asp:Label ID="lblInitials" runat="server" SkinID="HeaderText"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="width:10%" align="left">
                                                     <asp:Label ID="lblSubjectIDVal" runat="server"></asp:Label>
                                                </td>
                                                 <td style="width:10%" align="left">
                                                     <asp:Label ID="lblSiteIDVal" runat="server"></asp:Label>
                                                </td>
                                                 <td style="width:10%" align="left">
                                                     <asp:Label ID="lblInitialsVal" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            </table>
                                            </asp:Panel>
                                        </td>
                                </tr>

                                <tr>
                                    <td colspan="3">
                                        <asp:Panel ID="pnlSections" runat="server" Visible="false">
                                          <table cellpadding="1" width="100%" cellspacing="1" border="0">
                                            <tr>
                                                <td style="width:10%" align="left">
                                                    <asp:Label ID="lblSections" runat="server" SkinID="HeaderText"></asp:Label>
                                                </td>
                                            </tr>
                                              <tr>
                                                  <td align="left">
                                                      <asp:GridView ID="dbgSections" runat="server" AutoGenerateColumns="False" 
                                                          SkinID="RegularGridView" onrowdatabound="dbgSections_RowDataBound" 
                                                          Width="75%">
                                                          <Columns>
                                                              <asp:BoundField DataField="PAGENO" />
                                                              <asp:BoundField DataField="VISITNAME" />
                                                              <asp:TemplateField>
                                                                  <ItemTemplate>
                                                                      <asp:LinkButton ID="lnkSectionLabel" runat="server"></asp:LinkButton>
                                                                  </ItemTemplate>
                                                              </asp:TemplateField>
                                                          </Columns>
                                                      </asp:GridView>
                                                     </td>
                                              </tr>
                                            </table>
                                        </asp:Panel>
                                    </td>
                                </tr>
                            </table>
                               </asp:Panel>
                        </td>
                    </tr>
                </table>
                </ContentTemplate>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>

</asp:Content>
