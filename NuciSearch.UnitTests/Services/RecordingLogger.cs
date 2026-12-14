using System;
using System.Collections.Generic;
using NuciLog.Core;

namespace NuciSearch.UnitTests.Services
{
    internal sealed class RecordingLogger : Logger
    {
        public List<string> Entries { get; } = [];

        protected override void WriteLog(LogLevel level, Func<string> logMessage)
        {
            string message = logMessage();

            if (!string.IsNullOrWhiteSpace(message))
            {
                Entries.Add(message);
            }
        }
    }
}