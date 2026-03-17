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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace lab3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CreateFigures();
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CreateFigures();
        }

        private void CreateFigures()
        {
            if (FiguresPanel == null || ColorComboBox.SelectedItem == null)
                return;

            FiguresPanel.Children.Clear();

            if (!(ColorComboBox.SelectedItem is ComboBoxItem selectedItem))
                return;

            string color = selectedItem.Content.ToString();

            CircleCreator circleCreator = null;
            SquareCreator squareCreator = null;
            TriangleCreator triangleCreator = null;

            switch (color)
            {
                case "Красный":
                    circleCreator = new RedCircleCreator();
                    squareCreator = new RedSquareCreator();
                    triangleCreator = new RedTriangleCreator();
                    break;
                case "Синий":
                    circleCreator = new BlueCircleCreator();
                    squareCreator = new BlueSquareCreator();
                    triangleCreator = new BlueTriangleCreator();
                    break;
                case "Зелёный":
                    circleCreator = new GreenCircleCreator();
                    squareCreator = new GreenSquareCreator();
                    triangleCreator = new GreenTriangleCreator();
                    break;
                default:
                    return;
            }

            var circle = circleCreator.CreateCircle();
            var square = squareCreator.CreateSquare();
            var triangle = triangleCreator.CreateTriangle();

            FiguresPanel.Children.Add(circle.CreateUIElement());
            FiguresPanel.Children.Add(square.CreateUIElement());
            FiguresPanel.Children.Add(triangle.CreateUIElement());
        }
    }
}
