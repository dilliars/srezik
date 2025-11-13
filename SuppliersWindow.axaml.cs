using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using MaterialInventoryControlApp.Data;
using Microsoft.EntityFrameworkCore;

namespace MaterialInventoryControlApp
{
    public partial class SuppliersWindow : Window
    {
        private Material _material;
        public string MaterialName => $"Поставщики: {_material.Name}";

        public SuppliersWindow(Material material)
        {
            InitializeComponent(); // ← Теперь есть!
            _material = material ?? throw new ArgumentNullException(nameof(material));
            DataContext = this;
            LoadSuppliers();
        }

        // ← ОБЯЗАТЕЛЬНО! Загружает XAML
        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private void LoadSuppliers()
        {
            try
            {
                using var ctx = new AppDbContext();
                var suppliers = ctx.Suppliers
                    .Where(s => s.Materials.Any(m => m.MaterialId == _material.MaterialId))
                    .Select(s => new
                    {
                        s.Name,
                        s.Rating,
                        StartDate = s.StartDate.HasValue
                            ? s.StartDate.Value.ToString("dd.MM.yyyy")
                            : "Не указана"
                    })
                    .ToList();

                // ИСПРАВЛЕНО: ItemsSource теперь public
                var grid = this.FindControl<DataGrid>("SuppliersGrid");
                if (grid != null)
                    grid.ItemsSource = suppliers;
            }
            catch (Exception ex)
            {
                ShowError("Ошибка загрузки", $"Не удалось загрузить поставщиков.\n\nПричина: {ex.Message}");
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e) => Close();

        private void ShowError(string title, string message)
        {
            var dialog = new Window
            {
                Title = $"Ошибка: {title}",
                Width = 400,
                Height = 180,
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
                            FontWeight = Avalonia.Media.FontWeight.Bold,
                            Foreground = Avalonia.Media.Brushes.Red
                        },
                        new TextBlock
                        {
                            Text = message,
                            TextWrapping = Avalonia.Media.TextWrapping.Wrap
                        }
                    }
                }
            };
            dialog.ShowDialog(this);
        }
    }
}