using Demo.DataAccess.Models.Employees;
using Demo.DataAccess.Models.Shared.Enums;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DataAccess.Data.Configurations
{
    public class EmployeeConfigurations :BaseEntityConfigurations<Employee> ,IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(E => E.Name).HasColumnType("varchar(50)");
            builder.Property(E => E.Address).HasColumnType("varchar(150)");
            builder.Property(E => E.Salary).HasColumnType("decimal(10,2)");
            builder.Property(E => E.Gender)
                   .HasConversion(Gender => Gender.ToString(), GenderString =>(Gender) Enum.Parse(typeof(Gender) , GenderString ));
            builder.Property(E => E.EmployeeType)
                   .HasConversion(EmployeeType => EmployeeType.ToString(), EmpString => (EmployeeType)Enum.Parse(typeof(EmployeeType), EmpString));


            base.Configure(builder);
        }
    }
}
