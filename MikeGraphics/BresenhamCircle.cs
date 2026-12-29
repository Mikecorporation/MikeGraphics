namespace MikeGraphics
{
    /// <summary>
    /// Круг
    /// </summary>
    public class BresenhamCircle : IRenderable
    {
        /// <summary>
        /// Центер круга
        /// </summary>
        public PositionXY Center { get; set; }
        /// <summary>
        /// Радиус круга
        /// </summary>
        public int Radius { get; set; }
        /// <summary>
        /// Символ контура круга
        /// </summary>
        public char Symbol { get; set; }

        /// <summary>
        /// Создаёт новый круг
        /// </summary>
        /// <param name="center">Центр</param>
        /// <param name="radius">Радиус</param>
        /// <param name="symbol">Символ контура</param>
        public BresenhamCircle(PositionXY center, int radius, char symbol)
        {
            Center = center;
            Radius = radius;
            Symbol = symbol;
        }

        private List<PositionXY> Calculate()
        {
            List<PositionXY> positions = new List<PositionXY>();
            int x = 0;
            int y = Radius;

            int d = 3 - 2 * Radius;

            CalculateSimmetricPixels(Center.X, Center.Y, x, y, ref positions);

            while(x < y)
            {
                x += 1;

                if (d > 0)
                {
                    y -= 1;

                    d = d + 4 * (x - y) + 10;
                }
                else
                {
                    d = d + 4 * x + 6;
                }

                CalculateSimmetricPixels(Center.X, Center.Y, x, y, ref positions);
            }

            return positions;
        }

        private void CalculateSimmetricPixels(int cx, int cy, int x, int y, ref List<PositionXY> positions)
        {
            PositionXY[] positionsInternal =
                [new(cx + x, cy + y), new(cx - x, cy + y), new(cx + x, cy - y), new(cx - x, cy - y),
                new(cx + y, cy + x), new(cx - y, cy + x), new(cx + y, cy - x), new(cx - y, cy - x)];
            foreach (PositionXY position in positionsInternal)
            {
                positions.Add(position);
            }
        }
        /// <summary>
        /// Добавляет круг на холст
        /// </summary>
        /// <param name="canvas">Холст для добавления</param>
        public void Render(Canvas canvas)
        {
            foreach (PositionXY pos in Calculate())
            {
                canvas.SetDrawingSpaceCell(pos.X, pos.Y, Symbol);
            }
        }
        /// <summary>
        /// Стирает круг с холста
        /// </summary>
        /// <param name="canvas">Холст с которого стиараем</param>
        public void Erese(Canvas canvas)
        {
            foreach (PositionXY pos in Calculate())
            {
                canvas.SetDrawingSpaceCell(pos.X, pos.Y, ' ');
            }
        }
    }
}
