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
        // Gotta add the ? to the return type because JsonSerializer.Deserialize can return null if the file is empty or invalid
        public List<ActionAndConsequenceStructure>? LoadActionOptions()
        {
 
            // Read the JSON file and deserialize it into a list of ActionAndConsequenceStructure objects
            string jsonString = File.ReadAllText(actionOptionsFilePath);
            return JsonSerializer.Deserialize<List<ActionAndConsequenceStructure>>(jsonString, jsonSerializerOptions);
        }

        public List<ActionAndConsequenceStructure>? LoadConsequenceOptions()
        {
            // Read the JSON file and deserialize it into a list of ActionAndConsequenceStructure objects
            string jsonString = File.ReadAllText(consequenceOptionsFilePath);
            return JsonSerializer.Deserialize<List<ActionAndConsequenceStructure>>(jsonString, jsonSerializerOptions);
        }

        // Private method used to read json files then turn them into Rules
        // Keeping this in one method helps to avoid repeating the same file-reading code for actions and consequences
        private List<ActionAndConsequenceStructure> LoadOptionsFromFile(string filePath)
        {
            // Step 1: Check whether the file actually exists on disk before trying to read it
            // If missing then throw a FileNotFoundException so trycatch in mainwindow.xaml.cs can catch and prompt user
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Could not find required data file: {filePath}");
            }

            // Step 2: Read the entire JSON file into a single string variable in memory
            string jsonText = File.ReadAllText(filePath);

            // Step 3: Convert (deserialize) the JSON string into a list of ActionAndConsequenceStructure objects (Rules) using the System.Text.Json library.
            // For each { "Text": "...", "Rating": ... } entry in the JSON, JsonSerializer calls the
            // ActionAndConsequenceStructure(string text, int rating) constructor
            // The "?" after the List type means Deserialize could return null if the file is empty/null
            List<ActionAndConsequenceStructure>? loadedOptions =
                JsonSerializer.Deserialize<List<ActionAndConsequenceStructure>>(jsonText, jsonSerializerOptions);

            // Step 4: Verify that at least one item is returned else throw an InvalidDataException.
            if (loadedOptions == null || loadedOptions.Count == 0)
            {
                throw new InvalidDataException($"The data file is empty or invalid: {filePath}");
            }

            // Step 5: Return the populated list back to LoadActions() or LoadConsequences()
            return loadedOptions;
        }

        // Saves the entire ChallengeSaveData object to a JSON file
        // weherever the user specifies, overwriting any existing file with the same name.
        public void SaveChallenge(string filePath, ChallengeSaveData saveData)
        {
            // Convert ChallengeSaveData object and all of its properties/lists into a JSON string.
            string jsonText = JsonSerializer.Serialize(saveData, jsonSerializerOptions);

            // Write that JSON string to the file path. If the file already exists, WriteAllText overwrites it
            // if it does not exist yet, WriteAllText creates it
            File.WriteAllText(filePath, jsonText);
        }

        // Loads ChallengeSaveData object from a JSON file that already exists
        // Had to add the ? to ChallengeSaveData return type because JsonSerializer.Deserialize can return null if the file is empty or invalid
        public ChallengeSaveData? LoadChallenge(string filePath)
        {
            // Check that the file exists before attempting to read it, else throw an exception
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Could not find save file: {filePath}");
            }

            // Read all JSON text from the file into string.
            string jsonText = File.ReadAllText(filePath);

            // Convert the JSON string back into a ChallengeSaveData object and return it to the caller
            return JsonSerializer.Deserialize<ChallengeSaveData>(jsonText, jsonSerializerOptions);
        }




    }
}
