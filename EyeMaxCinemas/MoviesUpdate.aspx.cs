using System;
using System.Collections.Generic;
using System.EnterpriseServices;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EyeMaxLib.MovieLogic.MovieUtils;

namespace EyeMaxCinemas
{
    public partial class COMP266FinalProj : System.Web.UI.Page
    {
        protected async Task Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // SHow "Now Playing" results on initial load
                await BindGridView("now_playing");
                lblSelectedList.Text = "Now Playing Movies";
            }
        }
        // Method to populate the GridView with movies based on the selected list type
        private async Task BindGridView(string searchListType)
        {
            // Create an instance of MovieUtilities to interact with the movie data logic layer
            MovieUtilities movieUtils = new MovieUtilities();
            // Call the GetTMDBMoviesByListAsync method to fetch movies from TMDB asynchronously
            // searchListType is a string like "now_playing", "popular", or "upcoming"
            // await is used because the method is async, and it returns a Task<List<TMDBMovie>>
            List<TMDBMovie> movies = await movieUtils.GetTMDBMoviesByListAsync(searchListType);
            // Set the GridView's DataSource to the list of movies retrieved from TMDB
            // This tells the GridView what data to display (a List<TMDBMovie> in this case)
            grdMovies.DataSource = movies;
            // Bind the data to the GridView, which renders the data into the table on the page
            // This step is necessary to update the GridView's display with the new data
            grdMovies.DataBind();
            // Update the UpdatePanel to refresh the GridView on the page asynchronously
            // This ensures the UI updates without a full page reload, since grdMovies is inside an UpdatePanel
            updateMovies.Update();
        }
        // Event handler for when the user selects a different movie list from the DropDownList
        protected async void ddlMovieList_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Wrap the code in a try-catch block to handle any potential errors gracefully
            try
            {
                // Get the selected value from the DropDownList (e.g., "now_playing", "popular", "upcoming")
                // SelectedValue corresponds to the Value property of the selected ListItem in ddlMovieList
                string searchListType = ddlMovieList.SelectedValue;
                // Update the label to show the selected list type (e.g., "Now Playing Movies")
                // SelectedItem.Text gets the display text of the selected ListItem (e.g., "Now Playing")
                // We append " Movies" to make it user-friendly (e.g., "Popular Movies")
                lblSelectedList.Text = ddlMovieList.SelectedItem.Text + " Movies";
                // Call BindGridView to refresh the GridView with movies from the selected list type
                // await is used because BindGridView is an async method
                await BindGridView(searchListType);
            }
            catch (Exception ex)
            {
                // Log the error message to the debug output for troubleshooting
                // This helps to see what went wrong in the Visual Studio Output window
                System.Diagnostics.Debug.WriteLine($"Error in ddlMovieList_SelectedIndexChanged: {ex.Message}");
                throw;
            }
        }
        // Event handler for when the user changes the page in the GridView
        protected async void grdMovies_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                // Validate the new page index to ensure it's within the valid range
                // e.NewPageIndex is the page number the user wants to navigate to (0-based index)
                // grdMovies.PageCount is the total number of pages (e.g., 2 if there are 2 pages)
                // We check if the new index is >= 0 and less than PageCount to avoid out-of-range errors
                if (e.NewPageIndex >= 0 && e.NewPageIndex < grdMovies.PageCount)
                {
                    // Set the GridView's PageIndex to the new page number
                    // This tells the GridView which page of data to display
                    grdMovies.PageIndex = e.NewPageIndex;
                    // Call BindGridView to refresh the GridView with the current list type
                    // ddlMovieList.SelectedValue gets the current list type (e.g., "now_playing")
                    // await is used because BindGridView is async
                    await BindGridView(ddlMovieList.SelectedValue);
                    // Update the UpdatePanel to refresh the GridView on the page asynchronously
                    // This ensures the UI updates to show the new page without a full page reload
                    updateMovies.Update();
                }
                else
                {
                    // Log the invalid page index attempt but don't throw an exception
                    System.Diagnostics.Debug.WriteLine($"Invalid page index {e.NewPageIndex}. PageCount is {grdMovies.PageCount}. Staying on current page.");
                }
            }
            catch (Exception ex)
            {
                // Log the error but don't rethrow, so the page doesn't freeze
                System.Diagnostics.Debug.WriteLine($"Error in grdMovies_PageIndexChanging: {ex.Message}");
            }
        }
    }
}