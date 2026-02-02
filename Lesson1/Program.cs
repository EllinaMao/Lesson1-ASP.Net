var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.Run(async context =>
{
    const int secretNumber = 7;
    const string secretKey = "letmein";
    const string requredPath = "/guess";
   


    var request = context.Request;
    var response = context.Response;

    if (request.Path != requredPath)
    {
        response.StatusCode = 404;
        var message = HtmlPageGenerator.CreateBody("The requested page was not found");
        await response.WriteAsync(HtmlPageGenerator.GenerateHtmlPage(message, "Error"));
        return;
    }
    if (!request.Headers.TryGetValue("X-Secret-Key", out var providedKey) || providedKey != secretKey)
    {
        response.StatusCode = 401;
        var message = HtmlPageGenerator.CreateBody("Unauthorized: Invalid or missing X-Secret-Key");
        await response.WriteAsync(HtmlPageGenerator.GenerateHtmlPage(message, "Error"));
        return;
    }
    if (request.Path != requredPath)
    {
        response.StatusCode = 404;
        var message = HtmlPageGenerator.CreateBody("The requested page was not found");
        await response.WriteAsync(HtmlPageGenerator.GenerateHtmlPage(message, "Error"));
        return;
    }
    var guessString = request.Query["guess"].ToString();
    if (!int.TryParse(guessString, out int guessedNumber))
    {
        response.StatusCode = 400;
        var message = HtmlPageGenerator.CreateBody("Bad Request: 'guess' query parameter is missing or invalid");
        await response.WriteAsync(HtmlPageGenerator.GenerateHtmlPage(message, "Error"));
        return;
    }
    if (guessedNumber == secretNumber)
    {
        response.StatusCode = 200;
        var message = HtmlPageGenerator.CreateBody("Congratulations! You guessed the number.");
        await response.WriteAsync(HtmlPageGenerator.GenerateHtmlPage(message, "Success"));
    }
    else
    {
        response.StatusCode = 400;
        var message = HtmlPageGenerator.CreateBody("Sorry, that's not the correct number. Try again!");
        await response.WriteAsync(HtmlPageGenerator.GenerateHtmlPage(message, "Try Again"));
    }

});

app.Run();

/*
 
Создайте приложение Minimal Api, которое будет принимать HTTP-запросы, и проверять, угадал ли пользователь задуманное число (например, 7).

Проверка происходит по таким условиям:

1) Пользователь должен отправить число через query-параметр ?guess=...
2) В заголовке X-Secret-Key должен быть задан ключ доступа (например: letmein)
3) Если путь запроса (Path) не равен /guess, возвращается 404
4) В ответе возвращается статус-код:

200 - если число угадано 
400 - если не угадано 
401 - если отсутствует или неверный X-Secret-Key 
404 - если путь не /guess

 */

