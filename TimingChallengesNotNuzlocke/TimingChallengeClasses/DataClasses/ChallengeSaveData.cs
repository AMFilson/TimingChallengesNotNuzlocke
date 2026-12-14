// Filename: ChallengeSaveData.cs
// Author: Andrew Filson Jr
// Date: 2026-12-10
// DESC: Represents the data that is stored and retrieved for a timing challnge, including all the rules,
// any completed challnges, any active rules along with their remaining duration

using System;
using System.Collections.Generic;
using System.Text;

namespace TimingChallengesNotNuzlocke.TimingChallengeClasses.DataClasses
{

    // Anything listed as a property in this class is saved to a file
    // when the user clicks "Save Challenge" in the settings window,
    // and is loaded from a file when the user clicks "Load Challenge" in the settings window.
    internal class ChallengeSaveData
    {

        // player username, used for display in the main window and for saving/loading challenge data
        public string Username { get; set; } = "Miggy";
        // Overall goal text configured in the secondary window when opened
        public string OverallGoal { get; set; } = "Do your best and have fun";

        // Challenge statistics and timer state
        public int CompletedRules { get; set; }
        public int TotalElapsedSeconds { get; set; }
        public bool IsChallengeStarted { get; set; }
        public bool IsChallengeActive { get; set; }

        // Configurable rule durations in seconds
        public int FirstRuleTimeLimit { get; set; } = 30;
        public int SecondRuleTimeLimit { get; set; } = 60;
        public int ThirdRuleTimeLimit { get; set; } = 90;

        // The list of currently active rules saved in plain form
        public List<SavedRule> ActiveRules { get; set; } = new List<SavedRule>();
    }
}
