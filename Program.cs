using System.Runtime.CompilerServices;
using static Board;

Board board = new Board();
Player p1 = new Player(CellType.X);
Player p2 = new Player(CellType.O);
TicTacToeGame game = new TicTacToeGame(p1, p2, board);
game.Run();
public class TicTacToeGame
{
    private readonly Board _board;
    private readonly Player _p1;
    private readonly Player _p2;
    public TicTacToeGame(Player p1, Player p2, Board board)
    {
        _board = board;
        _p1 = p1;
        _p2 = p2;
    }
    public void Run()
    {
   
        Player current = _p1;
        while (IsGameOver() == false)
        {
            Console.WriteLine($"It is {current.CellType}'s turn.");
            Location location = current.PickLocation(_board);
            _board.SetCellAt(location.Row, location.Column, current.CellType);
            _board.Draw();
            current = current == _p1 ? _p2 : _p1;
        }

        _board.Draw();
        if (IsDraw(_board))
        {
            Console.WriteLine("The game is a draw!");
        }
        else if (HasWon(_board, _p1.CellType))
        {
            Console.WriteLine($"{_p1.CellType} has won!");
        }
        else if (HasWon(_board, _p2.CellType))
        {
            Console.WriteLine($"{_p2.CellType} has won!");
        }


    }

    private bool IsGameOver()
    {
        if (HasWon(_board, CellType.X)) return true;
        if (HasWon(_board, CellType.O)) return true;
        if (IsDraw(_board)) return true;
        return false;
    }

    private bool IsDraw(Board board)
    {
        for (int row = 0; row < 3; row++)
            for (int column = 0; column < 3; column++)
                if (board.GetCellAt(row, column) == CellType.Empty)
                    return false;
        return true;
    }

    private bool HasWon(Board board, CellType celltype)
    {
        if (AreSame(board.GetCellAt(0, 0), board.GetCellAt(0, 1), board.GetCellAt(0, 2), celltype)) return true;
        if (AreSame(board.GetCellAt(1, 0), board.GetCellAt(1, 1), board.GetCellAt(1, 2), celltype)) return true;
        if (AreSame(board.GetCellAt(2, 0), board.GetCellAt(2, 1), board.GetCellAt(2, 2), celltype)) return true;

        if (AreSame(board.GetCellAt(0, 0), board.GetCellAt(1, 0), board.GetCellAt(2, 0), celltype)) return true;
        if (AreSame(board.GetCellAt(0, 1), board.GetCellAt(1, 1), board.GetCellAt(2, 1), celltype)) return true;
        if (AreSame(board.GetCellAt(0, 2), board.GetCellAt(1, 2), board.GetCellAt(2, 2), celltype)) return true;

        if (AreSame(board.GetCellAt(0, 0), board.GetCellAt(1, 1), board.GetCellAt(2, 2), celltype)) return true;
        if (AreSame(board.GetCellAt(0, 2), board.GetCellAt(1, 1), board.GetCellAt(2, 0), celltype)) return true;
        return false; 
    }

    private bool AreSame(CellType a, CellType b, CellType c, CellType d)
    {
        if (a == b && a == c && a == d)
        {
            return true;
        }
        return false;
    }


}
public class Player
{
    public CellType CellType { get;}
    public Player(CellType cellType)
    {
        CellType = cellType;
    }

    public Location PickLocation(Board board)
    {
        while (true)

        {
            Console.WriteLine("What square do you want to play in? ");
            int locationNumber = Convert.ToInt32(Console.ReadLine());
            Location location = locationNumber switch
            {
                1 => new Location(2, 0),
                2 => new Location(2, 1),
                3 => new Location(2, 2),
                4 => new Location(1, 0),
                5 => new Location(1, 1),
                6 => new Location(1, 2),
                7 => new Location(0, 0),
                8 => new Location(0, 1),
                9 => new Location(0, 2),

            };
            if (!board.IsOccupied(location)) return location;
            Console.WriteLine("That square is already taken.");
        }
    }
}

public class Location
{
    public int Row { get; }
    public int Column { get; }  
    public Location (int row, int column)
    {
        Row = row;
        Column = column;
    }
}

public class Board
{
    private readonly CellType[,] _cells = new CellType[3, 3];
    public CellType GetCellAt(int row, int column)
    {
        return _cells[row, column]; 
    }

    public bool SetCellAt(int row, int column, CellType celltype)
    {
        if (_cells[row, column] != CellType.Empty)
        {
            return false;
        }
        else
        {
            _cells[row, column] = celltype;
            return true;
        }
    }

    public bool IsOccupied(Location location) => _cells[location.Row, location.Column] != CellType.Empty;

    public void Draw()
    {
        
        Console.WriteLine($" {ToChar(_cells[0, 0])} | {ToChar(_cells[0, 1])} | {ToChar(_cells[0, 2])}");
        Console.WriteLine("---+---+---");
        Console.WriteLine($" {ToChar(_cells[1, 0])} | {ToChar(_cells[1, 1])} | {ToChar(_cells[1, 2])}");
        Console.WriteLine("---+---+---");
        Console.WriteLine($" {ToChar(_cells[2, 0])} | {ToChar(_cells[2, 1])} | {ToChar(_cells[2, 2])}");
        Console.WriteLine("---+---+---");

    }

    private char ToChar(CellType cellType) => cellType switch
    {
        CellType.Empty => ' ',
        CellType.X => 'X',
        CellType.O => 'O',
    };

}
    public enum CellType { Empty, X, O }