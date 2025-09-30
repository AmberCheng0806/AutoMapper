using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper
{
    internal class MappingExpression<TSource, TDestination>
    {
        //desti:source
        //public Dictionary<PropertyInfo, PropertyInfo> dic = new Dictionary<PropertyInfo, PropertyInfo>();

        public Dictionary<PropertyInfo, ExpressionModel> dic = new Dictionary<PropertyInfo, ExpressionModel>();

        //public List<ExpressionModel> expressionModels = new List<ExpressionModel>();

        public MappingExpression<TSource, TDestination> ForMember<TSourceProp, TDestinationProp>(
              Expression<Func<TSource, TSourceProp>> sourceExpr, Expression<Func<TDestination, TDestinationProp>> destiExpr)
        {
            PropertyInfo key = null;
            if (destiExpr.Body is MemberExpression mem)
            {
                key = (PropertyInfo)mem.Member;
            }
            if (sourceExpr.Body is MemberExpression member)
            {
                ExpressionModel expressionModel = new ExpressionModel(Enum.ExpressionEnumType.MemberExpression, member);
                dic.Add(key, expressionModel);
            }

            if (sourceExpr.Body is ConstantExpression constant)
            {
                ExpressionModel expressionModel = new ExpressionModel(Enum.ExpressionEnumType.ConstantExpression, constant);
                dic.Add(key, expressionModel);
            }
            if (sourceExpr.Body is UnaryExpression unary)
            {
                ExpressionModel expressionModel = new ExpressionModel(Enum.ExpressionEnumType.UnaryExpression, unary);
                dic.Add(key, expressionModel);
            }
            if (sourceExpr.Body is BinaryExpression binary)
            {
                ExpressionModel expressionModel = new ExpressionModel(Enum.ExpressionEnumType.BinaryExpression, binary);
                dic.Add(key, expressionModel);
            }
            if (sourceExpr.Body is MethodCallExpression method)
            {
                ExpressionModel expressionModel = new ExpressionModel(Enum.ExpressionEnumType.MethodCallExpression, method);
                dic.Add(key, expressionModel);
            }
            if (sourceExpr.Body is ConditionalExpression condition)
            {
                ExpressionModel expressionModel = new ExpressionModel(Enum.ExpressionEnumType.ConditionalExpression, condition);
                dic.Add(key, expressionModel);
            }
            return this;
        }









        //    public MappingExpression<TSource, TDestination> ForMember<TSourceProp, TDestinationProp>(
        //      Expression<Func<TSource, TSourceProp>> sourceExpr, Expression<Func<TDestination, TDestinationProp>> destiExpr)
        //{
        //    PropertyInfo value = null;
        //    if (sourceExpr.Body is MemberExpression member)
        //    {
        //        value = (PropertyInfo)member.Member;
        //        //expressionModel.Type = ExpressionType.MemberExpression
        //    }
        //    if (sourceExpr.Body is ConstantExpression constant)
        //    {
        //        value = (PropertyInfo)constant.Value;
        //        //expressionModel.Type = ExpressionType.ConstantExpression
        //    }
        //    PropertyInfo key = null;
        //    if (destiExpr.Body is MemberExpression mem)
        //    {
        //        key = (PropertyInfo)mem.Member;
        //    }
        //    dic.Add(key, value);
        //    return this;
        //}
    }
}
