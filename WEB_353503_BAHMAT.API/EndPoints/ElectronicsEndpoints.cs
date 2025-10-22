using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
using WEB_353503_BAHMAT.API.Data;
using WEB_353503_BAHMAT.Domain.Entities;
namespace WEB_353503_BAHMAT.API.EndPoints;

public static class ElectronicsEndpoints
{
    public static void MapElectronicsEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Electronics").WithTags(nameof(Electronics));

        group.MapGet("/", async (AppDbContext db) =>
        {
            return await db.Electronics.ToListAsync();
        })
        .WithName("GetAllElectronics")
        .WithOpenApi();

        group.MapGet("/{id}", async Task<Results<Ok<Electronics>, NotFound>> (int id, AppDbContext db) =>
        {
            return await db.Electronics.AsNoTracking()
                .FirstOrDefaultAsync(model => model.Id == id)
                is Electronics model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetElectronicsById")
        .WithOpenApi();

        group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (int id, Electronics electronics, AppDbContext db) =>
        {
            var affected = await db.Electronics
                .Where(model => model.Id == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(m => m.Id, electronics.Id)
                    .SetProperty(m => m.Name, electronics.Name)
                    .SetProperty(m => m.Description, electronics.Description)
                    .SetProperty(m => m.CategoryId, electronics.CategoryId)
                    .SetProperty(m => m.Price, electronics.Price)
                    .SetProperty(m => m.ImagePath, electronics.ImagePath)
                    .SetProperty(m => m.ImageMimeType, electronics.ImageMimeType)
                    );
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdateElectronics")
        .WithOpenApi();

        group.MapPost("/", async (Electronics electronics, AppDbContext db) =>
        {
            db.Electronics.Add(electronics);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/Electronics/{electronics.Id}",electronics);
        })
        .WithName("CreateElectronics")
        .WithOpenApi();

        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int id, AppDbContext db) =>
        {
            var affected = await db.Electronics
                .Where(model => model.Id == id)
                .ExecuteDeleteAsync();
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeleteElectronics")
        .WithOpenApi();
    }
}
