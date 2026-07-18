using MediatR;

namespace ECommerceSystem.Application.Features.Products.Commands.CreateProduct;

// 1. The Command (Data Object)
public record CreateProductCommand(
    string Name, 
    string Description, 
    decimal Price, 
    int StockQuantity) : IRequest<Guid>;

// 2. The Handler (Business Logic)
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
{
    // For now, we simulate saving to a database since we haven't wired up EF Core yet.
    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Generate a new ID for our product
        var productId = Guid.NewGuid();

        // Instantiate our domain entity (this triggers our validation rules)
        var product = new Core.Entities.Product(
            productId,
            request.Name,
            request.Description,
            request.Price,
            request.StockQuantity
        );

        // TODO: Save to database using EF Core in Phase 3
        await Task.Delay(50, cancellationToken); // Simulating async I/O

        // Return the tracking ID of the newly created product
        return product.Id;
    }
}