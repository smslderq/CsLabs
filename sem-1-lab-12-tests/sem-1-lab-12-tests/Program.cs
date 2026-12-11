using System;
using System.IO;
using System.Text;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        try
        {
            string filePath = Path.Combine(AppContext.BaseDirectory, "world.txt");
            GameWorld world = GameWorld.LoadFromFile(filePath);
            RunMenu(world);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is FormatException || ex is ArgumentException || ex is InvalidOperationException)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
            Console.WriteLine("Нажмите Enter для выхода.");
            Console.ReadLine();
        }
    }

    private static void RunMenu(GameWorld world)
    {
        GameObject? selectedObject = null;

        while (true)
        {
            PrintMenu(selectedObject);
            Console.Write("Выберите команду: ");
            string? input = Console.ReadLine()?.Trim();
            Console.WriteLine();

            try
            {
                switch (input)
                {
                    case "1":
                        Console.WriteLine(world.Render());
                        break;

                    case "2":
                        selectedObject = SelectObject(world);
                        if (selectedObject != null)
                        {
                            Console.WriteLine(selectedObject.GetInfo());
                        }
                        break;

                    case "3":
                        selectedObject = EnsureSelectedObject(world, selectedObject);
                        if (selectedObject != null)
                        {
                            int newX = ReadInt("Введите новую координату X: ");
                            int newY = ReadInt("Введите новую координату Y: ");
                            world.MoveObject(selectedObject, newX, newY);
                            Console.WriteLine("Объект перемещён. Обновлённая карта:");
                            Console.WriteLine(world.Render());
                        }
                        break;

                    case "4":
                        selectedObject = EnsureSelectedObject(world, selectedObject);
                        if (selectedObject != null)
                        {
                            ModifyObjectState(selectedObject);
                            Console.WriteLine("Обновлённая информация об объекте:");
                            Console.WriteLine(selectedObject.GetInfo());
                        }
                        break;

                    case "0":
                        Console.WriteLine("Выход из программы.");
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда. Введите число от 0 до 4.");
                        break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine();
        }
    }

    private static void PrintMenu(GameObject? selectedObject)
    {
        if (selectedObject != null)
        {
            Console.WriteLine($"Выбранный объект: {selectedObject.TypeName} ({selectedObject.X}, {selectedObject.Y})");
        }

        Console.WriteLine("1 - Показать карту");
        Console.WriteLine("2 - Выбрать объект");
        Console.WriteLine("3 - Переместить объект");
        Console.WriteLine("4 - Изменить состояние объекта");
        Console.WriteLine("0 - Выход");
    }

    private static GameObject? SelectObject(GameWorld world)
    {
        int x = ReadInt("Введите координату X: ");
        int y = ReadInt("Введите координату Y: ");

        if (!world.IsInside(x, y))
        {
            Console.WriteLine("Координаты выходят за пределы карты.");
            return null;
        }

        GameObject? obj = world.GetObjectAt(x, y);
        if (obj == null)
        {
            Console.WriteLine($"По координатам ({x}, {y}) игровой объект отсутствует.");
            return null;
        }

        return obj;
    }

    private static GameObject? EnsureSelectedObject(GameWorld world, GameObject? current)
    {
        if (current != null && world.GetObjectAt(current.X, current.Y) == current)
        {
            return current;
        }

        Console.WriteLine("Сначала выберите объект на карте.");
        return SelectObject(world);
    }

    // Downcast через pattern matching в switch
    private static void ModifyObjectState(GameObject obj)
    {
        switch (obj)
        {
            case Player player:
                Console.WriteLine("1 - Получить урон\n2 - Восстановить здоровье");
                string? playerAction = Console.ReadLine()?.Trim();
                if (playerAction == "1")
                {
                    int dmg = ReadInt("Введите величину урона: ");
                    player.TakeDamage(dmg);
                }
                else if (playerAction == "2")
                {
                    int heal = ReadInt("Введите величину лечения: ");
                    player.Heal(heal);
                }
                else
                {
                    Console.WriteLine("Неизвестное действие.");
                }
                break;

            case Monster monster:
                int monsterDmg = ReadInt("Введите величину урона по монстру: ");
                monster.TakeDamage(monsterDmg);
                break;

            case Chest chest:
                chest.ToggleOpen();
                Console.WriteLine(chest.IsOpen ? "Сундук открыт." : "Сундук закрыт.");
                break;

            case Door door:
                door.ToggleOpen();
                Console.WriteLine(door.IsOpen ? "Дверь открыта." : "Дверь закрыта.");
                break;

            case Merchant merchant:
                int newGold = ReadInt("Введите новое количество золота торговца: ");
                merchant.SetGold(newGold);
                break;

            default:
                Console.WriteLine("Для этого объекта нет доступных действий.");
                break;
        }
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? raw = Console.ReadLine()?.Trim();
            if (int.TryParse(raw, out int value))
            {
                return value;
            }

            Console.WriteLine("Введите целое число.");
        }
    }
}