using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace shape1
{
    public partial class Form1 : Form
    {
        private enum ShapeKind
        {
            Rectangle,
            Ellipse,
            Line,
            Pie,
            Polygon,
            Triangle
        }

        private class DrawnShape
        {
            public ShapeKind Kind { get; set; }
            public List<Point> Points { get; set; } = new List<Point>();
            public Color FillColor { get; set; }
            public Color BorderColor { get; set; }
        }

        private MenuStrip menuStrip1 = null!;
        private ToolStripMenuItem shapeMenu = null!;
        private StatusStrip statusStrip1 = null!;
        private ToolStripStatusLabel statusLabel = null!;

        private ShapeKind selectedShape = ShapeKind.Ellipse;
        private List<Point> points = new List<Point>();
        private List<DrawnShape> shapes = new List<DrawnShape>();

        private readonly Color[] paletteFill =
        {
            Color.FromArgb(170, 215, 240), // Цэнхэр
            Color.FromArgb(255, 190, 185), // Ягаан улаавтар
            Color.FromArgb(255, 232, 150), // Шаргал
            Color.FromArgb(175, 235, 190), // Ногоовтор
            Color.FromArgb(195, 185, 250)  // Нил ягаан
        };
        private int colorIndex = 0;

        public Form1()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.BackColor = Color.White;
            this.Text = "Цэгүүдийг шугамаар холбох";
            this.Size = new Size(880, 580);
            this.KeyPreview = true;

            BuildMenuAndStatus();

            this.MouseDown += Form1_MouseDown;
            this.KeyDown += Form1_KeyDown;
            UpdateStatus();
        }

        private void BuildMenuAndStatus()
        {
            menuStrip1 = new MenuStrip();
            shapeMenu = new ToolStripMenuItem("Дүрсүүд");

            shapeMenu.DropDownItems.Add(new ToolStripMenuItem("Шинэ дүрс (Enter)", null, (s, e) => CommitCurrentShape()));
            shapeMenu.DropDownItems.Add(new ToolStripMenuItem("Сүүлийн цэг буцаах", null, (s, e) => UndoLastPoint()));
            shapeMenu.DropDownItems.Add(new ToolStripMenuItem("Цэвэрлэх", null, (s, e) => ClearAll()));
            shapeMenu.DropDownItems.Add(new ToolStripSeparator());

            AddShapeMenuItem("Тэгш өнцөгт", ShapeKind.Rectangle);
            AddShapeMenuItem("Дугуй / Зууван", ShapeKind.Ellipse);
            AddShapeMenuItem("Шулуун", ShapeKind.Line);
            AddShapeMenuItem("Pie", ShapeKind.Pie);
            AddShapeMenuItem("Гурвалжин", ShapeKind.Triangle);
            AddShapeMenuItem("Polygon (Олон өнцөгт)", ShapeKind.Polygon);

            menuStrip1.Items.Add(shapeMenu);
            this.MainMenuStrip = menuStrip1;
            this.Controls.Add(menuStrip1);

            statusStrip1 = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            statusStrip1.Items.Add(statusLabel);
            this.Controls.Add(statusStrip1);
        }

        private void AddShapeMenuItem(string title, ShapeKind kind)
        {
            var item = new ToolStripMenuItem(title, null, (s, e) =>
            {
                CommitCurrentShape();
                selectedShape = kind;
                points.Clear();
                UpdateStatus();
                this.Invalidate();
            });
            shapeMenu.DropDownItems.Add(item);
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CommitCurrentShape();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                points.Clear();
                UpdateStatus();
                this.Invalidate();
            }
        }

        private void Form1_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Y < menuStrip1.Height)
                return;

            if (e.Button == MouseButtons.Right)
            {
                CommitCurrentShape();
                return;
            }

            if (e.Button == MouseButtons.Left)
            {
                points.Add(e.Location);

                // 2 цэгээр зурагддаг дүрсүүд
                if ((selectedShape == ShapeKind.Rectangle ||
                     selectedShape == ShapeKind.Ellipse ||
                     selectedShape == ShapeKind.Line ||
                     selectedShape == ShapeKind.Pie) && points.Count >= 2)
                {
                    CommitCurrentShape();
                    return;
                }

                // Гурвалжин — 3 цэгээр зурагдана
                if (selectedShape == ShapeKind.Triangle && points.Count >= 3)
                {
                    CommitCurrentShape();
                    return;
                }

                UpdateStatus();
                this.Invalidate();
            }
        }

        private void UndoLastPoint()
        {
            if (points.Count > 0)
            {
                points.RemoveAt(points.Count - 1);
                UpdateStatus();
                this.Invalidate();
            }
        }

        private void CommitCurrentShape()
        {
            if (CanDrawShape(selectedShape, points))
            {
                Color fill = paletteFill[colorIndex % paletteFill.Length];
                Color border = ControlPaint.Dark(fill, 0.35f);
                colorIndex++;

                shapes.Add(new DrawnShape
                {
                    Kind = selectedShape,
                    Points = new List<Point>(points),
                    FillColor = fill,
                    BorderColor = border
                });
            }

            points.Clear();
            UpdateStatus();
            this.Invalidate();
        }

        private void ClearAll()
        {
            shapes.Clear();
            points.Clear();
            colorIndex = 0;
            UpdateStatus();
            this.Invalidate();
        }

        private bool CanDrawShape(ShapeKind kind, List<Point> pts)
        {
            return kind switch
            {
                ShapeKind.Line => pts.Count >= 2,
                ShapeKind.Polygon => pts.Count >= 3,
                ShapeKind.Triangle => pts.Count >= 3,
                _ => pts.Count >= 2
            };
        }

        private void DrawSingleShape(Graphics g, ShapeKind kind, List<Point> pts, Color fillColor, Color borderColor)
        {
            if (!CanDrawShape(kind, pts))
                return;

            using Pen pen = new Pen(borderColor, 2.5f);
            using Brush brush = new SolidBrush(fillColor);

            int x = Math.Min(pts[0].X, pts[pts.Count - 1].X);
            int y = Math.Min(pts[0].Y, pts[pts.Count - 1].Y);
            int width = Math.Abs(pts[pts.Count - 1].X - pts[0].X);
            int height = Math.Abs(pts[pts.Count - 1].Y - pts[0].Y);

            if (width < 15) width = 120;
            if (height < 15) height = 90;

            switch (kind)
            {
                case ShapeKind.Rectangle:
                    g.FillRectangle(brush, x, y, width, height);
                    g.DrawRectangle(pen, x, y, width, height);
                    break;

                case ShapeKind.Ellipse:
                    g.FillEllipse(brush, x, y, width, height);
                    g.DrawEllipse(pen, x, y, width, height);
                    break;

                case ShapeKind.Line:
                    g.DrawLine(pen, pts[0], pts[pts.Count - 1]);
                    break;

                case ShapeKind.Pie:
                    g.FillPie(brush, x, y, width, height, 0, 270);
                    g.DrawPie(pen, x, y, width, height, 0, 270);
                    break;

                case ShapeKind.Polygon:
                    Point[] polyPts = pts.ToArray();
                    g.FillPolygon(brush, polyPts);
                    g.DrawPolygon(pen, polyPts);
                    break;

                case ShapeKind.Triangle:
                    Point[] triPts = new Point[] { pts[0], pts[1], pts[2] };
                    g.FillPolygon(brush, triPts);
                    g.DrawPolygon(pen, triPts);
                    break;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Бэхлэгдсэн бүх дүрсүүд
            foreach (var shape in shapes)
            {
                DrawSingleShape(e.Graphics, shape.Kind, shape.Points, shape.FillColor, shape.BorderColor);
            }

            // Одоо зурж буй олон өнцөгтийн шугамууд
            if (points.Count >= 2 && selectedShape == ShapeKind.Polygon)
            {
                using Pen previewPen = new Pen(Color.FromArgb(80, 80, 150), 2);
                for (int i = 0; i < points.Count - 1; i++)
                {
                    e.Graphics.DrawLine(previewPen, points[i], points[i + 1]);
                }

                if (points.Count >= 3)
                {
                    DrawSingleShape(
                        e.Graphics,
                        ShapeKind.Polygon,
                        points,
                        Color.FromArgb(110, 180, 210, 235),
                        Color.FromArgb(80, 80, 150));
                }
            }

            // Бүх var shape in shapes болгов
            foreach (var shape in shapes)
            {
                foreach (Point pt in shape.Points)
                {
                    e.Graphics.FillEllipse(Brushes.Red, pt.X - 4, pt.Y - 4, 8, 8);
                }
            }

            foreach (Point pt in points)
            {
                e.Graphics.FillEllipse(Brushes.Red, pt.X - 4, pt.Y - 4, 8, 8);
            }
        }

        private void UpdateStatus()
        {
            int totalPoints = points.Count;
            foreach (var s in shapes)
                totalPoints += s.Points.Count;

            statusLabel.Text =
                $"Дүрс: {selectedShape} | Нийт дүрс: {shapes.Count} | Цэгийн тоо: {totalPoints} " +
                $"(Тэгш өнцөгт/Дугуй/Шулуун/Pie: 2 цэг | Гурвалжин: 3 цэг | Polygon: баруун товч эсвэл Enter)";
        }
    }
}
