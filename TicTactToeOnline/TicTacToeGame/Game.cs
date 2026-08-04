using TicTactToeOnline.TicTacToeGame.enums;

namespace TicTactToeOnline.TicTacToeGame;

public class Game
{
    private readonly Board _board = new Board();
    private CellValue _currentPlayer;
    public bool IsGameOver = false;

    public Game()
    {
        _currentPlayer = CellValue.X;
    }
    
    public TurnResult ProgressTurn(int cellIndex)
    {
        if (IsGameOver)
            return TurnResult.GameAlreadyOver;

        if (!TryMove(cellIndex))
        {
            return TurnResult.InvalidMove;
        }

        if (_board.CheckWinCondition())
        {
            IsGameOver = true;
            return TurnResult.Win;
        }

        if (_board.IsFull())
        {
            IsGameOver = true;
            return TurnResult.Draw;
        }

        ChangePlayer();
        return TurnResult.Continue;
    }


    public int GetCurrentPlayer()
    {
        return (int)_currentPlayer;
    }

    public int[] GetFullBoard()
    {
        return _board.GetBoard();
    }
    
    private bool TryMove(int index)
    {
        if (_board.IsCellFree(index))
        {
            _board.SetCell(index, _currentPlayer);
            return true;
        }

        return false;
    }

    private void ChangePlayer()
    {
        _currentPlayer = _currentPlayer switch
        {
            CellValue.X => CellValue.O,
            CellValue.O => CellValue.X,
            _ => _currentPlayer
        };
    }

    public void ResetGame()
    {
        _board.ClearBoard();
        _currentPlayer = CellValue.X;
        IsGameOver = false;
    }
}