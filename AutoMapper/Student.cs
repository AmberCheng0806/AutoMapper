using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper
{
    internal class Student
    {
        public int name { get; set; }
        public string address { get; set; }

        public List<string> strings { get; set; }

        public TypeEnum type { get; set; }

        public Score score { get; set; }

        public List<Score> scores { get; set; }

        public string[] notes { get; set; }
    }
}
