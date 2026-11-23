using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using StelexarasApp.DataAccess;
using StelexarasApp.DataAccess.Helpers;
using StelexarasApp.DataAccess.Repositories;
using StelexarasApp.DataAccess.Repositories.IRepositories;
using StelexarasApp.Library.Dtos;
using StelexarasApp.Library.Dtos.People.Children;
using StelexarasApp.Library.Dtos.People.Staff;
using StelexarasApp.Library.Models.Atoma;
using StelexarasApp.Library.Models.Atoma.Children;
using StelexarasApp.Library.Models.Atoma.Staff;
using StelexarasApp.Library.Models.Logs;
using StelexarasApp.Services.Interfaces;
using StelexarasApp.Services.Interfaces.People;
using StelexarasApp.Services.IServices;
using StelexarasApp.Services.Mappers;
using StelexarasApp.Services.Services;
using StelexarasApp.Services.Validators;
using System.Text.RegularExpressions;

namespace StelexarasApp.ClientApp;

class Program
{
    private static HubConnection connection = null!;

    private static async Task Main(string[] args)
    {
        ConfigureSignalRConnection();

        var serviceProvider = ConfigureServices();

        await StartSignalRConnection();

        var mapper = serviceProvider.GetRequiredService<IMapper>();

        int choice = GetPersonTypeChoice();
        await HandlePersonCreation(choice, serviceProvider);
    }

    private static async Task HandlePersonCreation(int choice, ServiceProvider serviceProvider)
    {
        var _childService = serviceProvider.GetService<IChildrenService>();
        var _stelexiService = serviceProvider.GetService<IStaffService>();

        if (_childService == null || _stelexiService == null)
        {
            Console.WriteLine("Required services are not available.");
            return;
        }

        switch (choice)
        {
            case 1:
                await CreateChild(_childService, 0);
                break;
            case 2:
                await CreateChild(_childService, 1);
                break;
            case 3:
                var newOmadarxis = new CreateStelexosRequest()
                {
                    Age = 0,
                    LastName = GetPersonName(),
                    Thesi = Thesi.Omadarxis,
                    Sex = GetPersonSex(),
                    Tel = "123456789",
                    PlaceName = "Test Xwros",
                };
                var res = await _stelexiService.CreateStelexos(newOmadarxis);
                if (res.IsSuccess)
                {
                    await connection.InvokeAsync("SendMessage", "ConsoleApp", $"New omadarxis created: {newOmadarxis.LastName}");
                    Console.WriteLine("Stelexos created");
                }
                else
                    Console.WriteLine("Failed to create Stelexos.");
                break;
            case 4:
                var newKoinotarxis = new CreateStelexosRequest()
                {
                    Age = 0,
                    LastName = GetPersonName(),
                    Sex = GetPersonSex(),
                    Thesi = Thesi.Koinotarxis,
                    Tel = "123456789",
                    PlaceName = "Test Xwros",
                };
                var rest = await _stelexiService.CreateStelexos(newKoinotarxis);
                if (rest.IsSuccess)
                {
                    await connection.InvokeAsync("SendMessage", "ConsoleApp", $"New koinotarxis created: {newKoinotarxis.LastName}");
                    Console.WriteLine("Stelexos created");
                }
                else
                    Console.WriteLine("Failed to create Stelexos.");
                break;
            case 5:
                var newTomearxis = new CreateStelexosRequest()
                {
                    Age = 0,
                    LastName = GetPersonName(),
                    Sex = GetPersonSex(),
                    Tel = "123456789",
                    Thesi = Thesi.Tomearxis,
                    PlaceName = "Test Xwros",
                };
                var resTomearxis = await _stelexiService.CreateStelexos(newTomearxis);
                if (resTomearxis.IsSuccess)
                {
                    await connection.InvokeAsync("SendMessage", "ConsoleApp", $"New tomearxis created: {newTomearxis.LastName}");
                    Console.WriteLine("Stelexos created");
                }
                else
                    Console.WriteLine("Failed to create Stelexos.");
                break;
            case 6:
                var newEkpaideutis = new CreateStelexosRequest()
                {
                    Age = 0,
                    LastName = GetPersonName(),
                    Sex = GetPersonSex(),
                    Tel = "123456789",
                    PlaceName = "Test Xwros",
                };
                var resEkpaideutis = await _stelexiService.CreateStelexos(newEkpaideutis);
                if (resEkpaideutis.IsSuccess)
                {
                    await connection.InvokeAsync("SendMessage", "ConsoleApp", $"New ekpaideutis created: {newEkpaideutis.LastName}");
                    Console.WriteLine("Stelexos created");
                }
                else
                    Console.WriteLine("Failed to create Stelexos.");
                break;
            default:
                LogFileWriter.WriteToLog("Invalid choice", System.Reflection.MethodBase.GetCurrentMethod()!.Name, ErrorType.DbError);
                break;
        }
    }

    private static async Task CreateChild(IChildrenService childService, int typeOfChild)
    {
        var newChild = CreateChildFromUserInput(typeOfChild);
        var createKataskinotisRequest = new CreateChildRequest()
        {
            Age = newChild.Age,
            FirstName = newChild.FirstName,
            LastName = newChild.LastName,
            ChildType = newChild.ChildType,
            IsOnLeave = false,
            Sex = Sex.Male,
            HouseName = newChild.HouseName
        };

        var resChild = await childService.CreateChildInService(createKataskinotisRequest);
        if (resChild.IsSuccess)
        {
            await connection.InvokeAsync("SendMessage", "ConsoleApp", $"New Child created: {newChild.LastName}");
            Console.WriteLine("Child created");
        }
        else
            Console.WriteLine("Failed to create Child.");
    }

    private static int GetPersonTypeChoice()
    {
        Console.WriteLine("What type of person do you want to create?");
        Console.WriteLine("1 for Child");
        Console.WriteLine("2 for Ekpaideuomenos");
        Console.WriteLine("3 for Omadarxis");
        Console.WriteLine("4 for Koinotarxis");
        Console.WriteLine("5 for Tomearxis");
        Console.WriteLine("6 for Ekpaideutis");

        int choice;
        while (true)
        {
            Console.Write("Enter your choice (1-6): ");
            if (int.TryParse(Console.ReadLine(), out choice) && choice >= 1 && choice <= 6)
                break;
            Console.WriteLine("Invalid choice. Please enter a number between 1 and 6.");
        }

        return choice;
    }

    private static async Task StartSignalRConnection()
    {
        try
        {
            await connection.StartAsync();
            Console.WriteLine("SignalR connection established.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"SignalR connection failed: {ex.Message}. Continuing without SignalR...");
        }
    }

    private static ServiceProvider ConfigureServices() => new ServiceCollection()
        .AddDbContext<AppDbContext>()
        .AddLogging()
        //.AddAutoMapper(typeof(Program))
        .AddAutoMapper(cfg => cfg.AddProfile<ExpenseMappingProfile>())
        .AddTransient<IValidator<DutyDtoBase>, DutyValidator>()
        .AddTransient<IValidator<StaffDtoBase>, StaffValidator>()
        .AddTransient<IValidator<ChildDtoBase>, ChildValidator>()
        .AddScoped<IChildrenService, ChildrenService>()
        .AddScoped<IDutyService, DutyService>()
        .AddScoped<IExpenseService, ExpenseService>()
        .AddScoped<ITeamsService, TeamsService>()
        .AddTransient<IStaffService, StaffService>()
        .AddScoped<IStaffRepository, StaffRepository>()
        .AddScoped<IChildRepository, ChildRepository>()
        .AddSingleton<LogFileWriter>()
        .BuildServiceProvider();

    private static void ConfigureSignalRConnection()
    {
        connection = new HubConnectionBuilder()
            .WithUrl("http://localhost:5000/myhub")
            .WithAutomaticReconnect()
            .Build();

        connection.Closed += async (error) =>
        {
            Console.WriteLine("SignalR connection closed.");
            await Task.Delay(new Random().Next(0, 5) * 1000);
            try
            {
                await connection.StartAsync();
                Console.WriteLine("SignalR reconnected.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Reconnection failed: {ex.Message}");
            }
        };
    }

    private static ChildDtoBase CreateChildFromUserInput(int typeOfChild) => new()
    {
        LastName = GetPersonName(),
        Age = GetPersonAge(),
        ChildType = (ChildType)(typeOfChild - 1),
        IsOnLeave = false,
        Sex = GetPersonSex()
    };

    private static Sex GetPersonSex()
    {
        while (true)
        {
            Console.Write("Enter person sex: 1 for male, 2 for female: ");
            var sex = Console.ReadLine();
            if (!string.IsNullOrEmpty(sex) && int.TryParse(sex, out _))
            {
                var sexInt = int.Parse(sex);
                if (sexInt == 2)
                    return Sex.Female;
                else if (sexInt == 1)
                    return Sex.Male;
                else
                    Console.WriteLine("Invalid sex value. Please enter a valid number value, 1 or 2.");
            }
            Console.WriteLine("Invalid sex value. Please enter a valid number value, 1 or 2.");
        }
    }

    private static string GetPersonName()
    {
        while (true)
        {
            Console.Write("Enter Full Name: ");
            var fullName = Console.ReadLine();
            if (!string.IsNullOrEmpty(fullName) && Regex.IsMatch(fullName, @"^[a-zA-Z]+\s[a-zA-Z]+$"))
            {
                return fullName;
            }
            Console.WriteLine("Invalid full name. Please enter a valid full name with two words and no digits or special characters.");
        }
    }

    private static int GetPersonAge()
    {
        while (true)
        {
            Console.Write("Enter person age: ");
            var age = Console.ReadLine();
            if (!string.IsNullOrEmpty(age) && int.TryParse(age, out _))
            {
                var ageNumber = int.Parse(age);
                if (ageNumber >= 6 && ageNumber < 16)
                    return ageNumber;
                else
                    Console.WriteLine("Invalid age. Please enter a valid age between 6 and 16.");
            }
            else
                Console.WriteLine("Invalid input. Please enter a valid age with digits.");
        }
    }
}

