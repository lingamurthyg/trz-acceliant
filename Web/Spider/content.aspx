<%@ Page Title="" Language="C#" MasterPageFile="Spider.master" AutoEventWireup="true" CodeBehind="content.aspx.cs" Inherits="Acceliant.Spider.content" EnableSessionState="true" smartNavigation="True"  ValidateRequest="false"%>
<asp:Content ID="UserListContent" ContentPlaceHolderID="cphSpider" runat="server">
    <script language="javascript" type="text/javascript">
        function popnew(strUrl) {
            var strUrl;
            strUrl = '../ViewFile.aspx?FilePath='
            var obtemp = open(strUrl, '', 'width=400,height=400,screenX=50,screenY=150,left=50,top=150,toolbar=1,resizable=1,scrollbars=1');
            return false;
        }
        function loadQuery(sqlid) {
            alert(sqlid);
        }

        re = new RegExp('Checkbox1');

        function SelectAll() {
            var i;
            for (i = 0; i < document.forms[0].elements.length; i++) {
                elm = document.forms[0].elements[i]
                if (elm.type == 'checkbox') {
                    if (re.test(elm.id)) {
                        elm.checked = true;
                    }
                }
            }
            return;

        }

        function ClearAll() {
            var i;
            for (i = 0; i < document.forms[0].elements.length; i++) {
                elm = document.forms[0].elements[i]
                if (elm.type == 'checkbox') {
                    if (re.test(elm.id)) {
                        elm.checked = false;
                    }
                }
            }
            return;
        }
		</script>
    <table width="100%" cellpadding="0" cellspacing="0" class="TableBorder" style="height: 620px;" border="0">
        <tr>
            <td valign="top">
                <table width="100%" cellpadding="0" cellspacing="0" border="0">
                    <tr style="height: 28px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);" valign="middle">
                        <td valign="middle" align="left" style="width:100%">
                            <table style="width: 99%;" align="center" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td valign="bottom"><br /></td>
                                </tr>
                                <tr>
                                    <td valign="bottom">
                                        <table cellpadding="0" cellspacing="0" border="0">
                                            <tr>
                                                <td class="pageImage dyn-color" style="width:1%" nowrap>
                                                <img src="../images/AddPageIcon.png" style="width:20px;height:20px;" />
                                                </td>
                                                <td style="width: 80%" valign="bottom">
                                                    &nbsp;&nbsp;<asp:label id="lblHeading" runat="server" cssclass="page-heading dyn-fore-color"></asp:label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td align="left" style="width: 19%">
                                        <asp:label id="lblMsgMandatory" runat="server" skinid="MandatoryText"></asp:label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="15">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table cellspacing="2" cellpadding="3">
                                <tr>
                                    <td>
                                        <asp:Label ID="lblTypeSql" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">
                                        <asp:TextBox ID="txtEditor" runat="server" Rows="6" Wrap="true" TextMode="MultiLine"
                                            Width="555px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" height="50">
                                        <asp:Button ID="cmdRun" runat="server" OnClick="cmdRun_Click"></asp:Button>&nbsp;
                                        <asp:Button ID="cmdLoad" runat="server" OnClick="cmdLoad_Click"></asp:Button>&nbsp;
                                        <asp:Button ID="cmdSave" runat="server" OnClick="cmdSave_Click"></asp:Button>&nbsp;
                                        <span id="testedQueriesArea" runat="server">
                                            <asp:Button ID="testedQueries" runat="server" OnClick="testedQueries_Click"></asp:Button>
                                        </span>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <!-- Added by Audlin for Save and Load SQL in Acceliant -->
                    <tr id="trLoadSQL" runat="server" visible="false">
                        <td align="left">
                            <table cellspacing="2" cellpadding="3" width="50%">
                                <tr>
                                    <td style="height: 13px">
                                        <asp:Label ID="lblSavedSql" runat="server"></asp:Label>
                                        &nbsp;
                                    </td>
                                    <td align="right">
                                        <span id="spanLinks" runat="server"><a href="javascript:SelectAll();" class="hyperlink">
                                            <%=strSelectAll%></a> | <a href="javascript:ClearAll();" class="hyperlink">
                                                <%=strClearAll%></a></span>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" colspan="2">
                                        <!--<asp:ListBox id="lstSQLs" DataTextField="SQLNAME" DataValueField="SQLID" runat="server" AutoPostBack="true"
										Height="159px" Width="124px"></asp:ListBox>-->
                                        <asp:DataGrid ID="dgListSQL" runat="server" Width="100%" BorderStyle="Solid" BorderWidth="1px"
                                            CellPadding="3" AutoGenerateColumns="False" Visible="true"
                                            HeaderStyle-CssClass="" CellSpacing="1" GridLines="None">
                                            <AlternatingItemStyle CssClass="GridViewAlternatingRowStyle"></AlternatingItemStyle>
                                            <ItemStyle CssClass="GridViewRowStyle"></ItemStyle>
                                            <HeaderStyle CssClass="GridViewHeaderStyle"></HeaderStyle>
                                            <Columns>
                                                <asp:TemplateColumn>
                                                    <HeaderStyle Width="5%"></HeaderStyle>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="Checkbox1" runat="server"></asp:CheckBox>
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                                <asp:TemplateColumn>
                                                    <ItemTemplate>
                                                        <asp:LinkButton SkinID="LinkButton" ID="lnk" OnCommand="LoadQuery" CommandName=''
                                                            CommandArgument='<%# DataBinder.Eval(Container.DataItem,"SQLID")%>' runat="server"
                                                            Text='<%#DataBinder.Eval(Container.DataItem,"SQLNAME")%>'>
                                                        </asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                                <asp:BoundColumn DataField="Timestamp"></asp:BoundColumn>
                                                <asp:BoundColumn DataField="LOGINID"></asp:BoundColumn>
                                            </Columns>
                                        </asp:DataGrid>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Button ID="cmdCancelLoad" runat="server" OnClick="cmdCancelLoad_Click"></asp:Button>
                                        <span id="spanSaveTested" runat="server">
                                            <asp:Button ID="saveTestedBtn" runat="server" OnClick="saveTestedBtn_Click"></asp:Button>
                                        </span>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td align="left">
                            <span id="SaveDet" runat="server" visible="false">
                                <table id="Table1" cellspacing="3" cellpadding="2" border="0">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblEnterSQlName" runat="server"></asp:Label>:
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtSQLName" runat="server" MaxLength="50"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td align="left">
                            <span id="SaveBut" runat="server" visible="false">&nbsp;
                                <table id="Table2" cellspacing="3" cellpadding="2">
                                    <tr>
                                        <td>
                                            <asp:Button ID="cmdSaveSQL" runat="server" OnClick="cmdSaveSQL_Click"></asp:Button>
                                        </td>
                                        <td>
                                            <asp:Button ID="cmdCancelSave" runat="server" OnClick="cmdCancelSave_Click"></asp:Button>
                                        </td>
                                    </tr>
                                </table>
                            </span>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" height="30">
                            <table id="Table3" cellspacing="2" cellpadding="3" width="100%" border="0">
                                <tr>
                                    <td>
                                        <asp:Label ID="txtResult" runat="server" SkinId="MandatoryText" EnableViewState="False"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td height="15">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td align="left" colspan="4">
                        <span id="Exportbtn" runat="server" visible="false">
                        <table cellspacing="3" cellpadding="2">
                        <tr>
                        <td>
                            
                                <asp:Button ID="btnExport" Text="Export" runat="server" name="btnExport" OnClick="btnExport_Click">
                                </asp:Button>
                                </td>
                                <td>
                                <asp:DropDownList ID="SelExportType" runat="server" AutoPostBack="False">
                                    <asp:ListItem Value="Excel"></asp:ListItem>
                                    <asp:ListItem Value="PDF"></asp:ListItem>
                                </asp:DropDownList>
                        </td>
                        </tr>
                        </table>
                        </span>
                        </td>
                    </tr>
                    <tr>
                        <td align="left">
                            <div style="overflow: auto; height: 200px; width: 99%;">
                                <span id="ExportList" runat="server" visible="false">
                                <asp:DataGrid ID="dgResult" runat="server" Width="98%" AutoGenerateColumns="True"
                                    BorderColor="Lavender" CellPadding="2" PagerStyle-Visible="False" AllowPaging="True"
                                    BorderWidth="1px" PageSize="25" CellSpacing="1" GridLines="None">
                                    <AlternatingItemStyle Font-Size="10px" HorizontalAlign="Center" CssClass="GridViewAlternatingRowStyle">
                                    </AlternatingItemStyle>
                                    <ItemStyle Font-Size="10px" HorizontalAlign="Center" CssClass="GridViewRowStyle">
                                    </ItemStyle>
                                    <HeaderStyle Font-Bold="True" HorizontalAlign="Center" Height="25px" CssClass="GridViewHeaderStyle">
                                    </HeaderStyle>
                                    <Columns>
                                        <asp:EditCommandColumn ButtonType="LinkButton" UpdateText="Update" CancelText="Cancel"
                                            EditText="Edit">
                                            <ItemStyle Width="40px"></ItemStyle>
                                        </asp:EditCommandColumn>
                                        <asp:ButtonColumn Text="Delete" CommandName="Delete">
                                            <ItemStyle Width="40px"></ItemStyle>
                                        </asp:ButtonColumn>
                                    </Columns>
                                    <PagerStyle Visible="False"></PagerStyle>
                                </asp:DataGrid>
                                </span>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <table style="width: 99%" align="center" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                    <td>
                                        <span id="ExportLink" runat="server" visible="false">
                                            <table style="width: 10%" align="left" cellpadding="2" cellspacing="0" border="0">
                                                <tr>
                                                    <td style="width: 25%">
                                                        <asp:LinkButton ID="lnkFirst" runat="server" Visible="False" OnCommand="Navigate"
                                                            CommandName="First" Text="<<" SkinID="LinkButton"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 25%">
                                                        <asp:LinkButton ID="lnkPrevious" runat="server" Visible="False" OnCommand="Navigate"
                                                            CommandName="Previous" Text="<" SkinID="LinkButton"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 25%">
                                                        <asp:LinkButton ID="lnkNext" runat="server" Visible="False" OnCommand="Navigate"
                                                            CommandName="Next" Text=">" SkinID="LinkButton"></asp:LinkButton>
                                                    </td>
                                                    <td style="width: 25%">
                                                        <asp:LinkButton ID="lnkLast" runat="server" Visible="False" OnCommand="Navigate"
                                                            CommandName="Last" Text=">>" SkinID="LinkButton"></asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </span>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
