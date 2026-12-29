using System;
using System.Collections.Generic;
using System.Text;

namespace MikeGraphics
{
    /// <summary>
    /// Вертикальная или горизонтальная линия
    /// </summary>
    public class Line : IRenderable
    {
        /// <summary>
        /// Начальная позиция
        /// </summary>
        public PositionXY Start { get; private set; }
        /// <summary>
        /// Конечная позиция
        /// </summary>
        public PositionXY End { get; private set; }

        public char Symbol { get; private set; }

        /// <summary>
        /// Создаёт новую линию
        /// </summary>
        /// <param name="start">Начальная позиция</param>
        /// <param name="snd">Конечная позиция</param>
        public Line(PositionXY start, PositionXY end, char symbol)
        {
            Start = start;
            End = end;
            Symbol = symbol;
        }

        /// <summary>
        /// Добавляет линиюна холст
        /// </summary>
        /// <param name="canvas">Холст</param>
        public void Render(Canvas canvas)
        {
            if (Start != End &&
                Start.X < canvas.Width &&
                Start.X >= 0 &&
                Start.Y < canvas.Height &&
                Start.Y >= 0 &&
                End.X < canvas.Width &&
                End.X >= 0 &&
                End.Y < canvas.Height &&
                End.Y >= 0)
            {
                if (Start.X == End.X)
                {
                    for (int i = Start.Y; i <= End.Y; i++)
                    {
                        canvas.SetDrawingSpaceCell(Start.X, i, Symbol);
                    }
                }
                else if (Start.Y == End.Y)
                {
                    for (int i = Start.X; i <= End.X; i++)
                    {
                        canvas.SetDrawingSpaceCell(i, Start.Y, Symbol);
                    }
                }
            }
        }

        /// <summary>
        /// Удаляет линию с холста
        /// </summary>
        /// <param name="canvas"></param>
        public void Erese(Canvas canvas)
        {
            if (Start.X == End.X)
            {
                for (int i = Start.Y; i < End.Y; i++)
                {
                    canvas.SetDrawingSpaceCell(Start.X, i, ' ');
                }
            }
            else if (Start.Y == End.Y)
            {
                for (int i = Start.X; i < End.X; i++)
                {
                    canvas.SetDrawingSpaceCell(i, Start.Y, ' ');
                }
            }
        }
    }
}
