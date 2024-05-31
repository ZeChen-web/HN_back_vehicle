using log4net;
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
    private static readonly ILog Log = LogManager.GetLogger(typeof(AppSettingsHelper));
    private static IConfiguration? Configuration { get; set; }

    /// <summary>
    ///     封装要操作的字符
    ///     AppSettingsHelper.GetContent(new string[] { "JwtConfig", "SecretKey" });
    /// </summary>
    /// <param name="sections">节点配置</param>
    /// <returns></returns>
    public static string? GetContent(params string[] sections)
    {
        try
        {
            if (Configuration == null)
            {
                string? activeProfile = Environment.GetEnvironmentVariable("profiles_active");
                if (activeProfile == null)
                {
                    activeProfile = "";
                }
                else
                {
                    activeProfile += ".";
                }
                var path = "appsettings."+ activeProfile+ "json";
                Log.Info($"read path={path}");
                var contentPath = AppDomain.CurrentDomain.BaseDirectory;
                Configuration = new ConfigurationBuilder().SetBasePath(contentPath).Add(new JsonConfigurationSource
                    { Path = path, Optional = false, ReloadOnChange = true }).Build();
            }
            
            if (sections.Any()) return Configuration[string.Join(":", sections)];
        }
        catch (Exception)
        {
        }

        return null;
    }

    public static bool SetContent(string value, params string[] sections)
    {
        try
        {
            var contentPath = AppDomain.CurrentDomain.BaseDirectory;
            string? activeProfile = Environment.GetEnvironmentVariable("profiles_active");
            if (activeProfile == null)
            {
                activeProfile = "";
            }
            else
            {
                activeProfile += ".";
            }
            var path = "appsettings."+ activeProfile+ "json";
            JObject jsonObject;
            using (var file = new StreamReader(path))
            using (var reader = new JsonTextReader(file))
            {
                jsonObject = (JObject)JToken.ReadFrom(reader);

                jsonObject[sections[0]][sections[1]] = value;
            }

            using (var writer = new StreamWriter(path))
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

    /// <summary>
    /// 
    /// </summary>
    /// <param name="sections"></param>
    /// <returns></returns>
    public static bool GetBool(params string[] sections)
    {
        string s = GetContent(sections);
        if (string.IsNullOrWhiteSpace(s))
        {
            return false;
        }
        if (bool.TryParse(s, out var result))
        {
            return result;
        }

        return false;
    }
}