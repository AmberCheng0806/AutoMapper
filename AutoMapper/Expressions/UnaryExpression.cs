using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper.Expressions
{
    internal class UnaryExpression : AExpression
    {
        public override object GetValue(Expression expression, object source)
        {
            var unary = (System.Linq.Expressions.UnaryExpression)expression;
            Expression operand = unary.Operand;
            var operandValue = GetOperandValue(operand, source);
            switch (unary.NodeType)
            {
                case ExpressionType.Convert:
                    return Convert.ChangeType(operandValue, unary.Type);
                case ExpressionType.Negate:
                    return -(int)operandValue;
                case ExpressionType.Not:
                    return !(bool)operandValue;
                case ExpressionType.Increment:
                    return (int)operandValue + 1;
                case ExpressionType.Decrement:
                    return (int)operandValue - 1;
            }
            return null;
        }
    }
}
