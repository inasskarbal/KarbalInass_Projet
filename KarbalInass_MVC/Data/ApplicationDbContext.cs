using Microsoft.EntityFrameworkCore;

namespace KarbalInass_MVC.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
}
