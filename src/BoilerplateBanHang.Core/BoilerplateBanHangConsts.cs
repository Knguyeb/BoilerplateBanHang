using BoilerplateBanHang.Debugging;

namespace BoilerplateBanHang
{
    public class BoilerplateBanHangConsts
    {
        public const string LocalizationSourceName = "BoilerplateBanHang";

        public const string ConnectionStringName = "Default";

        public const bool MultiTenancyEnabled = true;


        /// <summary>
        /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
        /// </summary>
        public static readonly string DefaultPassPhrase =
            DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "453efb6844744c57940a59ff8fd0d0b8";
    }
}
