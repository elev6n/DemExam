using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DemExam.Desktop.Views;

public partial class CaptchaWindow : Window
{
    private static readonly string Folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Captcha");
    
    private readonly Image[] _images;
    private readonly int[] _angles = new int[4];
    private readonly Random _random = new();

    public CaptchaWindow()
    {
        InitializeComponent();

        _images = [Img0, Img1, Img2, Img3];

        Init();
    }

    public bool IsCaptchaPassed { get; private set; }

    private void Init()
    {
        for (var i = 0; i < 4; i++)
        {
            _images[i].Source = new BitmapImage(new Uri(Path.Combine(Folder, $"{i + 1}.png")));
            _images[i].Tag = i;

            _angles[i] = _random.Next(0, 4) * 90;
            ApplyRotation(i);
        }

        ResultText.Text = "";
    }

    private void OnClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Image img) return;

        var index = int.Parse(img.Tag.ToString()!);

        _angles[index] = (_angles[index] + 90) % 360;
        ApplyRotation(index);
    }

    private void ApplyRotation(int index)
    {
        _images[index].RenderTransformOrigin = new Point(0.5, 0.5);
        _images[index].RenderTransform = new RotateTransform(_angles[index]);
    }

    private void OnCheck(object sender, RoutedEventArgs e)
    {
        if (_angles.All(a => a == 0))
        {
            IsCaptchaPassed = true;
            ResultText.Text = "Успешно!";
            DialogResult = true;
        }
        else
            ResultText.Text = "Неверно!";
    }

    private void OnRefresh(object sender, RoutedEventArgs e)
    {
        Init();
    }
}
