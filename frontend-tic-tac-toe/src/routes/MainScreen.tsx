import {useNavigate} from "react-router-dom";

export default function MainScreen() {
    const navigate = useNavigate();
    const handleClick = () => {
        navigate("/game");
    };

    return (
        <div className="StartGame">
            <button className="primary-button" onClick={handleClick}>
                Start game
            </button>
        </div>
    );
}