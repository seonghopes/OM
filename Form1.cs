using System.Drawing;

namespace OM
{
    public partial class Form1 : Form
    {

        private int dsize = 18;
        private int nsize = 20;
        private int wsize = 8;
        private Pen pen;
        private Brush wBrush, bBrush;
        private bool turn = false;
        enum STONE { none, black, white };
        STONE[,] stone = new STONE[19, 19];

        public Form1()
        {
            InitializeComponent();
            pen = new Pen(Color.Black);
            wBrush = new SolidBrush(Color.White);
            bBrush = new SolidBrush(Color.Black);
        }

        protected override void OnPaint(PaintEventArgs e) { drawStone(); }

        private void drawStone()
        {
            Graphics g = panel1.CreateGraphics();
            for (int x = 0; x < 19; x++)
                g.DrawLine(pen, 10, 10 + x * nsize, 370, 10 + x * nsize);
            for (int x = 0; x < 19; x++)
                g.DrawLine(pen, 10 + x * nsize, 10, 10 + x * nsize, 10 + 18 * nsize);
            drawW(g);
        }
        private void drawW(Graphics g)
        {
            for (int x = 3; x <= 15; x += 6)
                for (int y = 3; y <= 15; y += 6)
                {
                    Rectangle r = new Rectangle(10 + nsize * x - wsize / 2, 10 + nsize * y - wsize / 2, wsize, wsize);

                    g.FillEllipse(bBrush, r);
                }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            int x, y;
            x = e.X / nsize; y = e.Y / nsize;
            if (x < 0 || x >= 19 || y < 0 || y >= 19) return;
            drawD(x, y);
        }

        private void drawD(int x, int y)
        {

            Graphics g = panel1.CreateGraphics();

            if (stone[x, y] == STONE.black || stone[x, y] == STONE.white)
                return;

            Rectangle r = new Rectangle(10 + nsize * x - dsize / 2, 10 + nsize * y - dsize / 2, dsize, dsize);

            if (turn == false)
            {
                g.FillEllipse(bBrush, r);
                stone[x, y] = STONE.black;
            }
            else
            {
                g.FillEllipse(wBrush, r);
                stone[x, y] = STONE.white;
            }

            turn = !turn;
            checkOmok(x, y);

        }

        private void checkOmok(int x, int y)
        {
            if (checkLR(x, y) >= 5)
                MessageBox.Show(stone[x, y] + " wins");
            //if (checkUD(x, y) >= 5)
            //    MessageBox.Show(stone[x, y] + " wins");
            //if (checkSLASH(x, y) >= 5)
            //    MessageBox.Show(stone[x, y] + " wins");
            //if (checkBACKSLASH(x, y) >= 5)
            //    MessageBox.Show(stone[x, y] + " wins");
        }

        private int checkLR(int x, int y)
        {
            int cnt = 1;
            for (int i = 1; i < 5; i++)
                if (x + i <= 18 && stone[x + i, y] == stone[x, y])
                    cnt++;
                else
                    break;
            for (int i = 1; i < 5; i++)
                if (x - i >= 0 && stone[x - i, y] == stone[x, y])
                    cnt++;
                else
                    break;
            return cnt;
        }

    }

}
