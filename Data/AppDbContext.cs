using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;
using USER_CRUD_ONLY.Models;

namespace USER_CRUD_ONLY.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<User>Users {get; set;}

}