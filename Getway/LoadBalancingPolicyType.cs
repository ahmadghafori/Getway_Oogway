namespace Getway
{
    /// <summary>
    /// الگوریتم انتخاب Destination داخل Cluster در YARP
    /// </summary>
    public enum LoadBalancingPolicyType
    {
        /// <summary>
        /// RoundRobin: درخواست‌ها به ترتیب بین همه Destination‌ها تقسیم می‌شوند.
        /// ساده و عادلانه ولی بار واقعی سرورها را بررسی نمی‌کند.
        /// مثال: A → B → C → A → B …
        /// </summary>
        RoundRobin=1,

        /// <summary>
        /// LeastRequests: همیشه Destination با کمترین تعداد درخواست فعال انتخاب می‌شود.
        /// مناسب زمانی که بار سرورها یا زمان پاسخ متفاوت است.
        /// مثال: اگر A=2، B=1، C=3 درخواست فعال باشد، درخواست بعدی → B
        /// </summary>
        LeastRequests=2,

        /// <summary>
        /// PowerOfTwoChoices: دو Destination تصادفی انتخاب می‌شود و کم بارترین بین آن‌ها انتخاب می‌شود.
        /// تقریبا همان مزایای LeastRequests را دارد، ولی سریعتر و ساده‌تر است.
        /// مثال: بین A و C کمترین بار انتخاب می‌شود.
        /// </summary>
        PowerOfTwoChoices=3,
    }

}
