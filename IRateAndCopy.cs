using System;
using System.Collections.Generic;
using System.Text;

namespace GroupProject1
{
    internal interface IRateAndCopy
    {
        double Rating { get; }
        object DeepCopy();

    }
}
