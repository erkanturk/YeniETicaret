using System;
using System.Collections.Generic;
using System.Text;

namespace ETICARET.Entities.Dtos;
/// <summary>
/// Ürün listeleme sayfasının filtreleri
/// Not(c#9):"record" sadece veri taşıyan değiştirilemeyen (inmutable) küçük tip
/// parantez içindeki parametreler otomatik olarak özellipe dönüşür bu olaya (positional record) denir
/// </summary>

/// <summary>
/// Record keywordu sadece veriyi taşıyan değiştirilemez (immutable) nesleler oluşturmak için kullanılır.
/// Recordlar sınıflara benzer şekilde çalışır ancak değer tabanlı eşitlik ve kopyalama gibi
/// özelliklere sahiptir. Recordlar genellikle veri taşıma nesneleri DTO(Data transfer object) veya
/// immutable veri yapıları için tercih edilirler.
/// </summary>

public record ProductFilter(
    string? Category = null,
    string? Search = null,
    ProductSort Sort = ProductSort.Recommended,
    int Page = 1,
    int PageSize = 12
    );
public enum ProductSort
{
    Recommended,
    PriceAsc,
    PriceDesc,
    Newest
}