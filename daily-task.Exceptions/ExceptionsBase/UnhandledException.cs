using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace daily_task.Exceptions.ExceptionsBase
{
    public class UnhandledException : DailyTaskException
    {
        public UnhandledException(string message) : base(message)
        {
        }

        public override IList<string> GetErrorMessages() => [Message];
    }
}
