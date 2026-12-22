using AutoMapper;
using ECommerce.Application.DTOs;
using ECommerce.Domain.Entities;
using Microsoft.Extensions.Options;

namespace ECommerce.Application.Mapping;

public sealed class PictureUrlResolver(IOptions<UrlSettings> settings)
    : IValueResolver<Product, ProductDto, string>
{
    public string Resolve(Product source, ProductDto destination, string destinationMember, ResolutionContext context)
    {
        var path = source.PictureUrl.TrimStart('/');
        return $"{settings.Value.BaseUrl.TrimEnd('/')}/{path}";
    }
}
