namespace RoTorD.Interfaces
{
    public interface IAzimutService
    {
        
        int Azimut { get; }

        int AdcAzimut { get; }

        int Speed { get; }

        int DestAzimut { get; }  


        void RotateLeft();

        void RotateStop();

        void RotateRight();

        void SetSpeed(int speed);

        void UpSpeed();

        void DownSpeed();

        Task RotateTo(int azimut);

        Task RotateToMin();

        Task RotateToMax();

        int Get_WithOverlap(int destination_azimut);


    }
}
