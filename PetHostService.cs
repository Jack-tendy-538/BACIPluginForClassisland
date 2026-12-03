using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using BACI.Pet;
using BACI.Pet.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PluginWithSettingsPage.Models;

namespace PluginWithSettingsPage;

internal sealed class PetHostService(Settings settings) : IHostedService
{
    private readonly TaskCompletionSource _started = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private Thread? _uiThread;
    private IClassicDesktopStyleApplicationLifetime? _desktop;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _uiThread = new Thread(RunApplication)
        {
            IsBackground = true,
            Name = "BACI.Pet UI",
        };
        _uiThread.SetApartmentState(ApartmentState.STA);
        _uiThread.Start();

        return _started.Task.WaitAsync(cancellationToken);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        var desktop = Volatile.Read(ref _desktop);
        if (desktop is not null)
        {
            Dispatcher.UIThread.Post(() => desktop.Shutdown());
        }

        if (_uiThread is not null)
        {
            await Task.Run(_uiThread.Join, cancellationToken);
        }
    }

    private void RunApplication()
    {
        try
        {
            AppBuilder.Configure(() => new PetApplication(OnApplicationStarted, settings.ToPetHostOptions()))
                .UsePlatformDetect()
                .LogToTrace()
                .StartWithClassicDesktopLifetime([]);
        }
        catch (Exception exception)
        {
            _started.TrySetException(exception);
            Trace.TraceError("Failed to start the BACI.Pet application: {0}", exception);
        }
        finally
        {
            _started.TrySetException(new InvalidOperationException(
                "The BACI.Pet application exited before startup completed."));
        }
    }

    private void OnApplicationStarted(IClassicDesktopStyleApplicationLifetime desktop)
    {
        Volatile.Write(ref _desktop, desktop);
        _started.TrySetResult();
    }

    private sealed class PetApplication(
        Action<IClassicDesktopStyleApplicationLifetime> onStarted,
        PetHostOptions options) : Application
    {
        private IHost? _host;

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var host = _host = PetHost.CreateHost(options);
                try
                {
                    desktop.MainWindow = host.Services.GetRequiredService<MainWindow>();
                    host.StartAsync().GetAwaiter().GetResult();
                    desktop.Exit += (_, _) =>
                    {
                        try
                        {
                            PetHost.ShutdownAsync(host).GetAwaiter().GetResult();
                        }
                        finally
                        {
                            _host = null;
                        }
                    };
                    onStarted(desktop);
                }
                catch
                {
                    try
                    {
                        PetHost.ShutdownAsync(host).GetAwaiter().GetResult();
                    }
                    catch (Exception shutdownException)
                    {
                        Trace.TraceError(
                            "Failed to shut down the Pet host after startup failed: {0}",
                            shutdownException);
                    }
                    finally
                    {
                        _host = null;
                    }

                    throw;
                }
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}
