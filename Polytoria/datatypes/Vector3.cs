using System;


namespace Polytoria;

public readonly record struct Vector3(float x, float y, float z)
 // Some text taken from https://v2docs.polytoria.com/api/types/types/Vector3/ for comments
{
    float Magnitude => MathF.Sqrt(x * x + y * y + z * z);
    float SqrMagnitude => x * x + y * y + z * z;

    // Shorthands
    public static readonly Vector3 Forward = New(0, 0, -1); // Shorthand for Vector3.New(0, 0, -1)
    public static readonly Vector3 Back = New(0, 0, 1);
    public static readonly Vector3 Down = New(0, -1, 0);
    public static readonly Vector3 Left = New(-1, 0, 0);
    public static readonly Vector3 One = New(1, 1, 1);
    public static readonly Vector3 Zero = New(0, 0, 0);
    public static readonly Vector3 Right = New(1, 0, 0);
    public static readonly Vector3 Up = New(0, 1, 0);
    
    // Constructors
    public static Vector3 New() => new(0, 0, 0);
    public static Vector3 New(float d) => new(d, d, d);
    public static Vector3 New(float x, float y) => new(x, y, 0);
    public static Vector3 New(float x, float y, float z) => new(x, y, z);
    public static Vector3 New(Vector2 vec2) => new(vec2.x, vec2.y, 0);
    
    // Metamethods


    // Methods
    public Vector3 Normalized => Magnitude == 0 ? Vector3.Zero : Vector3.New(x / Magnitude, y / Magnitude, z / Magnitude);


    // Functions




}
