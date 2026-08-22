using System;

namespace FlipFlopFreddy.Domain
{
    public readonly struct BoardSize : IEquatable<BoardSize>
    {
        public BoardSize(int width, int height)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));

            Width = width;
            Height = height;
        }

        public int Width { get; }
        public int Height { get; }
        public int PanelCount => checked(Width * Height);

        public bool Contains(PanelCoordinate coordinate) =>
            coordinate.X >= 0 && coordinate.X < Width &&
            coordinate.Y >= 0 && coordinate.Y < Height;

        public bool Equals(BoardSize other) => Width == other.Width && Height == other.Height;
        public override bool Equals(object obj) => obj is BoardSize other && Equals(other);
        public override int GetHashCode() => (Width * 397) ^ Height;
    }
}
