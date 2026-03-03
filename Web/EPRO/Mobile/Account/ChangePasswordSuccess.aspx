<%--//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : ChangePasswordSuccess.aspx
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
<%@ Page Title="Change Password" Language="C#" MasterPageFile="../MobilePage.master" AutoEventWireup="true" Inherits="Acceliant.EPRO.Mobile.Account.ChangePasswordSuccess" Codebehind="ChangePasswordSuccess.aspx.cs" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <h2>
        <asp:Label ID="lblChangePassword" runat="server"></asp:Label>
    </h2>
    <p>
         <asp:Label ID="lblSuccessMsg" runat="server"></asp:Label>
    </p>
</asp:Content>
