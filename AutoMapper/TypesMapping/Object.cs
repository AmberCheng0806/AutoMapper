using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper.TypesMapping
{
    internal class Object : ATypeMapping
    {
        public override object Mapping(Type sourceType, Type destiType, object sourceValue)
        {
            //欄位是單筆物件
            var method = typeof(AutoMapper)
                .GetMethods()
                .First(x =>
              x.Name == "Map" && !x.GetParameters()[0].ParameterType.IsGenericType)
                //&& x.GetParameters()[0].ParameterType.GetGenericTypeDefinition() != typeof(IEnumerable<>))
                //.First(x => x.Name == "Map" && x.GetParameters().Any(y => y.ParameterType.Name.Contains("Action")))
                .MakeGenericMethod(sourceType, destiType);
            var result = method.Invoke(null, new object[] { sourceValue, null });
            return result;
        }
    }
}
