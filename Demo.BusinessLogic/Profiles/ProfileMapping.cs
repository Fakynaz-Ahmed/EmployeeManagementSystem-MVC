using AutoMapper;
using Demo.BusinessLogic.Dtos.Employee;
using Demo.DataAccess.Models.Employees;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BusinessLogic.Profiles
{
    public class ProfileMapping:Profile
    {
        public ProfileMapping():base()
        {
            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest => dest.Gender, Options => Options.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.EmployeeType, options => options.MapFrom(src => src.EmployeeType.ToString()));
            //.ForMember(dest => dest.Name, options => options.MapFrom(src => src.Name))
            //.ForMember(dest => dest.Age, options => options.MapFrom(src => src.Age))
            //.ForMember(dest => dest.Salary, options => options.MapFrom(src => src.Salary))
            //.ForMember(dest => dest.IsActive, options => options.MapFrom(src => src.IsActive))
            //.ForMember(dest => dest.Email, options => options.MapFrom(src => src.Email));



            //CreateMap<List<Employee>, IEnumerable<EmployeeDto>>()
            //    .ConvertUsing((src, dest, context) => context.Mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeDto>>(src));


            //CreateMap<IEnumerable<Employee>, IEnumerable<EmployeeDto>>();
            //.ForMember(dest => dest.Gender, Options => Options.MapFrom(src => src.Gender))
            //.ForMember(dest => dest.EmployeeType, options => options.MapFrom(src => src.EmployeeType));


            CreateMap<Employee, EmployeeDetailsDto>()
                .ForMember(dest => dest.HiringDate, options => options.MapFrom(src => DateOnly.FromDateTime(src.HiringDate)))
                .ForMember(dest => dest.Gender, options => options.MapFrom(src => src.Gender))
                .ForMember(dest => dest.EmployeeType, options => options.MapFrom(src => src.EmployeeType));


            CreateMap<CreatedEmployeeDto, Employee>()
                .ForMember(dest => dest.HiringDate, options => options.MapFrom(src => src.HiringDate.ToDateTime(TimeOnly.MinValue)));

            CreateMap<UpdatedEmployeeDto, Employee>()
                .ForMember(dest => dest.HiringDate, options => options.MapFrom(src => src.HiringDate.ToDateTime(TimeOnly.MinValue)));
        }
    }
}
