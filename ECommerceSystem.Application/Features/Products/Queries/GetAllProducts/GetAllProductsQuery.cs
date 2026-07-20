using System.Text.Json;
using ECommerceSystem.Application.Common.Interfaces;
using ECommerceSystem.Core.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;

public record GetAllProductsQuery() : IRequest<IEnumerable<Product>>;

public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, IEnumerable<Product>>
{
    private readonly IApplicationDbContext _context;
    private readonly IDistributedCache _cache;
    
    public GetAllProductsQueryHandler(IApplicationDbContext context, IDistributedCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<IEnumerable<Product>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        string cacheKey = "all_products";

        // 1. Try to fetch from Redis cache
        var cachedProducts = await _cache.GetStringAsync(cacheKey, cancellationToken);
        if(!string.IsNullOrEmpty(cachedProducts))
        {
            // Cache Hit! Deserialize and return
            return JsonSerializer.Deserialize<IEnumerable<Product>>(cachedProducts) ?? Array.Empty<Product>();
        }

        // 2. If not in cache, fetch from database
        var products = await _context.Products.ToListAsync(cancellationToken);
        var productsJson = JsonSerializer.Serialize(products);

        // 3. Store in cache for future requests
        await _cache.SetStringAsync(cacheKey, productsJson, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10) // Adjust expiration as needed
        }, cancellationToken);

        return products;
    }
}