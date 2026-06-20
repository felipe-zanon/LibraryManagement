using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.Controllers
{
    internal interface IBaseController
    {
        void viewItems();
        void addItems();
        void deleteItems();
    }
}
