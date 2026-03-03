<%@ Page Title="" Language="C#" MasterPageFile="HelpPage.master" AutoEventWireup="true" Inherits="Acceliant.EPRO.Mobile.Mobile_Help" Codebehind="Help.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">

 <asp:Panel ID="pnlHome" runat="server" ClientIDMode="Static" Visible="false">          
            <h2>Help</h2>     
        </asp:Panel>

         <asp:Panel ID="pnlPatientHome" runat="server" ClientIDMode="Static" Visible="false">          
            <p>Epro Mobile Home Page</p>      
        </asp:Panel>

         <asp:Panel ID="pnlDataForm" runat="server" ClientIDMode="Static" Visible="false">          
            <p>Epro Mobile Data Form Page</p>      
        </asp:Panel>

        <asp:Panel ID="pnlContactUs" runat="server" ClientIDMode="Static" Visible="false">          
            <p>Epro Mobile ContactUs Page</p>      
        </asp:Panel>

          <asp:Panel ID="pnlChangePwd" runat="server" ClientIDMode="Static" Visible="false">          
            <p>Epro Mobile ChangePassword Page</p>      
        </asp:Panel>

         <asp:Panel ID="pnlDataFormEditor" runat="server" ClientIDMode="Static" Visible="false">          
            <p>Epro Mobile Data Form Editor Page</p>      
        </asp:Panel>

         <asp:Panel ID="pnlRegConfirmation" runat="server" ClientIDMode="Static" Visible="false">          
            <p>Epro Mobile RegistrationConfirmation Page</p>      
        </asp:Panel>
           

        <asp:Button ID="btnBack" runat="server" Height="23px" Text="Back" 
        Width="66px" onclick="btnBack_Click" />
</asp:Content>

