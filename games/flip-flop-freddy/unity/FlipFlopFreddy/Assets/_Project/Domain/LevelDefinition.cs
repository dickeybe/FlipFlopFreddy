using System;
using System.Collections.Generic;

namespace FlipFlopFreddy.Domain
{
    public readonly struct AuthoredPanel
    {
        public AuthoredPanel(PanelCoordinate coordinate, PanelContent content)
        {
            Coordinate = coordinate;
            Content = content;
        }

        public PanelCoordinate Coordinate { get; }
        public PanelContent Content { get; }
    }

    public sealed class LevelDefinition
    {
        private readonly PanelContent[] contents;

        public LevelDefinition(
            int schemaVersion,
            LevelId id,
            LevelVersion version,
            BoardSize boardSize,
            int initialFlips,
            float previewSeconds,
            IReadOnlyList<AuthoredPanel> panels)
        {
            if (schemaVersion != 1) throw new ArgumentOutOfRangeException(nameof(schemaVersion), "Only schema version 1 is supported.");
            if (initialFlips < 0) throw new ArgumentOutOfRangeException(nameof(initialFlips));
            if (previewSeconds < 0 || float.IsNaN(previewSeconds) || float.IsInfinity(previewSeconds))
                throw new ArgumentOutOfRangeException(nameof(previewSeconds));
            if (panels == null) throw new ArgumentNullException(nameof(panels));
            if (panels.Count != boardSize.PanelCount)
                throw new ArgumentException("Level data must contain exactly one entry for every board coordinate.", nameof(panels));

            contents = new PanelContent[boardSize.PanelCount];
            var occupied = new bool[boardSize.PanelCount];
            var keyCount = 0;
            var exitCount = 0;

            for (var i = 0; i < panels.Count; i++)
            {
                var panel = panels[i];
                if (!boardSize.Contains(panel.Coordinate))
                    throw new ArgumentException($"Panel coordinate {panel.Coordinate} is outside the board.", nameof(panels));
                if (!Enum.IsDefined(typeof(PanelContent), panel.Content))
                    throw new ArgumentException($"Unknown panel content at {panel.Coordinate}.", nameof(panels));

                var index = ToIndex(panel.Coordinate, boardSize);
                if (occupied[index])
                    throw new ArgumentException($"Duplicate panel coordinate {panel.Coordinate}.", nameof(panels));

                occupied[index] = true;
                contents[index] = panel.Content;
                if (panel.Content == PanelContent.Key) keyCount++;
                if (panel.Content == PanelContent.Exit) exitCount++;
            }

            if (keyCount != 1) throw new ArgumentException("A level must contain exactly one Key.", nameof(panels));
            if (exitCount != 1) throw new ArgumentException("A level must contain exactly one Exit.", nameof(panels));

            SchemaVersion = schemaVersion;
            Id = id;
            Version = version;
            BoardSize = boardSize;
            InitialFlips = initialFlips;
            PreviewSeconds = previewSeconds;
        }

        public int SchemaVersion { get; }
        public LevelId Id { get; }
        public LevelVersion Version { get; }
        public BoardSize BoardSize { get; }
        public int InitialFlips { get; }
        public float PreviewSeconds { get; }

        public PanelContent ContentAt(PanelCoordinate coordinate)
        {
            if (!BoardSize.Contains(coordinate)) throw new ArgumentOutOfRangeException(nameof(coordinate));
            return contents[ToIndex(coordinate, BoardSize)];
        }

        private static int ToIndex(PanelCoordinate coordinate, BoardSize size) =>
            checked((coordinate.Y * size.Width) + coordinate.X);
    }
}
