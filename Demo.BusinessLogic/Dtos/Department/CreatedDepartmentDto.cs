using System.ComponentModel.DataAnnotations;

namespace Demo.BusinessLogic.Dtos.Department
{
    public class CreatedDepartmentDto
    {
        [Required(ErrorMessage = "Name Is Required!!!")]
        public string Name { get; set; } = string.Empty;
        [Required]
        [Range(100, int.MaxValue)]
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateOnly DateOfCreation { get; set; }
    }
}
