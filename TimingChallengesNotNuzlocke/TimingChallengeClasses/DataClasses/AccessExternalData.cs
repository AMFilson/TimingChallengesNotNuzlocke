// Filename: AccessExternalData.cs
// Author: Andrew Filson Jr
// Date: 2026-12-10
// DESC: Used to access external data files for read and writes of json files.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace TimingChallengesNotNuzlocke.TimingChallengeClasses.DataClasses
{
    internal class AccessExternalData
    {
        // read the json files using the provided file path and return the contents as a string
        // Path.Combine is used to ensure the correct file path is used irrespective of the O/S
        private readonly string actionOptionsFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "ActionOptions.json");
        private readonly string consequenceOptionsFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "ConsequenceOptions.json");

        // Modify how the Json files are read and written
        private readonly JsonSerializerOptions jsonSerializerOptions = new JsonSerializerOptions
        {
            // Makes the JSON output more readable for ppl
            WriteIndented = true,
            // Ensures property names are in camelCase
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        // Method to load the ActionOptions.json file at boot
        // Same method will be used to load the ConsequenceOptions.json file at boot
        // Then one more method to merge them together when actually creating a rule for the challenge
        public List<ActionAndConsequenceStructure> LoadActionOptions()
        {
 
            // Read the JSON file and deserialize it into a list of ActionAndConsequenceStructure objects
            string jsonString = File.ReadAllText(actionOptionsFilePath);
            return JsonSerializer.Deserialize<List<ActionAndConsequenceStructure>>(jsonString, jsonSerializerOptions);
        }

        public List<ActionAndConsequenceStructure> LoadConsequenceOptions()
        {
            // Read the JSON file and deserialize it into a list of ActionAndConsequenceStructure objects
            string jsonString = File.ReadAllText(consequenceOptionsFilePath);
            return JsonSerializer.Deserialize<List<ActionAndConsequenceStructure>>(jsonString, jsonSerializerOptions);
        }

    }
}
