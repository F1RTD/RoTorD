using RoTorD.Data;
using RoTorD.Interfaces;
using System.IO.Ports;

namespace RoTorD.Services
{
    public class SerialService : BackgroundService, IDisposable, ISerialService
    {
        private readonly IAzimutService _azimutService;
        private string _receiveBuffer = string.Empty;
        private SerialPort? _port;
        public bool IsConnected => _port?.IsOpen == true;

        public SerialService(IAzimutService azimutService)
        {
            _azimutService = azimutService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
          
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    OpenPort();
                    using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(500));
                    while (IsConnected && await timer.WaitForNextTickAsync(stoppingToken))
                    {}
                }
                catch (OperationCanceledException)
                {
                    break; // arrêt immédiat propre
                }
                finally
                {
                    ClosePort();
                }

                try
                {
                    await Task.Delay(3000, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        public string[] GetAvailablePorts()
        {
            return SerialPort.GetPortNames()
                  .OrderBy(p => p)
                  .Prepend(string.Empty)
                  .ToArray();
        }

        private void OpenPort()
        {
            if (AppConfig.SerialPortName == string.Empty)
            {               
                return;
            }

            if (IsConnected)
                return;

            _port = new SerialPort(
                AppConfig.SerialPortName,
                AppConfig.SerialBaudRate,
                (Parity)AppConfig.SerialParity,
                AppConfig.SerialDataBits,
                (StopBits)AppConfig.SerialStopBits);

            _port.DataReceived += OnDataReceived;
            _port.Open();

        }
           

        public void ClosePort()
        {
            try
            {
                if (_port is { IsOpen: true })
                {
                    _port.DataReceived -= OnDataReceived;
                    _port.Close();
                }
            }
            catch
            {
               // _logger.LogError(ex, "Erreur fermeture port");
            }
        }

        private void OnDataReceived(object? sender,SerialDataReceivedEventArgs e)
        {
            try
            {
                var data = _port?.ReadExisting();              
                _receiveBuffer += data;
                while (_receiveBuffer.Contains('\r'))
                {
                    int index = _receiveBuffer.IndexOf('\r');
                    string command = _receiveBuffer[..(index + 1)].Trim();
                    _receiveBuffer = _receiveBuffer[(index + 1)..];
                    if (!string.IsNullOrWhiteSpace(command))
                    {
                        string ?response = InterpretCommand(command);
                        if (response != null)
                        {
                            _port?.WriteLine(response);
                        }
                    }
                }                
            }
            catch
            {
                _receiveBuffer = string.Empty;
            }
        }

        

        public override void Dispose()
        {
            ClosePort();
            _port?.Dispose();
            base.Dispose();
        }

        
        private string? InterpretCommand(string s)
        {
            s = s.Trim().ToUpper();
            string cmd = s[..1];
            string value = s.Length > 1 ? s[1..].Trim() : string.Empty;
            cmd = cmd.Trim().ToUpper();
            switch (cmd)
            {
                case "C": return $"AZ={_azimutService.Azimut:000}\r";

                case "R":
                    _azimutService.RotateRight();
                    break;
                case "L":
                    _azimutService.RotateLeft();
                    break;
                case "A":
                    _azimutService.RotateStop();
                    break;
                case "S":
                    _azimutService.RotateStop();
                    break;
                case "M":
                    if (int.TryParse(value, out int az))
                    {
                        _azimutService.RotateTo(az);
                    }
                    break;

                case "X":
                    if (int.TryParse(value, out int speed))
                    {
                        if (speed >0 && speed <=5)
                        {
                            _azimutService.SetSpeed(speed + 1);
                        }
                    }
                    break;
            }


               
            return null; 
        }
    }
}