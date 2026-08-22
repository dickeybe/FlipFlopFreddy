using System;
using System.Collections.Generic;
using FlipFlopFreddy.Domain;
using NUnit.Framework;

namespace FlipFlopFreddy.Domain.Tests
{
    public sealed class DomainFoundationTests
    {
        [Test]
        public void StartPuzzle_CreatesExpectedConcealedPreviewState()
        {
            var result = PuzzleDomain.Start(new StartPuzzle(CreateLevel()));

            Assert.That(result.Accepted, Is.True);
            Assert.That(result.State.Status, Is.EqualTo(PuzzleStatus.Preview));
            Assert.That(result.State.RemainingFlips, Is.EqualTo(4));
            Assert.That(result.State.RevealedCount, Is.Zero);
            Assert.That(result.State.HasKey, Is.False);
            Assert.That(result.Events.Count, Is.EqualTo(1));
            Assert.That(result.Events[0], Is.TypeOf<PreviewStarted>());

            for (var y = 0; y < 4; y++)
            for (var x = 0; x < 4; x++)
                Assert.That(result.State.VisibilityAt(new PanelCoordinate(x, y)), Is.EqualTo(PanelVisibility.Concealed));
        }

        [Test]
        public void CompletePreview_EnablesInputWithoutChangingFlips()
        {
            var started = PuzzleDomain.Start(new StartPuzzle(CreateLevel())).State;
            var result = PuzzleDomain.Execute(started, new CompletePreview());

            Assert.That(result.Accepted, Is.True);
            Assert.That(result.State.Status, Is.EqualTo(PuzzleStatus.AwaitingInput));
            Assert.That(result.State.RemainingFlips, Is.EqualTo(4));
            Assert.That(result.Events.Count, Is.EqualTo(1));
            Assert.That(result.Events[0], Is.TypeOf<PreviewCompleted>());
            Assert.That(result.Events[0].Sequence, Is.EqualTo(1));
        }

        [Test]
        public void FlipDuringPreview_IsRejectedWithoutStateOrEvents()
        {
            var state = PuzzleDomain.Start(new StartPuzzle(CreateLevel())).State;
            var result = PuzzleDomain.Execute(state, new RequestPanelFlip(new PanelCoordinate(0, 0)));

            Assert.That(result.Accepted, Is.False);
            Assert.That(result.Rejection, Is.EqualTo(CommandRejection.PuzzleNotAwaitingInput));
            Assert.That(result.State, Is.SameAs(state));
            Assert.That(result.Events, Is.Empty);
        }

        [Test]
        public void OutsideBoard_IsRejectedWithoutStateOrEvents()
        {
            var preview = PuzzleDomain.Start(new StartPuzzle(CreateLevel())).State;
            var state = PuzzleDomain.Execute(preview, new CompletePreview()).State;
            var result = PuzzleDomain.Execute(state, new RequestPanelFlip(new PanelCoordinate(-1, 0)));

            Assert.That(result.Accepted, Is.False);
            Assert.That(result.Rejection, Is.EqualTo(CommandRejection.OutsideBoard));
            Assert.That(result.State, Is.SameAs(state));
            Assert.That(result.Events, Is.Empty);
        }

        [Test]
        public void Restart_RecreatesEquivalentLogicalInitialState()
        {
            var level = CreateLevel();
            var original = PuzzleDomain.Start(new StartPuzzle(level)).State;
            var restarted = PuzzleDomain.Execute(original, new RestartPuzzle()).State;

            Assert.That(restarted.Level, Is.SameAs(level));
            Assert.That(restarted.Status, Is.EqualTo(original.Status));
            Assert.That(restarted.RemainingFlips, Is.EqualTo(original.RemainingFlips));
            Assert.That(restarted.HasKey, Is.EqualTo(original.HasKey));
            Assert.That(restarted.RevealedCount, Is.EqualTo(original.RevealedCount));
            Assert.That(restarted.NextEventSequence, Is.EqualTo(original.NextEventSequence));
            Assert.That(restarted.EventHistory.Count,Is.EqualTo(original.EventHistory.Count));
        }

        [TestCase(-1, 4, 4)]
        [TestCase(1, 3, 4)]
        public void LevelDefinition_RejectsWrongSchemaOrPanelCount(int schemaVersion, int width, int height)
        {
           if (schemaVersion != 1)
			   Assert.Throws<ArgumentOutOfRangeException>(
				   () => CreateLevel(schemaVersion, width, height));
           else
               Assert.Throws<ArgumentException>(
                   () => CreateLevel(schemaVersion, width, height));
        }

        [Test]
        public void LevelDefinition_RejectsDuplicateCoordinates()
        {
            var panels = CreatePanels(4, 4);
            panels[15] = panels[0];

            Assert.Throws<ArgumentException>(() => new LevelDefinition(
                1, new LevelId("test"), new LevelVersion(1), new BoardSize(4, 4), 4, 3f, panels));
        }

        private static LevelDefinition CreateLevel(int schemaVersion = 1, int width = 4, int height = 4) =>
            new LevelDefinition(
                schemaVersion,
                new LevelId("first-flip-001"),
                new LevelVersion(1),
                new BoardSize(width, height),
                4,
                3f,
                CreatePanels(4, 4));

        private static List<AuthoredPanel> CreatePanels(int width, int height)
        {
            var panels = new List<AuthoredPanel>();
            for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
                panels.Add(new AuthoredPanel(new PanelCoordinate(x, y), PanelContent.Empty));

            panels[0] = new AuthoredPanel(new PanelCoordinate(0, 0), PanelContent.Key);
            panels[1] = new AuthoredPanel(new PanelCoordinate(1, 0), PanelContent.Exit);
            panels[2] = new AuthoredPanel(new PanelCoordinate(2, 0), PanelContent.ExtraFlip);
            return panels;
        }
    }
}
