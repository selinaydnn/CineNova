using CinaNova.BusinessLayer.Abstract;
using CineNova.DataAccessLayer.Abstract;
using CineNova.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CinaNova.BusinessLayer.Concrete
{
    public class CategoryManager : ICategoryService
    {
        private readonly ICategoryDal _categoryDal;

        public CategoryManager(ICategoryDal categoryDal)
        {
            _categoryDal = categoryDal;
        }

        public void TCreate(Category entity)
        {
            if(entity.CategoryName !=null && entity.CategoryName.Length > 0 && entity.Icon != "")
            { 
                _categoryDal.Create(entity); 
            }
            else
            {
                //Hata Mesajı
            }
            
        }

        public void TDelete(int id)
        {
            if(id > 0)
            {
                _categoryDal.Delete(id);
            }
            else
            {
                //Hata Mesajı
            }
        }

        public List<Category> TGetAll()
        {
            return _categoryDal.GetAll();
        }

        public Category TGetById(int id)
        {
            return _categoryDal.GetById(id);
        }

        public void TUpdate(Category entity)
        {
            if(entity.Icon!=null && entity.CategoryName!= null && entity.CategoryName.Length > 2)
            {
                _categoryDal.Update(entity);
            }
            else
            {
                //Hata Mesajı
            }
        }
    }
}
