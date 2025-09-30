using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper.TypesMapping
{
    internal class Basic : ATypeMapping
    {
        public override object Mapping(Type sourceType, Type destiType, object sourceValue)
        {
            object result = sourceValue;
            if (sourceType != destiType)
            {
                result = ChangeTypes(sourceType, destiType, sourceValue);
            }
            return result;
        }

        private static object ChangeTypes(Type sourceType, Type destiType, object sourceValue)
        {
            object result = null;
            //int/double/float/long/enum/bool轉成string
            if (destiType == typeof(string))
            {
                result = sourceValue.ToString();
            }

            //string轉成int/double/float/long
            if (IsNumericType(destiType) && sourceType == typeof(string))
            {
                var method = destiType.GetMethod("Parse", new Type[] { sourceType });
                if (method != null) result = method.Invoke(null, new object[] { sourceValue });
            }

            //enum轉成int/double/float/long
            if (IsNumericType(destiType) && sourceType.IsEnum)
            {
                result = Convert.ChangeType(sourceValue, destiType);
            }
            return result;
        }

        private static bool IsNumericType(Type type)
        {
            return type == typeof(int) || type == typeof(double) || type == typeof(float) || type == typeof(long) || type == typeof(short)
                || type == typeof(decimal);
        }
    }
}
