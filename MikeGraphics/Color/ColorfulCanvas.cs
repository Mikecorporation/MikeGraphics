using System;
using System.Collections.Generic;
using System.Text;

public enum Colors
{
    GREEN,
    BLUE,
    RED,
    YELLOW
}

namespace MikeGraphics.Color
{
    /// <summary>
    /// Цветной холст
    /// </summary>
    public class ColorfulCanvas : Canvas
    {
        /// <summary>
        /// Массив цветов
        /// </summary>
        public Colors[,] ColorsArray { get; set; }

        /// <summary>
        /// Создаёт новый цветноё холст
        /// </summary>
        /// <param name="width">Ширина</param>
        /// <param name="height">Высота</param>
        public ColorfulCanvas(int width, int height)
            : base(width, height)
        {
            ColorsArray = new Colors[Height, Width];
        }

        /// <summary>
        /// Устанавливает цвета 
        /// </summary>
        /// <param name="x">X</param>
        /// <param name="y">Y</param>
        /// <param name="color">Цвет</param>
        public void SetColorArrayCell(int x, int y, Colors color)
        {
            if (x >= 0 &&
                x < DrawingSpace.GetLength(1) &&
                y >= 0 &&
                y < DrawingSpace.GetLength(0)) ColorsArray[y, x] = color;
        }

        /// <summary>
        /// Обновляет и выводит цветной холст в консоль
        /// </summary>
        public override void Refresh()
        {
            Console.SetCursorPosition(LeftTop.X, LeftTop.Y);
            for (int i = 0; i < DrawingSpace.GetLength(0); i++)
            {
                for (int j = 0; j < DrawingSpace.GetLength(1); j++)
                {
                    switch (ColorsArray[i, j])
                    {
                        case Colors.BLUE:
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.Write(DrawingSpace[i, j]);
                            Console.ResetColor();
                            break;
                        case Colors.GREEN:
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Write(DrawingSpace[i, j]);
                            Console.ResetColor();
                            break;
                        case Colors.YELLOW:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write(DrawingSpace[i, j]);
                            Console.ResetColor();
                            break;
                        case Colors.RED:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write(DrawingSpace[i, j]);
                            Console.ResetColor();
                            break;
                        default:
                            Console.ResetColor();
                            Console.Write(DrawingSpace[i, j]);
                            break;
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
