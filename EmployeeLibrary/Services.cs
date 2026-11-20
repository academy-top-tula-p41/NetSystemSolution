using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeLibrary
{
    public static class Services
    {
        public static ulong GaussAmount(int topBound)
        {
            ulong result = 0;
            for (int i = 1; i < topBound; i++)
                result += (ulong)i;
            return result;
        }
    }
}
