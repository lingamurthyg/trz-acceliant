<%@ Page Title="" Language="C#" MasterPageFile="TeamSite.master" AutoEventWireup="true" CodeBehind="Folderdetails.aspx.cs" Inherits="Acceliant.Mail.Folderdetails" %>
<%@ Register TagPrefix="ctlPaging" TagName="CustomPaging" Src="~/UserControls/WUCCustomPaging.ascx" %>
<asp:Content ID="FolderdetailsContent" ContentPlaceHolderID="cphAdmin" runat="server">
      <script type="text/javascript">
          function ValidateSearch(txtMsgFrom, txtSubject, strMsgFilterNoSpecialChars) {
              var ctlMailSearch;
              if (document.getElementById(txtMsgFrom).value != "")
                  ctlMailSearch = document.getElementById(txtMsgFrom);
              else if (document.getElementById(txtSubject).value != "")
                  ctlMailSearch = document.getElementById(txtSubject);
              return IsValidWildCardSearch(ctlMailSearch, strMsgFilterNoSpecialChars);
          }
    </script>
    <script language="javascript" type="text/javascript">
        var TotalChkBx = 0;
        var Counter = 0;

        function ShowSiteExportedFile(strFileName) {
            var strUrl;
            var strFileNamewithPath;
            var strPath = document.getElementById('<%=hinhBasePath.ClientID%>').value;
            strFileNamewithPath = strPath + "\\AdminExport\\" + strFileName;
            strUrl = "../DownloadFile.aspx?FileAction=Save&FilePath=" + strFileNamewithPath;
            popnew(strUrl);
        }
        function ShowExportedFile(strFileName) {
            var strUrl;
            var strFileNamewithPath;
            var strPath = document.getElementById('<%=hinhBasePath.ClientID%>').value;
            strFileNamewithPath = strPath + "\\DataManager\\" + strFileName;
            strUrl = "../DownloadFile.aspx?FileAction=Save&FilePath=" + strFileNamewithPath;
            popnew(strUrl);
        }
        function popnew(strUrl) {
            var obtemp = open(strUrl, '', 'width=400,height=400,screenX=50,screenY=150,left=50,top=150,toolbar=1,resizable=1,scrollbars=1');
            return false;
        }
        function ValidateFolderMove(objMailFolderId, strMsgSelectFolderToMove, strMsgSelectAtleastOne) {
            var objMailFolder = document.getElementById(objMailFolderId);
            var objlblMessage = document.getElementById('<%=lblErrorMessage.ClientID%>');
            if (objMailFolder.value == '0') {
                objlblMessage.style.visibility = 'visible';
                objlblMessage.innerHTML = strMsgSelectFolderToMove;
                return false;
            }
            else if (Counter == 0) {
                objlblMessage.style.visibility = 'visible';
                objlblMessage.innerHTML = strMsgSelectAtleastOne;
                return false;
            }
            else {
                objlblMessage.value = '';
                objlblMessage.style.visibility = 'hidden';
                return true;
            }
        }
        function ValidateDelete(strMsgSelectAtleastOne, strDeleteConfirmation) {
            var objlblMessage = document.getElementById('<%=lblErrorMessage.ClientID%>');
            if (Counter == 0) {
                objlblMessage.style.visibility = 'visible';
                objlblMessage.innerHTML = strMsgSelectAtleastOne;
                return false;
            }
            else {
                objlblMessage.style.visibility = 'hidden';
                objlblMessage.innerHTML = '';
                var t = confirm(strDeleteConfirmation);
                return t;
            }
            return true;
        }
        function HeaderClick(chkHeader, dbgList) {
            //Get target base & child control.
            var grid = document.getElementById(dbgList);
            TotalChkBx = parseInt(grid.rows.length) - 1;
            var CheckBox = document.getElementById(chkHeader);
            var TargetChildControl = "chkSelect";
            var cell;
            var cell1;
            var UserId;
            var UserName;
            //Get all the control of the type INPUT in the base control.
            if (grid.rows.length > 0) {
                //loop starts from 1. rows[0] points to the header.
                for (i = 1; i < grid.rows.length; i++) {
                    //get the reference of first column
                    cell = grid.rows[i].cells[0];
                    cell1 = grid.rows[i].cells[1];
                    //loop according to the number of childNodes in the cell
                    for (j = 0; j < cell.childNodes.length; j++) {
                        //if childNode type is CheckBox                 
                        if (cell.childNodes[j].type == "checkbox") {
                            //assign the status of the Select All checkbox to the cell checkbox within the grid
                            cell.childNodes[j].checked = CheckBox.checked;
                        }
                        //if (cell.childNodes[j].type == "hidden") {
                        //    UpdateUser(cell.childNodes[j].value, cell1.innerText, CheckBox.checked);
                        //}
                    }
                }
            }
            //Reset Counter
            Counter = CheckBox.checked ? TotalChkBx : 0;
        }

        function ChildClick(chkSelect, HCheckBox, dbgList) {
            var TargetBaseControl = document.getElementById(dbgList);
            TotalChkBx = parseInt(TargetBaseControl.rows.length) - 1;
            //get target control.
            var HeaderCheckBox = document.getElementById(HCheckBox);
            var CheckBox = document.getElementById(chkSelect);
            //Modifiy Counter;
            if (CheckBox.checked && Counter < TotalChkBx)
                Counter++;
            else if (Counter > 0)
                Counter--;

            //Change state of the header CheckBox.
            if (Counter < TotalChkBx)
                HeaderCheckBox.checked = false;
            else if (Counter == TotalChkBx)
                HeaderCheckBox.checked = true;
        }
    </script>
    <table style="width:100%" align="center" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom"><br /></td>
                    </tr>
                    <tr>
                        <td valign="bottom"> 
                            <table style="width: 100%" align="left" cellpadding="0" cellspacing="0" border="0">
                            <tr>
                            <td class="pageImage dyn-color" style="width:1%" nowrap>
                            <img src="../images/ListPageIcon.png" style="width:22px;height:22px;" />
                            </td>
                            <td valign="bottom" align="left" style="width: 27%;">
                                <asp:Label ID="lblMailListHeading" runat="server" CssClass="page-heading dyn-fore-color"></asp:Label>
                            </td>
                            <td valign="bottom" align="right" style="width: 70%;">
                                <ctlPaging:CustomPaging ID="ctlCustomPaging" runat="server"></ctlPaging:CustomPaging>
                            </td>
                            </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
                    <tr style="height:10px;">
                    <td>
                    </td>
                    </tr> 
                    <tr>
                    <td>
                    <table style="width: 97%" align="center" cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td valign="bottom">
                        <asp:Label ID="lblErrorMessage" runat="server" SkinID="MandatoryText"></asp:Label>
                        </td>
                    </tr>
                    </table>  

                    </td>
                    </tr>                           
        <tr>
            <td>
                <table style="width: 97%;" align="center" cellpadding="0" cellspacing="0" class="table_border"
                    border="0">
                    <tr>
                        <td class="subheader dyn-color">
                            <table style="width: 100%;" align="center" cellpadding="0" cellspacing="0">
                            <tr>
                            <td align="left">
                                <table cellpadding="2" cellspacing="0">
                                <tr>
                                    <td>
                                        <asp:DropDownList ID="cboFolders" runat="server" Width="150px" 
                                            AutoPostBack="True" onselectedindexchanged="cboFolders_SelectedIndexChanged"></asp:DropDownList>
                                    </td>
                                </tr>
                                </table>
                            </td>
                            <td align="right">
                                <table cellpadding="2" cellspacing="0">
                                <tr>
                                    <td>
                                        <asp:Button ID="cmdDeleteList" runat="server" onclick="cmdDeleteList_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdFilter" runat="server" onclick="cmdFilter_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdReset" runat="server" onclick="cmdReset_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdCompose" runat="server" onclick="cmdCompose_Click" />
                                        <asp:HiddenField ID="hinhBasePath" runat="server" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdCheckMessages" runat="server" 
                                            onclick="cmdCheckMessages_Click" CausesValidation="False" 
                                            UseSubmitBehavior="False" />
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="cboMailFolder" runat="server" Width="150px"></asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdMoveTo" runat="server" onclick="cmdMoveTo_Click" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdGroupList" runat="server" PostBackUrl="~/Mail/Addressbookfolder.aspx?PageSelected=Mail" />
                                    </td>
                                    <td>
                                        <asp:Button ID="cmdManageFolder" runat="server" PostBackUrl="~/Mail/Folder.aspx?PageSelected=Mail" />
                                    </td>
                                </tr>
                            </table>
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
                        <td valign="top" align="center">
                            <div style="overflow: auto; height: 300px;">
                            <asp:GridView ID="dbgMailList" runat="server" SkinID="RegularGridView" Width="100%"
                                OnRowDataBound="dbgMailList_RowDataBound" AllowSorting="True" OnSorting="SortGrid" ShowHeaderWhenEmpty="True">
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkHeader" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="4%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hinhReadReceiptRequired" runat="server" />
                                            <asp:HiddenField ID="hinhIsRead" runat="server" />
                                            <asp:HiddenField ID="hinhFolderId" runat="server" />
                                            <asp:HiddenField ID="hinhMessageId" runat="server" />
                                            <asp:HiddenField ID="hinhFromFolderId" runat="server" />
                                            <asp:HiddenField ID="hinhIsNewMessage" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="5%" />
                                    </asp:TemplateField>

                                    <asp:TemplateField SortExpression="FROMLOGINID">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtMsgFrom" runat="server" Width="180px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbMsgFrom" runat="server" CommandName="Sort" CommandArgument="FROMLOGINID"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblFromLoginID" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle Width="22%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="MESSAGESUBJECT">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtSubject" runat="server" Width="180px"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbSubject" runat="server" CommandName="Sort" CommandArgument="MESSAGESUBJECT"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:HyperLink ID="lnkMessageSubject" runat="server"></asp:HyperLink>
                                        </ItemTemplate>
                                        <HeaderStyle Width="38%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField SortExpression="DATERECEIVED">
                                        <HeaderTemplate>
                                            <table cellspacing="4" border="0">
                                                <tr>
                                                    <td>
                                                        &#160;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="baseline">
                                                        <asp:LinkButton ID="lkbDateReceived" runat="server" CommandName="Sort" CommandArgument="DATERECEIVED"
                                                            SkinID="GridHeaderLink"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblMsgReceivedDateTime" runat="server" SkinID="GridRowLabel"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            </div>
                        </td>
                    </tr>
                    <tr>
                    <td>
                        <div class="table_footer"></div>
                    </td>
                    </tr>
                    <tr style="height:5px;">
                        <td>
                        </td>
                    </tr>
                    <tr>
                    <td>
                        <asp:Panel ID="pnlMessageDetail" runat="server">
                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                            <tr>
                            <td>
                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                    <tr style="height:28px; valign="middle">
                                        <td  valign="middle" class="box_header">
                                            <asp:Label ID="lblMessageDetailsTitle" runat="server" SkinID="DashboardText"></asp:Label>
                                            <asp:HiddenField ID="hinhSelectedMessageId" runat="server" />
                                            <asp:HiddenField ID="hinhFromFolderIdToPass" runat="server" />
                                        </td>
                                    </tr>                            
                            </table>
                            </td>
                            </tr>
                            <tr>
                            <td>
                                <div style="overflow: auto; height: 180px;">
                                <table border="0" cellspacing="0" cellpadding="2" width="100%">
                                    <tr valign="top">
                                        <td valign="middle">
                                            <asp:Panel ID="pnlMessage" runat="server">
                                                <table border="0" cellspacing="0" cellpadding="2" width="20%">
                                                    <tr>
                                                        <td>
                                                            <asp:Button ID="cmdReply" runat="server" onclick="cmdReply_Click"></asp:Button>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="cmdReplyAll" runat="server" onclick="cmdReplyAll_Click"></asp:Button>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="cmdForward" runat="server" onclick="cmdForward_Click"></asp:Button>
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="cmdDelete" runat="server" onclick="cmdDelete_Click"></asp:Button>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                         </td>
                                    </tr>
                                    <tr>
                                        <td valign="top">
                                            <table border="0" cellspacing="1" cellpadding="5" width="100%">
                                                <tr valign="top">
                                                    <td width="10%" align="left">
                                                        <asp:Label ID="lblFromLabel" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                    </td>
                                                    <td width="2%" align="left">
                                                        <b>:</b>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblFrom" runat="server" SkinID="FieldText"></asp:Label>
                                                    </td>
                                                    <td width="10%" align="left">
                                                        <asp:Label ID="lblDateLabel" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                    </td>
                                                    <td width="2%" align="left">
                                                        <b>:</b>
                                                    </td>
                                                    <td width="35%">
                                                        <asp:Label ID="lblDate" runat="server" SkinID="FieldText"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr valign="top">
                                                    <td width="10%" align="left">
                                                        <asp:Label ID="lblToLabel" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                    </td>
                                                    <td width="2%" align="left">
                                                        <b>:</b>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblTo" runat="server" SkinID="FieldText"></asp:Label>
                                                    </td>
                                                    <td rowspan="2" align="left">
                                                        <b>
                                                            <asp:Label ID="lblAttach" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                        </b>
                                                    </td>
                                                    <td width="2%" align="left">
                                                        <asp:Label ID="lblColon" runat="server" Text=":"></asp:Label>
                                                    </td>
                                                    <td rowspan="2" valign="top">
                                                        <asp:LinkButton ID="lkbAttachtext1" runat="server"></asp:LinkButton>
                                                        <br />
                                                        <asp:LinkButton ID="lkbAttachtext2" runat="server"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                                <tr valign="top">
                                                    <td align="left" width="10%">
                                                        <asp:Label ID="lblCcLabel" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                    </td>
                                                    <td align="left" width="2%">
                                                        <b>:</b>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblCc" runat="server" SkinID="FieldText"></asp:Label>
                                                        <a href="#"></a>
                                                    </td>
                                                </tr>
                                                <tr valign="top">
                                                    <td align="left" width="10%">
                                                        <asp:Label ID="lblSubjectLabel" runat="server" SkinID="FieldBoldText"></asp:Label>
                                                    </td>
                                                    <td align="left" width="2%">
                                                        <b>:</b>
                                                    </td>
                                                    <td colspan="3">
                                                        <asp:Label ID="lblSubject" runat="server" SkinID="FieldText"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr valign="top">
                                                    <td colspan="6" height="5">
                                                        <asp:Label ID="lblmsgbody" runat="server" SkinID="FieldText"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr valign="top">
                                                    <td colspan="6">
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>  
                                </div>                          
                            </td>
                            </tr>
                            </table>
                            </asp:Panel>
                    </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="height:10px;">
        <td>
        </td>
        </tr> 
    </table>
</asp:Content>
