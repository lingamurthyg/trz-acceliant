
<%@ Page Language="C#" AutoEventWireup="true"
    MasterPageFile="../EproSite.master" Inherits="Acceliant.EPRO.DataForm.DataFormManager" Codebehind="DataFormManager.aspx.cs" %>



<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <h2>
        <asp:Label ID="lblVisits" runat="server"></asp:Label>
    </h2>

    <table width="80%">
    <tr>
    <td colspan=3>
    <asp:Label ID="lblerrormsg" runat="server" Visible="false"></asp:Label>
    </td>
    </tr>
    <tr>
    <td colspan="3">
    <h3><asp:Label ID="lblCurrentAndCompletedVisits" runat="server"></asp:Label></h3></td></tr>
    <tr>

    <td style="vertical-align:text-top">
    <asp:TreeView id="TreeView1" runat="server" SelectedNodeStyle-BackColor="Red">

          
    </asp:TreeView>
    </td>
       <td>
   
   <asp:BulletedList ID="BulletedList2" BulletStyle="Square"
            runat="server" DisplayMode="HyperLink" Visible="false" > 
            <asp:ListItem Enabled="false">Aug 10, Demography</asp:ListItem>
       <asp:ListItem  Enabled="false">Aug 25, Pain Form</asp:ListItem>
       <asp:ListItem  Enabled="false">Sep 05, History</asp:ListItem>
   </asp:BulletedList>
        
    </td>    
    <td>
   
   <asp:BulletedList ID="BulletedList3" BulletStyle="Square"
            runat="server" DisplayMode="HyperLink" Visible="false" >
       <asp:ListItem  Enabled="false">Nov 10, Demography</asp:ListItem>
       <asp:ListItem  Enabled="false">Nov 25, Pain Form</asp:ListItem>
       <asp:ListItem  Enabled="false">Dec 05, History</asp:ListItem>
          
   </asp:BulletedList>
        
    </td>    
    </tr>
    </table>
   
   
</asp:Content>
