namespace WorldsAdrift.Domain.Items;

public readonly record struct GridArea(int X, int Y, int Width, int Height)
{
    public static GridArea Of(ItemType type, GridPosition position) => position.IsRotated
        ? new GridArea(position.X, position.Y, type.Height, type.Width)
        : new GridArea(position.X, position.Y, type.Width, type.Height);

    public bool Contains(GridArea other) =>
        other.X >= X && other.Y >= Y && other.X + other.Width <= X + Width && other.Y + other.Height <= Y + Height;

    public bool Overlaps(GridArea other) =>
        X < other.X + other.Width && other.X < X + Width && Y < other.Y + other.Height && other.Y < Y + Height;
}
