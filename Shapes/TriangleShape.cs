using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Тестовое.Shapes
{
    internal class TriangleShape : AbstractShape
    {
        public TriangleShape() => Name = "Треугольник";

        public override void Draw(Canvas canvas)
        {
            double w = canvas.ActualWidth;
            double h = canvas.ActualHeight;
            double size = Math.Min(w, h) * 0.8;

            Point p1 = new Point(w / 2, (h - size) / 2);
            Point p2 = new Point((w - size) / 2, (h + size) / 2);
            Point p3 = new Point((w + size) / 2, (h + size) / 2);

            Polygon triangle = new Polygon
            {
                Points = new PointCollection { p1, p2, p3 },
                Stroke = Brushes.Black,
                StrokeThickness = 3
            };

            canvas.Children.Add(triangle);
        }
    }
}
