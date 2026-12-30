using Alibite.Api.Foods.Entities;
using Microsoft.EntityFrameworkCore;

namespace Alibite.Api.Data;

public class AlibiteDbContext(DbContextOptions<AlibiteDbContext> options) : DbContext(options)
{
    public DbSet<Food> Foods { get; set; }
}