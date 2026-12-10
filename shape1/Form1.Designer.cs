using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace shape1
{
    public partial class Form1 : Form
    {
        private MenuStrip menuStrip1;
        private ToolStripMenuItem shapeMenu;
        private ToolStripMenuItem rectItem;
        private ToolStripMenuItem ellipseItem;
        private ToolStripMenuItem lineItem;
        private ToolStripMenuItem pieItem;
        private ToolStripMenuItem polygonItem;

        private string selectedShape = "Ellipse";
        private List<Point> points = new List<Point>();

        public Form1()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.BackColor = Color.White;

            menuStrip1 = new MenuStrip();
            shapeMenu = new ToolStripMenuItem("Дүрсүүд");

            rectItem = new ToolStripMenuItem("Тэгш өнцөгт", null, (s, e) => { selectedShape = "Rectangle"; points.Clear(); this.Invalidate(); });
            ellipseItem = new ToolStripMenuItem("Дугуй / Зууван", null, (s, e) => { selectedShape = "Ellipse"; points.Clear(); this.Invalidate(); });
            lineItem = new ToolStripMenuItem("Шулуун", null, (s, e) => { selectedShape = "Line"; points.Clear(); this.Invalidate(); });
            pieItem = new ToolStripMenuItem("Pie", null, (s, e) => { selectedShape = "Pie"; points.Clear(); this.Invalidate(); });
            polygonItem = new ToolStripMenuItem("Polygon", null, (s, e) => { selectedShape = "Polygon"; points.Clear(); this.Invalidate(); });

            shapeMenu.DropDownItems.Add(rectItem);
            shapeMenu.DropDownItems.Add(ellipseItem);
            shapeMenu.DropDownItems.Add(lineItem);
            shapeMenu.DropDownItems.Add(pieItem);
            shapeMenu.DropDownItems.Add(polygonItem);

            menuStrip1.Items.Add(shapeMenu);
            this.MainMenuStrip = menuStrip1;
            this.Controls.Add(menuStrip1);

            this.MouseClick += Form1_MouseClick;
        }

        private void Form1_MouseClick(object? sender, MouseEventArgs e)
        {
            points.Add(e.Location);
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (Pen pen = new Pen(Color.FromArgb(80, 80, 150), 2))
            {
                using (Brush brush = new SolidBrush(Color.FromArgb(180, 200, 220)))
                {
                    if (points.Count >= 2)
                    {
                        int x = Math.Min(points[0].X, points[points.Count - 1].X);
                        int y = Math.Min(points[0].Y, points[points.Count - 1].Y);
                        int width = Math.Abs(points[points.Count - 1].X - points[0].X);
                        int height = Math.Abs(points[points.Count - 1].Y - points[0].Y);

                        if (width < 10) width = 120;
                        if (height < 10) height = 80;

                        switch (selectedShape)
                        {
                            case "Rectangle":
                                e.Graphics.FillRectangle(brush, x, y, width, height);
                                e.Graphics.DrawRectangle(pen, x, y, width, height);
                                break;
                            case "Ellipse":
                                e.Graphics.FillEllipse(brush, x, y, width, height);
                                e.Graphics.DrawEllipse(pen, x, y, width, height);
                                break;
                            case "Line":
                                e.Graphics.DrawLine(pen, points[0], points[points.Count - 1]);
                                break;
                            case "Pie":
                                e.Graphics.FillPie(brush, x, y, width, height, 0, 270);
                                e.Graphics.DrawPie(pen, x, y, width, height, 0, 270);
                                break;
                            case "Polygon":
                                if (points.Count >= 3)
                                {
                                    e.Graphics.FillPolygon(brush, points.ToArray());
                                    e.Graphics.DrawPolygon(pen, points.ToArray());
                                }
                                break;
                        }
                    }

                    foreach (Point pt in points)
                    {
                        e.Graphics.FillEllipse(Brushes.Red, pt.X - 3, pt.Y - 3, 6, 6);
                    }
                }
            }
        }
    }
}