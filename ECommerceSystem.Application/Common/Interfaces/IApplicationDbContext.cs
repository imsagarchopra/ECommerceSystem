using ECommerceSystem.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerceSystem.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}