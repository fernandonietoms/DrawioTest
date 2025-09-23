using UnityEngine;

namespace Company.BusinessProcess
{
  public class Task
  {
    public enum TaskType
    {
      Activity,
      Process,
      Automatic
    }
    
    [SerializeField] TaskType type;
    public TaskType Type { get { return type; } }
    [SerializeField] Process process;
    public Process Process { get { return process; } }
    [SerializeField] WorkStation workStation;
    public WorkStation WorkStation { get { return workStation; } }
    [SerializeField] string description;
    public string Description { get { return description; } }
    [SerializeField] Tool tool;
    public Tool Tool { get { return tool; } }
    [SerializeField] string id;
    public string ID { get { return id; } set { id = value; }}
    [SerializeField] TaskParameters input;
    public TaskParameters Input { get { return input; } }
    [SerializeField] TaskParameters output;
    public TaskParameters Output { get { return output; } }

    public Task(Process parentProcess, WorkStation stationInCharge, string taskDescription, Tool usedTool, TaskParameters taskInput, TaskParameters taskOutput)
    {
      type = TaskType.Activity;
      process = parentProcess;
      workStation = stationInCharge;
      description = taskDescription;
      tool = usedTool;
      input = taskInput;
      output = taskOutput;
    }

    public Task(Process parentProcess, string taskDescription, taskInput, TaskParameters taskOutput)
    {
      type = TaskType.Process;
      process = parentProcess;
      description = taskDescription;
      input = taskInput;
      output = taskOutput;
    }

    public Task(Process parentProcess, Tool automaticProcess, string automatizationDescription, TaskParameters taskInput, TaskParameters taskOutput)
    {
      type = TaskType.Automatic;
      tool = automaticProcess;
      description = automatizationDescription;
      input = taskInput;
      output = taskOutput;
    }
  }
}
