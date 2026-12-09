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

namespace SnakeGame
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly Dictionary<GridValue, ImageSource> gridValueMap = new()
        {
            {GridValue.Empty,Images.Empty },
            {GridValue.Snake,Images.Body },
            {GridValue.Food,Images.Food }
        }; 
        private readonly int rows = 15, cols = 15;
        private readonly Image[,] GridImages;
        private GameState gamestate;
        private bool GameRunning;
        public MainWindow()
        {
            InitializeComponent();
            GridImages = setupGrid();
            gamestate = new GameState(rows, cols);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if(gamestate.GameOver)
            {
                return;
            }
            switch(e.Key)
            {
                case Key.Left:
                    gamestate.ChangeDir(Direction.Left);
                    break;
                case Key.Right:
                    gamestate.ChangeDir(Direction.Right);
                    break;
                case Key.Up:
                    gamestate.ChangeDir(Direction.Up);
                    break;
                case Key.Down:
                    gamestate.ChangeDir(Direction.Down);
                    break;

            }
        }

        private async void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if(OverLay.Visibility == Visibility.Visible)
            {
                e.Handled = true;
            }

            if(!GameRunning)
            {
                GameRunning = true;
                await GameRun();
                GameRunning = false;
            }
        }
        private async Task GameRun()
        {
            Draw();
            await ShowCountDown();
            OverLay.Visibility = Visibility.Hidden;
            await GameLoop();
            await showGameOver();
            gamestate = new GameState(rows, cols);
        }

        private async Task GameLoop()
        {
            while(!gamestate.GameOver)
            {
                await Task.Delay(100);
                gamestate.Move();
                Draw();
            }
        }
        private Image[,] setupGrid()
        {
            Image[,] images = new Image[rows, cols];
            GameGrid.Rows = rows;
            GameGrid.Columns = cols;

            for(int r = 0; r< rows; r++)
            {
                for(int c = 0; c< cols; c++)
                {
                    Image image = new Image
                    {
                        Source = Images.Empty
                    };

                    images[r, c] = image;
                    GameGrid.Children.Add(image);
                }

            }
            return images;
        }
    private void Draw()
        {
            DrawGrid();
            ScoreText.Text = $"SCORE {gamestate.Score}";
        }

       

        private void DrawGrid()
        {
            for(int r = 0; r < rows; r++)
            {
                for(int c = 0; c < cols; c++)
                {
                    GridValue gridvale = gamestate.Grid[r, c];
                    GridImages[r, c].Source = gridValueMap[gridvale];
                }
            }
        }

        private async Task ShowCountDown()
        {
            for(int i = 3; i>0; i--)
            {
                OverLayText.Text = i.ToString();
                await Task.Delay(500);
            }
        }

        private async Task showGameOver()
        {
            await Task.Delay(100);
            OverLay.Visibility = Visibility.Visible;
            OverLayText.Text = "Press Any Key To Start";
        }
    }
}