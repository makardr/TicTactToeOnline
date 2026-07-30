import boardGetResponse from "../response/boardGetResponse";
import {Move} from "../types/move";
import {Player} from "../types/player";

export default function transformBoardResponse(response: boardGetResponse): { board: Move[], player: Player } {
    const board: Move[] = response.board.map((item): Move => {
        if (item === 1) return "O";
        if (item === 2) return "X";
        return null;
    });
    let player: Player;
    if (response.currentPlayer === 1) {
        player = "O";
    } else if (response.currentPlayer === 2) {
        player = "X";
    } else {
        player = null;
    }
    return {board, player}
}