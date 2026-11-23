using System;
using System.Globalization;

namespace AVS.CoreLib.Dates
{
    public static class DateTimeHelper
    {
        public const long MILI_SECONDS_THRESHOLD = 9_999_999_999;
        public const long MICRO_SECONDS_THRESHOLD = 9_999_999_999_999;
        public const int SECONDS_IN_DAY = 86_400; 

        public static DateTime ParseUtcDateTime(string dateTime, string format = "yyyy-MM-dd HH:mm:ss")
        {
            return DateTime.SpecifyKind(DateTime.ParseExact(dateTime, format,
                CultureInfo.InvariantCulture), DateTimeKind.Utc);
        }

        public static DateTime ParseUnixTimestamp(string value)
        {
            var val = long.Parse(value);
            return FromUnixTimestamp(val);
        }

        public static DateTime FromUnixTimestamp(long timestamp)
        {
            return timestamp < MILI_SECONDS_THRESHOLD
                ? DateTime.UnixEpoch.AddSeconds(timestamp)
                : DateTime.UnixEpoch.AddMilliseconds(timestamp);
        }

        public static DateTimeOffset GetDateTimeOffset(long timestamp)
        {
            return timestamp < MILI_SECONDS_THRESHOLD
                ? DateTimeOffset.FromUnixTimeSeconds(timestamp)
                : DateTimeOffset.FromUnixTimeMilliseconds(timestamp);
        }

        public static DateTime FromUnixTimestamp(double value)
        {
            return value > MILI_SECONDS_THRESHOLD
                ? DateTime.UnixEpoch.AddMilliseconds(value)
                : DateTime.UnixEpoch.AddSeconds(value);
        }

        public static DateTime FromUnixTimestamp(ulong value)
        {
            return value < MILI_SECONDS_THRESHOLD 
                ? DateTime.UnixEpoch.AddSeconds(value)
                : DateTime.UnixEpoch.AddMilliseconds(value);
        }

        public static bool IsInMilliseconds(long time)
        {
            return time > MILI_SECONDS_THRESHOLD && time < MICRO_SECONDS_THRESHOLD;
        }

        public static TimeUnit GetTimeUnit(long time)
        {
            if (time > MICRO_SECONDS_THRESHOLD)
                return TimeUnit.Microseconds;

            if (time > MILI_SECONDS_THRESHOLD)
                return TimeUnit.Milliseconds;

            return TimeUnit.Seconds;
        }

        public static long NormalizeToSeconds(long timestamp)
        {
            if (timestamp > MICRO_SECONDS_THRESHOLD)
                return timestamp / 1_000_000;

            if (timestamp > MILI_SECONDS_THRESHOLD)
                return timestamp / 1000;

            return timestamp;
        }

        /// <summary>
        /// returns date string in yyyy-MM-ddTHH:mm:ss.fffZ format
        /// </summary>
        public static string ToISO8601(long timestamp)
        {
            var date = DateTime.UnixEpoch;
            if (timestamp > MICRO_SECONDS_THRESHOLD)
                date = date.AddMicroseconds(timestamp);
            else if (timestamp > MILI_SECONDS_THRESHOLD)
                date = date.AddMilliseconds(timestamp);
            else
                date = date.AddSeconds(timestamp);

            var iso8601 = date.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
            return iso8601;
        }

        /// <summary>
        /// returns number of milliseconds elapsed since unix epoch
        /// <see cref="DateTimeOffset.ToUnixTimeMilliseconds"/>
        /// (based on <see cref="DateTimeOffset.UtcNow"/>)
        /// </summary>
        public static long GetUnixTimestamp(bool inMilliseconds = true)
        {
            var time = DateTimeOffset.UtcNow;
            return inMilliseconds ? time.ToUnixTimeMilliseconds() : time.ToUnixTimeSeconds();
        }

        /// <summary>
        /// Returns unix timestamp in milliseconds
        /// </summary>
        public static long GetUnixTimestamp(double time)
        {
            if (time > MICRO_SECONDS_THRESHOLD)
                return Convert.ToInt64(time) / 1000;

            if (time > MILI_SECONDS_THRESHOLD)
                return Convert.ToInt64(time);

            return Convert.ToInt64(time *1000);
        }
    }
}