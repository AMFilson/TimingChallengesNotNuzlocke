// Filename: SavedRule.cs
// Author: Andrew Filson Jr
// Date: 2026-12-10
// DESC: contains the data structure for saving and loading rules, including their type, time limit, action, consequence, and ratings.

using System;
using System.Collections.Generic;
using System.Text;

namespace TimingChallengesNotNuzlocke.TimingChallengeClasses.DataClasses
{
    internal class SavedRule
    {
        // Stores "Standard" or "Severity" so we know which subclass to recreate when loading
        // adding a non-null default value for RuleType to avoid null reference exceptions when loading saved rules
        public string RuleType { get; set; } = "Standard";

        public int TimeLimit { get; set; }
        public int InitialTimeLimit { get; set; }
        // adding a non-null default value for Action to avoid null reference exceptions when loading saved rules
        public string Action { get; set; } = "";
        // adding a non-null default value for Consequence to avoid null reference exceptions when loading saved rules
        public string Consequence { get; set; } = "";

        // Only used when RuleType is Severity else gets ignored since no rating is needed for Standard rules
        public int ActionRating { get; set; }
        public int ConsequenceRating { get; set; }
        public int SeverityLevel { get; set; }
    }
}
