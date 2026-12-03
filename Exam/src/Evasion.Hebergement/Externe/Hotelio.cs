using System.Globalization;

namespace Evasion.Hebergement.Externe;

// Bibliothèque du prestataire Hotelio. Ne modifiez pas ce fichier.

public class HotelioHotel
{
    public string Name { get; init; } = "";
    public long NightlyRateCents { get; init; }
}

public class HotelioUnavailableException : Exception
{
    public HotelioUnavailableException(string message) : base(message) { }
}

public class HotelioClient
{
    private readonly bool _enPanne;

    // enPanne : simule une panne du service, pour les tests
    public HotelioClient(bool enPanne = false) => _enPanne = enPanne;

    // checkIn : date d'arrivée au format ISO « yyyy-MM-dd », par exemple « 2027-05-10 ».
    // Renvoie le prix d'UNE nuit, en centimes d'euro.
    public HotelioHotel[] Search(string city, string checkIn, int nights)
    {
        if (!DateOnly.TryParseExact(checkIn, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            throw new FormatException($"Hotelio: invalid checkIn '{checkIn}', expected yyyy-MM-dd.");
        if (nights < 1)
            throw new ArgumentOutOfRangeException(nameof(nights));
        if (_enPanne)
            throw new HotelioUnavailableException("Hotelio: service unavailable, retry later.");

        return city switch
        {
            "Lisbonne" =>
            [
                new HotelioHotel { Name = "Hotel Tejo", NightlyRateCents = 6450 },
                new HotelioHotel { Name = "Lisboa Palace", NightlyRateCents = 18900 },
            ],
            "Rome" => [new HotelioHotel { Name = "Albergo Roma", NightlyRateCents = 12000 }],
            _ => [],
        };
    }
}
