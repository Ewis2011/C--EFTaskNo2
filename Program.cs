using System;
using System.Collections.Generic;
using System.Linq;
using CodeFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new CompanyContext();

            context.Database.EnsureCreated();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Employee / Project Management System");
                Console.WriteLine("------------------------------------");
                Console.WriteLine("1. Department Management");
                Console.WriteLine("2. Employee Management");
                Console.WriteLine("3. Project Management");
                Console.WriteLine("4. Exit");
                Console.Write("\nSelect an option: ");

                string choice = Console.ReadLine() ?? "";
                switch (choice)
                {
                    case "1": ManageDepartments(context); break;
                    case "2": ManageEmployees(context); break;
                    case "3": ManageProjects(context); break;
                    case "4": return;
                    default:
                        Console.WriteLine("Invalid selection. Press Enter to retry.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void ManageDepartments(CompanyContext context)
        {
            Console.Clear();
            Console.WriteLine("Department Management");
            Console.WriteLine("---------------------");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Edit");
            Console.WriteLine("3. Delete");
            Console.WriteLine("4. Display Departments (with Employees)");
            Console.WriteLine("5. Exit");
            Console.Write("\nSelect an option: ");
            var KeepRun = true;
            while (KeepRun)
            {
                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Enter Department Name: ");
                        string name = Console.ReadLine() ?? "";
                        Console.Write("Enter Department Location: ");
                        string loc = Console.ReadLine() ?? "";
                        context.Departments.Add(new Department { DepartmentName = name, DepartmentLocation = loc });
                        context.SaveChanges();
                        Console.WriteLine("Department added successfully!");
                        break;

                    case "2":
                        var deptMap = DisplayAndMapDepartments(context);
                        if (deptMap.Count == 0)
                        {
                            Console.WriteLine("\nNo departments available to edit. Press Enter to go back...");
                            Console.ReadLine();
                            break; 
                        }
                        Console.Write("\nSelect Department Serial No to edit: ");
                        if (int.TryParse(Console.ReadLine(), out int dSerial) && deptMap.TryGetValue(dSerial, out int dId))
                        {
                            var dept = context.Departments.Find(dId);
                            if (dept != null)
                            {
                                Console.WriteLine($"\nOld Name [{dept.DepartmentName}]. Enter new name (or press Enter to keep):");
                                string newName = Console.ReadLine() ?? "";
                                if (!string.IsNullOrWhiteSpace(newName)) dept.DepartmentName = newName;

                                Console.WriteLine($"Old Location [{dept.DepartmentLocation}]. Enter new location (or press Enter to keep):");
                                string newLoc = Console.ReadLine() ?? "";
                                if (!string.IsNullOrWhiteSpace(newLoc)) dept.DepartmentLocation = newLoc;

                                context.SaveChanges();
                                Console.WriteLine("Department updated successfully!");
                            }
                        }
                        break;

                    case "3":
                        var delDeptMap = DisplayAndMapDepartments(context);
                        if (delDeptMap.Count == 0) return;

                        Console.Write("\nSelect Department Serial No to DELETE: ");
                        if (int.TryParse(Console.ReadLine(), out int delSerial) && delDeptMap.TryGetValue(delSerial, out int delId))
                        {
                            var dept = context.Departments.Find(delId);
                            if (dept != null)
                            {
                                context.Departments.Remove(dept);
                                context.SaveChanges();
                                Console.WriteLine("Department deleted successfully! (Assigned employees' Dept_id was set to null).");
                            }
                        }
                        break;

                    case "4":
                        DisplayAndMapDepartments(context, includeEmployees: true);
                        break;
                    case "5":
                        KeepRun = false;
                        break;
                }
                //var keyPressed = Console.ReadKey();
                //if (keyPressed.Key == ConsoleKey.Enter || keyPressed.Key == ConsoleKey.Escape)
                //{
                //    KeepUp = false;
                //    Console.WriteLine("\nPress Enter to return to main menu...");
                //    Console.ReadLine();
                //}
                Console.WriteLine("------------------------------");
                Console.WriteLine("Choose an Option or 5 to Exit.");
                Console.WriteLine("------------------------------");

            }

        }
        static void ManageEmployees(CompanyContext context)
        {
            Console.Clear();
            Console.WriteLine("Employee Management");
            Console.WriteLine("-------------------");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. Edit Employee Menu Options");
            Console.WriteLine("3. Delete Employee");
            Console.WriteLine("4. Display Employees (with Details)");
            Console.WriteLine("5. Exit");
            Console.Write("\nSelect an option: ");
            var KeepRun = true;
            while (KeepRun)
            {
                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Enter Employee Name: ");
                        string empName = Console.ReadLine() ?? "";
                        context.Employees.Add(new Employee { EmployeeName = empName });
                        context.SaveChanges();
                        Console.WriteLine("Employee added successfully!");
                        break;

                    case "2":
                        var empMap = DisplayAndMapEmployees(context);
                        if (empMap.Count == 0) return;

                        Console.Write("\nSelect Employee Serial No to edit: ");
                        if (int.TryParse(Console.ReadLine(), out int eSerial) && empMap.TryGetValue(eSerial, out int eId))
                        {
                            var emp = context.Employees.Include(e => e.Projects).FirstOrDefault(e => e.EmployeeId == eId);
                            if (emp == null) return;

                            Console.WriteLine("\nWhat do you want to edit?");
                            Console.WriteLine("---------------------------");
                            Console.WriteLine("a. Edit Employee Name / Base Data");
                            Console.WriteLine("b. Assign Employee to Department");
                            Console.WriteLine("c. Assign Employee to Project");
                            Console.WriteLine("d. Remove Employee from Project");

                            Console.Write("Choice: ");
                            string subChoice = Console.ReadLine()?.ToLower() ?? "";

                            if (subChoice == "a")
                            {
                                Console.WriteLine($"Old Name [{emp.EmployeeName}]. Enter new name (or press Enter to keep):");
                                string newName = Console.ReadLine() ?? "";
                                if (!string.IsNullOrWhiteSpace(newName)) emp.EmployeeName = newName;
                            }
                            else if (subChoice == "b")
                            {
                                var depts = DisplayAndMapDepartments(context);
                                Console.Write("\nSelect Department Serial No to assign (or 0 to unassign): ");
                                if (int.TryParse(Console.ReadLine(), out int dSel))
                                {
                                    if (dSel == 0) emp.Dept_id = null;
                                    else if (depts.TryGetValue(dSel, out int dId)) emp.Dept_id = dId;
                                }
                            }
                            else if (subChoice == "c")
                            {
                                var projs = DisplayAndMapProjects(context);
                                Console.Write("\nSelect Project Serial No to ASSIGN: ");
                                if (int.TryParse(Console.ReadLine(), out int pSel) && projs.TryGetValue(pSel, out int pId))
                                {
                                    var proj = context.Projects.Find(pId);
                                    if (proj != null && !emp.Projects.Contains(proj)) emp.Projects.Add(proj);
                                }
                            }
                            else if (subChoice == "d")
                            {
                                if (emp.Projects.Count == 0) { Console.WriteLine("Employee is not on any project."); break; }

                                var currentProjMap = new Dictionary<int, int>();
                                int idx = 1;
                                Console.WriteLine("\nCurrent assigned projects:");
                                foreach (var p in emp.Projects)
                                {
                                    currentProjMap[idx] = p.ProjectId;
                                    Console.WriteLine($"[{idx++}] - {p.ProjectName}");
                                }
                                Console.Write("\nSelect Serial No to REMOVE: ");
                                if (int.TryParse(Console.ReadLine(), out int pRem) && currentProjMap.TryGetValue(pRem, out int remId))
                                {
                                    var proj = emp.Projects.FirstOrDefault(x => x.ProjectId == remId);
                                    if (proj != null) emp.Projects.Remove(proj);
                                }
                            }
                            context.SaveChanges();
                            Console.WriteLine("Employee structural records saved successfully!");
                        }
                        break;

                    case "3":
                        var delEmpMap = DisplayAndMapEmployees(context);
                        if (delEmpMap.Count == 0) return;

                        Console.Write("\nSelect Employee Serial No to DELETE: ");
                        if (int.TryParse(Console.ReadLine(), out int delESerial) && delEmpMap.TryGetValue(delESerial, out int delEId))
                        {
                            var emp = context.Employees.Find(delEId);
                            if (emp != null)
                            {
                                context.Employees.Remove(emp);
                                context.SaveChanges();
                                Console.WriteLine("Employee removed completely from application layers.");
                            }
                        }
                        break;

                    case "4":
                        DisplayAndMapEmployees(context, includeDetails: true);
                        break;
                    case "5":
                        KeepRun = false;
                        break;
                }
                Console.WriteLine("------------------------------");
                Console.WriteLine("Choose an Option or 5 to Exit.");
                Console.WriteLine("------------------------------");
            }
        }

        static void ManageProjects(CompanyContext context)
        {
            Console.Clear();
            Console.WriteLine("Project Management");
            Console.WriteLine("------------------");
            Console.WriteLine("1. Add Project");
            Console.WriteLine("2. Edit Project");
            Console.WriteLine("3. Delete Project");
            Console.WriteLine("4. Display Projects (with Team Members)");
            Console.WriteLine("5. Exit");
            Console.Write("\nSelect an option: ");
            var KeepRun = true;
            while (KeepRun)
            {
                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Enter Project Name: ");
                        string pName = Console.ReadLine() ?? "";
                        Console.Write("Enter Project Location: ");
                        string pLoc = Console.ReadLine() ?? "";
                        context.Projects.Add(new Project { ProjectName = pName, ProjectLocation = pLoc });
                        context.SaveChanges();
                        Console.WriteLine("Project built successfully!");
                        break;

                    case "2":
                        var projMap = DisplayAndMapProjects(context);
                        if (projMap.Count == 0) return;

                        Console.Write("\nSelect Project Serial No to edit: ");
                        if (int.TryParse(Console.ReadLine(), out int pSerial) && projMap.TryGetValue(pSerial, out int pId))
                        {
                            var proj = context.Projects.Include(p => p.Employees).FirstOrDefault(p => p.ProjectId == pId);
                            if (proj == null) return;

                            Console.WriteLine("\nWhat do you want to edit?");
                            Console.WriteLine("a. Edit Project Structural Metadata");
                            Console.WriteLine("b. Assign Existing Employee to this project");
                            Console.Write("Choice: ");
                            string subChoice = Console.ReadLine()?.ToLower() ?? "";

                            if (subChoice == "a")
                            {
                                Console.WriteLine($"Old Name [{proj.ProjectName}]. Enter new name (or press Enter to keep):");
                                string newName = Console.ReadLine() ?? "";
                                if (!string.IsNullOrWhiteSpace(newName)) proj.ProjectName = newName;

                                Console.WriteLine($"Old Location [{proj.ProjectLocation}]. Enter new location (or press Enter to keep):");
                                string newLoc = Console.ReadLine() ?? "";
                                if (!string.IsNullOrWhiteSpace(newLoc)) proj.ProjectLocation = newLoc;
                            }
                            else if (subChoice == "b")
                            {
                                var emps = DisplayAndMapEmployees(context);
                                Console.Write("\nSelect Employee Serial No to assign to this project: ");
                                if (int.TryParse(Console.ReadLine(), out int eSel) && emps.TryGetValue(eSel, out int eId))
                                {
                                    var emp = context.Employees.Find(eId);
                                    if (emp != null && !proj.Employees.Contains(emp)) proj.Employees.Add(emp);
                                }
                            }
                            context.SaveChanges();
                            Console.WriteLine("Project updates synchronized successfully!");
                        }
                        break;

                    case "3":
                        var delProjMap = DisplayAndMapProjects(context);
                        if (delProjMap.Count == 0) return;

                        Console.Write("\nSelect Project Serial No to DELETE: ");
                        if (int.TryParse(Console.ReadLine(), out int delPSerial) && delProjMap.TryGetValue(delPSerial, out int delPId))
                        {
                            var proj = context.Projects.Find(delPId);
                            if (proj != null)
                            {
                                context.Projects.Remove(proj);
                                context.SaveChanges();
                                Console.WriteLine("Project dropped successfully.");
                            }
                        }
                        break;

                    case "4":
                        DisplayAndMapProjects(context, includeEmployees: true);
                        break;
                    case "5":
                        KeepRun = false;
                        break;
                    default :
                        Console.WriteLine("Select Valid Choice");
                        break;
                }
                Console.WriteLine("------------------------------");
                Console.WriteLine("Choose an Option or 5 to Exit.");
                Console.WriteLine("------------------------------");
            }
           
        }
        private static Dictionary<int, int> DisplayAndMapDepartments(CompanyContext context, bool includeEmployees = false)
        {
            var map = new Dictionary<int, int>();
            var depts = includeEmployees ? context.Departments.Include(d => d.Employees).ToList() : context.Departments.ToList();

            Console.WriteLine("\nAvailable Departments");
            Console.WriteLine("---------------------");
            if (!depts.Any()) Console.WriteLine("[No Departments Registered Yet]");

            int serial = 1;
            foreach (var d in depts)
            {
                map[serial] = d.DepartmentId;
                Console.WriteLine($"Serial No: [{serial}] | Name: {d.DepartmentName} | Location: {d.DepartmentLocation}");
                if (includeEmployees)
                {
                    Console.WriteLine("     Team Members:");
                    if (!d.Employees.Any()) Console.WriteLine("     (Empty Department)");
                    foreach (var e in d.Employees) Console.WriteLine($"      - {e.EmployeeName}");
                }
                serial++;
            }
            return map;
        }

        private static Dictionary<int, int> DisplayAndMapEmployees(CompanyContext context, bool includeDetails = false)
        {
            var map = new Dictionary<int, int>();
            var emps = includeDetails ? context.Employees.Include(e => e.Department).Include(e => e.Projects).ToList() : context.Employees.ToList();

            Console.WriteLine("\nAvailable Employees");
            Console.WriteLine("---------------------");
            if (!emps.Any()) Console.WriteLine("[No Employees Registered Yet]");

            int serial = 1;
            foreach (var e in emps)
            {
                map[serial] = e.EmployeeId;
                string deptName = e.Department?.DepartmentName ?? "Unassigned";
                Console.WriteLine($"Serial No: [{serial}] | Name: {e.EmployeeName}");
                if (includeDetails)
                {
                    Console.WriteLine($"   -> Department: {deptName}");
                    Console.WriteLine("   -> Projects Enrolled:");
                    if (!e.Projects.Any()) Console.WriteLine("      (No Active Projects)");
                    foreach (var p in e.Projects) Console.WriteLine($"      * {p.ProjectName} ({p.ProjectLocation})");
                }
                serial++;
            }
            return map;
        }

        private static Dictionary<int, int> DisplayAndMapProjects(CompanyContext context, bool includeEmployees = false)
        {
            var map = new Dictionary<int, int>();
            var projs = includeEmployees ? context.Projects.Include(p => p.Employees).ToList() : context.Projects.ToList();

            Console.WriteLine("\nAvailable Projects");
            Console.WriteLine("---------------------");
            if (!projs.Any()) Console.WriteLine("[No Projects Registered Yet]");

            int serial = 1;
            foreach (var p in projs)
            {
                map[serial] = p.ProjectId;
                Console.WriteLine($"Serial No: [{serial}] | Name: {p.ProjectName} | Target Site: {p.ProjectLocation}");
                if (includeEmployees)
                {
                    Console.WriteLine("   -> Active Staff Roster:");
                    if (!p.Employees.Any()) Console.WriteLine("      (No Staff Assigned)");
                    foreach (var e in p.Employees) Console.WriteLine($"      - {e.EmployeeName}");
                }
                serial++;
            }
            return map;
        }
    }
}