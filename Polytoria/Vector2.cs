using System;

namespace ConsoleAppSigma;

public class Vector2 // Some text taken from https://v2docs.polytoria.com/api/types/types/Vector2/ for comments
{
    float x;
    float y;

    // Shorthands
    public static Vector2 Down() {return new() {x = 0, y = -1};} // Shorthand for Vector2.New(0, -1)
    public static Vector2 Left() {return new() {x = -1, y = 0};} // Shorthand for Vector2.New(-1, 0)
    public static Vector2 One() {return new() {x = 1, y = 1};} // Shorthand for Vector2.New(1, 1)
    public static Vector2 Zero() {return new() {x = 0, y = 0};} // Shorthand for Vector2.New(0, 0)
    public static Vector2 Right() {return new() {x = 1, y = 0};} // Shorthand for Vector2.New(1, 0)
    public static Vector2 Up() {return new() {x = 0, y = 1};} // Shorthand for Vector2.New(0, 1)
        
    // Constructors
    public static Vector2 New()
    {
        return new() 
        {
            x = 0,
            y = 0
        };
    }
    
    public static Vector2 New(float data)
    {
        return new() 
        {
            x = data,
            y = data
        };
    }   

    public static Vector2 New(float X, float Y)
    {
        return new() 
        {
            x = X,
            y = Y
        };
    }   


    // Metamethods



    // Methods
   /* public static float Distance(Vector2 from, Vector2 to)
    {
        return MathF.Sqrt()
    }

    */
    // Functions




    static void Main(string[] args)
    {
        Vector2 vector2 = Vector2.New(3,5);
        Console.WriteLine(vector2.y);
    }

}
