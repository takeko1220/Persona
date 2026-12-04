using Newtonsoft.Json;
using System;
using UnityEngine;

public class JsonDataLoader : MonoBehaviour
{
    [SerializeField] public TextAsset unitJson;
    [SerializeField] public TextAsset skillJson;


    /// <summary>
    /// Json‚Ì–|–ó‚ğs‚¤
    /// </summary>
    /// <typeparam name="T">Jsonƒtƒ@ƒCƒ‹‚ğ–|–ó‚µ‚½‚ÌŒ^</typeparam>
    /// <param name="jsonFile">–|–ó‚µ‚½‚¢TextAsset</param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException">ˆø”‚ªnull</exception>
    /// <exception cref="InvalidOperationException">Json‚Ì•ÏŠ·‚É¸”s</exception>
    public T LoadJson<T>(TextAsset jsonFile)
    {
        if (jsonFile == null)
        {
            throw new ArgumentNullException(nameof(jsonFile));
        }

        T data = JsonConvert.DeserializeObject<T>(jsonFile.text);

        if (data == null)
        {
            throw new InvalidOperationException(
                $"JSON‚Ì•ÏŠ·‚É¸”s‚µ‚Ü‚µ‚½: {jsonFile.name}");
        }

        return data;
    }
}
