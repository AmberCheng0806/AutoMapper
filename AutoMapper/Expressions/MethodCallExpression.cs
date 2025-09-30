using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper.Expressions
{
    internal class MethodCallExpression : AExpression
    {
        public override object GetValue(Expression expression, object source)
        {
            var method = (System.Linq.Expressions.MethodCallExpression)expression;
            var methodObject = method.Object;
            var arguments = method.Arguments;
            var objectValue = GetOperandValue(methodObject, source);
            var argumentValue = GetOperandValue(arguments[0], source);
            return method.Method.Invoke(objectValue, new object[] { argumentValue });
        }
    }
}
