<%@ Page Title="Reports" Language="C#" MasterPageFile="../EproSite.master" AutoEventWireup="true" Inherits="Acceliant.EPRO.Reports.Reports" Codebehind="Reports.aspx.cs" %>


<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="Server">

<script language="javascript" src="http://code.jquery.com/jquery-1.4.3.min.js"></script>
    <script language="javascript" type="text/javascript">



        $(document).ready(function () {

            //                    $("#MainContent_bltlstReports").find("li").each(function () {
            //                        $(this).css({ cursor: "hand" })
            //                        $(this).click(function () {
            //                            alert(valueWorkaround($(this)));

            //                            alert($(this).get(0).attributes[0]);

            //                        });
            //                    });

            $("#MainContent_bltlstReports").find("a").each(function () {
                $(this).css({ cursor: "hand" })
                $(this).click(function () {
                    var index = $(this).parent().children().index(this);
                    //alert($(this)[0].nameProp);
                    //window.showModalDialog("ReportView.aspx", "My Window", "dialogWidth=" + (screen.availWidth - 50) + "; dialogHeight=" + screen.availHeight + "");
                    //window.showModalDialog("ReportView.aspx", "My Window", "dialogWidth=970px; dialogHeight=750px");

                    moz = document.getElementById && !document.all

                    parent_x = (!moz ? window.screenLeft : window.screenX)
                    parent_y = (!moz ? window.screenTop : window.screenY)

                    popwinx = parent_x + 250
                    popwiny = 0

                    //window.open("ReportFrame.aspx", "MyWindow", 'width=1000,height=700,top=' + popwiny + ',left=' + popwinx + ', resizable=yes,scrollbars=1, status=no,toolbar=no,menubar=no,location=center');

                    window.open("ReportView.aspx", "MyWindow", 'width=1000,height=700,top=' + popwiny + ',left=' + popwinx + ', resizable=yes,scrollbars=1, status=no,toolbar=no,menubar=no,location=center');

                    //window.open("ReportFrame.aspx", "MyWindow", "height=700,width=870,status=no,toolbar=no,menubar=no,location=center");
                    return false;
                });
            });


        }); 


//                function valueWorkaround(element) {
//                    return ((element.get(0).attributes["value"])) ? element.get(0).attributes["value"].value : "";
//                }

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <h2>
        <asp:Label ID="lblReports" runat="server"></asp:Label>
     </h2>
    <table>
        <tr>
            <td>
                <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <asp:BulletedList ID="bltlstReports" BulletStyle="Circle" runat="server"  
                    DisplayMode="HyperLink" style="height: 21px" >
                </asp:BulletedList>
            </td>
        </tr>
    </table>
</asp:Content>

