using System;
using System.Collections.Generic;
using System.Text;

namespace NetSystemReflectionApp
{
    internal class AgeValidationAttribute : Attribute
    {
        public int LowBound { get; }
        public int HighBound { get; }
        public AgeValidationAttribute() : this(1, 100) { }
        public AgeValidationAttribute(int lowBound) : this(lowBound, 100) { }
        public AgeValidationAttribute(int lowBound, int highBound)
        {
            LowBound = lowBound;
            HighBound = highBound;
        }
    }
}
