using System;
using System.Collections.Generic;
using System.Text;

namespace MineCrap.Components
{
    internal class ByteSizer
    {
        internal static int SizeTo16(uint size) => ((int)((size + 15) / 16) * 16);
    }
}
