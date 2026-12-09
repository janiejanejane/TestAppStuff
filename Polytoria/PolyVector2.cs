using System;

namespace ConsoleAppSigma;

public readonly record struct Vector2(float x, float y)
 // Some text taken from https://v2docs.polytoria.com/api/types/types/Vector2/ for comments
{
    float Magnitude => MathF.Sqrt(x * x + y * y);
    float SqrMagnitude => x * x + y * y;

    // Shorthands
    public static readonly Vector2 Down = New(0, -1); // Shorthand for Vector2.New(0, -1)
    public static readonly Vector2 Left = New(-1, 0); // Shorthand for Vector2.New(-1, 0)
    public static readonly Vector2 One = New(1, 1); // Shorthand for Vector2.New(1, 1)
    public static readonly Vector2 Zero = New(0, 0); // Shorthand for Vector2.New(0, 0)
    public static readonly Vector2 Right = New(1, 0); // Shorthand for Vector2.New(1, 0)
    public static readonly Vector2 Up = New(0, 1); // Shorthand for Vector2.New(0, 1)
    
    // Constructors
    public static Vector2 New() => new() {x = 0, y = 0};
    public static Vector2 New(float data) => new() {x = data, y = data};
    public static Vector2 New(float X, float Y) => new() {x = X, y = Y};
    public static Vector2 New(bool d) => new() {x = d ? 1 : 0, y = d ? 1 : 0}; 
    public static Vector2 New(bool X, bool Y) => new() {x = X ? 1 : 0, y = Y ? 1 : 0};
    public static Vector2 New(float d, bool X, bool Y) => new() {x = X ? d : 0, y = Y ? d : 0};
    public static Vector2 New(float X, float Y, bool XBool, bool YBool) => new() {x = XBool ? X : 0, y = YBool ? Y : 0};

    // Metamethods
    public static Vector2 operator +(Vector2 a, float d) => new(a.x + d, a.y + d);
    public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.x + b.x, a.y + b.x);
    public static Vector2 operator -(Vector2 a) => new(-a.x, -a.y);
    public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.x - b.x, a.y - b.y);
    public static Vector2 operator *(Vector2 a, float d) => new(a.x * d, a.y * d);
    public static Vector2 operator *(float d, Vector2 a) => new(a.x * d, a.y * d);
    public static Vector2 operator *(Vector2 a, Vector2 b) => new(a.x * b.x, a.y * b.x);  
    public static Vector2 operator /(Vector2 a, float d) => new(a.x / d, a.y / d); 
    public static Vector2 operator /(Vector2 a, Vector2 b) => new(a.x / b.x, a.y / b.y); 

    // Methods
    public Vector2 Normalized => Magnitude == 0 ? Vector2.Zero : Vector2.New(x / Magnitude, y / Magnitude);


    // Functions
    public static float Distance(Vector2 a, Vector2 b) => MathF.Sqrt(MathF.Pow(a.x - b.x, 2) + MathF.Pow(a.y - b.y, 2));





    static void Main(string[] args)
    {
        Vector2 A = Vector2.New(true);
        Console.WriteLine(A.x);
    }

}
