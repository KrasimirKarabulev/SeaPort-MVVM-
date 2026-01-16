using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SeaportExtended.Loggers
{
    public class LoggerProvider : ILoggerProvider
    {

        public static HashLogger? GlobalLogger { get; private set; }

        public ILogger CreateLogger(string categoryName)
        {
            var logger = new HashLogger(categoryName);
            GlobalLogger = logger; // пазим го тук
            return logger;
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
