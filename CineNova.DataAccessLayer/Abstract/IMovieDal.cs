using CineNova.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CineNova.DataAccessLayer.Abstract
{
    public interface IMovieDal : IGenericDal<Movie>
    {
        List<Movie> GetAllMoviesWithCategory();
    }
}
