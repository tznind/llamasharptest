using System.Collections.Generic;
using System.Text;
using Terminal.Gui.Drawing;
using Terminal.Gui.Editor.Rendering;
using Terminal.Gui.ViewBase;

namespace LlamaSharpTest
{

    internal class RawOutputView : View
    {
        private readonly Terminal.Gui.Drawing.Attribute _white = new(Color.White, Color.Black);

        public StringBuilder sb = new StringBuilder();
        protected override bool OnDrawingContent(DrawContext? context)
        {
            SetAttribute(_white);
            ClearViewport();

            Move(0, 0);

            int y = 0;
            int x = 0;


            var render = BuildOutputMap(Math.Max(1, Frame.Width)).TakeLast(Frame.Height).ToArray();

            foreach(var toRender in render)
            {
                AddStr(toRender);
                Move(0, ++y);
            }
            return true;
        }

        private IEnumerable<string> BuildOutputMap(int width)
        {
            foreach (var line in sb.ToString().Split('\n'))
            {
                var segments = WordWrapStrategy.ComputeSegments(line, width, 0);

                foreach (var seg in segments)
                {
                    yield return line.Substring(seg.StartOffset, seg.Length);
                }
            }
        }

        public void Append(string str)
        {
            sb.Append(str);
            SetNeedsDraw();
        }
    }
}
