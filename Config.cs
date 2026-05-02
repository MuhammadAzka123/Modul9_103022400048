using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Modul9_103022400048
{
    internal class Config
    {
        public string lang { get; set; }
        public Transfer transfer { get; set; }
        public List<string>  methods { get; set; }
        public Confirmation confirmation { get; set; }
        public Config() { }
        public Config(string lang, transfer, methods, confirmation)
        {
            this.lang = lang;
            this.transfer = transfer;
            this.methods = methods;
            this.confirmation = confirmation;
        }
    }
}
