using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using HR.Models;

namespace HR.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult Index()
        {
            List<Employee> employeeList = new List<Employee>();

            string connectionString = ConfigurationManager.ConnectionStrings["dbERPConnection"].ToString();

            string sql = "SELECT * FROM Employee";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    try
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {

                                Employee emp = new Employee
                                {
                                    EID = Convert.ToInt32(reader["EID"]),
                                    Name = reader["Name"].ToString(),
                                    Gender = reader["Gender"].ToString(),
                                    DoB = Convert.ToDateTime(reader["DoB"]),
                                    Phone = reader["Phone"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Address = reader["Address"].ToString(),
                                    Department = reader["Department"].ToString(),
                                    Position = reader["Position"].ToString(),
                                    JoinDate = Convert.ToDateTime(reader["JoinDate"]),
                                    EmpType = reader["EmpType"].ToString()
                                };

                                employeeList.Add(emp);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }

            return View(employeeList);
        }

        public ActionResult NewEmployee()
        {
            return View();
        }
        [HttpPost]
        public ActionResult NewEmployee(Employee objEmployee)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["dbERPConnection"].ToString();

            string sql = @"INSERT INTO Employee (Name, Gender, DoB, Phone, Email, Address, Department, Position, JoinDate, EmpType)
                   VALUES (@Name, @Gender, @DoB, @Phone, @Email, @Address, @Department, @Position, @JoinDate, @EmpType)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Name", objEmployee.Name);
                    command.Parameters.AddWithValue("@Gender", objEmployee.Gender);
                    command.Parameters.AddWithValue("@DoB", objEmployee.DoB);
                    command.Parameters.AddWithValue("@Phone", objEmployee.Phone);
                    command.Parameters.AddWithValue("@Email", objEmployee.Email);
                    command.Parameters.AddWithValue("@Address", objEmployee.Address);
                    command.Parameters.AddWithValue("@Department", objEmployee.Department);
                    command.Parameters.AddWithValue("@Position", objEmployee.Position);
                    command.Parameters.AddWithValue("@JoinDate", objEmployee.JoinDate);
                    command.Parameters.AddWithValue("@EmpType", objEmployee.EmpType);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery(); 
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }

            return RedirectToAction("Index");
        }

        private static void SaveEmployee(string connectionString, string sql)
        {
            try
            {
                var myConnection = new SqlConnection(connectionString);
                myConnection.Open();
                new SqlCommand(sql, myConnection).ExecuteNonQuery();
                myConnection.Close();
            }
            catch (Exception msgError)
            {
                throw msgError;
            }
        }

        public ActionResult ShowEmployee(int? id)
        {
            if (id == null)
            {

                return RedirectToAction("Index");
            }

            Employee employee = null;
            string connectionString = ConfigurationManager.ConnectionStrings["dbERPConnection"].ToString();

            string sql = "SELECT * FROM Employee WHERE EID = @EID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@EID", id.Value);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                employee = new Employee
                                {
                                    EID = Convert.ToInt32(reader["EID"]),
                                    Name = reader["Name"].ToString(),
                                    Position = reader["Position"].ToString(),
                                    Department = reader["Department"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    Phone = reader["Phone"].ToString(),
                                    Address = reader["Address"].ToString(),
                                    JoinDate = Convert.ToDateTime(reader["JoinDate"]),
                                    DoB = Convert.ToDateTime(reader["DoB"]),
                                    EmpType = reader["EmpType"].ToString()
                                };
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }

            if (employee == null)
            {
                return HttpNotFound();
            }

            return View(employee);
        }
        public ActionResult EditEmployee(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Employee employee = null;
            string connectionString = ConfigurationManager.ConnectionStrings["dbERPConnection"].ToString();
            string sql = "SELECT * FROM Employee WHERE EID = @EID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@EID", id);
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            employee = new Employee
                            {
                                EID = Convert.ToInt32(reader["EID"]),
                                Name = reader["Name"].ToString(),
                                Gender = reader["Gender"].ToString(),
                                DoB = Convert.ToDateTime(reader["DoB"]),
                                Phone = reader["Phone"].ToString(),
                                Email = reader["Email"].ToString(),
                                Address = reader["Address"].ToString(),
                                Department = reader["Department"].ToString(),
                                Position = reader["Position"].ToString(),
                                JoinDate = Convert.ToDateTime(reader["JoinDate"]),
                                EmpType = reader["EmpType"].ToString()
                            };
                        }
                    }
                }
            }

            if (employee == null)
            {
                return HttpNotFound();
            }

            return View(employee);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditEmployee(Employee employee)
        {

            if (ModelState.IsValid)
            {
                string connectionString = ConfigurationManager.ConnectionStrings["dbERPConnection"].ToString();
                string sql = @"UPDATE Employee SET
                            Name = @Name, Gender = @Gender, DoB = @DoB, Phone = @Phone,
                            Email = @Email, Address = @Address, Department = @Department,
                            Position = @Position, JoinDate = @JoinDate, EmpType = @EmpType
                       WHERE EID = @EID";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Name", employee.Name);
                        command.Parameters.AddWithValue("@Gender", employee.Gender);
                        command.Parameters.AddWithValue("@DoB", employee.DoB);
                        command.Parameters.AddWithValue("@Phone", employee.Phone);
                        command.Parameters.AddWithValue("@Email", employee.Email);
                        command.Parameters.AddWithValue("@Address", employee.Address);
                        command.Parameters.AddWithValue("@Department", employee.Department);
                        command.Parameters.AddWithValue("@Position", employee.Position);
                        command.Parameters.AddWithValue("@JoinDate", employee.JoinDate);
                        command.Parameters.AddWithValue("@EmpType", employee.EmpType);
                        command.Parameters.AddWithValue("@EID", employee.EID);

                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }

                return RedirectToAction("Index");
            }
            return View(employee);
        }

        [HttpPost]
        public ActionResult DeleteEmployee(int id)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["dbERPConnection"].ToString();
                string sql = "DELETE FROM Employee WHERE EID = @EID";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@EID", id);
                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                Response.StatusCode = (int)System.Net.HttpStatusCode.BadRequest;
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}