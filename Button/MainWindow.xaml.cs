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

namespace Button
{
    public partial class MainWindow : Window
    {
        private int _maxX, _minX, _maxY, _minY;

        Random _random = new Random();

        public MainWindow()
        {
            InitializeComponent();

            UpdateWindowSize();
        }

        private void mainWindow_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateWindowSize();
        }
        private void UpdateWindowSize()
        {
            _maxX = (int)mainWindow.Width - 105;
            _minX = -(int)mainWindow.Width + 105;
            _maxY = (int)mainWindow.Height - 55;
            _minY = -(int)mainWindow.Height + 55;
        }
        private void RandomPosition()
        {
            bool leftValid = false, topValid = false;

            int leftMargin = 0;
            int topMargin = 0;

            while (!leftValid)
            {
                leftMargin = _random.Next(_minX, _maxX + 1);

                if ((leftMargin < (btnButton.Margin.Left - 115) || leftMargin > (btnButton.Margin.Left + 115)))
                {
                    leftValid = true;
                }
            }

            while (!topValid)
            {
                topMargin = _random.Next(_minY, _maxY + 1);

                if ((topMargin < (btnButton.Margin.Top - 75) || topMargin > (btnButton.Margin.Top + 75)))
                {
                    topValid = true;
                }
            }

            btnButton.Margin = new Thickness(leftMargin, topMargin, 0,0);

        }
        private void btnButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("You win this round...");
        }
        private void OnMouseEnter(object sender, MouseEventArgs e)
        {
            RandomPosition();
        }
    }
}