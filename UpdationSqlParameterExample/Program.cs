using System;
using System.Data.SqlClient;

namespace UpdationSqlParameterExample
{
    class Program
    {
        static void Main()
        {
            //accept values from keyboard
            Console.Write("Enter Existing EmpID: ");
            int empId = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter EmpName: ");
            string empName = Console.ReadLine();
            Console.Write("Enter Salary: ");
            decimal sal = Convert.ToDecimal(Console.ReadLine());

            //create objects
            SqlConnection cn = new SqlConnection();
            SqlCommand  cmd = new SqlCommand();
            SqlParameter p1 = new SqlParameter();
            SqlParameter p2 = new SqlParameter();
            SqlParameter p3 = new SqlParameter();

            //calling properties
            cn.ConnectionString = "data source=DESKTOP-13B42NJ; integrated security=yes; initial catalog=company";
            cmd.CommandText = "update Employees set empname=@empname, salary=@salary where empid=@empid";
            cmd.Connection = cn;
            p1.ParameterName = "@empid";//parameters are used to pass the dynamic values.
            p2.ParameterName = "@empname";
            p3.ParameterName = "@salary";
            p1.Value = empId;
            p2.Value = empName;
            p3.Value = sal;
            cmd.Parameters.Add(p1);//Add these parmeters to sqlcommand object.paraeters section.
            cmd.Parameters.Add(p2);
            cmd.Parameters.Add(p3);

            //calling methods
            cn.Open();
            int n = cmd.ExecuteNonQuery();
            cn.Close();

            Console.WriteLine(n + " rows updated");
            Console.ReadKey();
        }
    }
}
/*output:
==========
Enter Existing EmpID: 111
Enter EmpName: dhoni
Enter Salary: 50000
1 rows updated
*/

