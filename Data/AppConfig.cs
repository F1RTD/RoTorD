using System.Text.Json;

namespace RoTorD.Data
{
    public class AppConfig
    {
        //private static readonly string FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "config.json");
        private static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "config.json");

        public static bool TimeUtc { get; private set; }
        public static bool RotorSpeed { get; private set; }
        public static bool RotorAcceleration { get; private set; }
        public static int MinRotation { get; private set; }
        public static int MaxRotation { get; private set; }
        public static int MinAdcRotate { get; private set; }
        public static int MaxAdcRotate { get; private set; } 
        public static string Locator { get; set; } = "";
        public static string QrzUser { get; set; } = "";
        public static string QrzPassword { get; set; } = "";
        public static string SerialPortName { get; set; } = "";
        public static int SerialBaudRate { get; set; } = 9600;
        public static int SerialParity { get; set; } = 0;
        public static int SerialDataBits { get; set; } = 8;
        public static int SerialStopBits { get; set; } = 1;
        public static bool UseVirtualKeyboard { get; set; } = false;
        public static bool ShowMouseCursor { get; set; } = false;
        public static string Theme { get; private set; } = "standard";



        public static void Load()
        {
            if (!File.Exists(FilePath))
            {
                Save();
                return;
            }
                
            var json = File.ReadAllText(FilePath);
            var config = JsonSerializer.Deserialize<ConfigModel>(json) ?? new();

            TimeUtc = config.TimeUtc;
            RotorSpeed = config.RotorSpeed;
            RotorAcceleration = config.RotorAcceleration;
            MinRotation = config.MinRotation;
            MaxRotation = config.MaxRotation;
            MinAdcRotate = config.MinAdcRotate;
            MaxAdcRotate = config.MaxAdcRotate;
            Locator = config.Locator;
            QrzUser = config.QrzUser;
            QrzPassword = config.QrzPassword;
            SerialPortName = config.SerialPortName;
            SerialBaudRate = config.SerialBaudRate;
            SerialParity = config.SerialParity;
            SerialDataBits = config.SerialDataBits;
            SerialStopBits = config.SerialStopBits;
            UseVirtualKeyboard = config.UseVirtualKeyboard;
            ShowMouseCursor = config.ShowMouseCursor;
            Theme = config.Theme;

            if (MaxAdcRotate == 0 || MaxAdcRotate <= MinAdcRotate)
            {
                SetMaxAdcRotate(4096);
                SetMinAdcRotate(0);
                AppConfig.Save();
            }
        }

        public static void Save()
        {
            var config = new ConfigModel
            {
                TimeUtc = TimeUtc,
                MinRotation = MinRotation,
                MaxRotation = MaxRotation,
                MinAdcRotate = MinAdcRotate,
                MaxAdcRotate = MaxAdcRotate,
                RotorSpeed = RotorSpeed,
                RotorAcceleration = RotorAcceleration,
                Locator = Locator,
                QrzUser = QrzUser,
                QrzPassword = QrzPassword,
                SerialPortName = SerialPortName,
                SerialBaudRate = SerialBaudRate,
                SerialParity = SerialParity,
                SerialDataBits = SerialDataBits,
                SerialStopBits = SerialStopBits,
                UseVirtualKeyboard = UseVirtualKeyboard,
                ShowMouseCursor = ShowMouseCursor,
                Theme = Theme

            };

            var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }

        public static void SetTimeUtc(bool timeutc) => TimeUtc = timeutc;
        public static void SetRotorSpeed(bool rotorspeed) => RotorSpeed = rotorspeed;
        public static void SetRotorAcceleration(bool rotoracceleration) => RotorAcceleration = rotoracceleration;
        public static void SetMinRotation(int minrotation) => MinRotation = minrotation >= 0 ? minrotation : 0;
        public static void SetMaxRotation(int maxrotation) => MaxRotation = maxrotation <= 450 ? maxrotation : 450;
        public static void SetMaxAdcRotate(int maxadcrotate) => MaxAdcRotate = maxadcrotate <= 4096 ? maxadcrotate : 4096;
        public static void SetMinAdcRotate(int minadcrotate) => MinAdcRotate = minadcrotate >= 0 ? minadcrotate : 0;
        public static void SetLocator(string locator) => Locator = locator;
        public static void SetQrzUser(string qrzuser) => QrzUser = qrzuser;
        public static void SetQrzPassword(string qrzpassword) => QrzPassword = qrzpassword;
        public static void SetSerialPortName(string portName) => SerialPortName = portName;
        public static void SetSerialBaudRate(int baudRate) => SerialBaudRate = baudRate;
        public static void SetSerialParity(int parity) => SerialParity = parity;
        public static void SetSerialDataBits(int dataBits) => SerialDataBits = dataBits;
        public static void SetSerialStopBits(int stopBits) => SerialStopBits = stopBits;
        public static void SetUseVirtualKeyboard(bool useVirtualKeyboard) => UseVirtualKeyboard = useVirtualKeyboard;
        public static void SetShowMouseCursor(bool showMouseCursor) => ShowMouseCursor = showMouseCursor;
        public static void SetTheme(string theme) => Theme = theme;


        private class ConfigModel

        {
            public bool TimeUtc { get; set; } 
            public bool RotorSpeed { get; set; }
            public bool RotorAcceleration { get; set; }
            public int MinRotation { get; set; } = 0;
            public int MaxRotation { get; set; } = 450;
            public int MinAdcRotate { get; set; } = 0;
            public int MaxAdcRotate { get; set; } = 4096;
            public string Locator { get; set; } = "";
            public string QrzUser { get; set; } = "";
            public string QrzPassword{ get; set; } = "";
            public string SerialPortName { get; set; } = "";
            public int SerialBaudRate { get; set; } = 9600;
            public int SerialParity { get; set; } = 0;
            public int SerialDataBits { get; set; } = 8;
            public int SerialStopBits { get; set; } = 1;
            public bool UseVirtualKeyboard { get; set; } = false;
            public bool ShowMouseCursor { get; set; } = false;
            public string Theme { get; set; } = "standard";


        }
    }
}
