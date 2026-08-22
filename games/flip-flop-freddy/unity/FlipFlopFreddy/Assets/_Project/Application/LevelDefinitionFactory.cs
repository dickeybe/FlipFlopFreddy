using System;
using System.Collections.Generic;
using FlipFlopFreddy.Domain;

namespace FlipFlopFreddy.Application
{
    /// <summary>
    /// Maps a LevelDocument DTO to a validated domain LevelDefinition.
    /// All validation is delegated to LevelDefinition's constructor.
    /// </summary>
    public static class LevelDefinitionFactory
    {
        public static LevelDefinition Create(LevelDocument document)
        {
            if (document == null) throw new ArgumentNullException(nameof(document));
            if (document.panels == null) throw new ArgumentException("Level document must contain a panels list.", nameof(document));

            var panels = new List<AuthoredPanel>(document.panels.Count);
            foreach (var panel in document.panels)
            {
                if (panel == null) throw new ArgumentException("Level document contains a null panel entry.", nameof(document));
                if (!Enum.TryParse<PanelContent>(panel.content, out var content))
                    throw new ArgumentException($"Unknown panel content '{panel.content}' at ({panel.x}, {panel.y}).", nameof(document));
                panels.Add(new AuthoredPanel(new PanelCoordinate(panel.x, panel.y), content));
            }

            return new LevelDefinition(
                document.schemaVersion,
                new LevelId(document.levelId),
                new LevelVersion(document.levelVersion),
                new BoardSize(document.width, document.height),
                document.initialFlips,
                document.previewSeconds,
                panels);
        }
    }
}
