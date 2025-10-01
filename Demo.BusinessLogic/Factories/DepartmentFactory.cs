using Demo.BusinessLogic.Dtos.Department;
using Demo.DataAccess.Models.Departments;


namespace Demo.BusinessLogic.Factories
{
    static class DepartmentFactory
    {
        public static DepartmentDto ToDepartmentDto(this Department department)
        {
            var departmentDto = new DepartmentDto()
            {
                DeptId = department.Id,
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
                DateOfCreation = DateOnly.FromDateTime(department.CreatedOn)
            };
            return departmentDto;
        }

        public static DepartmentDetailsDto ToDepartmentDetailsDto(this Department department) {
            return new DepartmentDetailsDto()
            {
                Id = department.Id,
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
                CreatedBy = department.CreatedBy,
                CreatedOn = DateOnly.FromDateTime(department.CreatedOn),
                LastModifiedBy = department.LastModifiedBy,
                LastModifiedOn=DateOnly.FromDateTime(department.LastModifiedOn)

            };
          
        }

        public static Department ToEntity(this CreatedDepartmentDto CreatedDepartmentDto) {
            return new Department()
            {
                Name = CreatedDepartmentDto.Name,
                Code = CreatedDepartmentDto.Code,
                Description = CreatedDepartmentDto.Description,
                CreatedOn = CreatedDepartmentDto.DateOfCreation.ToDateTime(new TimeOnly())

            };
        }
        public static Department ToEntity(this UpdatedDepartmentDto updatedDepartmentDto)
        {
            return new Department()
            {
                Id = updatedDepartmentDto.Id,
                Name = updatedDepartmentDto.Name,
                Code = updatedDepartmentDto.Code,
                Description = updatedDepartmentDto.Description,
                CreatedOn = updatedDepartmentDto.DateOfCreation.ToDateTime(new TimeOnly())

            };
        }
    }
}
