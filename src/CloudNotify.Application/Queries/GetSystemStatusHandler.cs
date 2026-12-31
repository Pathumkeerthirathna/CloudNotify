using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Application.Queries
{
    public static class GetSystemStatusHandler
    {
        public static string Handle(GetSystemStatusQuery query)
        {
            return "CloudNotify is running!";
        }
    }
}
