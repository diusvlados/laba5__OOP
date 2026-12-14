
using System.Drawing;
using System.Windows.Forms;
using laba5__OOP_me;

namespace laba5__OOP_me
{
    class Square : Figure
    {
        private int sideLength;

        public Square(Form form, int x, int y, int sideLength)
            : base(form, x, y)
        {
            this.sideLength = sideLength;
        }

        private void Draw(Pen pen)
        {
            using (Graphics g = form.CreateGraphics())
            {
                g.DrawRectangle(pen,
                    centerX - sideLength / 2,
                    centerY - sideLength / 2,
                    sideLength,
                    sideLength);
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
