using EF_Lesson8.Models.Base;

namespace EF_Lesson8.Models;

public class Category : BaseEntity
{
	public string Name { get; set; } = null!;
	public string? Description { get; set; }
}
