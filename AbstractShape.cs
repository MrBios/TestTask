using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Тестовое
{
    internal abstract class AbstractShape
    {
        public string Name;

        public abstract void Draw(Canvas canvas);
    }
}
