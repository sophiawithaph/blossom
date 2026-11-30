namespace Blossom.Engine;

public struct Vec : IEquatable<Vec>
{
    public float Horizontal { get; set; }
    public float Vertical { get; set; }

    public Vec() { }

    public Vec(float h, float v)
    {
        Horizontal = h;
        Vertical = v;
    }

    public readonly Vec Normalized
    {
        get {
            if (Horizontal == 0f && Vertical == 0f)
                return Zero;

            var length = Math.Sqrt(Horizontal * Horizontal + Vertical * Vertical);

            if (length == 0f)
                return Zero;

            var x = Horizontal / length;
            var y = Vertical / length;

            return new Vec((float)x, (float)y);
        }
    }

    public readonly float Length => MathF.Sqrt(Horizontal * Horizontal + Vertical * Vertical);

    public static float Distance(Vec from, Vec to)
    {
        var vector = to - from;
        return vector.Length;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null || GetType() != obj.GetType())
            return false;

        if (obj is not Vec other)
            return false;

        return Horizontal.Equals(other.Horizontal) && Vertical.Equals(other.Vertical);
    }
    
    public bool Equals(Vec other)
    {
        return Horizontal.Equals(other.Horizontal) && Vertical.Equals(other.Vertical);
    }

    public readonly override int GetHashCode()
    {
        return HashCode.Combine(Horizontal, Vertical);
    }

    public static Vec Zero => new(0, 0);
    public static Vec One => new(1, 1);

    public static Vec Left => new(-1, 0);
    public static Vec Right => new(1, 0);
    public static Vec Up => new(0, -1);
    public static Vec Down => new(0, 1);

    public static Vec operator +(Vec v1, Vec v2)
    {
        return new Vec(v1.Horizontal + v2.Horizontal, v1.Vertical + v2.Vertical);
    }

    public static Vec operator -(Vec v1, Vec v2)
    {
        return new Vec(v1.Horizontal - v2.Horizontal, v1.Vertical - v2.Vertical);
    }

    public static Vec operator *(Vec v, float scalar)
    {
        return new Vec(v.Horizontal * scalar, v.Vertical * scalar);
    }

    public static Vec operator *(float scalar, Vec v)
    {
        return v * scalar;
    }

    public static Vec operator *(Vec v, int scalar)
    {
        return v * (float)scalar;
    }

    public static Vec operator *(int scalar, Vec v)
    {
        return v * scalar;
    }

    public static Vec operator *(Vec v1, Vec v2)
    {
        return new Vec(v1.Horizontal * v2.Horizontal, v1.Vertical * v2.Vertical);
    }

    public static Vec operator /(Vec v, float scalar)
    {
        return new Vec(v.Horizontal / scalar, v.Vertical / scalar);
    }

    public static Vec operator /(Vec v, int scalar)
    {
        return v / (float)scalar;
    }

    public static Vec operator /(Vec v1, Vec v2)
    {
        return new Vec(v1.Horizontal / v2.Horizontal, v1.Vertical / v2.Vertical);
    }

    public static bool operator ==(Vec left, Vec right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Vec left, Vec right)
    {
        return !left.Equals(right);
    }
}