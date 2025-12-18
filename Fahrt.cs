using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fahrtenbuch
{
    public class Fahrt
    {
        public int FahrtenID {  get; set; }
        public int MitID { get; set; }
        public string Kennzeichnen { get; set; }
        public DateTime Datim {  get; set; }
        public int kmStart { get; set; }
        public int kmEnd { get; set; }
        public bool diesntlich {  get; set; }
    }
}
