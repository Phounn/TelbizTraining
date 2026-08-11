using Blog.Services;
using Couchbase.Extensions.DependencyInjection;
using Couchbase.KeyValue;
using Shared.Entities;

var builder = WebApplication.CreateBuilder(args);
var couchBaseDbConf = builder.Configuration.GetSection("Couchbase").Get<CouchbaseDbConfig>();

// Add services to the container.
builder.Services.AddGrpc();

builder.Services.AddCouchbase(client =>
{
    client.ConnectionString = couchBaseDbConf!.ConnectionString;
    client.WithPasswordAuthentication(couchBaseDbConf!.UserName, couchBaseDbConf!.Password);
});
var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<GreeterService>();
app.MapGet("/users", async (IBucketProvider bucket) =>
{
    var _bucket = await bucket.GetBucketAsync("telbiztraining");
    var _scope = await _bucket.ScopeAsync("blog");
    var cmd = "SELECT t.* FROM author t";
    var result = await _scope.QueryAsync<ModelWTF>(cmd);
    return result;
});

app.Run();
