using System.Collections.Generic;
using UnityEngine.Events;
using EventManagerInfo;

namespace EventManagerInfo
{
    public class BaseEventInfo
    {
    }
    public class EventInfo<T> : BaseEventInfo
    {
        public UnityAction<T> action;
    }
    public class EventInfo : BaseEventInfo
    {
        public UnityAction action;
    }
}
public static class EventManager
{
    private static Dictionary<EventName, BaseEventInfo> eventDic = new Dictionary<EventName, BaseEventInfo>();

    public static void AddEventListener(EventName name, UnityAction action)
    {
        if (eventDic.ContainsKey(name))
        {
            (eventDic[name] as EventInfo).action += action;
        }
        else
        {
            eventDic.Add(name, new EventInfo() { action = action });
        }
    }
    public static void AddEventListener<T>(EventName name, UnityAction<T> action)
    {
        if (eventDic.ContainsKey(name))
        {
            (eventDic[name] as EventInfo<T>).action += action;
        }
        else
        {
            eventDic.Add(name, new EventInfo<T>() { action = action });
        }
    }
    public static void RemoveEventListener(EventName name, UnityAction action)
    {
        if (eventDic.ContainsKey(name))
        {
            (eventDic[name] as EventInfo).action -= action;
        }
    }
    public static void TriggerEventListener(EventName name)
    {
        if (eventDic.ContainsKey(name))
        {
            (eventDic[name] as EventInfo).action.Invoke();
        }
    }
    public static void TriggerEventListener<T>(EventName name, T para)
    {
        if (eventDic.ContainsKey(name))
        {
            (eventDic[name] as EventInfo<T>).action.Invoke(para);
        }
    }
    public static void RemoveEevnetAllListeners(EventName name)
    {
        if (eventDic.ContainsKey(name))
        {
            eventDic.Remove(name);
        }
    }
    public static void Clear()
    {
        eventDic.Clear();
    }
}