using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper.TypesMapping
{
    internal class Array : ATypeMapping
    {

        public override object Mapping(Type sourceType, Type destiType, object sourceValue)
        {
            var sourceArray = (System.Array)sourceValue;
            var sourceElementType = sourceType.GetElementType();
            var destElementType = destiType.GetElementType();
            System.Array destiArray = System.Array.CreateInstance(destElementType, sourceArray.Length);
            for (int i = 0; i < sourceArray.Length; i++)
            {
                var result = sourceArray.GetValue(i);
                //型別不同
                if (sourceElementType != destElementType)
                {
                    result = typeof(AutoMapper).GetMethod("Convert", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new object[] { sourceArray.GetValue(i), destElementType });
                }
                destiArray.SetValue(result, i);
            }
            return destiArray;
        }

    }
}
