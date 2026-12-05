using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProectIS
{
    public class ItemMenu
    {
        public int Id {  get; set; }
        public string Description { get; set; }
        public Action Function { get; set; }
        public ItemMenu(int id, string description, Action func)
        {
            Id = id;
            Description = description;
            Function = func;
        }
    }
}
