using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using MaterialInventoryControlApp.Data;
using Microsoft.EntityFrameworkCore;

namespace MaterialInventoryControlApp
{
    public partial class MaterialEditWindow : Window
    {
        public bool Saved { get; private set; }
        private Material _material;
        private bool _isEdit;

        public MaterialEditWindow(Material material = null)
        {
            InitializeComponent();
            _material = material ?? new Material();
            _isEdit = material != null;
            this.FindControl<TextBlock>("TitleText").Text = _isEdit ? "Редактирование материала" : "Добавление материала";
            LoadTypes();
            if (_isEdit) LoadData();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private void LoadTypes()
        {
            try
            {
                using var ctx = new AppDbContext();
                var types = ctx.MaterialTypes.OrderBy(t => t.TypeName).ToList();
                this.FindControl<ComboBox>("TypeBox").ItemsSource = types;
            }
            catch (Exception ex)
            {
                ShowError("Ошибка загрузки типов", $"Не удалось загрузить типы материалов.\n\nПричина: {ex.Message}\n\nПроверьте подключение к базе данных.");
            }
        }

        private void LoadData()
        {
            this.FindControl<TextBox>("NameBox").Text = _material.Name;
            this.FindControl<ComboBox>("TypeBox").SelectedItem = _material.Type;
            this.FindControl<NumericUpDown>("StockBox").Value = _material.StockQuantity;
            this.FindControl<NumericUpDown>("PackBox").Value = _material.PackagingQuantity;
            this.FindControl<NumericUpDown>("MinBox").Value = _material.MinStockQuantity;
            this.FindControl<NumericUpDown>("PriceBox").Value = _material.UnitPrice;
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;

            try
            {
                using var ctx = new AppDbContext();
                _material.Name = this.FindControl<TextBox>("NameBox").Text.Trim();
                _material.Type = (MaterialType)this.FindControl<ComboBox>("TypeBox").SelectedItem;
                _material.TypeId = _material.Type.TypeId;

                // double? → decimal
                var stockValue = this.FindControl<NumericUpDown>("StockBox").Value;
                _material.StockQuantity = stockValue.HasValue ? (decimal)stockValue.Value : 0m;

                _material.UnitOfMeasure = this.FindControl<TextBox>("UnitBox").Text.Trim();

                var packValue = this.FindControl<NumericUpDown>("PackBox").Value;
                _material.PackagingQuantity = packValue.HasValue ? (decimal)packValue.Value : 0m;

                var minValue = this.FindControl<NumericUpDown>("MinBox").Value;
                _material.MinStockQuantity = minValue.HasValue ? (decimal)minValue.Value : 0m;

                var priceValue = this.FindControl<NumericUpDown>("PriceBox").Value;
                _material.UnitPrice = priceValue.HasValue ? Math.Round((decimal)priceValue.Value, 2) : 0m;

                if (_isEdit)
                    ctx.Materials.Update(_material);
                else
                    ctx.Materials.Add(_material);

                await ctx.SaveChangesAsync();
                Saved = true;
                Close();
            }
            catch (Exception ex)
            {
                ShowError("Ошибка сохранения", $"Не удалось сохранить материал.\n\nПричина: {ex.Message}\n\nПроверьте данные и попробуйте снова.");
            }
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(this.FindControl<TextBox>("NameBox").Text))
            {
                ShowError("Пустое поле", "Введите наименование материала.");
                return false;
            }
            if (this.FindControl<ComboBox>("TypeBox").SelectedItem == null)
            {
                ShowError("Не выбран тип", "Выберите тип материала из списка.");
                return false;
            }
            return true;
        }

        private void Back_Click(object sender, RoutedEventArgs e) => Close();

        private void ShowError(string title, string msg)
        {
            var dlg = new Window
            {
                Title = $"Ошибка: {title}",
                Width = 450,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new StackPanel
                {
                    Margin = new Thickness(16),
                    Spacing = 12,
                    Children =
                    {
                        new TextBlock
                        {
                            Text = "Ошибка",
                            FontSize = 18,
                            FontWeight = Avalonia.Media.FontWeight.Bold,
                            Foreground = Avalonia.Media.Brushes.Red
                        },
                        new TextBlock
                        {
                            Text = msg,
                            TextWrapping = Avalonia.Media.TextWrapping.Wrap
                        }
                    }
                }
            };
            dlg.ShowDialog(this);
        }
    }
}