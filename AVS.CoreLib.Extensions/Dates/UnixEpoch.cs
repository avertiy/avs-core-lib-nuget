using System;

namespace AVS.CoreLib.Dates
{
    public static class UnixEpoch
    {
        ///// <summary>
        ///// Unix epoch start
        ///// </summary>
        //[Obsolete("Use DateTime.UnixEpoch")]
        //internal static DateTime Start => DateTime.UnixEpoch; // new (1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);

        /// <summary>
        /// returns unix timestamp in milliseconds from unix epoch start
        /// </summary>
        public static long Now => DateTime.Now.ToUnixTime(TimeUnit.Milliseconds);

        /// <summary>
        /// convert datetime to unix timestamp in seconds from unix epoch start
        /// </summary>
        [Obsolete("Use ToUnixTime(dateTime, TimeUnit)")]
        public static long ToUnixTime(this DateTime dateTime)
        {
            return (long)Math.Floor(dateTime.Subtract(DateTime.UnixEpoch).TotalSeconds);
        }

        /// <summary>
        /// convert datetime to unix timestamp either in seconds or in milliseconds 
        /// </summary>
        [Obsolete("Use ToUnixTime(dateTime, TimeUnit)")]
        public static long ToUnixTime(this DateTime dateTime, bool milliseconds)
        {
            var timespan = dateTime.Subtract(DateTime.UnixEpoch);
            var value = milliseconds 
                ? timespan.TotalMilliseconds 
                : timespan.TotalSeconds;
            return (long)Math.Floor(value);
        }

        /// <summary>
        /// convert datetime to unixtime 
        /// </summary>
        public static long ToUnixTime(this DateTime dateTime, TimeUnit timeunit = TimeUnit.Milliseconds)
        {
            var timespan = dateTime.Subtract(DateTime.UnixEpoch);

            var value = timeunit switch
            {
                TimeUnit.Seconds => timespan.TotalSeconds,
                TimeUnit.Milliseconds => timespan.TotalMilliseconds,
                TimeUnit.Microseconds => timespan.TotalMicroseconds,
                _ => throw new NotImplementedException()
            };

            return (long)Math.Floor(value);
        }
    }
}