using System;
using System.Collections.Generic;
using System.Text;
using Terminal.Gui.ViewBase;

namespace LlamaSharpTest
{
    internal class RawOutputView : View
    {
        public StringBuilder sb = new StringBuilder();

        protected override bool OnDrawingText()
        {
            App?.Driver?.AddStr("Hello");
            return true;
        }
    }
}
