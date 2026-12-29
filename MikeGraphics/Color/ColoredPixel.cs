using System;
using System.Collections.Generic;
using System.Text;

namespace MikeGraphics.Color
{
    public class ColoredPixel : BasicPixel
    {
        public Colors Color { get; set; }

        public ColoredPixel(int x, int y, char symbol, Colors color)
            : base(x, y, symbol)
        {
            Color = color;
        }

        /// <summary>
        /// Добавляет цветной пиксель на цветной холст
        /// </summary>
        /// <param name="canvas"></param>
        public void Render(ColorfulCanvas canvas)
        {
            base.Render(canvas);
            if (Position.X < 0 ||
                Position.Y < 0 ||
                Position.X > canvas.Width ||
                Position.Y > canvas.Height) return;
            else
            {
                canvas.SetColorArrayCell(Position.X, Position.Y, Color);
            }
        }

        /// <summary>
        /// Перемещает цветной пиксель
        /// </summary>
        /// <param name="direction"></param>
        /// <param name="pixels"></param>
        /// <param name="canvas"></param>
        public void Move(string direction, int pixels, ColorfulCanvas canvas)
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
    }
}
