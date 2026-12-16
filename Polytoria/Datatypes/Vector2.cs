using System;

namespace Polytoria.Datatypes;

public class Vector2(float x, float y)
 // Some text taken from https://v2docs.polytoria.com/api/types/types/Vector2/ for comments
{
    public float x {get; set;} = x; 
    public float y {get; set;} = y; 
    float Magnitude => MathF.Sqrt(x * x + y * y);
    float SqrMagnitude => x * x + y * y;
    public Vector2 Normalized => Magnitude == 0 ? Vector2.Zero : Vector2.New(x / Magnitude, y / Magnitude);

    // Shorthands
    public static readonly Vector2 Down = New(0, -1); // Shorthand for Vector2.New(0, -1)
    public static readonly Vector2 Left = New(-1, 0); // Shorthand for Vector2.New(-1, 0)
    public static readonly Vector2 One = New(1, 1); // Shorthand for Vector2.New(1, 1)
    public static readonly Vector2 Zero = New(0, 0); // Shorthand for Vector2.New(0, 0)
    public static readonly Vector2 Right = New(1, 0); // Shorthand for Vector2.New(1, 0)
    public static readonly Vector2 Up = New(0, 1); // Shorthand for Vector2.New(0, 1)
    
        // Constructors
    public static Vector2 New() => new(0, 0);
    public static Vector2 New(float data) => new(data, data);
    public static Vector2 New(float X, float Y) => new(X, Y);
    public static Vector2 New(Vector3 vec3) => new(vec3.x, vec3.y);

    // Metamethods
    public static Vector2 operator +(Vector2 a, float d) => new(a.x + d, a.y + d);
    public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.x + b.x, a.y + b.y);
    public static Vector2 operator -(Vector2 a) => new(-a.x, -a.y);
    public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.x - b.x, a.y - b.y);
    public static Vector2 operator *(Vector2 a, float d) => new(a.x * d, a.y * d);
    public static Vector2 operator *(float d, Vector2 a) => new(a.x * d, a.y * d);
    public static Vector2 operator *(Vector2 a, Vector2 b) => new(a.x * b.x, a.y * b.y);  
    public static Vector2 operator /(Vector2 a, float d) => new(a.x / d, a.y / d); 
    public static Vector2 operator /(Vector2 a, Vector2 b) => new(a.x / b.x, a.y / b.y); 
    public override string ToString() => $"<Vector2: {x}, {y}>";

    // Methods
    


    // Functions
    public static float Distance(Vector2 a, Vector2 b) => MathF.Sqrt(MathF.Pow(a.x - b.x, 2) + MathF.Pow(a.y - b.y, 2));

   
}


