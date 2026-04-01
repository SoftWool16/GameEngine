using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace GameEngine
{
    internal class Printer
    {
    }
    internal class PaintLayer
    {
        private int chunkSize;
        private int[][] chunkСhange;
        private Bitmap lay;
        public PaintLayer(int chunkSize)
        {
            this.chunkSize = chunkSize;

        }
    }
    internal class PaintObject
    {
        static string template = @"D:\projects\VisualStudio\GameEngine\GameEngine\img\template.png";
        TextureBrush Texture;
        PaintObject(string name)
        {
            Texture = new TextureBrush(Image.FromFile(is_texture_exist(@"GameEngine\img\" + name + ".png")));
        }
        public static string is_texture_exist(string path_)
        {
            path_ =  System.IO.Path.Combine(Application.StartupPath.Replace(@"GameEngine\bin\Debug", ""), path_);
            if(!File.Exists(path_))
            {
                File.Copy(template, path_, true);
            }
            return path_;
        }
        void Drow()
        {

        }
    }

}
