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


    private DataTable Query(string procedure, params SqlParameter[] parameters)
    {
        DataTable table = new DataTable();
        try
        {
            if (conn.State != ConnectionState.Open)
                conn.Open();
            using (SqlCommand cmd = new SqlCommand(procedure, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 120;
                cmd.Parameters.AddRange(parameters);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    adapter.Fill(table);
            }
            return table;
        }
        finally
        {
            conn.Close();
        }
    }

    public DataTable GetUser(string email, string role)
    {
        return Query("sp_HRMS_GetUser",
            new SqlParameter("@Email", SqlDbType.NVarChar, 320) { Value = (object)email ?? DBNull.Value },
            new SqlParameter("@Role", SqlDbType.NVarChar, 30) { Value = (object)role ?? DBNull.Value });
    }

    public DataTable GetDepartments()
    {
        return Query("sp_HRMS_GetDepartments");
    }

    public DataTable GetDesignations(int? departmentId)
    {
        return Query("sp_HRMS_GetDesignations",
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value });
    }

    public DataTable GetProjects()
    {
        return Query("sp_HRMS_GetProjects");
    }

    public DataTable GetEmployees()
    {
        return Query("sp_HRMS_GetEmployees");
    }

    public DataTable AdminAttendance(string search, string status, int? departmentId, DateTime? startDate, DateTime? endDate)
    {
        return Query("sp_HRMS_AdminAttendance",
            new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = (object)search ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = (object)status ?? DBNull.Value },
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value },
            new SqlParameter("@StartDate", SqlDbType.Date) { Value = (object)startDate ?? DBNull.Value },
            new SqlParameter("@EndDate", SqlDbType.Date) { Value = (object)endDate ?? DBNull.Value });
    }

    public DataTable AttendanceDashboard()
    {
        return Query("sp_HRMS_AttendanceDashboard");
    }

    public DataTable GetAttendance(int attendanceId)
    {
        return Query("sp_HRMS_GetAttendance",
            new SqlParameter("@AttendanceId", SqlDbType.Int) { Value = (object)attendanceId ?? DBNull.Value });
    }

    public DataTable EditAttendance(int attendanceId, DateTime? date, DateTime? checkIn, DateTime? lunchIn, DateTime? lunchOut, DateTime? checkOut, string status)
    {
        return Query("sp_HRMS_EditAttendance",
            new SqlParameter("@AttendanceId", SqlDbType.Int) { Value = (object)attendanceId ?? DBNull.Value },
            new SqlParameter("@Date", SqlDbType.Date) { Value = (object)date ?? DBNull.Value },
            new SqlParameter("@CheckIn", SqlDbType.DateTime2) { Value = (object)checkIn ?? DBNull.Value },
            new SqlParameter("@LunchIn", SqlDbType.DateTime2) { Value = (object)lunchIn ?? DBNull.Value },
            new SqlParameter("@LunchOut", SqlDbType.DateTime2) { Value = (object)lunchOut ?? DBNull.Value },
            new SqlParameter("@CheckOut", SqlDbType.DateTime2) { Value = (object)checkOut ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = (object)status ?? DBNull.Value });
    }

    public DataTable MyAttendance(int userId, DateTime? startDate, DateTime? endDate, string status)
    {
        return Query("sp_HRMS_MyAttendance",
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@StartDate", SqlDbType.Date) { Value = (object)startDate ?? DBNull.Value },
            new SqlParameter("@EndDate", SqlDbType.Date) { Value = (object)endDate ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = (object)status ?? DBNull.Value });
    }

    public DataTable MyAttendanceSummary(int userId)
    {
        return Query("sp_HRMS_MyAttendanceSummary",
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value });
    }

    public DataTable TodayAttendance(int userId)
    {
        return Query("sp_HRMS_TodayAttendance",
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value });
    }

    public DataTable PunchAttendance(int userId)
    {
        return Query("sp_HRMS_PunchAttendance",
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value });
    }

    public DataTable GetTimesheets(int actorId, string mode, string search, string status, int? projectId, string period)
    {
        return Query("sp_HRMS_GetTimesheets",
            new SqlParameter("@ActorId", SqlDbType.Int) { Value = (object)actorId ?? DBNull.Value },
            new SqlParameter("@Mode", SqlDbType.NVarChar, 20) { Value = (object)mode ?? DBNull.Value },
            new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = (object)search ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = (object)status ?? DBNull.Value },
            new SqlParameter("@ProjectId", SqlDbType.Int) { Value = (object)projectId ?? DBNull.Value },
            new SqlParameter("@Period", SqlDbType.NVarChar, 20) { Value = (object)period ?? DBNull.Value });
    }

    public DataTable AddTimesheet(int userId, int projectId, DateTime? workDate, int workHours)
    {
        return Query("sp_HRMS_AddTimesheet",
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@ProjectId", SqlDbType.Int) { Value = (object)projectId ?? DBNull.Value },
            new SqlParameter("@WorkDate", SqlDbType.Date) { Value = (object)workDate ?? DBNull.Value },
            new SqlParameter("@WorkHours", SqlDbType.Int) { Value = (object)workHours ?? DBNull.Value });
    }

    public DataTable SubmitTimesheets(int userId, string ids)
    {
        return Query("sp_HRMS_SubmitTimesheets",
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@Ids", SqlDbType.NVarChar, -1) { Value = (object)ids ?? DBNull.Value });
    }

    public DataTable ReviewTimesheets(int actorId, string mode, string ids, string status)
    {
        return Query("sp_HRMS_ReviewTimesheets",
            new SqlParameter("@ActorId", SqlDbType.Int) { Value = (object)actorId ?? DBNull.Value },
            new SqlParameter("@Mode", SqlDbType.NVarChar, 20) { Value = (object)mode ?? DBNull.Value },
            new SqlParameter("@Ids", SqlDbType.NVarChar, -1) { Value = (object)ids ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = (object)status ?? DBNull.Value });
    }

    public DataTable GetLeaveTypes()
    {
        return Query("sp_HRMS_GetLeaveTypes");
    }

    public DataTable SaveLeaveType(int leaveTypeId, string leaveType, string status)
    {
        return Query("sp_HRMS_SaveLeaveType",
            new SqlParameter("@LeaveTypeId", SqlDbType.Int) { Value = (object)leaveTypeId ?? DBNull.Value },
            new SqlParameter("@LeaveType", SqlDbType.NVarChar, 100) { Value = (object)leaveType ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 20) { Value = (object)status ?? DBNull.Value });
    }

    public DataTable DeleteLeaveType(int leaveTypeId)
    {
        return Query("sp_HRMS_DeleteLeaveType",
            new SqlParameter("@LeaveTypeId", SqlDbType.Int) { Value = (object)leaveTypeId ?? DBNull.Value });
    }

    public DataTable AllocateLeave(int departmentId, int leaveTypeId, int count)
    {
        return Query("sp_HRMS_AllocateLeave",
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value },
            new SqlParameter("@LeaveTypeId", SqlDbType.Int) { Value = (object)leaveTypeId ?? DBNull.Value },
            new SqlParameter("@Count", SqlDbType.Int) { Value = (object)count ?? DBNull.Value });
    }

    public DataTable DepartmentLeaves(int? departmentId, int? actorId, string search)
    {
        return Query("sp_HRMS_DepartmentLeaves",
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value },
            new SqlParameter("@ActorId", SqlDbType.Int) { Value = (object)actorId ?? DBNull.Value },
            new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = (object)search ?? DBNull.Value });
    }

    public DataTable UpdateDepartmentLeave(int id, int? actorId, int count, string status)
    {
        return Query("sp_HRMS_UpdateDepartmentLeave",
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value },
            new SqlParameter("@ActorId", SqlDbType.Int) { Value = (object)actorId ?? DBNull.Value },
            new SqlParameter("@Count", SqlDbType.Int) { Value = (object)count ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 20) { Value = (object)status ?? DBNull.Value });
    }

    public DataTable DeleteDepartmentLeave(int id, int? actorId)
    {
        return Query("sp_HRMS_DeleteDepartmentLeave",
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value },
            new SqlParameter("@ActorId", SqlDbType.Int) { Value = (object)actorId ?? DBNull.Value });
    }

    public DataTable MyLeaveBalances(int userId)
    {
        return Query("sp_HRMS_MyLeaveBalances",
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value });
    }

    public DataTable MyLeaveTypes(int userId)
    {
        return Query("sp_HRMS_MyLeaveTypes",
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value });
    }

    public DataTable ApplyLeave(int userId, int leaveTypeId, DateTime? startDate, DateTime? endDate, string reason)
    {
        return Query("sp_HRMS_ApplyLeave",
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@LeaveTypeId", SqlDbType.Int) { Value = (object)leaveTypeId ?? DBNull.Value },
            new SqlParameter("@StartDate", SqlDbType.Date) { Value = (object)startDate ?? DBNull.Value },
            new SqlParameter("@EndDate", SqlDbType.Date) { Value = (object)endDate ?? DBNull.Value },
            new SqlParameter("@Reason", SqlDbType.NVarChar, -1) { Value = (object)reason ?? DBNull.Value });
    }

    public DataTable LeaveRequests(int actorId, string mode, int? leaveTypeId, string status, string search, DateTime? startDate, DateTime? endDate)
    {
        return Query("sp_HRMS_LeaveRequests",
            new SqlParameter("@ActorId", SqlDbType.Int) { Value = (object)actorId ?? DBNull.Value },
            new SqlParameter("@Mode", SqlDbType.NVarChar, 20) { Value = (object)mode ?? DBNull.Value },
            new SqlParameter("@LeaveTypeId", SqlDbType.Int) { Value = (object)leaveTypeId ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = (object)status ?? DBNull.Value },
            new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = (object)search ?? DBNull.Value },
            new SqlParameter("@StartDate", SqlDbType.Date) { Value = (object)startDate ?? DBNull.Value },
            new SqlParameter("@EndDate", SqlDbType.Date) { Value = (object)endDate ?? DBNull.Value });
    }

    public DataTable ReviewLeave(int managerId, int leaveRequestId, string status)
    {
        return Query("sp_HRMS_ReviewLeave",
            new SqlParameter("@ManagerId", SqlDbType.Int) { Value = (object)managerId ?? DBNull.Value },
            new SqlParameter("@LeaveRequestId", SqlDbType.Int) { Value = (object)leaveRequestId ?? DBNull.Value },
            new SqlParameter("@Status", SqlDbType.NVarChar, 30) { Value = (object)status ?? DBNull.Value });
    }

    public DataTable GetEarningTypes()
    {
        return Query("sp_HRMS_GetEarningTypes");
    }

    public DataTable SaveEarningType(int id, string name)
    {
        return Query("sp_HRMS_SaveEarningType",
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value },
            new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = (object)name ?? DBNull.Value });
    }

    public DataTable DeleteEarningType(int id)
    {
        return Query("sp_HRMS_DeleteEarningType",
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value });
    }

    public DataTable GetEarningRules(int? departmentId, int? designationId)
    {
        return Query("sp_HRMS_GetEarningRules",
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value },
            new SqlParameter("@DesignationId", SqlDbType.Int) { Value = (object)designationId ?? DBNull.Value });
    }

    public DataTable SaveEarningRule(int id, int typeId, int departmentId, int designationId, decimal percentage, string email)
    {
        return Query("sp_HRMS_SaveEarningRule",
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value },
            new SqlParameter("@TypeId", SqlDbType.Int) { Value = (object)typeId ?? DBNull.Value },
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value },
            new SqlParameter("@DesignationId", SqlDbType.Int) { Value = (object)designationId ?? DBNull.Value },
            new SqlParameter("@Percentage", SqlDbType.Decimal) { Value = (object)percentage ?? DBNull.Value, Precision = 18, Scale = 2 },
            new SqlParameter("@Email", SqlDbType.NVarChar, 320) { Value = (object)email ?? DBNull.Value });
    }

    public DataTable DeleteEarningRule(int id)
    {
        return Query("sp_HRMS_DeleteEarningRule",
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value });
    }

    public DataTable GetDeductionTypes()
    {
        return Query("sp_HRMS_GetDeductionTypes");
    }

    public DataTable SaveDeductionType(int id, string name)
    {
        return Query("sp_HRMS_SaveDeductionType",
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value },
            new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = (object)name ?? DBNull.Value });
    }

    public DataTable DeleteDeductionType(int id)
    {
        return Query("sp_HRMS_DeleteDeductionType",
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value });
    }

    public DataTable GetDeductionRules(int? departmentId, int? designationId)
    {
        return Query("sp_HRMS_GetDeductionRules",
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value },
            new SqlParameter("@DesignationId", SqlDbType.Int) { Value = (object)designationId ?? DBNull.Value });
    }

    public DataTable SaveDeductionRule(int id, int typeId, int departmentId, int designationId, decimal percentage, string email)
    {
        return Query("sp_HRMS_SaveDeductionRule",
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value },
            new SqlParameter("@TypeId", SqlDbType.Int) { Value = (object)typeId ?? DBNull.Value },
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value },
            new SqlParameter("@DesignationId", SqlDbType.Int) { Value = (object)designationId ?? DBNull.Value },
            new SqlParameter("@Percentage", SqlDbType.Decimal) { Value = (object)percentage ?? DBNull.Value, Precision = 18, Scale = 2 },
            new SqlParameter("@Email", SqlDbType.NVarChar, 320) { Value = (object)email ?? DBNull.Value });
    }

    public DataTable DeleteDeductionRule(int id)
    {
        return Query("sp_HRMS_DeleteDeductionRule",
            new SqlParameter("@Id", SqlDbType.Int) { Value = (object)id ?? DBNull.Value });
    }

    public DataTable SalaryPreview(int userId, decimal totalSalary)
    {
        return Query("sp_HRMS_SalaryPreview",
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@TotalSalary", SqlDbType.Decimal) { Value = (object)totalSalary ?? DBNull.Value, Precision = 18, Scale = 2 });
    }

    public DataTable SaveSalary(int userId, decimal totalSalary)
    {
        return Query("sp_HRMS_SaveSalary",
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@TotalSalary", SqlDbType.Decimal) { Value = (object)totalSalary ?? DBNull.Value, Precision = 18, Scale = 2 });
    }

    public DataTable SalaryList(string search, int? designationId, DateTime? startDate, DateTime? endDate)
    {
        return Query("sp_HRMS_SalaryList",
            new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = (object)search ?? DBNull.Value },
            new SqlParameter("@DesignationId", SqlDbType.Int) { Value = (object)designationId ?? DBNull.Value },
            new SqlParameter("@StartDate", SqlDbType.Date) { Value = (object)startDate ?? DBNull.Value },
            new SqlParameter("@EndDate", SqlDbType.Date) { Value = (object)endDate ?? DBNull.Value });
    }

    public DataTable SalaryDetails(int salaryId)
    {
        return Query("sp_HRMS_SalaryDetails",
            new SqlParameter("@SalaryId", SqlDbType.Int) { Value = (object)salaryId ?? DBNull.Value });
    }

    public DataTable DeleteSalary(int salaryId)
    {
        return Query("sp_HRMS_DeleteSalary",
            new SqlParameter("@SalaryId", SqlDbType.Int) { Value = (object)salaryId ?? DBNull.Value });
    }

    public DataTable SalaryEmployees()
    {
        return Query("sp_HRMS_SalaryEmployees");
    }

    public DataTable GeneratePayslip(int userId, int month, int year)
    {
        return Query("sp_HRMS_GeneratePayslip",
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@Month", SqlDbType.Int) { Value = (object)month ?? DBNull.Value },
            new SqlParameter("@Year", SqlDbType.Int) { Value = (object)year ?? DBNull.Value });
    }

    public DataTable PayslipList(int? userId, int? month, int? year, int? departmentId, int? designationId, string search)
    {
        return Query("sp_HRMS_PayslipList",
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@Month", SqlDbType.Int) { Value = (object)month ?? DBNull.Value },
            new SqlParameter("@Year", SqlDbType.Int) { Value = (object)year ?? DBNull.Value },
            new SqlParameter("@DepartmentId", SqlDbType.Int) { Value = (object)departmentId ?? DBNull.Value },
            new SqlParameter("@DesignationId", SqlDbType.Int) { Value = (object)designationId ?? DBNull.Value },
            new SqlParameter("@Search", SqlDbType.NVarChar, 100) { Value = (object)search ?? DBNull.Value });
    }

    public DataTable PayslipSummary(int payslipId, int? userId)
    {
        return Query("sp_HRMS_PayslipSummary",
            new SqlParameter("@PayslipId", SqlDbType.Int) { Value = (object)payslipId ?? DBNull.Value },
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value });
    }

    public DataTable PayslipItems(int payslipId, int? userId, string itemType)
    {
        return Query("sp_HRMS_PayslipItems",
            new SqlParameter("@PayslipId", SqlDbType.Int) { Value = (object)payslipId ?? DBNull.Value },
            new SqlParameter("@UserId", SqlDbType.Int) { Value = (object)userId ?? DBNull.Value },
            new SqlParameter("@ItemType", SqlDbType.NVarChar, 20) { Value = (object)itemType ?? DBNull.Value });
    }

    public DataTable DeletePayslip(int payslipId)
    {
        return Query("sp_HRMS_DeletePayslip",
            new SqlParameter("@PayslipId", SqlDbType.Int) { Value = (object)payslipId ?? DBNull.Value });
    }

}

