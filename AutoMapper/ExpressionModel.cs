using AutoMapper.Enum;
using AutoMapper.Expressions;
using AutoMapper.TypesMapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper
{
    internal class ExpressionModel
    {
        public ExpressionEnumType ExpressionType { get; set; }

        public Expression Expression { get; set; }

        public ExpressionModel(ExpressionEnumType expressionType, Expression expression)
        {
            ExpressionType = expressionType;
            Expression = expression;
        }

        public object GetValue(object source)
        {
            string fullName = "AutoMapper.Expressions." + ExpressionType.ToString();
            AExpression aExpression = (AExpression)Activator.CreateInstance(Type.GetType(fullName));
            return aExpression.GetValue(Expression, source);
        }
    }
}
