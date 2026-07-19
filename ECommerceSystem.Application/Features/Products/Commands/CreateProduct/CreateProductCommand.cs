using MediatR;
using ECommerceSystem.Application.Common.Interfaces;

namespace ECommerceSystem.Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand(
    string Name, 
    string Description, 
    decimal Price, 
    int StockQuantity) : IRequest<Guid>;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    // Inject our DB Context via Constructor Injection
    public CreateProductCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var productId = Guid.NewGuid();

        var product = new Core.Entities.Product(
            productId,
            request.Name,
            request.Description,
            request.Price,
            request.StockQuantity
        );

        // Track the entity in EF Core's Change Tracker
        await _context.Products.AddAsync(product, cancellationToken);
        
        // Commit the transaction to the database safely
        await _context.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}