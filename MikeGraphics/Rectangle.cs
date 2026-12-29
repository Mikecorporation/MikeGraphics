using System;
using System.Collections.Generic;
using System.Text;
namespace MikeGraphics
{
    /// <summary>
    /// Прямоугольник
    /// </summary>
    public class Rectangle : IRenderable
    {
        /// <summary>
        /// Левый верхний угол
        /// </summary>
        public PositionXY LT { get; set; }
        /// <summary>
        /// Правый верхний угол
        /// </summary>
        public PositionXY RT { get; set; }
        /// <summary>
        /// Левый нижний угол
        /// </summary>
        public PositionXY LB { get; set; }
        /// <summary>
        /// Правый нижний угол
        /// </summary>
        public PositionXY RB { get; set; }
        public char Symbol { get; set; }

        /// <summary>
        /// Создает новый прямоугольник с указанием каждой точки
        /// </summary>
        public Rectangle(PositionXY lt, PositionXY rt, PositionXY lb, PositionXY rb, char symbol)
        {
            LT = lt;
            RT = rt;
            LB = lb;
            RB = rb;
            Symbol = symbol;
        }

        /// <summary>
        /// Более удобный способ создания прямоугольника
        /// </summary>
        /// <param name="lt">Левая верхняя точка</param>
        /// <param name="ht">Высота</param>
        /// <param name="wd">Ширина</param>
        /// <param name="symbol">Символ контура</param>
        public Rectangle(PositionXY lt, int ht, int wd, char symbol)
        {
            LT = lt;
            RT = new(lt.X + wd + 1, lt.Y);
            LB = new(lt.X, lt.Y + ht + 1);
            RB = new(lt.X + wd + 1, lt.Y + ht + 1);
            Symbol = symbol;
        }
        /// <summary>
        /// Рисует прямоугольник на холсте
        /// </summary>
        /// <param name="canvas">Холст</param>
        public void Render(Canvas canvas)
        {
            new Line(LT, RT, Symbol).Render(canvas);
            new Line(LB, RB, Symbol).Render(canvas);
            new Line(LT, LB, Symbol).Render(canvas);
            new Line(RT, RB, Symbol).Render(canvas);
        }

        /// <summary>
        /// Заполняет прямоугольник
        /// </summary>
        /// <param name="canvas">Холст</param>
        /// <param name="symbol">Символ заливки</param>
        public void Fill(Canvas canvas, char symbol)
        {
            int cx = LT.X + 1;
            int cy = LT.Y + 1;

            for (int y = cy; y < RB.Y; y++)
            {
                for (int x = cx; x < RB.X; x++)
                {
                    new BasicPixel(x, y, symbol).Render(canvas);
                }
            }
        }

        /// <summary>
        /// Убирает заливку
        /// </summary>
        /// <param name="canvas">Холст</param>
        public void EreseFill(Canvas canvas)
        {
            int cx = LT.X + 1;
            int cy = LT.Y + 1;

            for (int y = cy; y < RB.Y; y++)
            {
                for (int x = cx; x < RB.X; x++)
                {
                    new BasicPixel(x, y, ' ').Render(canvas);
                }
            }
        }

        /// <summary>
        /// Стирает прямоугольник, но не заливку
        /// </summary>
        /// <param name="canvas"></param>
        public void Erese(Canvas canvas)
        {
            new Line(LT, RT, Symbol).Erese(canvas);
            new Line(LB, RB, Symbol).Erese(canvas);
            new Line(LT, LB, Symbol).Erese(canvas);
            new Line(RT, RB, Symbol).Erese(canvas);
        }
    }
}
