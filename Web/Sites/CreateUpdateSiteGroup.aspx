<%@ Page Title="" Language="C#" MasterPageFile="Sites.Master" AutoEventWireup="true" CodeBehind="CreateUpdateSiteGroup.aspx.cs" Inherits="Acceliant.Sites.CreateUpdateSiteGroup" %>
<asp:Content ID="CreateSiteGroupContent" ContentPlaceHolderID="cphSite" runat="server">
    <script type="text/javascript" language="javascript">
    function ClientValidationGroupName(val, args) {    
		var errorMessage = document.getElementById('<%=hinhGroupNameErrMsg.ClientID%>').value.split('|');
        var objGroupName = document.getElementById('<%=txtGrpName.ClientID%>');
        var Index = -1;
        var GroupName = args.Value;
        if (GroupName.length == 0)
		{
			Index = 0;
			val.errormessage = errorMessage[0];
			objGroupName.className = 'ValidtionStyle';
            args.IsValid = false;
			return;	
		}                    
        else if (SpecialCharacterValidation(GroupName) == false)
		{
			Index = 1;
			val.errormessage = errorMessage[1];
			objGroupName.className = 'ValidtionStyle';
            args.IsValid = false;
			return;	
		}           
		else if (IsSpaceValidation(GroupName) == false)
		{
			Index = 2;
			val.errormessage = errorMessage[2];
			objGroupName.className = 'ValidtionStyle';
            args.IsValid = false;
			return;	
		}		
		else if (ValidateGroup(GroupName) == false)
		{
			Index = 3;
			val.errormessage = errorMessage[3];
			objGroupName.className = 'ValidtionStyle';
            args.IsValid = false;
			return;	
		}
        if (Index == -1) {
            args.IsValid = true;
            objGroupName.className = 'textBox';
        }
        else {
            val.errormessage = errorMessage[Index];
            objGroupName.className = 'ValidtionStyle';
            args.IsValid = false;
        }        
        return;		
    }
    function ClientValidationSite(val, args) {
        var errorMessage = document.getElementById('<%=hinhSiteIdsErrMsg.ClientID%>').value.split('|');
        var objSite = document.getElementById('<%=txtSiteIDs.ClientID%>');
        var Index = -1;
        var Site = args.Value;
        if (Site.length == 0)
		{
            Index = 0;
			val.errormessage = errorMessage[0];
			objSite.className = 'ValidtionStyle';
            args.IsValid = false;
			return;				
		}
		else if(HasSpecialCharactersWithoutComma(Site) == false)
		{
			Index = 1;
			val.errormessage = errorMessage[1];
			objSite.className = 'ValidtionStyle';
            args.IsValid = false;
			return;	
		}
		else if(ValidateSite(Site) == false)
		{
			Index = 3;
			val.errormessage = errorMessage[3];
			objSite.className = 'ValidtionStyle';
            args.IsValid = false;
			return;
        }

        if (Index == -1) {
            args.IsValid = true;
            objSite.className = 'textBox';
        }

        else {
            val.errormessage = errorMessage[Index];
            objSite.className = 'ValidtionStyle';
            args.IsValid = false;
        }
        return;
    }
    function DeleteGroup(GrpID,GrpMsg) {
        if (confirm(GrpMsg)) {
            return true;
        }
        else {
            return false;
        }
    }
    function SelectSites(txtsites, hinhsites) {    
        var strTxtSites = document.getElementById(txtsites).value;
        var strSiteIDs = document.getElementById(hinhsites).value;
        var fieldtest = '../Sites/SitesPopup.aspx?SelectionMode=M&ctlId=' + hinhsites + '&ctlTxt=' + txtsites + '&SiteIDs=' + strSiteIDs + '&SiteIdentifiers=' + strTxtSites;
        ShowPopup(700, 400, fieldtest)
        return false;
      }    
    
    function ValidateGroup(GrpName) {
        var GroupName = GrpName;       
        if (GroupName != "") {
            var allsites = document.getElementById("<%=hinhAllSites.ClientID%>").value;
            var arrAllSites = allsites.split(",")
            var arrgivenName1 = GroupName.split(",")
            var Chkflag = false;
            for (var nameGvn = 0; nameGvn < arrgivenName1.length; nameGvn++) {
                for (var nameAll = 0; nameAll < arrAllSites.length; nameAll++) {
                    if (arrAllSites[nameAll] == arrgivenName1[nameGvn]) {
                        Chkflag = true;
                        break;
                    }
                    else
                        Chkflag = false;
                }
                if (Chkflag == false)
                    break;
            }

            if (Chkflag == true) {
                return false;
            }
        }
     return true;
    }
    function ValidateSite(AvlSite) {
        var SiteIds = trimAll(AvlSite);
        if (SiteIds != "") {

            var allsites = document.getElementById("<%=hinhAllSites.ClientID%>").value;
            var arrAllSites = allsites.split(",")

            var arrGivenSites = SiteIds.split(",");
            var flag = false;
            for (var siteGvnCnt = 0; siteGvnCnt < arrGivenSites.length; siteGvnCnt++) {
                for (var siteAllCnt = 0; siteAllCnt < arrAllSites.length; siteAllCnt++) {

                    if (arrAllSites[siteAllCnt] == arrGivenSites[siteGvnCnt] && arrGivenSites[siteGvnCnt] != "") {

                        flag = true;
                        break;
                    }
                    else
                        flag = false;
                }
                if (flag == false)
                    break;
            }

            if (flag == false) {
                return false;
            }

            if (SiteIds.length > 0) {

                var arr = SiteIds;
                var arr1 = arr.split(",");
                var unique = arr1.unique();
                document.getElementById('<%=txtSiteIDs.ClientID%>').value = unique;
            }
        }

    }
    function trimAll(sString) {
        while (sString.substring(0, 1) == ' ') {
            sString = sString.substring(1, sString.length);
        }
        while (sString.substring(sString.length - 1, sString.length) == ' ') {
            sString = sString.substring(0, sString.length - 1);
        }
        return sString;
    }

    Array.prototype.unique = function () {
        var r = new Array();
        o: for (var i = 0, n = this.length; i < n; i++) {
            for (var x = 0, y = r.length; x < y; x++) {
                if (r[x] == this[i]) {
                    continue o;
                }
            }
            r[r.length] = this[i];
        }
        return r;
    }

</script>
    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
        <tr style="height: 10px">
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%; height: 30px" align="center" cellpadding="0" cellspacing="0"
                    border="0">
                    <tr>
                        <td valign="middle">
                            <table cellpadding="0" cellspacing="0" border="0" style="width: 100%">
                                <tr>
                                    <td class="pageImage dyn-color" style="width: 1%" nowrap>
                                        <img src="../images/AddPageIcon.png" style="width: 20px; height: 20px;" alt="" />
                                    </td>
                                    <td valign="bottom" align="left" style="width: 27%;">
                                        &nbsp;<asp:Label ID="lblTitle" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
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
        <tr>
            <td style="height: 5px;" valign="top">
                <table width="99%" cellpadding="0" border="0" align="right">
                    <tr>
                        <td style="width: 50%;" valign="top">
                            <table width="60%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td>
                                        <asp:ValidationSummary ID="vsumGroups" runat="server" CssClass="mandatory" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;&nbsp;<asp:Label ID="lblStatusMsg" runat="server" SkinID="MandatoryText"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            <table style="width: 60%" align="left" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td style="width: 25%" align="left">
                                        <!--- Site Status---->
                                        <table style="width: 65%" align="left" cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="box_header">
                                                    <table style="width: 100%" cellpadding="0" cellspacing="0" border="0">
                                                        <tr>
                                                            <td style="width: 85%">
                                                                <asp:Label ID="lbllegend" SkinID="DashboardText" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="height: 3px">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="tdnowrap">
                                                    <table class="userdetails_content" style="width: 100%; height: 150px" cellspacing="0"
                                                        cellpadding="0" border="0">
                                                        <tr class="dashboard_content">
                                                            <td>
                                                                <table style="width: 96%" cellpadding="5" cellspacing="0" border="0">
                                                                    <tr>
                                                                        <td width="1%">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" align="left">
                                                                            <asp:Label ID="lblGrpName" runat="server" SkinID="FieldText"></asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" width="48%" align="left">
                                                                            <asp:TextBox ID="txtGrpName" runat="server" Width="200px" MaxLength="50"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhGroupNameErrMsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstGrpName" runat="server" ClientValidationFunction="ClientValidationGroupName"
                                                                                ControlToValidate="txtGrpName" CssClass="mandatory" ValidateEmptyText="True"
                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px' />"></asp:CustomValidator>
                                                                        </td>
                                                                        <td width="27" align="left">
                                                                        </td>
                                                                    </tr>
                                                                    <tr valign="bottom">
                                                                        <td width="1%" valign="center">
                                                                            <span class="mandatory">*</span>
                                                                        </td>
                                                                        <td class="tdnowrap" valign="center" align="left">
                                                                            <asp:Label ID="lblSiteIDs" SkinID="FieldText" runat="server"></asp:Label>
                                                                        </td>
                                                                        <td class="tdnowrap" width="48%" align="left">
                                                                            <asp:TextBox ID="txtSiteIDs" runat="server" Height="80px" Width="200px" TextMode="MultiLine"
                                                                                Rows="5" ReadOnly="True"></asp:TextBox>
                                                                            <asp:HiddenField ID="hinhSiteIdsErrMsg" runat="server" />
                                                                            <asp:CustomValidator ID="vcstSites" runat="server" ClientValidationFunction="ClientValidationSite"
                                                                                ControlToValidate="txtSiteIDs" CssClass="mandatory" ValidateEmptyText="True"
                                                                                Text="<img src='../Images/Alert.png' style='height:15px;width:15px'/>"></asp:CustomValidator>
                                                                        </td>
                                                                        <td width="27%" align="left">
                                                                            <asp:Button ID="cmdSelectSites" CausesValidation="False" runat="server" />
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td class="box_footer">
                                                </td>
                                            </tr>
                                        </table>
                                        <!--- end of Site Status--->
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%" cellpadding="5" cellspacing="1" border="0">
                    <tr>
                        <td style="width: 1%">
                        </td>
                        <td>
                            <asp:Button ID="cmdAddGrp" runat="server" OnClick="cmdAddGrp_Click" />
                            <asp:Button ID="cmdSave" runat="server" OnClick="cmdSave_Click" />
                            <asp:Button ID="cmdDelete" runat="server" OnClick="cmdDelete_Click" />
                            <asp:Button ID="cmdCancel" runat="server" CausesValidation="False" OnClick="cmdCancel_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
<asp:HiddenField ID="hinhSiteIDs" runat="server"/>
<asp:HiddenField ID="hinhSiteID" runat="server" /> 
<asp:HiddenField ID="hinhMode" runat="server" />
<asp:HiddenField ID="hinhGroupID" runat="server" /> 
<asp:HiddenField ID="hinhAllSites" runat="server" />
</asp:Content>
