namespace Demo.BusinessLogic.Dtos.Department
{
    public class DepartmentDetailsDto
    {
        public int Id { get; set; } //pk
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int CreatedBy { get; set; }//user id 
        public DateOnly CreatedOn { get; set; }
        public int LastModifiedBy { get; set; }
        public DateOnly LastModifiedOn { get; set; }

    }
}
