using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Cyber_Shield_SA.Models;
using Cyber_Shield_SA.Services;

namespace Cyber_Shield_SA
{
    public partial class MainWindow : Window
    {
        // Services
        private BotService? botService;
        private AudioService? audioService;
        private DatabaseService? databaseService;
        private TaskService? taskService;
        private ActivityLogService? activityLogService;
        private QuizService? quizService;

        // App state
        private UserMemory? userMemory;
        private string? userName;
        private bool isProcessingInput;
        private bool databaseAvailable;

        // UI-bound collections
        private readonly ObservableCollection<CyberTask> tasks = new ObservableCollection<CyberTask>();
        private readonly ObservableCollection<ActivityLogEntry> activityEntries = new ObservableCollection<ActivityLogEntry>();

        // Quiz state
        private List<QuizQuestion> quizQuestions = new List<QuizQuestion>();
        private int currentQuestionIndex;
        private int quizScore;

        public MainWindow()
        {
            InitializeComponent();
        }

        // Initialises the app when the main window loads
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            InitialiseServices();
            BindDataGrids();
            LoadEmbeddedLogo();
            PopulateReminderTimes();

            await InitialiseDatabaseAsync();
            await PlayWelcomeAudioAsync();
            await LoadUserAsync();
        }

        // Creates all services used by the app
        private void InitialiseServices()
        {
            botService = new BotService();
            audioService = new AudioService();
            databaseService = new DatabaseService();

            taskService = new TaskService(databaseService);
            activityLogService = new ActivityLogService(databaseService);
            quizService = new QuizService(databaseService);

            userMemory = botService.GetUserMemory();
            botService.OnResponseGenerated += DisplayBotMessage;
        }

        // Connects the ObservableCollections to their DataGrids
        private void BindDataGrids()
        {
            TasksDataGrid.ItemsSource = tasks;
            ActivityLogDataGrid.ItemsSource = activityEntries;
        }

        // Opens and prepares the local database
        private async Task InitialiseDatabaseAsync()
        {
            if (databaseService == null)
            {
                return;
            }

            try
            {
                await databaseService.InitializeDatabaseAsync();

                databaseAvailable = true;

                await AddActivityAsync("App opened", "Cyber Shield SA was opened.");
                await LoadTasksAsync();
                await CheckDueRemindersAsync();
            }
            catch (Exception ex)
            {
                databaseAvailable = false;

                MessageBox.Show(
                    "The LocalDB database could not be opened. Chat features will still work.\n\n" + ex.Message,
                    "Database unavailable",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        // Plays the welcome audio safely
        private async Task PlayWelcomeAudioAsync()
        {
            if (audioService == null)
            {
                return;
            }

            await audioService.PlayWelcomeAudioAsync();
        }

        // Loads a saved user name if one exists
        private async Task LoadUserAsync()
        {
            string? savedName = LoadSavedUserName();

            if (!string.IsNullOrWhiteSpace(savedName))
            {
                userName = savedName;

                if (userMemory != null)
                {
                    userMemory.UserName = savedName;
                }

                ShowMainInterface();
                DisplayBotMessage($"Welcome back, {savedName}. I'm ready to help you stay safe online.");

                await AddActivityAsync("Returning user detected", $"Welcome back, {savedName}.");
            }
            else
            {
                if (botService != null)
                {
                    DisplayBotMessage(botService.GetGreeting());
                }

                NameInputTextBox.Focus();
            }
        }

        // Loads the app logo from the embedded assembly resource
        private void LoadEmbeddedLogo()
        {
            try
            {
                var assembly = System.Reflection.Assembly.GetExecutingAssembly();

                string resourceName = assembly.GetManifestResourceNames()
                    .FirstOrDefault(name => name.Contains("CyberShieldSALogo", StringComparison.OrdinalIgnoreCase)) ?? "";

                if (string.IsNullOrWhiteSpace(resourceName))
                {
                    return;
                }

                using Stream? stream = assembly.GetManifestResourceStream(resourceName);

                if (stream == null)
                {
                    return;
                }

                BitmapImage bitmap = new BitmapImage();

                bitmap.BeginInit();
                bitmap.StreamSource = stream;
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();

                WelcomeLogoImage.Source = bitmap;
                HeaderLogoImage.Source = bitmap;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logo load error: {ex.Message}");
            }
        }

        // Fills the reminder time dropdown with 30-minute intervals
        private void PopulateReminderTimes()
        {
            ReminderTimeComboBox.Items.Clear();

            DateTime time = DateTime.Today;

            for (int index = 0; index < 48; index++)
            {
                ReminderTimeComboBox.Items.Add(time.AddMinutes(index * 30).ToString("HH:mm"));
            }
        }

        private async void NameSubmitButton_Click(object sender, RoutedEventArgs e)
        {
            await SubmitNameAsync();
        }

        private async void NameInputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            bool enterPressed = e.Key == Key.Return || e.Key == Key.Enter;

            if (enterPressed)
            {
                e.Handled = true;
                await SubmitNameAsync();
            }
        }

        // Saves the user's name and opens the main app interface
        private async Task SubmitNameAsync()
        {
            string nameInput = NameInputTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(nameInput))
            {
                MessageBox.Show("Please enter your name to continue.", "Name required");
                return;
            }

            userName = nameInput;

            if (userMemory != null)
            {
                userMemory.UserName = nameInput;
            }

            SaveUserName(nameInput);
            ShowMainInterface();

            DisplayBotMessage($"Nice to meet you, {nameInput}! I'm here to help you learn about cybersecurity.");

            UserInputTextBox.Focus();

            await Task.CompletedTask;
        }

        // Switches from the name entry screen to the main tab interface
        private void ShowMainInterface()
        {
            NameInputBorder.Visibility = Visibility.Collapsed;
            HeaderBorder.Visibility = Visibility.Visible;
            MainTabControl.Visibility = Visibility.Visible;

            UserGreetingTextBlock.Text = $"Hello, {userName}! How can I help with cybersecurity today?";
        }

        private async void UserInputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            // Enter sends the message.
            // Shift + Enter creates a new line in the chat textbox.
            bool enterPressed = e.Key == Key.Return || e.Key == Key.Enter;
            bool shiftPressed = (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift;

            if (enterPressed && !shiftPressed)
            {
                e.Handled = true;
                await ProcessUserInputAsync();
            }
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await ProcessUserInputAsync();
        }

        // Processes the message typed by the user in the chat window
        private async Task ProcessUserInputAsync()
        {
            string userInput = UserInputTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(userInput) || isProcessingInput)
            {
                return;
            }

            isProcessingInput = true;
            SendButton.IsEnabled = false;
            StatusLabel.Text = "processing...";

            try
            {
                DisplayUserMessage(userInput);
                UserInputTextBox.Clear();

                string lowerInput = userInput.ToLowerInvariant().Trim();

                if (IsActivityLogRequest(lowerInput))
                {
                    userMemory?.AddToHistory(userInput, true);
                    await ShowActivityLogInChatAsync();
                }
                else if (botService != null)
                {
                    string oldFavourite = userMemory?.FavoriteTopic ?? "";

                    await botService.ProcessUserInputAsync(userInput);

                    if (lowerInput.Contains("history"))
                    {
                        await AddActivityAsync("Chat history viewed", "Conversation history was requested in chat.");
                    }

                    string newFavourite = userMemory?.FavoriteTopic ?? "";

                    if (!string.IsNullOrWhiteSpace(newFavourite) &&
                        !newFavourite.Equals(oldFavourite, StringComparison.OrdinalIgnoreCase))
                    {
                        await AddActivityAsync("Favourite topic saved", $"Favourite topic: {newFavourite}.");
                    }
                }
            }
            catch (Exception ex)
            {
                DisplayBotMessage($"An error occurred: {ex.Message}");
            }
            finally
            {
                isProcessingInput = false;
                SendButton.IsEnabled = true;
                StatusLabel.Text = "Press Enter to send";
                UserInputTextBox.Focus();
            }
        }

        // Checks if the user asked to view the activity log from the chat
        private bool IsActivityLogRequest(string input)
        {
            string[] requests =
            {
                "history",
                "show history",
                "activity log",
                "show activity log",
                "what have you done for me"
            };

            return requests.Contains(input);
        }

        // Shows recent activity log entries inside the chat window
        private async Task ShowActivityLogInChatAsync()
        {
            if (!databaseAvailable || activityLogService == null)
            {
                DisplayBotMessage("The activity log is unavailable because the database is not connected.");
                return;
            }

            List<ActivityLogEntry> logs = await activityLogService.GetLogsAsync();

            string response;

            if (logs.Count == 0)
            {
                response = "There are no activity log entries yet.";
            }
            else
            {
                response = "Here are your latest Cyber Shield activities:\n\n";

                foreach (ActivityLogEntry log in logs.Take(10))
                {
                    response += $"{log.CreatedAt:dd MMM yyyy HH:mm} - {log.Action}: {log.Details}\n";
                }
            }

            userMemory?.AddToHistory(response, false);
            DisplayBotMessage(response);
        }

        // Displays a user message bubble on the right side of the chat window
        private void DisplayUserMessage(string message)
        {
            Grid messageGrid = new Grid
            {
                Margin = new Thickness(0, 6, 0, 6),
                HorizontalAlignment = HorizontalAlignment.Right
            };

            Border messageBubble = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(6, 182, 212)),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(14, 10, 14, 10),
                MaxWidth = 650,
                HorizontalAlignment = HorizontalAlignment.Right,
                Child = new TextBlock
                {
                    Text = message,
                    Foreground = Brushes.White,
                    TextWrapping = TextWrapping.Wrap,
                    FontSize = 12,
                    LineHeight = 18,
                    FontFamily = new FontFamily("Segoe UI")
                }
            };

            messageGrid.Children.Add(messageBubble);
            ChatStackPanel.Children.Add(messageGrid);
            ChatScrollViewer.ScrollToEnd();
        }

        // Displays a bot message bubble on the left side of the chat window
        private void DisplayBotMessage(string message)
        {
            Grid messageGrid = new Grid
            {
                Margin = new Thickness(0, 6, 0, 6),
                HorizontalAlignment = HorizontalAlignment.Left
            };

            Border messageBubble = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(39, 42, 52)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(63, 68, 77)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(14, 10, 14, 10),
                MaxWidth = 650,
                HorizontalAlignment = HorizontalAlignment.Left,
                Child = new TextBlock
                {
                    Text = message,
                    Foreground = new SolidColorBrush(Color.FromRgb(212, 212, 216)),
                    TextWrapping = TextWrapping.Wrap,
                    FontSize = 12,
                    LineHeight = 18,
                    FontFamily = new FontFamily("Segoe UI")
                }
            };

            messageGrid.Children.Add(messageBubble);
            ChatStackPanel.Children.Add(messageGrid);
            ChatScrollViewer.ScrollToEnd();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ChatStackPanel.Children.Clear();
            UserInputTextBox.Clear();
            userMemory?.ClearHistory();

            if (botService != null)
            {
                DisplayBotMessage(botService.GetGreeting());
            }

            UserInputTextBox.Focus();
        }

        private void TipButton_Click(object sender, RoutedEventArgs e)
        {
            if (botService != null)
            {
                DisplayBotMessage(botService.GetRandomTip());
            }
        }

        private async void HistoryButton_Click(object sender, RoutedEventArgs e)
        {
            if (userMemory == null || userMemory.ConversationHistory.Count == 0)
            {
                DisplayBotMessage("There's no conversation history yet. Start chatting!");
                return;
            }

            string historyDisplay = "Conversation History:\n\n";

            foreach (string message in userMemory.ConversationHistory)
            {
                historyDisplay += message + "\n";
            }

            DisplayBotMessage(historyDisplay);

            await AddActivityAsync("Chat history viewed", "Conversation history was opened with the Show History button.");
        }

        private async void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (!databaseAvailable || taskService == null)
            {
                ShowDatabaseRequiredMessage();
                return;
            }

            string title = TaskTitleTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter a task title.", "Task title required");
                return;
            }

            if (!TryReadReminder(out DateTime? reminderDateTime, out int? reminderMinutes))
            {
                return;
            }

            CyberTask task = new CyberTask
            {
                Title = title,
                Description = TaskDescriptionTextBox.Text.Trim(),
                ReminderDateTime = reminderDateTime,
                ReminderMinutes = reminderMinutes,
                IsCompleted = false,
                CreatedAt = DateTime.Now
            };

            try
            {
                await taskService.AddTaskAsync(task);

                await AddActivityAsync("Task added", $"Task added: {task.Title}.");

                if (task.ReminderDateTime.HasValue)
                {
                    await AddActivityAsync(
                        "Reminder created",
                        $"Reminder for {task.Title} at {task.ReminderDateTime:dd MMM yyyy HH:mm}.");
                }

                ClearTaskForm();
                await LoadTasksAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The task could not be saved.\n\n" + ex.Message, "Task error");
            }
        }

        // Reads and validates the optional reminder fields
        private bool TryReadReminder(out DateTime? reminderDateTime, out int? reminderMinutes)
        {
            reminderDateTime = null;
            reminderMinutes = null;

            DateTime? selectedDate = ReminderDatePicker.SelectedDate;
            string selectedTime = ReminderTimeComboBox.Text.Trim();
            string minutesText = ReminderMinutesTextBox.Text.Trim();

            bool hasDate = selectedDate.HasValue;
            bool hasTime = !string.IsNullOrWhiteSpace(selectedTime);

            if (!hasDate && !hasTime && string.IsNullOrWhiteSpace(minutesText))
            {
                return true;
            }

            if (!hasDate || !hasTime)
            {
                MessageBox.Show(
                    "Select both a reminder date and time, or leave all reminder fields empty.",
                    "Reminder details");

                return false;
            }

            string[] timeFormats = { "HH:mm", "H:mm" };

            if (!DateTime.TryParseExact(
                    selectedTime,
                    timeFormats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime parsedTime))
            {
                MessageBox.Show("Enter the reminder time in HH:mm format, for example 14:30.", "Reminder time");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(minutesText))
            {
                if (!int.TryParse(minutesText, out int minutes) || minutes < 0)
                {
                    MessageBox.Show("Reminder minutes must be a positive whole number or zero.", "Reminder minutes");
                    return false;
                }

                reminderMinutes = minutes;
            }

            reminderDateTime = selectedDate!.Value.Date.Add(parsedTime.TimeOfDay);

            return true;
        }

        private async void CompleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (TasksDataGrid.SelectedItem is not CyberTask selectedTask)
            {
                MessageBox.Show("Select a task to mark as completed.", "Select a task");
                return;
            }

            if (!databaseAvailable || taskService == null)
            {
                ShowDatabaseRequiredMessage();
                return;
            }

            try
            {
                await taskService.MarkCompletedAsync(selectedTask.CyberTaskId);

                await AddActivityAsync("Task completed", $"Task completed: {selectedTask.Title}.");
                await LoadTasksAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The task could not be updated.\n\n" + ex.Message, "Task error");
            }
        }

        private async void DeleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (TasksDataGrid.SelectedItem is not CyberTask selectedTask)
            {
                MessageBox.Show("Select a task to delete.", "Select a task");
                return;
            }

            if (!databaseAvailable || taskService == null)
            {
                ShowDatabaseRequiredMessage();
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Delete the task '{selectedTask.Title}'?",
                "Delete task",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                await taskService.DeleteTaskAsync(selectedTask.CyberTaskId);

                await AddActivityAsync("Task deleted", $"Task deleted: {selectedTask.Title}.");
                await LoadTasksAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The task could not be deleted.\n\n" + ex.Message, "Task error");
            }
        }

        private async Task LoadTasksAsync()
        {
            if (!databaseAvailable || taskService == null)
            {
                return;
            }

            List<CyberTask> savedTasks = await taskService.GetTasksAsync();

            tasks.Clear();

            foreach (CyberTask task in savedTasks)
            {
                tasks.Add(task);
            }
        }

        private void ClearTaskForm()
        {
            TaskTitleTextBox.Clear();
            TaskDescriptionTextBox.Clear();
            ReminderDatePicker.SelectedDate = null;
            ReminderTimeComboBox.SelectedIndex = -1;
            ReminderTimeComboBox.Text = "";
            ReminderMinutesTextBox.Clear();
        }

        // Checks for due reminders when the app opens
        private async Task CheckDueRemindersAsync()
        {
            if (!databaseAvailable || taskService == null)
            {
                return;
            }

            List<CyberTask> dueTasks = await taskService.GetDueRemindersAsync(DateTime.Now);

            if (dueTasks.Count == 0)
            {
                return;
            }

            string message = "You have the following due cybersecurity reminders:\n\n";

            foreach (CyberTask task in dueTasks)
            {
                message += $"- {task.Title} ({task.ReminderDateTime:dd MMM yyyy HH:mm})\n";
            }

            MessageBox.Show(
                message,
                "Cyber Shield reminders",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private async void StartQuizButton_Click(object sender, RoutedEventArgs e)
        {
            if (quizService == null)
            {
                return;
            }

            quizQuestions = quizService.GetQuestions();
            currentQuestionIndex = 0;
            quizScore = 0;

            StartQuizButton.Visibility = Visibility.Collapsed;
            QuizQuestionPanel.Visibility = Visibility.Visible;
            QuizAnswerComboBox.Visibility = Visibility.Visible;
            SubmitQuizAnswerButton.Visibility = Visibility.Visible;

            DisplayCurrentQuestion();

            await AddActivityAsync("Quiz started", $"Quiz started with {quizQuestions.Count} questions.");
        }

        private void DisplayCurrentQuestion()
        {
            QuizQuestion question = quizQuestions[currentQuestionIndex];

            QuizProgressTextBlock.Text = $"Question {currentQuestionIndex + 1} of {quizQuestions.Count} | Score: {quizScore}";
            QuizQuestionTextBlock.Text = question.QuestionText;
            QuizAnswerComboBox.ItemsSource = question.Options;
            QuizAnswerComboBox.SelectedIndex = -1;
            QuizAnswerComboBox.Text = "";
            QuizAnswerComboBox.IsEnabled = true;
            SubmitQuizAnswerButton.IsEnabled = true;
            QuizFeedbackTextBlock.Text = "";
            NextQuizQuestionButton.Visibility = Visibility.Collapsed;

            NextQuizQuestionButton.Content = currentQuestionIndex == quizQuestions.Count - 1
                ? "Finish Quiz"
                : "Next Question";
        }

        private void SubmitQuizAnswerButton_Click(object sender, RoutedEventArgs e)
        {
            if (quizService == null || quizQuestions.Count == 0)
            {
                return;
            }

            string answer = QuizAnswerComboBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(answer))
            {
                MessageBox.Show("Select or type an answer first.", "Answer required");
                return;
            }

            QuizQuestion question = quizQuestions[currentQuestionIndex];
            bool isCorrect = quizService.CheckAnswer(question, answer);

            if (isCorrect)
            {
                quizScore++;
                QuizFeedbackTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(16, 185, 129));
                QuizFeedbackTextBlock.Text = "Correct. " + question.Explanation;
            }
            else
            {
                QuizFeedbackTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(251, 191, 36));
                QuizFeedbackTextBlock.Text = $"Incorrect. The correct answer is: {question.CorrectAnswer}.\n{question.Explanation}";
            }

            QuizProgressTextBlock.Text = $"Question {currentQuestionIndex + 1} of {quizQuestions.Count} | Score: {quizScore}";
            QuizAnswerComboBox.IsEnabled = false;
            SubmitQuizAnswerButton.IsEnabled = false;
            NextQuizQuestionButton.Visibility = Visibility.Visible;
        }

        private async void NextQuizQuestionButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentQuestionIndex < quizQuestions.Count - 1)
            {
                currentQuestionIndex++;
                DisplayCurrentQuestion();
                return;
            }

            await CompleteQuizAsync();
        }

        private async Task CompleteQuizAsync()
        {
            QuizProgressTextBlock.Text = "Quiz complete";
            QuizQuestionTextBlock.Text = $"Final score: {quizScore} out of {quizQuestions.Count}";
            QuizFeedbackTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(14, 165, 233));
            QuizFeedbackTextBlock.Text = "Your quiz attempt has been completed and saved.";
            QuizAnswerComboBox.Visibility = Visibility.Collapsed;
            SubmitQuizAnswerButton.Visibility = Visibility.Collapsed;
            NextQuizQuestionButton.Visibility = Visibility.Collapsed;
            StartQuizButton.Content = "Retake Quiz";
            StartQuizButton.Visibility = Visibility.Visible;

            await AddActivityAsync("Quiz completed", $"Quiz completed with a score of {quizScore}/{quizQuestions.Count}.");

            if (!databaseAvailable || quizService == null)
            {
                QuizFeedbackTextBlock.Text = "Your quiz is complete, but the score could not be saved because the database is unavailable.";
                return;
            }

            try
            {
                await quizService.SaveAttemptAsync(quizScore, quizQuestions.Count);

                await AddActivityAsync("Quiz score saved", $"Quiz score saved: {quizScore}/{quizQuestions.Count}.");
            }
            catch (Exception ex)
            {
                QuizFeedbackTextBlock.Text = "Your quiz is complete, but the score could not be saved. " + ex.Message;
            }
        }

        // Reloads the activity log when the user opens the Activity Log tab
        private async void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.OriginalSource == MainTabControl && MainTabControl.SelectedIndex == 3)
            {
                await LoadActivityLogAsync();
            }
        }

        private async void RefreshActivityLogButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadActivityLogAsync();
        }

        // Clears all activity log entries after user confirmation
        private async void ClearActivityLogButton_Click(object sender, RoutedEventArgs e)
        {
            if (!databaseAvailable || activityLogService == null)
            {
                ShowDatabaseRequiredMessage();
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to clear all activity log entries? This cannot be undone.",
                "Clear activity log",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                await activityLogService.ClearLogsAsync();

                activityEntries.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The activity log could not be cleared.\n\n" + ex.Message, "Clear error");
            }
        }

        private async Task LoadActivityLogAsync()
        {
            if (!databaseAvailable || activityLogService == null)
            {
                activityEntries.Clear();
                return;
            }

            List<ActivityLogEntry> logs = await activityLogService.GetLogsAsync();

            activityEntries.Clear();

            foreach (ActivityLogEntry log in logs)
            {
                activityEntries.Add(log);
            }
        }

        // Adds an activity log entry without crashing the app if logging fails
        private async Task AddActivityAsync(string action, string details)
        {
            if (!databaseAvailable || activityLogService == null)
            {
                return;
            }

            try
            {
                await activityLogService.AddLogAsync(action, details);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Activity log error: {ex.Message}");
            }
        }

        private void ShowDatabaseRequiredMessage()
        {
            MessageBox.Show(
                "This feature needs SQL Server LocalDB. Check the database connection and restart the app.",
                "Database required",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private string GetUserNameFilePath()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CyberShieldSA");

            Directory.CreateDirectory(folder);

            return Path.Combine(folder, "user.txt");
        }

        private string? LoadSavedUserName()
        {
            try
            {
                string filePath = GetUserNameFilePath();

                return File.Exists(filePath)
                    ? File.ReadAllText(filePath).Trim()
                    : null;
            }
            catch
            {
                return null;
            }
        }

        private void SaveUserName(string name)
        {
            try
            {
                File.WriteAllText(GetUserNameFilePath(), name);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Name memory error: {ex.Message}");
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(userName))
            {
                SaveUserName(userName);
            }

            audioService?.Dispose();
        }
    }
}