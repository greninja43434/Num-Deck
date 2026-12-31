using System;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using NumDeck.Platform;

namespace NumDeck
{
    public partial class App : Application
    {
        private const string InstanceMutexName = @"Local\NumDeck.SingleInstance";
        private const string ShowEventName = @"Local\NumDeck.ShowWindow";

        private Mutex? _instanceMutex;
        private bool _ownsMutex;
        private EventWaitHandle? _showEvent;
        private Thread? _showThread;
        private volatile bool _exiting;
        private AppController? _controller;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DispatcherUnhandledException += OnDispatcherUnhandledException;

            try
            {
                _instanceMutex = new Mutex(true, InstanceMutexName, out _ownsMutex);
            }
            catch
            {
                _ownsMutex = true;
            }

            if (!_ownsMutex)
            {
                try
                {
                    using var existing = new EventWaitHandle(false, EventResetMode.AutoReset, ShowEventName);
                    existing.Set();
                }
                catch
                {
                }
                Shutdown();
                return;
            }

            try
            {
                _showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ShowEventName);
                _controller = new AppController();
                _controller.Initialize();

                var startHidden = e.Args.Any(a =>
                    string.Equals(a, "--minimized", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(a, "--hidden", StringComparison.OrdinalIgnoreCase));

                var window = new MainWindow(_controller);
                MainWindow = window;
                if (startHidden)
                {
                    window.PrepareHidden();
                }
                else
                {
                    window.ShowMainWindow(null);
                }

                _showThread = new Thread(ShowSignalLoop)
                {
                    IsBackground = true,
                    Name = "Num Deck Show Signal"
                };
                _showThread.Start();
            }
            catch (Exception ex)
            {
                Log.Error("Startup", ex);
                MessageBox.Show(
                    "Num Deck could not start.\n\n" + ex.Message,
                    "Num Deck",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                _exiting = true;
                Shutdown(1);
            }
        }

        protected override void OnSessionEnding(SessionEndingCancelEventArgs e)
        {
            _exiting = true;
            _controller?.PrepareForExit();
            base.OnSessionEnding(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _exiting = true;
            try
            {
                _controller?.Dispose();
            }
            catch
            {
            }
            _controller = null;

            try
            {
                _showEvent?.Dispose();
            }
            catch
            {
            }
            _showEvent = null;

            try
            {
                if (_ownsMutex)
                {
                    _instanceMutex?.ReleaseMutex();
                }
                _instanceMutex?.Dispose();
            }
            catch
            {
            }
            _instanceMutex = null;

            base.OnExit(e);
        }

        private void ShowSignalLoop()
        {
            try
            {
                var handle = _showEvent;
                if (handle == null)
                {
                    return;
                }
                while (!_exiting)
                {
                    if (!handle.WaitOne(500))
                    {
                        continue;
                    }
                    if (_exiting)
                    {
                        break;
                    }
                    Dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (!_exiting)
                        {
                            _controller?.ShowMainWindow(null);
                        }
                    }));
                }
            }
            catch (ObjectDisposedException)
            {
            }
            catch (Exception ex)
            {
                Log.Error("Show signal", ex);
            }
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            Log.Error("UI", e.Exception);
            if (_exiting)
            {
                e.Handled = true;
                return;
            }
            var keepRunning = MessageBox.Show(
                "Num Deck hit an unexpected problem.\n\n" + e.Exception.Message + "\n\nDo you want to keep running?",
                "Num Deck",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);
            e.Handled = true;
            if (keepRunning == MessageBoxResult.No)
            {
                _exiting = true;
                _controller?.Exit();
            }
        }
    }
}
