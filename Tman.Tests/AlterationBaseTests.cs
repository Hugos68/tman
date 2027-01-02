using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using Tman.Core.Alterations;
using Tman.Core.Maps;
using Xunit;

namespace Tman.Tests
{
    /// <summary>
    /// Tests for the pre-applied steps, naming and UID regeneration in the alteration base classes.
    /// </summary>
    public class AlterationBaseTests
    {
        [Fact]
        public void PreappliedStepsRunBeforeTheAlterationsOwnLogic()
        {
            var order = new List<string>();
            var map = TestServices.LoadTestMap();
            using var services = TestServices.Build();
            new RecordingAlteration(order).Apply(map, TestServices.Context(services));
            Assert.Equal(["step", "run"], order);
        }

        [Fact]
        public void ApplyingAnAlterationRegeneratesTheMapUid()
        {
            var map = TestServices.LoadTestMap();
            var uid = map.Uid;
            using var services = TestServices.Build();
            new RecordingAlteration([]).Apply(map, TestServices.Context(services));
            Assert.False(string.IsNullOrEmpty(map.Uid));
            Assert.NotEqual(uid, map.Uid);
        }

        [Fact]
        public void AStandardAlterationAppendsItsDisplayNameInParentheses()
        {
            var map = TestServices.LoadTestMap();
            var name = map.Name;
            using var services = TestServices.Build();
            new NamedAlteration("Custom Name").Apply(map, TestServices.Context(services));
            Assert.Equal($"{name} (Custom Name)", map.Name);
        }

        /// <summary>
        /// Test alteration that records when its pre-applied step and its own logic run.
        /// </summary>
        private sealed class RecordingAlteration(List<string> order) : Alteration
        {
            protected override IEnumerable<Alteration> PreappliedAlterations => [new Recorder(order, "step")];

            protected override void Run(Map map, AlterationContext context) => order.Add("run");
        }

        /// <summary>
        /// Test step that appends its label to a shared execution log.
        /// </summary>
        private sealed class Recorder(List<string> order, string label) : Alteration
        {
            protected override void Run(Map map, AlterationContext context) => order.Add(label);
        }

        /// <summary>
        /// Test alteration that exposes a configurable human-readable display name.
        /// </summary>
        private sealed class NamedAlteration(string displayName) : StandardAlteration
        {
            protected override string DisplayName => displayName;
        }
    }
}
