using System;
using FlipFlopFreddy.Application;
using FlipFlopFreddy.Domain;
using UnityEngine;

namespace FlipFlopFreddy.Unity
{
    /// <summary>
    /// Reads a Unity TextAsset containing schema-v1 level JSON, converts it to the
    /// Application-level LevelDocument DTO, and returns a validated LevelDefinition.
    /// </summary>
    public sealed class TextAssetLevelSource : ILevelLoader
    {
        private readonly TextAsset textAsset;

        public TextAssetLevelSource(TextAsset textAsset)
        {
            this.textAsset = textAsset ?? throw new ArgumentNullException(nameof(textAsset));
        }

        public LevelDefinition Load()
        {
            var document = Parse(textAsset.text);
            return LevelDefinitionFactory.Create(document);
        }

        private static LevelDocument Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new ArgumentException("Level JSON is empty.", nameof(json));

            LevelDocument document;
            try
            {
                document = JsonUtility.FromJson<LevelDocument>(json);
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Malformed level JSON: {ex.Message}", nameof(json));
            }

            if (document == null)
                throw new ArgumentException("Malformed level JSON: deserialization returned null.", nameof(json));

            return document;
        }
    }
}
