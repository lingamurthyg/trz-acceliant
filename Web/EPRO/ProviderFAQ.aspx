<%@ Page Title="Provider FAQ" Language="C#" MasterPageFile="EproSite.master" AutoEventWireup="true" Inherits="Acceliant.EPRO.ProviderFAQ" Codebehind="ProviderFAQ.aspx.cs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
<table>
<tr>
<td>
<h2><%=strProviderFAQ%></h2>
</td>
</tr>
<tr>
<td>
<table>
<tbody>
<tr>
<td>
<asp:Label ID="lblFaq" runat="server"></asp:Label>
<%--<p><strong>1.   Why should I as a pain clinician participate in EPRO?</strong></p>
<p><strong><em>Answer:</em></strong>You obtain complex chronic pain assessments in less time and are able to document patient outcomes. This helps guide your pain management including identifying patients at increased risk for specific treatments. You also have the potential to enhance your communication and relationships with patients. You can feel confident that you are delivering comprehensive, high quality pain management care and that you’re enhancing compliance with many Risk Evaluation and Mitigation Strategy (REMS) program requirements.</p>
<p><strong>2.   Why should my patients want to participate in EPRO?</strong></p>
<p><strong><em>Answer:</em></strong>Patients can describe the complex ways that pain impacts their lives taking as much time as needed in a comfortable environment. They should not be as frustrated by time constraints during office visits. You as their pain clinician can rapidly scan a profile report. More time can be spent on those issues most important to the patient while, at the same time, you can feel that a complete assessment has been done. Communication between you and your patients can improve using the profile reports to help focus conversations.</p>
<p><strong>3.   How much work is there for me and/or my staff</strong></p>
<p><strong><em>Answer:</em></strong>A primary design goal of EPRO has been to limit the data entry burden on the clinic. You will need to confirm the patients’ medications, primary pain diagnosis and briefly describe risk mitigation strategies at baseline. During follow-up visits we will again ask you to confirm medications, will ask about safety events of interest including aberrant behaviors related to medication misuse and abuse, and will ask about diagnostic and therapeutic procedures. Check-box forms will make expedite documentation of your assessments. When you first sign on to the program we will ask you about your medical practice, training and years of experience.At least one staff member will need to spend time administering the program. This includes providing patients with login IDs and passwords, scheduling baseline and follow-up assessments, tracking patient progress in completing assessments and printing patient profile reports before clinic visits.The overall office flow in providing and documenting complex assessments will be more efficient with less work for clinicians.</p>--%>
</td>
</tr>
</tbody>
</table>

</td>
</tr>
</table>
</asp:Content>

