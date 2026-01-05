<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="NewEmpReg.aspx.cs" Inherits="ASP.NETCRUD.NewEmpReg" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>New Employee Registration Form</h1>
        </div>
        <div>
            Employee Name:<asp:TextBox ID="txtempname" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvename" runat="server" ControlToValidate="txtempname" ErrorMessage="Name is Required" ForeColor="Red" Display="Dynamic" SetFocusOnError="True"></asp:RequiredFieldValidator><br />
            <br />
            Email:<asp:TextBox ID="txtempemail" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvemail" runat="server" ControlToValidate="txtempemail" ErrorMessage="Email is required" ForeColor="Red" Display="Dynamic" SetFocusOnError="True"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="rgxemail" runat="server" ControlToValidate="txtempemail" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Invalid Email Format" ForeColor="Red" Display="Dynamic" SetFocusOnError="True"></asp:RegularExpressionValidator><br />
            <br />
            Age:<asp:TextBox ID="txtempage" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtempage" Display="Dynamic" ErrorMessage="Age is required" ForeColor="Red" SetFocusOnError="True"></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="txtempage" Display="Dynamic" ErrorMessage="Age Must be Between 18 to 60" ForeColor="Red" MaximumValue="60" MinimumValue="18" SetFocusOnError="True" Type="Integer"></asp:RangeValidator>
            <br />
            <br />
            Password:<asp:TextBox ID="txtemppwd" runat="server" TextMode="Password"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtemppwd" Display="Dynamic" ErrorMessage="Password is Required" ForeColor="Red" SetFocusOnError="True"></asp:RequiredFieldValidator><br />
            <br />
            Confirm Password:<asp:TextBox ID="txtempcpwd" runat="server" TextMode="Password"></asp:TextBox>
            <asp:CompareValidator ID="cpvcpwd" runat="server" ControlToValidate="txtempcpwd" ControlToCompare="txtemppwd" ErrorMessage="Incorrect Password" ForeColor="Red"></asp:CompareValidator><br />
            <br />
            Employee ID:<asp:TextBox ID="txtempid" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtempid" Display="Dynamic" ErrorMessage="Employee ID is Required" ForeColor="Red" SetFocusOnError="True"></asp:RequiredFieldValidator>
            <asp:CustomValidator ID="CustomValidator1" runat="server" ControlToValidate="txtempid" Display="Dynamic" ErrorMessage="Employee ID must start with EMP" ForeColor="Red" OnServerValidate="CVEmp_ServerValidate" SetFocusOnError="True"></asp:CustomValidator>
            <br />
            <br />
            <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" /><br />
            <br />
            <asp:Label ID="LblMsg" runat="server" ForeColor="Green"></asp:Label>
        </div>
    </form>
</body>
</html>
