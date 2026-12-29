namespace MikeGraphics
{
    /// <summary>
    /// Интерфейс для объектов, которые могут быть отображены на холсте
    /// </summary>
    public interface IRenderable
    {
        public void Render(Canvas canvas);

        public void Erese(Canvas canvas);
    }
}
