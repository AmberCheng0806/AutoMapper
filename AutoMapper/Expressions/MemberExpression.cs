using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper.Expressions
{
    internal class MemberExpression : AExpression
    {
        public override object GetValue(Expression expression, object source)
        {
            var member = expression as System.Linq.Expressions.MemberExpression;
            var sourceProp = source.GetType().GetProperty(member.Member.Name);
            var sourceValue = sourceProp.GetValue(source);
            return sourceValue;
        }
    }
}
