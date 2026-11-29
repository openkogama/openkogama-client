using System;
using System.Collections.Generic;

namespace Sentry
{
    public class SentryExceptionEvent : SentryEvent
    {
        public ExceptionContainer exception;

        public SentryExceptionEvent(string exceptionType, string exceptionValue, List<Breadcrumb> breadcrumbs, List<StackTraceSpec> stackTrace, Dictionary<string, string> tags, Dictionary<string, object> extra) : base(default(string), default(Dictionary<string, string>), default(Dictionary<string, object>), default(List<Breadcrumb>)) { }
    }
}
