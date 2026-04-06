using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace MSPaintWPF
{
    public interface IDrawStrategy
    {
        void Draw(Canvas canvas, Point start, Point end, Color color, double thickness, string text = "");
    }

    public class PenStrategy : IDrawStrategy
    {
        public void Draw(Canvas canvas, Point s, Point e, Color c, double t, string txt = "")
        {
            Line line = new Line { X1 = s.X, Y1 = s.Y, X2 = e.X, Y2 = e.Y, Stroke = new SolidColorBrush(c), StrokeThickness = t, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round };
            canvas.Children.Add(line);
        }
    }

    public class RectStrategy : IDrawStrategy
    {
        public void Draw(Canvas canvas, Point s, Point e, Color c, double t, string txt = "")
        {
            Rectangle rect = new Rectangle { Stroke = new SolidColorBrush(c), StrokeThickness = t, Width = Math.Abs(e.X - s.X), Height = Math.Abs(e.Y - s.Y) };
            Canvas.SetLeft(rect, Math.Min(s.X, e.X)); Canvas.SetTop(rect, Math.Min(s.Y, e.Y));
            canvas.Children.Add(rect);
        }
    }

    public class EllipseStrategy : IDrawStrategy
    {
        public void Draw(Canvas canvas, Point s, Point e, Color c, double t, string txt = "")
        {
            Ellipse elp = new Ellipse { Stroke = new SolidColorBrush(c), StrokeThickness = t, Width = Math.Abs(e.X - s.X), Height = Math.Abs(e.Y - s.Y) };
            Canvas.SetLeft(elp, Math.Min(s.X, e.X)); Canvas.SetTop(elp, Math.Min(s.Y, e.Y));
            canvas.Children.Add(elp);
        }
    }

    public class TextStrategy : IDrawStrategy
    {
        public void Draw(Canvas canvas, Point s, Point e, Color c, double t, string txt = "")
        {
            TextBlock tb = new TextBlock { Text = string.IsNullOrEmpty(txt) ? "Metin" : txt, Foreground = new SolidColorBrush(c), FontSize = 14 + t };
            Canvas.SetLeft(tb, s.X); Canvas.SetTop(tb, s.Y);
            canvas.Children.Add(tb);
        }
    }

    public partial class MainWindow : Window
    {
        private Point _startPoint;
        private Color _currentColor = Colors.Black;
        private IDrawStrategy _strategy = new PenStrategy();
        private Stack<List<UIElement>> _undoStack = new Stack<List<UIElement>>();
        private Stack<List<UIElement>> _redoStack = new Stack<List<UIElement>>();

        public MainWindow() => InitializeComponent();

        private void SelectPen(object sender, RoutedEventArgs e) => _strategy = new PenStrategy();
        private void SelectRect(object sender, RoutedEventArgs e) => _strategy = new RectStrategy();
        private void SelectEllipse(object sender, RoutedEventArgs e) => _strategy = new EllipseStrategy();
        private void SelectText(object sender, RoutedEventArgs e) => _strategy = new TextStrategy();
        private void SelectEraser(object sender, RoutedEventArgs e) { _strategy = new PenStrategy(); _currentColor = Colors.White; }

        private void ChangeColor(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn != null) _currentColor = (Color)ColorConverter.ConvertFromString(btn.Tag.ToString());
        }

        private void SaveState()
        {
            List<UIElement> state = new List<UIElement>();
            foreach (UIElement child in PaintCanvas.Children) state.Add(child);
            _undoStack.Push(state);
            _redoStack.Clear();
        }

        private void Canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            SaveState();
            _startPoint = e.GetPosition(PaintCanvas);
        }

        private void Canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            Point endPoint = e.GetPosition(PaintCanvas);
            if (!(_strategy is PenStrategy))
                _strategy.Draw(PaintCanvas, _startPoint, endPoint, _currentColor, sliderThickness.Value, txtInput.Text);
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && _strategy is PenStrategy)
            {
                Point currentPos = e.GetPosition(PaintCanvas);
                _strategy.Draw(PaintCanvas, _startPoint, currentPos, _currentColor, sliderThickness.Value);
                _startPoint = currentPos;
            }
        }

        private void Undo(object sender, RoutedEventArgs e)
        {
            if (_undoStack.Count > 0)
            {
                List<UIElement> currentState = new List<UIElement>();
                foreach (UIElement child in PaintCanvas.Children) currentState.Add(child);
                _redoStack.Push(currentState);

                PaintCanvas.Children.Clear();
                foreach (var el in _undoStack.Pop()) PaintCanvas.Children.Add(el);
            }
        }

        private void Redo(object sender, RoutedEventArgs e)
        {
            if (_redoStack.Count > 0)
            {
                List<UIElement> currentState = new List<UIElement>();
                foreach (UIElement child in PaintCanvas.Children) currentState.Add(child);
                _undoStack.Push(currentState);

                PaintCanvas.Children.Clear();
                foreach (var el in _redoStack.Pop()) PaintCanvas.Children.Add(el);
            }
        }

        private void SaveAsBmp(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Bitmap Image (*.bmp)|*.bmp"; 
            saveFileDialog.FileName = "Cizim"; 

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    RenderTargetBitmap rtb = new RenderTargetBitmap((int)PaintCanvas.ActualWidth, (int)PaintCanvas.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                    rtb.Render(PaintCanvas);
                    BmpBitmapEncoder encoder = new BmpBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(rtb));

                    using (FileStream fs = File.Create(saveFileDialog.FileName))
                    {
                        encoder.Save(fs);
                    }
                    MessageBox.Show("Resim başarıyla kaydedildi.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata oluştu: " + ex.Message);
                }
            }
        }
    }
}