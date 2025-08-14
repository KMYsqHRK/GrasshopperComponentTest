using System;
using System.Drawing;
using Grasshopper.Kernel;

namespace MyGrasshopperLibrary.Components
{
    public class SimpleAddComponent : GH_Component
    {
        /// <summary>
        /// コンポーネントのコンストラクタ
        /// </summary>
        public SimpleAddComponent()
          : base("Simple Add", "SAdd",
              "2つの数値を足し算します",
              "Math", "Operators")
        {
        }

        /// <summary>
        /// コンポーネントの一意のID（必ず変更してください）
        /// </summary>
        public override Guid ComponentGuid
        {
            get { return new Guid("7a3ff86c-a219-4ebb-aa9c-983314e93ef0"); }
        }

        /// <summary>
        /// コンポーネントのアイコン
        /// </summary>
        protected override Bitmap Icon
        {
            get
            {
                // 24x24ピクセルのアイコンを作成
                Bitmap icon = new Bitmap(24, 24);
                using (Graphics g = Graphics.FromImage(icon))
                {
                    g.Clear(Color.White);
                    g.DrawRectangle(Pens.Black, 0, 0, 23, 23);
                    g.DrawString("+", new Font("Arial", 14, FontStyle.Bold),
                                Brushes.Black, new PointF(7, 3));
                }
                return icon;
            }
        }

        /// <summary>
        /// 入力パラメータの登録
        /// </summary>
        protected override void RegisterInputParams(GH_Component.GH_InputParamManager pManager)
        {
            pManager.AddNumberParameter("Number A", "A", "最初の数値", GH_ParamAccess.item, 0.0);
            pManager.AddNumberParameter("Number B", "B", "2番目の数値", GH_ParamAccess.item, 0.0);
        }

        /// <summary>
        /// 出力パラメータの登録
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddNumberParameter("Result", "R", "足し算の結果", GH_ParamAccess.item);
        }

        /// <summary>
        /// メインの計算処理
        /// </summary>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            // 入力値を取得
            double numberA = 0.0;
            double numberB = 0.0;

            if (!DA.GetData(0, ref numberA)) return;
            if (!DA.GetData(1, ref numberB)) return;

            // 計算実行
            double result = numberA + numberB;

            // 結果を出力
            DA.SetData(0, result);
        }
    }
}