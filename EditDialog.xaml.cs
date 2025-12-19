using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace TourAgency
{
    public partial class EditDialog : Window
    {
        public Dictionary<string, object> Values { get; private set; } = new Dictionary<string, object>();
        private Dictionary<string, Control> controls = new Dictionary<string, Control>();

        public EditDialog(string title, Dictionary<string, FieldInfo> fields)
        {
            InitializeComponent();
            Title = title;
            CreateFields(fields);
        }

        private void CreateFields(Dictionary<string, FieldInfo> fields)
        {
            foreach (var field in fields)
            {
                // Добавляем метку
                var label = new TextBlock
                {
                    Text = field.Key + ":",
                    Margin = new Thickness(0, 10, 0, 5)
                };
                FieldsPanel.Children.Add(label);

                // Добавляем поле ввода в зависимости от типа
                Control control = null;

                switch (field.Value.Type)
                {
                    case FieldType.TextBox:
                        control = new TextBox
                        {
                            Text = field.Value.Value?.ToString() ?? "",
                            Margin = new Thickness(0, 0, 0, 5)
                        };
                        break;

                    case FieldType.NumberBox:
                        control = new TextBox
                        {
                            Text = field.Value.Value?.ToString() ?? "",
                            Margin = new Thickness(0, 0, 0, 5)
                        };
                        break;

                    case FieldType.CheckBox:
                        var checkBox = new CheckBox
                        {
                            Content = field.Key,
                            IsChecked = field.Value.Value as bool? ?? false,
                            Margin = new Thickness(0, 0, 0, 5)
                        };
                        // Убираем метку для CheckBox
                        FieldsPanel.Children.Remove(label);
                        control = checkBox;
                        break;

                    case FieldType.ComboBox:
                        var comboBox = new ComboBox
                        {
                            ItemsSource = field.Value.Items,
                            SelectedValue = field.Value.Value,
                            Margin = new Thickness(0, 0, 0, 5)
                        };
                        control = comboBox;
                        break;
                }

                if (control != null)
                {
                    FieldsPanel.Children.Add(control);
                    controls[field.Key] = control;
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Собираем значения из полей
            foreach (var control in controls)
            {
                object value = null;

                if (control.Value is TextBox textBox)
                {
                    value = textBox.Text;
                }
                else if (control.Value is CheckBox checkBox)
                {
                    value = checkBox.IsChecked;
                }
                else if (control.Value is ComboBox comboBox)
                {
                    value = comboBox.SelectedValue;
                }

                Values[control.Key] = value;
            }

            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }

    public enum FieldType
    {
        TextBox,
        NumberBox,
        CheckBox,
        ComboBox
    }

    public class FieldInfo
    {
        public FieldType Type { get; set; }
        public object Value { get; set; }
        public System.Collections.IEnumerable Items { get; set; } // Изменено здесь
    }
}