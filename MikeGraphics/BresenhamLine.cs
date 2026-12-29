using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace MikeGraphics
{
    /// <summary>
    /// Линия из люьой точки в любую другую точку
    /// </summary>
    public class BresenhamLine : IRenderable
    {
        /// <summary>
        /// Начало линии
        /// </summary>
        PositionXY Start { get; set; }
        /// <summary>
        /// Конец линии
        /// </summary>
        PositionXY End { get; set; }
        /// <summary>
        /// Символ линии
        /// </summary>
        public char Symbol { get; set; }

        /// <summary>
        /// Создаёт новую линию
        /// </summary>
        /// <param name="start">Начальнач позиция</param>
        /// <param name="end">Конечная позиция</param>
        /// <param name="symbol">Символ</param>
        public BresenhamLine(PositionXY start, PositionXY end, char symbol)
        {
            Start = start;
            End = end;
            Symbol = symbol;
        }

        /// <summary>
        /// Добавляет линию на холст
        /// </summary>
        /// <param name="canvas">Холст, на который нужно добавить</param>
        public void Render(Canvas canvas)
        {
            foreach (PositionXY pos in Calculate())
            {
                canvas.SetDrawingSpaceCell(pos.X, pos.Y, Symbol);
            }
        }

        /// <summary>
        /// Стирает линию с холста
        /// </summary>
        /// <param name="canvas"></param>
        public void Erese(Canvas canvas)
        {
            foreach(PositionXY pos in Calculate())
            {
                canvas.SetDrawingSpaceCell(pos.X, pos.Y, ' ');
            }
        }


        private List<PositionXY> Calculate()
        {
            List<PositionXY> positions = [];

            int dx = Math.Abs(Start.X - End.X);
            int dy = Math.Abs(Start.Y - End.Y);

            int signX = 0;
            int signY = 0;

            if (Start.X < End.X)
            {
                signX = 1;
            }
            else
            {
                signX = -1;
            }

            if (Start.Y < End.Y)
            {
                signY = 1;
            }
            else
            {
                signY = -1;
            }

            int error = dx - dy;

            int x = Start.X;
            int y = Start.Y;

            positions.Add(new PositionXY(x, y));

            while (x != End.X || y != End.Y)
            {
                int error2 = error * 2;

                if (error2 > -dy)
                {
                    error -= dy;
                    x += signX;
                }

                if (error2 < dx)
                {
                    error += dx;
                    y += signY;
                }

                positions.Add(new PositionXY(x, y));
            }

            return positions;
        }
    }
}
