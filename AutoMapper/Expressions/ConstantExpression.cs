using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper.Expressions
{
    internal class ConstantExpression : AExpression
    {
        public override object GetValue(Expression expression, object source)
        {
            var constant = expression as System.Linq.Expressions.ConstantExpression;
            return constant.Value;
        }
    }
}
