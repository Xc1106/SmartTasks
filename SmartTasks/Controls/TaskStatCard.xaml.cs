using Microsoft.Maui.Graphics;

namespace SmartTasks.Controls;

public partial class TaskStatCard : ContentView
{
    public static readonly BindableProperty CardTitleProperty =
        BindableProperty.Create(
            nameof(CardTitle),
            typeof(string),
            typeof(TaskStatCard),
            string.Empty);

    public static readonly BindableProperty CardValueProperty =
        BindableProperty.Create(
            nameof(CardValue),
            typeof(string),
            typeof(TaskStatCard),
            "0");

    public static readonly BindableProperty ValueTextColorProperty =
        BindableProperty.Create(
            nameof(ValueTextColor),
            typeof(Color),
            typeof(TaskStatCard),
            Colors.Black);

    public string CardTitle
    {
        get => (string)GetValue(CardTitleProperty);
        set => SetValue(CardTitleProperty, value);
    }

    public string CardValue
    {
        get => (string)GetValue(CardValueProperty);
        set => SetValue(CardValueProperty, value);
    }

    public Color ValueTextColor
    {
        get => (Color)GetValue(ValueTextColorProperty);
        set => SetValue(ValueTextColorProperty, value);
    }

    public TaskStatCard()
    {
        InitializeComponent();
    }
}