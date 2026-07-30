using TicTactToeOnline.TicTacToeGame;

namespace TicTactToeOnline.Response;

record PostMove(int Move)
{
    public static CellValue TransformToCell(int move)
    {
        return (CellValue)move;
    }
}