// Filename: AccessExternalData.cs
// Author: Andrew Filson Jr
// Date: 2026-12-10
// DESC: Used to access external data files for read and writes of json files.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace TimingChallengesNotNuzlocke.TimingChallengeClasses.DataClasses
{
    internal class AccessExternalData
    {
        // read the json files using the provided file path and return the contents as a string
        private readonly string actionOptionsFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "ActionOptions.json");
    }
}
