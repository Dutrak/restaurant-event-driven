using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Restaurant.API.Modules.Menu.Application.Contracts;
using Restaurant.API.Modules.Menu.Infrastructure;

namespace Restaurant.API.Modules.Menu.Presentation;

[ApiController]
[Route("api/menu")]
public sealed class MenuController(MenuDbContext dbContext) : ControllerBase {
    [HttpGet("customer")]
    [ProducesResponseType<CustomerMenuResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<CustomerMenuResponse>> GetCustomerMenu(CancellationToken cancellationToken) {
        var categories = await dbContext.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .Where(c => c.Products.Any(p => p.IsAvailable))
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new CustomerCategoryResponse(
                c.Id,
                c.Name,
                c.DisplayOrder,
                c.Products
                    .Where(p => p.IsAvailable)
                    .OrderBy(p => p.Name)
                    .Select(p => new CustomerProductResponse(p.Id, p.Name, p.Description, p.Price))
                    .ToList()
            ))
            .ToListAsync(cancellationToken);

        return Ok(new CustomerMenuResponse(categories));
    }

    [HttpPatch("products/{productId:guid}/availability")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProductAvailability(
        Guid productId,
        [FromBody] UpdateProductAvailabilityRequest request,
        CancellationToken cancellationToken) {
        var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);

        if (product is null) {
            return NotFound();
        }

        product.SetAvailability(request.IsAvailable);
        await dbContext.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
