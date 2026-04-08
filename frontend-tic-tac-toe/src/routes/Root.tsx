import {Outlet} from "react-router-dom";
import UserMenu from "../components/UserMenu";

export default function Root(){
    return(
        <div>
            <UserMenu />
            <Outlet />
        </div>
    )
}