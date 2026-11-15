namespace RoTorD.Data
{
    public class GeoUtils
    {

        private static double ToRadians(double deg) => deg * Math.PI / 180.0;
        private static double ToDegrees(double rad) => rad * 180.0 / Math.PI;


        /// <summary>
        /// Calcule la distance en km et l'azimut (en degrés) entre deux points géographiques.
        /// </summary>
        /// <param name="lat1">Latitude du premier point en degrés</param>
        /// <param name="lon1">Longitude du premier point en degrés</param>
        /// <param name="lat2">Latitude du deuxième point en degrés</param>
        /// <param name="lon2">Longitude du deuxième point en degrés</param>
        /// <returns>Tuple : (distance en km, azimut en degrés)</returns>
        public static (double DistanceKm, double AzimuthDeg) DistanceAzimuth(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371.0; // rayon de la Terre en km

            // conversion en radians
            double lat1Rad = ToRadians(lat1);
            double lon1Rad = ToRadians(lon1);
            double lat2Rad = ToRadians(lat2);
            double lon2Rad = ToRadians(lon2);

            // différence de coordonnées
            double dLat = lat2Rad - lat1Rad;
            double dLon = lon2Rad - lon1Rad;

            // Haversine pour la distance
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            double distance = R * c;

            // Calcul de l'azimut (bearing)
            double y = Math.Sin(dLon) * Math.Cos(lat2Rad);
            double x = Math.Cos(lat1Rad) * Math.Sin(lat2Rad) -
                       Math.Sin(lat1Rad) * Math.Cos(lat2Rad) * Math.Cos(dLon);
            double azimuth = (ToDegrees(Math.Atan2(y, x)) + 360) % 360; // en degrés 0-360

            return (distance, azimuth);
        }






    /// <summary>
    /// Convertit un locator Maidenhead (ex: "JN58td") en latitude et longitude
    /// Retourne le centre de la grille.
    /// </summary>
    /// <param name="locator">Locator Maidenhead (4, 6 ou 8 caractères)</param>
    /// <returns>Tuple (latitude, longitude) en degrés</returns>
    public static (double Latitude, double Longitude) LocatorToLatLon(string locator)
        {
            if (string.IsNullOrWhiteSpace(locator) || locator.Length < 4)
                return (0,0);
                //throw new ArgumentException("Locator invalide");

            locator = locator.ToUpper();

            // Large fields
            double lon = (locator[0] - 'A') * 20 - 180;
            double lat = (locator[1] - 'A') * 10 - 90;

            // Squares
            lon += (locator[2] - '0') * 2;
            lat += (locator[3] - '0') * 1;

            // subsquares si présents
            if (locator.Length >= 6)
            {
                lon += (locator[4] - 'A') * (5.0 / 60);   // 5 minutes
                lat += (locator[5] - 'A') * (2.5 / 60);  // 2.5 minutes
            }

            // extended squares (8 caractères)
            if (locator.Length >= 8)
            {
                lon += (locator[6] - '0') * (5.0 / 600);
                lat += (locator[7] - '0') * (2.5 / 600);
            }

            // renvoyer le centre de la case
            lon += 1.0 / 60;   // ajouter la moitié du subsquare si 6 caractères
            lat += 1.25 / 60;

            return (lat, lon);
        }
    }
}
