using Demo.BusinessLogic.Dtos.Department;
using Demo.BusinessLogic.Factories;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Models;
using Demo.DataAccess.Repositories.Interfaces;
using Demo.DataAccess.UnitOfWork;
using System.Reflection.Metadata.Ecma335;


namespace Demo.BusinessLogic.Services.Classes
{
    public class DepartmentServices(IUnitOfWork _unitOfWork) : IDepartmentServices
    {
        //private readonly IDepartmentRepository departmentRepository = departmentRepository;


        //Get All Departments
        public IEnumerable<DepartmentDto> GetAllDepartments()
        {
            return _unitOfWork.DepartmentRepository.GetAll().Select(D => D.ToDepartmentDto());

        }

        //Get Department by ID
        public DepartmentDetailsDto? GetDepartmentById(int id)
        {
            var department = _unitOfWork.DepartmentRepository.GetById(id);
            return department is null ? null : department.ToDepartmentDetailsDto();
        }

        //Add
        public int AddDepartment(CreatedDepartmentDto CreatedDepartmentDto)
        {
            _unitOfWork.DepartmentRepository.Add(CreatedDepartmentDto.ToEntity());
            return _unitOfWork.SaveChanges();
        }


        //Update 
        public int UpdateDepartment(UpdatedDepartmentDto updatedDepartment)
        {
             _unitOfWork.DepartmentRepository.Update(updatedDepartment.ToEntity());
            return _unitOfWork.SaveChanges();
        }


        //Delete
        public bool DeleteDepartment(int Id)
        {
            var getDeptById = _unitOfWork.DepartmentRepository.GetById(Id);
            if (getDeptById is null) return false;
            else
            {
                _unitOfWork.DepartmentRepository.Remove(getDeptById);
                return _unitOfWork.SaveChanges() > 0 ? true : false;

            }
        }
    }
}
