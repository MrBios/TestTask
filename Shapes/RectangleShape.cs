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
    internal class RectangleShape : AbstractShape
    {
        public RectangleShape() => Name = "Прямоугольник";

        public override void Draw(Canvas canvas)
        {
            double width = canvas.ActualWidth * 0.8;
            double height = canvas.ActualHeight * 0.5;
            double left = (canvas.ActualWidth - width) / 2;
            double top = (canvas.ActualHeight - height) / 2;

            Rectangle rect = new Rectangle
            {
                Width = width,
                Height = height,
                Stroke = Brushes.Black,
                StrokeThickness = 3
            };

            Canvas.SetLeft(rect, left);
            Canvas.SetTop(rect, top);

            canvas.Children.Add(rect);
        }
    }
}
