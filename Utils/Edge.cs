namespace Utils;

public record Edge(Vector A, Vector B)
{
    public double Length { get; } = Math.Round(Math.Sqrt(Math.Pow(A.X - B.X, 2) + Math.Pow(A.Y - B.Y, 2)), 2);
}
