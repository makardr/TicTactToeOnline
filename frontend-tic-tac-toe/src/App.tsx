import {createBrowserRouter, RouterProvider} from 'react-router-dom';
import MainScreen from "./routes/MainScreen";
import Root from "./routes/Root";
import {UserProfile} from "./routes/UserProfile";
import GameScreen from "./routes/GameScreen";

const router = createBrowserRouter([
    {
        path: '/',
        element: <Root />,
        children: [
            { index: true, element: <MainScreen /> },
            { path: `profile`, element: <UserProfile />},
            { path: `game`, element: <GameScreen />}
        ],
    },
]);


export default function App() {
    return <RouterProvider router={router} />;
}