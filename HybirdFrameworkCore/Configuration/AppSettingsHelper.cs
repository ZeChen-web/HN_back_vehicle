using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HybirdFrameworkCore.Configuration;

/// <summary>
///     获取Appsettings配置信息
/// </summary>
public class AppSettingsHelper
{
    public AppSettingsHelper(string contentPath)
    {
    }

    private static IConfiguration Configuration { get; set; }

    /// <summary>
    ///     封装要操作的字符
    ///     AppSettingsHelper.GetContent(new string[] { "JwtConfig", "SecretKey" });
    /// </summary>
    /// <param name="sections">节点配置</param>
    /// <returns></returns>
    public static string GetContent(params string[] sections)
    {
        try
        {
            var contentPath = AppDomain.CurrentDomain.BaseDirectory;
            var Path = "appsettings.json";
            Configuration = new ConfigurationBuilder().SetBasePath(contentPath).Add(new JsonConfigurationSource
                { Path = Path, Optional = false, ReloadOnChange = true }).Build();
            if (sections.Any()) return Configuration[string.Join(":", sections)];
        }
        catch (Exception)
        {
        }

        return "";
    }

    public static bool SetContent(string value, params string[] sections)
    {
        try
        {
            var contentPath = AppDomain.CurrentDomain.BaseDirectory;
            var Path = contentPath + "appsettings.json";
            JObject jsonObject;
            using (var file = new StreamReader(Path))
            using (var reader = new JsonTextReader(file))
            {
                jsonObject = (JObject)JToken.ReadFrom(reader);

                jsonObject[sections[0]][sections[1]] = value;
            }

            using (var writer = new StreamWriter(Path))
            using (var jsonwriter = new JsonTextWriter(writer))
            {
                jsonObject.WriteTo(jsonwriter);
            }
        }
        catch (Exception)
        {
            return false;
        }

        return true;
    }
}