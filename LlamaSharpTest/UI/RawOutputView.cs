using System;
using System.Collections.Generic;
using System.Text;
using Terminal.Gui.ViewBase;

namespace LlamaSharpTest
{
    internal class RawOutputView : View
    {
        public StringBuilder sb = new StringBuilder();
        protected override void OnDrawComplete(DrawContext? context)
        {
            base.OnDrawComplete(context);

            App?.Driver?.AddStr("Hello");
        }

        public void Append(string str)
        {
            sb.Append(str);
            SetNeedsDraw();
        }
    }
}
