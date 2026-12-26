using CineNova.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CinaNova.BusinessLayer.Abstract
{
    public interface IMovieService : IGenericService<Movie>
    {
        public List<Movie> TGetAllMoviesWithCategory();
    }
}
