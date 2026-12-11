using System;
using System.IO;
using System.Text;

public sealed class Map
{
    private Cell[,] _cells;
    private Cell[,]? _savedCells;

    public int Width { get; private set; }
    public int Height { get; private set; }
    public bool HasSavedState => _savedCells != null;

    public Map(int width, int height, char defaultSymbol = Cell.Ground)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentOutOfRangeException("Ширина и высота карты должны быть больше нуля.");
        }

        Width = width;
        Height = height;
        _cells = new Cell[height, width];
        Fill(defaultSymbol);
    }

    public static Map LoadFromFile(string filePath)
    {
        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length == 0)
        {
            throw new FormatException("Файл карты пуст.");
        }

        string[] sizeParts = lines[0].Trim().Split('|');
        if (sizeParts.Length != 2 ||
            !int.TryParse(sizeParts[0].Trim(), out int width) ||
            !int.TryParse(sizeParts[1].Trim(), out int height) ||
            width <= 0 || height <= 0)
        {
            throw new FormatException("Первая строка должна быть в формате width|height с положительными числами.");
        }

        if (lines.Length - 1 < height)
        {
            throw new FormatException($"Недостаточно строк карты: ожидалось {height}, получено {lines.Length - 1}.");
        }

        Map map = new Map(width, height, Cell.Ground);
        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];
            if (row.Length != width)
            {
                throw new FormatException($"Строка {y + 2} должна содержать ровно {width} символов.");
            }

            for (int x = 0; x < width; x++)
            {
                map.SetCell(new Position(x, y), new Cell(row[x]));
            }
        }

        return map;
    }

    public bool IsInside(Position position) =>
        position.X >= 0 && position.X < Width && position.Y >= 0 && position.Y < Height;

    public Cell GetCell(Position position)
    {
        ValidatePosition(position);
        return _cells[position.Y, position.X];
    }

    public void SetCell(Position position, Cell cell)
    {
        ValidatePosition(position);
        _cells[position.Y, position.X] = cell;
    }

    public void Fill(char symbol)
    {
        Cell fillCell = new Cell(symbol);
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                _cells[y, x] = fillCell;
            }
        }
    }

    public void SaveState()
    {
        _savedCells = CloneGrid(_cells);
    }

    public void RestoreState()
    {
        if (_savedCells == null)
        {
            throw new InvalidOperationException("Сохранённое состояние отсутствует.");
        }

        Height = _savedCells.GetLength(0);
        Width = _savedCells.GetLength(1);
        _cells = CloneGrid(_savedCells);
    }

    public string Render(Player? player = null)
    {
        StringBuilder sb = new StringBuilder();
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                Position currentPos = new Position(x, y);
                if (player.HasValue && player.Value.Position.X == x && player.Value.Position.Y == y)
                {
                    sb.Append(player.Value.Symbol);
                }
                else
                {
                    char symbol = _cells[y, x].Symbol;
                    sb.Append(symbol == Cell.PlayerSymbol ? Cell.Ground : symbol);
                }
            }

            if (y < Height - 1)
            {
                sb.AppendLine();
            }
        }

        return sb.ToString();
    }

    private void ValidatePosition(Position position)
    {
        if (!IsInside(position))
        {
            throw new ArgumentOutOfRangeException(nameof(position), $"Координаты {position} выходят за пределы карты {Width}x{Height}.");
        }
    }

    private static Cell[,] CloneGrid(Cell[,] source)
    {
        int rows = source.GetLength(0);
        int cols = source.GetLength(1);
        Cell[,] copy = new Cell[rows, cols];

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                copy[y, x] = source[y, x];
            }
        }

        return copy;
    }
}