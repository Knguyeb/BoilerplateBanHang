using Abp.Configuration.Startup;
using Abp.Localization.Dictionaries;
using Abp.Localization.Dictionaries.Xml;
using Abp.Reflection.Extensions;

namespace BoilerplateBanHang.Localization
{
    public static class BoilerplateBanHangLocalizationConfigurer
    {
        public static void Configure(ILocalizationConfiguration localizationConfiguration)
        {
            localizationConfiguration.Sources.Add(
                new DictionaryBasedLocalizationSource(BoilerplateBanHangConsts.LocalizationSourceName,
                    new XmlEmbeddedFileLocalizationDictionaryProvider(
                        typeof(BoilerplateBanHangLocalizationConfigurer).GetAssembly(),
                        "BoilerplateBanHang.Localization.SourceFiles"
                    )
                )
            );
        }
    }
}
