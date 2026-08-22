using System;

namespace FlipFlopFreddy.Domain
{
    public readonly struct PanelCoordinate : IEquatable<PanelCoordinate>
    {
        public PanelCoordinate(int x, int y)
        {
            X = x;
            Y = y;
        }

        public int X { get; }
        public int Y { get; }

        public bool Equals(PanelCoordinate other) => X == other.X && Y == other.Y;
        public override bool Equals(object obj) => obj is PanelCoordinate other && Equals(other);
        public override int GetHashCode() => (X * 397) ^ Y;
        public override string ToString() => $"({X}, {Y})";

        public static bool operator ==(PanelCoordinate left, PanelCoordinate right) => left.Equals(right);
        public static bool operator !=(PanelCoordinate left, PanelCoordinate right) => !left.Equals(right);
    }
}
