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
            var driverDllFile = Path.Combine(basePath, "HybirdFrameworkDriver.dll");
            var servicesDllFile = Path.Combine(basePath, "HybirdFrameworkServices.dll");

            if (!(File.Exists(servicesDllFile) && File.Exists(repositoryDllFile)))
            {
                var msg = "Repository.dll和Services.dll 丢失，因为项目解耦了，所以需要先F6编译，再F5运行，请检查 bin 文件夹，并拷贝。";
                throw new Exception(msg);
            }


            // 获取 driver.dll 程序集服务，并注册
            SplitInject(Assembly.LoadFrom(driverDllFile), builder);
            // 获取 Repository.dll 程序集服务，并注册
            SplitInject(Assembly.LoadFrom(repositoryDllFile), builder);

            // 获取 Service.dll 程序集服务，并注册
            SplitInject(Assembly.LoadFrom(servicesDllFile), builder);

            #endregion
        }

        private void SplitInject(Assembly assemblysServices, ContainerBuilder builder)
        {
            List<Type> instancePerLifetimeScopeList = new List<Type>();
            List<Type> instancePerDependencyList = new List<Type>();
            List<Type> defaultList = new List<Type>();
            foreach (var type in assemblysServices.ExportedTypes)
            {
                ScopeAttribute? scope = type.GetCustomAttribute<ScopeAttribute>();
                if (scope != null)
                {
                    if (ScopeConst.InstancePerLifetimeScope == scope.Scope)
                    {
                        Log.Debug($"register InstancePerLifetimeScope {type}");
                        instancePerLifetimeScopeList.Add(type);
                    }
                    else if (ScopeConst.InstancePerDependency == scope.Scope)
                    {
                        Log.Debug($"register InstancePerDependency {type}");
                        instancePerDependencyList.Add(type);
                    }
                    else
                    {
                        Log.Debug($"register SingleInstance {type}");
                        defaultList.Add(type);
                    }
                }
            }

            if (defaultList.Count > 0)
            {
                builder.RegisterTypes(defaultList.ToArray()).SingleInstance()
                    .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies); //支持属性注入依赖重复
            }

            if (instancePerDependencyList.Count > 0)
            {
                foreach (Type type in instancePerDependencyList)
                {
                    if (type.IsGenericType)
                    {
                        builder.RegisterGeneric(type).InstancePerDependency()
                            .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
                    }
                    else
                    {
                        Type? iInterface = type.GetInterface("HybirdFrameworkDriver.ChargerServer.IMsgHandler");
                        if (iInterface != null)
                        {
                            builder.RegisterType(type).As(iInterface).InstancePerDependency()
                                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
                        }

                        iInterface = type.GetInterface("HybirdFrameworkDriver.ChargerServer.IDecoder");
                        if (iInterface != null)
                        {
                            builder.RegisterType(type).As(iInterface).InstancePerDependency()
                                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
                        }

                        iInterface = type.GetInterface("HybirdFrameworkDriver.ChargerServer.IEncoder");
                        if (iInterface != null)
                        {
                            builder.RegisterType(type).As(iInterface).InstancePerDependency()
                                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
                        }


                        builder.RegisterType(type).InstancePerDependency()
                            .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
                    }
                }
            }

            if (instancePerLifetimeScopeList.Count > 0)
            {
                builder.RegisterTypes(instancePerLifetimeScopeList.ToArray()).InstancePerMatchingLifetimeScope()
                    .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies); //支持属性注入依赖重复
            }
        }
    }
}