using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System;

namespace Тестовое
{
    public partial class MainWindow : Window
    {
        private readonly Action showWindow;

        public MainWindow()
        {
            InitializeComponent();
            showWindow = Show;
        }

        private void DrawShapeButton_Click(object sender, RoutedEventArgs e)
        {
            if (shapeComboBox.SelectedIndex == -1) return;

            DrawShapeWindow drawShapeWindow = new DrawShapeWindow(shapeComboBox.SelectedIndex, showWindow);
            drawShapeWindow.Owner = this;
            drawShapeWindow.Show();
            this.Hide();
        }
    }
}