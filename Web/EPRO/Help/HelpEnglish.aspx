<%@ Page Title="Help English" Language="C#" MasterPageFile="Help.master" AutoEventWireup="true" Inherits="Acceliant.EPRO.Help.HelpEnglish" Codebehind="HelpEnglish.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">
    <style type="text/css">
        .style1
        {
            width: 293px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <h2>Help</h2>
        <br />
    <!-- Outer Table -->
 

    <table cellpadding="0" cellspacing="0" style="width: 100%; height: 100%;">
          <tr>
          <td width="25%">       
        <asp:Panel ID="pnlLeft" runat="server" ClientIDMode="Static" 
            BorderWidth="1px" Height="487px">          
            
            <asp:LinkButton ID="lbnHome" runat="server" onclick="lbnHome_Click" >Home Page</asp:LinkButton><br />
            
            <asp:LinkButton ID="lbnPatientHome" runat="server" onclick="lbnPatientHome_Click" >Patient Home</asp:LinkButton><br />

             <asp:LinkButton ID="lbnPatientReg" runat="server" onclick="lbnPatientReg_Click" >PatientRegistration</asp:LinkButton><br />

            <asp:LinkButton ID="lbnPatientRegView" runat="server" onclick="lbnPatientRegView_Click" >Patient Registration View</asp:LinkButton><br />

             <asp:LinkButton ID="lbnReports" runat="server" onclick="lbnReports_Click" >Reports</asp:LinkButton><br />

            <asp:LinkButton ID="lbnVisits" runat="server" onclick="lbnVisits_Click" >Visits</asp:LinkButton><br />

             <asp:LinkButton ID="lbnDataForm" runat="server" onclick="lbnDataForm_Click" >Data Form Editor</asp:LinkButton><br />

            <asp:LinkButton ID="lbnMessages" runat="server" onclick="lbnMessages_Click" >Messages</asp:LinkButton><br />

            <asp:LinkButton ID="lbnContactUs" runat="server" onclick="lbnContactUs_Click" >ContactUs</asp:LinkButton><br />

                      
        </asp:Panel>
       
        </td>

        <td width="75%">
       
         <asp:Panel ID="pnlRight" runat="server" ClientIDMode="Static" 
                Height="487px" BorderWidth="1px">          
                  
        </asp:Panel>
        </td></tr>

    </table>

    <asp:Panel ID="pnlHome" runat="server" ClientIDMode="Static" Visible="false">          
            <p>Epro Home Page</p>      
        </asp:Panel>

         <asp:Panel ID="pnlPatientHome" runat="server" ClientIDMode="Static" Visible="false">          
            <p>Epro Patient Home Page</p>      
        </asp:Panel>

        <asp:Panel ID="pnlDataForm" runat="server" ClientIDMode="Static" Visible="false">          
            <p>Epro Data Form Editor Page</p>      
        </asp:Panel>

        <asp:Panel ID="pnlReports" runat="server" ClientIDMode="Static" Visible="false">          
            <p>Epro Patient Reports Page</p>      
        </asp:Panel>

          <asp:Panel ID="pnlVisits" runat="server" ClientIDMode="Static" Visible="false">          
            <p>Epro Patient Visits Page</p>      
        </asp:Panel>

        <asp:Panel ID="pnlMessages" runat="server" ClientIDMode="Static" Visible="false">          
            <p>Epro Patient Messages Page</p>      
        </asp:Panel>

          <asp:Panel ID="pnlPatientReg" runat="server" ClientIDMode="Static" Visible="false">          
            <p>Epro Patient Registration Page</p>      
        </asp:Panel>

         <asp:Panel ID="pnlPatientRegView" runat="server" ClientIDMode="Static" Visible="false">          
            <p>Epro Patient Registration View Page</p>      
        </asp:Panel>

         <asp:Panel ID="pnlContactUs" runat="server" ClientIDMode="Static" Visible="false">          
            <p>Epro Contact Us Page</p>      
        </asp:Panel>
  
</asp:Content>

