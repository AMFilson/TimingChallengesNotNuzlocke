// Filename: ActionAndConsequenceStructure.cs
// Author: Andrew Filson Jr
// Date: 2026-12-10
// DESC: Represents a single action or consequence loaded from an external file, along with its rating.

using System;
using System.Collections.Generic;
using System.Text;

namespace TimingChallengesNotNuzlocke.TimingChallengeClasses
{
    public class ActionAndConsequenceStructure
    {
        // Properties to hold the text and rating of the action or consequence with getters and setters.
        public string Text { get; set; }
        public int Rating { get; set; }

        // Parameterized constructor for this class, allowing for the initialization of both the text and rating properties.
        public ActionAndConsequenceStructure(string text, int rating)
        {
            Text = text;
            Rating = rating;
        }
    }
}