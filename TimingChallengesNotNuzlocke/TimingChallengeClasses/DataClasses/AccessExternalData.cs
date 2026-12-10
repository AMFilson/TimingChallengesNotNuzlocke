// Filename: AccessExternalData.cs
// Author: Andrew Filson Jr
// Date: 2026-12-10
// DESC: Used to access external data files for read and writes of json files.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

        // Convert live Rule objects into plain SavedRule objects
        // Rule is an abstract class, and JsonSerializer cannot recreate abstract classes directly
        public List<SavedRule> ConvertToSavedRules(ObservableCollection<Rule> activeRules)
        {
            // Create a new empty list that will hold the plain SavedRule objects ready for JSON
            List<SavedRule> savedRules = new List<SavedRule>();

            // Loop through every Rule currently displayed in the activeRules collection
            foreach (Rule rule in activeRules)
            {
                // Create a plain SavedRule and copy over the universal properties that all Rule objects share
                SavedRule saved = new SavedRule
                {
                    TimeLimit = rule.TimeLimit,
                    InitialTimeLimit = rule.InitialTimeLimit,
                    Action = rule.Action,
                    Consequence = rule.Consequence
                };

                // Check if this specific rule is actually a SeverityRule
                // If so then record RuleType as Severity and include its extra rating/severity properties
                if (rule is SeverityRule severityRule)
                {
                    saved.RuleType = "Severity";
                    saved.ActionRating = severityRule.ActionRating;
                    saved.ConsequenceRating = severityRule.ConsequenceRating;
                    saved.SeverityLevel = severityRule.SeverityLevel;
                }
                else
                {
                    // Otherwise it is a StandardRule, so mark RuleType as "Standard"
                    saved.RuleType = "Standard";
                }

                // Add this converted SavedRule to the list
                savedRules.Add(saved);
            }

            // Return the completed list so it can be stored inside ChallengeSaveData
            return savedRules;
        }

            // I want to try using these summary tags more often for documentation standards
        /// <summary>
        /// Converts plain SavedRule objects loaded from JSON back into live StandardRule or SeverityRule objects
        /// so MainWindow can display and count them down again
        /// </summary>  
        public ObservableCollection<Rule> ConvertToActiveRules(List<SavedRule> savedRules)
        {
            // Create a new empty ObservableCollection<Rule> to hold the recreated Rule objects.
            ObservableCollection<Rule> loadedRules = new ObservableCollection<Rule>();

            // Loop through every SavedRule that came out of the JSON file.
            foreach (SavedRule saved in savedRules)
            {
                // Check the RuleType tag we saved earlier to decide which subclass constructor to call.
                if (saved.RuleType == "Severity")
                {
                    // Recreate a SeverityRule using its 6-parameter constructor.
                    loadedRules.Add(new SeverityRule(
                        saved.TimeLimit,
                        saved.Action,
                        saved.Consequence,
                        saved.ActionRating,
                        saved.ConsequenceRating,
                        saved.SeverityLevel));
                }
                else
                {
                    // Recreate a StandardRule using its parameterized constructor
                    loadedRules.Add(new StandardRule(
                        saved.TimeLimit,
                        saved.Action,
                        saved.Consequence));
                }

                // Rule's constructor sets InitialTimeLimit = timeLimit (which is the remaining seconds)
                // Overwrite InitialTimeLimit with saved.InitialTimeLimit so when this rule later expires,
                // ReplaceExpiredRule gives the replacement rule the full original duration (ex. 30, 60, 90 or whatever)
                loadedRules[loadedRules.Count - 1].InitialTimeLimit = saved.InitialTimeLimit;
            }

            // Return the collection of live Rule objects back to MainWindow
            return loadedRules;
        }


    }
}
