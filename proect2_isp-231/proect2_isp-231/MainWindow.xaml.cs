using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace proect2_isp_231
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<ToDoItem> tasks;
        public MainWindow()
        {
            InitializeComponent();
            tasks = new ObservableCollection<ToDoItem>();
            lstTasks.ItemsSource = tasks;
        }
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddTask();
        }

        private void TxtNewTask_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                AddTask();
        }

        private void AddTask()
        {
            if (!string.IsNullOrWhiteSpace(txtNewTask.Text))
            {
                tasks.Add(new ToDoItem { Text = txtNewTask.Text });
                txtNewTask.Clear();
            }
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            UpdateTaskStatus(sender as CheckBox, true);
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            UpdateTaskStatus(sender as CheckBox, false);
        }

        private void UpdateTaskStatus(CheckBox checkBox, bool isCompleted)
        {
            if (checkBox?.DataContext is ToDoItem task)
                task.IsCompleted = isCompleted;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var completedTasks = tasks.Where(t => t.IsCompleted).ToList();
            foreach (var task in completedTasks)
                tasks.Remove(task);
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            tasks.Clear();
        }
    }

    public class ToDoItem : INotifyPropertyChanged
    {
        private string text;
        private bool _isCompleted;

        public string Text
        {
            get => text;
            set
            {
                text = value;
                OnPropertyChanged();
            }
        }
        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                _isCompleted = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
