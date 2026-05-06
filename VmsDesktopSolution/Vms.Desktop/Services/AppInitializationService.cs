using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Vms.Desktop.Models;

namespace Vms.Desktop.Services
{
    public class AppInitializationService
    {
        public ObservableCollection<StartupStepModel> Steps { get; } = new();
        
        public event Action<int>? ProgressChanged;
        public event Action? InitializationComplete;

        public AppInitializationService()
        {
            InitializeStepList();
        }

        private void InitializeStepList()
        {
            Steps.Add(new StartupStepModel("User Profile", "Restoring operator workspace..."));
            Steps.Add(new StartupStepModel("Device Registry", "Mapping camera database..."));
            Steps.Add(new StartupStepModel("Network Topology", "Checking LAN/WAN availability...", false));
            Steps.Add(new StartupStepModel("Stream Engine", "Handshaking with VMS Bridge..."));
            Steps.Add(new StartupStepModel("Playback Subsystem", "Initializing archive indexer..."));
            Steps.Add(new StartupStepModel("Event Bus", "Subscribing to alarm triggers..."));
            Steps.Add(new StartupStepModel("Channel Metadata", "Syncing metadata from devices..."));
            Steps.Add(new StartupStepModel("UI Engine", "Preparing dashboard resources..."));
        }

        public async Task StartAsync()
        {
            int completedSteps = 0;

            for (int i = 0; i < Steps.Count; i++)
            {
                var step = Steps[i];
                step.State = StartupStepState.Running;
                
                await Task.Run(async () => {
                    // TODO: Replace these with real service calls
                    // Example: await _deviceRepo.InitializeAsync();
                    
                    await Task.Delay(new Random().Next(400, 1200)); 
                    
                    // Simulate a non-critical warning for network check
                    if (step.Name == "Network Topology")
                    {
                        step.Detail = "LAN mode restricted - WAN relay unreachable";
                        step.State = StartupStepState.Warning;
                    }
                    else
                    {
                        step.Detail = step.Name + " ready";
                        step.State = StartupStepState.Success;
                    }
                });

                completedSteps++;
                ProgressChanged?.Invoke((completedSteps * 100) / Steps.Count);
            }

            InitializationComplete?.Invoke();
        }
    }
}
