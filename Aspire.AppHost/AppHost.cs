using Projects;

var builder = DistributedApplication.CreateBuilder(args);

#region ProductSetup

var productDbPassword = builder.AddParameter("SqlPassword", "Password100!", true);

var msSqlDb = builder.AddSqlServer("SqlServer")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithHostPort(6000)
    .WithPassword(productDbPassword);

var productDb = msSqlDb.AddDatabase("ProductDb");

var rabbitMqUsername = builder.AddParameter("rabbitMqUsername", "myuser", true);
var rabbitMqPassword = builder.AddParameter("rabbitMqPassword", "mypassword", true);

var rabbitMq = builder.AddRabbitMQ("RabbitMQ",rabbitMqUsername,rabbitMqPassword,5672)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithImage("rabbitmq", "3-management")
    .WithHttpEndpoint(15672, 15672, "management")
    .WithEnvironment("RABBITMQ_DEFAULT_USER", "myuser")
    .WithEnvironment("RABBITMQ_DEFAULT_PASS", "mypassword");

var redis = builder.AddRedis("Cache")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithHostPort(6379);

builder.AddProject<Aspire_Product_WebAPI>("product")
    .WithReference(productDb)
    .WaitFor(productDb)
    .WithReference(redis)
    .WaitFor(redis);

#endregion

#region CategorySetup

var postgreUsername = builder.AddParameter("Username", "postgres", true);
var postgrePassword = builder.AddParameter("Password", "Password100!", true);

var postgreDb= builder.AddPostgres("Postgres", postgreUsername, postgrePassword)
    .WithLifetime(ContainerLifetime.Persistent)
    .WithHostPort(7000);

var categoryDb = postgreDb.AddDatabase("CategoryDb");

builder.AddProject<Aspire_Category_WebAPI>("category")
    .WithReference(categoryDb)
    .WaitFor(categoryDb);

#endregion

builder.AddProject<Aspire_Basket_WebAPI>("basket");
builder.Build().Run();
