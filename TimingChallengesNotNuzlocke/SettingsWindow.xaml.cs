// Filename: SettingsWindow.xaml.cs
// Author: Andrew Filson Jr
// Date: 2026-12-10
// DESC: logic for the secondary SettingsWindow. Displays stats, lets the user edit the goal/timers, and lets users save and load files

using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Intrinsics.Arm;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using TimingChallengesNotNuzlocke.TimingChallengeClasses.DataClasses;

namespace TimingChallengesNotNuzlocke
{

    public partial class SettingsWindow : Window

    {
        // Need an AccessExternalData object here so the Save and Load buttons can read/write JSON files
        private readonly AccessExternalData dataAccess = new AccessExternalData();

        // Holds a snapshot of whatever MainWindow passed in so we can save it if the user clicks Save
        private readonly ChallengeSaveData currentState;

        // Public properties so MainWindow can grab the updated goal and durations after this window closes
        public string UpdatedUsername { get; set; } = "";
        public string UpdatedGoal { get; set; } = "";
        public int UpdatedFirstTimeLimit { get; set; }
        public int UpdatedSecondTimeLimit { get; set; }
        public int UpdatedThirdTimeLimit { get; set; }

        // Kept internal because ChallengeSaveData is internal (otherwise this will throw an accessibility error)
        internal ChallengeSaveData? LoadedChallengeData { get; set; }

        // Constructor receives the current challenge state from MainWindow and fills out all the boxes
        internal SettingsWindow(ChallengeSaveData challengeCurrentState)
        {
            InitializeComponent();

            // store the values of each property of the ChallengeSaveData object passed in
            // from MainWindow so we can save it if the user clicks Save
            currentState = challengeCurrentState;
            // Store the current username so MainWindow can grab it after this window closes    
            UpdatedUsername = currentState.Username;

            // Fill the editable boxes with whatever values MainWindow currently has
            txtBoxUsername.Text = currentState.Username;
            txtBoxGoal.Text = currentState.OverallGoal;
            textBoxRule1Time.Text = currentState.FirstRuleTimeLimit.ToString();
            txtBoxRule2Time.Text = currentState.SecondRuleTimeLimit.ToString();
            txtBoxRule3Time.Text = currentState.ThirdRuleTimeLimit.ToString();

            // Format total seconds into hh:mm:ss just like Rule.cs formats mm:ss, then fill the read-only stats
            TimeSpan elapsed = TimeSpan.FromSeconds(currentState.TotalElapsedSeconds);
            txtElapsedTime.Text = elapsed.ToString(@"hh\:mm\:ss");
            txtCompletedRules.Text = currentState.CompletedRules.ToString();
            txtActiveRulesCount.Text = currentState.ActiveRules.Count.ToString();

        }

        // Saves the current challenge data + any edited settings to a JSON file picked by the user
        private void ButtonSaveChallenge_Click(object sender, RoutedEventArgs e)
        {
            // Make sure the user didn't leave bad text in the goal or timer boxes before saving
            if (!TryReadSettingsInputs())
            {
                return;
            }
            // property assignments to update the currentState object with any changes made in the SettingsWindow   
            currentState.Username = UpdatedUsername;
            currentState.OverallGoal = UpdatedGoal;
            currentState.FirstRuleTimeLimit = UpdatedFirstTimeLimit;
            currentState.SecondRuleTimeLimit = UpdatedSecondTimeLimit;
            currentState.ThirdRuleTimeLimit = UpdatedThirdTimeLimit;

            // Use SaveFileDialog instead of making the user type a file path manually
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                // Set the dialog properties to filter for JSON files and set a default file name
                Title = "Save Timing Challenge Data",
                Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*",
                FilterIndex = 1,
                DefaultExt = ".json",
                FileName = "TimingChallengeSaveFile.json",
                RestoreDirectory = true
            };

            // Depending on users choice/program errors we need to handle exceptions and display a messagebox if something goes wrong
            if (saveDialog.ShowDialog() == true)
            {
                try
                {// successful save, display a messagebox to let the user know it worked
                    dataAccess.SaveChallenge(saveDialog.FileName, currentState);
                    MessageBox.Show("Challenge data saved successfully.", "Save Complete", MessageBoxButton.OK);
                }
                // file access errors
                catch (IOException ex)
                {
                    MessageBox.Show($"A file access error occurred while saving: {ex.Message}");
                }
                catch (Exception ex)
                {// catch-all for any other errors that might occur
                    MessageBox.Show($"Could not save the challenge file: {ex.Message}");
                }
            }
        }

        // Loads a saved json file and passes it back to MainWindow
        private void ButtonLoadChallenge_Click(object sender, RoutedEventArgs e)

        {   // Use OpenFileDialog to let the user pick a file instead of typing a path manually
            OpenFileDialog openDialog = new OpenFileDialog
            {
                // Set the dialog properties to filter for JSON files and set a default file name
                Title = "Load Timing Challenge Save File",
                Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*",
                FilterIndex = 1,
                DefaultExt = ".json",
                RestoreDirectory = true
            };

            if (openDialog.ShowDialog() == true)
            {
                try
                {   // Attempt to load the challenge data from the selected file
                    ChallengeSaveData? loadedData = dataAccess.LoadChallenge(openDialog.FileName);
                    if (loadedData == null)
                    {
                        MessageBox.Show("The selected file did not contain valid challenge data.", "Load Error", MessageBoxButton.OK);
                        return;
                    }

                    // Save the loaded object into LoadedChallengeData, then close with DialogResult = true
                    // so MainWindow knows it should swap in the loaded challenge right away
                    LoadedChallengeData = loadedData;
                    MessageBox.Show("File loaded successfully.", "Load Complete", MessageBoxButton.OK, MessageBoxImage.Information);

                    DialogResult = true;
                    Close();
                }
                // Handle specific exceptions down to generic exceptions
                catch (FileNotFoundException ex)
                {
                    MessageBox.Show($"The selected file could not be found: {ex.Message}");
                }
                catch (JsonException ex)
                {
                    MessageBox.Show($"The file is not valid JSON challenge data: {ex.Message}", "Invalid File Format");
                }
                catch (IOException ex)
                {
                    MessageBox.Show($"A file access error occurred while loading: {ex.Message}", "File Error");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Could not load the challenge file: {ex.Message}");
                }
            }
        
        }
        // All of this reads the value from each textbox, and checks for valid input before saving or applying any changes.
        // If any input is invalid, it shows a messagebox and returns false to prevent saving/applying.
        private bool TryReadSettingsInputs()
        {
            // removes any whitespace from goal for username textbox and then checks if empty/null
            string username = txtBoxUsername.Text.Trim();
            if (string.IsNullOrWhiteSpace(username))
            {
                // If the username is empty or whitespace, show a messagebox
                // then focus to the username textbox so the user can fix it before saving/applying changes
                // same logic is applied to all if statements below for each rule and goal
                MessageBox.Show("Please enter a username.");
                txtBoxUsername.Focus();
                return false;
            }
            // removes any whitespace from goal for challenge textbox and then checks if empty/null
            string goal = txtBoxGoal.Text.Trim();
            if (string.IsNullOrWhiteSpace(goal))
            {
                MessageBox.Show("Please enter an overall challenge goal.");
                txtBoxGoal.Focus();
                return false;
            }

            // Same check repeating for each rule 1/2/3, user must define a time greater than 0 seconds for each rule
            // If any rule is invalid, it shows a messagebox and returns false to prevent saving/applying.
            if (!int.TryParse(textBoxRule1Time.Text, out int time1) || time1 <= 0)
            {
                MessageBox.Show("Rule 1 time limit must be a whole number greater than 0 seconds.");
                textBoxRule1Time.Focus();
                return false;
            }

            if (!int.TryParse(txtBoxRule2Time.Text, out int time2) || time2 <= 0)
            {
                MessageBox.Show("Rule 2 time limit must be a whole number greater than 0 seconds.");
                txtBoxRule2Time.Focus();
                return false;
            }

            if (!int.TryParse(txtBoxRule3Time.Text, out int time3) || time3 <= 0)
            {
                MessageBox.Show("Rule 3 time limit must be a whole number greater than 0 seconds.");
                txtBoxRule3Time.Focus();
                return false;
            }

            // Once validated each rule is stored in a local variable so MainWindow can use them
            UpdatedUsername = username;
            UpdatedGoal = goal;
            UpdatedFirstTimeLimit = time1;
            UpdatedSecondTimeLimit = time2;
            UpdatedThirdTimeLimit = time3;
            return true;
        }

        // Validates inputs and closes with DialogResult = true so MainWindow applies the new goal/timers
        private void ButtonApply_Click(object sender, RoutedEventArgs e)
        {
            // run the TryReadSettingsInputs() method to validate the inputs before applying changes
            if (TryReadSettingsInputs())
            {
                DialogResult = true;
                Close();
            }
        }

        // logic to close the SettingsWindow without applying any changes. MainWindow will ignore any changes made in this window.
        private void bttnCancel_Click(object sender, RoutedEventArgs e)
        {
            // I have the cancel button set to IsCancel = true in XAML, so this will close the window without applying changes
            // But this logic exists in the event that I change IsCancel = false and want to handle the click event manually
            DialogResult = false;

        }
    }
}
