using FluxerFramework.API;
using FluxerFramework.Net.Rest;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace FluxerFramework.Net
{
    /// <summary>
    ///     Represents a REST-Based ratelimit info.
    /// </summary>
    public struct RateLimitInfo : IRateLimitInfo
    {
        /// <inheritdoc/>
        public bool IsGlobal { get; private set; }

        /// <inheritdoc/>
        public int? Limit { get; }

        /// <inheritdoc/>
        public int? Remaining { get; }

        /// <inheritdoc/>
        public int? RetryAfter { get; private set; }

        internal TimeSpan? RetryAfterDuration { get; private set; }

        /// <inheritdoc/>
        public DateTimeOffset? Reset { get; }

        /// <inheritdoc/>
        public TimeSpan? ResetAfter { get; private set; }

        /// <inheritdoc/>
        public string Bucket { get; }

        /// <inheritdoc/>
        public TimeSpan? Lag { get; }

        /// <inheritdoc/>
        public string Endpoint { get; }

        internal RateLimitInfo(bool isGlobal, int? limit, int? remaining, int? retryAfter,
            DateTimeOffset? reset, TimeSpan? resetAfter, string bucket, TimeSpan? lag, string endpoint)
        {
            IsGlobal = isGlobal;
            Limit = limit;
            Remaining = remaining;
            RetryAfter = retryAfter;
            RetryAfterDuration = retryAfter.HasValue ? TimeSpan.FromSeconds(retryAfter.Value) : null;
            Reset = reset;
            ResetAfter = resetAfter;
            Bucket = bucket;
            Lag = lag;
            Endpoint = endpoint;
        }

        internal RateLimitInfo(Dictionary<string, string> headers, string endpoint)
        {
            Endpoint = endpoint;

            IsGlobal = headers.TryGetValue("X-RateLimit-Global", out string temp) &&
                       bool.TryParse(temp, out var isGlobal) && isGlobal;
            Limit = headers.TryGetValue("X-RateLimit-Limit", out temp) &&
                int.TryParse(temp, NumberStyles.None, CultureInfo.InvariantCulture, out var limit) ? limit : (int?)null;
            Remaining = headers.TryGetValue("X-RateLimit-Remaining", out temp) &&
                int.TryParse(temp, NumberStyles.None, CultureInfo.InvariantCulture, out var remaining) ? remaining : (int?)null;
            Reset = headers.TryGetValue("X-RateLimit-Reset", out temp) &&
                double.TryParse(temp, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var reset) ? DateTimeOffset.FromUnixTimeMilliseconds((long)(reset * 1000)) : (DateTimeOffset?)null;
            RetryAfterDuration = headers.TryGetValue("Retry-After", out temp) &&
                double.TryParse(temp, NumberStyles.Float, CultureInfo.InvariantCulture, out var retryAfter) &&
                double.IsFinite(retryAfter) && retryAfter >= 0 && retryAfter <= TimeSpan.MaxValue.TotalSeconds
                ? TimeSpan.FromSeconds(retryAfter) : (TimeSpan?)null;
            RetryAfter = RetryAfterDuration.HasValue ? (int?)Math.Min(int.MaxValue, Math.Ceiling(RetryAfterDuration.Value.TotalSeconds)) : null;
            ResetAfter = headers.TryGetValue("X-RateLimit-Reset-After", out temp) &&
                double.TryParse(temp, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var resetAfter) ? TimeSpan.FromSeconds(resetAfter) : (TimeSpan?)null;
            Bucket = headers.TryGetValue("X-RateLimit-Bucket", out temp) ? temp : null;
            Lag = headers.TryGetValue("Date", out temp) &&
                DateTimeOffset.TryParse(temp, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? DateTimeOffset.UtcNow - date : (TimeSpan?)null;
        }

        internal void ApplyPayload(Ratelimit payload)
        {
            if (payload == null) return;
            IsGlobal |= payload.Global;
            if (double.IsFinite(payload.RetryAfter) && payload.RetryAfter > 0 &&
                payload.RetryAfter <= TimeSpan.MaxValue.TotalSeconds)
            {
                RetryAfterDuration = TimeSpan.FromSeconds(payload.RetryAfter);
                RetryAfter = (int)Math.Min(int.MaxValue, Math.Ceiling(payload.RetryAfter));
            }
        }
    }
}
