using AuctionHouse.Data;
using AuctionHouse.DTOs;
using AuctionHouse.Interfaces;
using AuctionHouse.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AuctionHouseDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IAppUnitOfWork, AppUnitOfWork>();
builder.Services.AddScoped<IPortalUserService, PortalUserService>();
builder.Services.AddScoped<IAssetService, AssetService>();
builder.Services.AddScoped<IAuctionService, AuctionService>();
builder.Services.AddScoped<IWalletService, WalletService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AuctionHouseDbContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

// PortalUser Endpoints
app.MapPost("/api/users/register", async (RegisterDto registerDto, IPortalUserService userService) =>
{
    var result = await userService.RegisterAsync(registerDto);
    return result != null ? Results.Ok(result) : Results.BadRequest("Registration failed");
});

app.MapPost("/api/users/login", async (LoginDto loginDto, IPortalUserService userService) =>
{
    var token = await userService.LoginAsync(loginDto);
    return token != null ? Results.Ok(new { Token = token }) : Results.Unauthorized();
});

app.MapGet("/api/users/{id}", async (int id, IPortalUserService userService) =>
{
    var user = await userService.GetUserByIdAsync(id);
    return user != null ? Results.Ok(user) : Results.NotFound();
}).RequireAuthorization();

// Asset Endpoints
app.MapPost("/api/assets", async (CreateAssetDto createAssetDto, HttpContext context, IAssetService assetService) =>
{
    var userId = int.Parse(context.User.FindFirst("sub")?.Value ?? "0");
    var result = await assetService.CreateAssetAsync(userId, createAssetDto);
    return result != null ? Results.Created($"/api/assets/{result.Id}", result) : Results.BadRequest();
}).RequireAuthorization();

app.MapGet("/api/assets/{id}", async (int id, IAssetService assetService) =>
{
    var asset = await assetService.GetAssetByIdAsync(id);
    return asset != null ? Results.Ok(asset) : Results.NotFound();
}).RequireAuthorization();

app.MapGet("/api/assets", async (HttpContext context, IAssetService assetService) =>
{
    var userId = int.Parse(context.User.FindFirst("sub")?.Value ?? "0");
    var assets = await assetService.GetAssetsByOwnerAsync(userId);
    return Results.Ok(assets);
}).RequireAuthorization();

app.MapPut("/api/assets/{id}", async (int id, CreateAssetDto updateAssetDto, IAssetService assetService) =>
{
    var success = await assetService.UpdateAssetAsync(id, updateAssetDto);
    return success ? Results.NoContent() : Results.BadRequest();
}).RequireAuthorization();

app.MapDelete("/api/assets/{id}", async (int id, IAssetService assetService) =>
{
    var success = await assetService.DeleteAssetAsync(id);
    return success ? Results.NoContent() : Results.BadRequest();
}).RequireAuthorization();

// Auction Endpoints
app.MapPost("/api/auctions", async (CreateAuctionDto createAuctionDto, IAuctionService auctionService) =>
{
    var result = await auctionService.CreateAuctionAsync(createAuctionDto);
    return result != null ? Results.Created($"/api/auctions/{result.Id}", result) : Results.BadRequest();
}).RequireAuthorization();

app.MapGet("/api/auctions/{id}", async (int id, IAuctionService auctionService) =>
{
    var auction = await auctionService.GetAuctionByIdAsync(id);
    return auction != null ? Results.Ok(auction) : Results.NotFound();
}).RequireAuthorization();

app.MapGet("/api/auctions/active", async (IAuctionService auctionService) =>
{
    var auctions = await auctionService.GetActiveAuctionsAsync();
    return Results.Ok(auctions);
}).RequireAuthorization();

app.MapPost("/api/auctions/{auctionId}/bid", async (int auctionId, PlaceBidDto placeBidDto, HttpContext context, IAuctionService auctionService) =>
{
    var userId = int.Parse(context.User.FindFirst("sub")?.Value ?? "0");
    placeBidDto.AuctionId = auctionId;
    var success = await auctionService.PlaceBidAsync(userId, placeBidDto);
    return success ? Results.Ok() : Results.BadRequest();
}).RequireAuthorization();

app.MapPost("/api/auctions/{auctionId}/close", async (int auctionId, IAuctionService auctionService) =>
{
    var success = await auctionService.CloseAuctionAsync(auctionId);
    return success ? Results.Ok() : Results.BadRequest();
}).RequireAuthorization();

// Wallet Endpoints
app.MapGet("/api/wallet", async (HttpContext context, IWalletService walletService) =>
{
    var userId = int.Parse(context.User.FindFirst("sub")?.Value ?? "0");
    var wallet = await walletService.GetWalletByUserIdAsync(userId);
    return wallet != null ? Results.Ok(wallet) : Results.NotFound();
}).RequireAuthorization();

app.MapPost("/api/wallet/deposit", async (decimal amount, HttpContext context, IWalletService walletService) =>
{
    var userId = int.Parse(context.User.FindFirst("sub")?.Value ?? "0");
    var success = await walletService.DepositAsync(userId, amount);
    return success ? Results.Ok() : Results.BadRequest();
}).RequireAuthorization();

app.MapPost("/api/wallet/withdraw", async (decimal amount, HttpContext context, IWalletService walletService) =>
{
    var userId = int.Parse(context.User.FindFirst("sub")?.Value ?? "0");
    var success = await walletService.WithdrawAsync(userId, amount);
    return success ? Results.Ok() : Results.BadRequest();
}).RequireAuthorization();

app.Run();
