using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            student.name = 666;
            student.address = "123";
            student.strings = new List<string>() { "111", "222" };
            student.type = TypeEnum.intelligent;
            student.score = new Score() { score = "100" };
            student.scores = new List<Score>()
            {
                new Score() { score = "120"},
                new Score() { score = "150"}
            };
            student.notes = new string[2] { "0", "10" };

            // StudentDTO studentDTO = AutoMapper.Map<Student, StudentDTO>(student);
            StudentDTO studentDTO = AutoMapper.Map<Student, StudentDTO>(student, expression =>
            {
                expression.ForMember(x => PlusFive(x.name) < 20 ? 10 : 2, y => y.userName)
                .ForMember(x => x.address.Contains("123"), y => y.userAddress)
                .ForMember(x => IsValid(x.strings), y => y.strings);

            });


            // cfg.ForMember(x=>x.Name,y=>y.MapFrom(z=>z.UserName))

            // list.Select(x=> x.Name) => Func<Student,string>

            //List<StudentDTO> students = new List<StudentDTO>()
            //{
            //    studentDTO
            //};

            //Test(students, x => (x.score.score + x.address) > (x.scores[0].score) && (x.score.score + x.address) < (x.scores[0].score));

            Console.ReadKey();
        }

        private static int PlusFive(int num)
        {
            return num + 5;
        }

        private static List<string> IsValid(List<string> datas)
        {
            var isvaild = datas.Where(y =>
            {
                bool temp = y.Any(z =>
                {
                    bool tag = z.Equals('1');
                    return tag;
                }

                 );

                return temp;

            }).ToList();
            return isvaild;

        }



        private static string CheckType(string name)
        {
            return "Teacher";
        }


        static void Test<T>(List<StudentDTO> students, Expression<Func<StudentDTO, T>> expression)
        {

            if (expression.Body is MemberExpression memberExpression)
            {
                var data = memberExpression.Member.Name;
            }
            else if (expression.Body is BinaryExpression binary)
            {
                var data = binary.Left;
            }
            else if (expression.Body is ConditionalExpression conditional)
            {
                var data = conditional.IfTrue;
            }
            else if (expression.Body is ConstantExpression constant)
            {
                var data = constant.Value;
            }
            else if (expression.Body is MethodCallExpression methodCall)
            {
                var data = expression.Compile().Invoke(students[0]);
                // var data = methodCall.Method.Invoke(null, new object[] { methodCall.Arguments[0] });
            }
            else if (expression.Body is UnaryExpression unary)
            {
                var data = unary.Operand;
            }



            //Member => 直接傳入類別屬性
            //Binary => 當今天有多種條件
            //Conditional => 條件式 (三元運算式)
            //Constant => 常數使用
            //MethodCall => 函數呼叫完後的結果
            //Unary => !x.Enabled



        }
    }

}
