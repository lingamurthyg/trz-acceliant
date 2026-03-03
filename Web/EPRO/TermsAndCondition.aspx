<%@ Page Language="C#" AutoEventWireup="true" Title="Terms & Conditions"
    MasterPageFile="EproSite.master" Inherits="Acceliant.EPRO.TermsAndCondition" Codebehind="TermsAndCondition.aspx.cs" %>

<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <script language="javascript" type="text/javascript">
        var AcceptTermsAndConditions = '<%= AcceptTermsAndConditions %>';
        function validate(ctrl) {
           
            var chk = document.getElementById("MainContent_"+ctrl);

            if (chk.checked) {
            
                 return true;
             }
            else {
                alert(AcceptTermsAndConditions);
                return false;
            }
        }

    </script>
    <div>
        <table>
            <tr>
                <td class="EPROSubheader">
                    <asp:label ID="lblMainheadingTandC" runat="server" Text="Terms & Conditions"></asp:label>
                </td>
            </tr>
            <tr>
                <td>
                    <textarea cols="100" rows="20" readonly="readonly" id="txtAreaTermsConditions" runat="server">
                   
<%--1. Condition I
2. Condition II--%>
                </textarea>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:CheckBox ID="chkbxAccept" runat="server" Text=" I agree" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btnNext" runat="server" onclick="btnNext_Click" OnClientClick="return validate('chkbxAccept');"/>&nbsp; &nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnCancel" runat="server" onclick="btnCancel_Click" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
