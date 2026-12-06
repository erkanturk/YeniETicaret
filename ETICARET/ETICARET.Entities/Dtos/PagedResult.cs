using System;
using System.Collections.Generic;
using System.Text;

namespace ETICARET.Entities.Dtos
{

    /// <summary>
    /// Sayfalı sorgu sonucu o sayfadaki kayıtlar + tomlam kayıt sayısı.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="Items"></param>
    /// <param name="TotalCount"></param>
    public record PagedResult<T>(List<T> Items, int TotalCount);
   
}
