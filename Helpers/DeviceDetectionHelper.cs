namespace EVotingSystem.Helpers
{
    public static class DeviceDetectionHelper
    {
        public static string DetectDeviceType(string? userAgent)
        {
            if (string.IsNullOrEmpty(userAgent))
                return "Unknown";

            userAgent = userAgent.ToLower();

            // Check for mobile devices
            string[] mobileKeywords = { "mobile", "android", "iphone", "ipad", "ipod", "blackberry", "windows phone", "webos" };
            
            if (mobileKeywords.Any(keyword => userAgent.Contains(keyword)))
                return "Mobile";

            return "Desktop";
        }
    }
}






