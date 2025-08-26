<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Farmer._Default" %>

<asp:Content runat="server" ID="FeaturedContent" ContentPlaceHolderID="FeaturedContent">
    <section class="featured">
        <div class="content-wrapper">
            <hgroup class="title">
                <h1><%: Title %>.</h1>
                <h2>Modify this template to jump-start your ASP.NET application.</h2>
            </hgroup>
            <p>
                To learn more about ASP.NET, visit <a href="http://asp.net" title="ASP.NET Website">http://asp.net</a>.
                The page features <mark>videos, tutorials, and samples</mark> to help you get the most from ASP.NET.
                If you have any questions about ASP.NET visit
                <a href="http://forums.asp.net/18.aspx" title="ASP.NET Forum">our forums</a>.
            </p>
        </div>
    </section>
</asp:Content>
<asp:Content runat="server" ID="BodyContent" ContentPlaceHolderID="MainContent">
    <h3>We suggest the following:</h3>
    <form id="form1">
        <div>
            <asp:HiddenField ID="HideFarmerID" runat="server" />
            <table>
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="FarmerCode"></asp:Label>
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="txtFarmerCode" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label2" runat="server" Text="FarmerName"></asp:Label>
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="txtFarmerName" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label3" runat="server" Text="FarmerNameEN"></asp:Label>
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="txtFarmerNameEN" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label6" runat="server" Text="Address"></asp:Label>
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="txtAddress" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label4" runat="server" Text="Phone1"></asp:Label>
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="txtPhone1" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label5" runat="server" Text="Phone2"></asp:Label>
                    </td>
                    <td colspan="2">
                        <asp:TextBox ID="txtPhone2" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td colspan="2">
                        <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />

                        <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click" />
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td colspan="2">
                        <asp:Label ID="lblSuccessMessage" runat="server" Text="" ForeColor="Green"></asp:Label>
                    </td>
                    <tr>
                        <td></td>
                        <td colspan="2">
                            <asp:Label ID="lblErrorMessage" runat="server" Text="" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                </tr>
                <tr>
                    <td></td>
                    <td colspan="2">
                        <asp:TextBox ID="txtSearch" runat="server" Placeholder="Tìm kiếm theo mã hoặc tên nông dân..." Width="300px" />
                        <asp:Button ID="btnSearch" runat="server" Text="Tìm kiếm" OnClick="btnSearch_Click" />
                    </td>
                </tr>
            </table>

        </div>
        <div>
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" Width="100%"
                GridLines="Both"
                BorderStyle="Solid"
                BorderColor="Black"
                BorderWidth="1px"
                AllowSorting="true" 
                OnPageIndexChanging="GridView1_PageIndexChanging" 
                OnRowDeleting="GridView1_RowDeleting" 
                OnRowCommand="GridView1_RowCommand" 
                OnRowEditing="GridView1_RowEditing">
                <HeaderStyle BackColor="#006699" Font-Bold="True" Font-Names="cambria" ForeColor="White" />
                <RowStyle Font-Names="Calibri" />
                <Columns>
                    <asp:BoundField DataField="FarmerId" HeaderText="FarmerId" />
                    <asp:BoundField DataField="FarmerCode" HeaderText="FarmerCode" />
                    <asp:BoundField DataField="FarmerName" HeaderText="FarmerName" />
                    <asp:BoundField DataField="FarmerNameEN" HeaderText="FarmerNameEN" />
                    <asp:BoundField DataField="InsertDate" HeaderText="InsertDate" />
                    <asp:BoundField DataField="Updateddate" HeaderText="Updateddate" />

                    <asp:TemplateField HeaderText="Update">
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandArgument='<%# Eval("FarmerId") %>' ID="btnEdit" Text="Edit" CommandName="Edit" ToolTip="Click here to Edit the record" />
                        </ItemTemplate>

                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Delete">
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandArgument='<%# Eval("FarmerId") %>' ID="btnDelete" Text="Delete" CommandName="Delete" OnClientClick="return confirm('Are You Sure You want to Delete the Record?');" ToolTip="Click here to Delete the record" />
                            </span>  
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </form>
</asp:Content>
