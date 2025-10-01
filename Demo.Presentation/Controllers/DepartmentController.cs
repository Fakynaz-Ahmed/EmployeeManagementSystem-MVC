using Demo.BusinessLogic.Dtos.Department;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.Presentation.ViewModels.DepartmentViewModels;
using Microsoft.AspNetCore.Mvc;
using System.CodeDom;

namespace Demo.Presentation.Controllers
{
    public class DepartmentController(IDepartmentServices _departmentServices , ILogger<DepartmentController> _logger , IWebHostEnvironment _environment) : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var departments = _departmentServices.GetAllDepartments();
            return View(departments);

        }

        #region Create Department
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(CreatedDepartmentDto departmentDto)
        {
            if(ModelState.IsValid) //server side validation
            {
                try
                {
                    var Result=_departmentServices.AddDepartment(departmentDto);
                    if (Result>0)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        //return RedirectToAction(nameof(Create));
                        ModelState.AddModelError(string.Empty, "Department can not Be Created");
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
                        //deployment
                        _logger.LogError(ex.Message);
                    }
                }
            }
            return View(departmentDto);
        }
        #endregion

        #region Detials of Department
        [HttpGet]
        public IActionResult Details(int? id)
        {
            if(!id.HasValue) return BadRequest(); //400
            var department=_departmentServices.GetDepartmentById(id.Value);
            if (department == null) return NotFound(); //404
            return View(department);
        }
        #endregion

        #region Edit Department

        //to get form with data to edit it
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if(!id.HasValue) return BadRequest(); //400
            var department = _departmentServices.GetDepartmentById(id.Value);
            if (department == null) return NotFound();//404
            var departmentEdit = new DepartmentEditViewModel()
            {
                Code = department.Code,
                Name = department.Name,
                Description = department.Description,
                CreatedOn = department.CreatedOn
            };
            return View(departmentEdit);
        }

        // to send data after updated 
        [HttpPost]
        public IActionResult Edit([FromRoute]int id , DepartmentEditViewModel departmentEditViewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var updatedDepartment = new UpdatedDepartmentDto()
                    {
                        Id = id,
                        Code = departmentEditViewModel.Code,
                        Name = departmentEditViewModel.Name,
                        Description = departmentEditViewModel.Description,
                        DateOfCreation = departmentEditViewModel.CreatedOn
                    };
                    int Result = _departmentServices.UpdateDepartment(updatedDepartment);
                    if (Result > 0)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Department is not updated");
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
                        return View("ErrorView" , ex);
                    }
                }
            }
            return View(departmentEditViewModel);
            


        }
        #endregion

        #region Delete Department
        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (!id.HasValue) return BadRequest();
            var department = _departmentServices.GetDepartmentById(id.Value);
            if (department is null) return NotFound();
            return View(department);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (id == 0) return BadRequest();//400
            try
            {
                bool deleted = _departmentServices.DeleteDepartment(id);
                if (deleted)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Department is not deleted");
                    return RedirectToAction(actionName: nameof(Delete), routeValues: new { id });
                }
            }
            catch (Exception ex)
            {
                if (_environment.IsDevelopment())
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    return RedirectToAction(nameof(Index));

                }
                else
                {
                    _logger.LogError(ex.Message);
                    return View("ErrorView", ex);
                }
            }
        }
        #endregion
    }
}
