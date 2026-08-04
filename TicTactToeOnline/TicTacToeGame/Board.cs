using TicTactToeOnline.Response;
using TicTactToeOnline.TicTacToeGame.enums;

namespace TicTactToeOnline.TicTacToeGame;

public class Board
{
    private const int CellNumber = 9;

    private readonly Cell[] _board = new Cell[CellNumber];

    public Board()
    {
        for (int cellIndex = 0; cellIndex < _board.Length; cellIndex++)
        {
            _board[cellIndex] = new Cell();
        }
    }

    private static readonly int[][] WinLines =
    {
        [0, 1, 2], // top row
        [3, 4, 5], // mid row
        [6, 7, 8], // bot row
        [0, 3, 6], // left col
        [1, 4, 7], // mid col
        [2, 5, 8], // right col
        [0, 4, 8], // diagonal
        [2, 4, 6], // diagonal
    };

    public int[] GetBoard()
    {
        return GetBoardState.ToResponse(_board);
    }

    public bool IsFull()
    {
        return _board.All(c => c.Get() != CellValue.Empty);
    }

    public void SetCell(int index, CellValue value)
    {
        _board[index].Set(value);
    }

    public CellValue GetCell(int index)
    {
        return _board[index].Get();
    }

    public bool IsCellFree(int index)
    {
        return _board[index].Get() == CellValue.Empty;
    }

    public void ClearBoard()
    {
        foreach (var cell in _board)
        {
            cell.Clear();
        }
    }

    public bool CheckWinCondition()
    {
        var winCondition = false;
        foreach (var row in WinLines)
        {
            var firstCellValue = _board[row[0]].Get();
            foreach (var cell in row)
            {
                if (_board[cell].Get() == CellValue.Empty)
                {
                    winCondition = false;
                    break;
                }

                winCondition = _board[cell].Get() == firstCellValue;
                if (!winCondition) break;
            }

            if (!winCondition) continue;
            break;
        }

        return winCondition;
    }
}