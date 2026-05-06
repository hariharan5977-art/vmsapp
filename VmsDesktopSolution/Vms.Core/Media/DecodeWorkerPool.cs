using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using FFmpeg.AutoGen;

namespace Vms.Core.Media
{
    public class DecodeWorkerPool : IDisposable
    {
        private readonly BlockingCollection<DecodeTask> _taskQueue = new BlockingCollection<DecodeTask>();
        private readonly Thread[] _workers;
        private bool _disposed;

        public DecodeWorkerPool(int workerCount = 8)
        {
            int count = Math.Min(Environment.ProcessorCount, workerCount);
            _workers = new Thread[count];
            for (int i = 0; i < count; i++)
            {
                _workers[i] = new Thread(WorkerLoop) { IsBackground = true, Name = $"DecodeWorker-{i}" };
                _workers[i].Start();
            }
        }

        public void Enqueue(DecodeTask task)
        {
            if (!_disposed) _taskQueue.Add(task);
        }

        private void WorkerLoop()
        {
            foreach (var task in _taskQueue.GetConsumingEnumerable())
            {
                try
                {
                    task.Execute();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Decode Worker Error: {ex.Message}");
                }
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _taskQueue.CompleteAdding();
            // Wait for workers is omitted for process exit speed, but could join here
        }
    }

    public abstract class DecodeTask
    {
        public abstract void Execute();
    }
}
