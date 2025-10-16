namespace IColorable
{
    internal class Program
    {
        static void Main()
        {
            Shape[] shapes = new Shape[3];
            shapes[0] = new Circle(5.5, "RED", false);  
            shapes[1] = new Shape("RED", false);        
            shapes[2] = new Square(6.6);    
            foreach (Shape shape in shapes)
            {
                Console.WriteLine(shape);
                Console.WriteLine(shape.getArea());

                if (shape is IColorable colorable)
                {
                    colorable.HowToColor();
                }
                //Console.WriteLine();
            }

        }
        public class  Shape
        {

            private string color = "green";
            private bool filled = true;

            public Shape()
            {
            }

            public Shape(string color, bool filled)
            {
                this.color = color;
                this.filled = filled;
            }

            public string getColor()
            {
                return color;
            }

            public void setColor(string color)
            {
                this.color = color;
            }

            public bool isFilled()
            {
                return filled;
            }

            public void setFilled(bool filled)
            {
                this.filled = filled;
            }
            public virtual double getArea()
            {
                return 0;
            }

            public override string ToString()
            {
                return "A Shape with color of "
                        + getColor()
                        + " and "
                        + (isFilled() ? "filled" : "not filled");
            }
        }
        public class Circle : Shape
        {
            private double radius = 1.0;
            public Circle()
            {
            }
            public Circle(double radius)
            {
                this.radius = radius;
            }
            public Circle(double radius, string color, bool filled) : base(color, filled)
            {
                this.radius = radius;
            }
            public double getRadius()
            {
                return radius;
            }
            public override double getArea()
            {
                return radius * radius * Math.PI;
            }
            public double getPerimeter()
            {
                return 2 * radius * Math.PI;
            }
            public override string ToString()
            {
                return "A Circle with radius="
                        + getRadius()
                        + ", which is a subclass of "
                        + base.ToString();
            }
        }

        public class Square : Shape, IColorable
        {
            public Square()
            {
            }
            private double side = 1.0;
            public Square(double side)
            {
                this.side = side;
            }
            public Square(double side, string color, bool filled) : base(color, filled)
            {
                this.side = side;
            }
            public double getSide()
            {
                return side;
            }
            public override double getArea()
            {
                return side * side;
            }

            public override string ToString()
            {
                return "A Square with side="
                        + getSide()
                        + ", which is a subclass of "
                        + base.ToString();
            }
            public void HowToColor()
            {
                Console.WriteLine("Color all four sides.");
            }
        }
        public interface IColorable
        {
            void HowToColor();
        }
    }
}
