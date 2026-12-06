using System;
using System.Collections.Generic;
using System.Text;

namespace ETICARET.Entities;
/// <summary>
/// Bütün tabloların ortak alanları Her Entity bu sınıftan türer 
/// Not Abstract tek başına new BaseEntity yapılamaz. sadece miras alınır.
/// /// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
}
