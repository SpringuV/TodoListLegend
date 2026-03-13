using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Extensions
{
    public static class DatetimeExtension
    {
        private static readonly TimeZoneInfo VietNamTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");

        public static DateTime TodayInVietName(this DateTime dateTime)
        {
            var vietNamTime = TimeZoneInfo.ConvertTimeFromUtc(dateTime.ToUniversalTime(), VietNamTimeZone);
            return vietNamTime;
        }

        public static (DateTime StartUtc, DateTime EndUtc, DateTime VietNamNow) GetVietNamDayRangeUtc(this DateTime dateTime)
        {
            var utcNow = dateTime.Kind == DateTimeKind.Utc ? dateTime : dateTime.ToUniversalTime();
            var vietNamNow = TimeZoneInfo.ConvertTimeFromUtc(utcNow, VietNamTimeZone);

            var startOfDayVn = DateTime.SpecifyKind(vietNamNow.Date, DateTimeKind.Unspecified);
            var endOfDayVn = startOfDayVn.AddDays(1);

            var startUtc = TimeZoneInfo.ConvertTimeToUtc(startOfDayVn, VietNamTimeZone);
            var endUtc = TimeZoneInfo.ConvertTimeToUtc(endOfDayVn, VietNamTimeZone);

            return (startUtc, endUtc, vietNamNow);
        }
    }
}
