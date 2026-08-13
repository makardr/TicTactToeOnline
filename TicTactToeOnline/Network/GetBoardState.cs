using TicTactToeOnline.TicTacToeGame;

namespace TicTactToeOnline.Response;

record GetBoardState(int[] Board, int CurrentPlayer)
{
    public static int[] ToResponse(Cell[] board)
    {
        var boardState = new int[9];
        for (int cell = 0; cell < 9; cell++)
        {
            boardState[cell] = (int)board[cell].Get();
        }
        
        return boardState;
    }
}