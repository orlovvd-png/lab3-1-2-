using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace WpfApp
{
    
    public enum ShapeType { Circle, Square, Triangle }

   
    public class Figure
    {
        public ShapeType Type { get; set; }
        public Point Position { get; set; }
    }

   
    public interface IShapeFactory
    {
        Shape CreateCircle(double size);
        Shape CreateSquare(double size);
        Shape CreateTriangle(double size);
    }

    
    public class LightFactory : IShapeFactory
    {
        private readonly Brush brush = Brushes.LightGray;

        public Shape CreateCircle(double size) =>
            new Ellipse
            {
                Width = size,
                Height = size,
                Fill = brush,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };

        public Shape CreateSquare(double size) =>
            new Rectangle
            {
                Width = size,
                Height = size,
                Fill = brush,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };

        public Shape CreateTriangle(double size)
        {
            var polygon = new Polygon
            {
                Fill = brush,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
            polygon.Points = new PointCollection
            {
                new Point(0, size),
                new Point(size / 2, 0),
                new Point(size, size)
            };
            return polygon;
        }
    }

    
    public class DarkFactory : IShapeFactory
    {
        private readonly Brush brush = Brushes.DarkGray;

        public Shape CreateCircle(double size) =>
            new Ellipse { Width = size, Height = size, Fill = brush, Stroke = Brushes.Black, StrokeThickness = 1 };

        public Shape CreateSquare(double size) =>
            new Rectangle { Width = size, Height = size, Fill = brush, Stroke = Brushes.Black, StrokeThickness = 1 };

        public Shape CreateTriangle(double size)
        {
            var polygon = new Polygon
            {
                Fill = brush,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
            polygon.Points = new PointCollection
            {
                new Point(0, size),
                new Point(size / 2, 0),
                new Point(size, size)
            };
            return polygon;
        }
    }

    
    public class ColorfulFactory : IShapeFactory
    {
        private readonly Brush[] brushes =
        {
            Brushes.Red,
            Brushes.Green,
            Brushes.Blue,
            Brushes.Yellow,
            Brushes.Orange,
            Brushes.Purple
        };

        private int nextIndex = 0;

        private Brush NextBrush() => brushes[nextIndex++ % brushes.Length];

        public Shape CreateCircle(double size) =>
            new Ellipse
            {
                Width = size,
                Height = size,
                Fill = NextBrush(),
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };

        public Shape CreateSquare(double size) =>
            new Rectangle
            {
                Width = size,
                Height = size,
                Fill = NextBrush(),
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };

        public Shape CreateTriangle(double size)
        {
            var polygon = new Polygon
            {
                Fill = NextBrush(),
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
            polygon.Points = new PointCollection
            {
                new Point(0, size),
                new Point(size / 2, 0),
                new Point(size, size)
            };
            return polygon;
        }
    }

    public partial class MainWindow : Window
    {
        private const double ShapeSize = 50;
        private const double Margin = 10;               
        private const double StartX = 20;                
        private const double StartY = 20;               
        private const int GridColumns = 4;               
        
        private IShapeFactory currentFactory;


        private readonly List<Figure> figures = new List<Figure>();

        public MainWindow()
        {
            InitializeComponent();
            InitializeComboBox();
            
            currentFactory = new LightFactory();
        }

        private void InitializeComboBox()
        {
            ThemeComboBox.Items.Add("Светлая (Light)");
            ThemeComboBox.Items.Add("Тёмная (Dark)");
            ThemeComboBox.Items.Add("Цветная (Colorful)");
            ThemeComboBox.SelectedIndex = 0;
        }

       
        private void ThemeComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            switch (ThemeComboBox.SelectedIndex)
            {
                case 0:
                    currentFactory = new LightFactory();
                    break;
                case 1:
                    currentFactory = new DarkFactory();
                    break;
                case 2:
                    currentFactory = new ColorfulFactory();
                    break;
            }
            RenderFigures();
        }

        private void CircleButton_Click(object sender, RoutedEventArgs e) => AddFigure(ShapeType.Circle);
        private void SquareButton_Click(object sender, RoutedEventArgs e) => AddFigure(ShapeType.Square);
        private void TriangleButton_Click(object sender, RoutedEventArgs e) => AddFigure(ShapeType.Triangle);

       
        private void AddFigure(ShapeType type)
        {
            int index = figures.Count; 
            int row = index / GridColumns;
            int col = index % GridColumns;

            double x = StartX + col * (ShapeSize + Margin);
            double y = StartY + row * (ShapeSize + Margin);

           
            figures.Add(new Figure { Type = type, Position = new Point(x, y) });
            RenderFigures();
        }

       
        private void RenderFigures()
        {
            ShapesCanvas.Children.Clear();

            foreach (var fig in figures)
            {
                Shape shape = null;

                switch (fig.Type)
                {
                    case ShapeType.Circle:
                        shape = currentFactory.CreateCircle(ShapeSize);
                        break;
                    case ShapeType.Square:
                        shape = currentFactory.CreateSquare(ShapeSize);
                        break;
                    case ShapeType.Triangle:
                        shape = currentFactory.CreateTriangle(ShapeSize);
                        break;
                }

                Canvas.SetLeft(shape, fig.Position.X);
                Canvas.SetTop(shape, fig.Position.Y);
                ShapesCanvas.Children.Add(shape);
            }
        }
    }
}