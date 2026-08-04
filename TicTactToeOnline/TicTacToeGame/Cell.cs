using TicTactToeOnline.TicTacToeGame.enums;

namespace TicTactToeOnline.TicTacToeGame;

public class Cell()
{
    private CellValue _value = CellValue.Empty;

    public void Set(CellValue value)
    {
        _value = value;
    }

    public CellValue Get()
    {
        return _value;
    }

    public void Clear()
    {
        _value = CellValue.Empty;
    }
}