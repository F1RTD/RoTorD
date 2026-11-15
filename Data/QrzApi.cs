using System.Globalization;
using System.Xml;

namespace RoTorD.Data
{
    public class QrzApi
    {

        public static QrzSession Session = new QrzSession();

        public async static Task GetSession(string user, string password)
        {
            try
            {
                var url = $"https://xmldata.qrz.com/xml/?username={user};password={password}";
                var client = new HttpClient();           
                var response = await client.GetStringAsync(url);
                var doc = new System.Xml.XmlDocument();
                doc.LoadXml(response);
                var nsmgr = new XmlNamespaceManager(doc.NameTable);
                nsmgr.AddNamespace("qrz", "http://xmldata.qrz.com");

                var sessionNode = doc.SelectSingleNode("/qrz:QRZDatabase/qrz:Session", nsmgr);
                if (sessionNode != null)
                {
                    SetSession(sessionNode);
                }
                else
                {
                    //Invalid QRZ API response);
                }
            }
            catch
            {
                //Failed to get QRZ session key
            }
        }

        public async static Task<QrzCallsign> GetCallSign(string callsign)
        {
            QrzCallsign qc = new();

            try
            {
                var url = $"https://xmldata.qrz.com/xml/current/?s={Session.Key};callsign={callsign}";
                var client = new HttpClient(); 
                var response = await client.GetStringAsync(url);
                var doc = new System.Xml.XmlDocument();
                doc.LoadXml(response);
                var nsmgr = new XmlNamespaceManager(doc.NameTable);
                nsmgr.AddNamespace("qrz", "http://xmldata.qrz.com");

                var sessionNode = doc.SelectSingleNode("/qrz:QRZDatabase/qrz:Session", nsmgr);
                if (sessionNode != null)
                {
                    SetSession(sessionNode);
                    if (Session.Error == string.Empty)
                    {
                        var qrzNode = doc.SelectSingleNode("/qrz:QRZDatabase/qrz:Callsign", nsmgr);
                        if (qrzNode != null)
                        {
                            qc.Qrz = qrzNode["call"]?.InnerText ?? "";
                            qc.Country = qrzNode["country"]?.InnerText ?? "";
                            qc.Locator = qrzNode["grid"]?.InnerText ?? "";
                            qc.Longitude = double.TryParse(qrzNode["lon"]?.InnerText,NumberStyles.Float,CultureInfo.InvariantCulture,out var lon) ? lon : 0;
                            qc.Latitude = double.TryParse(qrzNode["lat"]?.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var lat) ? lat : 0;
                            qc.Dxcc = qrzNode["dxcc"]?.InnerText ?? "";
                            qc.CqZone = qrzNode["cqzone"]?.InnerText ?? "";
                            qc.ItuZone = qrzNode["ituzone"]?.InnerText ?? "";
                            qc.Name = qrzNode["name_fmt"]?.InnerText ?? "";
                            qc.Image = qrzNode["image"]?.InnerText ?? "";
                            qc.Name = qc.Name.Length > 25 ? qc.Name.Substring(0, 25) + "..." : qc.Name;                           
                            try
                            {
                                var (latlocal, lonlocal) = Data.GeoUtils.LocatorToLatLon(Data.AppConfig.Locator);
                                var (dist, az) = Data.GeoUtils.DistanceAzimuth(latlocal, lonlocal, qc.Latitude, qc.Longitude);
                                qc.Distance = (int)dist;
                                qc.Azimut = (int)az;
                            }
                            catch
                            {

                            }
                        }
                    }
                }
                else
                {
                    //Invalid QRZ API response
                }
            }
            catch 
            {
                //Failed to get QRZ session key
            }
            return qc;

        }



        private static void SetSession(XmlNode sessionNode)
        {
            Session.Key = sessionNode["Key"]?.InnerText ?? "";
            Session.Count = sessionNode["Count"]?.InnerText ?? "";
            Session.Error = sessionNode["Error"]?.InnerText ?? "";          
            string subext = sessionNode["SubExp"]?.InnerText ?? "";
            if (!string.IsNullOrEmpty(subext))
            {
                Session.SubExp = DateTime.ParseExact(subext, "ddd MMM dd HH:mm:ss yyyy", CultureInfo.InvariantCulture);
            }
        }


        public class QrzSession
        {
            public string Key { get; set; } = "";
            public string Count { get; set; } = "";
            public DateTime SubExp { get; set; } = DateTime.UtcNow;
            public string Error { get; set; } = "Not Set";
        }


        public class QrzCallsign
        {
            public string Qrz { get; set; } = "";
            public string Locator { get; set; } = "";
            public string Country { get; set; } = "";
            public string Name { get; set; } = "";
            
            public double Latitude { get; set; } = 0;
            public double Longitude { get; set; } = 0;

            public string Dxcc { get; set; } = "";
            public string CqZone { get; set; } = "";
            public string ItuZone { get; set; } = "";
            public string Image { get; set; } = "";

            public int Distance { get; set; } = 0;
            public int Azimut { get; set; } = 0;


        }

    }
}
