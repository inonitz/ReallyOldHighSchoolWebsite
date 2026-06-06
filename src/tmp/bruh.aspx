<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="bruh.aspx.cs" Inherits="WebsiteAndShit.src.server_side.bruh" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <script runat="server">
        public string answer = "Answer is: ";
        protected void sumdivby3(object sender, EventArgs e)
        {
            int c = 0;
            for(int i = 0; i <= 100; ++i)
            {
                if (i % 3 == 0)
                    c += i;
            }
            answer += c.ToString();
        }
    </script>
    <title>
        sum of all numbers from 0 to 100 which are divisible by 3 
    </title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>sum of all numbers from 0 to 100 which are divisible by 3 </h1>
            <h2>Click the button!</h2>

             <input runat="server" id="textbox" type="text" />
             <input runat="server" id="button1" type="submit" value="" OnServerClick="sumdivby3"/>
             <%=answer%>
        </div>
    </form>
</body>
</html>
