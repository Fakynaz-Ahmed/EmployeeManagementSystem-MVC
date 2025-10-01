using Demo.BusinessLogic.Dtos.Employee;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Models.Employees;
using Demo.DataAccess.Models.Shared.Enums;
using Demo.Presentation.ViewModels.EmployeeViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    [Authorize]
    //[Authorize(Roles = "Admin")]
    public class EmployeeController(IEmployeeServices _employeeServices, IWebHostEnvironment _environment, ILogger<EmployeeController> _logger) : Controller
    {
        #region Index
        public IActionResult Index(string? EmployeeSearchName)
        {
            var employees = _employeeServices.GetAllEmployees(EmployeeSearchName);
            return View(employees);
        }
        #endregion

        #region Create Employee
        //[HttpGet]
        //public IActionResult Create() => View();

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(EmployeeViewModel employeeViewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var createdEmployeeDto = new CreatedEmployeeDto()
                    {
                        /// may exist ID here 
                        Name = employeeViewModel.Name,
                        Age = employeeViewModel.Age,
                        Address = employeeViewModel.Address,
                        Salary = employeeViewModel.Salary,
                        IsActive = employeeViewModel.IsActive,
                        Email = employeeViewModel.Email,
                        PhoneNumber = employeeViewModel.PhoneNumber,
                        HiringDate = employeeViewModel.HiringDate,
                        Gender = employeeViewModel.Gender,
                        EmployeeType = employeeViewModel.EmployeeType,
                        DepartmentId = employeeViewModel.DepartmentId
                    };

                    if (employeeViewModel.Image is not null)
                    {
                        createdEmployeeDto.Image = employeeViewModel.Image;
                    }

                    int result = _employeeServices.AddEmployee(createdEmployeeDto);
                    string Message;
                    if (result > 0)
                    {
                        Message = $"Department {employeeViewModel.Name} Is Created Successfully";
                    }
                    else
                    {
                        Message = $"Department {employeeViewModel.Name} Can Not Be Created";
                    }
                    TempData["Message"] = Message;
                    return RedirectToAction(nameof(Index));

                }
                catch (Exception ex)
                {
                    if (_environment.IsDevelopment())
                    {
                        ModelState.AddModelError(string.Empty, ex.Message);
                    }
                    else
                    {
                        _logger.LogError(ex.Message);
                        return View("ErrorView", ex);
                    }
                }
            }
            return View(employeeViewModel);
        }
        #endregion

        #region Details of Employee
        [HttpGet]
        public IActionResult Details(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var employee = _employeeServices.GetEmployeeById(id.Value);
            if (employee == null) return NotFound();
            return View(employee);
        }

        #endregion

        //problem in Edit -> department ID
        #region Edit Employee

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var employee = _employeeServices.GetEmployeeById(id.Value);
            if (employee == null) return NotFound();
            var employeeViewModel = new EmployeeViewModel()
            {
                Name = employee.Name,
                Address = employee.Address,
                Email = employee.Email,
                IsActive = employee.IsActive,
                PhoneNumber = employee.PhoneNumber,
                Salary = employee.Salary,
                Age = employee.Age,
                HiringDate = employee.HiringDate,
                Gender = Enum.Parse<Gender>(employee.Gender),
                EmployeeType = Enum.Parse<EmployeeType>(employee.EmployeeType),
                DepartmentId = employee.DepartmentId

            };
            return View(employeeViewModel);
        }

        [HttpPost]
        public IActionResult Edit([FromRoute] int? id, EmployeeViewModel employeeViewModel)
        {
            if (!id.HasValue) return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    var updatedEmployeeDto = new UpdatedEmployeeDto()
                    {
                        Id = id.Value, //Sure??
                        Name = employeeViewModel.Name,
                        Address = employeeViewModel.Address,
                        Email = employeeViewModel.Email,
                        IsActive = employeeViewModel.IsActive,
                        PhoneNumber = employeeViewModel.PhoneNumber,
                        Salary = employeeViewModel.Salary,
                        Age = employeeViewModel.Age,
                        HiringDate = employeeViewModel.HiringDate,
                        Gender = employeeViewModel.Gender,
                        EmployeeType = employeeViewModel.EmployeeType,
                        DepartmentId = employeeViewModel.DepartmentId
                    };
                    int result = _employeeServices.UpdateEmployee(updatedEmployeeDto);
                    if (result > 0)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Employee is not updated");
                    }
                }
                catch (Exception ex)
                {
                    if (_environment.IsDevelopment())
                    {
                        ModelState.AddModelError(String.Empty, ex.Message);
                    }
                    else
                    {
                        _logger.LogError(ex.Message);
                        return View("ErrorView", ex);
                    }
                }
            }
            return View(employeeViewModel);
        }
        #endregion

        #region Delete Employee
        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (id == 0) return BadRequest();
            try
            {
                bool isDeleted = _employeeServices.DeleteEmployee(id);
                if (isDeleted)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Employee is not deleted");
                }
            }
            catch (Exception ex)
            {
                if (_environment.IsDevelopment())
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
                else
                {
                    _logger.LogError(ex.Message);
                    return View("ErrorView", ex);
                }
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
