using System;

namespace  Polytoria;

class project
{
    static void Main(string[] args)
    {
        Vector2 v = Vector2.New(5, 8);
        Vector3 t = Vector3.New(v + 3);
        Console.WriteLine(v);
        Console.WriteLine(t);
    }
}