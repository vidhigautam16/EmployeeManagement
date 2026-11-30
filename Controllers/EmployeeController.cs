using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using EmployeeAPI.Models;

namespace EmployeeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private static readonly List<Employee> employees = new()
        {
            new Employee
            {
                Id = 1,
                Name = "Ananya",
                Department = "IT",
                Designation = "Developer",
                Salary = 123980
            },
            new Employee
            {
                Id = 2,
                Name = "Rahul",
                Department = "HR",
                Designation = "Manager",
                Salary = 85000
            }
        };
    }
}