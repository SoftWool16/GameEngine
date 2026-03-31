using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameEngine
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            InputOutputTextbox mouseConsole = new InputOutputTextbox();
            mouseConsole.Connect(richTextBox1);

            MouseInput mouseInput = new MouseInput();
            mouseInput.debug = true;
            mouseInput.ConnectEvents(this);
            mouseInput.ConnectStream(mouseConsole);


            using (TextureBrush brush = new TextureBrush(Image.FromFile(path(@"GameEngine\img\GreyCoralls.png"))))
            {
                Bitmap bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.FillRectangle(brush, 0, 0, bmp.Width, bmp.Height);
                }
                pictureBox1.Image = bmp;
            }

        }

        public static string path(string path_)
        {
            return System.IO.Path.Combine(Application.StartupPath.Replace(@"GameEngine\bin\Debug", ""), path_);
        }
    }
    public class InputOutputTextbox : InputOutputStream
    {
        RichTextBox console;
        string InputOutputStream.ReadLine()
        {
            if (console.Lines.Length == 0)
                return string.Empty;

            return console.Lines[console.Lines.Length - 1];
        }
        void InputOutputStream.WriteLine(string line)
        {
            console.AppendText(line + Environment.NewLine);
        }
        public void Connect(RichTextBox consoleTextBox)
        {
            console = consoleTextBox;
            console.BackColor = Color.Black;
            console.ForeColor = Color.LimeGreen;
            console.Font = new Font("Consolas", 10);
            console.ScrollBars = RichTextBoxScrollBars.Vertical;
        }
    }
}
