import {useCallback, useRef, useState} from "react";

interface FetchState<T> {
    data: T | null;
    loading: boolean;
    error: Error | null;
}


interface UseFetchResult<T> extends FetchState<T> {
    trigger: () => Promise<void>;
}

export default function useFetch<T>(url: string): UseFetchResult<T> {
    const [state, setState] = useState<FetchState<T>>({
        data: null,
        loading: false,
        error: null,
    });

    const abortControllerRef = useRef<AbortController | null>(null);

    const trigger = useCallback(async () => {
        abortControllerRef.current?.abort();
        abortControllerRef.current = new AbortController();

        setState({ data: null, loading: true, error: null });

        try {
            const response = await fetch(url, { signal: abortControllerRef.current.signal });

            if (!response.ok) {
                throw new Error(`Request failed with status ${response.status}`);
            }

            const data: T = await response.json();
            setState({ data, loading: false, error: null });
        } catch (err) {
            if (err instanceof DOMException && err.name === "AbortError") return;

            const error = err instanceof Error ? err : new Error("An unknown error occurred");
            setState({ data: null, loading: false, error });
        }
    }, [url]);

    return { ...state, trigger };
}