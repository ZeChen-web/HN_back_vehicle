using System.Collections.Concurrent;
using Autofac;
using Autofac.Core;
using HybirdFrameworkCore.Autofac;

namespace HybirdFrameworkCore.AutoTask;

public class TaskInit
{
    public static readonly ConcurrentDictionary<string, ITask> TaskMap = new();

    public static void Init()
    {
        var list = new List<Type>();
        foreach (var reg in AppInfo.Container.ComponentRegistry.Registrations)
        foreach (var service in reg.Services)
            if (service is TypedService ts)
            {
                if (ts.ServiceType.GetInterface(nameof(ITask)) != null)
                {
                    list.Add(ts.ServiceType);
                }
            }

        foreach (Type type in list)
        {
            var resolve = AppInfo.Container.Resolve(type);
            ITask task = (ITask)resolve;
            if (TaskMap.TryGetValue(task.Name(), out var exist))
            {
                throw new ArgumentException($"same task name already added {exist.GetType()}");
            }

            TaskMap.TryAdd(task.Name(), task);
            task.Start();
        }
    }
}
