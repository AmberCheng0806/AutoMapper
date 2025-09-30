using AutoMapper.Extensions;
using AutoMapper.TypesMapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper
{
    internal class AutoMapper
    {
        //public static TDestination Map<TSource, TDestination>(TSource source) where TDestination : class, new()
        //{
        //    TDestination destination = new TDestination();
        //    var destiProps = typeof(TDestination).GetProperties();

        //    foreach (var prop in destiProps)
        //    {
        //        var sourceProp = source.GetType().GetProperty(prop.Name);
        //        if (sourceProp == null) continue;
        //        var sourceValue = sourceProp.GetValue(source);

        //        var result = Convert(sourceValue, prop.PropertyType);

        //        prop.SetValue(destination, result);
        //    }
        //    return destination;
        //}

        private static object Convert(object sourceValue, Type destiType)
        {
            Type sourceType = sourceValue.GetType();
            PropertyType propertyType = destiType.GetPropertyType();
            string fullName = "AutoMapper.TypesMapping." + propertyType.ToString();
            ATypeMapping typeMapping = (ATypeMapping)Activator.CreateInstance(Type.GetType(fullName));
            var result = typeMapping.Mapping(sourceType, destiType, sourceValue);
            return result;
        }

        public static TDestination Map<TSource, TDestination>(TSource source, Action<MappingExpression<TSource, TDestination>> action = null) where TDestination : class, new()
        {
            TDestination destination = new TDestination();
            var destiProps = typeof(TDestination).GetProperties();
            MappingExpression<TSource, TDestination> mappingExpression = new MappingExpression<TSource, TDestination>();
            action?.Invoke(mappingExpression);
            object sourceValue = null;
            foreach (var prop in destiProps)
            {
                if (mappingExpression.dic.TryGetValue(prop, out ExpressionModel expressionModel))
                {
                    sourceValue = expressionModel.GetValue(source);
                    var result = Convert(sourceValue, prop.PropertyType);
                    prop.SetValue(destination, result);
                    continue;
                }
                var sourceProp = source.GetType().GetProperty(prop.Name);
                if (sourceProp == null) continue;
                sourceValue = sourceProp.GetValue(source);
                var destiValue = Convert(sourceValue, prop.PropertyType);
                prop.SetValue(destination, destiValue);
            }
            return destination;
        }



        public static IEnumerable<TDestination> Map<TSource, TDestination>(IEnumerable<TSource> source) where TDestination : class, new()
        {
            return source.Select(x => Map<TSource, TDestination>(x));
        }
    }
}
