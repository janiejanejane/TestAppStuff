using System;


namespace Polytoria;
using Polytoria.Datamodel;


public class Project
{
    static void Main(string[] args)
    {
        Bee Jerry = Bee.New();
        Jerry.AddTag("Worker");
        Console.WriteLine(Jerry.HasTag("Worker"));
    }
}