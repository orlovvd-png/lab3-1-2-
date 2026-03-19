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

    
    public abstract class ShapeFactory
    {
        public abstract Shape CreateShape(double size, Brush brush);
    }

    
    public class CircleFactory : ShapeFactory
    {
        public override Shape CreateShape(double size, Brush brush)
        {
            return new Ellipse
            {
                Width = size,
                Height = size,
                Fill = brush,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
        }
    }

    
    public class SquareFactory : ShapeFactory
    {
        public override Shape CreateShape(double size, Brush brush)
        {
            return new Rectangle
            {
                Width = size,
                Height = size,
                Fill = brush,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
        }
    }

    
    public class TriangleFactory : ShapeFactory
    {
        public override Shape CreateShape(double size, Brush brush)
        {
            var polygon = new Polygon();
            polygon.Points = new PointCollection
            {
                new Point(0, size),
                new Point(size / 2, 0),
                new Point(size, size)
            };
            polygon.Fill = brush;
            polygon.Stroke = Brushes.Black;
            polygon.StrokeThickness = 1;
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

        
        private readonly CircleFactory circleFactory = new CircleFactory();
        private readonly SquareFactory squareFactory = new SquareFactory();
        private readonly TriangleFactory triangleFactory = new TriangleFactory();

        
        private Brush currentBrush;

        
        private readonly List<Figure> figures = new List<Figure>();

        public MainWindow()
        {
            InitializeComponent();
            InitializeComboBox();
            
            currentBrush = Brushes.LightGray;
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
                    currentBrush = Brushes.LightGray;
                    break;
                case 1:
                    currentBrush = Brushes.DarkGray;
                    break;
                case 2:
                   
                    currentBrush = null; 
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

            for (int i = 0; i < figures.Count; i++)
            {
                var fig = figures[i];
                Shape shape = null;

                
                ShapeFactory factory = null;
                switch (fig.Type)
                {
                    case ShapeType.Circle:
                        factory = circleFactory;
                        break;
                    case ShapeType.Square:
                        factory = squareFactory;
                        break;
                    case ShapeType.Triangle:
                        factory = triangleFactory;
                        break;
                }

               
                Brush brushForShape;
                if (currentBrush == null) 
                {
                    
                    Color[] colors = { Colors.Red, Colors.Green, Colors.Blue, Colors.Yellow, Colors.Orange, Colors.Purple };
                    brushForShape = new SolidColorBrush(colors[i % colors.Length]);
                }
                else
                {
                    brushForShape = currentBrush;
                }

                
                shape = factory.CreateShape(ShapeSize, brushForShape);

                Canvas.SetLeft(shape, fig.Position.X);
                Canvas.SetTop(shape, fig.Position.Y);
                ShapesCanvas.Children.Add(shape);
            }
        }
    }
}