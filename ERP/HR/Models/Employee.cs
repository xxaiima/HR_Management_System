using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HR.Models
{
    public class Employee
    {
        int _EID;
        string _name;
        string _gender;
        DateTime _DoB;
        string _phone;
        string _email;
        string _address;
        string _department;
        string _position;
        DateTime _JoinDate;
        string _EmpType;

        public int EID { get => _EID; set => _EID = value; }
        public string Name { get => _name; set => _name = value; }
        public string Gender { get => _gender; set => _gender = value; }
        public DateTime DoB { get => _DoB; set => _DoB = value; }
        public string Phone { get => _phone; set => _phone = value; }
        public string Email { get => _email; set => _email = value; }
        public string Address { get => _address; set => _address = value; }
        public string Department { get => _department; set => _department = value; }
        public string Position { get => _position; set => _position = value; }
        public DateTime JoinDate { get => _JoinDate; set => _JoinDate = value; }
        public string EmpType { get => _EmpType; set => _EmpType = value; }
    }
}