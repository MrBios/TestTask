using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Тестовое
{
    public partial class DrawShapeWindow : Window
    {
        private readonly Action showMainWindow;
        private readonly int shapeIndex;

        public DrawShapeWindow(int shapeIndex, Action showMainWindow)
        {
            InitializeComponent();
            this.showMainWindow = showMainWindow;
            this.Closed += (s, e) => this.showMainWindow?.Invoke();
            this.shapeIndex = shapeIndex;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //Отрисовка фигуры
            ShapesCollection.GetShapesObj()[shapeIndex].Draw(mainCanvas);
        }
    }
}
