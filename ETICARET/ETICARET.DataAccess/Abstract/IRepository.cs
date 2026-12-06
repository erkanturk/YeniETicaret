using ETICARET.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ETICARET.DataAccess.Abstract;
/// <summary>
/// Generic Repository:Bütün Tablolar için ortak CRUD (Create Read Update Delete) işlemleri 
/// Where T : BaseEntity T sadece baseentity den türeyen bir sınıf olabilir generic kısıtlamadır bu
/// </summary>
/// <typeparam name="T"></typeparam>
public interface IRepository<T> where T:BaseEntity
{
    Task<T?> GetByIdAsync(int id);
    //filter verilmezse eğer bu alanı nul getir örneğin GetAllAsnc(p=>p.Stogu>0)
    Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null);
    Task<int> CountAsync(Expression<Func<T, bool>>? filter = null);
    Task<bool> AnyAsync(Expression<Func<T, bool>> filter);
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}
