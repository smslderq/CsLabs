using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public sealed class GameWorld
{
    private readonly char[,] _terrain;
    private readonly List<GameObject> _objects = new List<GameObject>();

    public int Width { get; }
    public int Height { get; }
    public IReadOnlyList<GameObject> Objects => _objects;

    private GameWorld(int width, int height, char[,] terrain)
    {
        Width = width;
        Height = height;
        _terrain = terrain;
    }

    public static GameWorld LoadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Файл мира не найден: {filePath}", filePath);
        }

        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
        if (lines.Length == 0)
        {
            throw new FormatException("Файл world.txt пуст.");
        }

        string[] sizeParts = lines[0].Trim().Split('|');
        if (sizeParts.Length != 2 ||
            !int.TryParse(sizeParts[0].Trim(), out int width) ||
            !int.TryParse(sizeParts[1].Trim(), out int height) ||
            width <= 0 || height <= 0)
        {
            throw new FormatException("Первая строка должна иметь формат width|height с положительными числами.");
        }

        if (lines.Length - 1 < height)
        {
            throw new FormatException($"Недостаточно строк карты: ожидалось {height}, получено {lines.Length - 1}.");
        }

        char[,] terrain = new char[height, width];
        GameWorld world = new GameWorld(width, height, terrain);

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];
            if (row.Length != width)
            {
                throw new FormatException($"Строка {y + 2} должна содержать ровно {width} символов.");
            }

            for (int x = 0; x < width; x++)
            {
                char ch = row[x];
                switch (ch)
                {
                    case '#':
                    case '.':
                        terrain[y, x] = ch;
                        break;

                    case 'P':
                        terrain[y, x] = '.';
                        world._objects.Add(new Player(x, y));
                        break;

                    case 'M':
                        terrain[y, x] = '.';
                        world._objects.Add(new Monster(x, y));
                        break;

                    case 'N':
                        terrain[y, x] = '.';
                        world._objects.Add(new Merchant(x, y));
                        break;

                    case 'C':
                        terrain[y, x] = '.';
                        world._objects.Add(new Chest(x, y));
                        break;

                    case 'D':
                        terrain[y, x] = '.';
                        world._objects.Add(new Door(x, y));
                        break;

                    default:
                        throw new FormatException($"Недопустимый символ '{ch}' в строке {y + 2}, столбце {x + 1}.");
                }
            }
        }

        return world;
    }

    public bool IsInside(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;

    public bool IsWalkableTerrain(int x, int y) => IsInside(x, y) && _terrain[y, x] != '#';

    public GameObject? GetObjectAt(int x, int y)
    {
        for (int i = 0; i < _objects.Count; i++)
        {
            if (_objects[i].X == x && _objects[i].Y == y)
            {
                return _objects[i];
            }
        }

        return null;
    }

    public void MoveObject(GameObject target, int newX, int newY)
    {
        if (target == null)
        {
            throw new ArgumentNullException(nameof(target));
        }

        if (!IsInside(newX, newY))
        {
            throw new ArgumentOutOfRangeException($"Координаты ({newX}, {newY}) выходят за пределы карты {Width}x{Height}.");
        }

        if (!IsWalkableTerrain(newX, newY))
        {
            throw new InvalidOperationException($"Нельзя переместить объект в ({newX}, {newY}): там стена '#'.");
        }

        GameObject? occupied = GetObjectAt(newX, newY);
        if (occupied != null && !ReferenceEquals(occupied, target))
        {
            throw new InvalidOperationException($"Клетка ({newX}, {newY}) уже занята объектом '{occupied.TypeName}'.");
        }

        target.MoveTo(newX, newY);
    }

    public string Render()
    {
        char[,] grid = new char[Height, Width];
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                grid[y, x] = _terrain[y, x];
            }
        }

        for (int i = 0; i < _objects.Count; i++)
        {
            GameObject obj = _objects[i];
            if (IsInside(obj.X, obj.Y))
            {
                grid[obj.Y, obj.X] = obj.Symbol;
            }
        }

        StringBuilder sb = new StringBuilder();
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                sb.Append(grid[y, x]);
            }

            if (y < Height - 1)
            {
                sb.AppendLine();
            }
        }

        return sb.ToString();
    }
}