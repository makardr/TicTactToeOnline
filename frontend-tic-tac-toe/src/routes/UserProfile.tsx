import {useNavigate} from "react-router-dom";

export default function UserProfile() {
    const navigate = useNavigate();
    const handleClick = () => {
        navigate("/");
    };

    return (
        <div>
            <button className="user-menu-button" onClick={handleClick}>Back</button>
        </div>
    );
}