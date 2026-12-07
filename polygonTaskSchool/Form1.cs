using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using System.Diagnostics;
namespace polygonTaskSchool
{
    enum ShapeType
    {
        Triangle,
        Circle,
        Square
    }
    enum AlgorithmType
    {
        ByDefenition,
        Jarvis,
        ComparisonTable,
        JarvisTable
    }

    public partial class Form1 : Form
    {
        List<Shape> shapes;
        ShapeType currentShape = ShapeType.Circle;
        AlgorithmType currentAlgorithm = AlgorithmType.ByDefenition;
        int[] byDefenitionTime = new int[10];
        int[] jarvisTime = new int[5000];
        bool alreadyCalculated = false;
        bool alreadyCalculatedJarvis = false;
        int lastX, lastY;
        bool movingHull = false;
        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
            shapes = new List<Shape>();
        }

        private Shape CreateShape(int x, int y)
        {
            switch (currentShape)
            {
                case ShapeType.Triangle:
                    return new Triangle(x, y);
                case ShapeType.Square:
                    return new Square(x, y);
                default:
                    return new Circle(x, y);
            }
        }

        private void circleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentShape = ShapeType.Circle;
        }

        private void triangleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentShape = ShapeType.Triangle;
        }

        private void squareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentShape = ShapeType.Square;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            for (int i = shapes.Count - 1; i >= 0; i--)
            {
                shapes.RemoveAt(i);
            } Refresh();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics G = e.Graphics;

            drawHull(G);

            bool anyPressed = false;
            if (AlgorithmType.ComparisonTable == currentAlgorithm)
            {
                int maxTime = Math.Max(byDefenitionTime.Max(), jarvisTime.Max());
                G.DrawLine(new Pen(Color.Black), 130, 600, 1300, 600);
                G.DrawLine(new Pen(Color.Black), 130, 600, 130, 80);
                for (int i = 1; i < 10; i++)
                {
                    G.DrawLine(new Pen(Color.Red), 130 * i, 600 - (float)jarvisTime[i - 1] / maxTime * 500, 130 * i + 130, 600 - (float)jarvisTime[i] / maxTime * 500);

                }
                for (int i = 1; i < 10; i++)
                {
                    G.DrawLine(new Pen(Color.Blue), 130 * i, 600 - (float)byDefenitionTime[i - 1] / maxTime * 500, 130 * i + 130, 600 - (float)byDefenitionTime[i] / maxTime * 500);
                }
                for (int i = 1; i <= 10; i++)
                {
                    G.DrawString((50 * i).ToString(), new Font("Arial", 10), Brushes.Black, 130 * i - 10, 610);
                }
                G.DrawString(maxTime + " мс", new Font("Arial", 10), Brushes.Black, 70, 80);
                G.DrawString("0", new Font("Arial", 10), Brushes.Black, 118, 590);
                G.DrawString("Jarvis", new Font("Arial", 10), Brushes.Red, 130, 650);
                G.DrawString("Definition", new Font("Arial", 10), Brushes.Blue, 130, 665);
                G.DrawLine(new Pen(Color.Black), 1300, 600, 1290, 595);
                G.DrawLine(new Pen(Color.Black), 1300, 600, 1290, 605);
                G.DrawLine(new Pen(Color.Black), 130, 80, 125, 90);
                G.DrawLine(new Pen(Color.Black), 130, 80, 135, 90);
            }
            else if(currentAlgorithm == AlgorithmType.JarvisTable)
            {
                int maxTime = Math.Max(byDefenitionTime.Max(), jarvisTime.Max());
                G.DrawLine(new Pen(Color.Black), 130, 600, 1430, 600);
                G.DrawLine(new Pen(Color.Black), 130, 600, 130, 80);
                for (int i = 1; i < 100; i++)
                {
                    G.DrawLine(new Pen(Color.Red), 13 * i + 117, 600 - (float)jarvisTime[i - 1] / maxTime * 500, 13 * i + 13 + 117, 600 - (float)jarvisTime[i] / maxTime * 500);

                }
                for (int i = 1; i <= 10; i++)
                {
                    G.DrawString((500 * i).ToString(), new Font("Arial", 10), Brushes.Black, 130 * i + 117 - 10, 610);
                }
                G.DrawString(maxTime + " мс", new Font("Arial", 10), Brushes.Black, 70, 80);
                G.DrawString("0", new Font("Arial", 10), Brushes.Black, 118, 590);
                G.DrawLine(new Pen(Color.Black), 1430, 600, 1420, 595);
                G.DrawLine(new Pen(Color.Black), 1430, 600, 1420, 605);
                G.DrawLine(new Pen(Color.Black), 130, 80, 125, 90);
                G.DrawLine(new Pen(Color.Black), 130, 80, 135, 90);
            }
            else
            {
                for (int i = 0; i < shapes.Count; i++)
                {
                    if (shapes[i].IsPressed) { anyPressed = true; }
                }
                if (shapes.Count >= 4 && !anyPressed)
                {
                    for (int i = 0; i < shapes.Count - 1; i++)
                    {
                        shapes[i].Draw(G);
                    }
                    if (shapes[shapes.Count - 1].IsConnected)
                    {
                        shapes[shapes.Count - 1].Draw(G);
                    }
                }
                else
                {
                    foreach (Shape shape in shapes)
                    {
                        shape.Draw(G);
                    }
                }
            }
        }

    
        private void drawHull(Graphics e)
        {
            switch(currentAlgorithm) 
            {
                case AlgorithmType.ByDefenition:
                    drawHullByDefinition(e);
                    break;
                case AlgorithmType.Jarvis:
                    drawHullJarvis(e);
                    break;
                case AlgorithmType.ComparisonTable:
                    drawHullComparisonTable(e);
                    break;
                case AlgorithmType.JarvisTable:
                    drawHullJarvisTable(e);
                    break;
            }
        }
        private void drawHullByDefinition(Graphics e)
        {

            if (shapes.Count >= 3)
            {
                foreach (Shape shape in shapes)
                {
                    shape.IsConnected = false;
                }
                for (int i = 0; i <= shapes.Count - 1; i++)
                {
                    
                    for (int j = i + 1; j <= shapes.Count - 1; j++)
                    {
                        
                        int down = 0;
                        int up = 0;
                        float k = 0;
                        float b = 0;
      
                        if (shapes[i].X != shapes[j].X)
                        {
                            k = (float)(shapes[i].Y - shapes[j].Y) / (shapes[i].X - shapes[j].X);
                            b = shapes[i].Y - k * shapes[i].X;

                            for (int p = 0; p <= shapes.Count - 1; p++)
                            {
                                if (p == i || p == j) { continue; }
                                else if (k * shapes[p].X + b > shapes[p].Y) { up += 1; }
                                else if (k * shapes[p].X + b < shapes[p].Y) { down += 1; }
                            }
                            if (up == 0 || down == 0)
                            {
                                e.DrawLine(new Pen(Color.Red), (float)shapes[i].X, shapes[i].Y, shapes[j].X, shapes[j].Y);
                                shapes[j].IsConnected = true;
                                shapes[i].IsConnected = true;
                            }
                            

                        }
                        else
                        {
                            for (int p = 0; p <= shapes.Count - 1; p++)
                            {
                                if (p == i || p == j) { continue; }
                                else if (shapes[p].X > shapes[i].X) { up += 1; }
                                else if (shapes[p].X < shapes[i].X) { down += 1; }
                            }
                            if (up == 0 || down == 0)
                            {
                                e.DrawLine(new Pen(Color.Red), (float)shapes[i].X, shapes[i].Y, shapes[j].X, shapes[j].Y);
                                shapes[j].IsConnected = true;
                                shapes[i].IsConnected = true;
                            }
                           

                        }
                    }

                }
            }
        }
        private void drawHullComparisonTable(Graphics G)
        {
            if (!alreadyCalculated)
            {
                alreadyCalculated = true;
                Graphics g = Graphics.FromImage(new Bitmap(600, 600));
                List<Shape> shapesSave = shapes;
                Random rnd = new Random();
                Stopwatch sw = new Stopwatch();

                for (int i = 50; i <= 500; i += 50)
                {
                    shapes = new List<Shape>();
                    for (int j = 0; j < i; j++)
                    {
                        shapes.Add(new Circle(rnd.Next(0, 500), rnd.Next(0, 500)));
                    }
                    sw.Restart();
                    sw.Start();
                    drawHullByDefinition(g);
                    sw.Stop();
                    byDefenitionTime[(i - 50) / 50] = (int)sw.ElapsedMilliseconds;
                    sw.Restart();
                    drawHullJarvis(g);
                    sw.Stop();
                    jarvisTime[(i - 50) / 50] = (int)sw.ElapsedMilliseconds;

                }
                shapes = shapesSave;
            }
        }
        private void drawHullJarvisTable(Graphics G)
        {
            if (!alreadyCalculatedJarvis)
            {
                alreadyCalculatedJarvis = true;
                Graphics g = Graphics.FromImage(new Bitmap(600, 600));
                List<Shape> shapesSave = shapes;
                Random rnd = new Random();
                Stopwatch sw = new Stopwatch();
                for (int i = 50; i <= 5000; i += 50)
                {
                    shapes = new List<Shape>();
                    for (int j = 0; j < i; j++)
                    {
                        shapes.Add(new Circle(rnd.Next(0, 500), rnd.Next(0, 500)));
                    }
                    sw.Restart();
                    sw.Start();
                    drawHullJarvis(g);
                    sw.Stop();
                    jarvisTime[(i - 50) / 50] = (int)sw.ElapsedMilliseconds;
                }
            }
        }
                    
        private void drawHullJarvis(Graphics G)
        {
            if (shapes.Count >= 3)
            {
                foreach (var s in shapes) s.IsConnected = false;
                Shape certainShape = shapes[0];
                for (int i = 1; i < shapes.Count; i++)
                {
                    if (shapes[i].Y > certainShape.Y)
                    {
                        certainShape = shapes[i];
                    }
                    else if (shapes[i].Y == certainShape.Y)
                    {
                        if (shapes[i].X < certainShape.X)
                        {
                            certainShape = shapes[i];
                        }
                    }
                }
                Shape firstCeratainShape = certainShape;
                Shape nextDot = shapes[0];
                Shape previous = new Circle(certainShape.X - 10, certainShape.Y);
                do
                {
                    double cos = -2;
                    for (int i = 0; i < shapes.Count; i++)
                    {
                        if (shapes[i] == certainShape) { continue; }
                        if (shapes[i].IsConnected && shapes[i] != firstCeratainShape) { continue; }
                        int dx = shapes[i].X - certainShape.X;
                        int dy = shapes[i].Y - certainShape.Y;
                        Shape imaginaryShape = new Circle(2 * certainShape.X - previous.X, 2 * certainShape.Y - previous.Y);
                        double tempCos =
                        ((certainShape.X - imaginaryShape.X) * (certainShape.X - shapes[i].X) +(certainShape.Y - imaginaryShape.Y) * (certainShape.Y - shapes[i].Y)) /(Math.Sqrt(dx * dx + dy * dy) *Math.Sqrt((certainShape.X - imaginaryShape.X) * (certainShape.X - imaginaryShape.X) +(certainShape.Y - imaginaryShape.Y) * (certainShape.Y - imaginaryShape.Y)));
                        if (tempCos > cos)
                        {
                            cos = tempCos;
                            nextDot = shapes[i];
                        }
                    }
                    nextDot.IsConnected = true;
                    certainShape.IsConnected = true;
                    G.DrawLine(new Pen(Color.Red), certainShape.X, certainShape.Y, nextDot.X, nextDot.Y);
                    previous = certainShape;
                    certainShape = nextDot;
                    Console.WriteLine("1");


                } while (certainShape != firstCeratainShape);
            }
        }
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if(currentAlgorithm == AlgorithmType.ComparisonTable) { return; }
            if (e.Button == MouseButtons.Left) // добавление
            {
                lastX = e.X;
                lastY = e.Y;

                bool flag = false;
                foreach (Shape shape in shapes)
                {
                    if (shape.IsInside(e.X, e.Y))
                    {
                        shape.IsPressed = true;
                        flag = true;
                    }
                }
                if (!flag)
                {
                    if (shapes.Count >= 3)
                    {
                        Shape temp = CreateShape(e.X, e.Y);
                        shapes.Add(temp);
                        Refresh();
                        if (!temp.IsConnected)
                        {
                            shapes.Remove(temp);
                            movingHull = true;
                        }
                    }
                    else
                    {
                        shapes.Add(CreateShape(e.X, e.Y));
                        Refresh();
                    }
                }
            }
            else if (e.Button == MouseButtons.Right) // удаление 
            {

                for (int i = shapes.Count - 1; i >= 0; i--)
                {
                    if (shapes[i].IsInside(e.X, e.Y))
                    {
                        shapes.RemoveAt(i);
                        Refresh();
                        break;
                    }

                }
            }
            
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if(currentAlgorithm == AlgorithmType.ComparisonTable) { return; }
            movingHull = false;
            foreach (Shape shape in shapes)
            {
                shape.IsPressed = false;
            }
            if (shapes.Count >= 4)
            {
                for (int i = shapes.Count - 1; i >= 0; i--)
                {
                    if (!shapes[i].IsConnected) { shapes.RemoveAt(i); Refresh(); }
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void byDefenitionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentAlgorithm = AlgorithmType.ByDefenition;
        }

        private void jarvisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentAlgorithm = AlgorithmType.Jarvis;
        }

        private void comparisonTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentAlgorithm = AlgorithmType.ComparisonTable;
        }

        private void jarvisTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            currentAlgorithm = AlgorithmType.JarvisTable;
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            Refresh();
            int dX = e.X - lastX;
            int dY = e.Y - lastY;
            if (e.Button == MouseButtons.Left)
            {
                foreach (Shape shape in shapes)
                {
                    if (shape.IsPressed == false && movingHull == false) { continue; }
                    shape.X += dX;
                    shape.Y += dY;
                }
                lastX = e.X;
                lastY = e.Y;
                Refresh();
            }
        }
    }
}