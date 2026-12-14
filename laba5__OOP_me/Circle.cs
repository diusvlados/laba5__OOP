
using System.Drawing;
using System.Windows.Forms;
using laba5__OOP_me;

namespace laba5__OOP_me
{
    class Circle : Figure
    {
        private int radius;

        public Circle(Form form, int x, int y, int radius)
            : base(form, x, y)
        {
            this.radius = radius;
        }

        private void Draw(Pen pen)
        {
            using (Graphics g = form.CreateGraphics())
            {
                g.DrawEllipse(pen,
                    centerX - radius,
                    centerY - radius,
                    radius * 2,
                    radius * 2);
            }
        }

        public override void DrawBlack()
        {
            Draw(Pens.Black);
        }

        public override void HideDrawingBackGround()
        {
            using (Pen pen = new Pen(form.BackColor))
            {
                Draw(pen);
            }
        }
    }
}
