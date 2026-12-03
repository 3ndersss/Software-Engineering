using System;
using System.Collections.Generic;

// Observer interface
public interface ISubscriber
{
    void UpdateUI(string message);
}

// Event publisher
public class EventManager
{
    private readonly List<ISubscriber> subscribers =
        new List<ISubscriber>();

    public void Subscribe(ISubscriber subscriber)
    {
        if (!subscribers.Contains(subscriber))
        {
            subscribers.Add(subscriber);
        }
    }

    public void Unsubscribe(ISubscriber subscriber)
    {
        subscribers.Remove(subscriber);
    }

    public void Notify(string message)
    {
        foreach (ISubscriber subscriber in subscribers)
        {
            subscriber.UpdateUI(message);
        }
    }
}

// UI subscriber
public class GameUI : ISubscriber
{
    public void UpdateUI(string message)
    {
        Console.WriteLine("[UI] " + message);
    }
}

// Console logger subscriber
public class GameLogger : ISubscriber
{
    public void UpdateUI(string message)
    {
        Console.WriteLine("[LOG] " + message);
    }
}

// Player inventory
public class Inventory
{
    private readonly EventManager eventManager;

    public Inventory(EventManager eventManager)
    {
        this.eventManager = eventManager;
    }

    public void PickUpItem(string item)
    {
        eventManager.Notify(
            "Player picked up: " + item);
    }
}