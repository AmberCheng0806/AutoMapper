using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper.Expressions
{
    internal class BinaryExpression : AExpression
    {
        public override object GetValue(Expression expression, object source)
        {
            var binary = (System.Linq.Expressions.BinaryExpression)expression;
            var left = binary.Left;
            var right = binary.Right;
            var leftValue = GetOperandValue(left, source);
            var rightValue = GetOperandValue(right, source);
            var result = binary.NodeType;
            switch (binary.NodeType)
            {
                case ExpressionType.Add:
                    return (int)leftValue + (int)rightValue;
                case ExpressionType.Subtract:
                    return (int)leftValue - (int)rightValue;
                case ExpressionType.Multiply:
                    return (int)leftValue * (int)rightValue;
                case ExpressionType.Divide:
                    return (int)leftValue / (int)rightValue;
                case ExpressionType.GreaterThan:
                    return (int)leftValue > (int)rightValue;
                case ExpressionType.LessThan:
                    return (int)leftValue < (int)rightValue;
            }
            return null;
        }
    }
}
