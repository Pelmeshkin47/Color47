using System.Formats.Nrbf;
using System.Runtime.InteropServices;
namespace Color47
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll")]
        static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        static extern IntPtr SendMessage(
            IntPtr hWnd,
            int Msg,
            IntPtr wParam,
            IntPtr lParam
        );
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        private void TitlePanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();

                SendMessage(
                    this.Handle,
                    WM_NCLBUTTONDOWN,
                    (IntPtr)HTCAPTION,
                    IntPtr.Zero
                );
            }
        }
        public Form1()
        {
            InitializeComponent();
            StartColor();
            
            Rednum.ValueChanged += UpdateColor;
            greennum.ValueChanged += UpdateColor;
            blunum.ValueChanged += UpdateColor;
            TitlePanel.MouseDown += TitlePanel_MouseDown;
            TitlePanel.MouseDown += TitlePanel_MouseDown;
        }
        private void UpdateColor(object sender, EventArgs e)
        {
            int r = (int)Rednum.Value;
            int g = (int)greennum.Value;
            int b = (int)blunum.Value;

            panel1.BackColor = Color.FromArgb(r, g, b);

            label2.Text = $"{r}; {g}; {b}";
            label3.Text = $"#{r:X2}{g:X2}{b:X2}";
        }
        private void StartColor()
        {
            panel1.BackColor = Color.FromArgb(0, 0, 0);
            label2.Text = $"{0}; {0}; {0}";
            label3.Text = $"#{0:X2}{0:X2}{0:X2}";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void button1_Click(object sender, EventArgs e){ this.Close(); }
        private void Rednum_ValueChanged(object sender, EventArgs e){}
    }
}
