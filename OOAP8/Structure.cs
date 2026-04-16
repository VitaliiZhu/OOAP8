using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace OOAP8
{
    public class Context
    {
        public string Input { get; set; }
        public DateTime Output { get; set; }

        public Context(string input)
        {
            Input = input;
        }
    }

    public abstract class AbstractExpression
    {
        public abstract void Interpret(Context context);
    }

    public class AmericanDateExpression : AbstractExpression
    {
        public override void Interpret(Context context)
        {
            if (DateTime.TryParseExact(context.Input, "MM-dd-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
            {
                context.Output = result;
            }
        }
    }

    public class EuropeanDateExpression : AbstractExpression
    {
        public override void Interpret(Context context)
        {
            if (DateTime.TryParseExact(context.Input, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
            {
                context.Output = result;
            }
        }
    }

    public class IsoDateExpression : AbstractExpression
    {
        public override void Interpret(Context context)
        {
            if (DateTime.TryParseExact(context.Input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
            {
                context.Output = result;
            }
        }
    }
}
