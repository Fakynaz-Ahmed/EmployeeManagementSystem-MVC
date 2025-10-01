using Demo.BusinessLogic.Dtos.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.Services.Interfaces
{
    public interface IEmployeeServices
    {
        //IEnumerable<EmployeeDto> GetAllEmployees();
        IEnumerable<EmployeeDto> GetAllEmployees(string? EmployeeSearchName);

        EmployeeDetailsDto? GetEmployeeById(int Id); 
        int AddEmployee(CreatedEmployeeDto createdEmployeeDto);
        int UpdateEmployee(UpdatedEmployeeDto updatedEmployeeDto);
        bool DeleteEmployee(int Id);
    }
}
