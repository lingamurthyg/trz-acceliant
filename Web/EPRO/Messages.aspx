<%@ Page Title="" Language="C#" MasterPageFile="EproSite.master" AutoEventWireup="true" Inherits="Acceliant.EPRO.Messages" Codebehind="Messages.aspx.cs" %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" Runat="Server">

</asp:Content>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" Runat="Server">

<h2>Messages</h2>
<p></p>

    <table style="width: 100%; padding: 0 0 0  0;" cellpadding="0" cellspacing="0">
        <tr>
            <td class="section-head">
                
                <table style="width: 100%; padding: 0 0 0  0;" cellpadding="0" cellspacing="0">
                    <tr>
                        <td style="width:50%;" align="left">
                            <asp:Label ID="lblInbox" runat="server"></asp:Label>
                        </td>
                        <td style="width:50%;" align="right">
                            <asp:LinkButton ID="lbtnCompose" runat="server" OnClick="lbtnCompose_Click"></asp:LinkButton>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="section-content" style="vertical-align: top">
                <asp:Panel ID="Panel1" runat="server" ScrollBars="Auto" Width="100%"
                    runat="server">
                    <%--<div style="overflow: auto; height: 250px; width: 100%">--%>
                    <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" Width="100%"
                        CssClass="GridView" OnRowCommand="GridView1_RowCommand" DataKeyNames="MESSAGEID, MESSAGESUBJECT, MESSAGEBODY, FROMLOGINID, TOLOGINID, CCLOGINID, DATERECEIVED, ISNEWMESSAGE">
                        <AlternatingRowStyle CssClass="AltRowStyle" />
                        <Columns>
                            <asp:ImageField DataImageUrlField="IMAGE">
                                <ItemStyle Width="12px" />
                            </asp:ImageField>
                            <asp:BoundField DataField="FROMLOGINID" HeaderText="From"></asp:BoundField>
                            <asp:ButtonField DataTextField="MESSAGESUBJECT" HeaderText="Subject" Text="Button">
                            </asp:ButtonField>
                            <asp:BoundField DataField="DATERECEIVED" DataFormatString="{0:dd-MMM-yyyy hh:mm:ss tt}"
                                HeaderText="Received On(GMT)"></asp:BoundField>
                        </Columns>
                    </asp:GridView>
                    <%--     </div>  DataFormatString="{0: dd-MMM-yyyy hh:mm:ss tt"} --%>
                </asp:Panel>
            </td>
        </tr>
    </table>


    <div style="height:10px">
              
                </div>

    <asp:Panel ID="pnlMessages" runat="server" Visible="false" ScrollBars="Auto" Width="100%">
        <table cellpadding="0" cellspacing="0" border="0" class="Listview" style="width: 100%">
            <tr>
                <th id="Th1" width="100%" colspan="2" height="20px">
                    <asp:Label ID="lblSub" background-color="#83C7F7" runat="server" Text="" />
                </th>
            </tr>
            <tr valign="top">
                <td width="100%" class="tdborder">
                    <table width="99%" border="0" style="vertical-align: top; padding: 0px;">
                        <tr>
                            <td colspan="2">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td width="60%">
                                <asp:Label ID="lblFrom1" Width="100px" runat="server" Font-Bold="True"
                                    class="label-view" /><strong>:</strong>
                                <asp:Label ID="lblFrom" runat="server" Text="" class="label" />
                            </td>
                            <td width="40%" align="left">
                                <asp:Label ID="lblDate1" Width="120px" runat="server" Font-Bold="True"
                                    class="label-view" /><strong>:</strong>
                                <asp:Label ID="lblDate" runat="server" Text="" class="label" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTo1" Width="100px" runat="server" Text="To" Font-Bold="True" class="label-view" /><strong>:</strong>
                                <asp:Label ID="lblTo" runat="server" Text="" class="label" />
                            </td>
                            <td>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lableCC" Width="100px" runat="server" Font-Bold="True" class="label-view" /><strong>:</strong>
                                <asp:Label ID="lblCC" runat="server" Text="" class="label" />
                            </td>
                            <td>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSubject1" Width="100px" runat="server" Font-Bold="True"
                                    class="label-view" /><strong>:</strong>
                                <asp:Label ID="lblSubject" runat="server" Text="" class="label" />
                            </td>
                            <td>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:TextBox ID="lblBody" runat="server" rows ="5" Wrap="true" ReadOnly="true" 
                                    BorderStyle="None" BorderWidth="0" Width="100%" 
                                    TextMode="MultiLine" ></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>

