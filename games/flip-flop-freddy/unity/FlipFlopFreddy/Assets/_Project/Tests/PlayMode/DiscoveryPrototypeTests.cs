using System.Collections;
using System.Linq;
using FlipFlopFreddy.Domain;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace FlipFlopFreddy.Unity.Tests
{
    public sealed class DiscoveryPrototypeTests
    {
        private GameObject root;
        private DiscoveryPrototypeView view;
        [UnitySetUp] public IEnumerator Setup() { root=new GameObject("Discovery test"); view=root.AddComponent<DiscoveryPrototypeView>(); yield return null; }
        [UnityTearDown] public IEnumerator Cleanup() { Object.Destroy(root); yield return null; }
        [UnityTest] public IEnumerator StartsReadyWithHiddenCategoryLabels()
        {
            Assert.That(view.Session.Phase,Is.EqualTo(DiscoveryPhase.Ready)); Assert.That(view.TryFlip(0,0),Is.False);
            Assert.That(root.GetComponentsInChildren<TextMesh>().Count(t=>t.text=="!?"),Is.EqualTo(6));
            Assert.That(root.GetComponentsInChildren<TextMesh>().Any(t=>t.text=="+" || t.text=="!"),Is.False);
            Assert.That(root.GetComponentsInChildren<TextMesh>().All(t=>t.text.Length <= 2),Is.True);
            Assert.That(root.GetComponentsInChildren<TextMesh>().All(t=>t.characterSize <= .045f),Is.True);
            view.PrimaryAction(); Assert.That(view.Session.Phase,Is.EqualTo(DiscoveryPhase.Playing)); Assert.That(view.IsBusy,Is.False); yield return null;
        }
        [UnityTest] public IEnumerator CacheStaysPutAndCrossingMovesWithBridge()
        {
            view.PrimaryAction(); var position=view.FreddyPosition;
            Assert.That(view.TryFlip(0,0),Is.True); Assert.That(view.TryFlip(0,0),Is.False);
            yield return new WaitForSecondsRealtime(1.7f); Assert.That(view.FreddyPosition,Is.EqualTo(position));
            Assert.That(view.Session.CompletedRows,Is.Zero); Assert.That(view.StatusText,Does.Contain("+2 energy"));
            Assert.That(view.TryFlip(0,1),Is.True); yield return new WaitForSecondsRealtime(1.7f);
            Assert.That(view.FreddyPosition,Is.Not.EqualTo(position)); Assert.That(root.GetComponentsInChildren<Transform>().Count(t=>t.name=="Crossed route"),Is.EqualTo(1));
        }
        [UnityTest] public IEnumerator BlockedWaterExplainsHowToProceed()
        {
            view.Session.Start(); view.Session.Flip(0,1); view.Session.Flip(1,1); view.Session.Flip(2,1);
            view.PrimaryAction(); view.PrimaryAction();
            Assert.That(view.TryFlip(0,1),Is.True); yield return new WaitForSecondsRealtime(1.7f);
            var n=view.Session.RemainingFlips;
            Assert.That(view.TryFlip(1,1),Is.False); Assert.That(view.StatusText,Does.Contain("Search the supplies for a plank")); Assert.That(view.Session.RemainingFlips,Is.EqualTo(n));
        }
        private IEnumerator FinishPresentation()
        {
            var deadline = Time.realtimeSinceStartup + 8;
            while (view.IsBusy && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.That(view.IsBusy, Is.False, "Presentation must finish within its bounded deadline.");
        }

        [UnityTest] public IEnumerator FullSetThroughViewBuildsWaterBridgesAndRestarts()
        {
            for (var round = 0; round < 3; round++)
            {
                Assert.That(view.Session.RoundIndex, Is.EqualTo(round));
                Assert.That(view.Session.Phase, Is.EqualTo(DiscoveryPhase.Ready));
                view.PrimaryAction();
                while (view.Session.Phase == DiscoveryPhase.Playing)
                {
                    var row = view.Session.CompletedRows;
                    var water = view.Session.Round.Effect(row, 1) == DiscoveryEffect.Water;
                    if (water)
                    {
                        var lane = view.Session.Round.Effect(row, 0) == DiscoveryEffect.Plank ? 0 : 2;
                        Assert.That(view.TryFlip(row, lane), Is.True);
                        yield return FinishPresentation();
                        Assert.That(view.Session.Planks, Is.EqualTo(1));
                    }
                    var from = view.FreddyPosition;
                    var bridges = root.GetComponentsInChildren<Transform>().Count(t => t.name == "Crossed route");
                    Assert.That(view.TryFlip(row, 1), Is.True);
                    if (water) Assert.That(view.Session.Planks, Is.Zero, "Domain consumes plank before animation.");
                    var deadline = Time.realtimeSinceStartup + 8;
                    while (view.IsBusy && Time.realtimeSinceStartup < deadline)
                    {
                        if (Vector3.Distance(view.FreddyPosition, from) > .001f)
                            Assert.That(root.GetComponentsInChildren<Transform>().Count(t => t.name == "Crossed route"), Is.GreaterThan(bridges));
                        yield return null;
                    }
                    Assert.That(view.IsBusy, Is.False);
                }
                Assert.That(view.Session.Phase, Is.EqualTo(DiscoveryPhase.Won));
                Assert.That(view.StatusText, Does.Contain(round == 2 ? "SET COMPLETE" : "YOU WIN"));
                if (round < 2) view.PrimaryAction();
            }
            Assert.That(view.Session.SetComplete, Is.True);
            Assert.That(view.Session.RemainingFlips, Is.Zero);
            view.RestartSet();
            yield return null;
            Assert.That(view.Session.Phase, Is.EqualTo(DiscoveryPhase.Ready));
            Assert.That(view.Session.RoundIndex, Is.Zero);
            Assert.That(view.Session.Planks, Is.Zero);
            Assert.That(root.GetComponentsInChildren<TextMesh>().Count(t => t.text == "!?"), Is.EqualTo(6));
        }

        [UnityTest] public IEnumerator LossNeverRevealsUnsearchedCaches()
        {
            view.PrimaryAction();
            foreach (var lane in new[] { 2, 1, 0, 1 })
            {
                Assert.That(view.TryFlip(view.Session.CompletedRows, lane), Is.True);
                var deadline = Time.realtimeSinceStartup + 5;
                while (view.IsBusy && Time.realtimeSinceStartup < deadline) yield return null;
                Assert.That(view.IsBusy, Is.False);
            }
            // Exercise the actual losing animation and Refresh, not only domain state.
            Assert.That(view.Session.Phase,Is.EqualTo(DiscoveryPhase.Lost)); Assert.That(view.Session.IsRevealed(2,0),Is.False);
            Assert.That(root.GetComponentsInChildren<TextMesh>().Count(t=>t.text=="!?"),Is.EqualTo(4));
            Assert.That(view.StatusText, Does.Contain("OUT OF FLIPS"));
            view.PrimaryAction(); yield return null; Assert.That(view.Session.Phase,Is.EqualTo(DiscoveryPhase.Ready)); Assert.That(view.Session.RemainingFlips,Is.EqualTo(6));
        }
    }
}
