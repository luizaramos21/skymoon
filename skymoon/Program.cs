using skymoon.Models;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.WebHost.UseUrls("http://0.0.0.0:8000");

var app = builder.Build();

app.UseCors("AllowAll");

Funcionario[] funcionarios = new Funcionario[100];
int totalFuncionarios = 0;

app.MapGet("/", () =>
{
    return Results.Ok("API SkyMoon funcionando com sucesso!");
});

app.MapPost("/funcionario", (JsonElement body) =>
{
    if (totalFuncionarios >= funcionarios.Length)
    {
        return Results.BadRequest(new
        {
            mensagem = "Limite de funcionários atingido."
        });
    }

    Funcionario funcionario = new Funcionario();

    funcionario.Id = Random.Shared.Next(1000, 9999);
    funcionario.Nome = body.GetProperty("nome").GetString();
    funcionario.Idade = body.GetProperty("idade").GetInt32();
    funcionario.Cargo = body.GetProperty("cargo").GetString();
    funcionario.Departamento = body.GetProperty("departamento").GetString();
    funcionario.Salario = body.GetProperty("salario").GetDouble();

    funcionarios[totalFuncionarios] = funcionario;
    totalFuncionarios++;

    return Results.Ok(new
    {
        funcionario
    });
});

app.MapGet("/funcionario", () =>
{
    Funcionario[] funcionariosCadastrados = new Funcionario[totalFuncionarios];

    for (int i = 0; i < totalFuncionarios; i++)
    {
        funcionariosCadastrados[i] = funcionarios[i];
    }

    return Results.Ok(new
    {
        funcionariosCadastrados
    });
});

app.MapPut("/funcionario/{id}", (int id, JsonElement body) =>
{
    for (int i = 0; i < totalFuncionarios; i++)
    {
        if (funcionarios[i].Id == id)
        {
            funcionarios[i].Nome = body.GetProperty("nome").GetString();
            funcionarios[i].Idade = body.GetProperty("idade").GetInt32();
            funcionarios[i].Cargo = body.GetProperty("cargo").GetString();
            funcionarios[i].Departamento = body.GetProperty("departamento").GetString();
            funcionarios[i].Salario = body.GetProperty("salario").GetDouble();

            return Results.Ok(new
            {
                funcionario = funcionarios[i]
            });
        }
    }

    return Results.NotFound(new
    {
        message = "Funcionário não encontrado."
    });
});
app.MapPatch("/funcionario/{id}", (int id, JsonElement body) =>
{
    double novoSalario = body.GetProperty("salario").GetDouble();

    for (int i = 0; i < totalFuncionarios; i++)
    {
        if (funcionarios[i].Id == id)
        {
            funcionarios[i].Salario = novoSalario;

            return Results.Ok(new
            {
                funcionario = funcionarios[i]
            });
        }
    }

    return Results.NotFound(new
    {
        message = "Funcionário não encontrado."
    });
});

app.MapDelete("/funcionario/{id}", (int id) =>
{
    for (int i = 0; i < totalFuncionarios; i++)
    {
        if (funcionarios[i].Id == id)
        {
            Funcionario funcionarioDeletado = funcionarios[i];

            for (int j = i; j < totalFuncionarios - 1; j++)
            {
                funcionarios[j] = funcionarios[j + 1];
            }

            totalFuncionarios--;

            return Results.Ok(new
            {
                mensagem = "Funcionário deletado.",
                funcionario = funcionarioDeletado
            });
        }
    }

    return Results.NotFound(new
    {
        message = "Funcionário não encontrado."
    });
});

app.MapGet("/funcionario/departamento/busca", (string departamento) =>
{
    Funcionario[] funcionariosEncontrados = new Funcionario[totalFuncionarios];
    int totalEncontrados = 0;

    for (int i = 0; i < totalFuncionarios; i++)
    {
        if (funcionarios[i].Departamento.ToLower() == departamento.ToLower())
        {
            funcionariosEncontrados[totalEncontrados] = funcionarios[i];
            totalEncontrados++;
        }
    }

    if (totalEncontrados > 0)
    {
        Funcionario[] resultadoFinal = new Funcionario[totalEncontrados];

        for (int i = 0; i < totalEncontrados; i++)
        {
            resultadoFinal[i] = funcionariosEncontrados[i];
        }

        return Results.Ok(new
        {
            departamento,
            funcionarios = resultadoFinal
        });
    }

    return Results.NotFound(new
    {
        message = "Nenhum funcionário foi encontrado para o departamento."
    });
});

app.MapGet("/funcionario/busca", (string nome) =>
{
    Funcionario[] funcionariosEncontrados = new Funcionario[totalFuncionarios];
    int totalEncontrados = 0;

    for (int i = 0; i < totalFuncionarios; i++)
    {
        if (funcionarios[i].Nome.ToLower() == nome.ToLower())
        {
            funcionariosEncontrados[totalEncontrados] = funcionarios[i];
            totalEncontrados++;
        }
    }

    if (totalEncontrados > 0)
    {
        Funcionario[] resultadoFinal = new Funcionario[totalEncontrados];

        for (int i = 0; i < totalEncontrados; i++)
        {
            resultadoFinal[i] = funcionariosEncontrados[i];
        }

        return Results.Ok(new
        {
            nome,
            funcionarios = resultadoFinal
        });
    }

    return Results.NotFound(new
    {
        message = "Nenhum funcionário tem esse nome."
    });
});

app.Run();

