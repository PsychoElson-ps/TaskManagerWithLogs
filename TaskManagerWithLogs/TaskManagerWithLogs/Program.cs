using Microsoft.Extensions.Logging;

namespace TaskManagerWithLogs;

class Program
{
    static ILogger? _logger;
    static TaskManager? _taskManager;

    static void Main(string[] args)
    {
        using ILoggerFactory factory = LoggerFactory.Create(builder =>
        {
            builder
                .AddConsole()
                .SetMinimumLevel(LogLevel.Trace);
        });

        _logger = factory.CreateLogger("TaskManager");
        _taskManager = new TaskManager(_logger);

        _logger.LogInformation("[INFO] Программа TaskManager запущена");

        Console.WriteLine("Добро пожаловать в TaskManager!");
        Console.WriteLine("Доступные команды: add, remove, list, exit");

        while (true)
        {
            Console.Write("\nВведите команду: ");
            string? command = Console.ReadLine();

            if (string.IsNullOrEmpty(command))
                continue;

            command = command.ToLower();

            if (command == "exit")
            {
                _logger.LogInformation("[INFO] Завершение работы программы");
                break;
            }
            else if (command == "add")
            {
                _taskManager?.AddTask();
            }
            else if (command == "remove")
            {
                _taskManager?.RemoveTask();
            }
            else if (command == "list")
            {
                _taskManager?.ListTasks();
            }
            else
            {
                Console.WriteLine("Неизвестная команда");
            }
        }
    }
}

public class TaskManager
{
    private readonly ILogger _logger;
    private List<string> _tasks = new List<string>();

    public TaskManager(ILogger logger)
    {
        _logger = logger;
    }

    public void AddTask()
    {
        _logger.LogTrace("[TRACE] Начало операции AddTask");

        Console.Write("Введите название задачи: ");
        string? taskName = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(taskName))
        {
            _tasks.Add(taskName);
            _logger.LogInformation($"[INFO] Задача \"{taskName}\" успешно добавлена");
        }
        else
        {
            _logger.LogError("[ERROR] Название задачи не может быть пустым");
        }

        _logger.LogTrace("[TRACE] Конец операции AddTask");
    }

    public void ListTasks()
    {
        _logger.LogInformation($"[INFO] Всего задач: {_tasks.Count}");

        if (_tasks.Count == 0)
        {
            Console.WriteLine("Список задач пуст");
        }
        else
        {
            for (int i = 0; i < _tasks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_tasks[i]}");
            }
        }
    }

    public void RemoveTask()
    {
        _logger.LogTrace("[TRACE] Начало операции RemoveTask");

        Console.Write("Введите название задачи для удаления: ");
        string? taskName = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(taskName) && _tasks.Contains(taskName))
        {
            _tasks.Remove(taskName);
            _logger.LogInformation($"[INFO] Задача \"{taskName}\" успешно удалена");
        }
        else
        {
            _logger.LogError($"[ERROR] Задача \"{taskName}\" не найдена");
        }

        _logger.LogTrace("[TRACE] Конец операции RemoveTask");
    }
}