<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" Async="true" AutoEventWireup="true" CodeBehind="AllMovies.aspx.cs" Inherits="EyeMaxCinemas.AllMovies" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Data Sources -->

    <asp:ObjectDataSource ID="odsCategories" runat="server"
        SelectMethod="SelectAllCategories"
        TypeName="EyeMaxLib.MovieLogic.CateoryUtils.CategoryUtilities">
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsMovies" runat="server"
        TypeName="EyeMaxLib.MovieLogic.MovieUtils.MovieUtilities">
    </asp:ObjectDataSource>

    <!-- end Data Sources -->

    <!-- Category Filter -->

    <!-- UI Components -->

    <h1>EyeMax Cinemas Filmography</h1>

    <div class="mb-3">
        <label class="form-label fw-bold">Select a Movie Category:</label>
        <asp:DropDownList ID="ddlFilterCategory" runat="server"
            CssClass="form-select w-auto d-inline-block"
            DataSourceID="odsCategories"
            DataTextField="Description" DataValueField="Id" AutoPostBack="true"
            OnSelectedIndexChanged="ddlFilterCategory_SelectedIndexChanged">
       </asp:DropDownList>
    </div>

    <br />

    <p>This is the entire movie collection of EyeMax Cinemas on your selected category: </p>

    <asp:UpdatePanel ID="updateMovies" runat="server" UpdateMode="Conditional">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ddlFilterCategory" EventName="SelectedIndexChanged" />
            <%--Add PostBackTrigger for delete button automatically update--%>
            <asp:PostBackTrigger ControlID="grdMovies" />
        </Triggers>
        <ContentTemplate>
            <asp:GridView ID="grdMovies" runat="server"
                DataKeyNames="Id"
                AutoGenerateColumns="false" AllowPaging="True" PageSize="8"
                OnPageIndexChanging="grdMovies_PageIndexChanging">
                <HeaderStyle Font-Bold="true" BorderStyle="Solid" BackColor="#9999ff" ForeColor="White" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="Lavender" BorderStyle="Solid" />
                <Columns>
                    <asp:TemplateField HeaderText="Poster" ItemStyle-Width="10%">
                        <ItemTemplate>
                            <asp:Image ID="imgPoster" runat="server" ImageUrl='<%# Eval("ImageUrl") %>' Width="92px" AlternateText="Movie Poster" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Title" HeaderText="Movie Title" ItemStyle-Width="20%" />
                    <asp:BoundField DataField="Director" HeaderText="Director" ItemStyle-Width="10%" />
                    <asp:BoundField DataField="DateReleased" HeaderText="Release Date" DataFormatString="{0:D}" ItemStyle-Width="20%" />
                    <asp:BoundField DataField="Description" HeaderText="Synopsis" ItemStyle-Width="40%" />
                    <asp:TemplateField HeaderText="Actions" ItemStyle-Width="10%">
                        <ItemTemplate>
                            <asp:Button ID="btnDelete" runat="server" Text="Delete"
                                CommandName="DeleteMovie" CommandArgument='<%# Eval("Id") %>'
                                CssClass="btn btn-danger btn-sm" OnCommand="btnDelete_Command"
                                OnClientClick="return confirm('Are you sure you want to delete this movie?');" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>

    <!-- P2: Add Movie Section -->

    <div class="mt-5 mb-4">
        <button class="btn btn-success btn-lg shadow-sm" type="button" data-bs-toggle="collapse"
            data-bs-target="#addMovie" aria-expanded="false" aria-controls="addMovie">
            <i class="bi bi-plus-circle me-2"></i>Add New Movie
        </button>
        <div class="collapse mt-3" id="addMovie">
            <div class="card shadow-lg border-0 rounded-3">
                <div class="card-header bg-success text-white rounded-top">
                    <h3 class="mb-0">Add a Movie</h3>
                </div>
                <div class="card-body p-4 bg-light">
                    <div class="row g-3">
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="form-label fw-bold">Title:</label>
                                <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"
                                    placeholder="Enter movie title" />
                                <asp:RequiredFieldValidator ID="rfvTitle" runat="server"
                                    ControlToValidate="txtTitle" ErrorMessage="Title is required"
                                    CssClass="text-danger small" Display="Dynamic" />
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="form-label fw-bold">Director:</label>
                                <asp:TextBox ID="txtDirector" runat="server" CssClass="form-control"
                                    placeholder="Enter director's name" />
                                <asp:RequiredFieldValidator ID="rfvDirector" runat="server"
                                    ControlToValidate="txtDirector" ErrorMessage="Director is required"
                                    CssClass="text-danger small" Display="Dynamic" />
                            </div>
                        </div>
                        <div class="col-12">
                            <div class="form-group">
                                <label class="form-label fw-bold">Description:</label>
                                <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control"
                                    TextMode="MultiLine" Rows="4" placeholder="Enter movie synopsis" />
                                <asp:RequiredFieldValidator ID="rfvDescription" runat="server"
                                    ControlToValidate="txtDescription" ErrorMessage="Description is required"
                                    CssClass="text-danger small" Display="Dynamic" />
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="form-label fw-bold">Category:</label>
                                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select"
                                    DataSourceID="odsCategories" DataTextField="Description" DataValueField="Id">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvCategory" runat="server"
                                    ControlToValidate="ddlCategory" ErrorMessage="Category is required"
                                    CssClass="text-danger small" InitialValue="" Display="Dynamic" />
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="form-label fw-bold">Release Date:</label>
                                <asp:TextBox ID="txtReleaseDate" runat="server" CssClass="form-control"
                                    TextMode="Date" />
                                <asp:RequiredFieldValidator ID="rfvReleaseDate" runat="server"
                                    ControlToValidate="txtReleaseDate" ErrorMessage="Release Date is required"
                                    CssClass="text-danger small" Display="Dynamic" />
                            </div>
                        </div>
                        <div class="col-12">
                            <div class="form-check mt-2">
                                <asp:CheckBox ID="chkInTheaters" runat="server" CssClass="form-check-input" />
                                <label class="form-check-label" for="<%= chkInTheaters.ClientID %>">In Theaters</label>
                            </div>
                        </div>
                        <div class="col-12 text-end mt-3">
                            <asp:Button ID="btnAddMovie" runat="server" Text="Add Movie"
                                CssClass="btn btn-success btn-lg shadow-sm" OnClick="btnAddMovie_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- end UI Components -->

</asp:Content>