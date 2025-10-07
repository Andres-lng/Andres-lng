using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EyeMaxLib.MovieData;

namespace EyeMaxLib.MovieLogic.CateoryUtils
{
    public class CategoryUtilities
    {
        public List<Category> SelectAllCategories()
        {
            MovieDAO movieDAO = new MovieDAO();
            return movieDAO.SelectAllCategories();
        }
    }
}

