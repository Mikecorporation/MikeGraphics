using System;
using System.Collections.Generic;
using System.Text;

namespace MikeGraphics
{
    /// <summary>
    /// Холст для рисования
    /// </summary>
    public class Canvas : IDisposable
    {
        /// <summary>
        /// Ширина
        /// </summary>
        public int Width { get; set; }
        /// <summary>
        /// Высота
        /// </summary>
        public int Height { get; set; }
        /// <summary>
        /// Левый верхний угол
        /// </summary>
        public PositionXY LeftTop { get; set; }

        /// <summary>
        /// Сам холст
        /// </summary>
        public char[,] DrawingSpace { get; set; }

        /// <summary>
        /// Создаёт новый холст
        /// </summary>
        /// <param name="width">Ширина</param>
        /// <param name="height">Высота</param>
        public Canvas(int width, int height)
        {
            Width = width;
            Height = height;
            DrawingSpace = new char[Height, Width];
            LeftTop = new(Console.CursorLeft, Console.CursorTop);
            Clear();
        }

        /// <summary>
        /// Устанавливает символ по определённым координатам
        /// </summary>
        /// <param name="x">Колонка</param>
        /// <param name="y">Строка</param>
        /// <param name="symbol">Символ</param>
        public void SetDrawingSpaceCell(int x, int y, char symbol)
        {
            if (x >= 0 &&
                x < DrawingSpace.GetLength(1) &&
                y >= 0 &&
                y < DrawingSpace.GetLength(0))
            {
                DrawingSpace[y, x] = symbol;
            }
                
        }

        /// <summary>
        /// Отображает всё нарисованное
        /// </summary>
        public virtual void Refresh()
        {
            Console.SetCursorPosition(LeftTop.X, LeftTop.Y);
            for (int i = 0; i < DrawingSpace.GetLength(0); i++)
            {
                for (int j = 0; j < DrawingSpace.GetLength(1); j++)
                {
                    Console.Write(DrawingSpace[i, j]);
                }
                Console.SetCursorPosition(LeftTop.X, LeftTop.Y + i);
            }
        }

        /// <summary>
        /// Очищает холст
        /// </summary>
        public void Clear()
        {
            for (int i = 0; i < DrawingSpace.GetLength(0); i++)
            {
                for (int j = 0; j < DrawingSpace.GetLength(1); j++)
                {
                    DrawingSpace[i, j] = ' ';
                }
            }
        }

        public void Clear(char symbol)
        {
            for (int i = 0; i < DrawingSpace.GetLength(0); i++)
            {
                for (int j = 0; j < DrawingSpace.GetLength(1); j++)
                {
                    DrawingSpace[i, j] = symbol;
                }
            }
        }

        public void SetDrawingSpace(char[,] input)
        {
            if (input.GetLength(0) == DrawingSpace.GetLength(0) &&
                input.GetLength(1) == DrawingSpace.GetLength(1))
            {
                DrawingSpace = input;
            }
            else if (input.GetLength(0) <= DrawingSpace.GetLength(0) &&
                input.GetLength(0) >= 0 &&
                input.GetLength(1) <= DrawingSpace.GetLength(1) &&
                input.GetLength(0) >= 0)
            {
                for (int i = 0; i < input.GetLength(0); i++)
                {
                    for (int j = 0; j < input.GetLength(1); j++)
                    {
                        DrawingSpace[i, j] = input[i, j];
                    }
                }
            }
        }

        public bool IsEmpty()
        {
            foreach (char item in DrawingSpace)
            {
                if (item != ' ') return false;
            }
            return true;
        }

        /// <summary>
        /// удаляет холст из памяти
        /// </summary>
        public void Dispose()
        {
            Console.WriteLine("Canvas disposed");
        }
    }
}
