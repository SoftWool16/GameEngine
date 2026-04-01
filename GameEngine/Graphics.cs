using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameEngine
{
    internal class Graphics
    {
        public class Point
        {
            public double x
            { get; set; }
            public double y
            { get; set; }
            public Point(double x, double y)
            {
                this.x = x;
                this.y = y;
            }
        }
        public class Vector
        {
            public Point A;
            public Point B;
            public Vector(Point A, Point B)
            {
                this.A = A;
                this.B = B;
            }
            public Vector(Point B)
            {
                this.A = new Point(0, 0);
                this.B = B;
            }
            Point GetPoint()
            {
                return new Point(B.x - A.x, B.y - A.y);
            }
        }
    }
}
