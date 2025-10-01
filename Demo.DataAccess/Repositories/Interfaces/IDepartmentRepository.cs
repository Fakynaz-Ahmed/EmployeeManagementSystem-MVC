using Demo.DataAccess.Models.Departments;

namespace Demo.DataAccess.Repositories.Interfaces
{
    public interface IDepartmentRepository : IGenericRepository<Department>
    {
        //int Add(Department department);
        //IEnumerable<Department> GetAll(bool withTracking = false);
        //Department? GetById(int id);
        //int Remove(Department department);
        //int Update(Department department);
    }
}