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

            currentState = challengeCurrentState;

            // Fill the editable boxes with whatever values MainWindow currently has
            goalTextBox.Text = currentState.OverallGoal;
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
            // property assignments to update the currentState object with any changes made in the SettingsWindow   
            currentState.OverallGoal = UpdatedGoal;
            currentState.FirstRuleTimeLimit = UpdatedFirstTimeLimit;
            currentState.SecondRuleTimeLimit = UpdatedSecondTimeLimit;
            currentState.ThirdRuleTimeLimit = UpdatedThirdTimeLimit;

            // Use SaveFileDialog instead of making the user type a file path manually
            SaveFileDialog saveDialog = new SaveFileDialog
            {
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
    }
}
