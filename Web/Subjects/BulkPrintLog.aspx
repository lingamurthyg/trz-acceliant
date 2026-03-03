<%@ Page Title="" Language="C#" MasterPageFile="Subjects.Master" AutoEventWireup="true" CodeBehind="BulkPrintLog.aspx.cs" Inherits="Acceliant.Subjects.BulkPrintLog" %>
<asp:Content ID="BulkPrintLogContent" ContentPlaceHolderID="cphSubjects" runat="server">
<table style="width: 100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr style="height:10px">
            <td>
                &nbsp;
            </td>
        </tr>       
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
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
                <table style="width: 97%; " align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td class="subheader dyn-color" align="right">
                            <table border="0" cellpadding="0" cellspacing="3" style="width: 20%">
                                <tr valign="middle">
                                    <td align="right">
                                        <asp:Button ID="cmdCancel" runat="server" OnClick="cmdCancel_Click" />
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
                        <td valign="top" align="center" >
                            <asp:GridView ID="dbgPrintLog" runat="server" Width="100%" OnRowDataBound="dbgPrintLog_RowDataBound"
                                            ShowHeaderWhenEmpty="True" SkinID="RegularGridView"   >
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblLoginID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="15%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRequestTime" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="30%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblEndTime" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="30%" />
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStatus" runat="server" SkinID="GridRowLabel"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle Width="15%" />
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
                     <tr style="height: 80px;">
            <td></td>
        </tr>
                </table>
            </td>
        </tr>
</table>
</asp:Content>
