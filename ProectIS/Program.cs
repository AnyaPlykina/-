using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ProectIS
{
    [ExcludeFromCodeCoverage]
    public class Program
    {
        static void Main()
        {
            Factory factory = new Factory();
            new Menu(factory).Run();

        }
    }
}
