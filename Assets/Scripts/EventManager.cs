////
///The Evenmanager class to perform any actions within game.
///

using System;
using System.Collections.Generic;

public interface IEvent
{
}

/// <summary>
/// Type of events which can be scalable as per the requirement
/// </summary>
public interface IEvents 
{
    void Subscribe<T>(Action<T> callback) where T : IEvent;
    void Unsubscribe<T>(Action<T> callback) where T : IEvent;
    void Publish<T>(T eventData) where T : IEvent;
}

public class EventManager : IEvents
{
    private readonly Dictionary<Type, Delegate> _subscribers
       = new Dictionary<Type, Delegate>();

    /// <summary>
    /// Subscribe to this event to perform actions based on the requirement
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="callback"></param>
    public void Subscribe<T>(Action<T> callback) where T : IEvent
    {
        var type = typeof(T);

        if (_subscribers.TryGetValue(type, out var existing))
        {
            _subscribers[type] = Delegate.Combine(existing, callback);
        }
        else
        {
            _subscribers[type] = callback;
        }
    }

    /// <summary>
    /// Unsubscrib to the events which u have already subribed in destory to avoid memory leaks
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="callback"></param>
    public void Unsubscribe<T>(Action<T> callback) where T : IEvent
    {
        var type = typeof(T);

        if (!_subscribers.TryGetValue(type, out var existing))
            return;

        var current = Delegate.Remove(existing, callback);

        if (current == null)
            _subscribers.Remove(type);
        else
            _subscribers[type] = current;
    }

    /// <summary>
    /// Publish the events which u have subsribed for
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="eventData"></param>
    public void Publish<T>(T eventData) where T : IEvent
    {
        var type = typeof(T);

        if (_subscribers.TryGetValue(type, out var existing))
        {
            if (existing is Action<T> callback)
            {
                callback.Invoke(eventData);
            }
        }
    }
}
