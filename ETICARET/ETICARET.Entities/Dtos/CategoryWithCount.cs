using System;
using System.Collections.Generic;
using System.Text;

namespace ETICARET.Entities.Dtos;
/// <summary>
/// Kategori menüsü ve ana sayfa kartları için kategori + ürün sayısı+ vitrin resmi
/// Dto ekranın ihtiyaçı olan verileri taşır tablo değildir.
/// </summary>
/// <param name="Id"></param>
/// <param name="Name"></param>
/// <param name="ProductCount"></param>
/// <param name="ImageUrl"></param>
public record class CategoryWithCount(int Id, string Name, int ProductCount, string? ImageUrl);


