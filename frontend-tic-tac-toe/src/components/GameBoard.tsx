interface GameBoardProps {
    board: (string|null)[];
    changeBoard: (value: (string|null)[]) => void;
    currentPlayer: string;
    changeCurrentPlayer: () => void;
}


export default function GameBoard({board, changeBoard, currentPlayer, changeCurrentPlayer}: GameBoardProps) {
    const handleCellButtonClick = (location: number) => {
        console.log(`Cell ${location} clicked!`);
        if (board[location] !== null) return;

        const next = [...board];
        next[location] = currentPlayer;

        changeBoard(next);
        changeCurrentPlayer();

    }

    return (
        <div className={"grid-container"}>
            <button className={"cell-button"} onClick={() => handleCellButtonClick(0)}>{board[0]}</button>
            <button className={"cell-button"} onClick={() => handleCellButtonClick(1)}>{board[1]}</button>
            <button className={"cell-button"} onClick={() => handleCellButtonClick(2)}>{board[2]}</button>
            <button className={"cell-button"} onClick={() => handleCellButtonClick(3)}>{board[3]}</button>
            <button className={"cell-button"} onClick={() => handleCellButtonClick(4)}>{board[4]}</button>
            <button className={"cell-button"} onClick={() => handleCellButtonClick(5)}>{board[5]}</button>
            <button className={"cell-button"} onClick={() => handleCellButtonClick(6)}>{board[6]}</button>
            <button className={"cell-button"} onClick={() => handleCellButtonClick(7)}>{board[7]}</button>
            <button className={"cell-button"} onClick={() => handleCellButtonClick(8)}>{board[8]}</button>
        </div>
    );
}