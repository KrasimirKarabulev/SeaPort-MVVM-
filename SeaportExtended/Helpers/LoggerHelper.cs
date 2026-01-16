using Microsoft.Extensions.Logging;
using SeaportExtended.Loggers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaportExtended.Helpers
{
    public class LoggerHelper
    {

        public static ILogger GetLogger(string categoryName)
        {
            var loggerFactory = new LoggerFactory();
            loggerFactory.AddProvider(new LoggerProvider());

            /*var logger = LoggerHelper.GetLogger("UI"); // добавено за тест
            logger.LogInformation("User logged in"); // добавено за тест*/

            return loggerFactory.CreateLogger(categoryName);
        }

    }
}
