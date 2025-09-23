using UnityEngine;

namespace Company.Hierarchy.Location
{
  public class WorkStation
  {
    [SerializeField] WorkArea area;
    public WorkArea { get { return area; } set { area = value; } }
    [SerializeField] string name;
    public string Name { get { return name; } set { name = value; } }

    [SerializeField] Employee assignedEmployee;
    public string AssignedEmployee { get { return assignedEmployee; } }
    Employee replacementEmployee; // Temporal to replace assignedEmployee

    #region Assign Worker
    /// <summary>
    /// Assign an Employee to the work
    /// </summary>
    /// <param name="employee">New Employee to be assigned</param>
    public void AssignEmployee (Employee employee)
    {
      // Assign the employee if the station is empty
      if (assignedEmployee == null)
      {
        assignedEmployee = employee;
        Debug.Log(employee.Name " set to Work Station: " + name);
      }
      // Ask to replace the employee if there is another employee assigned
      else 
      {
        AskToReplaceEmployee(employee);
      }
    }
    #endregion
    #region Replace Worker
    /// <summary>
    /// Ask the user if want to replace or not the actual Employee in the WorkStation. It is called when an Employee is assigned to the WorkStation and there is anorther Employee assigned
    /// </summary>
    /// <param name="employee">New Employee that will replace the actual one</param>
    void AskToReplaceEmployee(Employee employee)
    {
      Debug.Log("Do you want to replace " + assignedEmployee.Name + " in the workstation with " + employee.Name + "?");
      replacementEmployee = employee;
      // TODO: Show visual to accept or decline new employee
    }

    /// <summary>
    /// Answer to accept or decline the worker replacement
    /// </summary>
    /// <param name="response">[true]: Replace Employee | [false]: Don't replace it</param>
    public void ResponseReplacement(bool response)
    {
      if (response)
      {
        assignedEmployee = replacementEmployee;
        Debug.Log(employee.Name " set to Work Station: " + name);
      }
      replacementEmployee = null;
    }
    #endregion
  }
}
