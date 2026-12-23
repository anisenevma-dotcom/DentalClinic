using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DentalClinic.Controls;

public partial class ToothFormula : UserControl
{
    public event EventHandler? StateChanged;

    private Dictionary<int, string> _states = new();

    private static readonly int[] Upper = { 18, 17, 16, 15, 14, 13, 12, 11, 21, 22, 23, 24, 25, 26, 27, 28 };
    private static readonly int[] Lower = { 48, 47, 46, 45, 44, 43, 42, 41, 31, 32, 33, 34, 35, 36, 37, 38 };

    private const double ToothW = 32;
    private const double ToothH = 55;
    private const double Gap = 6;

    public ToothFormula() { InitializeComponent(); Draw(); }

    public void Load(Dictionary<int, string> states) { _states = new(states); Draw(); }
    public Dictionary<int, string> Save() => new(_states);

    private void Draw()
    {
        ToothCanvas.Children.Clear();
        DrawRow(Upper, 5);
        DrawRow(Lower, 75);
    }

    private void DrawRow(int[] teeth, double y)
    {
        double x = 10;
        for (int i = 0; i < teeth.Length; i++)
        {
            if (i == 8) x += 30;
            var num = teeth[i];
            var state = _states.GetValueOrDefault(num, "Healthy");
            AddTooth(num, state, x, y);
            x += ToothW + Gap;
        }
    }

    private void AddTooth(int number, string state, double x, double y)
    {
        var body = new Border
        {
            Width = ToothW,
            Height = ToothH,
            Background = GetBrush(state),
            BorderBrush = Brushes.Black,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Cursor = System.Windows.Input.Cursors.Hand,
            ToolTip = $"Зуб {number}\nСостояние: {TranslateState(state)}\n(клик — сменить)"
        };
        body.MouseLeftButtonDown += (_, _) => Toggle(number);

        var label = new TextBlock
        {
            Text = number.ToString(),
            FontSize = 10,
            Foreground = Brushes.Black,
            FontWeight = FontWeights.Bold,
            VerticalAlignment = VerticalAlignment.Bottom,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 0, 0, 2)
        };
        var grid = new Grid();
        grid.Children.Add(body);
        grid.Children.Add(label);

        Canvas.SetLeft(grid, x);
        Canvas.SetTop(grid, y);
        ToothCanvas.Children.Add(grid);
    }

    private void Toggle(int tooth)
    {
        var current = _states.GetValueOrDefault(tooth, "Healthy");
        _states[tooth] = NextState(current);
        Draw();
        StateChanged?.Invoke(this, EventArgs.Empty);
    }
    public static string NextState(string current) => current switch
    {
        "Healthy" => "Caries",
        "Caries" => "Treated",
        "Treated" => "Missing",
        _ => "Healthy"
    };

    private Brush GetBrush(string state) => state switch
    {
        "Caries" => Brushes.Yellow,
        "Treated" => Brushes.LightGreen,
        "Missing" => Brushes.Gray,
        _ => Brushes.White
    };

    public static string TranslateState(string state) => state switch
    {
        "Caries" => "Кариес",
        "Treated" => "Пролечен",
        "Missing" => "Отсутствует",
        _ => "Здоровый"
    };
}