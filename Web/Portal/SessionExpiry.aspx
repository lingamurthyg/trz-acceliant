<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SessionExpiry.aspx.cs" Inherits="Acceliant.Portal.SessionExpiry" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
   
    <title></title>

</head>
<body style="margin-left: 0px; margin-top: -7px; margin-right: 0px; margin-bottom: 0px; background-image: url('../Images/loginbackground.png')">
    <form id="hfrmSession" runat="server">
        <table style="width: 100%" cellspacing="0" cellpadding="0" border="0" align="center">

            <tr>
                <td width="232" height="130" valign="baseline" align="left">
                    <asp:Image ID="imgLoginpg" ImageUrl="../Images/triallogo.png" runat="server" Width="232" Height="130" /></td>
                <td width="88">&nbsp;</td>
                <td align="right" class="tdnowrap">
                    <asp:Label ID="lblAcceliant" SkinID="ClinicalTrialSol" runat="server" Text="Acceliant"></asp:Label><font size="+2" color="#3A7EBF"><sup>TM</sup></font>&nbsp;<asp:Label
                        ID="lblAcceliantClinicalTrial" SkinID="ClinicalTrialSol" runat="server"></asp:Label><br />
                    <br />
                </td>
                <td width="17" align="right">&nbsp;</td>
            </tr>
            <tr>
                <td colspan="4">
                    <table width="100%" cellspacing="0" cellpadding="0" border="0">
                        <tr>
                            <td height="45" colspan="2">&nbsp;
                            </td>
                            <td height="45" colspan="2">
                                <asp:Label ID="lblSessionInfo" SkinID="MandatoryText" runat="server" Visible="False"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                    <tr align="center">
                                        <td>
                                            <table style="width: 25%" cellpadding="0" cellspacing="0" border="0" class="loginwindow">
                                                <tr style="height: 50px">
                                                    <td align="center">
                                                        <asp:Label ID="lblLoginHeader" runat="server" SkinID="LoginHeader"></asp:Label>
                                                    </td>
                                                </tr>
                                                <asp:Panel ID="pnlMessage" runat="server">
                                                    <tr class="color2">
                                                        <td>
                                                            <table style="width: 80%" cellpadding="0" cellspacing="0" border="0" align="center">
                                                                <tr>
                                                                    <td>&#160;</td>
                                                                </tr>
                                                                <tr align="center">
                                                                    <td width="255" height="33" colspan="2">
                                                                        <font size="+1">  <asp:Label ID="lblMessage" runat="server"></asp:Label></font>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td></td>
                                                                </tr>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </asp:Panel>
                                                <asp:Panel ID="pnlUserID" runat="server">
                                                    <tr class="color2" style="height: 60px">
                                                        <td align="center">
                                                            <asp:Button ID="cmdClose" runat="server" OnClick="cmdClose_Click"/>                                                           
                                                  
                                                        </td>
                                                    </tr>
                                                </asp:Panel>
                                                <tr class="color2" style="height: 60px">
                                                    <td align="center"></td>
                                                </tr>
                                                <tr class="color2">
                                                    <td align="center" class="labelfont"></td>
                                                </tr>
                                                <tr class="color2" style="height: 50px">
                                                    <td>&#160;
                                                    </td>
                                                </tr>
                                                <tr style="height: 30px">
                                                    <td>
                                                        <div align="center">
                                                        </div>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr style="height: 40px">
                            <td>&#160;
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>


        </table>
    </form>
</body>
</html>
