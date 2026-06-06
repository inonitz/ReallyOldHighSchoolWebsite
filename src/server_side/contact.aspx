<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="contact.aspx.cs" Inherits="WebsiteAndShit.src.pages.contact.contact" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    
    <link rel="stylesheet" href="contact.css"/>
    <title> Contact Me </title>

</head>
<body>
    <div class="header">
        Contact Me:
    </div>
    <div class="content">
        <form id="contact_me" method="get" runat="server">
            <table>
                <tr>
                    <td><asp:Label runat="server">First Name </asp:Label></td>
                    <td><asp:TextBox ID="fName" runat="server" Width="180px"></asp:TextBox></td>
                    <td><asp:RequiredFieldValidator id="vfName" runat="server" ControlToValidate="fName" ErrorMessage="required!"></asp:RequiredFieldValidator></td>
                </tr>
                 <tr>
                    <td><asp:Label runat="server">Last Name </asp:Label></td>
                    <td><asp:TextBox ID="lName" runat="server" Width="180px"></asp:TextBox></td>
                    <td><asp:RequiredFieldValidator id="vlName" runat="server" ControlToValidate="lName" ErrorMessage="required!"></asp:RequiredFieldValidator></td>
                </tr>
                 <tr>
                    <td><asp:Label runat="server">Email Address</asp:Label></td>
                    <td><asp:TextBox ID="emailaddr" runat="server" Width="180px"></asp:TextBox></td>
                    <td><asp:RequiredFieldValidator id="vemailaddr" runat="server" ControlToValidate="emailaddr" ErrorMessage="required!"></asp:RequiredFieldValidator></td>
                </tr>
                 <tr>
                    <td><asp:Label runat="server">Message </asp:Label></td>
                    <td><asp:TextBox ID="msg" runat="server" Height="200px" Width="180px"></asp:TextBox></td>
<%--                    <td><asp:RequiredFieldValidator id="vmsg" runat="server" ControlToValidate="msg" ErrorMessage=""></asp:RequiredFieldValidator></td>--%>
                </tr>
                <tr>
                    <td><asp:Label runat="server">Additional Info </asp:Label></td>
                    <td><asp:TextBox ID="add_info" runat="server" Width="180px"></asp:TextBox></td>
                    <td><asp:Label runat="server"> (Optional)</asp:Label></td>
                </tr>
                <tr>
                    <td><asp:Button ID="submit_info" runat="server" Text="Submit" OnClick="submit_msg_form"/></td>
                    <td><asp:Button ID="reset_info"  runat="server" Text="Reset"  OnClick="reset_msg_Form" /></td>
                </tr>

            </table>
        </form>
    </div>
</body>
</html>
