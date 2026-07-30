import postData from "./hooks/postData";
import movePostRequest from "./response/movePostRequest";

interface GameBoardProps {
    board: (string | null)[];
    trigger: () => Promise<void>;
}

const numbers = [0, 1, 2, 3, 4, 5, 6, 7, 8];

export default function GameBoard({board, trigger}: GameBoardProps) {
    const handleCellButtonClick = (location: number) => {
        console.log(`Cell ${location} clicked!`);
        const request: movePostRequest = {move: location}
        postData("http://localhost:5094/makemove", request).then(async () => {
            await trigger();
        }).catch((error) => console.error(error));
    }

    return (
        <div className={"grid-container"}>
            {numbers.map((number) => (
                <button key={number} className={"cell-button"}
                        onClick={() => handleCellButtonClick(number)}>{board[number]}</button>
            ))}
        </div>
    );
}