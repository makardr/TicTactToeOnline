import { useCallback, useRef, useState } from "react";

interface MutationState<T> {
    data: T | null;
    loading: boolean;
    error: Error | null;
}

interface UsePostResult<TRequest, TResponse> extends MutationState<TResponse> {
    trigger: (payload: TRequest) => Promise<TResponse | undefined>;
}

export default function usePostFetch<TRequest, TResponse>(url: string): UsePostResult<TRequest, TResponse> {
    const [state, setState] = useState<MutationState<TResponse>>({
        data: null,
        loading: false,
        error: null,
    });

    const abortControllerRef = useRef<AbortController | null>(null);

    const trigger = useCallback(
        async (payload: TRequest) => {
            abortControllerRef.current?.abort();
            abortControllerRef.current = new AbortController();

            setState({ data: null, loading: true, error: null });

            try {
                const response = await fetch(url, {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify(payload),
                    signal: abortControllerRef.current.signal,
                });

                if (!response.ok) {
                    throw new Error(`Request failed with status ${response.status}`);
                }

                const data =
                    response.status === 204 ? (undefined as unknown as TResponse) : ((await response.json()) as TResponse);

                setState({ data, loading: false, error: null });
                return data;
            } catch (err) {
                if (err instanceof DOMException && err.name === "AbortError") return;

                const error = err instanceof Error ? err : new Error("An unknown error occurred");
                setState({ data: null, loading: false, error });
            }
        },
        [url]
    );

    return { ...state, trigger };
}