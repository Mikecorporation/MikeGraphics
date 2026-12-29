using MikeGraphics.Color;

namespace MikeGraphics.Fun
{
    /// <summary>
    /// Класс для повреждения холста разными символами
    /// </summary>
    public class CanvasCorrupter
    {
        /// <summary>
        /// Подключённый холст
        /// </summary>
        Canvas LinkedCanvas { get; set; }

        /// <summary>
        /// Создаёт новый CanvasCorrupter
        /// </summary>
        /// <param name="linkedCanvas"></param>
        public CanvasCorrupter(Canvas linkedCanvas)
        {
            LinkedCanvas = linkedCanvas;
        }

        /// <summary>
        /// Добавляет символ на случайное место холста
        /// </summary>
        /// <param name="level">Количество символов</param>
        /// <param name="c">Символ</param>
        public void PerformCorruption(int level, char c)
        {
            for (int i = 0; i < level; i++)
            {
                int randX = Random.Shared.Next(LinkedCanvas.DrawingSpace.GetLength(1));
                int randY = Random.Shared.Next(LinkedCanvas.DrawingSpace.GetLength(0));
                LinkedCanvas.SetDrawingSpaceCell(randX, randY, c);
            }
            LinkedCanvas.Refresh();
        }
        /// <summary>
        /// Повреждает холст пока он полностью не испортится
        /// </summary>
        /// <param name="c">Символ</param>
        /// <param name="delay">Задержка (миллисекунды)</param>
        public void AutoCorrupt(char c, int delay)
        {
            for (int i = 1; !LinkedCanvas.IsEmpty(); i++)
            {
                PerformCorruption(i, c);
                Thread.Sleep(delay);
            }
        }

        /// <summary>
        /// Повреждает холст несколько раз
        /// </summary>
        /// <param name="count">Кол-во раз</param>
        /// <param name="c">Символ</param>
        /// <param name="delay">Задержка (миллисекунда)</param>
        public void AutoCorruptAdjustable(int count, char c, int delay)
        {
            for (int i = 1; i <= count; i++)
            {
                PerformCorruption(i, c);
                Thread.Sleep(delay);
            }
        }

        /// <summary>
        /// Вызывает функцию <see cref="PerformCorruption(int, char)"/> со солучайными параметрами пока холст 
        /// полностью не испортится
        /// </summary>
        /// <param name="c"></param>
        public void AutoCorruptRandom(char c)
        {
            while (!LinkedCanvas.IsEmpty())
            {
                PerformCorruption(Random.Shared.Next(1, 20), c);
                Thread.Sleep(Random.Shared.Next(10, 100));
            }
        }
    }
}
