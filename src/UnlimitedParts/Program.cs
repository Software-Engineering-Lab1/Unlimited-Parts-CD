var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Content("""
<!DOCTYPE html>
<html lang="ru">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Unlimited Parts</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background: #eef2f6;
            padding: 40px;
        }
        main {
            max-width: 700px;
            margin: auto;
            padding: 40px;
            background: white;
            border-radius: 12px;
        }
        h1 { color: #1452a0; }
    </style>
</head>
<body>
    <main>
        <h1>Unlimited Parts</h1>
        <h2>Лабораторная работа 4.2</h2>
        <p>Непрерывная интеграция и доставка (CI/CD).</p>
        <p>Версия: 1.0</p>
    </main>
</body>
</html>
""", "text/html; charset=utf-8"));

app.MapGet("/health", () => "OK");

app.Run();
