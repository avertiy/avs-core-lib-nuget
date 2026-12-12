using System;
using System.Diagnostics;
using System.Globalization;

namespace AVS.CoreLib.Dates
{
    /// <summary>
    /// Provides various utils to deal with unix time convert it to datetime etc.
    /// </summary>
    public static class DateTimeHelper
    {
        public const int SECONDS_IN_DAY = 86_400;
        public const int THREE_MONTHS_IN_SECONDS = 86_400 * 91;
        public const int ONE_MONTH_IN_SECONDS = 86_400 * 30;
        public const int ONE_WEEK_IN_SECONDS = 86_400 * 7;

        public const long MILI_SECONDS_THRESHOLD = 9_999_999_999;
        public const long MICRO_SECONDS_THRESHOLD = 9_999_999_999_999;
        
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

        /// <summary>
        /// Determines time unit (Seconds/Milliseconds/Microseconds) gor a given timestamp
        /// </summary>
        public static TimeUnit GetTimeUnit(long timestamp)
        {
            if (timestamp > MICRO_SECONDS_THRESHOLD)
                return TimeUnit.Microseconds;

            if (timestamp > MILI_SECONDS_THRESHOLD)
                return TimeUnit.Milliseconds;

            return TimeUnit.Seconds;
        }

        [Obsolete("Use Normalize(timestamp, TimeUnit)")]
        public static long NormalizeToSeconds(long timestamp)
        {
            if (timestamp > MICRO_SECONDS_THRESHOLD)
                return timestamp / 1_000_000;

            if (timestamp > MILI_SECONDS_THRESHOLD)
                return timestamp / 1000;

            return timestamp;
        }

        /// <summary>
        /// Normalizes timestamp to a given time unit
        /// </summary>
        public static long Normalize(long timestamp, TimeUnit timeUnit = TimeUnit.Milliseconds)
        {
            if (timeUnit == TimeUnit.Milliseconds)
            {
                if (timestamp > MICRO_SECONDS_THRESHOLD)
                    return timestamp / 1_000;

                if (timestamp > MILI_SECONDS_THRESHOLD)
                    return timestamp;

                return timestamp * 1000;
            }

            if (timeUnit == TimeUnit.Seconds)
            {
                if (timestamp > MICRO_SECONDS_THRESHOLD)
                    return timestamp / 1_000_000;

                if (timestamp > MILI_SECONDS_THRESHOLD)
                    return timestamp / 1_000;

                return timestamp;
            }

            throw new NotSupportedException($"TimeUnit {timeUnit} is not supported");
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

        /// <summary>
        /// Calculates an offset in milliseconds between local and server time.
        ///  - offset > 0 => local time is ahead of server time
        ///  - offset &lt; 0 => local time is behind server time 
        /// </summary>
        public static long CalcOffset(long serverTime, DateTime localTimeUtc)
        {
            var serverTimeInMs = Normalize(serverTime, TimeUnit.Milliseconds);
            var responseTime = DateTime.UtcNow - localTimeUtc;
            var localTimestamp = localTimeUtc.ToUnixTime(TimeUnit.Milliseconds);
            var offset = localTimestamp - serverTimeInMs;
            return offset;
        }
    }
}