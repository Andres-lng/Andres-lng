<%@ Page Title="Movies Update" Language="C#" MasterPageFile="~/Site.Master" Async="true" AutoEventWireup="true" CodeBehind="MoviesUpdate.aspx.cs" Inherits="EyeMaxCinemas.COMP266FinalProj" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>EyeMex TMDB Movie Search</h1>

    <div class="mb-3">
        <label class="form-label fw-bold">Select a Movie List: </label>
        <asp:DropDownList ID="ddlMovieList" runat="server" CssClass="form-select w-auto d-inline-block"
            AutoPostBack="true" OnSelectedIndexChanged="ddlMovieList_SelectedIndexChanged"
            AppendDataBoundItems="true" name="movieList">
            <asp:ListItem Text="Now Playing" Value="now_playing" Selected="True" />
            <asp:ListItem Text="Popular" Value="popular" />
            <asp:ListItem Text="Upcoming" Value="upcoming" />
        </asp:DropDownList>
    </div>



    <asp:UpdatePanel ID="updateMovies" runat="server" UpdateMode="Conditional">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ddlMovieList" EventName="SelectedIndexChanged" />
            <asp:AsyncPostBackTrigger ControlID="grdMovies" EventName="PageIndexChanging" />
        </Triggers>
        <ContentTemplate>
            <h3>
                <asp:Label ID="lblSelectedList" runat="server" Text="Now Playing Movies" />
            </h3>
            <asp:GridView ID="grdMovies" runat="server" AutoGenerateColumns="false"
                CssClass="table table-striped table-hover table-bordered"
                AllowPaging="true" PageSize="10" OnPageIndexChanging="grdMovies_PageIndexChanging">
                <Columns>
                    <asp:ImageField DataImageUrlField="Poster_Path" DataImageUrlFormatString="https://image.tmdb.org/t/p/w92/{0}" HeaderText="Poster" ControlStyle-Width="92px" />
                    <asp:BoundField DataField="Title" HeaderText="Movie Title" ItemStyle-Width="20%" />
                    <asp:BoundField DataField="Overview" HeaderText="Synopsis" ItemStyle-Width="40%" />
                    <asp:BoundField DataField="Vote_Average" HeaderText="Vote Average" ItemStyle-Width="10%" />
                    <asp:BoundField DataField="Vote_Count" HeaderText="Vote Count" ItemStyle-Width="10%" />
                </Columns>
                <PagerTemplate>
                    <%-- Container for the pagination controls, centered with Bootstrap flexbox and margin --%>
                    <div class="d-flex justify-content-center mt-3">
                        <ul class="pagination">
                            <%-- "First" button: Navigates to the first page --%>
                            <li class="page-item <%# grdMovies.PageIndex > 0 ? "" : "disabled" %>">
                                <%-- Dynamically disables the button if on the first page (PageIndex = 0) --%>
                                <%-- Enables the button only if not on the first page --%>
                                <asp:LinkButton ID="lnkFirst" runat="server" CommandName="Page" CommandArgument="First" CssClass="page-link"
                                    Text="« First" Enabled='<%# grdMovies.PageIndex > 0 %>' />
                            </li>
                            <%-- "Prev" button: Navigates to the previous page --%>
                            <li class="page-item <%# grdMovies.PageIndex > 0 ? "" : "disabled" %>">
                                <%-- Dynamically disables the button if on the first page (PageIndex = 0) --%>
                                <%-- Enables the button only if not on the first page --%>
                                <asp:LinkButton ID="lnkPrev" runat="server" CommandName="Page" CommandArgument="Prev"
                                    CssClass="page-link" Text="‹ Prev"
                                    Enabled='<%# grdMovies.PageIndex > 0 %>' />
                            </li>
                            <%-- Current page indicator: Shows the current page and total pages --%>
                            <li class="page-item disabled">
                                <%-- Disabled to prevent clicking, used as a label --%>
                                <%-- Dynamically displays "Page X of Y" --%>
                                <asp:Label ID="lblPage" runat="server"
                                    CssClass="page-link"
                                    Text='<%# "Page " + (grdMovies.PageIndex + 1) + " of " + grdMovies.PageCount %>' />
                            </li>
                            <%-- "Next" button: Navigates to the next page --%>
                            <%-- Enables the button only if not on the last page --%>
                            <li class="page-item <%# grdMovies.PageIndex < grdMovies.PageCount - 1 ? "" : "disabled" %>">
                                <asp:LinkButton ID="lnkNext" runat="server" CommandName="Page" CommandArgument="Next"
                                    CssClass="page-link"
                                    Text="Next ›" Enabled='<%# grdMovies.PageIndex < grdMovies.PageCount - 1 %>' />
                            </li>
                            <%-- "Last" button: Navigates to the last page --%>
                            <%-- Enables the button only if not on the last page --%>
                            <li class="page-item <%# grdMovies.PageIndex < grdMovies.PageCount - 1 ? "" : "disabled" %>">
                                <asp:LinkButton ID="lnkLast" runat="server" CommandName="Page" CommandArgument="Last"
                                    CssClass="page-link" Text="Last »"
                                    Enabled='<%# grdMovies.PageIndex < grdMovies.PageCount - 1 %>' />
                            </li>
                        </ul>
                    </div>
                </PagerTemplate>
            </asp:GridView>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>


