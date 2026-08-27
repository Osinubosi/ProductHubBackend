using ProductHub.Application.Abstractions.Products;
using System.Linq;
using ProductHub.Contracts.Common;
using ProductHub.Contracts.Products;
using ProductHub.Application.Features.Products;
using MediatR;
using ProductHub.Application.Features.Products.Queries;
using Microsoft.AspNetCore.Mvc;

namespace ProductHub.Api.Endpoints
{
    public static class ProductEndpoints
    {
        public static IEndpointRouteBuilder MapProductEndpoints(
        this IEndpointRouteBuilder endpoints)
        {
            var group = endpoints
                .MapGroup("/api/products")
                .WithTags("Products");

            group.MapPost(
                    "/",
                    CreateAsync)
                .RequireAuthorization()
                .WithName("CreateProduct")
                .Produces<ApiResponse<ProductResponse>>(
                    StatusCodes.Status201Created)
                .Produces<ApiResponse<object>>(
                    StatusCodes.Status400BadRequest)
                .Produces<ApiResponse<object>>(
                    StatusCodes.Status401Unauthorized);

            group.MapGet(
                "/",
                GetAllAsync)
            .WithName("GetProducts")
            .Produces<
                ApiResponse<PaginationResponse<ProductResponse>>>(
                    StatusCodes.Status200OK)
            .Produces<ApiResponse<object>>(
                StatusCodes.Status401Unauthorized);

            group.MapGet(
                    "/{id:guid}",
                    GetByIdAsync)
                .WithName("GetProductById")
                .Produces<ApiResponse<ProductResponse>>(StatusCodes.Status200OK)
                .Produces<ApiResponse<object>>(StatusCodes.Status404NotFound);

            group.MapPut(
                    "/{id:guid}",
                    UpdateAsync)
                .RequireAuthorization()
                .WithName("UpdateProduct")
                .Produces<ApiResponse<ProductResponse>>(StatusCodes.Status200OK)
                .Produces<ApiResponse<object>>(StatusCodes.Status400BadRequest)
                .Produces<ApiResponse<object>>(StatusCodes.Status404NotFound)
                .Produces<ApiResponse<object>>(StatusCodes.Status409Conflict);

            return endpoints;
        }

        private static async Task<IResult> CreateAsync(
            CreateProductRequest request,
            ISender seeder,
            CancellationToken cancellationToken)
        {
            // Map incoming CreateProductRequest (which has a default Quantity) to ProductCommand
            var command = new ProductCommand(
                Name: request.Name,
                Description: request.Description,
                Colour: request.Colour,
                Price: request.Price,
                Quantity: request.Quantity);

            var result = await seeder.Send(command, cancellationToken);

            if (result.Code == ResponseCodes.Conflict)
            {
                var response = ApiResponse<string>.Failure(
                    ResponseCodes.Conflict,
                    result.Error.Description ?? $"Product with {request.Name} already exist",
                    new[]
                    {
                        new ApiError(
                            "PRODUCT_ALREADY_EXISTS",
                           $"Product with {request.Name} already exist")
                    });
                return Results.Json(
                    response,
                    statusCode: StatusCodes.Status409Conflict);
            }

            if (result.Code == ResponseCodes.ValidationError)
            {
                var response = ApiResponse<string>.Failure(
                    ResponseCodes.ValidationError,
                    result.Error.Description ?? "Validation error occurred.",
                    new[]
                    {
                        new ApiError(
                            "VALIDATION_ERROR",
                            "Validation error occurred.")
                    });
                return Results.Json(
                    response,
                    statusCode: StatusCodes.Status400BadRequest);
            }

            if (result.Code == ResponseCodes.InternalServerError)
            {
                var response = ApiResponse<string>.Failure(
                    ResponseCodes.InternalServerError,
                    result.Error.Description ?? "An unexpected error occurred.",
                    new[]
                    {
                        new ApiError(
                            "INTERNAL_SERVER_ERROR",
                            "An unexpected error occurred.")
                    });
                return Results.Json(
                    response,
                    statusCode: StatusCodes.Status500InternalServerError);
            }



            var successResponse = ApiResponse<ProductResponse>.Success(result.Value);
            return Results.Json(successResponse, statusCode: StatusCodes.Status201Created);
        }

        private static async Task<IResult> GetAllAsync(
           [FromQuery] string? colour,
           [FromQuery] int? pageNumber,
          [FromQuery] int? pageSize,
            ISender sender,
            CancellationToken cancellationToken)
        {
            // If pagination parameters are supplied, use paged endpoint
            if (pageNumber.HasValue && pageSize.HasValue)
            {
                var pn = pageNumber.Value;
                var ps = pageSize.Value;

                if (pn < 1)
                {
                    return Results.BadRequest(ApiResponse<object>.Failure(ResponseCodes.ValidationError, "Invalid page number."));
                }

                if (ps < 1 || ps > 100)
                {
                    return Results.BadRequest(ApiResponse<object>.Failure(ResponseCodes.ValidationError, "Invalid page size."));
                }
                 var paginationRequest = new GetProductsQuery(
                    Colour: colour,
                    PageNumber: pn,
                    PageSize: ps);
                var paged = await sender.Send(
                    paginationRequest,
                    cancellationToken);

                return Results.Ok(ApiResponse<PaginationResponse<ProductResponse>>.Success(paged.Value, "Products retrieved successfully"));
            }

            // If no pagination parameters are supplied, use non-paged endpoint
            var pageRequest = new GetProductsQuery(
                Colour: colour,
                PageNumber: 1,
                PageSize: 10);

            var products = await sender.Send(
                pageRequest,
                cancellationToken);

            // Wrap non-paged response in a pagination response for compatibility
           

            return Results.Ok(ApiResponse<PaginationResponse<ProductResponse>>.Success(products.Value, "Products retrieved successfully"));
        }

        private static async Task<IResult> GetByIdAsync(
            Guid id,
            ISender sender,
            CancellationToken cancellationToken)
        {
            var query = new GetProductByIdQuery(id);
            var product = await sender.Send(query, cancellationToken);

            if (product is null)
            {
                var response = ApiResponse<ProductResponse>.Failure(
                    ResponseCodes.NotFound,
                    "Product not found.");

                return Results.Json(response, statusCode: StatusCodes.Status404NotFound);
            }

            var success = ApiResponse<ProductResponse>.Success(product.Value, "Product retrieved successfully");
            return Results.Json(success, statusCode: StatusCodes.Status200OK);
        }

        private static async Task<IResult> UpdateAsync(
            Guid id,
            UpdateProductRequest request,
            ISender sender,
            CancellationToken cancellationToken)
        {
            var command = new ProductUpdateCommand(
                Id: id,
                Name: request.Name,
                Description: request.Description,
                Colour: request.Colour,
                Price: request.Price,
                Quantity: request.Quantity);

            var result = await sender.Send(command, cancellationToken);

            if (result.Code == ResponseCodes.Conflict)
            {
                var response = ApiResponse<string>.Failure(
                    ResponseCodes.Conflict,
                    result.Error.Description ?? "A product with the same name already exists.",
                    new[] { new ApiError("PRODUCT_ALREADY_EXISTS", "A product with the same name already exists.") });

                return Results.Json(response, statusCode: StatusCodes.Status409Conflict);
            }

            if (result.Code == ResponseCodes.ValidationError)
            {
                var response = ApiResponse<string>.Failure(
                    ResponseCodes.ValidationError,
                    result.Error.Description ?? "Validation error occurred.",
                    new[] { new ApiError("VALIDATION_ERROR", "Validation error occurred.") });

                return Results.Json(response, statusCode: StatusCodes.Status400BadRequest);
            }

            if (result.Code == ResponseCodes.NotFound)
            {
                var response = ApiResponse<string>.Failure(
                    ResponseCodes.NotFound,
                    result.Error.Description ?? "Product not found.");

                return Results.Json(response, statusCode: StatusCodes.Status404NotFound);
            }

            var success = ApiResponse<ProductResponse>.Success(result.Value!, "Product updated successfully", ResponseCodes.Success);
            return Results.Json(success, statusCode: StatusCodes.Status200OK);
        }
    }
}
