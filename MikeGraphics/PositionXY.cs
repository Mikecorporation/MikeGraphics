using System;
using System.Collections.Generic;
using System.Text;

namespace MikeGraphics
{
    /// <summary>
    /// Просто 2D-позиция/вектор
    /// </summary>
    public class PositionXY : IEquatable<PositionXY>
    {
        /// <summary>
        /// позиция по иси X (горизонтальная)
        /// </summary>
        public int X { get; set; }
        /// <summary>
        /// Позиция по оси Y (вертикальная)
        /// </summary>
        public int Y { get; set; }

        /// <summary>
        /// Создаёт новый вектор
        /// </summary>
        public PositionXY(int x, int y)
        {
            X = x;
            Y = y;
        }

        public override bool Equals(Object o)
        {
            if (o is not PositionXY) return false;
            else if (o is PositionXY && this == (PositionXY)o) return true;
            else return false;
        }

        public bool Equals(PositionXY? pos)
        {
            if (pos is null) return false;
            if (pos == this) return true;
            else return false;
        }

        public static bool operator ==(PositionXY operand1, PositionXY operand2) =>
            operand1.Equals(operand2);

        public static bool operator !=(PositionXY operand1, PositionXY operand2) =>
            !operand1.Equals(operand2);
    }
}
