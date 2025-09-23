using UnityEngine;

namespace Company.BusinessProcess
{
  public class Process
  {
    [SerializeField] Process parent;
    [SerializeField] string id;
    public string ID { get { if (parent != null) return parent.ID + "." + id; else return id;} }
    [SerializeField] string name;
    public string Name { get { return name; } }
    
    Dictionary<int, Nodes> flowchart = new Dictionary<int, Nodes>();

  }
}
