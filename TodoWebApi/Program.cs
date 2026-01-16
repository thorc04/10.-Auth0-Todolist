using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = $"https://{builder.Configuration["Auth0:Domain"]}";
        options.Audience = builder.Configuration["Auth0:Audience"];
        options.TokenValidationParameters = new TokenValidationParameters
        {
            NameClaimType = "name"
        };
    });
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("ReadPolicy", p => p.RequireAuthenticatedUser().RequireClaim("permissions", "todo:read"));
    o.AddPolicy("WritePolicy", p => p.RequireAuthenticatedUser().RequireClaim("permissions", "todo:write"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

var todoItems = new List<TodoItem>
{
    new() { Id = 1, Title = "Charge at 80%", IsComplete = false },
    new() { Id = 2, Title = "Wash the car", IsComplete = true }
};

app.MapGet("/", () => "TodoWebApi").AllowAnonymous();

app.MapGet("/todoitems", () => todoItems)
    .RequireAuthorization("ReadPolicy");

app.MapGet("/todoitems/{id:int}", (int id) =>
{
    var item = todoItems.FirstOrDefault(t => t.Id == id);
    return item is null ? Results.NotFound() : Results.Ok(item);
}).RequireAuthorization("ReadPolicy");

app.MapPost("/todoitems", (TodoItem item) =>
{
    var nextId = todoItems.Count == 0 ? 1 : todoItems.Max(t => t.Id) + 1;
    item.Id = nextId;
    todoItems.Add(item);
    return Results.Created($"/todoitems/{item.Id}", item);
}).RequireAuthorization("WritePolicy");

app.MapPut("/todoitems/{id:int}", (int id, TodoItem update) =>
{
    var item = todoItems.FirstOrDefault(t => t.Id == id);
    if (item is null)
    {
        return Results.NotFound();
    }

    item.Title = update.Title;
    item.IsComplete = update.IsComplete;
    return Results.NoContent();
}).RequireAuthorization("WritePolicy");

app.MapDelete("/todoitems/{id:int}", (int id) =>
{
    var item = todoItems.FirstOrDefault(t => t.Id == id);
    if (item is null)
    {
        return Results.NotFound();
    }

    todoItems.Remove(item);
    return Results.NoContent();
}).RequireAuthorization("WritePolicy");

app.Run();

public class TodoItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsComplete { get; set; }
}
