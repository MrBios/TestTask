using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Тестовое.Shapes
{
    internal class CircleShape : AbstractShape
    {
        public CircleShape() => Name = "Круг";

        public override void Draw(Canvas canvas)
        {
            double size = Math.Min(canvas.ActualWidth, canvas.ActualHeight) * 0.8;
            double left = (canvas.ActualWidth - size) / 2;
            double top = (canvas.ActualHeight - size) / 2;

            Ellipse circle = new Ellipse
            {
                Width = size,
                Height = size,
                Stroke = Brushes.Black,
                StrokeThickness = 3
            };

            Canvas.SetLeft(circle, left);
            Canvas.SetTop(circle, top);

            canvas.Children.Add(circle);
        }
    }
}
