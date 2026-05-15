using System;
using System.Collections.Generic;
using UnityEngine;

public class Locator
{
    public Locator()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }
    public static Locator Instance;

    public void Register<T>(T component)
    {
        _services[typeof(T)] = component;
    }

    public T Resolve<T>()
    {
        if (_services.TryGetValue(typeof(T), out var service))
        {
            return (T)service;
        }
        
        throw new Exception($"{service}が登録されていません。");
    }

    public void Clear()
    {
        _services.Clear();
    }

    private Dictionary<Type, object> _services = new Dictionary<Type, object>();

}