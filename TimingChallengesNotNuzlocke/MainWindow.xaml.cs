// Filename: MainWindow.xaml.cs
// Author: Andrew Filson Jr
// Date: 2026-11-01
// Updated: 2026-12-13
// DESC: This class contains the main logic of this TimingChallengesNotNuzlocke project. And data for Actions and Consequences.

using System.Collections.ObjectModel;

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

// Need to add this reference else it cant find my Rules.cs class
// Just telling it where to go, ie. referencing the namespace which is defined at the top of the Rules.cs file
using TimingChallengesNotNuzlocke.TimingChallengeClasses;

using TimingChallengesNotNuzlocke.TimingChallengeClasses.DataClasses;

namespace TimingChallengesNotNuzlocke
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {



        // A collection that contains all active rules, used to dynamically add and remove rules from the UI
        // As they are generated and expired. ObservableCollection is used so that the UI
        // can automatically update when the collection changes.
        private ObservableCollection<Rule> activeRules = new ObservableCollection<Rule>();


        // A property used to indicate whether the challenge
        // is currently active or not, this will be used to pause and unpause all timers.
        private bool isChallengeActive = false;

        // Variable to store all completed rules
        private int completedRules = 0;

        // Max limit for how insane the severity can get
        private const int MaxHighSeverityAllowed = 9;
        // capping amount of rules that can be at max
        private const int MaxHighSeverityActiveCount = 1;

        public MainWindow()
        {

            InitializeComponent();

            // Set how often the timer ticks (1 sec) and hook up the Tick method once at startup.
            // Putting += here instead of StartRuleCountdownTimer makes sure loading a save never makes it tick twice as fast.
            ruleCountdownTimer.Interval = TimeSpan.FromSeconds(decrementRate);
            // cleared the nullability warning since the event handler is
            // now defined as nullable via 'object? sender'
            ruleCountdownTimer.Tick += RuleCountdownTimerTick;

            // Gotta load the actions and consequences from the JSON files before making any rules
            // placeholder method call here for now till i can write the logic
            LoadExternalRuleData();

            // Call the GenerateInitialRules method to create the first 3 random rules when the main window initializes
            GenerateInitialRules();

            // connect the activeRules collection to the ListBox in the UI
            activeRulesList.ItemsSource = activeRules;

            // Update the control states based on loaded saved data or initial state,
            // this will disable the Start button and enable Pause if a save is loaded
            UpdateControlState();

            // Sync up the status bar right when the window opens
            UpdateStatusBar();

        }


        private readonly AccessExternalData dataAccess = new AccessExternalData();

        // replacing the 2 arrays for possible actions and their ratings with a list reference to
        // the new dataAccess class that will handle all external data for the project
        private List<ActionAndConsequenceStructure> possibleActions = new List<ActionAndConsequenceStructure>();
        // replacing the 2 arrays for possible consequences and their ratings with a list reference to
        // the new dataAccess class that will handle all external data for the project
        private List<ActionAndConsequenceStructure> possibleConsequences = new List<ActionAndConsequenceStructure>();

        // technically not constants anymore so fixed naming convention and removed const keyword
        // can now be modified by user via settingswindow and saved to a file,
        // but still private so no one else can modify them outside of permitted methods
        private int firstRuleTimeLimit = 30;
        private int secondRuleTimeLimit = 60;
        private int thirdRuleTimeLimit = 90;


        private bool isChallengeStarted = false;
        private int totalElapsedSeconds = 0;
        // The overall goal of the timing challenge, set in the settings window and displayed in the main window
        private string overallGoal = "Do your best and have fun";
        // stores the players username for display in the main window and for saving/loading challenge data
        private string username = "Miggy";

        // I need an object for random number generation to select a random action and consequence from the arrays above.
        // As well as for setting timers
        // set to readonly no need for anyone to be able to reassign
        private readonly Random randomNumberGenerator = new Random();


        // Now when the program starts I want to generate 3 random Rules to be displayed in the UI.
        // Each rule will have a timer of 5,10, and 15 minutes respectively.
        // When the timer runs out, the rule will be removed from the UI and a new random rule will be generated.
        // Each rule should derive from my Rules class
        private Rule CreateRandomRule(int timeLimit)

           
        {
           //logic for invalid rule exceptions and any changes ill have to make goes here
           try 
            {

                // The objective here is to replicate the code below
                // I will still generate a random string since using list instead of arrays
                //switched from lengths to count
                int actionIndexValue = randomNumberGenerator.Next(possibleActions.Count);
                int consequenceIndexValue = randomNumberGenerator.Next(possibleConsequences.Count);

                // Grab the wording 'Text' and severity number 'Rating from each loaded object
                string action = possibleActions[actionIndexValue].Text;
                string consequence = possibleConsequences[consequenceIndexValue].Text;
                int actionRating = possibleActions[actionIndexValue].Rating;
                int consequenceRating = possibleConsequences[consequenceIndexValue].Rating;

                // Derive the severity level
                double average = (actionRating + consequenceRating) / 2.0;
                int severityLevel = (int)Math.Round(average, MidpointRounding.AwayFromZero);


                // There are 2 possibilities of rules, but method should allow an infinite amount of possibilities
                // With current design a maxValue of 2 makes sense but wouldnt be able to use bool design if I want
                // To convert to a 1 dimesional loop.
                int maxValue = 2;

                // every time this function runs, a TF check occurs to see if a random number is equal to
                // the value of a possibility, if so the corresponding rule is generated,
                // Otherwise simply repeat this for the amount of possibilities
                // could be converted to a loop too? idk its getting late
                bool severePossibilities = randomNumberGenerator.Next(maxValue) == 1;
                if (severePossibilities)
                {
                    // Count how many currently active SeverityRule items exceed MaxHighSeverityAllowed
                    int activeHighSeverity = 0;
                    foreach (Rule individualRule in activeRules)
                    {
                        //if the individual rule is a severe rule and it matches or exceeedes the severity cap, count it
                        // Once we reach 1 rule that is at or above the severity limit, no more severe rules can be made
                        if (individualRule is SeverityRule severityRule && severityRule.SeverityLevel >= MaxHighSeverityAllowed)
                        {
                            activeHighSeverity++;
                        }
                    }

                    // Fall back to a StandardRule if we already hit the max allowed qty of severe rules above a certain severity limit
                    if ( activeHighSeverity >= MaxHighSeverityActiveCount)
                    {
                        return new StandardRule(timeLimit, action, consequence);
                    }
                    //Otherwise just create another severity rule
                    return new SeverityRule(timeLimit, action, consequence, actionRating, consequenceRating, severityLevel);
                }
                else // default is gonna be a StandardRule
                {
                    Rule newRule = new StandardRule(timeLimit, action, consequence);
                    return newRule;
                }


               
            } // Genius over here realizes I wont get this to compile without returning a rule even if I try catch
            catch (InvalidRuleException) 
            {
                
                MessageBox.Show("I can't believe its not a valid rule, it's an InvalidRuleException");
                // I gotta put this rule here if I mess up
                return new StandardRule(timeLimit, "You messed up", "discard your brain");
            }


        }

        // A function for the first 3 random rules, ill call this when main window initializes
        // This can be easily converted into an AddRule() function in the future but I will want to define a limit for  of additions
        // my own understanding and simplicity.
        private void GenerateInitialRules()
        {
            //clear list of all active rules
            activeRules.Clear();
            //set completion tracker back to 0
            completedRules = 0;
            // Create 3 random rules with modular time limits and insert the values into the activeRules collection
            activeRules.Add(CreateRandomRule(firstRuleTimeLimit));
            activeRules.Add(CreateRandomRule(secondRuleTimeLimit));
            activeRules.Add(CreateRandomRule(thirdRuleTimeLimit));
        }

        // a function that will be called when a rule's timer runs out,
        // this function will remove the rule from the UI and generate a new random rule with the same time limit.
        private void ReplaceExpiredRule(Rule expiredRule)
        {
            // Remove the expired rule from the active rules list
            activeRules.Remove(expiredRule);

            // Generate a new random rule object with the same time limit as the rule that just expired
            activeRules.Add(CreateRandomRule(expiredRule.InitialTimeLimit));
        }

        // use the DispatcherTimer class to create a timer that will decrement the time limit of each rule every second.
        private DispatcherTimer ruleCountdownTimer = new DispatcherTimer();

        // Decrement rate in seconds for RuleCountdownTimer
        private int decrementRate = 1;

        // Start the countdown timer for all active rules, this will be called when the Start Challenge button is clicked.
        // When the timer for a rule runs out, it will call the ReplaceExpiredRule function
        // to remove the expired rule and generate a new random rule with the same time limit
        // Basically just runs a timer that uses the RuleCountdownTimerTick() function every 1 second to
        // decrement the value of each rules TimeLimit by 1, every 1 second.
        private void StartRuleCountdownTimer()
        {
            try
            {
                // Flip both flags to true so we know the challenge started and isn't paused
                isChallengeStarted = true;
                isChallengeActive = true;
                ruleCountdownTimer.Start();

                // UpdateControlState() handles disabling Start and enabling Pause now
                // Moved that out of ButtonStartChallenge so loading a save file can reuse the exact same logic
                UpdateControlState();
            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show($"Wallahi bro, an ArgumentOutOfRange exception occurred");

            }
            // idk why i did an argument exception here but converted to a general exception catch
            // since I dont know what else could go wrong
            catch (Exception)
            {
                MessageBox.Show($"A genernal Exception occurred");

            }
        }

        // an event handler for the Tick event of the timer,
        // this will be called every second and will check if any rule's timer has run out.
        private void RuleCountdownTimerTick(object? sender, EventArgs e)
        {
            // Check if the challenge is active, if so it decrementsbased off the decrementRate variable else it remains paused
            if (!isChallengeActive)
            {
                return;
            }

            // Add 1 second to the overall challenge timer every tick so
            // SettingsWindow and the StatusBar have live updates of the overall time spent on the challenge
            totalElapsedSeconds++;

            // Basic exception handling for any errors I happened to miss when trying to decrement the timers for the rules
            try
            {   // Iterate through the active rules and decrement their time limits
                // There should be no way to get an index out of range error here since
                // the for loop is based off the activeRules.Count property and index starts at 0 to Count -1
                // but exception handling is used here to display applicability and error 
                for (int individualActiveRule = 0; individualActiveRule < activeRules.Count; individualActiveRule++)
                {
                    // Here we decrement the time limit of each rule and check if the timeLimit is <= 0
                    // If it is we call the ReplaceRule function to remove the expired rule
                    // and generate a new random rule with the same time limit.
                    Rule currentRule = activeRules[individualActiveRule];
                    currentRule.TimeLimit--;
                    // If the time limit has run out, replace the rule
                    if (currentRule.TimeLimit <= 0)
                    {   
                        // increment the counter of all rules for tracking
                        completedRules++;
                        ReplaceExpiredRule(currentRule);
                    }
                }
                // Refresh the ListBox to update the displayed time limits on the UI
                activeRulesList.Items.Refresh();

                // Update the bottom StatusBar so the overall time and completed count on frontend UI
                UpdateStatusBar();
            }

            catch (Exception ex)
            {
                // I'd like to know exactly where I messed up
                MessageBox.Show($"An error occurred with the RuleCountdownTimerTick function: {ex.Message}");
            }
        }

        // An event handler that shuts down the application when the Close button is clicked
        private void CloseApplication(object sender, RoutedEventArgs e)
        {
            //End and exit application
            // optting for this since its a 1 window application
            Application.Current.Shutdown();

            //shutdown only 1 window
            //this.Close();

        }

        // An event handler that triggers the Rule CountdownTimer function when the Start Challenge button is clicked.
        private void ButtonStartChallenge(object sender, RoutedEventArgs e)
        {
            // Set the parameters, create a timer, and start the countdown for all rules.
            StartRuleCountdownTimer();
            // Removed the old "if (sender is Button startChallengeButton)" disable logic from here
            // because UpdateControlStates() now is used to disable startChallengeButton using its x:Name,
    
          

        }

        // An event handler that will pause or unpause all active challenge timers when the Pause All Timers button is clicked.
        private void ButtonPauseTimers(object sender, RoutedEventArgs e)
        {

            // Don't let the user pause/resume if they haven't even started the challenge yet
            if (!isChallengeStarted)
            {
                MessageBox.Show("Start the challenge first before trying to pause or resume the timers.");
                return;
            }

            //flip flop, hip hop
            isChallengeActive = !isChallengeActive;
            //removed old logic that was checking the button content
            //to determine if it should pause or resume, now just calls UpdateControlState()
            //to handle the button content and enabled state
            UpdateControlState();
        }

        // An event handler that will replace the last created rule with a new random rule
        // with the same time limit when the Change Last Rule button is clicked.
        private void ButtonChangeLastRule(object sender, RoutedEventArgs e)
        {
            // Basic exception handling to catch any potential errors that may occur during the replacement process
            try
            {
                // Grabs the highest index rule and replaces it with a new random rule with the same time limit.
                if (activeRules.Count > 0)
                {
                    // grab the the last created rule based off index and assign it to a variable
                    Rule lastCreatedRule = activeRules[activeRules.Count - 1];
                    // Call the Replace Expired rule function to remove it and generate a new random rule
                    ReplaceExpiredRule(lastCreatedRule);
                }
                else
                {
                    MessageBox.Show("No active rules to replace.");
                }
            }

            // If for whatever reason the index is out of range, display an explicit message to indicate that
            catch (IndexOutOfRangeException ex)
            {
                MessageBox.Show($"Index out of range error: {ex.Message}");
            }
            // General exception handling to catch any unexpected errors that may occur
            // during the replacement process
            // ex is what is gets the message describing the exception but not sure what the prompt
            // would look like without the ex
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private void ButtonShowCompletedCount(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                $"Total rules completed so far: {completedRules}\nCurrently active rules: {activeRules.Count}",
                "Completed Rules");
        
         }

        // Updates the overall time and completed rules shown in the bottom StatusBar
        private void UpdateStatusBar()
        {
            TimeSpan elapsed = TimeSpan.FromSeconds(totalElapsedSeconds);
            // update the content of the TextBox controls in the StatusBar
            // with the formatted elapsed time and completed rules count
            txtOverallTime.Text = $"Overall Time: {elapsed:hh\\:mm\\:ss}";
            txtCompletedRulesStatus.Text = $"Completed Rules: {completedRules}";
        }

        // Grabs the actions and consequences from our external JSON files at startup.
        // If a file is missing or broken, it falls back to a basic rule so the program doesn't crash.
        private void LoadExternalRuleData()
        {
            try
            {
                List<ActionAndConsequenceStructure>? loadedActions = dataAccess.LoadActionOptions();
                List<ActionAndConsequenceStructure>? loadedConsequences = dataAccess.LoadConsequenceOptions();

                // Make sure neither file came back empty/null before trying to use them
                if (loadedActions == null || loadedActions.Count == 0 || loadedConsequences == null || loadedConsequences.Count == 0)
                {
                    MessageBox.Show("One of the external rule files was empty. Using fallback defaults instead.", "Data Load Warning");
                    LoadFallbackRuleData();
                    return;
                }

                possibleActions = loadedActions;
                possibleConsequences = loadedConsequences;
            }
            catch (FileNotFoundException ex)
            {   // If the file is missing, show a message and load fallback data
                MessageBox.Show($"Could not find an external data file: {ex.Message}\nUsing fallback defaults instead.", "Missing Data File");
                LoadFallbackRuleData();
            }
            catch (JsonException ex)
            {   // If the JSON is malformed, show a message and load fallback data
                MessageBox.Show($"One of the JSON data files is formatted wrong: {ex.Message}\nUsing fallback defaults instead.", "Invalid Data File");
                LoadFallbackRuleData();
            }
            catch (Exception ex)
            {   // Catch any other unexpected exceptions and load fallback data
                MessageBox.Show($"Something went wrong loading actions/consequences: {ex.Message}\nUsing fallback defaults instead.", "Data Load Warning");
                LoadFallbackRuleData();
            }
        }

        // Just a bare-minimum backup rule in case the JSON files are missing
        private void LoadFallbackRuleData()
        {
            possibleActions = new List<ActionAndConsequenceStructure>
            {
                new ActionAndConsequenceStructure("If you use three potions", 8)
            };
            possibleConsequences = new List<ActionAndConsequenceStructure>
            {
                new ActionAndConsequenceStructure("remove all armor", 5)
            };
        }

        // Keeps the Start and Pause/Resume buttons accurate
        // whether the user clicked Start or loaded a save file
        private void UpdateControlState()
        {
            // Disable Start Challenge once the challenge has started
            // and re-enable it if a non-started save is loaded
            startChallengeButton.IsEnabled = !isChallengeStarted;
            // Don't let the Pause button be used until the challenge has actually started
            pauseAllTimersButton.IsEnabled = isChallengeStarted;

            if (isChallengeActive)
            {
                pauseAllTimersButton.Content = "_Pause All Timers";
            }
            else
            {
                pauseAllTimersButton.Content = "_Resume All Timers";
            }
        }

        // Packs all info about current state of program into one
        // ChallengeSaveData object so we can pass it to SettingsWindow
        private ChallengeSaveData BuildCurrentSaveData()
        {
            return new ChallengeSaveData
            {
                Username = username,
                OverallGoal = overallGoal,
                CompletedRules = completedRules,
                TotalElapsedSeconds = totalElapsedSeconds,
                IsChallengeStarted = isChallengeStarted,
                IsChallengeActive = isChallengeActive,
                FirstRuleTimeLimit = firstRuleTimeLimit,
                SecondRuleTimeLimit = secondRuleTimeLimit,
                ThirdRuleTimeLimit = thirdRuleTimeLimit,

                // Convert the activeRules ObservableCollection to a List of SavedRule objects for serialization
                ActiveRules = dataAccess.ConvertToSavedRules(activeRules)
            };
        }

        // Takes a loaded ChallengeSaveData object and puts all its values back onto MainWindow
        private void ApplyLoadedSaveData(ChallengeSaveData loadedData)
        {
            // Stop the timer for a second while we swap everything out
            ruleCountdownTimer.Stop();

            username = loadedData.Username;
            overallGoal = loadedData.OverallGoal;
            completedRules = loadedData.CompletedRules;
            totalElapsedSeconds = loadedData.TotalElapsedSeconds;
            firstRuleTimeLimit = loadedData.FirstRuleTimeLimit;
            secondRuleTimeLimit = loadedData.SecondRuleTimeLimit;
            thirdRuleTimeLimit = loadedData.ThirdRuleTimeLimit;
            isChallengeStarted = loadedData.IsChallengeStarted;
            isChallengeActive = loadedData.IsChallengeActive;

            // Clear and repopulate the existing activeRules list instead of making a new one,
            // otherwise activeRulesList in the UI would still be stuck watching the old list
            activeRules.Clear();
            ObservableCollection<Rule> restoredRules = dataAccess.ConvertToActiveRules(loadedData.ActiveRules);
            foreach (Rule rule in restoredRules)
            {
                activeRules.Add(rule);
            }

            activeRulesList.Items.Refresh();

            // If the saved game had already started, start the timer back up
            if (isChallengeStarted)
            {
                ruleCountdownTimer.Start();
            }
            // whenever this method runs the UI needs to be updated to reflect the loaded save data
            UpdateControlState();
            UpdateStatusBar();
        }

        // Open the settings window from the main window,
        // passing in the current save data and a callback to apply any changes made in settings
        private void ButtonOpenSettings_Click(object sender, RoutedEventArgs e)
        {
            // Grab a snapshot of where the challenge is at right now and pass it into SettingsWindow
            ChallengeSaveData snapshot = BuildCurrentSaveData();
            // Create a new instance of the SettingsWindow, passing in the snapshot of current save data as a parameter to the constructor
            SettingsWindow settingsWindow = new SettingsWindow(snapshot);
            // define a variable to check the existing value of isChallengeActive before opening the settings window
            // This is so you can pause any timers running when interacting with submenus and then resume them when you close the settings window
            bool wasProgramActiveBeforeSubmenu = isChallengeActive;

            if (wasProgramActiveBeforeSubmenu == true)
            {
                // Pause the program/challenge timers while the settings window is open
                isChallengeActive = false;
                UpdateControlState();
            }

            // ShowDialog pauses here until the settings window is closed
            // If it returns true, the user clicked Apply Changes or Load File
            // if they just hit the x button or cancel then nothing happens and it returns false
            if (settingsWindow.ShowDialog() == true)
            {
                // If they loaded a save file inside settings window, swap the whole challenge over to that file
                if (settingsWindow.LoadedChallengeData != null)
                {
                    ApplyLoadedSaveData(settingsWindow.LoadedChallengeData);
                }
                else
                {
                    // Set a variable to track if any of the time limits were changed, so I can update the active rules accordingly
                    bool timeLimitsChanged = false;

                    // Check if any of the 3 rule durations are different from what we had before
                    if (firstRuleTimeLimit != settingsWindow.UpdatedFirstTimeLimit || secondRuleTimeLimit != settingsWindow.UpdatedSecondTimeLimit || thirdRuleTimeLimit != settingsWindow.UpdatedThirdTimeLimit)
                    {
                        timeLimitsChanged = true;
                    }

                    // Save the new goal and rule durations from SettingsWindow
                    username = settingsWindow.UpdatedUsername;
                    overallGoal = settingsWindow.UpdatedGoal;
                    firstRuleTimeLimit = settingsWindow.UpdatedFirstTimeLimit;
                    secondRuleTimeLimit = settingsWindow.UpdatedSecondTimeLimit;
                    thirdRuleTimeLimit = settingsWindow.UpdatedThirdTimeLimit;

                    // If timeLimitsChanged is true, apply the new times to the 3 active rules right away and refresh the ListBox
                    // If they only changed the goal, then nothing is done to modify the timersof any active rules
                    if (timeLimitsChanged == true && activeRules.Count >= 3)
                    {
                        activeRules[0].InitialTimeLimit = firstRuleTimeLimit;
                        activeRules[0].TimeLimit = firstRuleTimeLimit;

                        activeRules[1].InitialTimeLimit = secondRuleTimeLimit;
                        activeRules[1].TimeLimit = secondRuleTimeLimit;

                        activeRules[2].InitialTimeLimit = thirdRuleTimeLimit;
                        activeRules[2].TimeLimit = thirdRuleTimeLimit;

                        activeRulesList.Items.Refresh();
                    }
                }
            }
            // Resume any timers that were running before the settings window was opened
            // scoped to the event handler/method so it happens whether the
            // user clicked Apply Changes, Load File, or just closed the window with the X button
            if (wasProgramActiveBeforeSubmenu == true)
            {
                isChallengeActive = true;
                UpdateControlState();
            }
        }
    }
}