using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generics
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Employee<PermanantEmployee> pEmployee= new Employee<PermanantEmployee>( new PermanantEmployee() { id=1,name="ABC" });
            var employee =  pEmployee.GetEmployeeById(1);
            pEmployee.SaveEmployee(new PermanantEmployee() { id = 2, name = "DEF" });
            Console.WriteLine(employee.name);
        }
        public class Employee<T> where T : class
        {
            public int id;
            public T employee;
            List<T> employeesList = new List<T>();

            public Employee(T employee)
            {
                employeesList.Add(employee);
            }

            public T GetEmployeeById(int id)
            {
                return employeesList.FirstOrDefault();
            }

            public List<T> GetAllEmployee()
            {
                return employeesList;
            }

            public void SaveEmployee(T employee)
            {
                employeesList.Add(employee);
            }
        }

        public class PermanantEmployee
        {
            public int id;
            public string name;
            public string badgecolor = "blue";
        }

        public class ContractEmployee
        {
            public int id;
            public string name;
            public string badgecolor ="red";
        }
    }
}
