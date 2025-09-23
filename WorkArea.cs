using UnityEngine;

namespace Company.Hierarchy.Location
{
  public class WorkArea
  {
    [SerializeField] WorkStation manager = new WorkStation();
    public WorkStation Manager { get { return manager; } }
    
    Dictionary<string, WorkStation> workStations = new Dictionary<string, WorkStation>();

    #region Manager
    /// <summary>
    /// Assign an Employee to the Manager WorkStation of the area
    /// </summary>
    /// <param name="newManager">New Employee to be the Manager</param>
    public void SetManager(Employee newManager)
    {
      manager.AssignEmployee(newManager);
    }
    #endregion
    #region AddWorkStation
    /// <summary>
    /// Assign an Employee to the Manager WorkStation
    /// </summary>
    /// <param name="employee">New Employee to be assigned</param>
    public void AddWorkStation(string workStationName)
    {
      if (!workStations.ContainKey(workStationName))
      {
        WorkStation newWorkStation = new WorkStation();
        newWorkStation.Name;
        workStations.Add(workStationName, newWorkStation);
      }
      else 
      {
        // Show Error message
      }
    }
    #endregion
  }
}
