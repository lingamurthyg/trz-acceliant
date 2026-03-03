<%@ Page Title="" Language="C#" MasterPageFile="Spider.master" AutoEventWireup="true" CodeBehind="QueryBuilder.aspx.cs" Inherits="Acceliant.Spider.QueryBuilder" EnableSessionState="true" smartNavigation="True" %>
<asp:Content ID="UserListContent" ContentPlaceHolderID="cphSpider" runat="server">
		<script language="javascript" type="text/javascript">
		function fOnDragOver()
		{
			event.returnValue = false;
			if (window.event.dataTransfer.getData("Text"))
			window.event.dataTransfer.dropEffect = "copy";
		}

		function fOnDrop()
		{
			text = window.event.dataTransfer.getData("Text")
			spnBuilder.innerText = spnBuilder.innerText + "," + text;
		}

		re = new RegExp('Checkbox1');
		function SelectAll()
		{
			var i;
			for(i = 0; i < document.forms[0].elements.length; i++) 
			{
                elm = document.forms[0].elements[i]
                if (elm.type == 'checkbox') 
                {
                    if (re.test(elm.id)) 
                    {
                        elm.checked = true;
                    }
                }
            }
			return;
		}
		function ClearAll()
		{
			var i;
			for(i = 0; i < document.forms[0].elements.length; i++) 
			{
                elm = document.forms[0].elements[i]
                if (elm.type == 'checkbox') 
                {
                    if (re.test(elm.id)) 
                    {
                        elm.checked = false;
                    }
                }
            }
			return;
		}
	
		</script>
    <table width="100%" cellpadding="0" cellspacing="0" class="TableBorder" style="height: 620px;">
        <tr style="height: 28px; background-image: url(../Images/BackFill_<%=Convert.ToString(Session["Theme"])%>.png);"
            valign="middle">
            <td valign="middle" align="left" style="width: 100%">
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
        <tr style="height: 3px;">
            <td>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <div style="overflow: auto; height: 575px;">
                    <table width="100%" align="left" border="0" class="userdetails_content">
                        <tr>
                            <td>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <!--<asp:TextBox ID="txtQuery" Runat="server" ReadOnly="True" TextMode="MultiLine" height="40px" width="75%" Wrap="true"></asp:TextBox>-->
                                <span id="spnTable" style="overflow: scroll; width: 500px; height: 300px" runat="server">
                                </span>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                        <td>
                        <table width="99%" align="center" cellpadding="0" cellspacing="0" border="0">
                                                <tr>
                            <td height="15">
                                    <asp:Label ID="lblConditions" runat="server" SkinID="FieldBoldText"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td align="left">
                                <asp:TextBox ID="txtEditor" runat="server" Rows="15" Wrap="true" Width="500px" Height="40px"
                                    TextMode="MultiLine"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td height="15">
                               <asp:Label ID="lblSortColumns" runat="server" SkinID="FieldBoldText"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                        </tr>
                        <tr>
                            <td align="left">
                                <asp:TextBox ID="txtOrderBy" runat="server" Rows="15" Wrap="true" Width="500px" Height="40px"
                                    TextMode="MultiLine"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" height="50">
                                <asp:Button ID="cmdRun" runat="server" Text="Execute Query" OnClick="cmdRun_Click">
                                </asp:Button>&nbsp;
                                <asp:Button ID="cmdLoad" runat="server" Text="Load Query" OnClick="cmdLoad_Click">
                                </asp:Button>&nbsp;
                                <asp:Button ID="cmdSave" runat="server" Text="Save Query" OnClick="cmdSave_Click">
                                </asp:Button>&nbsp;
                                <span id="testedQueriesArea" runat="server">
                                    <asp:Button ID="testedQueries" runat="server" Text="Shared Queries" OnClick="testedQueries_Click">
                                    </asp:Button>
                                </span>
                            </td>
                        </tr>
                        <!-- Added by Audlin for Save and Load SQL in Acceliant -->
                        <tr id="trLoadSQL" runat="server" visible="false">
                            <td align="left">
                                <table width="50%">
                                    <tr>
                                        <td class="fonth" style="height: 13px">
                                            <asp:Label ID="lblSavedQueries" runat="server" SkinID="FieldBoldText"></asp:Label>
                                        </td>
                                        <td align="right">
                                            <span id="spanLinks" runat="server"><a href="javascript:SelectAll();" class="hyperlink">
                                                <%=strSelectAll%></a> | <a href="javascript:ClearAll();" class="hyperlink">
                                                    <%=strClearAll%></a></span>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" colspan="2">
                                            <!--<asp:listbox id="lstSQLs" runat="server" DataTextField="SQLNAME" DataValueField="SQLID" AutoPostBack="true"
										Height="153px" Width="117px"></asp:listbox>-->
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
                                            <asp:Button ID="cmdCancelLoad" runat="server" Text="Cancel" OnClick="cmdCancelLoad_Click">
                                            </asp:Button><span id="spanSaveTested" runat="server">&nbsp;<asp:Button ID="saveTestedBtn"
                                                runat="server" Text="Save as Shared Queries" OnClick="saveTestedBtn_Click"></asp:Button></span>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td align="left">
                                <span id="SaveDet" runat="server" visible="false">
                                    <table cellspacing="2" cellpadding="2" border="0">
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblEnterSQLNameUI" runat="server" SkinID="FieldBoldText"></asp:Label>:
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
                                <span id="SaveBut" runat="server" visible="false">
                                    <asp:Button ID="cmdSaveSQL" runat="server" Text="Save" OnClick="cmdSaveSQL_Click">
                                    </asp:Button>&nbsp;&nbsp;<asp:Button ID="cmdCancelSave" runat="server" Text="Cancel"
                                        OnClick="cmdCancelLoad_Click"></asp:Button>
                                </span>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" height="30">
                                <asp:Label ID="txtResult" runat="server" EnableViewState="False" SkinId="MandatoryText"></asp:Label>
                            </td>
                        </tr>
                        </table>
                        </td>
                        </tr>
                        <tr style="height: 5px;">
                        <td>
                        </td>
                        </tr>
                        <tr>
                            <td align="left" colspan="4">
                                <span id="Exportbtn" runat="server" visible="false">
                                <table cellpadding="2" cellspacing="0">
                                <tr>
                                <td>
                                &#160;
                                </td>
                                <td>
                                    <asp:Button ID="btnExport" runat="server" Text="Export" name="btnExport" OnClick="btnExport_Click">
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
                            <td align="center">
                                <div style="overflow: auto; height: 200px; width: 99%;">
                                    <span id="ExportList" runat="server" visible="false">
                                        <asp:DataGrid ID="dgResult" runat="server" Width="100%" SkinID="RegularGridView" 
                                            AutoGenerateColumns="True" PagerStyle-Visible="False" AllowPaging="True"
                                            PageSize="25" CellPadding="3" CellSpacing="1">
                                            <HeaderStyle Font-Bold="True" Height="25px" HorizontalAlign="center" CssClass="GridViewHeaderStyle">
                                            </HeaderStyle>
                                            <ItemStyle CssClass="GridViewRowStyle" HorizontalAlign="Center"></ItemStyle>
                                            <PagerStyle Visible="False"></PagerStyle>
                                            <AlternatingItemStyle CssClass="GridViewAlternatingRowStyle" HorizontalAlign="Center"></AlternatingItemStyle>
                                            <Columns>
                                                <asp:EditCommandColumn ItemStyle-Width="40px" ButtonType="LinkButton" EditText="Edit"
                                                    CancelText="Cancel" UpdateText="Update">
                                                    <ItemStyle Width="40px"></ItemStyle>
                                                </asp:EditCommandColumn>
                                                <asp:ButtonColumn ItemStyle-Width="40px" Text="Delete" ButtonType="LinkButton" CommandName="Delete">
                                                    <ItemStyle Width="40px"></ItemStyle>
                                                </asp:ButtonColumn>
                                            </Columns>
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
                </div>
            </td>
        </tr>
    </table>
    <script language="javascript" type="text/javascript">
				function sendData(data)
				{
				    document.getElementById("<%=HinhTableClose.ClientID%>").value = data;
				    document.forms[0].submit();
				}
				function RemoveAll()
				{
					var xmlhttp = new ActiveXObject("Microsoft.XMLHTTP");
					xmlhttp.Open("POST", "setSession.aspx", false);
					xmlhttp.Send("<data action='deleteAll'></data>");
					//return xmlhttp.responseText;
				}
				function checkAll(thisObj)
				{
					var tableobj = thisObj.parentElement.parentElement.parentElement;
					var tagobj = tableobj.getElementsByTagName("input");
					for(i = 1; i < tagobj.length; i++)
					{
						tagobj[i].checked = thisObj.checked;
					}
				}
			</script>
    <asp:HiddenField ID="HidColNames" runat="server" />
    <asp:HiddenField ID="HinhTableClose" runat="server" />
</asp:Content>