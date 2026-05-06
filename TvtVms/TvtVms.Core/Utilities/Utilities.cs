using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace TvtVms.Core.Utilities
{
    // ─────────────────────────────────────────────────────────────
    //  BoundedQueue<T>  —  Latency-first, drops oldest on overflow
    // ─────────────────────────────────────────────────────────────

    public sealed class BoundedQueue<T> : IDisposable
    {
        private readonly ConcurrentQueue<T> _q = new();
        private readonly SemaphoreSlim _signal  = new(0);
        private readonly int _max;
        private int _count;

        public int DroppedCount { get; private set; }
        public int Count => _count;

        public BoundedQueue(int maxSize = 30) => _max = maxSize;

        public void Enqueue(T item)
        {
            while (_count >= _max)
            {
                if (_q.TryDequeue(out _)) { Interlocked.Decrement(ref _count); DroppedCount++; }
            }
            _q.Enqueue(item);
            Interlocked.Increment(ref _count);
            _signal.Release();
        }

        public async Task<T?> DequeueAsync(CancellationToken ct)
        {
            await _signal.WaitAsync(ct);
            if (_q.TryDequeue(out var item)) { Interlocked.Decrement(ref _count); return item; }
            return default;
        }

        public bool TryDequeue(out T? item)
        {
            if (_q.TryDequeue(out item)) { Interlocked.Decrement(ref _count); return true; }
            return false;
        }

        public void Dispose() => _signal.Dispose();
    }

    // ─────────────────────────────────────────────────────────────
    //  Debouncer  —  only fires after idle delay (for seek)
    // ─────────────────────────────────────────────────────────────

    public sealed class Debouncer : IDisposable
    {
        private readonly TimeSpan _delay;
        private CancellationTokenSource _cts = new();
        private readonly object _lock = new();

        public Debouncer(TimeSpan delay) => _delay = delay;

        public void Invoke(Func<CancellationToken, Task> action)
        {
            CancellationTokenSource newCts;
            lock (_lock) { _cts.Cancel(); _cts.Dispose(); _cts = newCts = new(); }
            var token = newCts.Token;
            Task.Run(async () =>
            {
                try { await Task.Delay(_delay, token); if (!token.IsCancellationRequested) await action(token); }
                catch (OperationCanceledException) { }
            }, token);
        }

        public void Dispose() { lock (_lock) { _cts.Cancel(); _cts.Dispose(); } }
    }

    // ─────────────────────────────────────────────────────────────
    //  RetryPolicy  —  exponential backoff
    // ─────────────────────────────────────────────────────────────

    public static class RetryPolicy
    {
        public static async Task<T> ExecuteAsync<T>(
            Func<CancellationToken, Task<T>> action,
            int maxRetries = 5,
            TimeSpan? maxDelay = null,
            CancellationToken ct = default)
        {
            var delay = TimeSpan.FromSeconds(1);
            var cap   = maxDelay ?? TimeSpan.FromSeconds(30);
            Exception? last = null;

            for (int i = 0; i <= maxRetries; i++)
            {
                ct.ThrowIfCancellationRequested();
                try { return await action(ct); }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    last = ex;
                    if (i < maxRetries)
                    {
                        await Task.Delay(delay, ct);
                        delay = TimeSpan.FromSeconds(Math.Min(delay.TotalSeconds * 2, cap.TotalSeconds));
                    }
                }
            }
            throw new Exception($"Retry limit exceeded: {last?.Message}", last);
        }
    }
}
