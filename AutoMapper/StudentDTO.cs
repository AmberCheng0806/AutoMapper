using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper
{
    internal class StudentDTO
    {
        public string userName { get; set; }
        public string userAddress { get; set; }

        public List<string> strings { get; set; }

        public int type { get; set; }

        public ScoreDTO score { get; set; }

        public List<ScoreDTO> scores { get; set; }

        public int[] notes { get; set; }
    }
}
