import usePostFetch from "./hooks/usePostFetch";
import movePostRequest from "./response/movePostRequest";

interface ProgressGameResponse {
    result: "InvalidMove" | "Continue" | "Win" | "Draw" | "GameAlreadyOver";
    winner?: string | null;
}


export function TestComponent() {
    const { trigger, data, loading, error } = usePostFetch<movePostRequest, ProgressGameResponse>(
        "http://localhost:5094/progressgame"
    );

    const handleSubmit = async () => {
        const move = Math.floor(Math.random() * 9);
        const result = await trigger({ move: move });
        if (result?.result === "Win") {
            console.log("Winner:", result.winner);
        }
    };

    return (
        <form onSubmit={handleSubmit}>
            <button type="submit" disabled={loading}>
                {loading ? "Loading..." : "Send request"}
            </button>
            {error && <p>Error: {error.message}</p>}
            {data && <p>Made move: {data.result}</p>}
        </form>
    );
}