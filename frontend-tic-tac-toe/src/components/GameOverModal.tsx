
interface GameOverModalProps {
    isOpen: boolean;
    playerWon: string;
    onRestart: () => void;
}

export default function GameOverModal({isOpen, playerWon, onRestart}: GameOverModalProps) {
    if (!isOpen) return null;

    return (
        <div className="overlay">
            <div className="modal">
                <h1>Game Over</h1>
                <p>{playerWon} won!</p>
                <button className="generic-button" onClick={onRestart}>Start again</button>
            </div>
        </div>
    );
}
