using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CCRT_MNG
{
    public class Globals
    {
             
        public static string EXEPATH = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        
        public bool SomeProperty { get; set; }

        private Globals _Instance;
        public Globals Instance
        {
            get
            {
                if (_Instance == null)
                    _Instance = new Globals();
                return _Instance;
            }
        }

        public Globals()
        {
        }

    }
}
