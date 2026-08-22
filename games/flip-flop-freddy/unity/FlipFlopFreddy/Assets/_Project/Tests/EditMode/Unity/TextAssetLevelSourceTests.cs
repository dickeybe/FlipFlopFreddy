using System;
using FlipFlopFreddy.Domain;
using FlipFlopFreddy.Unity;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace FlipFlopFreddy.Unity.EditMode.Tests
{
    public sealed class TextAssetLevelSourceTests
    {
        private const string ValidJson = @"{
  ""schemaVersion"": 1,
  ""levelId"": ""first-flip-001"",
  ""levelVersion"": 1,
  ""width"": 4,
  ""height"": 4,
  ""initialFlips"": 4,
  ""previewSeconds"": 3.0,
  ""panels"": [
    { ""x"": 0, ""y"": 0, ""content"": ""Key"" },
    { ""x"": 1, ""y"": 0, ""content"": ""Exit"" },
    { ""x"": 2, ""y"": 0, ""content"": ""ExtraFlip"" },
    { ""x"": 3, ""y"": 0, ""content"": ""Empty"" },
    { ""x"": 0, ""y"": 1, ""content"": ""Empty"" },
    { ""x"": 1, ""y"": 1, ""content"": ""Empty"" },
    { ""x"": 2, ""y"": 1, ""content"": ""Empty"" },
    { ""x"": 3, ""y"": 1, ""content"": ""Empty"" },
    { ""x"": 0, ""y"": 2, ""content"": ""Empty"" },
    { ""x"": 1, ""y"": 2, ""content"": ""Empty"" },
    { ""x"": 2, ""y"": 2, ""content"": ""Empty"" },
    { ""x"": 3, ""y"": 2, ""content"": ""Empty"" },
    { ""x"": 0, ""y"": 3, ""content"": ""Empty"" },
    { ""x"": 1, ""y"": 3, ""content"": ""Empty"" },
    { ""x"": 2, ""y"": 3, ""content"": ""Empty"" },
    { ""x"": 3, ""y"": 3, ""content"": ""Empty"" }
  ]
}";

        private static TextAsset CreateTextAsset(string json)
        {
            var asset = new TextAsset(json);
            return asset;
        }

        [Test]
        public void ValidJson_LoadsExpectedLevelDefinition()
        {
            var source = new TextAssetLevelSource(CreateTextAsset(ValidJson));
            var level = source.Load();

            Assert.That(level.SchemaVersion, Is.EqualTo(1));
            Assert.That(level.Id.Value, Is.EqualTo("first-flip-001"));
            Assert.That(level.BoardSize.Width, Is.EqualTo(4));
            Assert.That(level.BoardSize.Height, Is.EqualTo(4));
            Assert.That(level.InitialFlips, Is.EqualTo(4));
            Assert.That(level.ContentAt(new PanelCoordinate(0, 0)), Is.EqualTo(PanelContent.Key));
            Assert.That(level.ContentAt(new PanelCoordinate(1, 0)), Is.EqualTo(PanelContent.Exit));
            Assert.That(level.ContentAt(new PanelCoordinate(2, 0)), Is.EqualTo(PanelContent.ExtraFlip));
        }

        [Test]
        public void EmptyJson_IsRejected()
        {
            var source = new TextAssetLevelSource(CreateTextAsset(""));
            Assert.Throws<ArgumentException>(() => source.Load());
        }

        [Test]
        public void MalformedJson_IsRejected()
        {
            var source = new TextAssetLevelSource(CreateTextAsset("{ not valid json"));
            Assert.Throws<ArgumentException>(() => source.Load());
        }

        [Test]
        public void WrongSchema_IsRejected()
        {
            var json = ValidJson.Replace("\"schemaVersion\": 1", "\"schemaVersion\": 2");
            var source = new TextAssetLevelSource(CreateTextAsset(json));
            Assert.Throws<ArgumentOutOfRangeException>(() => source.Load());
        }

        [Test]
        public void MissingPanels_IsRejected()
        {
            var json = @"{
  ""schemaVersion"": 1,
  ""levelId"": ""first-flip-001"",
  ""levelVersion"": 1,
  ""width"": 4,
  ""height"": 4,
  ""initialFlips"": 4,
  ""previewSeconds"": 3.0,
  ""panels"": [
    { ""x"": 0, ""y"": 0, ""content"": ""Key"" },
    { ""x"": 1, ""y"": 0, ""content"": ""Exit"" },
    { ""x"": 2, ""y"": 0, ""content"": ""ExtraFlip"" },
    { ""x"": 3, ""y"": 0, ""content"": ""Empty"" },
    { ""x"": 0, ""y"": 1, ""content"": ""Empty"" },
    { ""x"": 1, ""y"": 1, ""content"": ""Empty"" },
    { ""x"": 2, ""y"": 1, ""content"": ""Empty"" },
    { ""x"": 3, ""y"": 1, ""content"": ""Empty"" },
    { ""x"": 0, ""y"": 2, ""content"": ""Empty"" },
    { ""x"": 1, ""y"": 2, ""content"": ""Empty"" },
    { ""x"": 2, ""y"": 2, ""content"": ""Empty"" },
    { ""x"": 3, ""y"": 2, ""content"": ""Empty"" },
    { ""x"": 0, ""y"": 3, ""content"": ""Empty"" },
    { ""x"": 1, ""y"": 3, ""content"": ""Empty"" },
    { ""x"": 2, ""y"": 3, ""content"": ""Empty"" }
  ]
}";
            var source = new TextAssetLevelSource(CreateTextAsset(json));
            Assert.Throws<ArgumentException>(() => source.Load());
        }

        [Test]
        public void UnknownContent_IsRejected()
        {
            var json = ValidJson.Replace("\"content\": \"Empty\"", "\"content\": \"Bomb\"");
            var source = new TextAssetLevelSource(CreateTextAsset(json));
            Assert.Throws<ArgumentException>(() => source.Load());
        }

        [Test]
        public void NullTextAsset_IsRejected()
        {
            Assert.Throws<ArgumentNullException>(() => new TextAssetLevelSource(null));
        }

        [Test]
        public void AuthoredAsset_LoadsApprovedLevelDefinition()
        {
            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_Project/Presentation/Levels/first-flip-001.json");
            Assert.That(asset, Is.Not.Null, "Authored level TextAsset must exist at the expected path.");

            var source = new TextAssetLevelSource(asset);
            var level = source.Load();

            Assert.That(level.SchemaVersion, Is.EqualTo(1));
            Assert.That(level.Id.Value, Is.EqualTo("first-flip-001"));
            Assert.That(level.Version.Value, Is.EqualTo(1));
            Assert.That(level.BoardSize.Width, Is.EqualTo(4));
            Assert.That(level.BoardSize.Height, Is.EqualTo(4));
            Assert.That(level.InitialFlips, Is.EqualTo(4));
            Assert.That(level.PreviewSeconds, Is.EqualTo(3f));
            Assert.That(level.ContentAt(new PanelCoordinate(0, 0)), Is.EqualTo(PanelContent.Key));
            Assert.That(level.ContentAt(new PanelCoordinate(1, 0)), Is.EqualTo(PanelContent.Exit));
            Assert.That(level.ContentAt(new PanelCoordinate(2, 0)), Is.EqualTo(PanelContent.ExtraFlip));
            Assert.That(level.ContentAt(new PanelCoordinate(3, 3)), Is.EqualTo(PanelContent.Empty));
        }
    }
}
