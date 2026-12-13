using System;
using System.Collections.Generic;



namespace HRMS.Service
{
    interface IHrmsInterface
    {

        UserModel UsLogin(UserModel u);
        string AddDepartment(Department d);

        string ShowDepartment(Department d);


    }
}

