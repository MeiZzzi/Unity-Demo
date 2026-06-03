using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using Newtonsoft.Json;

public static class LocalConfig
{
    private readonly static string dataPath = Application.persistentDataPath + "/User";
    private readonly static Dictionary<string, object> datas = new();

    public static void SaveData<T>(T data)
    {
        if (!Directory.Exists(dataPath))
        {
            Directory.CreateDirectory(dataPath);
        }
        datas[typeof(T).Name] = data;
        string jsonData = JsonConvert.SerializeObject(data);
        File.WriteAllText(dataPath + string.Format("/{0}.json", typeof(T).Name), jsonData);
    }
    public static T LoadData<T>()
    {
        if (datas.TryGetValue(typeof(T).Name, out object value))
        {
            return (T)value;
        }
        string path = dataPath + string.Format("/{0}.json", typeof(T).Name);
        if (File.Exists(path))
        {
            string jsonData = File.ReadAllText(path);
            T data = JsonConvert.DeserializeObject<T>(jsonData);
            datas[typeof(T).Name] = data;
            return data;
        }
        return default(T);
    }
}