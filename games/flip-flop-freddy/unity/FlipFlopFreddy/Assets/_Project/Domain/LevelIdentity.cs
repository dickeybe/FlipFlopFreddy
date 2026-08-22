using System;

namespace FlipFlopFreddy.Domain
{
    public readonly struct LevelId : IEquatable<LevelId>
    {
        public LevelId(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("A level ID is required.", nameof(value));
            Value = value;
        }

        public string Value { get; }
        public bool Equals(LevelId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is LevelId other && Equals(other);
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);
        public override string ToString() => Value;
    }

    public readonly struct LevelVersion : IEquatable<LevelVersion>
    {
        public LevelVersion(int value)
        {
            if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value));
            Value = value;
        }

        public int Value { get; }
        public bool Equals(LevelVersion other) => Value == other.Value;
        public override bool Equals(object obj) => obj is LevelVersion other && Equals(other);
        public override int GetHashCode() => Value;
        public override string ToString() => Value.ToString();
    }
}
