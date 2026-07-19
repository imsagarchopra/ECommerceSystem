using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using ECommerceSystem.Application.Common.Interfaces;
using ECommerceSystem.Core.Entities;

namespace ECommerceSystem.Application.Features.Products.Queries.GetProductById;

public record GetProductByIdQuery(Guid Id) : IRequest<Product?>;

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Product?>
{
    private readonly IApplicationDbContext _context;
    private readonly IDistributedCache _cache;

    public GetProductByIdQueryHandler(IApplicationDbContext context, IDistributedCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<Product?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        string cacheKey = $"product:{request.Id}";

        // 1. Try to fetch from Redis cache
        var cachedProduct = await _cache.GetStringAsync(cacheKey, cancellationToken);
        if (!string.IsNullOrEmpty(cachedProduct))
        {
            // Cache Hit! Deserialize and return
            return JsonSerializer.Deserialize<Product>(cachedProduct);
        }

        // 2. Cache Miss - Fetch from PostgreSQL database
        var product = await _context.Products
            .AsNoTracking() // Performance optimization for read-only queries
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product != null)
        {
            // 3. Save to Redis cache for future requests (Expires in 5 minutes)
            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            };

            var serializedProduct = JsonSerializer.Serialize(product);
            await _cache.SetStringAsync(cacheKey, serializedProduct, cacheOptions, cancellationToken);
        }

        return product;
    }
}