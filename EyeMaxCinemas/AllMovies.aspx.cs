using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using EyeMaxLib.MovieLogic.MovieUtils;
using System.Threading.Tasks;

namespace EyeMaxCinemas
{
    public partial class AllMovies : System.Web.UI.Page
    {
        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Ensure the DropDownList has a selected value on initial load
                if (ddlFilterCategory.Items.Count > 0)
                {
                    if (ddlFilterCategory.SelectedIndex == -1)
                    {
                        ddlFilterCategory.SelectedIndex = 0; // Select the first category by default
                    }
                    // Only bind GridView if DropDownList has items and a valid selection
                    await BindGridView();
                }
                // If no categories are available, GridView remains empty
            }
        }

        private async Task BindGridView()
        {
            int categoryId = int.Parse(ddlFilterCategory.SelectedValue);

            // Call the async method to get movies with posters
            MovieUtilities movieUtils = new MovieUtilities();
            List<Movie> movies = await movieUtils.SelectMoviesWithPosterByCategoryAsync(categoryId);

            // Set GridView DataSource and bind
            grdMovies.DataSource = movies;
            grdMovies.DataBind();

            // Update the UpdatePanel
            updateMovies.Update();

        }

        protected async void btnAddMovie_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                MovieUtilities movieUtils = new MovieUtilities();
                movieUtils.AddMovie(
                    txtTitle.Text,
                    txtDescription.Text,
                    txtDirector.Text,
                    DateTime.Parse(txtReleaseDate.Text),
                    int.Parse(ddlCategory.SelectedValue),
                    chkInTheaters.Checked
                );

                // Reset form fields
                txtTitle.Text = "";
                txtDirector.Text = "";
                txtDescription.Text = "";
                txtReleaseDate.Text = "";
                ddlCategory.SelectedIndex = 0;
                chkInTheaters.Checked = false;

                // Refresh GridView with the current category
                await BindGridView();
            }
        }

        protected void btnDelete_Command(object sender, CommandEventArgs e)
        {
            if (e.CommandName == "DeleteMovie")
            {
                int movieId = Convert.ToInt32(e.CommandArgument);
                MovieUtilities movieUtils = new MovieUtilities();
                movieUtils.DeleteMovie(movieId);

                // Refresh GridView with the current category
                BindGridView().GetAwaiter().GetResult();
                updateMovies.Update();
            }
        }

        protected async void ddlFilterCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Refresh GridView with the selected category
                await BindGridView();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in ddlFilterCategory_SelectedIndexChanged: {ex.Message}");
                throw;
            }
        }

        protected void grdMovies_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                // Set the new page index
                grdMovies.PageIndex = e.NewPageIndex;

                // Rebind the GridView with the current category
                BindGridView().GetAwaiter().GetResult();

                // Update the UpdatePanel
                updateMovies.Update();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in grdMovies_PageIndexChanging: {ex.Message}");
                throw;
            }
        }
    }
}