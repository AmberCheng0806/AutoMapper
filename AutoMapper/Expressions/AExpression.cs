using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper.Expressions
{
    internal abstract class AExpression
    {
        public abstract object GetValue(Expression expression, object source);
        public object GetOperandValue(Expression operand, object source)
        {
            if (operand is System.Linq.Expressions.MemberExpression)
            {
                return new MemberExpression().GetValue(operand, source);
            }
            if (operand is System.Linq.Expressions.ConstantExpression)
            {
                return new ConstantExpression().GetValue(operand, source);
            }
            if (operand is System.Linq.Expressions.UnaryExpression)
            {
                return new UnaryExpression().GetValue(operand, source);
            }
            if (operand is System.Linq.Expressions.BinaryExpression)
            {
                return new BinaryExpression().GetValue(operand, source);
            }
            if (operand is System.Linq.Expressions.MethodCallExpression)
            {
                return new MethodCallExpression().GetValue(operand, source);
            }
            if (operand is System.Linq.Expressions.ConditionalExpression)
            {
                return new ConditionalExpression().GetValue(operand, source);
            }
            return null;
        }
    }
}
