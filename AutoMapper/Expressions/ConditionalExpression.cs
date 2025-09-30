using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper.Expressions
{
    internal class ConditionalExpression : AExpression
    {
        public override object GetValue(Expression expression, object source)
        {
            var condition = (System.Linq.Expressions.ConditionalExpression)expression;
            var test = condition.Test;
            bool testValue = (bool)GetOperandValue(test, source);
            if (testValue)
            {
                return GetOperandValue(condition.IfTrue, source);
            }
            return GetOperandValue(condition.IfFalse, source);
        }
    }
}
