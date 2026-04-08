import {useNavigate} from "react-router-dom";

export default function UserMenu() {
    const navigate = useNavigate();
    const handleClick = () => {
        navigate("/profile");
    };

    return (
        <div className="UserProfile">
            <button className="user-menu-button" onClick={handleClick}>
                Profile
            </button>
            <img className="user-menu-icon" src="/src/resources/UserProfilePlaceholder.jpg" alt={"Profile"}></img>
        </div>
    );
}