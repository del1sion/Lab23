using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab23
{
    public partial class Form1 : Form
    {
        float R = 5;
        float x0 = 0;
        float y0 = 0;
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.Paint += Form1_Paint;   // ВАЖНО
        }
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            Pen axisPen = new Pen(Color.Black, 2);
            Pen curvePen = new Pen(Color.Red, 2);

            int centerX = this.ClientSize.Width / 2;
            int centerY = this.ClientSize.Height / 2;

            // оси
            g.DrawLine(axisPen, 0, centerY, this.ClientSize.Width, centerY);
            g.DrawLine(axisPen, centerX, 0, centerX, this.ClientSize.Height);

            float scale = 10f;

            bool first = true;
            PointF prev = new PointF();

            for (float t = 0; t <= 20; t += 0.05f)
            {
                // Вариант 23:
                float x = x0 + R * t * (float)Math.Cos(t);
                float y = y0 + R * t * (float)Math.Sin(t);

                float drawX = centerX + x * scale;
                float drawY = centerY - y * scale;

                PointF p = new PointF(drawX, drawY);

                if (!first) g.DrawLine(curvePen, prev, p);
                prev = p;
                first = false;
            }
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            R = float.Parse(txtR.Text);
            x0 = float.Parse(txtX0.Text);
            y0 = float.Parse(txtY0.Text);

            this.Invalidate();
        }
    }
}
