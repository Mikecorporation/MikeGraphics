using MikeGraphics;
using MikeGraphics.Color;
using MikeGraphics.Fun;
using MikeGraphics.Text;

namespace MikeGraphicsTest
{
    internal class Program
    {
        static Canvas canvas = new(30, 15);
        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            BresenhamCircle circle = new(new(15, 10), 4, '*');
            circle.Render(canvas);
            canvas.Refresh();
        }
    }
}
