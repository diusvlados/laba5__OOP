
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace laba5__OOP_me
{
    abstract class Figure
    {
        protected int centerX;
        protected int centerY;
        protected Form form;

        public Figure(Form form, int x, int y)
        {
            this.form = form;
            centerX = x;
            centerY = y;
        }

        public abstract void DrawBlack();

        public abstract void HideDrawingBackGround();

        public void MoveRight()
        {
            for (int i = 0; i < 50; i++)
            {
                DrawBlack();
                Thread.Sleep(100);
                HideDrawingBackGround();

                centerX += 5;
            }
        }
    }
}
