using System;
using System.Collections.Generic;
using System.Text;

namespace MikeGraphics
{
    /// <summary>
    /// Любой символ
    /// </summary>
    public class BasicPixel : IRenderable
    {
        /// <summary>
        /// Позиция на холсте
        /// </summary>
        public PositionXY Position { get; set; }
        /// <summary>
        /// Символ
        /// </summary>
        public char Symbol { get; set; }

        /// <summary>
        /// Создаёт новый пиксель
        /// </summary>
        /// <param name="x">Колонка на холсте</param>
        /// <param name="y">Строка на холсте</param>
        /// <param name="symbol">Символ</param>
        public BasicPixel(int x, int y, char symbol)
        {
            Position = new PositionXY(x, y);
            Symbol = symbol;
        }

        /// <summary>
        /// Добавляет пиксель на холст
        /// </summary>
        /// <param name="canvas">Холст для добавления</param>
        public void Render(Canvas canvas)
        {
            if (Position.X < 0 ||
                Position.Y < 0 ||
                Position.X > canvas.Width ||
                Position.Y > canvas.Height) return;
            else
            {
                canvas.SetDrawingSpaceCell(Position.X, Position.Y, Symbol);
            }
        }

        /// <summary>
        /// Перемещает пиксель на некоторое расстояние в одном из черырёх направлений
        /// </summary>
        /// <param name="direction">Направление: left, right, up, down</param>
        /// <param name="pixels">Расстояние в символах/пикселях</param>
        /// <param name="canvas">Холст</param>
        public void Move(string direction, int pixels, Canvas canvas)
        {
            switch (direction)
            {
                case "right" when Position.X < canvas.DrawingSpace.GetLength(1) - 1:
                    Erese(canvas);
                    Position = new(Position.X + pixels, Position.Y);
                    Render(canvas);
                    break;
                case "left" when Position.X > 0:
                    Erese(canvas);
                    Position = new(Position.X - pixels, Position.Y);
                    Render(canvas);
                    break;
                case "up" when Position.Y > 0:
                    Erese(canvas);
                    Position = new(Position.X, Position.Y - pixels);
                    Render(canvas);
                    break;
                case "down" when Position.Y < canvas.DrawingSpace.GetLength(0) - 1:
                    Erese(canvas);
                    Position = new(Position.X, Position.Y + pixels);
                    Render(canvas);
                    break;
                default: return;
            }
        }
        /// <summary>
        /// Переносит пиксель в определённое место
        /// </summary>
        /// <param name="canvas">Холст</param>
        /// <param name="destination">Координаты точки назначения</param>
        public void Teleport(Canvas canvas, PositionXY destination)
        {
            if (destination.X >= 0 &&
                destination.X < canvas.Width -1 &&
                destination.Y >= 0 &&
                destination.Y < canvas.Height)
            {
                Erese(canvas);
                Position = destination;
                Render(canvas);
            }
        }

        /// <summary>
        /// Удаляет пиксель с холстя
        /// </summary>
        /// <param name="canvas"></param>
        public void Erese(Canvas canvas)
        {
            canvas.SetDrawingSpaceCell(Position.X, Position.Y, ' ');
            canvas.Refresh();
        }
    }
}
