namespace TicTactToeOnline.TicTacToeGame;

public class Game
{
    private readonly Board _board = new Board();
    private CellValue _currentPlayer;
    private bool _winCondition = false;

    public Game()
    {
        _currentPlayer = CellValue.X;
    }

    public int GetCurrentPlayer()
    {
        return (int)_currentPlayer;
    }

    public int[] GetFullBoard()
    {
        return _board.GetBoard();
    }

    public void MakeMove(int index)
    {
        _board.SetCell(index, _currentPlayer);
        _winCondition = _board.CheckWinCondition();
        if (!_winCondition)
        {
            ChangePlayer();
        }
    }

    public (bool, CellValue) IsGameOver()
    {
        if (_winCondition)
        {
            return (_winCondition, _currentPlayer);
        }
        else
        {
            return (_winCondition, CellValue.Empty);
        }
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
    }
}