
using System;
using System.Drawing;
using System.Windows.Forms;

namespace laba5__OOP_me
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Text = "Геометричні фігури";
            ClientSize = new Size(460, 300);
            BackColor = Color.FromArgb(240, 244, 248);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Arial", 10);

            Label title = new Label();
            title.Text = "Геометричні фігури";
            title.Font = new Font("Arial", 18, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(30, 41, 59);
            title.SetBounds(10, 10, 440, 40);
            title.TextAlign = ContentAlignment.MiddleCenter;

            Button circleButton = new Button();
            circleButton.Text = "Коло";
            circleButton.SetBounds(10, 60, 140, 40);
            circleButton.BackColor = Color.FromArgb(52, 120, 246);
            circleButton.Click += CircleClick;

            Button squareButton = new Button();
            squareButton.Text = "Квадрат";
            squareButton.SetBounds(160, 60, 140, 40);
            squareButton.BackColor = Color.FromArgb(22, 163, 74);
            squareButton.Click += SquareClick;

            Button rhombButton = new Button();
            rhombButton.Text = "Ромб";
            rhombButton.SetBounds(310, 60, 140, 40);
            rhombButton.BackColor = Color.FromArgb(147, 51, 234);
            rhombButton.Click += RhombClick;

            Button[] buttons =
            {
                circleButton, squareButton, rhombButton
            };

            foreach (Button button in buttons)
            {
                button.ForeColor = Color.White;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.Font = new Font("Arial", 11, FontStyle.Bold);
                button.Cursor = Cursors.Hand;

                Controls.Add(button);
            }

            Label info = new Label();
            info.Text = "Оберіть фігуру для переміщення праворуч";
            info.ForeColor = Color.Gray;
            info.SetBounds(10, 260, 440, 30);
            info.TextAlign = ContentAlignment.MiddleCenter;

            Controls.Add(title);
            Controls.Add(info);
        }

        private void CircleClick(object? sender, EventArgs e)
        {
            Figure figure = new Circle(this, 80, 180, 40);
            figure.MoveRight();
        }

        private void SquareClick(object? sender, EventArgs e)
        {
            Figure figure = new Square(this, 80, 180, 80);
            figure.MoveRight();
        }

        private void RhombClick(object? sender, EventArgs e)
        {
            Figure figure = new Rhomb(this, 80, 180, 120, 100);
            figure.MoveRight();
        }
    }
}
