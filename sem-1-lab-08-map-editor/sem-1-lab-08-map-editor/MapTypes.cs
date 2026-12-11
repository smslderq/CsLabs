using System;

public readonly struct Position
{
    public int X { get; }
    public int Y { get; }

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }

    public Position Offset(int dx, int dy) => new Position(X + dx, Y + dy);

    public override string ToString() => $"({X}, {Y})";
}

public readonly struct Cell
{
    public const char Wall = '#';
    public const char Ground = '.';
    public const char Water = 'W';
    public const char PlayerSymbol = 'P';

    public char Symbol { get; }

    public Cell(char symbol)
    {
        if (!IsValidSymbol(symbol))
        {
            throw new ArgumentException($"Недопустимый символ клетки: '{symbol}'.", nameof(symbol));
        }

        Symbol = symbol;
    }

    public static bool IsValidSymbol(char symbol) =>
        symbol == Wall || symbol == Ground || symbol == Water || symbol == PlayerSymbol;

    public bool IsWalkable => Symbol == Ground || Symbol == PlayerSymbol;

    public override string ToString() => Symbol.ToString();
}

public struct Player
{
    public Position Position { get; set; }
    public char Symbol { get; }

    public Player(Position position, char symbol = Cell.PlayerSymbol)
    {
        Position = position;
        Symbol = symbol;
    }

    public void MoveTo(Position newPosition)
    {
        Position = newPosition;
    }
}