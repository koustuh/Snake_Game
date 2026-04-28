using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace SnakeGame
{
    public partial class MainWindow : Window
    {
        // Game constants
        private const int GridSize = 20;
        private const int CellSize = 20;
        private const int GameSpeed = 150;

        // Game objects
        private List<Rectangle> snake = new List<Rectangle>();
        private Ellipse food;
        private DispatcherTimer gameTimer;

        // Game state
        private Direction currentDirection = Direction.Right;
        private Direction nextDirection = Direction.Right;
        private int score = 0;
        private bool gameOver = false;

        // Direction enum
        private enum Direction
        {
            Up, Down, Left, Right
        }

        public MainWindow()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            // Setup canvas size
            GameCanvas.Width = GridSize * CellSize;
            GameCanvas.Height = GridSize * CellSize;

            // Create snake (start with 3 segments)
            CreateSnake();

            // Create first food
            CreateFood();

            // Setup game timer
            gameTimer = new DispatcherTimer();
            gameTimer.Interval = TimeSpan.FromMilliseconds(GameSpeed);
            gameTimer.Tick += GameLoop;
            gameTimer.Start();

            // Focus window for keyboard input
            this.Focus();
        }

        private void CreateSnake()
        {
            // Clear existing snake
            foreach (var segment in snake)
            {
                GameCanvas.Children.Remove(segment);
            }
            snake.Clear();

            // Create initial snake (3 segments) at center-left
            int startX = 5;
            int startY = GridSize / 2;

            for (int i = 0; i < 3; i++)
            {
                Rectangle segment = new Rectangle
                {
                    Width = CellSize - 2,
                    Height = CellSize - 2,
                    Fill = Brushes.LimeGreen,
                    Stroke = Brushes.DarkGreen,
                    StrokeThickness = 1
                };
                Canvas.SetLeft(segment, (startX - i) * CellSize);
                Canvas.SetTop(segment, startY * CellSize);
                GameCanvas.Children.Add(segment);
                snake.Add(segment);
            }
        }

        private void CreateFood()
        {
            if (food != null)
            {
                GameCanvas.Children.Remove(food);
            }

            Random rand = new Random();
            int foodX, foodY;

            // Find position not occupied by snake
            do
            {
                foodX = rand.Next(0, GridSize);
                foodY = rand.Next(0, GridSize);
            } while (IsPositionOnSnake(foodX, foodY));

            food = new Ellipse
            {
                Width = CellSize - 2,
                Height = CellSize - 2,
                Fill = Brushes.Red,
                Stroke = Brushes.DarkRed,
                StrokeThickness = 1
            };
            Canvas.SetLeft(food, foodX * CellSize);
            Canvas.SetTop(food, foodY * CellSize);
            GameCanvas.Children.Add(food);
        }

        private bool IsPositionOnSnake(int gridX, int gridY)
        {
            foreach (var segment in snake)
            {
                int segX = (int)Canvas.GetLeft(segment) / CellSize;
                int segY = (int)Canvas.GetTop(segment) / CellSize;
                if (segX == gridX && segY == gridY)
                    return true;
            }
            return false;
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (gameOver)
                return;

            // Update direction from nextDirection (prevents 180-degree turns)
            currentDirection = nextDirection;

            // Calculate new head position
            int headX = (int)Canvas.GetLeft(snake[0]) / CellSize;
            int headY = (int)Canvas.GetTop(snake[0]) / CellSize;

            switch (currentDirection)
            {
                case Direction.Up:
                    headY--;
                    break;
                case Direction.Down:
                    headY++;
                    break;
                case Direction.Left:
                    headX--;
                    break;
                case Direction.Right:
                    headX++;
                    break;
            }

            // Check wall collision
            if (headX < 0 || headX >= GridSize || headY < 0 || headY >= GridSize)
            {
                EndGame();
                return;
            }

            // Check self collision (skip head check)
            for (int i = 1; i < snake.Count; i++)
            {
                int segX = (int)Canvas.GetLeft(snake[i]) / CellSize;
                int segY = (int)Canvas.GetTop(snake[i]) / CellSize;
                if (headX == segX && headY == segY)
                {
                    EndGame();
                    return;
                }
            }

            // Check food collision
            int foodGridX = (int)Canvas.GetLeft(food) / CellSize;
            int foodGridY = (int)Canvas.GetTop(food) / CellSize;
            bool ateFood = (headX == foodGridX && headY == foodGridY);

            if (ateFood)
            {
                score++;
                ScoreText.Text = $"Score: {score}";
                CreateFood();
            }

            // Move snake: remove tail, add new head
            if (!ateFood)
            {
                Rectangle tail = snake[snake.Count - 1];
                GameCanvas.Children.Remove(tail);
                snake.RemoveAt(snake.Count - 1);
            }

            // Add new head
            Rectangle newHead = new Rectangle
            {
                Width = CellSize - 2,
                Height = CellSize - 2,
                Fill = Brushes.LimeGreen,
                Stroke = Brushes.DarkGreen,
                StrokeThickness = 1
            };
            Canvas.SetLeft(newHead, headX * CellSize);
            Canvas.SetTop(newHead, headY * CellSize);
            GameCanvas.Children.Insert(0, newHead);
            snake.Insert(0, newHead);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (gameOver && e.Key == Key.R)
            {
                RestartGame();
                return;
            }

            // Set next direction (prevents reversing into self)
            switch (e.Key)
            {
                case Key.Up:
                    if (currentDirection != Direction.Down)
                        nextDirection = Direction.Up;
                    break;
                case Key.Down:
                    if (currentDirection != Direction.Up)
                        nextDirection = Direction.Down;
                    break;
                case Key.Left:
                    if (currentDirection != Direction.Right)
                        nextDirection = Direction.Left;
                    break;
                case Key.Right:
                    if (currentDirection != Direction.Left)
                        nextDirection = Direction.Right;
                    break;
            }
        }

        private void EndGame()
        {
            gameOver = true;
            gameTimer.Stop();

            // Show game over message
            TextBlock gameOverText = new TextBlock
            {
                Text = $"Game Over!\nScore: {score}\n\nPress R to Restart",
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                TextAlignment = TextAlignment.Center
            };
            GameCanvas.Children.Add(gameOverText);
        }

        private void RestartGame()
        {
            gameOver = false;
            score = 0;
            ScoreText.Text = "Score: 0";
            currentDirection = Direction.Right;
            nextDirection = Direction.Right;

            // Clear canvas and restart
            GameCanvas.Children.Clear();
            CreateSnake();
            CreateFood();
            gameTimer.Start();
            this.Focus();
        }
    }
}
