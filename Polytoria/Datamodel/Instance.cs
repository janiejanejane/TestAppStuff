using System;
using System.Collections.Generic;
using Polytoria.Datatypes;

namespace Polytoria.Datamodel;


public class Instance
{
    public Instance Parent {get; set;}
    public List<string> Tags { get; } = new();
    public readonly string name;
    public void AddTag(string tag) => Tags.Add(tag);
    public void RemoveTag(string tag) => Tags.Remove(tag);

    public bool HasTag(string tag) 
    {
        foreach (string Tag in Tags)
        {
            if (tag == Tag)
                return true;
              
        }

        return false;
    }

    public static Instance New() => new();

}
