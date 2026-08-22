using System;
using System.Collections.Generic;
using FlipFlopFreddy.Domain;
using NUnit.Framework;

namespace FlipFlopFreddy.Domain.Tests
{
    public sealed class DomainResolutionTests
    {
        private const int KeyX = 0;
        private const int ExitX = 1;
        private const int ExtraFlipX = 2;

        private static LevelDefinition CreateLevel(string id = "test-level", int initialFlips = 4) =>
            new LevelDefinition(
                1,
                new LevelId(id),
                new LevelVersion(1),
                new BoardSize(4, 4),
                initialFlips,
                3f,
                CreatePanels(4, 4));

        private static List<AuthoredPanel> CreatePanels(int width, int height)
        {
            var panels = new List<AuthoredPanel>();
            for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
                panels.Add(new AuthoredPanel(new PanelCoordinate(x, y), PanelContent.Empty));

            // Fixed objective panels: Key at (0,0), Exit at (1,0), ExtraFlip at (2,0).
            panels[KeyX] = new AuthoredPanel(new PanelCoordinate(KeyX, 0), PanelContent.Key);
            panels[ExitX] = new AuthoredPanel(new PanelCoordinate(ExitX, 0), PanelContent.Exit);
            panels[ExtraFlipX] = new AuthoredPanel(new PanelCoordinate(ExtraFlipX, 0), PanelContent.ExtraFlip);
            return panels;
        }

        private static PuzzleState Ready(LevelDefinition level)
        {
            var started = PuzzleDomain.Start(new StartPuzzle(level));
            return PuzzleDomain.Execute(started.State, new CompletePreview()).State;
        }

        private static CommandResult Flip(PuzzleState state, PanelCoordinate coordinate) =>
            PuzzleDomain.Execute(state, new RequestPanelFlip(coordinate));

        private static PanelCoordinate Key() => new PanelCoordinate(KeyX, 0);
        private static PanelCoordinate Exit() => new PanelCoordinate(ExitX, 0);
        private static PanelCoordinate ExtraFlip() => new PanelCoordinate(ExtraFlipX, 0);
        private static PanelCoordinate Empty() => new PanelCoordinate(3, 1);

        [Test]
        public void ValidFlip_DeductsFlipEmitsOrderedRevealSequence()
        {
            var state = Ready(CreateLevel());
            var result = Flip(state, Empty());

            Assert.That(result.Accepted, Is.True);
            Assert.That(result.State.Status, Is.EqualTo(PuzzleStatus.AwaitingInput));
            Assert.That(result.State.RemainingFlips, Is.EqualTo(3));
            Assert.That(result.State.VisibilityAt(Empty()), Is.EqualTo(PanelVisibility.Revealed));
            Assert.That(result.Events.Count, Is.EqualTo(4));
            Assert.That(result.Events[0], Is.TypeOf<PanelFlipRequested>());
            Assert.That(result.Events[1], Is.TypeOf<FlipSpent>());
            Assert.That(result.Events[2], Is.TypeOf<PanelRevealed>());
            Assert.That(result.Events[3], Is.TypeOf<ContentEffectApplied>());

            var spent = (FlipSpent)result.Events[1];
            Assert.That(spent.Previous, Is.EqualTo(4));
            Assert.That(spent.Current, Is.EqualTo(3));

            for (var i = 0; i < result.Events.Count; i++)
                Assert.That(result.Events[i].Sequence, Is.EqualTo(state.NextEventSequence + i));
        }

        [Test]
        public void ExtraFlip_NetZeroFlipChangeWithFlipGrantedEvent()
        {
            var state = Ready(CreateLevel());
            var result = Flip(state, ExtraFlip());

            Assert.That(result.Accepted, Is.True);
            Assert.That(result.State.RemainingFlips, Is.EqualTo(4));
            Assert.That(result.Events.Count, Is.EqualTo(5));
            Assert.That(result.Events[0], Is.TypeOf<PanelFlipRequested>());
            Assert.That(result.Events[1], Is.TypeOf<FlipSpent>());
            Assert.That(result.Events[2], Is.TypeOf<PanelRevealed>());
            Assert.That(result.Events[3], Is.TypeOf<ContentEffectApplied>());
            Assert.That(result.Events[4], Is.TypeOf<FlipGranted>());

            var granted = (FlipGranted)result.Events[4];
            Assert.That(granted.Previous, Is.EqualTo(3));
            Assert.That(granted.Current, Is.EqualTo(4));
            Assert.That(granted.Amount, Is.EqualTo(1));
        }

        [Test]
        public void KeyCollected_SetsHasKeyWithoutPrematureWin()
        {
            var state = Ready(CreateLevel());
            var result = Flip(state, Key());

            Assert.That(result.Accepted, Is.True);
            Assert.That(result.State.HasKey, Is.True);
            Assert.That(result.State.Status, Is.EqualTo(PuzzleStatus.AwaitingInput));
            Assert.That(result.Events.Count, Is.EqualTo(5));
            Assert.That(result.Events[4], Is.TypeOf<KeyCollected>());
            Assert.That(((KeyCollected)result.Events[4]).Coordinate, Is.EqualTo(Key()));
        }

        [Test]
        public void ExitFirst_ReportsLockedRevealAndStaysConcealable()
        {
            var state = Ready(CreateLevel());
            var result = Flip(state, Exit());

            Assert.That(result.Accepted, Is.True);
            Assert.That(result.State.HasKey, Is.False);
            Assert.That(result.State.VisibilityAt(Exit()), Is.EqualTo(PanelVisibility.Revealed));
            Assert.That(result.Events.Count, Is.EqualTo(5));
            Assert.That(result.Events[3], Is.TypeOf<ContentEffectApplied>());
            Assert.That(result.Events[4], Is.TypeOf<ExitFoundLocked>());
        }

        [Test]
        public void KeyThenExit_WinsAndEmitsOrderedEvents()
        {
            var state = Ready(CreateLevel());
            var keyResult = Flip(state, Key());
            var exitResult = Flip(keyResult.State, Exit());

            Assert.That(exitResult.Accepted, Is.True);
            Assert.That(exitResult.State.Status, Is.EqualTo(PuzzleStatus.Won));
            Assert.That(exitResult.State.HasKey, Is.True);

            var history = exitResult.State.EventHistory;
            Assert.That(history[history.Count - 1], Is.TypeOf<PuzzleWon>());
        }

        [Test]
        public void ExitThenKey_WinsWithLockedThenUnlockedOrdering()
        {
            var state = Ready(CreateLevel());
            var exitResult = Flip(state, Exit());
            var keyResult = Flip(exitResult.State, Key());

            Assert.That(keyResult.Accepted, Is.True);
            Assert.That(keyResult.State.Status, Is.EqualTo(PuzzleStatus.Won));

            var history = keyResult.State.EventHistory;
            var lockedIndex = FindEventIndex(history, typeof(ExitFoundLocked));
            var unlockedIndex = FindEventIndex(history, typeof(ExitUnlocked));
            var keyIndex = FindEventIndex(history, typeof(KeyCollected));

            Assert.That(lockedIndex, Is.LessThan(keyIndex));
            Assert.That(keyIndex, Is.LessThan(unlockedIndex));
            Assert.That(history[history.Count - 1], Is.TypeOf<PuzzleWon>());
        }

        [Test]
        public void FinalFlipWin_PrioritizesWonOverLost()
        {
            var level = CreateLevel(initialFlips: 2);
            var ready = Ready(level);
            var keyResult = Flip(ready, Key());
            var wonResult = Flip(keyResult.State, Exit());

            Assert.That(wonResult.State.Status, Is.EqualTo(PuzzleStatus.Won));
            Assert.That(wonResult.Events[wonResult.Events.Count - 1], Is.TypeOf<PuzzleWon>());
            Assert.That(wonResult.State.RemainingFlips, Is.EqualTo(0));
        }

        [Test]
        public void FinalFlipLoss_NoObjectivePanelsRevealed()
        {
            var level = CreateLevel(initialFlips: 1);
            var state = Ready(level);
            var result = Flip(state, Empty());

            Assert.That(result.Accepted, Is.True);
            Assert.That(result.State.Status, Is.EqualTo(PuzzleStatus.Lost));
            Assert.That(result.Events[result.Events.Count - 1], Is.TypeOf<PuzzleLost>());
            Assert.That(result.State.RemainingFlips, Is.EqualTo(0));
        }

        [TestCase(PuzzleStatus.Preview)]
        [TestCase(PuzzleStatus.Won)]
        [TestCase(PuzzleStatus.Lost)]
        public void InvalidStatusRejectsFlipWithoutPenalty(PuzzleStatus status)
        {
            PuzzleState state;
            if (status == PuzzleStatus.Preview)
                state = PuzzleDomain.Start(new StartPuzzle(CreateLevel())).State;
            else if (status == PuzzleStatus.Won)
                state = Flip(Flip(Ready(CreateLevel()), Key()).State, Exit()).State;
            else
                state = Flip(Ready(CreateLevel(initialFlips: 1)), Empty()).State;

            var result = Flip(state, Empty());

            AssertRejection(result, state, CommandRejection.PuzzleNotAwaitingInput);
        }

        [Test]
        public void Rejections_ReturnSameStateNoEventsNoCost()
        {
            var state = Ready(CreateLevel());
            AssertRejection(Flip(state, new PanelCoordinate(99, 0)), state, CommandRejection.OutsideBoard);

            var revealed = Flip(state, Key()).State;
            AssertRejection(Flip(revealed, Key()), revealed, CommandRejection.PanelAlreadyRevealed);
        }

        private static void AssertRejection(CommandResult result, PuzzleState prior, CommandRejection expected)
        {
            Assert.That(result.Accepted, Is.False);
            Assert.That(result.Rejection, Is.EqualTo(expected));
            Assert.That(result.Events.Count, Is.EqualTo(0));
            Assert.That(result.State, Is.SameAs(prior));
            Assert.That(result.State.RemainingFlips, Is.EqualTo(prior.RemainingFlips));
            Assert.That(result.State.NextEventSequence, Is.EqualTo(prior.NextEventSequence));
            Assert.That(result.State.EventHistory.Count, Is.EqualTo(prior.EventHistory.Count));
        }

        [Test]
        public void Restart_ReturnsEquivalentInitialState()
        {
            var level = CreateLevel();
            var initial = PuzzleDomain.Start(new StartPuzzle(level)).State;
            var mid = Flip(Ready(level), Key()).State;
            var restarted = PuzzleDomain.Execute(mid, new RestartPuzzle()).State;

            Assert.That(restarted.Level, Is.SameAs(level));
            Assert.That(restarted.Status, Is.EqualTo(initial.Status));
            Assert.That(restarted.RemainingFlips, Is.EqualTo(initial.RemainingFlips));
            Assert.That(restarted.HasKey, Is.EqualTo(initial.HasKey));
            Assert.That(restarted.RevealedCount, Is.EqualTo(initial.RevealedCount));
            Assert.That(restarted.NextEventSequence, Is.EqualTo(initial.NextEventSequence));
            Assert.That(restarted.EventHistory.Count, Is.EqualTo(initial.EventHistory.Count));
            Assert.That(restarted.EventHistory[0], Is.TypeOf<PreviewStarted>());
        }

        [Test]
        public void EventSequenceNumbers_AreMonotonicAcrossCommands()
        {
            var level = CreateLevel();
            var started = PuzzleDomain.Start(new StartPuzzle(level)).State;
            Assert.That(started.EventHistory[0].Sequence, Is.Zero);

            var completed = PuzzleDomain.Execute(started, new CompletePreview()).State;
            Assert.That(completed.EventHistory[1].Sequence, Is.EqualTo(1));

            var first = Flip(completed, Key()).State;
            for (var i = 0; i < first.EventHistory.Count; i++)
                Assert.That(first.EventHistory[i].Sequence, Is.EqualTo(i));

            var second = Flip(first, Exit()).State;
            for (var i = 0; i < second.EventHistory.Count; i++)
                Assert.That(second.EventHistory[i].Sequence, Is.EqualTo(i));
        }

        [Test]
        public void Replay_IdenticalLevelAndSelections_ProducesIdenticalEventSequenceAndState()
        {
            var level = CreateLevel();

            var runA = Play(level, Key(), Exit());
            var runB = Play(level, Key(), Exit());

            AssertEventHistoriesEqual(runA.State, runB.State);
            AssertStatesEqual(runA.State, runB.State, level.BoardSize);
        }

        private static void AssertEventHistoriesEqual(PuzzleState a, PuzzleState b)
        {
            Assert.That(a.EventHistory.Count, Is.EqualTo(b.EventHistory.Count));
            for (var i = 0; i < a.EventHistory.Count; i++)
            {
                var left = a.EventHistory[i];
                var right = b.EventHistory[i];
                Assert.That(left.GetType(), Is.EqualTo(right.GetType()));
                Assert.That(left.Sequence, Is.EqualTo(right.Sequence));
                AssertEventPayloadsEqual(left, right);
            }
        }

        private static void AssertEventPayloadsEqual(DomainEvent left, DomainEvent right)
        {
            if (left is PreviewStarted) Assert.That(((PreviewStarted)left).LevelId, Is.EqualTo(((PreviewStarted)right).LevelId));
            if (left is PanelFlipRequested) Assert.That(((PanelFlipRequested)left).Coordinate, Is.EqualTo(((PanelFlipRequested)right).Coordinate));
            if (left is FlipSpent)
            {
                Assert.That(((FlipSpent)left).Previous, Is.EqualTo(((FlipSpent)right).Previous));
                Assert.That(((FlipSpent)left).Current, Is.EqualTo(((FlipSpent)right).Current));
            }
            if (left is PanelRevealed)
            {
                Assert.That(((PanelRevealed)left).Coordinate, Is.EqualTo(((PanelRevealed)right).Coordinate));
                Assert.That(((PanelRevealed)left).Content, Is.EqualTo(((PanelRevealed)right).Content));
            }
            if (left is ContentEffectApplied)
            {
                Assert.That(((ContentEffectApplied)left).Coordinate, Is.EqualTo(((ContentEffectApplied)right).Coordinate));
                Assert.That(((ContentEffectApplied)left).Content, Is.EqualTo(((ContentEffectApplied)right).Content));
            }
            if (left is FlipGranted)
            {
                Assert.That(((FlipGranted)left).Previous, Is.EqualTo(((FlipGranted)right).Previous));
                Assert.That(((FlipGranted)left).Current, Is.EqualTo(((FlipGranted)right).Current));
                Assert.That(((FlipGranted)left).Amount, Is.EqualTo(((FlipGranted)right).Amount));
            }
            if (left is KeyCollected) Assert.That(((KeyCollected)left).Coordinate, Is.EqualTo(((KeyCollected)right).Coordinate));
            if (left is ExitFoundLocked) Assert.That(((ExitFoundLocked)left).Coordinate, Is.EqualTo(((ExitFoundLocked)right).Coordinate));
            if (left is ExitUnlocked) Assert.That(((ExitUnlocked)left).Coordinate, Is.EqualTo(((ExitUnlocked)right).Coordinate));
            if (left is PuzzleWon) Assert.That(((PuzzleWon)left).RemainingFlips, Is.EqualTo(((PuzzleWon)right).RemainingFlips));
        }

        private static void AssertStatesEqual(PuzzleState a, PuzzleState b, BoardSize boardSize)
        {
            Assert.That(a.Status, Is.EqualTo(b.Status));
            Assert.That(a.RemainingFlips, Is.EqualTo(b.RemainingFlips));
            Assert.That(a.HasKey, Is.EqualTo(b.HasKey));
            Assert.That(a.RevealedCount, Is.EqualTo(b.RevealedCount));
            Assert.That(a.NextEventSequence, Is.EqualTo(b.NextEventSequence));
            for (var y = 0; y < boardSize.Height; y++)
            for (var x = 0; x < boardSize.Width; x++)
                Assert.That(a.VisibilityAt(new PanelCoordinate(x, y)), Is.EqualTo(b.VisibilityAt(new PanelCoordinate(x, y))));
        }

        [Test]
        public void EmptyPanel_EmitsOnlyEffectApplied_NoResourceChange()
        {
            var state = Ready(CreateLevel());
            var result = Flip(state, Empty());

            Assert.That(result.Events.Count, Is.EqualTo(4));
            Assert.That(result.Events[3], Is.TypeOf<ContentEffectApplied>());
            Assert.That(((ContentEffectApplied)result.Events[3]).Content, Is.EqualTo(PanelContent.Empty));
            Assert.That(result.State.RemainingFlips, Is.EqualTo(3));
            Assert.That(result.State.HasKey, Is.False);
        }

        private static CommandResult Play(LevelDefinition level, params PanelCoordinate[] selections)
        {
            PuzzleState state = Ready(level);
            CommandResult result = null;
            foreach (var selection in selections)
            {
                result = PuzzleDomain.Execute(state, new RequestPanelFlip(selection));
                state = result.State;
            }
            return result ?? throw new ArgumentException("At least one selection is required.");
        }

        private static int FindEventIndex(IReadOnlyList<DomainEvent> history, Type eventType)
        {
            for (var i = 0; i < history.Count; i++)
                if (history[i].GetType() == eventType) return i;
            return -1;
        }
    }
}
