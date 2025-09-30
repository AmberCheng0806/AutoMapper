using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper.TypesMapping
{
    internal class Enumerable : ATypeMapping
    {
        public override object Mapping(Type sourceType, Type destiType, object sourceValue)
        {
            var sourceList = (System.Collections.IEnumerable)sourceValue;
            Type destiGenericType = destiType.GetGenericTypeDefinition(); //list<>
            var destiItemType = destiType.GetGenericArguments()[0]; //T
            var sourceItemType = sourceType.GetGenericArguments()[0];
            destiType = destiGenericType.MakeGenericType(destiItemType); //list<T>
            object destiObj = Activator.CreateInstance(destiType);
            foreach (var item in sourceList)
            {
                var result = item;
                //型別不同
                if (sourceItemType != destiItemType)
                {
                    result = typeof(AutoMapper).GetMethod("Convert", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new object[] { item, destiItemType });
                }
                destiObj.GetType().GetMethod("Add").Invoke(destiObj, new object[] { result });
            }
            return destiObj;
        }
    }
}
