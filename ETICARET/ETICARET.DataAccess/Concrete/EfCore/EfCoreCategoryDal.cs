using ETICARET.DataAccess.Abstract;
using ETICARET.Entities;
using ETICARET.Entities.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ETICARET.DataAccess.Concrete.EfCore
{
    public class EfCoreCategoryDal(EticaretContext context) : EfCoreGenericRepository<Category>(context), ICategoryDal
    {
        public Task<List<CategoryWithCount>> GetAllWithCountAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Category?> GetWithProductsAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
