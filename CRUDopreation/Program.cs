using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CRUDopreation.Data;
using CRUDopreation.Areas.Identity.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("CRUDopreationContextConnection");

// Correct DbContext registration
builder.Services.AddDbContext<CRUDopreationContext>(options =>
    options.UseSqlServer(connectionString));

// Correct Identity registration
builder.Services.AddDefaultIdentity<CRUDopreationUser>()
    .AddEntityFrameworkStores<CRUDopreationContext>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();