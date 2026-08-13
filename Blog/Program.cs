using Blog.Repositories;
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
builder.Services.AddSingleton<IBlogRepo, BlogRepo>();
var app = builder.Build();
// Configure the HTTP request pipeline.

app.MapGrpcService<GreeterService>();

app.MapGet("/blog", async (IBlogRepo repo) =>
{

    var blogs = new BlogPost()
    {
        Id = "001",
        Content = "This is a sample blog post content.",
    };

    var result = await repo.ListBlogsAsync();

    return result;

});
app.MapDelete("/blog", async (IBlogRepo repo) =>
{

    var blogs = new BlogPost()
    {
        Id = "001",
        Content = "This is a sample blog post content.",
    };

    var result = await repo.ListBlogsAsync();

    return result;

});

app.Run();
