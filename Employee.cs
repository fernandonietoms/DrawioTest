using UnityEngine;

namespace Company.Hierarchy
{
  public class Employee
  {
    [SerializeField] string name;
    public string Name { get { return name; } set { name = value; } }
    
    [SerializeField] WorkStation workStation;
    public WorkStation WorkStation { get { return workStation; } set { workStation = value; } }
  }
}
