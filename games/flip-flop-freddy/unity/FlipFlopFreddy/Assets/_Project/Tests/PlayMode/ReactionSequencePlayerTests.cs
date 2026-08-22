using System.Collections;
using System.Collections.Generic;
using FlipFlopFreddy.Domain;
using FlipFlopFreddy.Unity;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FlipFlopFreddy.Unity.Tests
{
    public sealed class ReactionSequencePlayerTests
    {
        private static readonly PanelCoordinate Coord = new PanelCoordinate(1, 2);

        private GameObject testRoot;
        private FreddyView freddyView;
        private ReactionSequencePlayer player;

        [SetUp]
        public void SetUp()
        {
            testRoot = new GameObject("ReactionTestRoot");

            var bodyGo = new GameObject("FreddyBody");
            bodyGo.transform.SetParent(testRoot.transform, false);
            bodyGo.AddComponent<RectTransform>();
            var bodyImage = bodyGo.AddComponent<Image>();

            var labelGo = new GameObject("FreddyLabel");
            labelGo.transform.SetParent(testRoot.transform, false);
            labelGo.AddComponent<RectTransform>();
            var label = labelGo.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            var keyProp = new GameObject("KeyProp");
            keyProp.transform.SetParent(testRoot.transform, false);
            keyProp.SetActive(false);

            freddyView = testRoot.AddComponent<FreddyView>();
            freddyView.Configure(bodyImage, label, keyProp);

            player = testRoot.AddComponent<ReactionSequencePlayer>();
        }

        [TearDown]
        public void TearDown()
        {
            if (testRoot != null) Object.Destroy(testRoot);
        }

        private static DomainEvent[] FlipSequence(PanelContent content) => new DomainEvent[]
        {
            new PanelFlipRequested(1, Coord),
            new FlipSpent(2, 4, 3),
            new PanelRevealed(3, Coord, content),
            new ContentEffectApplied(4, Coord, content)
        };

        [UnityTest]
        public IEnumerator Play_PresentsEventsInOrder_ExactlyOnce_AndReportsCompletion()
        {
            player.Configure(freddyView, ReactionSettings.ImmediateMode);

            var presented = new List<(DomainEvent evt, FreddyReaction reaction)>();
            var completed = 0;
            player.ReactionPresented += (evt, reaction) => presented.Add((evt, reaction));
            player.SequenceCompleted += () => completed++;

            var events = FlipSequence(PanelContent.Empty);
            player.Play(events);

            Assert.That(player.IsPlaying, Is.True);

            var frames = 0;
            while (player.IsPlaying && frames < 10)
            {
                frames++;
                yield return null;
            }

            Assert.That(completed, Is.EqualTo(1), "SequenceCompleted must fire exactly once.");
            Assert.That(player.IsPlaying, Is.False);
            Assert.That(presented.Count, Is.EqualTo(events.Length), "Each event must be presented exactly once.");

            for (var i = 0; i < events.Length; i++)
            {
                Assert.That(presented[i].evt, Is.SameAs(events[i]), $"Event {i} must be the actual domain event instance.");
                Assert.That(presented[i].reaction, Is.EqualTo(ReactionMap.Map(events[i])), $"Event {i} reaction mismatch.");
            }
        }

        [UnityTest]
        public IEnumerator Play_OrderedPlayback_FreddyStatesFollowSequenceOrder()
        {
            player.Configure(freddyView, ReactionSettings.ImmediateMode);

            var observedStates = new List<FreddyReaction>();
            player.ReactionPresented += (evt, reaction) => observedStates.Add(freddyView.CurrentReaction);

            player.Play(new DomainEvent[]
            {
                new PanelFlipRequested(1, Coord),
                new PanelRevealed(2, Coord, PanelContent.Key),
                new KeyCollected(3, Coord),
                new ExitUnlocked(4, Coord),
                new PuzzleWon(5, 2)
            });

            var frames = 0;
            while (player.IsPlaying && frames < 10)
            {
                frames++;
                yield return null;
            }

            Assert.That(observedStates, Is.EqualTo(new[]
            {
                FreddyReaction.FlipAnticipation,
                FreddyReaction.KeyReaction,
                FreddyReaction.KeyReaction,
                FreddyReaction.ExitUnlockedReaction,
                FreddyReaction.WinCelebration
            }).AsCollection);
        }

        [UnityTest]
        public IEnumerator Play_AcceleratedEquivalence_SameStatesAndOrderAsNormalTiming()
        {
            var events = FlipSequence(PanelContent.ExtraFlip);

            // Normal timing run on a dedicated player instance.
            var normalGo = new GameObject("NormalPlayer");
            var normalView = normalGo.AddComponent<FreddyView>();
            var normalBody = new GameObject("NormalBody");
            normalBody.transform.SetParent(normalGo.transform, false);
            normalBody.AddComponent<RectTransform>();
            var normalImage = normalBody.AddComponent<Image>();
            var normalLabelGo = new GameObject("NormalLabel");
            normalLabelGo.transform.SetParent(normalGo.transform, false);
            normalLabelGo.AddComponent<RectTransform>();
            var normalLabel = normalLabelGo.AddComponent<Text>();
            normalLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            normalView.Configure(normalImage, normalLabel);
            var normalPlayer = normalGo.AddComponent<ReactionSequencePlayer>();
            normalPlayer.Configure(normalView, ReactionSettings.Default);

            var normalStates = new List<FreddyReaction>();
            var normalCompleted = 0;
            normalPlayer.ReactionPresented += (evt, reaction) => normalStates.Add(reaction);
            normalPlayer.SequenceCompleted += () => normalCompleted++;
            normalPlayer.Play(events);

            while (normalPlayer.IsPlaying)
                yield return null;

            Assert.That(normalCompleted, Is.EqualTo(1));
            var normalSnapshot = new List<FreddyReaction>(normalStates);
            Object.Destroy(normalGo);

            // Immediate mode run on the default player; separate instance and collections prove
            // the immediate run cannot mutate normal-run collections/counters.
            player.Configure(freddyView, ReactionSettings.ImmediateMode);
            var fastStates = new List<FreddyReaction>();
            var fastCompleted = 0;
            player.ReactionPresented += (evt, reaction) => fastStates.Add(reaction);
            player.SequenceCompleted += () => fastCompleted++;
            player.Play(events);

            var frames = 0;
            while (player.IsPlaying && frames < 10)
            {
                frames++;
                yield return null;
            }

            Assert.That(fastCompleted, Is.EqualTo(1));
            Assert.That(normalCompleted, Is.EqualTo(1), "Immediate run must not mutate normal-run counters.");
            Assert.That(normalStates, Is.EqualTo(normalSnapshot).AsCollection,
                "Immediate run must not mutate normal-run collections.");
            Assert.That(fastStates, Is.EqualTo(normalSnapshot).AsCollection,
                "Accelerated mode must produce identical ordered reaction states (spec §13 criterion 7).");
        }

        [UnityTest]
        public IEnumerator Play_ImmediateMode_CompletesWithinAFewFrames()
        {
            player.Configure(freddyView, ReactionSettings.ImmediateMode);
            var completed = 0;
            player.SequenceCompleted += () => completed++;

            player.Play(FlipSequence(PanelContent.Empty));

            // IsPlaying is true immediately after Play; the deliberate initial frame yield means
            // the routine cannot complete synchronously.
            Assert.That(player.IsPlaying, Is.True);

            var frames = 0;
            while (player.IsPlaying && frames < 10)
            {
                frames++;
                yield return null;
            }

            Assert.That(completed, Is.EqualTo(1), "Immediate mode must complete exactly once within a bounded frame count.");
            Assert.That(player.IsPlaying, Is.False, "IsPlaying must be false after completion.");
        }

        [UnityTest]
        public IEnumerator Cancel_StopsSequence_WithoutCompletionSignal()
        {
            player.Configure(freddyView, ReactionSettings.Default);
            var completed = 0;
            var presented = 0;
            player.SequenceCompleted += () => completed++;
            player.ReactionPresented += (evt, reaction) => presented++;

            player.Play(FlipSequence(PanelContent.Key));
            yield return null;

            Assert.That(player.IsPlaying, Is.True);
            player.Cancel();

            Assert.That(player.IsPlaying, Is.False);
            var presentedAtCancel = presented;
            yield return null;
            yield return null;

            Assert.That(completed, Is.EqualTo(0), "Cancellation must not raise SequenceCompleted.");
            Assert.That(presented, Is.EqualTo(presentedAtCancel), "No further events may be presented after cancellation.");
        }

        [UnityTest]
        public IEnumerator Play_CalledWhilePlaying_CancelsPrevious_NoDoublePresentation()
        {
            player.Configure(freddyView, ReactionSettings.Default);

            var presented = new List<DomainEvent>();
            var completed = 0;
            player.ReactionPresented += (evt, reaction) => presented.Add(evt);
            player.SequenceCompleted += () => completed++;

            var first = FlipSequence(PanelContent.Empty);
            var second = FlipSequence(PanelContent.Key);

            player.Play(first);
            yield return null;
            player.Play(second);

            while (player.IsPlaying)
                yield return null;

            Assert.That(completed, Is.EqualTo(1), "Only the second sequence may complete.");
            Assert.That(presented.Count, Is.LessThan(first.Length + second.Length),
                "The cancelled first sequence must not continue presenting after the second begins.");

            // The second sequence's events must all be present, in order, exactly once each.
            var secondPresented = presented.FindAll(e => System.Array.IndexOf(second, e) >= 0);
            Assert.That(secondPresented.Count, Is.EqualTo(second.Length));
            for (var i = 0; i < second.Length; i++)
                Assert.That(secondPresented[i], Is.SameAs(second[i]));
        }

        [UnityTest]
        public IEnumerator Play_TerminalSequence_WinReactionIsLastPresentedState()
        {
            player.Configure(freddyView, ReactionSettings.ImmediateMode);
            var completed = 0;
            player.SequenceCompleted += () => completed++;

            player.Play(new DomainEvent[]
            {
                new PanelFlipRequested(1, Coord),
                new PanelRevealed(2, Coord, PanelContent.Exit),
                new ExitUnlocked(3, Coord),
                new PuzzleWon(4, 1)
            });

            var frames = 0;
            while (player.IsPlaying && frames < 10)
            {
                frames++;
                yield return null;
            }

            Assert.That(completed, Is.EqualTo(1));
            Assert.That(freddyView.CurrentReaction, Is.EqualTo(FreddyReaction.WinCelebration));
        }

        [UnityTest]
        public IEnumerator FreddyView_ResetToIdle_ClearsReactionAndKeyProp()
        {
            player.Configure(freddyView, ReactionSettings.ImmediateMode);
            player.Play(new DomainEvent[] { new KeyCollected(1, Coord) });

            var frames = 0;
            while (player.IsPlaying && frames < 10)
            {
                frames++;
                yield return null;
            }

            Assert.That(freddyView.CurrentReaction, Is.EqualTo(FreddyReaction.KeyReaction));
            Assert.That(freddyView.IsKeyPropVisible, Is.True);

            freddyView.ResetToIdle();

            Assert.That(freddyView.CurrentReaction, Is.EqualTo(FreddyReaction.Idle));
            Assert.That(freddyView.IsKeyPropVisible, Is.False);
        }

        [UnityTest]
        public IEnumerator FreddyView_AllReactions_AreVisuallyDistinct()
        {
            var bodyImage = testRoot.GetComponentInChildren<Image>();
            var seen = new HashSet<string>();

            foreach (FreddyReaction reaction in System.Enum.GetValues(typeof(FreddyReaction)))
            {
                freddyView.ShowReaction(reaction);
                yield return null;

                var signature = $"{bodyImage.color}|{bodyImage.rectTransform.localScale}";
                Assert.That(seen.Add(signature) || reaction == FreddyReaction.Idle,
                    Is.True, $"Reaction {reaction} must be visually distinguishable.");
            }
        }

        [Test]
        public void Play_WithoutConfigure_Throws()
        {
            var unconfigured = testRoot.AddComponent<ReactionSequencePlayer>();
            Assert.Throws<System.InvalidOperationException>(() => unconfigured.Play(FlipSequence(PanelContent.Empty)));
        }

        [Test]
        public void FreddyView_ShowReaction_WithoutConfigure_Throws()
        {
            var unconfigured = new GameObject("UnconfiguredFreddy").AddComponent<FreddyView>();
            try
            {
                Assert.Throws<System.InvalidOperationException>(() => unconfigured.ShowReaction(FreddyReaction.Idle));
            }
            finally
            {
                Object.Destroy(unconfigured.gameObject);
            }
        }
    }
}
