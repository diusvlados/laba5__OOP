
using System.Drawing;
using System.Windows.Forms;
using laba5__OOP_me;

namespace laba5__OOP_me
{
    class Rhomb : Figure
    {
        private int horDiagLen;
        private int vertDiagLen;

        public Rhomb(Form form, int x, int y,
            int horDiagLen, int vertDiagLen)
            : base(form, x, y)
        {
            this.horDiagLen = horDiagLen;
            this.vertDiagLen = vertDiagLen;
        }

        private void Draw(Pen pen)
        {
            Point[] points =
            {
                new Point(centerX, centerY - vertDiagLen / 2),
                new Point(centerX + horDiagLen / 2, centerY),
                new Point(centerX, centerY + vertDiagLen / 2),
                new Point(centerX - horDiagLen / 2, centerY)
            };

            using (Graphics g = form.CreateGraphics())
            {
                g.DrawPolygon(pen, points);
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
