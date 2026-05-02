using System;
using System.Collections.Generic;
using System.Text;

namespace Modul9_103022400048
{
    internal class Confirmation
    {
        public string id { get; set; }
        private string en { get; set; }
        public Confirmation() { }

        public Confirmation(string id, string en)
        {
            this.id = id;
            this.en = en;
        }
    }
}
