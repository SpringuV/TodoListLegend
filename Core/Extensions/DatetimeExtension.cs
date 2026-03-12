using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Extensions
{
    public static class DatetimeExtension
    {
        public static DateTime TodayInVietName(this DateTime dateTime)
        {
            var vietNamTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            var vietNamTime = TimeZoneInfo.ConvertTimeFromUtc(dateTime.ToUniversalTime(), vietNamTimeZone);
            return vietNamTime;
        }
    }
}
