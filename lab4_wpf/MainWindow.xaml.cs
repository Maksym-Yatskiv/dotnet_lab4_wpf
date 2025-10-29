using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using lab4_wpf.lab4;
using lab4_wpf.lab5;

namespace lab4_wpf
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Tool> _tools = new();

        public MainWindow()
        {
            InitializeComponent();

            ToolsListView.ItemsSource = _tools;

            ToolTypeCombo.SelectedIndex = 0;
            ToolTypeCombo.SelectionChanged += ToolTypeCombo_SelectionChanged;

            UpdateAnalyze();
        }

        private void ToolTypeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var sel = (ToolTypeCombo.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (sel == "Drill")
            {
                AdditionalAttribute.Text = "Тип патрона:";
                MaterialBox.Visibility = Visibility.Collapsed;
                ChuckCombo.Visibility = Visibility.Visible;
            }
            else if (sel == "Hammer")
            {
                if (MaterialBox != null) MaterialBox.Visibility = Visibility.Visible;
                if (ChuckCombo != null)
                {
                    ChuckCombo.Visibility = Visibility.Collapsed;
                    AdditionalAttribute.Text = "Матеріал ручки:";
                }
            }
            else
            {
                AdditionalAttribute.Text = "Матеріал леза:";
                MaterialBox.Visibility = Visibility.Collapsed;
                MaterialBox.Visibility = Visibility.Visible;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string? type = (ToolTypeCombo.SelectedItem as ComboBoxItem)?.Content?.ToString();
                string purp = PurposeBox.Text.Trim();
                if (!double.TryParse(WeightBox.Text.Trim(), out double weight))
                {
                    MessageBox.Show("Невірна вага", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (!int.TryParse(ServiceLifeBox.Text.Trim(), out int sLife))
                {
                    MessageBox.Show("Невірний термін служби", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(purp))
                {
                    MessageBox.Show("Вкажіть призначення", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (type == "Hammer")
                {
                    string mat = MaterialBox.Text.Trim();
                    if (string.IsNullOrWhiteSpace(mat))
                    {
                        MessageBox.Show("Вкажіть матеріал ручки", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    Hammer hammer = new (mat, purp, weight, sLife);
                    _tools.Add(hammer);
                }
                else if (type == "Drill")
                {
                    var chuckItem = ChuckCombo.SelectedItem as ComboBoxItem;
                    if (chuckItem == null)
                    {
                        MessageBox.Show("Оберіть тип патрона", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    string? chuckStr = chuckItem.Content.ToString();
                    if (!Enum.TryParse(chuckStr, out ChuckType chuck))
                    {
                        MessageBox.Show("Невірний тип патрона", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    Drill drill = new(chuck, purp, weight, sLife);
                    _tools.Add(drill);
                }
                else if (type == "Saw")
                {
                    string mat = MaterialBox.Text.Trim();
                    if (string.IsNullOrWhiteSpace(mat))
                    {
                        MessageBox.Show("Вкажіть матеріал леза", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    Saw saw = new (mat, purp, weight, sLife);
                    _tools.Add(saw);
                }

                    ClearInputFields();
                UpdateAnalyze();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при додаванні: " + ex.Message);
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearInputFields();
        }

        private void ClearInputFields()
        {
            PurposeBox.Text = "";
            WeightBox.Text = "";
            ServiceLifeBox.Text = "";
            MaterialBox.Text = "";
            ChuckCombo.SelectedIndex = 0;
            ToolTypeCombo.SelectedIndex = 0;
        }

        private void UseButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag is Tool tool)
            {
                tool.Use();
                ToolsListView.Items.Refresh();
                UpdateAnalyze();
            }            
        }

        private void SharpenButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button b && b.Tag is Tool tool)
                {
                    tool.Sharpen();
                    ToolsListView.Items.Refresh();
                    UpdateAnalyze();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CheckOrSpeedButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.Tag is Tool tool)
            {
                if (tool is Hammer)
                {
                    var hammer = tool as Hammer;
                    string checkStr = hammer.CheckForWear();
                    MessageBox.Show(checkStr);
                }
                else if (tool is Drill)
                {
                    var drill = tool as Drill;
                    int rpm = drill.CalcilateDrillingSpeed();
                    MessageBox.Show($"Швидкість свердління (RPM) = {rpm}", "Drill speed");
                }

                ToolsListView.Items.Refresh();
                UpdateAnalyze();
            }
        }
        
        private void PerformMaintenanceButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button b && b.Tag is Tool tool)
                {
                    tool.PerformMaintenance();
                    ToolsListView.Items.Refresh();
                    UpdateAnalyze();
                }
            } catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }

        private void UpdateAnalyze()
        {
            List<Tool> tools = _tools.ToList();
            double total = MaintenanceAnalyze.TotalWeightNeedingService(tools);
            TotalWeightText.Text = $"{total:0.###} kg";
        }

        private void ToolsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
