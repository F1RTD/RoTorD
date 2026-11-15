
using Iot.Device.Adc;
using Microsoft.AspNetCore.SignalR;
using RoTorD.Data;
using RoTorD.Hubs;
using RoTorD.Interfaces;
using System.Device.Gpio;
using System.Device.Pwm;
using System.Device.Spi;


namespace RoTorD.Services
{
    public class AzimutService : BackgroundService , IAzimutService 
    {

        private readonly IHubContext<DataHub> _hub;
        
        private int _pinRotateRight = 5;
        private int _pinRotateLeft = 6;
        private GpioController? _gpio;
        private Mcp3202? _adc;
        private SpiDevice? _spi;
        private PwmChannel? _pwm;
        private int _rampe = 5; //acc/dec tous les 

        private int _azimut { get; set; } = 0;
        private int _adcAzimut { get; set; } = 0;
        private int _speed { get; set; } = 1;
        private int _destAzimut { get; set; } = -1;


        public int Azimut => _azimut;        
        public int AdcAzimut => _adcAzimut;
        public int Speed => _speed;
        public int DestAzimut => _destAzimut;

        private readonly AdcFilter _adcFilter = new();


        public AzimutService(IHubContext<DataHub> hub)
        {
            try
            {
                _gpio = new GpioController();
                _pwm = PwmChannel.Create(chip: 0, channel: 0, frequency: 5000, dutyCyclePercentage: 0.0);
                _spi = SpiDevice.Create(new SpiConnectionSettings(0, 0));
            }
            catch (Exception ex)
            {
                Console.WriteLine("GPIO : " + ex.Message);
            }

            _hub = hub;
            _adc = _spi != null ? new Mcp3202(_spi) : null;
            _gpio?.OpenPin(_pinRotateRight, PinMode.Output);
            _gpio?.OpenPin(_pinRotateLeft, PinMode.Output);
            _pwm?.Start();
        }



        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {            
            using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(200));
            try
            {
                while (await timer.WaitForNextTickAsync(stoppingToken))
                {
                    //3 mesures sur l'adc pour lisser les variations de lecture
                    double raws = 0;
                    for (int i = 0; i < 3; i++)
                    {
                        raws += _adc?.Read(0) ?? 0;
                    }
                    int raw =  (int)raws / 3; 

                    //filtrage
                    int adc = _adcFilter.Filter(raw);                             
                    _adcAzimut = adc;
                    
                    //conversion en azimut
                    double d = (double)(adc - AppConfig.MinAdcRotate) / (AppConfig.MaxAdcRotate - AppConfig.MinAdcRotate) * (AppConfig.MaxRotation - AppConfig.MinRotation) + AppConfig.MinRotation;                    
                    _azimut = Math.Clamp((int)Math.Round(d), AppConfig.MinRotation, AppConfig.MaxRotation);
                    await _hub.Clients.All.SendAsync("AzimuService", cancellationToken: stoppingToken);
                }
            }
            catch (OperationCanceledException) 
            {}
            finally
            {
                Console.WriteLine("AzimutService stopping");
            }
        }



        public async Task RotateToMin()
        {
            
            _speed = 1;
            _pwm?.DutyCycle = 0;
            RotateLeft();
            int res = 0;
            bool nochange = false;
            while (!nochange)
            {
                res = AdcAzimut;
                Console.WriteLine($"1 - {res}");
                await Task.Delay(1000);
                Console.WriteLine($"2 - {res}");
                nochange = res == _adcAzimut;
            }
            RotateStop();
            AppConfig.SetMinAdcRotate(_adcAzimut);
            AppConfig.Save();
        }

        public async Task RotateToMax()
        {
            _speed = 1;
            _pwm?.DutyCycle = 0;
            RotateRight();
            int res = 0;
            bool nochange = false;
            while (!nochange)
            {
                res = _adcAzimut;
                Console.WriteLine($"1 - {res}");
                await Task.Delay(1000);
                Console.WriteLine($"2 - {res}");
                nochange = res == _adcAzimut;
            }
            RotateStop();
            AppConfig.SetMaxAdcRotate(_adcAzimut);
            AppConfig.Save();
        }


        /// <summary>
        /// Retourne l'angle pour detination dans l'overlap si overlap existe sinon destination_azimut
        /// </summary>
        /// <param name="destination_azimut">Azimut de destination</param>
        public int Get_WithOverlap(int destination_azimut)
        {
            if (AppConfig.MaxRotation > 360) //controle l'existance de l'overlap
            { 
                if (destination_azimut >= 0 && destination_azimut < AppConfig.MaxRotation - 360) //dans la zone d'overlap
                {
                    return Math.Abs(360 - _azimut + destination_azimut); //angle avec overlap                   
                }
            }
            return destination_azimut;
        }

        /// <summary>
        /// Augmente la vitesse de 1 (+25%)
        /// </summary>
        public void SetSpeed(int speed)
        {
            _pwm?.DutyCycle = ((speed - 1) * 25) / 100.0;
        }

        /// <summary>
        /// Augmente la vitesse de 1 (+25%)
        /// </summary>
        public void UpSpeed()
        {
            _speed = _speed < 5 ? _speed + 1 : 5;
            _pwm?.DutyCycle = ((_speed - 1) * 25) / 100.0;
        }


        /// <summary>
        /// /Diminu la vitesse de 1 (-25%)
        /// </summary>
        public void DownSpeed()
        {
            _speed = _speed > 1 ? _speed - 1 : 1;
            _pwm?.DutyCycle = ((_speed - 1) * 25) / 100.0;
        }


        /// <summary>
        /// Active la rotation a droite
        /// </summary>
        public void RotateRight()
        {
            
            Console.WriteLine($"RotateRight - Azimut: {_azimut}  DestAzimut: {_destAzimut}");   
            _gpio?.Write(_pinRotateLeft, PinValue.Low);
            _gpio?.Write(_pinRotateRight, PinValue.High);
            if (_azimut >= AppConfig.MaxRotation)
            {
                //RotateStop();
            }
        }

        /// <summary>
        /// Active la rotation a gauche
        /// </summary>
        public void RotateLeft()
        {
            Console.WriteLine($"RotateLeft - Azimut: {_azimut}  DestAzimut: {_destAzimut}");

            _gpio?.Write(_pinRotateRight, PinValue.Low);
            _gpio?.Write(_pinRotateLeft, PinValue.High);
            if (_azimut <= AppConfig.MinRotation)
            {
                //RotateStop();
            }
        }

        /// <summary>
        /// Stop la rotation
        /// </summary>
        public void RotateStop()
        {
            Console.WriteLine($"RotateStop - Azimut: {_azimut}  DestAzimut: {_destAzimut}");
            /*deceleration
            while (_speed > 1)
            {
                _speed -= 1;
                await Task.Delay(500);
            } */
            _gpio?.Write(_pinRotateRight, PinValue.Low);
            _gpio?.Write(_pinRotateLeft, PinValue.Low);
            _destAzimut = -1;
        }


        public async Task RotateTo(int destAzimut)
        {      
            _destAzimut = destAzimut;
            int startAzimut = _azimut;
            int travelled = 0;
            int remaining = 0; 

            if (_destAzimut > Azimut)
            {
                RotateRight();
                while (_azimut < _destAzimut)
                {
                    travelled = Math.Abs(Azimut - startAzimut);
                    remaining = Math.Abs(_destAzimut - _azimut);
                    SetSpeed(travelled, remaining);
                    await Task.Delay(100);
                }
            }
            else
            {
                RotateLeft();
                while (_azimut > _destAzimut)
                {
                    travelled = Math.Abs(Azimut - startAzimut);
                    remaining = Math.Abs(_destAzimut - _azimut);
                    SetSpeed(travelled, remaining);
                    await Task.Delay(100);
                }
            }
            RotateStop();
        }


        private void SetSpeed(int travelled, int remaining)
        {          
            _speed = (int)Math.Min(Math.Min(travelled / _rampe + 1, remaining / _rampe + 1), 5);
            _pwm?.DutyCycle = ((_speed - 1) * 25) / 100.0;
        }




        private class AdcFilter
        {
            private double _filtered;
            private int _output;

            private bool _initialized;
            private bool _moving;

            private const double AlphaMoving = 0.50;
            private const double AlphaStill = 0.10;

            // ADC : 9 points par degré
            private const int MovementStartThreshold = 18; //  2°
            private const int MovementStopThreshold = 6;   // 0,7°
            private const int OutputThreshold = 2; //  0,22°

            public int Filter(int raw)
            {
                raw = Math.Clamp(raw, 30, 4080);

                if (!_initialized)
                {
                    _filtered = raw;
                    _output = raw;
                    _initialized = true;

                    return raw;
                }

                double delta = Math.Abs(raw - _filtered);

                // Détection du mouvement avec hystérésis
                if (!_moving && delta >= MovementStartThreshold)
                {
                    _moving = true;
                }
                else if (_moving && delta <= MovementStopThreshold)
                {
                    _moving = false;
                }

                // Filtrage adaptatif
                double alpha = _moving
                    ? AlphaMoving
                    : AlphaStill;

                _filtered = alpha * raw
                          + (1.0 - alpha) * _filtered;

                int newOutput = (int)Math.Round(_filtered);

                // Zone morte en sortie
                if (Math.Abs(newOutput - _output) >= OutputThreshold)
                {
                    _output = newOutput;
                }

                return _output;
            }

            public bool IsMoving => _moving;
        }

    }

    
}