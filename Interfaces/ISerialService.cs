namespace RoTorD.Interfaces
{
    public interface ISerialService
    {      
        bool IsConnected { get; }
        
        string[] GetAvailablePorts();

        void ClosePort();
    }
}
