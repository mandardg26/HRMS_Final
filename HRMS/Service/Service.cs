using HRMS.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net.Configuration;
using System.Net.NetworkInformation;
using System.Runtime.Remoting.Messaging;



    public class Service : IHrmsInterface
    {
        SqlConnection conn;

        public Service()
        {
            string sql = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(sql);
            conn.Open();
        }
        public UserModel UsLogin(UserModel u)
        {
            string q = $"exec SP_UserLoginProc '{u.Email}','{u.PasswordHash}' ";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                int id = int.Parse(r["UserId"].ToString());
                string Email = r["Email"].ToString();
                string role = r["RoleName"].ToString();

                var user = new UserModel()
                {
                    UserId = id,
                    Email = Email,
                    RoleName = role,
                };

                if (r["Email"].Equals(u.Email) && r["PasswordHash"].Equals(u.PasswordHash) && r["RoleName"].Equals("Admin"))
                {
                    return user;
                }

                if (r["Email"].Equals(u.Email) && r["PasswordHash"].Equals(u.PasswordHash) && r["RoleName"].Equals("Employee"))
                {
                    return user;
                }

                if (r["Email"].Equals(u.Email) && r["PasswordHash"].Equals(u.PasswordHash) && r["RoleName"].Equals("Manager"))
                {
                    return user;
                }
            }

            return null;
        }
        public string AddDepartment(Department d)
        {

            string q = $"exec SP_AddDepartments '{d.DName}','{d.Status}','{d.CreatedBy}'";

            SqlCommand cmd = new SqlCommand(q, conn);
            string msg = cmd.ExecuteScalar().ToString();

            return msg;

        }




        public List<Department> ShowDepartments()

        {
            List<Department> d = new List<Department>();
            string y = "exec SP_ShowDepartments";
            SqlCommand cmd = new SqlCommand(y, conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                int id = int.Parse(r["DepartmentId"].ToString());
                string name = r["Name"].ToString();
                int NoEmp = int.Parse(r["NoOfEmployee"].ToString());
                string status = r["Status"].ToString();
                string createBy = r["CreatedBy"].ToString();
                string ModifyBy = r["ModifiedBy"].ToString();


                var v = new Department()
                {
                    DepartmentId = id,
                    DName = name,
                    NoOfEmployee = NoEmp,
                    Status = status,
                    CreatedBy = createBy,
                    ModifiedBy = ModifyBy,
                };

                d.Add(v);
            }
            return d;
        }

        public string DelDept(Department d)
        {
            string del = $"exec SP_DeleteDept '{d.DepartmentId}'";
            SqlCommand cmd = new SqlCommand(del, conn);
            string msg = cmd.ExecuteScalar().ToString();
            return msg;
        }





        public string EditDept(Department d)
        {

            string edit = $"exec SP_EditDept {d.DepartmentId}, '{d.DName}', '{d.Status}'";

            SqlCommand cmd = new SqlCommand(edit, conn);

            string msg = cmd.ExecuteScalar().ToString();

            return msg;

        }
        public string AddRoles(Roles r)
        {
            string q = $"exec SP_AddRoles '{r.RoleName}','{r.Status}','{r.CreatedBy}'";

            SqlCommand cmd = new SqlCommand(q, conn);
            string msg = cmd.ExecuteScalar().ToString();

            return msg;
        }

        public string DelRoles(Roles r)
        {
            string del = $"exec SP_DelRole '{r.RoleId}'";
            SqlCommand cmd = new SqlCommand(del, conn);
            string msg = cmd.ExecuteScalar().ToString();
            return msg;
        }


        public string EditRoles(Roles R)
        {
            string edit = $"exec SP_EditRole {R.RoleId}, '{R.RoleName}', '{R.Status}'";

            SqlCommand cmd = new SqlCommand(edit, conn);

            string msg = cmd.ExecuteScalar().ToString();

            return msg;
        }

        public List<Roles> ShowRoles()
        {
            List<Roles> list = new List<Roles>();
            string sr = "exec SP_ShowRoles";
            SqlCommand cmd = new SqlCommand(sr, conn);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {

                int id = int.Parse(r["RoleId"].ToString());
                string name = r["RoleName"].ToString();
                string status = r["Status"].ToString();
                string createBy = r["CreatedBy"].ToString();
                string ModifyBy = r["ModifiedBy"].ToString();

                var v = new Roles()
                {
                    RoleId = id,
                    RoleName = name,
                    Status = status,
                    CreatedBy = createBy,
                    ModifiedBy = ModifyBy
                };

                list.Add(v);
            }
            return list;


        }

        public string AddDesgns(Designation d)
        {
            string q = $"exec SP_AddDesign '{d.DepartmentId}','{d.Name}','{d.Status}','{d.CreatedBy}'";

            SqlCommand cmd = new SqlCommand(q, conn);
            string msg = cmd.ExecuteScalar().ToString();

            return msg;
        }

        public string DelDesgns(Designation d)
        {
            string q = $"exec SP_Deldes '{d.DesignationId}'";

            SqlCommand cmd = new SqlCommand(q, conn);
            string msg = cmd.ExecuteScalar().ToString();

            return msg;
        }

        public string EditDesgns(Designation d)
        {
            string q = $"exec SP_EditDes {d.DesignationId}, {d.DepartmentId}, '{d.Name}', '{d.Status}'";

            SqlCommand cmd = new SqlCommand(q, conn);
            string msg = cmd.ExecuteScalar().ToString();

            return msg;
        }

        public List<Designation> Showdesignation()
        {
            List<Designation> list = new List<Designation>();
            string sd = $"exec SP_ShowDesignations ";
            SqlCommand cmd = new SqlCommand(sd, conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                int id = int.Parse(rdr["DesignationId"].ToString());
                int did = int.Parse(rdr["DepartmentId"].ToString());
                string name = rdr["Name"].ToString();
                string departmentName = rdr["DepartmentName"].ToString();
                int NoofEmployees;

                if (rdr["NoOfEmployee"] == DBNull.Value)
                {
                    NoofEmployees = 0;
                }
                else
                {
                    NoofEmployees = int.Parse(rdr["NoOfEmployee"].ToString());
                }
                string status = rdr["status"].ToString();
                string createBy = rdr["CreatedBy"].ToString();
                string ModifyBy = rdr["ModifiedBy"].ToString();

                var v = new Designation()
                {
                    DesignationId = id,
                    DepartmentId = did,
                    Name = name,
                    DepartmentName = departmentName,
                    NoOfEmployee = NoofEmployees,
                    Status = status,
                    CreatedBy = createBy,
                    ModifiedBy = ModifyBy,

                };

                list.Add(v);
            }
            return list;
        }

        public List<Department> DropDept()
        {
            List<Department> dep = new List<Department>();
            string d = "exec SP_ShowDepartmentDropdown";
            SqlCommand cmd = new SqlCommand(d, conn);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                int did = int.Parse(dr["DepartmentId"].ToString());
                string name = dr["Name"].ToString();

                var v = new Department()
                {
                    DepartmentId = did,
                    DName = name,
                };

                dep.Add(v);
            }
            return dep;

        }


        public List<Employees> ShowEmployees()
        {
            List<Employees> el = new List<Employees>();

            string e = "EXEC SP_ShowEmploye";
            SqlCommand cmd = new SqlCommand(e, conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                Employees emp = new Employees();

                emp.UserId = int.Parse(r["UserId"].ToString());
                emp.FirstName = r["FirstName"].ToString();
                emp.LastName = r["LastName"].ToString();
                emp.EmployeeName = r["EmployeeName"].ToString();
                emp.Email = r["Email"].ToString();
                emp.PhoneNumber = r["PhoneNumber"].ToString();
                emp.ProfilePicture = r["ProfilePicture"].ToString();

                if (r["DepartmentId"] == DBNull.Value)
                {
                    emp.DepartmentId = null;
                }
                else
                {
                    emp.DepartmentId = int.Parse(r["DepartmentId"].ToString());
                }

                emp.DepartmentName = r["DepartmentName"].ToString();

                if (r["DesignationtId"] == DBNull.Value)
                {
                    emp.DesignationtId = null;
                }
                else
                {
                    emp.DesignationtId = int.Parse(r["DesignationtId"].ToString());
                }

                emp.DesignationName = r["DesignationName"].ToString();
                if (r["ReportingManagerName"] == DBNull.Value)
                {
                    emp.ReportingManagerName = null;
                }
                else
                {
                    emp.ReportingManagerName = r["ReportingManagerName"].ToString();
                }

                emp.RoleId = int.Parse(r["RoleId"].ToString());
                emp.RoleName = r["RoleName"].ToString();

                emp.DateOfJoining = DateTime.Parse(r["DateOfJoining"].ToString());
                emp.Status = r["Status"].ToString();

                if (r["CreatedBy"] == DBNull.Value)
                {
                    emp.CreatedBy = null;
                }
                else
                {
                    emp.CreatedBy = r["CreatedBy"].ToString();
                }

                if (r["ModifiedBy"] == DBNull.Value)
                {
                    emp.ModifiedBy = null;
                }
                else
                {
                    emp.ModifiedBy = r["ModifiedBy"].ToString();
                }

                el.Add(emp);
            }

            return el;
        }

        public string AddEmployee(Employees emp)
        {
            string deptId;
            if (emp.DepartmentId == null)
            {
                deptId = "NULL";
            }
            else
            {
                deptId = emp.DepartmentId.ToString();
            }

            string desigId;
            if (emp.DesignationtId == null)
            {
                desigId = "NULL";
            }
            else
            {
                desigId = emp.DesignationtId.ToString();
            }

            string reportingManager;
            if (emp.ReportingManager == null)
            {
                reportingManager = "NULL";
            }
            else
            {
                reportingManager = $"'{emp.ReportingManager}'";
            }

            string createdBy;
            if (emp.CreatedBy == null)
            {
                createdBy = "NULL";
            }
            else
            {
                createdBy = $"'{emp.CreatedBy}'";
            }

            string add = $"EXEC SP_AddEmployee '{emp.FirstName}', '{emp.LastName}', '{emp.Email}', '{emp.PasswordHash}', '{emp.PhoneNumber}', {emp.RoleId}, {deptId}, {desigId}, '{emp.DateOfJoining:yyyy-MM-dd}', '{emp.DateOfBirth:yyyy-MM-dd}', '{emp.Gender}', '{emp.Address}', '{emp.AboutEmployee}', '{emp.ProfilePicture}', {reportingManager}, {createdBy}";
            SqlCommand cmd = new SqlCommand(add, conn);
            string msg = cmd.ExecuteScalar().ToString();
            return msg;


        }


        public string EditEmployee(Employees emp)
        {
            string deptId;
            if (emp.DepartmentId == null)
            {
                deptId = "NULL";
            }
            else
            {
                deptId = emp.DepartmentId.ToString();
            }

            string desigId;
            if (emp.DesignationtId == null)
            {
                desigId = "NULL";
            }
            else
            {
                desigId = emp.DesignationtId.ToString();
            }

            string reportingManager;
            if (string.IsNullOrEmpty(emp.ReportingManager))
            {
                reportingManager = "NULL";
            }
            else
            {
                reportingManager = $"'{emp.ReportingManager}'";
            }

            string modifiedBy;
            if (emp.ModifiedBy == null)
            {
                modifiedBy = "NULL";
            }
            else
            {
                modifiedBy = $"'{emp.ModifiedBy}'";
            }

            string edit = $"EXEC SP_EditEmployee {emp.UserId}, '{emp.FirstName}', '{emp.LastName}', '{emp.Email}', '{emp.PhoneNumber}', {emp.RoleId}, '{emp.DateOfJoining:yyyy-MM-dd}', '{emp.DateOfBirth:yyyy-MM-dd}', '{emp.Gender}', '{emp.Address}', '{emp.AboutEmployee}', '{emp.ProfilePicture}', {deptId}, {desigId}, {reportingManager}, {modifiedBy}, '{emp.Status}'";

            SqlCommand cmd = new SqlCommand(edit, conn);

            string msg = cmd.ExecuteScalar().ToString();

            return msg;
        }

        public string DelEmployee(Employees emp)
        {


            string del = $"EXEC SP_DeleteEmployee {emp.UserId}";

            SqlCommand cmd = new SqlCommand(del, conn);
            string msg = cmd.ExecuteScalar().ToString();
            return msg;
        }




        public Employees GetEmployeeById(int id)
        {
            Employees emp = null;

            string q = $"exec SP_GetEmployeeById {id}";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                emp = new Employees();

                emp.UserId = Convert.ToInt32(r["UserId"]);
                emp.FirstName = r["FirstName"].ToString();
                emp.LastName = r["LastName"].ToString();
                emp.Email = r["Email"].ToString();
                emp.PhoneNumber = r["PhoneNumber"].ToString();
                emp.ProfilePicture = r["ProfilePicture"].ToString();

                emp.DepartmentId = r["DepartmentId"] == DBNull.Value
                    ? (int?)null : Convert.ToInt32(r["DepartmentId"]);

                emp.DepartmentName = r["DepartmentName"].ToString();

                emp.DesignationtId = r["DesignationtId"] == DBNull.Value
                    ? (int?)null : Convert.ToInt32(r["DesignationtId"]);

                emp.DesignationName = r["DesignationName"].ToString();

                emp.RoleId = Convert.ToInt32(r["RoleId"]);
                emp.RoleName = r["RoleName"].ToString();

                emp.ReportingManager = r["ReportingManager"] == DBNull.Value
                    ? null : r["ReportingManager"].ToString();

                emp.DateOfJoining = Convert.ToDateTime(r["DateOfJoining"]);
                emp.DateOfBirth = Convert.ToDateTime(r["DateOfBirth"]);
                emp.Gender = r["Gender"].ToString();
                emp.Address = r["Address"].ToString();
                emp.AboutEmployee = r["AboutEmployee"].ToString();
                emp.Status = r["Status"].ToString();
            }

            return emp;
        }
        public Employees GetEmployeesCount()
        {
            Employees emp = new Employees();

            string get = "EXEC SP_GetEmployeeCounts";
            SqlCommand cmd = new SqlCommand(get, conn);

            SqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                int TotalEmployees = int.Parse(r["TotalEmployees"].ToString());
                int ActiveEmployees = int.Parse(r["ActiveEmployees"].ToString());
                int InactiveEmployees = int.Parse(r["InactiveEmployees"].ToString());
                int NewJoiners = int.Parse(r["NewJoiners"].ToString());
                emp = new Employees()
                {

                    TotalEmployees = TotalEmployees,
                    ActiveEmployees = ActiveEmployees,
                    InactiveEmployees = InactiveEmployees,
                    NewJoiners = NewJoiners

                };
            }



            return emp;
        }


        public List<Employees> FilterEmployees(int? DepartmentId, int? DesignationtId, string Status, string Search)
        {
            List<Employees> el = new List<Employees>();

            string deptId;
            if (DepartmentId == null)
            {
                deptId = "NULL";
            }
            else
            {
                deptId = DepartmentId.ToString();
            }

            string desigId;
            if (DesignationtId == null)
            {
                desigId = "NULL";
            }
            else
            {
                desigId = DesignationtId.ToString();
            }

            string status;
            if (string.IsNullOrEmpty(Status))
            {
                status = "NULL";
            }
            else
            {
                status = $"'{Status}'";
            }

            string search;
            if (string.IsNullOrEmpty(Search))
            {
                search = "NULL";
            }
            else
            {
                search = $"'{Search}'";
            }

            string filter = $"EXEC SP_FilterEmployees {deptId}, {desigId}, {status}, {search}";

            SqlCommand cmd = new SqlCommand(filter, conn);
            SqlDataReader r = cmd.ExecuteReader();

            if (r.HasRows && r.FieldCount > 1)
            {
                while (r.Read())
                {
                    Employees emp = new Employees();

                    emp.UserId = int.Parse(r["UserId"].ToString());
                    emp.FirstName = r["FirstName"].ToString();
                    emp.LastName = r["LastName"].ToString();
                    emp.EmployeeName = r["EmployeeName"].ToString();
                    emp.Email = r["Email"].ToString();
                    emp.PhoneNumber = r["PhoneNumber"].ToString();
                    emp.ProfilePicture = r["ProfilePicture"].ToString();
                    emp.DepartmentName = r["DepartmentName"].ToString();
                    emp.DesignationName = r["DesignationName"].ToString();
                    emp.RoleName = r["RoleName"].ToString();
                    emp.DateOfJoining = DateTime.Parse(r["DateOfJoining"].ToString());
                    emp.Status = r["Status"].ToString();

                    el.Add(emp);
                }
            }



            return el;
        }

        public List<Designation> ShowDesignationsEmp()
        {
            List<Designation> d = new List<Designation>();

            string y = "exec SP_ShowDesignation";
            SqlCommand cmd = new SqlCommand(y, conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                int id = int.Parse(r["DesignationId"].ToString());
                string name = r["Name"].ToString();

                var v = new Designation()
                {
                    DesignationId = id,
                    Name = name
                };

                d.Add(v);
            }

            return d;
        }

        public List<Roles> ShowRoleEmp()
        {
            List<Roles> d = new List<Roles>();

            string y = "exec SP_ShowRoles";
            SqlCommand cmd = new SqlCommand(y, conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                int id = int.Parse(r["RoleId"].ToString());
                string name = r["RoleName"].ToString();
                //string status = r["Status"].ToString();

                var v = new Roles()
                {
                    RoleId = id,
                    RoleName = name,
                    //Status = status
                };

                d.Add(v);
            }

            return d;
        }

        public List<Employees> ShowManagers()
        {
            List<Employees> d = new List<Employees>();

            string y = "exec SP_ShowManagers";
            SqlCommand cmd = new SqlCommand(y, conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                int id = int.Parse(r["UserId"].ToString());
                string name = r["ManagerName"].ToString();

                var v = new Employees()
                {
                    UserId = id,
                    EmployeeName = name
                };

                d.Add(v);
            }
            return d;
        }



        public List<Employees> GetEmployeeProjectStats()
        {
            List<Employees> list = new List<Employees>();

            string get = "EXEC SP_GetEmployeeProjectStat";
            SqlCommand cmd = new SqlCommand(get, conn);

            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                Employees emp = new Employees()
                {
                    UserId = int.Parse(r["UserId"].ToString()),
                    TotalProjects = int.Parse(r["TotalProjects"].ToString()),
                    DoneTasks = int.Parse(r["DoneTasks"].ToString()),
                    ProgressTasks = int.Parse(r["ProgressTasks"].ToString()),
                    TotalTasks = int.Parse(r["TotalTasks"].ToString()),
                    Productivity = int.Parse(r["Productivity"].ToString())
                };

                list.Add(emp);
            }

            r.Close();

            return list;
        }



        public List<Employees> GetEmployeeEducationDetail(int UserId)
        {
            List<Employees> lst = new List<Employees>();

            string get = $"EXEC SP_GetEmployeeEducationDetail {UserId}";
            SqlCommand cmd = new SqlCommand(get, conn);

            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                Employees emp = new Employees();

                emp.EducationDetailsId = int.Parse(r["EducationDetailsId"].ToString());
                emp.EducationType = r["EducationType"].ToString();
                emp.UniversityName = r["UniversityName"].ToString();
                emp.UserId = int.Parse(r["UserId"].ToString());

                if (r["startdate"] == DBNull.Value)
                {
                    emp.StartDate = null;
                }
                else
                {
                    emp.StartDate = DateTime.Parse(r["startdate"].ToString());
                }

                if (r["enddate"] == DBNull.Value)
                {
                    emp.EndDate = null;
                }
                else
                {
                    emp.EndDate = DateTime.Parse(r["enddate"].ToString());
                }

                lst.Add(emp);
            }


            return lst;
        }

        public string AddEmployeeExperience(Experience exp)
        {
            string q = $"EXEC SP_AddEmployeeExperience '{exp.CompanyName}', '{exp.DesignationName}', '{exp.FromDate}', '{exp.ToDate}', {exp.UserId}";

            SqlCommand cmd = new SqlCommand(q, conn);

            string msg = cmd.ExecuteScalar().ToString();

            return msg;
        }


        public List<BankDetails> GetEmployeeBankDetails(int UserId)
        {
            List<BankDetails> lst = new List<BankDetails>();

            string get = $"EXEC SP_GetEmployeeBankDetails {UserId}";
            SqlCommand cmd = new SqlCommand(get, conn);

            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                BankDetails bank = new BankDetails();

                bank.BankDetailId = int.Parse(r["BankDetailId"].ToString());
                bank.BankName = r["BankName"].ToString();
                bank.AccountNumber = r["AccountNumber"].ToString();
                bank.IFSCCode = r["IFSCCode"].ToString();
                bank.BranchName = r["BranchName"].ToString();
                bank.UserId = int.Parse(r["UserId"].ToString());

                lst.Add(bank);
            }


            return lst;
        }


        public List<FamilyDetails> GetEmployeeFamilyDetails(int UserId)
        {
            List<FamilyDetails> lst = new List<FamilyDetails>();

            string get = $"EXEC SP_GetEmployeeFamilyDetails {UserId}";
            SqlCommand cmd = new SqlCommand(get, conn);

            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                FamilyDetails family = new FamilyDetails();

                family.FamilyDetailId = int.Parse(r["FamilyDetailId"].ToString());
                family.Name = r["Name"].ToString();
                family.Relation = r["Relation"].ToString();
                family.DateOfBirth = DateTime.Parse(r["DateOfBirth"].ToString());
                family.phone = r["phone"].ToString();
                family.UserId = int.Parse(r["UserId"].ToString());

                lst.Add(family);
            }

            r.Close();
            return lst;
        }

        public List<Experience> GetEmployeeExperience(int UserId)
        {
            List<Experience> lst = new List<Experience>();

            string get = $"EXEC SP_GetEmployeeExperience {UserId}";
            SqlCommand cmd = new SqlCommand(get, conn);

            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                Experience exp = new Experience();

                exp.ExperienceId = int.Parse(r["ExperienceId"].ToString());
                exp.DesignationName = r["DesignationName"].ToString();
                exp.FromDate = DateTime.Parse(r["FromDate"].ToString());
                exp.ToDate = DateTime.Parse(r["ToDate"].ToString());
                exp.UserId = int.Parse(r["UserId"].ToString());
                exp.CompanyName = r["CompanyName"].ToString();

                lst.Add(exp);
            }

            r.Close();
            return lst;
        }

        public string AddEmployeeBankDetails(BankDetails bank)
        {
            string insert = $"EXEC SP_AddEmployeeBankDetails '{bank.BankName}', '{bank.AccountNumber}', '{bank.IFSCCode}', '{bank.BranchName}', {bank.UserId}";

            SqlCommand cmd = new SqlCommand(insert, conn);

            string msg = cmd.ExecuteScalar().ToString();

            return msg;


        }

        public string AddEmployeeFamilyDetails(FamilyDetails family)
        {
            string insert = $"EXEC SP_AddEmployeeFamilyDetails '{family.Name}', '{family.Relation}', '{family.DateOfBirth}', '{family.phone}', {family.UserId}";

            SqlCommand cmd = new SqlCommand(insert, conn);

            string msg = cmd.ExecuteScalar().ToString();

            return msg;
        }


        public string AddEmployeeEducationDetails(EducationDetails education)
        {
            string insert = $"EXEC SP_AddEmployeeEducationDetails '{education.EducationType}', '{education.UniversityName}', {education.UserId}, '{education.startdate}', '{education.enddate}'";

            SqlCommand cmd = new SqlCommand(insert, conn);

            string msg = cmd.ExecuteScalar().ToString();

            return msg;
        }

        public string AddOrganization(Organization org)
        {
            string q = $"EXEC SP_AddOrganization '{org.OrganizationName}', '{org.OrganizationDescription}', '{org.OrganizationAddress}', '{org.OrganizationPhone}', '{org.OrganizationEmail}', '{org.OrganizationLogo}'";

            SqlCommand cmd = new SqlCommand(q, conn);
            string msg = cmd.ExecuteScalar().ToString();

            return msg;
        }

        public List<Organization> ShowOrganizations()
        {
            List<Organization> list = new List<Organization>();

            string q = "EXEC SP_ShowOrganizations";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                Organization org = new Organization()
                {
                    OrganizationId = int.Parse(r["OrganizationId"].ToString()),
                    OrganizationName = r["OrganizationName"].ToString(),
                    OrganizationDescription = r["OrganizationDescription"].ToString(),
                    OrganizationAddress = r["OrganizationAddress"].ToString(),
                    OrganizationPhone = r["OrganizationPhone"].ToString(),
                    OrganizationEmail = r["OrganizationEmail"].ToString(),
                    OrganizationLogo = r["OrganizationLogo"].ToString()
                };

                list.Add(org);
            }

            return list;
        }

        public string EditOrganization(Organization org)
        {
            string q = $"EXEC SP_EditOrganization '{org.OrganizationId}', '{org.OrganizationName}', '{org.OrganizationDescription}', '{org.OrganizationAddress}', '{org.OrganizationPhone}', '{org.OrganizationEmail}', '{org.OrganizationLogo}'";

            SqlCommand cmd = new SqlCommand(q, conn);
            string msg = cmd.ExecuteScalar().ToString();

            return msg;
        }

        public string DeleteOrganization(Organization org)
        {
            string q = $"EXEC SP_DeleteOrganization '{org.OrganizationId}'";

            SqlCommand cmd = new SqlCommand(q, conn);
            string msg = cmd.ExecuteScalar().ToString();

            return msg;
        }

        public List<Department> FilterDepartments(string Status, string SortBy)
        {
            List<Department> list = new List<Department>();

            string q = $"EXEC SP_FilterDepartments '{Status}', '{SortBy}'";

            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                Department d = new Department()
                {
                    DepartmentId = int.Parse(r["DepartmentId"].ToString()),
                    DName = r["Name"].ToString(),
                    Status = r["Status"].ToString()
                };

                list.Add(d);
            }

            return list;
        }

        public List<Roles> FilterRoles(string Status, string SortBy)
        {
            List<Roles> list = new List<Roles>();

            string q = $"EXEC SP_FilterRoles '{Status}', '{SortBy}'";

            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                Roles role = new Roles()
                {
                    RoleId = int.Parse(r["RoleId"].ToString()),
                    RoleName = r["RoleName"].ToString(),
                    Status = r["Status"].ToString(),
                    CreatedBy = r["CreatedBy"].ToString(),
                    ModifiedBy = r["ModifiedBy"].ToString()
                };

                list.Add(role);
            }

            return list;
        }


        public List<Designation> FilterDesignations(string Status, string SortBy)
        {
            List<Designation> list = new List<Designation>();

            string q = $"EXEC SP_FilterDesignations '{Status}', '{SortBy}'";

            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                Designation d = new Designation()
                {
                    DesignationId = int.Parse(r["DesignationId"].ToString()),
                    DepartmentId = int.Parse(r["DepartmentId"].ToString()),
                    Name = r["Name"].ToString(),
                    DepartmentName = r["DepartmentName"].ToString(),
                    NoOfEmployee = r["NoOfEmployee"] == DBNull.Value ? 0 : int.Parse(r["NoOfEmployee"].ToString()),
                    Status = r["Status"].ToString(),
                    CreatedBy = r["CreatedBy"].ToString(),
                    ModifiedBy = r["ModifiedBy"].ToString()
                };

                list.Add(d);
            }

            return list;
        }

        public List<Employees> FilterEmployeeList(DateTime? StartDate, DateTime? EndDate, int? DesignationtId, string Status, string SortBy)
        {
            List<Employees> el = new List<Employees>();

            string startDate;
            if (StartDate == null)
            {
                startDate = "NULL";
            }
            else
            {
                startDate = $"'{StartDate:yyyy-MM-dd}'";
            }

            string endDate;
            if (EndDate == null)
            {
                endDate = "NULL";
            }
            else
            {
                endDate = $"'{EndDate:yyyy-MM-dd}'";
            }

            string desigId;
            if (DesignationtId == null)
            {
                desigId = "NULL";
            }
            else
            {
                desigId = DesignationtId.ToString();
            }

            string status;
            if (string.IsNullOrEmpty(Status))
            {
                status = "'All'";
            }
            else
            {
                status = $"'{Status}'";
            }

            string sort;
            if (string.IsNullOrEmpty(SortBy))
            {
                sort = "'DESC'";
            }
            else
            {
                sort = $"'{SortBy}'";
            }

            string filter = $"EXEC SP_FilterEmployees {startDate}, {endDate}, {desigId}, {status}, {sort}";

            SqlCommand cmd = new SqlCommand(filter, conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                Employees emp = new Employees();

                emp.UserId = int.Parse(r["UserId"].ToString());
                emp.FirstName = r["FirstName"].ToString();
                emp.LastName = r["LastName"].ToString();
                emp.EmployeeName = r["EmployeeName"].ToString();
                emp.Email = r["Email"].ToString();
                emp.PhoneNumber = r["PhoneNumber"].ToString();
                emp.ProfilePicture = r["ProfilePicture"].ToString();
                emp.DepartmentName = r["DepartmentName"].ToString();
                emp.DesignationName = r["DesignationName"].ToString();
                emp.RoleName = r["RoleName"].ToString();
                emp.DateOfJoining = DateTime.Parse(r["DateOfJoining"].ToString());
                emp.Status = r["Status"].ToString();
                emp.CreatedBy = r["CreatedBy"].ToString();
                emp.ModifiedBy = r["ModifiedBy"].ToString();

                if (r["ReportingManagerName"] == DBNull.Value)
                {
                    emp.ReportingManagerName = null;
                }
                else
                {
                    emp.ReportingManagerName = r["ReportingManagerName"].ToString();
                }

                el.Add(emp);
            }

            return el;
        }

        public List<KnowledgeBaseTopics> ShowKnowledgeBaseTopics()
        {
            List<KnowledgeBaseTopics> list = new List<KnowledgeBaseTopics>();

            string q = "EXEC SP_ShowKnowledgeBaseTopics";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                KnowledgeBaseTopics topic = new KnowledgeBaseTopics()
                {
                    Id = int.Parse(r["Id"].ToString()),
                    MasterTopic = r["MasterTopic"].ToString()
                };

                list.Add(topic);
            }

            return list;
        }

        public List<Subtopics> ShowSubTopics(int KnowledgeBaseTopicId)
        {
            List<Subtopics> list = new List<Subtopics>();

            string q = $"EXEC SP_ShowSubTopics {KnowledgeBaseTopicId}";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                Subtopics topic = new Subtopics()
                {
                    Id = int.Parse(r["Id"].ToString()),
                    Title = r["Title"].ToString(),
                    KnowledgeBaseTopicId = int.Parse(r["KnowledgeBaseTopicId"].ToString())
                };

                list.Add(topic);
            }


            return list;
        }
        public UserModel GoogleLogin(string email)
        {
            string q = @"
        SELECT
            u.UserId,
            u.Email,
            u.Status,
            r.RoleName
        FROM [User] u
        INNER JOIN [Role] r
            ON u.RoleId = r.RoleId
        WHERE u.Email = @Email";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@Email", email);

            SqlDataReader r = cmd.ExecuteReader();

            if (r.Read())
            {
                UserModel user = new UserModel()
                {
                    UserId = Convert.ToInt32(r["UserId"]),
                    Email = r["Email"].ToString(),
                    RoleName = r["RoleName"].ToString()
                };

                string status = r["Status"].ToString();

                r.Close();

                if (status.Equals("Active",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return user;
                }
            }
            else
            {
                r.Close();
            }

            return null;
        }

    }

