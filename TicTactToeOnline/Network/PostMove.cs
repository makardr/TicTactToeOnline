using TicTactToeOnline.TicTacToeGame;
using TicTactToeOnline.TicTacToeGame.enums;

namespace TicTactToeOnline.Response;

record PostMove(int Move)
{
    public static CellValue TransformToCell(int move)
    {
        return (CellValue)move;
    }
}