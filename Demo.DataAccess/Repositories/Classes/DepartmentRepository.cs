using Demo.DataAccess.Data.Contexts;
using Demo.DataAccess.Models.Departments;
using Demo.DataAccess.Repositories.Interfaces;

namespace Demo.DataAccess.Repositories.Classes
{
    public class DepartmentRepository(ApplicationDbContext _dbContext) :GenericRepository<Department>(_dbContext), IDepartmentRepository
    {
        //private readonly ApplicationDbContext _dbContext = Context;


        //CRUD Operations

        ////GetById
        //public Department? GetById(int id) => _dbContext.Departments.Find(id);


        //// GetAll
        //public IEnumerable<Department> GetAll(bool withTracking = false)
        //{
        //    if (withTracking)
        //        return _dbContext.Departments.ToList();
        //    else
        //        return _dbContext.Departments.AsNoTracking().ToList();
        //}

        ////Update
        //public int Update(Department department)
        //{
        //    _dbContext.Departments.Update(department);
        //    return _dbContext.SaveChanges();
        //}

        ////Insert
        //public int Add(Department department)
        //{
        //    _dbContext.Departments.Add(department);
        //    return _dbContext.SaveChanges();
        //}

        ////Delete -----> not complate 
        //public int Remove(Department department)
        //{
        //    _dbContext.Departments.Remove(department);
        //    return _dbContext.SaveChanges();
        //}

    }
}
