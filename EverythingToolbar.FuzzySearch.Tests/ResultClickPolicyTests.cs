using System;
using System.IO;
using Config.Net;
using EverythingToolbar.App;
using EverythingToolbar.App.Search;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    public sealed class ResultClickPolicyTests : IDisposable
    {
        private readonly string _tempDir;

        public ResultClickPolicyTests()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "etb-clickpolicy-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, recursive: true);
        }

        [Theory]
        [InlineData(true, true, true)]
        [InlineData(true, false, false)]
        [InlineData(false, true, false)]
        [InlineData(false, false, false)]
        public void ShouldCloseAfterExecuteHonorsBothFlags(bool commandHides, bool setting, bool expected)
        {
            Assert.Equal(expected, ResultClickPolicy.ShouldCloseAfterExecute(commandHides, setting));
        }

        [Fact]
        public void SingleClickModeOpensOnSingleClickAndIgnoresDoubleClick()
        {
            Assert.Equal(
                ResultOpenAction.Open,
                ResultClickPolicy.ResolveClickAction(
                    isDoubleClickToOpen: false,
                    isDoubleClickEvent: false,
                    isPathColumn: false,
                    altHeld: false,
                    ctrlHeld: false,
                    shiftHeld: false
                )
            );
            Assert.Equal(
                ResultOpenAction.None,
                ResultClickPolicy.ResolveClickAction(
                    isDoubleClickToOpen: false,
                    isDoubleClickEvent: true,
                    isPathColumn: false,
                    altHeld: false,
                    ctrlHeld: false,
                    shiftHeld: false
                )
            );
        }

        [Fact]
        public void DoubleClickModeOpensOnDoubleClickAndIgnoresSingleClick()
        {
            Assert.Equal(
                ResultOpenAction.None,
                ResultClickPolicy.ResolveClickAction(
                    isDoubleClickToOpen: true,
                    isDoubleClickEvent: false,
                    isPathColumn: false,
                    altHeld: false,
                    ctrlHeld: false,
                    shiftHeld: false
                )
            );
            Assert.Equal(
                ResultOpenAction.Open,
                ResultClickPolicy.ResolveClickAction(
                    isDoubleClickToOpen: true,
                    isDoubleClickEvent: true,
                    isPathColumn: false,
                    altHeld: false,
                    ctrlHeld: false,
                    shiftHeld: false
                )
            );
        }

        [Theory]
        [InlineData(false, true, false, false, ResultOpenAction.ShowProperties)]
        [InlineData(false, false, true, false, ResultOpenAction.OpenPath)]
        [InlineData(false, false, false, true, ResultOpenAction.ShowInEverything)]
        [InlineData(true, false, false, false, ResultOpenAction.OpenPath)]
        public void ModifiersAndPathColumnSelectExpectedAction(
            bool isPath,
            bool alt,
            bool ctrl,
            bool shift,
            ResultOpenAction expected
        )
        {
            Assert.Equal(
                expected,
                ResultClickPolicy.ResolveClickAction(
                    isDoubleClickToOpen: false,
                    isDoubleClickEvent: false,
                    isPathColumn: isPath,
                    altHeld: alt,
                    ctrlHeld: ctrl,
                    shiftHeld: shift
                )
            );
        }

        [Fact]
        public void CloseOnExecuteAndHoverHighlightSettingsDefaultTrueAndPersist()
        {
            var ini = Path.Combine(_tempDir, "settings.ini");
            var first = SettingsProxy.Create(new ConfigurationBuilder<IToolbarSettings>().UseIniFile(ini).Build());
            Assert.True(first.IsCloseWindowOnExecute);
            Assert.True(first.IsHighlightRowOnMouseover);

            first.IsCloseWindowOnExecute = false;
            first.IsHighlightRowOnMouseover = false;

            var reloaded = SettingsProxy.Create(new ConfigurationBuilder<IToolbarSettings>().UseIniFile(ini).Build());
            Assert.False(reloaded.IsCloseWindowOnExecute);
            Assert.False(reloaded.IsHighlightRowOnMouseover);
        }
    }
}
