using ETICARET.DataAccess.Abstract;
using ETICARET.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ETICARET.DataAccess.Concrete.EfCore
{
    public class EfCoreCartDal(EticaretContext context) : EfCoreGenericRepository<Cart>(context), ICartDal
    {
        public Task ClearAsync(int cartId)
        {
            throw new NotImplementedException();
        }

        public Task<Cart?> GetByUserIdAsync(string userId)
        {
            throw new NotImplementedException();
        }

        public Task<int> GetItemCountAsync(string userId)
        {
            throw new NotImplementedException();
        }
    }
}
