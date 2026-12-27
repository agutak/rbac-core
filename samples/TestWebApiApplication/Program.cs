using AHutak.Rbac.Core.Abstractions.Entities;
using AHutak.Rbac.Core.Abstractions.Entities.UserAggregate;
using AHutak.Rbac.Core.Abstractions.Services;
using AHutak.Rbac.Core.Persistence.EntityFramework;
using AHutak.Rbac.Core.Persistence.EntityFramework.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// RBAC ->
var dbConnectionString = builder.Configuration.GetConnectionString("RbacDb");

builder.Services.AddDbContext<RbacDbContext>(builder =>
    builder.UseSqlServer(
        dbConnectionString,
        options => options
            .EnableRetryOnFailure()
            .MigrationsAssembly(Assembly.GetExecutingAssembly().FullName)));

builder.Services.AddScoped<IRolesRepository<Role>, RolesRepository>();
builder.Services.AddScoped<ISessionsRepository<RbacSession>, RbacSessionsRepository>();
builder.Services.AddScoped<IPermissionsRepository<SimplePermission>, PermissionsRepository>();
builder.Services.AddScoped<IUsersRepository<User>, UsersRepository>();

builder.Services.AddScoped<IBaseAdministrativeService, AdministrativeService>();
builder.Services.AddScoped<IBaseReviewService, ReviewService>();
// <- RBAC

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/test", async (
    IBaseAdministrativeService administrativeService,
    IBaseReviewService reviewService,
    CancellationToken cancellationToken) =>
{
    var roleId = Guid.CreateVersion7();
    var userId = Guid.CreateVersion7();
    var permId = Guid.CreateVersion7();

    var role = Role.Create(roleId, "MyFirstRole", null);

    await administrativeService.AddRoleAsync(role, cancellationToken);

    //await administrativeService.DeassignUserAsync(userId, roleId, cancellationToken);

    //await administrativeService.RevokePermissionAsync(permId, roleId, cancellationToken);

    //await administrativeService.AssignUserAsync(userId, roleId, cancellationToken);

    await administrativeService.GrantPermissionAsync(permId, roleId, cancellationToken);

    //var result = await reviewService.GetAssignedRolesAsync(userId, cancellationToken);

    //var result = await reviewService.GetAssignedUsersAsync(roleId, cancellationToken);

    //var result = await reviewService.GetRolePermissionsAsync(roleId, cancellationToken);

    //var result = await reviewService.GetUserPermissionsAsync(userId, cancellationToken);

    //var result = await administrativeService.DeleteRoleAsync(roleId, cancellationToken);

    return true;//result;
})
.WithName("TestRoles");

await app.RunAsync();
