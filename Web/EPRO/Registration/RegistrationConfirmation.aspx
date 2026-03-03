<%@ Page Language="C#" AutoEventWireup="true" Title="Registration Confirmation Page"
    MasterPageFile="../EproSite.master" Inherits="Acceliant.EPRO.Registration.RegistrationConfirmation" Codebehind="RegistrationConfirmation.aspx.cs" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
    <title>Trianz Acceliant(TM):: create site</title>
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <table>
       <%-- <tr>
            <td style="height: 268px">
                <!-- SWF in ASP.NET -->
                <object classid="clsid:D27CDB6E-AE6D-11cf-96B8-444553540000" codebase="http://download.macromedia.com/pub/shockwave/cabs/flash/swflash.cab#version=9,0,28,0"
                    width="900" height="268" id="myMovieName" viewastext>
                    <param name="movie" value="http://acceliant.com/images/acceliant-banner.swf">
                    <param name="quality" value="autohigh">
                    <param name="bgcolor" value="black">
                    <param name="”menu”" value="”false”" />
                    <param name="FlashVars" value="init=yes&check=true">
                    <embed src="http://acceliant.com/images/acceliant-banner.swf" flashvars="init=yes&check=true"
                        quality="high" bgcolor="#FFFFFF" width="900" height="268" name="myMovieName"
                        type="application/x-shockwave-flash" pluginspage="http://www.macromedia.com/go/getflashplayer">
                    </embed>
                </object>
            </td>
        </tr>--%>
        <tr>
            <td style="color: blue;"><br /><br />
              <b>  
                <asp:Label ID="lblConfirmMessage" runat="server"></asp:Label>
              
                </b>
            </td>
        </tr>
    </table>
</asp:Content>
