using System;
using EverythingToolbar.App;
using Xunit;

namespace EverythingToolbar.FuzzySearch.Tests
{
    /// <summary>
    /// Command-line routing for EverythingToolbar.Launcher.exe: the bare invocation toggles the
    /// compact popup (existing behaviour), --window/--expanded open the full search window,
    /// --run-setup-assistant keeps its meaning, and unknown arguments change nothing.
    /// </summary>
    public sealed class LaunchRequestTests
    {
        [Fact]
        public void Parse_EmptyArgs_TogglesPopup()
        {
            Assert.Equal(LaunchAction.TogglePopup, LaunchRequest.Parse(Array.Empty<string>()));
            Assert.Equal(LaunchAction.TogglePopup, LaunchRequest.Parse(null));
        }

        [Fact]
        public void Parse_UnknownArgs_TogglesPopup()
        {
            Assert.Equal(LaunchAction.TogglePopup, LaunchRequest.Parse(new[] { "--unknown" }));
            Assert.Equal(LaunchAction.TogglePopup, LaunchRequest.Parse(new[] { "-w" }));
            Assert.Equal(LaunchAction.TogglePopup, LaunchRequest.Parse(new[] { "window" }));
        }

        [Theory]
        [InlineData("--window")]
        [InlineData("--expanded")]
        [InlineData("--WINDOW")]
        [InlineData("--Expanded")]
        public void Parse_WindowSwitches_OpenSearchWindow(string arg)
        {
            Assert.Equal(LaunchAction.OpenSearchWindow, LaunchRequest.Parse(new[] { arg }));
        }

        [Fact]
        public void Parse_SetupAssistantSwitch_KeepsMeaning()
        {
            Assert.Equal(LaunchAction.ShowSetupAssistant, LaunchRequest.Parse(new[] { "--run-setup-assistant" }));
        }

        [Fact]
        public void Parse_FirstRecognizedSwitchWins()
        {
            Assert.Equal(
                LaunchAction.OpenSearchWindow,
                LaunchRequest.Parse(new[] { "--window", "--run-setup-assistant" })
            );
            Assert.Equal(
                LaunchAction.ShowSetupAssistant,
                LaunchRequest.Parse(new[] { "--run-setup-assistant", "--window" })
            );
        }
    }
}
