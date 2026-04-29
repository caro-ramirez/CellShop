using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE_H
{
    public interface IMenuTranslationUIObserver : IMenuTranslationObserver
    {
        void UpdateMenuItems(List<string> menuItems);

    }
}
