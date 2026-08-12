import {useNavigate} from "react-router-dom";
import GameOverModal from "../components/GameOverModal";
import {useEffect, useState} from "react";
import GameBoard from "../components/GameBoard";
import transformBoardResponse from "../components/util/transformBoardResponse";
import useFetch from "../components/hooks/useFetch";
import boardGetResponse from "../components/response/boardGetResponse";
import postData from "../components/hooks/postData";


export default function GameScreen() {
    const boardDefaultState = [null, null, null, null, null, null, null, null, null];
    const navigate = useNavigate();
    const [isGameOver, setIsGameOver] = useState(false);
    const [board, setBoard] = useState<(string | null)[]>(boardDefaultState)
    const [currentPlayer, setCurrentPlayer] = useState("X");
    const {
        data,
        loading,
        error,
        trigger: fetchBoardStateTrigger
    } = useFetch<boardGetResponse>("http://localhost:5094/getboardstate");

    const returnClick = () => {
        navigate("/");
        console.log("Button clicked!");
    };

    const handleGameOverClick = async () => {
        postData("http://localhost:5094/resetgame", {}).then(async () => {
            await fetchBoardStateTrigger()
        })

        console.log("Game over clicked!");
    };

    const handleGameRestart = () => {
        setIsGameOver(false);
        console.log("Game reset!");
    }

    const handleFetchClick = async () => {
        await fetchBoardStateTrigger()
        console.log(data);
    };


    useEffect(() => {
        if (data) {
            const {board, player} = transformBoardResponse(data);
            console.log(board);
            console.log(player);
            setBoard(board);
            setCurrentPlayer(player);
        }
    }, [data]);

    // https://react.dev/reference/react/useEffect#fetching-data-with-effects
    useEffect(() => {
        fetchBoardStateTrigger();
        console.log("Fetch triggered!")
    }, [fetchBoardStateTrigger]);

    return (
        <div className={"game-screen"}>
            <h1>Game Screen</h1>
            <h1>Current player: {currentPlayer}</h1>
            <GameBoard board={board} trigger={fetchBoardStateTrigger}/>
            <button className="generic-button" onClick={returnClick}>Go back</button>
            <button className="generic-button" onClick={handleGameOverClick}>Game over</button>
            {/*<button className="generic-button" onClick={handleFetchClick}>Fetch data</button>*/}
            <GameOverModal isOpen={isGameOver} playerWon={currentPlayer} onRestart={() => handleGameRestart()}/>
        </div>
    );
}