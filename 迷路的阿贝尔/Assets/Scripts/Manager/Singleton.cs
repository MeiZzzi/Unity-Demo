using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System;
using UnityEngine;

public abstract class Singleton<T> where T : Singleton<T>
{
    private static T _instance;
    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = Activator.CreateInstance(typeof(T), true) as T;
            }
            return _instance;
        }
    }
}