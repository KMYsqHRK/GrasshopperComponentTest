using System;
using System.Drawing;
using Grasshopper.Kernel;

namespace MyGrasshopperLibrary.Info
{
    public class MyGrasshopperLibraryInfo : GH_AssemblyInfo
    {
        public override string Name
        {
            get
            {
                return "MyGrasshopperLibrary";
            }
        }

        public override Bitmap Icon
        {
            get
            {
                // プラグイン全体のアイコン（24x24ピクセル）
                Bitmap icon = new Bitmap(24, 24);
                using (Graphics g = Graphics.FromImage(icon))
                {
                    g.Clear(Color.LightBlue);
                    g.DrawRectangle(Pens.DarkBlue, 0, 0, 23, 23);
                    g.DrawString("ML", new Font("Arial", 9, FontStyle.Bold),
                                Brushes.White, new PointF(4, 6));
                }
                return icon;
            }
        }

        public override string Description
        {
            get
            {
                return "私のカスタムGrasshopperライブラリ - 基本的な数学演算コンポーネント";
            }
        }

        public override Guid Id
        {
            get
            {
                // プラグイン全体の一意のID（必ず変更してください）
                return new Guid("3b01aff0-8289-489e-b027-4b73d31608e4");
            }
        }

        public override string AuthorName
        {
            get
            {
                return "あなたの名前";
            }
        }

        public override string AuthorContact
        {
            get
            {
                return "your.email@example.com";
            }
        }

        public override string Version
        {
            get
            {
                return "1.0.0";
            }
        }
    }
}