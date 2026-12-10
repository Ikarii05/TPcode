namespace ChickenEggSystem.BLL
{
    public class DeliveryFeeHelper
    {
        public decimal GetDeliveryFee(string province)
        {
            if (string.IsNullOrWhiteSpace(province))
            {
                return -1;
            }

            return province.Trim().ToUpperInvariant() switch
            {
                "AKLAN" => 150m,
                "ANTIQUE" => 180m,
                "CAPIZ" => 160m,
                "ILOILO" => 170m,
                "GUIMARAS" => 200m,
                "NEGROS OCCIDENTAL" => 220m,
                _ => -1m
            };
        }
    }
}
