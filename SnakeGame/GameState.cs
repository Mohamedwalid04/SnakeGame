using System;
using System.Collections.Generic;
using System.Text;

namespace SnakeGame
{
    public class GameState
    {
        public int Rows { get; }
        public int Cols { get; }

        public GridValue[,] Grid { get; }
        public Direction Dir { get; private set; }
        public int Score { get; private set; }

        public bool GameOver { get; private set; }
        private readonly LinkedList<Direction> changDirections = new LinkedList<Direction>();
        private readonly LinkedList<Position> snakePositions = new LinkedList<Position>();
        private readonly Random random = new Random();
        public GameState(int rows , int cols)
        {
            Rows = rows;
            Cols = cols;
            Grid = new GridValue[rows, cols];
            Dir = Direction.Right;
            Addnake();
            AddFood();
        }

        private void Addnake()
        {
            int r = Rows / 2;

            for(int c = 1; c<= 3; c++)
            {
                Grid[r, c] = GridValue.Snake;
                snakePositions.AddFirst(new Position(r, c));
            }
        }

        private IEnumerable<Position> EmptyPositions()
        {
            for(int r= 0; r< Rows; r++)
            {
                for(int c = 0; c< Cols; c++)
                {
                    if (Grid[r,c] == GridValue.Empty)
                    {
                        yield return new Position(r, c);
                    }
                }
            }
        }

        private void AddFood()
        {
            List<Position> empty = new List<Position>(EmptyPositions());

            if(empty.Count == 0)
            {
                return;
            }

            Position pos = empty[random.Next(empty.Count)];

            Grid[pos.Row, pos.Col] = GridValue.Food;
        }

        public Position HeadSnakePosition()
        {
            return snakePositions.First.Value;
        }
        public Position TailSnakePosition()
        {
            return snakePositions.Last.Value;
        }

        public IEnumerable<Position> SnakePositions()
        {
            return snakePositions;
        }

        public void AddHead(Position pos)
        {
            snakePositions.AddFirst(pos);
            Grid[pos.Row, pos.Col] = GridValue.Snake;
        }

        public void RemoveTail()
        {
            Position Tail = snakePositions.Last.Value;

            Grid[Tail.Row, Tail.Col] = GridValue.Empty;

            snakePositions.RemoveLast();
        }

        private Direction GetLastDirection()
        {
            if(changDirections.Count == 0)
            {
                return Dir;
            }
            return changDirections.Last.Value;
        }

        private bool canChangeDirection(Direction newDir)
        {
            if(changDirections.Count == 2)
            {
                return false;
            }

            Direction lastDir = GetLastDirection();
            return newDir != lastDir && newDir != lastDir.Opposite();
        }
        public void ChangeDir(Direction dir)
        {
            if(canChangeDirection(dir))
            {
                changDirections.AddLast(dir);
            }
        }

        private bool OutsideGrid(Position pos)
        {
            return pos.Row < 0 || pos.Row >= Rows || pos.Col < 0 || pos.Col >= Cols;
        }

        private GridValue WillHit(Position newHeadPosition)
        {
            if (OutsideGrid(newHeadPosition))
            {
                return GridValue.OutSide;
            }

            if(newHeadPosition == TailSnakePosition())
            {
                return GridValue.Empty;
            }

            return Grid[newHeadPosition.Row, newHeadPosition.Col];
        }

        public void Move()
        {
            if(changDirections.Count > 0)
            {
                Dir = changDirections.First.Value;
                changDirections.RemoveFirst();
            }
            Position newHeadPosition = HeadSnakePosition().Translate(Dir);

            GridValue hit = WillHit(newHeadPosition);

            if(hit == GridValue.OutSide || hit == GridValue.Snake)
            {
                GameOver = true;
            }

            if(hit == GridValue.Empty)
            {
                RemoveTail();
                AddHead(newHeadPosition);
            }
            else if(hit == GridValue.Food)
            {
                AddHead(newHeadPosition);
                Score++;
                AddFood();

            }
        }
    }
}
