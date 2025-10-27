using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Тестовое.Shapes;

namespace Тестовое
{
    internal static class ShapesCollection
    {
        //Получение имен фигур
        public static string[] shapes 
        { 
            get
            {
                return shapesObj.Select(s => s.Name).ToArray();
            }
        }
        //Массив классов отрисовки фигур
        private static readonly AbstractShape[] shapesObj = new AbstractShape[] {
            new CircleShape(),
            new RectangleShape(),
            new SquareShape(),
            new TriangleShape()
        };

        public static AbstractShape[] GetShapesObj() => shapesObj;
    }
}
