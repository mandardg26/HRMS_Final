using HRMS.Models;
using System;
using System.Collections.Generic;



    interface IHrmsInterface
    {

    UserModel UsLogin(UserModel u);
     string AddDepartment(Department d);

    List<Department> ShowDepartments();

    string DelDept(Department d);

    string EditDept(Department d);

    string AddRoles(Roles r);

    string DelRoles(Roles r);

    string EditRoles(Roles R);

    List<Roles> ShowRoles();

    string AddDesgns(Designation d);

    string DelDesgns(Designation d);

    string EditDesgns(Designation d);

    List<Designation> Showdesignation();

    List<Department> DropDept();

    List<Employees> ShowEmployees();

     string AddEmployee(Employees emp);

    string DelEmployee(Employees emp);

    string EditEmployee(Employees emp);

    Employees GetEmployeeById(int id);

    Employees GetEmployeesCount();

    List<Employees>FilterEmployees(int? DepartmentId, int? DesignationtId, string Status, string Search);

    List<Designation> ShowDesignationsEmp();

    List<Roles> ShowRoleEmp();

    List<Employees> ShowManagers();


    List<Employees> GetEmployeeProjectStats();

    List<Employees> GetEmployeeEducationDetail(int UserId);

    List<BankDetails> GetEmployeeBankDetails(int UserId);

    List<FamilyDetails> GetEmployeeFamilyDetails(int UserId);

    List<Experience> GetEmployeeExperience(int UserId);

    string AddEmployeeBankDetails(BankDetails bank);

    string AddEmployeeFamilyDetails(FamilyDetails family);

    string AddEmployeeEducationDetails(EducationDetails education);

    List<Organization> ShowOrganizations();

    string AddOrganization(Organization org);

    string EditOrganization(Organization org);

    string DeleteOrganization(Organization org);


    List<Department> FilterDepartments(string Status, string SortBy);

    List<Roles> FilterRoles(string Status, string SortBy);

    List<Designation> FilterDesignations(string Status, string SortBy);


    List<KnowledgeBaseTopics> ShowKnowledgeBaseTopics();

    List<Subtopics> ShowSubTopics(int KnowledgeBaseTopicId);



    List<Employees> FilterEmployeeList(DateTime? StartDate, DateTime? EndDate, int? DesignationtId, string Status, string SortBy);

    string AddEmployeeExperience(Experience exp);

    UserModel GoogleLogin(string email);
}

