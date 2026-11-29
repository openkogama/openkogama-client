using System;
using System.Collections.Generic;

namespace Sentry
{
    public class SentryErrorEvent : SentryEvent
    {
        public SentryErrorEvent(string message, List<Breadcrumb> breadcrumbs, string stackTrace, Dictionary<string, string> tags, Dictionary<string, object> extra) : base(default(string), default(Dictionary<string, string>), default(Dictionary<string, object>), default(List<Breadcrumb>)) { }
    }
}
