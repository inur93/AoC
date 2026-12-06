namespace Utils;

public record Vector(long X, long Y)
{
    public Vector Add(Vector other)
    {
        return new Vector(other.X + X, other.Y + Y);
    }
    public Vector Add(int x, int y)
    {
        return new Vector(this.X + x, this.Y + y);
    }
    public Vector RotateRight()
    {
        return new Vector(-Y, X);
    }
    public Vector Sub(Vector vector)
    {
        return new Vector(X - vector.X, Y - vector.Y);
    }
    public T Value<T>(T[][] map)
    {
        return map[X][Y];
    }
    public bool InBounds<T>(T[][] map)
    {
        return X >= 0 && X < map.Length && Y >= 0 && Y < map[0].Length;
    }
}
