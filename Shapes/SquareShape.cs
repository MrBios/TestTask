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
    internal class SquareShape : AbstractShape
    {
        public SquareShape() => Name = "Квадрат";

        public override void Draw(Canvas canvas)
        {
            double size = Math.Min(canvas.ActualWidth, canvas.ActualHeight) * 0.8;
            double left = (canvas.ActualWidth - size) / 2;
            double top = (canvas.ActualHeight - size) / 2;

            Rectangle square = new Rectangle
            {
                Width = size,
                Height = size,
                Stroke = Brushes.Black,
                StrokeThickness = 3
            };

            Canvas.SetLeft(square, left);
            Canvas.SetTop(square, top);

            canvas.Children.Add(square);
        }
    }
}
