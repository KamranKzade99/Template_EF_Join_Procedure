using EF_Lesson8.Models.Base;

namespace EF_Lesson8.Models;

public class Supplier : BaseEntity
{
	public string CompanyName { get; set; } = null!;
	public string? Address { get; set; }
	public string? Phone { get; set; }
}
