using Demo.BusinessLogic.Dtos.Department;

namespace Demo.BusinessLogic.Services.Interfaces
{
    public interface IDepartmentServices
    {
        int AddDepartment(CreatedDepartmentDto CreatedDepartmentDto);
        bool DeleteDepartment(int Id);
        IEnumerable<DepartmentDto> GetAllDepartments();
        DepartmentDetailsDto? GetDepartmentById(int Id);
        int UpdateDepartment(UpdatedDepartmentDto updatedDepartment);
    }
}