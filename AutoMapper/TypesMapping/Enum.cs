using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper.TypesMapping
{
    internal class Enum : ATypeMapping
    {
        public override object Mapping(Type sourceType, Type destiType, object sourceValue)
        {
            object result = System.Enum.Parse(destiType, sourceValue.ToString());
            return result;
        }
    }
}
