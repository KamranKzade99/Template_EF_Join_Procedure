using System.Reflection;
using EF_Lesson8.Models;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EF_Lesson8.Contexts;

public class AppDbContext : DbContext
{
	public DbSet<Category> Categories { get; set; }
	public DbSet<Supplier> Suppliers { get; set; }
	public DbSet<Product> Products { get; set; }



	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		var configurationRoot = new ConfigurationBuilder()
		   .SetBasePath(Directory.GetCurrentDirectory())
		   .AddJsonFile("appsettings.json", true, true)
		   .Build();

		var conStr = configurationRoot.GetConnectionString("connStr");

		optionsBuilder
			.LogTo(Console.WriteLine, LogLevel.Information)
			.UseSqlServer(conStr);
	}
}
