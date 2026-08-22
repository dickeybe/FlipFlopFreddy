using System;
using System.Linq;
using System.Reflection;
using FlipFlopFreddy.Domain;
using FlipFlopFreddy.Unity;
using NUnit.Framework;

namespace FlipFlopFreddy.Unity.EditMode.Tests
{
    public sealed class ReactionMapTests
    {
        private static readonly PanelCoordinate Coord = new PanelCoordinate(1, 2);

        [Test]
        public void Map_PreviewEvents_MapToIdleNoOp()
        {
            Assert.That(ReactionMap.Map(new PreviewStarted(1, new LevelId("first-flip-001"))), Is.EqualTo(FreddyReaction.Idle));
            Assert.That(ReactionMap.Map(new PreviewCompleted(2)), Is.EqualTo(FreddyReaction.Idle));
        }

        [Test]
        public void Map_FlipLifecycleEvents_MapToAnticipationOrIdle()
        {
            Assert.That(ReactionMap.Map(new PanelFlipRequested(1, Coord)), Is.EqualTo(FreddyReaction.FlipAnticipation));
            Assert.That(ReactionMap.Map(new FlipSpent(2, 4, 3)), Is.EqualTo(FreddyReaction.Idle));
            Assert.That(ReactionMap.Map(new FlipGranted(3, 3, 4, 1)), Is.EqualTo(FreddyReaction.Idle));
        }

        [Test]
        public void Map_PanelRevealed_DistinctReactionPerContentType()
        {
            Assert.That(ReactionMap.Map(new PanelRevealed(1, Coord, PanelContent.Empty)), Is.EqualTo(FreddyReaction.EmptyReaction));
            Assert.That(ReactionMap.Map(new PanelRevealed(2, Coord, PanelContent.ExtraFlip)), Is.EqualTo(FreddyReaction.ExtraFlipReaction));
            Assert.That(ReactionMap.Map(new PanelRevealed(3, Coord, PanelContent.Key)), Is.EqualTo(FreddyReaction.KeyReaction));
            Assert.That(ReactionMap.Map(new PanelRevealed(4, Coord, PanelContent.Exit)), Is.EqualTo(FreddyReaction.LockedExitReaction));
        }

        [Test]
        public void Map_ContentEffectApplied_AlwaysMapsToIdleNoOp()
        {
            // The effect-application bookkeeping event is an explicit no-op for every content
            // type so Freddy reacts once per reveal (on PanelRevealed), never twice.
            foreach (PanelContent content in Enum.GetValues(typeof(PanelContent)))
            {
                Assert.That(ReactionMap.Map(new ContentEffectApplied(1, Coord, content)),
                    Is.EqualTo(FreddyReaction.Idle),
                    $"ContentEffectApplied({content}) must map to Idle/no-op.");
            }
        }

        [Test]
        public void Map_ObjectiveAndTerminalEvents_DistinctReactions()
        {
            Assert.That(ReactionMap.Map(new KeyCollected(1, Coord)), Is.EqualTo(FreddyReaction.KeyReaction));
            Assert.That(ReactionMap.Map(new ExitFoundLocked(2, Coord)), Is.EqualTo(FreddyReaction.LockedExitReaction));
            Assert.That(ReactionMap.Map(new ExitUnlocked(3, Coord)), Is.EqualTo(FreddyReaction.ExitUnlockedReaction));
            Assert.That(ReactionMap.Map(new PuzzleWon(4, 2)), Is.EqualTo(FreddyReaction.WinCelebration));
            Assert.That(ReactionMap.Map(new PuzzleLost(5)), Is.EqualTo(FreddyReaction.LossReaction));
        }

        [Test]
        public void Map_AllContentTypes_ProduceDistinctReactions()
        {
            var reactions = Enum.GetValues(typeof(PanelContent))
                .Cast<PanelContent>()
                .Select(c => ReactionMap.Map(new PanelRevealed(1, Coord, c)))
                .ToList();

            Assert.That(reactions.Distinct().Count(), Is.EqualTo(reactions.Count),
                "Every content type must have a distinct Freddy reaction (spec §13 criterion 4).");
        }

        [Test]
        public void Map_NullEvent_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => ReactionMap.Map(null));
        }

        [Test]
        public void Map_UnmappedEventType_FailsLoudly()
        {
            var unknown = new UnmappedTestEvent(99);
            Assert.Throws<InvalidOperationException>(() => ReactionMap.Map(unknown));
        }

        [Test]
        public void Mapping_IsTotal_EveryDomainEventTypeInAssemblyIsCovered()
        {
            var domainAssembly = typeof(DomainEvent).Assembly;
            var allEventTypes = domainAssembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && typeof(DomainEvent).IsAssignableFrom(t))
                .ToList();

            Assert.That(allEventTypes, Is.Not.Empty, "Expected to discover DomainEvent types in the domain assembly.");

            foreach (var eventType in allEventTypes)
            {
                Assert.That(ReactionMap.KnownEventTypes, Contains.Item(eventType),
                    $"DomainEvent type {eventType.Name} has no explicit reaction mapping. " +
                    "The mapping must be total so future events are never silently skipped.");
            }
        }

        [Test]
        public void KnownEventTypes_AllAreConcreteDomainEvents()
        {
            foreach (var type in ReactionMap.KnownEventTypes)
            {
                Assert.That(typeof(DomainEvent).IsAssignableFrom(type), Is.True, $"{type.Name} is not a DomainEvent.");
                Assert.That(type.IsAbstract, Is.False, $"{type.Name} must be concrete.");
            }
        }

        [Test]
        public void ReactionSettings_DefaultDurations_AreNonNegative()
        {
            ReactionSettings.Default.Validate();
            foreach (FreddyReaction reaction in Enum.GetValues(typeof(FreddyReaction)))
                Assert.That(ReactionSettings.Default.DurationFor(reaction), Is.GreaterThanOrEqualTo(0f));
        }

        [Test]
        public void ReactionSettings_ImmediateMode_AllDurationsZero()
        {
            var settings = ReactionSettings.ImmediateMode;
            Assert.That(settings.Immediate, Is.True);
            foreach (FreddyReaction reaction in Enum.GetValues(typeof(FreddyReaction)))
                Assert.That(settings.DurationFor(reaction), Is.EqualTo(0f), $"{reaction} must be zero-duration in immediate mode.");
        }

        [Test]
        public void ReactionSettings_DurationFor_UnknownReaction_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => ReactionSettings.Default.DurationFor((FreddyReaction)999));
        }

        [Test]
        public void ReactionSettings_CustomConstructor_ValuesReturnedByDurationFor()
        {
            var settings = new ReactionSettings(
                anticipationSeconds: 0.11f,
                emptyReactionSeconds: 0.22f,
                extraFlipReactionSeconds: 0.33f,
                keyReactionSeconds: 0.44f,
                lockedExitReactionSeconds: 0.55f,
                exitUnlockedReactionSeconds: 0.66f,
                winCelebrationSeconds: 0.77f,
                lossReactionSeconds: 0.88f,
                immediate: false);

            Assert.That(settings.Immediate, Is.False);
            Assert.That(settings.DurationFor(FreddyReaction.Idle), Is.EqualTo(0f));
            Assert.That(settings.DurationFor(FreddyReaction.FlipAnticipation), Is.EqualTo(0.11f));
            Assert.That(settings.DurationFor(FreddyReaction.EmptyReaction), Is.EqualTo(0.22f));
            Assert.That(settings.DurationFor(FreddyReaction.ExtraFlipReaction), Is.EqualTo(0.33f));
            Assert.That(settings.DurationFor(FreddyReaction.KeyReaction), Is.EqualTo(0.44f));
            Assert.That(settings.DurationFor(FreddyReaction.LockedExitReaction), Is.EqualTo(0.55f));
            Assert.That(settings.DurationFor(FreddyReaction.ExitUnlockedReaction), Is.EqualTo(0.66f));
            Assert.That(settings.DurationFor(FreddyReaction.WinCelebration), Is.EqualTo(0.77f));
            Assert.That(settings.DurationFor(FreddyReaction.LossReaction), Is.EqualTo(0.88f));
        }

        [Test]
        public void ReactionSettings_CustomConstructor_NegativeDuration_Throws()
        {
            const float V = 0.5f; // valid duration

            Assert.Throws<ArgumentOutOfRangeException>(() => new ReactionSettings(-1f, V, V, V, V, V, V, V));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ReactionSettings(V, -1f, V, V, V, V, V, V));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ReactionSettings(V, V, -1f, V, V, V, V, V));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ReactionSettings(V, V, V, -1f, V, V, V, V));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ReactionSettings(V, V, V, V, -1f, V, V, V));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ReactionSettings(V, V, V, V, V, -1f, V, V));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ReactionSettings(V, V, V, V, V, V, -1f, V));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ReactionSettings(V, V, V, V, V, V, V, -1f));
        }

        [Test]
        public void ReactionSettings_DefaultAndImmediateMode_RemainValid()
        {
            ReactionSettings.Default.Validate();
            ReactionSettings.ImmediateMode.Validate();

            Assert.That(ReactionSettings.Default.Immediate, Is.False);
            Assert.That(ReactionSettings.ImmediateMode.Immediate, Is.True);

            // Default has positive reaction durations; ImmediateMode zeroes them all.
            Assert.That(ReactionSettings.Default.DurationFor(FreddyReaction.KeyReaction), Is.GreaterThan(0f));
            Assert.That(ReactionSettings.ImmediateMode.DurationFor(FreddyReaction.KeyReaction), Is.EqualTo(0f));
        }

        private sealed class UnmappedTestEvent : DomainEvent
        {
            public UnmappedTestEvent(long sequence) : base(sequence) { }
        }
    }
}
