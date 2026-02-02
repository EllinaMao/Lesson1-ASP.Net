var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
/*Создайте минимальное API, которое:

Возвращает JSON-ответ с информацией о:

Путь запроса (Path)
Все query-параметры
(Query) Все заголовки (Headers)

Если в пути содержится /error, верните StatusCode = 500. В остальных случаях — StatusCode = 200.*/
app.Run(async context =>
{
    var request = context.Request;
    var response = context.Response;
    if (request.Path.Value?.Contains("/error") == true)
    {
        response.StatusCode = 500;
    }
    else
    {
        response.StatusCode = 200;
    }
    var result = new
    {
        Path = request.Path.Value,
        Query = request.Query.ToDictionary(q => q.Key, q => q.Value.ToString()),
        Headers = request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString())
    };
    response.ContentType = "application/json";
    
    await response.WriteAsJsonAsync(result);
});

app.Run();
