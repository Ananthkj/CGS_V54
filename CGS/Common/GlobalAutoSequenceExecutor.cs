using Master;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Master;

namespace CGS.Common
{
    public static class GlobalAutoSequenceExecutor
    {
        private static System.Threading.Timer _timer;
        private static readonly object _lock = new object();
        private static List<Func<Task>> _methodsToRun;
        private static bool _isRunning = false;
        public static ManualResetEvent _pauseEvent = new ManualResetEvent(true); // start unpaused

        public static CancellationTokenSource _cts;

        public static void SetMethods(params Func<Task>[] methods)
        {
            lock (_lock)
            {
                _methodsToRun = methods.ToList();
            }
        }

        public static void Start()
        {

            if (_cts != null)
                return; // Already running

            _cts = new CancellationTokenSource();

            List<Func<Task>> methodsCopy;
            lock (_lock)
            {
                methodsCopy = new List<Func<Task>>(_methodsToRun);
            }
            try
            {
                var tasks = methodsCopy.Select(m => Task.Run(() => m()));
                Task.WhenAll(tasks);
            }
            catch (Exception ex)
            {
                // console.writeline($"timer error: {ex.message}");
            }
            finally
            {
                //_isrunning = false;
            }

            //    List<Func<Task>> methodsCopy;
            //    lock (_lock)
            //    {
            //        methodsCopy = new List<Func<Task>>(_methodsToRun);
            //    }

            //    try
            //    {
            //        // Sequential execution with cancellation check
            //        foreach (var method in methodsCopy)
            //        {
            //            if (_cts.Token.IsCancellationRequested)
            //                break;

            //            try
            //            {
            //                method(); // Execute one by oneew
            //            }
            //            catch (Exception ex)
            //            {
            //                Console.WriteLine($"Method Error: {ex.Message}");
            //            }
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        Console.WriteLine($"Outer Error: {ex.Message}");
            //    }
            //    finally
            //    {
            //        _isRunning = false;
            //    }

            //    await Task.Delay(intervalMs);
            //}

            //Task.Run(async () =>
            //{
            //    while (!_cts.Token.IsCancellationRequested)
            //    {
            //        try
            //        {
            //            var tasks = methodsCopy.Select(m => Task.Run(() => m()));
            //            Task.WhenAll(tasks);
            //        }
            //        catch (Exception ex)
            //        {
            //            // console.writeline($"timer error: {ex.message}");
            //        }
            //        finally
            //        {
            //            //_isrunning = false;
            //        }
            //    }

            //});
            //if (_timer == null)
            //{
            //    _timer = new System.Threading.Timer(_ =>
            //    {
            //        _pauseEvent.WaitOne(); // Wait if paused
            //        if (_isRunning) return; // prevent re-entry
            //        _isRunning = true;

            //        List<Func<Task>> methodsCopy;
            //        lock (_lock)
            //        {
            //            methodsCopy = new List<Func<Task>>(_methodsToRun);
            //        }

            //        // Run all registered methods in parallel
            //        Task.Run(async () =>
            //        {
            //            try
            //            {
            //                var tasks = methodsCopy.Select(m => Task.Run(() => m()));
            //                await Task.WhenAll(tasks);
            //            }
            //            catch (Exception ex)
            //            {
            //                Console.WriteLine($"Timer Error: {ex.Message}");
            //            }
            //            finally
            //            {
            //                _isRunning = false;
            //            }
            //        });

            //    }, null, 0, intervalMs);
            //}
        }

        public static void Stop()
        {
            _cts?.Cancel();
            //_cts = null;
            _pauseEvent.Dispose();  // Dispose the event
            _pauseEvent = new ManualResetEvent(true); // Or reset it for reuse
        }

        public static void Pause()
        {
            GlobalVariable.b_gPause = true;
            _pauseEvent.Reset(); // Pause all threads            
        }

        public static void Resume()
        {
            GlobalVariable.b_gPause = false;
            _pauseEvent.Set(); // Resume all threads
        }

    }
}
