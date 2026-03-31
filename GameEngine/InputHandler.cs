using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameEngine
{

    internal class InputHandler
    {

    }


    interface InputOutputStream
    {
        string ReadLine();
        void WriteLine(string line);
    }


    internal class MouseInput
    {
        public InputOutputStream MouseConsole;
        public bool debug;
        private string Console
        {
            get
            { 
                return MouseConsole.ReadLine();
            }
            set
            { 
                if(debug)
                    MouseConsole.WriteLine(value);
            }
        }
        public void ConnectStream(InputOutputStream mouseIO)
        {
            MouseConsole = mouseIO;
        }
        public void ConnectEvents(Form Window)
        {
            Window.MouseClick +=        this.MouseClick;
            Window.MouseDown +=         this.MouseDown;
            Window.MouseUp +=           this.MouseUp;
            Window.MouseMove +=         this.MouseMove;
            Window.MouseDoubleClick +=  this.MouseDoubleClick;
        }

        //main
        private void  MouseDown(object sender, MouseEventArgs e)
        {
            string button = GetButtonName(e.Button);
            Console = $"MouseDown: {button} ({e.X}, {e.Y})";
        }
        //main
        private void MouseUp(object sender, MouseEventArgs e)
        {
            string button = GetButtonName(e.Button);
            Console = $"MouseUp: {button} ({e.X}, {e.Y})";
        }
        //main
        private void MouseMove(object sender, MouseEventArgs e)
        {
            string button = GetButtonName(e.Button);
            Console = $"MouseMove: {button} ({e.X}, {e.Y})";
        }

        //slave
        private void MouseClick(object sender, MouseEventArgs e)
        {
            string button = GetButtonName(e.Button);
            Console = $"MouseClick: {button}  ({e.X}, {e.Y})";
        }
        //slave
        private void MouseDoubleClick(object sender, MouseEventArgs e)
        {
            string button = GetButtonName(e.Button);
            Console = $"MouseDoubleClick: {button}  ({e.X}, {e.Y})";
        }


        private string GetButtonName(MouseButtons button)
        {
            switch (button)
            {
                case MouseButtons.Left:
                    return "Left";
                case MouseButtons.Right:
                    return "Right";
                case MouseButtons.Middle:
                    return "Middle";
                default:
                    return "-";
            }
        }
    }


}
