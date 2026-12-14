using System;
using NuciLog.Core;

namespace NuciSearch.UnitTests.Services
{
    internal sealed class ThrowingLogger : Logger
    {
        protected override void WriteLog(LogLevel level, Func<string> logMessage)
            => throw new InvalidOperationException("The logger failed.");
    }
}