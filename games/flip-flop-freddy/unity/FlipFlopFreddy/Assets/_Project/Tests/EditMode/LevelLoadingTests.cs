using System;
using System.Collections.Generic;
using FlipFlopFreddy.Application;
using FlipFlopFreddy.Domain;
using NUnit.Framework;

namespace FlipFlopFreddy.Domain.Tests
{
    public sealed class LevelLoadingTests
    {
        private static LevelDocument ValidDocument() => new LevelDocument
        {
            schemaVersion = 1,
            levelId = "first-flip-001",
            levelVersion = 1,
            width = 4,
            height = 4,
            initialFlips = 4,
            previewSeconds = 3f,
            panels = CreatePanels()
        };

        private static List<PanelDocument> CreatePanels()
        {
            var panels = new List<PanelDocument>();
            for (var y = 0; y < 4; y++)
            for (var x = 0; x < 4; x++)
                panels.Add(new PanelDocument { x = x, y = y, content = "Empty" });

            panels[0] = new PanelDocument { x = 0, y = 0, content = "Key" };
            panels[1] = new PanelDocument { x = 1, y = 0, content = "Exit" };
            panels[2] = new PanelDocument { x = 2, y = 0, content = "ExtraFlip" };
            return panels;
        }

        [Test]
        public void ValidDocument_LoadsExpectedLevelDefinition()
        {
            var level = LevelDefinitionFactory.Create(ValidDocument());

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

        [Test]
        public void WrongSchema_IsRejected()
        {
            var document = ValidDocument();
            document.schemaVersion = 2;
            Assert.Throws<ArgumentOutOfRangeException>(() => LevelDefinitionFactory.Create(document));
        }

        [Test]
        public void DuplicateCoordinate_IsRejected()
        {
            var document = ValidDocument();
            document.panels[15] = new PanelDocument { x = 0, y = 0, content = "Empty" };
            Assert.Throws<ArgumentException>(() => LevelDefinitionFactory.Create(document));
        }

        [Test]
        public void MissingCoordinate_IsRejected()
        {
            var document = ValidDocument();
            document.panels.RemoveAt(15);
            Assert.Throws<ArgumentException>(() => LevelDefinitionFactory.Create(document));
        }

        [Test]
        public void OutOfRangeCoordinate_IsRejected()
        {
            var document = ValidDocument();
            document.panels[15] = new PanelDocument { x = 4, y = 0, content = "Empty" };
            Assert.Throws<ArgumentException>(() => LevelDefinitionFactory.Create(document));
        }

        [Test]
        public void UnknownContent_IsRejected()
        {
            var document = ValidDocument();
            document.panels[3] = new PanelDocument { x = 3, y = 0, content = "Bomb" };
            Assert.Throws<ArgumentException>(() => LevelDefinitionFactory.Create(document));
        }

        [Test]
        public void NegativeFlips_IsRejected()
        {
            var document = ValidDocument();
            document.initialFlips = -1;
            Assert.Throws<ArgumentOutOfRangeException>(() => LevelDefinitionFactory.Create(document));
        }

        [Test]
        public void WrongPanelCount_IsRejected()
        {
            var document = ValidDocument();
            document.panels.RemoveAt(15);
            document.panels.RemoveAt(14);
            Assert.Throws<ArgumentException>(() => LevelDefinitionFactory.Create(document));
        }

        [Test]
        public void TwoKeys_IsRejected()
        {
            var document = ValidDocument();
            document.panels[3] = new PanelDocument { x = 3, y = 0, content = "Key" };
            Assert.Throws<ArgumentException>(() => LevelDefinitionFactory.Create(document));
        }

        [Test]
        public void NoExit_IsRejected()
        {
            var document = ValidDocument();
            document.panels[1] = new PanelDocument { x = 1, y = 0, content = "Empty" };
            Assert.Throws<ArgumentException>(() => LevelDefinitionFactory.Create(document));
        }

        [Test]
        public void NullDocument_IsRejected()
        {
            Assert.Throws<ArgumentNullException>(() => LevelDefinitionFactory.Create(null));
        }

        [Test]
        public void NullPanels_IsRejected()
        {
            var document = ValidDocument();
            document.panels = null;
            Assert.Throws<ArgumentException>(() => LevelDefinitionFactory.Create(document));
        }

        [Test]
        public void NullPanelEntry_IsRejected()
        {
            var document = ValidDocument();
            document.panels[5] = null;
            Assert.Throws<ArgumentException>(() => LevelDefinitionFactory.Create(document));
        }
    }
}
