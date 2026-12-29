using static System.Net.Mime.MediaTypeNames;

namespace MikeGraphics.Text
{
    /// <summary>
    /// Экспериментальный класс чтобы писать на холсте
    /// </summary>
    public class CanvasWriter
    {
        /// <summary>
        /// Начальная позиция текста
        /// </summary>
        public PositionXY Start { get; private set; }

        /// <summary>
        /// Холст, на котором пишем
        /// </summary>
        public Canvas LinkedCanvas { get; private set; }

        private string _text;

        /// <summary>
        /// Создаёт новый CanvasWriter
        /// </summary>
        public CanvasWriter(PositionXY start, Canvas linkedCanvas)
        {
            Start = start;
            LinkedCanvas = linkedCanvas;
        }

        /// <summary>
        /// Пишет текст на холсте
        /// </summary>
        /// <param name="text">Текст</param>
        public void Write(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                LinkedCanvas.SetDrawingSpaceCell(Start.X + i, Start.Y, text[i]);
            }
            _text = text;
        }

        /// <summary>
        /// Пишет текст с поддержкой \n
        /// </summary>
        /// <param name="text"></param>
        public void WriteMultiline(string text)
        {
            string[] lines = text.Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                for (int j = 0; j < lines[i].Length; j++)
                {
                    LinkedCanvas.SetDrawingSpaceCell(Start.X + j, Start.Y + i, lines[i][j]);
                }
            }
            _text +=  "\n" +text;
        }

        /// <summary>
        /// Устанавливает стартовую позицию
        /// </summary>
        /// <param name="start"></param>
        public void SetStartPosition(PositionXY start)
        {
            Start = start;
        }

        /// <summary>
        /// Стирает весь текст
        /// </summary>
        public void Erese()
        {
            if (_text.Split('\n').Length == 1)
            {
                for (int i = 0; i < _text.Length; i++)
                {
                    LinkedCanvas.SetDrawingSpaceCell(Start.X + i, Start.Y, ' ');

                }
            }
            else if (_text.Split('\n').Length > 1)
            {
                string[] lines = _text.Split('\n');

                for (int i = 0; i < lines.Length; i++)
                {
                    for (int j = 0; j < lines[i].Length; j++)
                    {
                        LinkedCanvas.SetDrawingSpaceCell(Start.X + j, Start.Y + i, ' ');
                    }
                }
            }
        }
    }
}
