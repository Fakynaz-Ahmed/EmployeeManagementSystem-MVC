using AutoMapper;
using Demo.BusinessLogic.Dtos.Employee;
using Demo.BusinessLogic.Services.AttachmentService;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Models.Employees;
using Demo.DataAccess.Repositories.Interfaces;
using Demo.DataAccess.UnitOfWork;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.Services.Classes
{
    public class EmployeeServices(IUnitOfWork _unitOfWork, IMapper _mapper , IAttachmentService _attachmentService) : IEmployeeServices
    {

        public IEnumerable<EmployeeDto> GetAllEmployees(string? EmployeeSearchName)
        {
            IEnumerable<Employee> employees;
            if (string.IsNullOrWhiteSpace(EmployeeSearchName))
                employees = _unitOfWork.EmployeeRepository.GetAll();

            else
                employees = _unitOfWork.EmployeeRepository.GetAll(E => E.Name.ToLower().Contains(EmployeeSearchName.ToLower()));

            var employeesDto = employees.Select(E => new EmployeeDto
            {
                Name = E.Name,
                Age = E.Age,
                IsActive = E.IsActive,
                Salary = E.Salary,
                Gender = E.Gender.ToString(),
                EmployeeType = E.EmployeeType.ToString(),
                Id = E.Id,
                Email = E.Email,
                Department = E.Department != null ? E.Department.Name : null
            });
            return employeesDto;

            //return _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeDto>>(employees);

        }

        //public IEnumerable<EmployeeDto> GetAllEmployees()
        //{
        //    var employeesDto = _employeeRepository.GetAll(E => new EmployeeDto()
        //    {
        //        Id = E.Id,
        //        Name = E.Name,
        //        Salary = E.Salary,
        //        Age = E.Age,
        //    }).Where(E => E.Age>25); //perform in Application
        //    return employeesDto;
        //}


        public EmployeeDetailsDto? GetEmployeeById(int Id)
        {
            var employee = _unitOfWork.EmployeeRepository.GetById(Id);
            var employeeDetailsDto = new EmployeeDetailsDto()
            {
                Id = Id,
                Name = employee.Name,
                Age = employee.Age,
                IsActive = employee.IsActive,
                Salary = employee.Salary,
                Email = employee.Email,
                Address = employee.Address,
                PhoneNumber = employee.PhoneNumber,
                Gender = employee.Gender.ToString(),
                EmployeeType = employee.EmployeeType.ToString(),
                HiringDate = DateOnly.FromDateTime(employee.HiringDate),
                CreatedBy = employee.CreatedBy,
                CreatedOn = employee.CreatedOn,
                LastModifiedBy = employee.LastModifiedBy,
                LastModifiedOn = employee.LastModifiedOn,
                Department = employee.Department != null ? employee.Department.Name : null,
                DepartmentId = employee.DepartmentId,
                ImageName = employee.ImageName
            };
            //return employee is null ? null : _mapper.Map<Employee, EmployeeDetailsDto>(employee);

            return employeeDetailsDto;
        }

        public int AddEmployee(CreatedEmployeeDto createdEmployeeDto)
        {
            //var employee = _mapper.Map<CreatedEmployeeDto , Employee>(createdEmployeeDto);
            var employee = new Employee()
            {
                Name = createdEmployeeDto.Name,
                Age = createdEmployeeDto.Age,
                IsActive = createdEmployeeDto.IsActive,
                Address = createdEmployeeDto.Address,
                Salary = createdEmployeeDto.Salary,
                Email = createdEmployeeDto.Email,
                Gender = createdEmployeeDto.Gender,
                EmployeeType = createdEmployeeDto.EmployeeType,
                HiringDate = createdEmployeeDto.HiringDate.ToDateTime(TimeOnly.MinValue),
                DepartmentId= createdEmployeeDto.DepartmentId

            };
            if(createdEmployeeDto.Image is not null)
            {
                employee.ImageName = _attachmentService.Upload(createdEmployeeDto.Image, "Images");
            }
            _unitOfWork.EmployeeRepository.Add(employee);
            return _unitOfWork.SaveChanges();
        }

        public bool DeleteEmployee(int Id)
        {
            var getEmpById = _unitOfWork.EmployeeRepository.GetById(Id);
            if (getEmpById is null) return false;
            _unitOfWork.EmployeeRepository.Remove(getEmpById); // remove locally
            return _unitOfWork.SaveChanges() > 0 ? true : false;
        }

        public int UpdateEmployee(UpdatedEmployeeDto updatedEmployeeDto)
        {
            //var employee = _mapper.Map<UpdatedEmployeeDto, Employee>(updatedEmployeeDto);
            var employee = new Employee()
            {
                Id = updatedEmployeeDto.Id,
                Name = updatedEmployeeDto.Name,
                Age = updatedEmployeeDto.Age,
                IsActive = updatedEmployeeDto.IsActive,
                Address = updatedEmployeeDto.Address,
                Salary = updatedEmployeeDto.Salary,
                Email = updatedEmployeeDto.Email,
                PhoneNumber = updatedEmployeeDto.PhoneNumber,
                HiringDate = updatedEmployeeDto.HiringDate.ToDateTime(TimeOnly.MinValue),
                Gender = updatedEmployeeDto.Gender,
                EmployeeType = updatedEmployeeDto.EmployeeType,
                DepartmentId= updatedEmployeeDto.DepartmentId
            };
            _unitOfWork.EmployeeRepository.Update(employee); //update locally
            return _unitOfWork.SaveChanges();
        }


    }
}
