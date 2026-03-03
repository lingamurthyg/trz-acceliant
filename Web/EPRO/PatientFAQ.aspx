<%@ Page Title="Patient FAQ" Language="C#" MasterPageFile="EproSite.master" AutoEventWireup="true" Inherits="Acceliant.EPRO.PatientFAQ" Codebehind="PatientFAQ.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
<table>
<tr>
<td>
<h2><%=strPatientFAQ%></h2>
</td>
</tr>
<tr>
<td>
<table class="contentpaneopen">
<tr>
<td valign="top">
<table>
<tbody>
<tr>
<td>
<asp:Label ID="lblFaq" runat="server"></asp:Label>
<%--<p><strong>1.      Why should patients want to participate in EPRO?</strong></p>
<p><strong><em>Answer:     </em></strong>Patients can describe the many and complex ways that pain impacts their lives taking as much time as they need in a comfortable environment. In a clinic visit, more time can be spent on issues that are most important to the patient. Communication between patients and their physician or other pain clinician (e.g. nurse practitioner or physician assistant) should improve.</p>
<p><strong> </strong></p>
<p><strong>2.      </strong><strong>What is the information collected in EPRO used for?</strong></p>
<p><strong><em>Answer:     </em></strong>The ultimate goal with EPRO is to improve patient care. The data will be used at multiple levels. At the individual patient level, pain profile reports will be used to enhance communication, guide pain management, and to monitor how well treatments are working over time. At the clinic level reports will be used to benchmark health care and assess the effectiveness of quality improvement programs. <strong> </strong></p>
<p><strong> </strong></p>
<p><strong>3.      </strong><strong>What hardware/software is required for EPRO?</strong></p>
<p><strong><em>Answer:     </em></strong>EPRO is an Internet based program that will run from any computer with Internet access.  It is currently recommended that Internet Explorer is used as the browser.</p>
<p><strong> </strong></p>
<p><strong>4.      </strong><strong>Is the system easy to use?</strong></p>
<p><strong><em>Answer:     </em></strong>Yes, we have designed a system that will guide patients through the Internet process with minimal training.  All of the training is available online for your convenience. There is also a EPRO help desk available by email.</p>
<p><strong> </strong></p>
<p><strong>5.      </strong><strong>How and when can I enroll?</strong></p>
<p><strong><em>Answer:     </em></strong>You can enroll in EPRO if your pain clinician is also participating in EPRO.  The staff at your clinician’s office will provide you with a login ID and password.</p>
<p> </p>--%>
</td>
</tr>
</tbody>
</table>

</td>
</tr>

</table>
</td>
</tr>
</table>
</asp:Content>

