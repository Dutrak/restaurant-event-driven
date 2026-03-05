namespace Restaurant.API.Modules.Menu.Application.Contracts;

public sealed record CustomerMenuResponse(IReadOnlyCollection<CustomerCategoryResponse> Categories);

public sealed record CustomerCategoryResponse(Guid Id, string Name, int DisplayOrder, IReadOnlyCollection<CustomerProductResponse> Products);

public sealed record CustomerProductResponse(Guid Id, string Name, string Description, decimal Price);

public sealed record UpdateProductAvailabilityRequest(bool IsAvailable);
