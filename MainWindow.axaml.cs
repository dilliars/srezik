using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using MaterialInventoryControlApp.Data;
using Microsoft.EntityFrameworkCore;

namespace MaterialInventoryControlApp
{
    public partial class MainWindow : Window
    {
        private List<MaterialViewModel> _materials;

        public MainWindow()
        {
            InitializeComponent();
            LoadMaterials();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private void LoadMaterials()
        {
            try
            {
                using var ctx = new AppDbContext();
                var mats = ctx.Materials
                    .Include(m => m.Type)
                    .Include(m => m.Suppliers)
                    .ToList();

                _materials = mats.Select(m => new MaterialViewModel(m)).ToList();
                this.FindControl<ItemsControl>("MaterialsList").ItemsSource = _materials;
            }
            catch (Exception ex)
            {
                ShowError("Ошибка загрузки", $"Не удалось загрузить материалы.\n\nПричина: {ex.Message}\n\nПроверьте подключение к базе данных.");
            }
        }

        // Кнопка "Добавить материал"
        private async void AddMaterial_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new MaterialEditWindow();
            await editWindow.ShowDialog(this);
            if (editWindow.Saved)
                LoadMaterials();
        }

        // ← ДОБАВЛЕН: Редактирование при клике на карточку
        private async void EditMaterial_Click(object sender, PointerPressedEventArgs e)
        {
            if (sender is Border border && border.DataContext is MaterialViewModel vm)
            {
                var editWindow = new MaterialEditWindow(vm.Material);
                await editWindow.ShowDialog(this);
                if (editWindow.Saved)
                    LoadMaterials();
            }
        }

        // ← ДОБАВЛЕН: Открытие окна поставщиков
        private async void ShowSuppliers_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is MaterialViewModel vm)
            {
                var suppliersWindow = new SuppliersWindow(vm.Material);
                await suppliersWindow.ShowDialog(this);
            }
        }

        private void ShowError(string title, string message)
        {
            var dialog = new Window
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