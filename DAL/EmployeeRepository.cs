using EmployeeManagement.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmployeeManagement.DAL
{
    public class EmployeeRepository
    {
        private readonly DbHelper _dbHelper;

        public EmployeeRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public List<Employee> GetAllEmployees()
        {
            List<Employee> employees = new List<Employee>();

            using (SqlConnection con = _dbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("GetAllEmployees", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Employee employee = new Employee
                    {
                        EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                        EmployeeName = reader["EmployeeName"].ToString(),
                        DOB = Convert.ToDateTime(reader["DOB"]),
                        Age = Convert.ToInt32(reader["Age"]),
                        IsActive = Convert.ToBoolean(reader["IsActive"]),
                        Department = reader["Department"].ToString(),
                        Mobile = reader["Mobile"].ToString(),
                        Salary = Convert.ToDecimal(reader["Salary"]),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                    };

                    employees.Add(employee);
                }

                con.Close();
            }

            return employees;
        }
        public void InsertEmployee(Employee employee)
        {
            using (SqlConnection con = _dbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("InsertEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EmployeeName", employee.EmployeeName);
                cmd.Parameters.AddWithValue("@DOB", employee.DOB);
                cmd.Parameters.AddWithValue("@Age", employee.Age);
                cmd.Parameters.AddWithValue("@IsActive", employee.IsActive);
                cmd.Parameters.AddWithValue("@Department", employee.Department);
                cmd.Parameters.AddWithValue("@Mobile", employee.Mobile);
                cmd.Parameters.AddWithValue("@Salary", employee.Salary);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
        public Employee GetEmployeeById(int id)
        {
            Employee employee = null;

            using (SqlConnection con = _dbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("GetEmployeeById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    employee = new Employee
                    {
                        EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                        EmployeeName = reader["EmployeeName"].ToString(),
                        DOB = Convert.ToDateTime(reader["DOB"]),
                        Age = Convert.ToInt32(reader["Age"]),
                        IsActive = Convert.ToBoolean(reader["IsActive"]),
                        Department = reader["Department"].ToString(),
                        Mobile = reader["Mobile"].ToString(),
                        Salary = Convert.ToDecimal(reader["Salary"]),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                    };
                }

                con.Close();
            }

            return employee;
        }
        public void UpdateEmployee(Employee employee)
        {
            using (SqlConnection con = _dbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("UpdateEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
                cmd.Parameters.AddWithValue("@EmployeeName", employee.EmployeeName);
                cmd.Parameters.AddWithValue("@DOB", employee.DOB);
                cmd.Parameters.AddWithValue("@Age", employee.Age);
                cmd.Parameters.AddWithValue("@IsActive", employee.IsActive);
                cmd.Parameters.AddWithValue("@Department", employee.Department);
                cmd.Parameters.AddWithValue("@Mobile", employee.Mobile);
                cmd.Parameters.AddWithValue("@Salary", employee.Salary);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
        public void DeleteEmployee(int id)
        {
            using (SqlConnection con = _dbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("DeleteEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EmployeeId", id);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
        public List<Employee> SearchEmployees(string searchText)
        {
            List<Employee> employees = new List<Employee>();

            using (SqlConnection con = _dbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SearchEmployees", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@SearchText", searchText);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    employees.Add(new Employee
                    {
                        EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                        EmployeeName = reader["EmployeeName"].ToString(),
                        DOB = Convert.ToDateTime(reader["DOB"]),
                        Age = Convert.ToInt32(reader["Age"]),
                        IsActive = Convert.ToBoolean(reader["IsActive"]),
                        Department = reader["Department"].ToString(),
                        Mobile = reader["Mobile"].ToString(),
                        Salary = Convert.ToDecimal(reader["Salary"]),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                    });
                }

                con.Close();
            }

            return employees;
        }
        public List<Employee> GetEmployeesWithPagingSorting(
    int pageNumber,
    int pageSize,
   
    string sortOrder,
    string searchtext)
        {
            List<Employee> employees = new List<Employee>();

            using (SqlConnection con = _dbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("GetEmployeesWithPagingSorting", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                cmd.Parameters.AddWithValue("@PageSize", pageSize);
               
                cmd.Parameters.AddWithValue("@SortOrder", sortOrder);
              


                cmd.Parameters.AddWithValue(
                    "@SearchText",
                    string.IsNullOrWhiteSpace(searchtext) ? "": searchtext);



                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    employees.Add(new Employee
                    {
                        EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                        EmployeeName = reader["EmployeeName"].ToString(),
                        DOB = Convert.ToDateTime(reader["DOB"]),
                        Age = Convert.ToInt32(reader["Age"]),
                        IsActive = Convert.ToBoolean(reader["IsActive"]),
                        Department = reader["Department"].ToString(),
                        Mobile = reader["Mobile"].ToString(),
                        Salary = Convert.ToDecimal(reader["Salary"]),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                    });
                }

                con.Close();
            }

            return employees;
        }
        public int GetTotalEmployeeCount( string searchtext)
        {
            using (SqlConnection con = _dbHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("GetEmployeeCount", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                int totalRecords = Convert.ToInt32(cmd.ExecuteScalar());

                con.Close();

                return totalRecords;
            }
        }
    }
}