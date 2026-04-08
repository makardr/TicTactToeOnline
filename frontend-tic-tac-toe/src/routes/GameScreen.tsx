import {useNavigate} from "react-router-dom";
import GameOverModal from "../components/GameOverModal";
import {useState} from "react";
import GameBoard from "../components/GameBoard";

export default function GameScreen() {
    const boardDefaultState = [null, null, null, null, null, null, null, null, null];
    const navigate = useNavigate();
    const [isGameOver, setIsGameOver] = useState(false);
    const [board, setBoard] = useState<string[] | null[]>(boardDefaultState)
    const [currentPlayer, setCurrentPlayer] = useState("X");

    const returnClick = () => {
        navigate("/");
        console.log("Button clicked!");
    };

    const handleGameOverClick = () => {
        setIsGameOver(true);
        console.log("Game over clicked!");
    };

    const handleGameRestart = () => {
        setIsGameOver(false);
        setBoard(boardDefaultState)
        setCurrentPlayer("X");
        console.log("Game reset!");
    }


    return (
        <div className={"game-screen"}>
            <h1>Game Screen</h1>
            <h1>Current player: {currentPlayer}</h1>
            <GameBoard board={board} changeBoard={(changeTo: string[]) => setBoard(changeTo)} currentPlayer={currentPlayer} changeCurrentPlayer={() => setCurrentPlayer(currentPlayer === "X" ? "O" : "X")}/>
            <button className="generic-button" onClick={returnClick}>Go back</button>
            <button className="generic-button" onClick={handleGameOverClick}>Game over</button>
            <GameOverModal isOpen={isGameOver} playerWon={"Player 1"} onRestart={() =>handleGameRestart()}/>
        </div>
    );
}