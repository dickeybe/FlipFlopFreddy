using System;
using System.Collections.Generic;

namespace FlipFlopFreddy.Application
{
    /// <summary>
    /// Unity-independent data-transfer object for a schema-v1 level document.
    /// Uses public fields (not auto-properties) with camelCase names matching the JSON,
    /// compatible with Unity's JsonUtility serialization.
    /// </summary>
    [Serializable]
    public sealed class LevelDocument
    {
        public int schemaVersion;
        public string levelId;
        public int levelVersion;
        public int width;
        public int height;
        public int initialFlips;
        public float previewSeconds;
        public List<PanelDocument> panels;
    }

    [Serializable]
    public sealed class PanelDocument
    {
        public int x;
        public int y;
        public string content;
    }
}
