
using Microsoft.Maui.Controls;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace itog_atis
{
    public class TaskItem
    {
        public int Id { get; set; }      // Уникальный номер задачи
        public string Title { get; set; }// Название
        public int Priority { get; set; }// Приоритет (1-5)
        public string Category { get; set; } // Категория
        public bool IsCompleted { get; set; } // Статус выполнено/не выполнено
    }
    public class TaskManager
    {
        public List<TaskItem> Tasks { get; private set; } = new();

        private int nextId = 1; // Можно использовать для уникальных ID

        public void AddTask(string title, int priority, string category, bool isCompleted)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Название не может быть пустым.");

            if (priority < 1 || priority > 5)
                throw new ArgumentException("Приоритет должен быть в диапазоне 1-5.");

            var task = new TaskItem
            {
                Id = nextId++,
                Title = title,
                Priority = priority,
                Category = category,
                IsCompleted = isCompleted
            };
            Tasks.Add(task);
        }

        public List<TaskItem> FilterByCategory(string category)
        {
            return Tasks.Where(t => t.Category == category).ToList();
        }

        public async Task SaveTasksToFile(string filePath)
        {
            var json = JsonSerializer.Serialize(Tasks);
            await File.WriteAllTextAsync(filePath, json);
        }

        public async Task LoadTasksFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Tasks = new List<TaskItem>();
                return;
            }

            var json = await File.ReadAllTextAsync(filePath);
            Tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();

            // Обновляем nextId
            if (Tasks.Any())
                nextId = Tasks.Max(t => t.Id) + 1;
            else
                nextId = 1;
        }
    }
    public partial class MainPage : ContentPage
    {
        private TaskManager taskManager = new();
        public ObservableCollection<TaskItem> Tasks { get; set; } = new();

        private string filePath => Path.Combine(FileSystem.AppDataDirectory, "tasks.json");

        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        private void OnPriorityTextChanged(object sender, TextChangedEventArgs e)
        {
            // Можно добавлять проверку на число 1-5
            // Но так как в основном коде она проверяется при добавлении
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            try
            {
                // Точка останова для теста
                // Debugger.Break();

                string title = TitleEntry.Text?.Trim();
                int priority = 3; // Значение по умолчанию
                if (!int.TryParse(PriorityEntry.Text, out priority))
                {
                    ResultLabel.Text = "Некорректное число приоритета.";
                    return;
                }

                // Валидация
                if (string.IsNullOrWhiteSpace(title))
                {
                    ResultLabel.Text = "Название не может быть пустым.";
                    return;
                }
                if (priority < 1 || priority > 5)
                {
                    ResultLabel.Text = "Приоритет должен быть в диапазоне 1-5.";
                    return;
                }
                string category = CategoryPicker.SelectedItem?.ToString() ?? "Личное";

                taskManager.AddTask(title, priority, category, CompletedCheckBox.IsChecked);

                // Обновляем коллекцию для отображения
                Tasks.Clear();
                foreach (var task in taskManager.Tasks)
                    Tasks.Add(task);

                ResultLabel.Text = "Задача добавлена.";
                // Очистка полей
                TitleEntry.Text = "";
                PriorityEntry.Text = "";
                CompletedCheckBox.IsChecked = false;
            }
            catch (Exception ex)
            {
                ResultLabel.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void OnFilterClicked(object sender, EventArgs e)
        {
            string category = CategoryPicker.SelectedItem?.ToString() ?? "";
            var filtered = taskManager.FilterByCategory(category);
            Tasks.Clear();
            foreach (var task in filtered)
                Tasks.Add(task);
            ResultLabel.Text = $"Отфильтровано: {filtered.Count} задач.";
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            try
            {
                await taskManager.SaveTasksToFile(filePath);
                ResultLabel.Text = "Данные сохранены.";
            }
            catch (Exception ex)
            {
                ResultLabel.Text = $"Ошибка сохранения: {ex.Message}";
            }
        }

        private async void OnLoadClicked(object sender, EventArgs e)
        {
            try
            {
                await taskManager.LoadTasksFromFile(filePath);
                Tasks.Clear();
                foreach (var task in taskManager.Tasks)
                    Tasks.Add(task);
                ResultLabel.Text = "Данные загружены.";
            }
            catch (Exception ex)
            {
                ResultLabel.Text = $"Ошибка загрузки: {ex.Message}";
            }
        }
    }
}
