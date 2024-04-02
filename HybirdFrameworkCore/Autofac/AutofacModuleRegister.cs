using System.Reflection;
using Autofac;
using HybirdFrameworkCore.Autofac.Attribute;
using log4net;
using Module = Autofac.Module;

namespace HybirdFrameworkCore.Autofac
{
    public class AutofacModuleRegister : Module
    {
        private readonly ILog Log = LogManager.GetLogger(typeof(AutofacModuleRegister));

        protected override void Load(ContainerBuilder builder)
        {
            var basePath = AppContext.BaseDirectory;

            #region 带有接口层的服务注入

            var repositoryDllFile = Path.Combine(basePath, "HybirdFrameworkRepository.dll");
            var servicesDllFile = Path.Combine(basePath, "HybirdFrameworkServices.dll");

            if (!(File.Exists(servicesDllFile) && File.Exists(repositoryDllFile)))
            {
                var msg = "Repository.dll和Services.dll 丢失，因为项目解耦了，所以需要先F6编译，再F5运行，请检查 bin 文件夹，并拷贝。";
                throw new Exception(msg);
            }

            // AOP 开关，如果想要打开指定的功能，只需要在 appsettigns.json 对应对应 true 就行。
            //var cacheType = new List<Type>();
            //if (AppSettingsConstVars.RedisConfigEnabled)
            //{
            //    builder.RegisterType<RedisCacheAop>();
            //    cacheType.Add(typeof(RedisCacheAop));
            //}
            //else
            //{
            //    builder.RegisterType<MemoryCacheAop>();
            //    cacheType.Add(typeof(MemoryCacheAop));
            //}

            // 获取 Service.dll 程序集服务，并注册
            SplitInject(Assembly.LoadFrom(servicesDllFile), builder);


            // 获取 Repository.dll 程序集服务，并注册
            SplitInject(Assembly.LoadFrom(repositoryDllFile), builder);

            #endregion
        }

        private void SplitInject(Assembly assemblysServices, ContainerBuilder builder)
        {
            List<Type> InstancePerLifetimeScopeList = new List<Type>();
            List<Type> instancePerDependencyList = new List<Type>();
            List<Type> defaultList = new List<Type>();
            foreach (var type in assemblysServices.ExportedTypes)
            {
                ScopeAttribute? scope = type.GetCustomAttribute<ScopeAttribute>();
                if (scope != null)
                {
                    if (ScopeConst.InstancePerLifetimeScope == scope.scope)
                    {
                        InstancePerLifetimeScopeList.Add(type);
                    }
                    else if (ScopeConst.InstancePerDependency == scope.scope)
                    {
                        instancePerDependencyList.Add(type);
                    }
                    else
                    {
                        defaultList.Add(type);
                    }
                }
                else
                {
                    defaultList.Add(type);
                }
            }

            if (defaultList.Count > 0)
            {
                builder.RegisterTypes(defaultList.ToArray()).SingleInstance()
                    .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies); //支持属性注入依赖重复
            }

            if (instancePerDependencyList.Count > 0)
            {
                builder.RegisterTypes(instancePerDependencyList.ToArray()).InstancePerDependency()
                    .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies); //支持属性注入依赖重复
            }

            if (InstancePerLifetimeScopeList.Count > 0)
            {
                builder.RegisterTypes(InstancePerLifetimeScopeList.ToArray()).InstancePerMatchingLifetimeScope()
                    .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies); //支持属性注入依赖重复
            }
        }
    }
}