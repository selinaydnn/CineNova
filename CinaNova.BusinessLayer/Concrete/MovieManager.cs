using CinaNova.BusinessLayer.Abstract;
using CineNova.DataAccessLayer.Abstract;
using CineNova.EntityLayer.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CinaNova.BusinessLayer.Concrete
{
    public class MovieManager : IMovieService
    {
       
        private readonly IValidator<Movie> _validator;
        private readonly IMovieDal _movieDal;

        public MovieManager(IMovieDal movieDal, IValidator<Movie> validator)
        {
            _movieDal = movieDal;
            _validator = validator;
        }

        public void TCreate(Movie entity)
        {
            _movieDal.Create(entity);
        }

        public void TDelete(int id)
        {
            _movieDal.Delete(id);
        }

        public List<Movie> TGetAll()
        {
            return _movieDal.GetAll();
        }

        public List<Movie> TGetAllMoviesWithCategory()
        {
            return _movieDal.GetAllMoviesWithCategory();
        }

        public Movie TGetById(int id)
        {
            return _movieDal.GetById(id);
        }

        public void TUpdate(Movie entity)
        {
            _movieDal.Update(entity);
        }
    }
}
