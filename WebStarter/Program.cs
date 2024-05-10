using Autofac;
using Autofac.Extensions.DependencyInjection;
using HybirdFrameworkCore.Autofac;
using HybirdFrameworkCore.Configuration;
using HybirdFrameworkCore.Redis;
using HybirdFrameworkDriver.TcpServer;
using SqlSugar;
using SqlSugar.IOC;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(cb =>
{
    cb.Register(c =>
    {
        var db = new SqlSugarClient(new ConnectionConfig
        {
            ConfigId = AppSettingsConstVars.ConfigId,
            ConnectionString = AppSettingsConstVars.DbSqlConnection, // �������ݿ������ַ���
            DbType = AppSettingsConstVars.DbDbType == IocDbType.MySql.ToString() ? DbType.MySql : DbType.SqlServer,
            IsAutoCloseConnection = true,
            InitKeyType = InitKeyType.Attribute // ���ʹ��ʵ��������Խ���������ʶ��������Ϊ InitKeyType.Attribute
        });
        return db;
    }).As<ISqlSugarClient>().InstancePerLifetimeScope();
    
    

    cb.RegisterModule(new AutofacModuleRegister());
});

//redis
var section = builder.Configuration.GetSection("Redis");
//连接字符串
string? redisConnectionString = section.GetSection("Connection").Value;
//实例名称
string? instanceName = section.GetSection("InstanceName").Value;
//默认数据库 
int _defaultDB = int.Parse(section.GetSection("DefaultDB").Value ?? "0");
if (redisConnectionString != null && instanceName != null)
    builder.Services.AddSingleton(new RedisHelper(redisConnectionString, instanceName, _defaultDB));



builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Logging.AddLog4Net("log4net.config");

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

AppInfo.Container = app.Services.GetAutofacRoot();

Server server = AppInfo.Container.Resolve<Server>();
server.Start(9000);

app.Run();