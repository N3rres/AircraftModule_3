using Microsoft.Data.Sqlite;

namespace AircraftModule;

public static class Database
{
    private static readonly string DbPath = Path.Combine(AppContext.BaseDirectory, "aircraft.db");
    private static string ConnectionString => $"Data Source={DbPath}";

    public static void Initialize()
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"
CREATE TABLE IF NOT EXISTS Aircraft (
 Id INTEGER PRIMARY KEY AUTOINCREMENT,
 Name TEXT NOT NULL,
 Manufacturer TEXT NOT NULL,
 Country TEXT NOT NULL,
 Type TEXT NOT NULL,
 MaxSpeed INTEGER NOT NULL,
 RangeKm INTEGER NOT NULL,
 MaxAltitude INTEGER NOT NULL,
 PassengerCapacity INTEGER NOT NULL,
 BaseName TEXT NOT NULL,
 Latitude REAL NOT NULL,
 Longitude REAL NOT NULL
);";
        command.ExecuteNonQuery();

        var seed = new[]
        {
            new Aircraft { Name="Boeing 737-800", Manufacturer="Boeing", Country="США", Type="Пассажирский", MaxSpeed=842, RangeKm=5436, MaxAltitude=12500, PassengerCapacity=189, BaseName="Амстердам-Схипхол", Latitude=52.3086, Longitude=4.7639 },
            new Aircraft { Name="Airbus A320neo", Manufacturer="Airbus", Country="Европа", Type="Пассажирский", MaxSpeed=840, RangeKm=6300, MaxAltitude=11900, PassengerCapacity=194, BaseName="Аэропорт Франкфурт", Latitude=50.0379, Longitude=8.5622 },
            new Aircraft { Name="Boeing 787-9 Dreamliner", Manufacturer="Boeing", Country="США", Type="Дальнемагистральный", MaxSpeed=954, RangeKm=14140, MaxAltitude=13100, PassengerCapacity=296, BaseName="Лондон Хитроу", Latitude=51.4700, Longitude=-0.4543 },
            new Aircraft { Name="Airbus A350-900", Manufacturer="Airbus", Country="Европа", Type="Дальнемагистральный", MaxSpeed=945, RangeKm=15000, MaxAltitude=13100, PassengerCapacity=350, BaseName="Париж Шарль-де-Голль", Latitude=49.0097, Longitude=2.5479 },
            new Aircraft { Name="Cessna 172 Skyhawk", Manufacturer="Cessna", Country="США", Type="Лёгкий", MaxSpeed=226, RangeKm=1185, MaxAltitude=4270, PassengerCapacity=4, BaseName="Муниципальный аэропорт Остин", Latitude=30.2987, Longitude=-97.7017 },
            new Aircraft { Name="Su-35", Manufacturer="Сухой", Country="Россия", Type="Истребитель", MaxSpeed=2400, RangeKm=3600, MaxAltitude=18000, PassengerCapacity=1, BaseName="Аэродром Липецк (демо)", Latitude=52.6231, Longitude=39.5700 },
            new Aircraft { Name="Boeing 747-8F", Manufacturer="Boeing", Country="США", Type="Грузовой", MaxSpeed=908, RangeKm=8130, MaxAltitude=13100, PassengerCapacity=0, BaseName="Аэропорт Гонконг", Latitude=22.3080, Longitude=113.9185 },
            new Aircraft { Name="ATR 72-600", Manufacturer="ATR", Country="Франция/Италия", Type="Региональный", MaxSpeed=510, RangeKm=1528, MaxAltitude=7620, PassengerCapacity=78, BaseName="Аэропорт Тулуза-Бланьяк", Latitude=43.6293, Longitude=1.3638 },
            new Aircraft { Name="Airbus A380-800", Manufacturer="Airbus", Country="Европа", Type="Дальнемагистральный", MaxSpeed=1020, RangeKm=15200, MaxAltitude=13100, PassengerCapacity=525, BaseName="Дубай", Latitude=25.2532, Longitude=55.3657 },
            new Aircraft { Name="Boeing 777-300ER", Manufacturer="Boeing", Country="США", Type="Дальнемагистральный", MaxSpeed=950, RangeKm=13650, MaxAltitude=13100, PassengerCapacity=396, BaseName="Токио Ханэда", Latitude=35.5494, Longitude=139.7798 },
            new Aircraft { Name="Boeing 767-300F", Manufacturer="Boeing", Country="США", Type="Грузовой", MaxSpeed=851, RangeKm=6025, MaxAltitude=13100, PassengerCapacity=0, BaseName="Мемфис", Latitude=35.0424, Longitude=-89.9767 },
            new Aircraft { Name="Airbus A330-300", Manufacturer="Airbus", Country="Европа", Type="Дальнемагистральный", MaxSpeed=871, RangeKm=11750, MaxAltitude=12500, PassengerCapacity=300, BaseName="Сингапур Чанги", Latitude=1.3644, Longitude=103.9915 },
            new Aircraft { Name="Embraer E190", Manufacturer="Embraer", Country="Бразилия", Type="Региональный", MaxSpeed=890, RangeKm=4537, MaxAltitude=12500, PassengerCapacity=114, BaseName="Лиссабон", Latitude=38.7742, Longitude=-9.1342 },
            new Aircraft { Name="Bombardier CRJ900", Manufacturer="Bombardier", Country="Канада", Type="Региональный", MaxSpeed=870, RangeKm=2956, MaxAltitude=12496, PassengerCapacity=90, BaseName="Копенгаген", Latitude=55.6180, Longitude=12.6560 },
            new Aircraft { Name="Pilatus PC-12", Manufacturer="Pilatus", Country="Швейцария", Type="Лёгкий", MaxSpeed=528, RangeKm=3339, MaxAltitude=9144, PassengerCapacity=9, BaseName="Цюрих", Latitude=47.4581, Longitude=8.5555 },
            new Aircraft { Name="Gulfstream G650", Manufacturer="Gulfstream", Country="США", Type="Лёгкий", MaxSpeed=982, RangeKm=12964, MaxAltitude=15545, PassengerCapacity=19, BaseName="Тетерборо", Latitude=40.8501, Longitude=-74.0608 },
            new Aircraft { Name="Lockheed C-130 Hercules", Manufacturer="Lockheed Martin", Country="США", Type="Грузовой", MaxSpeed=592, RangeKm=3800, MaxAltitude=10060, PassengerCapacity=92, BaseName="Рамштайн", Latitude=49.4369, Longitude=7.6003 },
            new Aircraft { Name="Boeing C-17 Globemaster III", Manufacturer="Boeing", Country="США", Type="Грузовой", MaxSpeed=830, RangeKm=4482, MaxAltitude=13716, PassengerCapacity=0, BaseName="Чарлстон", Latitude=32.8986, Longitude=-80.0405 },
            new Aircraft { Name="F-16 Fighting Falcon", Manufacturer="General Dynamics", Country="США", Type="Истребитель", MaxSpeed=2120, RangeKm=4220, MaxAltitude=15240, PassengerCapacity=1, BaseName="Авиабаза Волкель", Latitude=51.6572, Longitude=5.7078 },
            new Aircraft { Name="Eurofighter Typhoon", Manufacturer="Eurofighter", Country="Европа", Type="Истребитель", MaxSpeed=2495, RangeKm=2900, MaxAltitude=16764, PassengerCapacity=1, BaseName="Авиабаза Манхинг", Latitude=48.7157, Longitude=11.5340 },
            new Aircraft { Name="Dassault Rafale", Manufacturer="Dassault", Country="Франция", Type="Истребитель", MaxSpeed=1912, RangeKm=3700, MaxAltitude=15240, PassengerCapacity=1, BaseName="Сен-Дизье", Latitude=48.6360, Longitude=4.8994 },
            new Aircraft { Name="MiG-29", Manufacturer="МиГ", Country="Россия", Type="Истребитель", MaxSpeed=2400, RangeKm=1430, MaxAltitude=18000, PassengerCapacity=1, BaseName="Кубинка (демо)", Latitude=55.6117, Longitude=36.6500 },
            new Aircraft { Name="Antonov An-124 Ruslan", Manufacturer="Антонов", Country="Украина", Type="Грузовой", MaxSpeed=865, RangeKm=4800, MaxAltitude=12000, PassengerCapacity=0, BaseName="Лейпциг/Галле", Latitude=51.4239, Longitude=12.2364 },
            new Aircraft { Name="Ilyushin Il-76", Manufacturer="Ильюшин", Country="Россия", Type="Грузовой", MaxSpeed=900, RangeKm=4300, MaxAltitude=13100, PassengerCapacity=0, BaseName="Ташкент", Latitude=41.2579, Longitude=69.2812 },
            new Aircraft { Name="Piper PA-28 Cherokee", Manufacturer="Piper", Country="США", Type="Лёгкий", MaxSpeed=246, RangeKm=1090, MaxAltitude=4267, PassengerCapacity=4, BaseName="Оксфорд", Latitude=51.8369, Longitude=-1.3200 },
            new Aircraft { Name="De Havilland Canada Dash 8 Q400", Manufacturer="De Havilland Canada", Country="Канада", Type="Региональный", MaxSpeed=667, RangeKm=2500, MaxAltitude=7620, PassengerCapacity=78, BaseName="Торонто Пирсон", Latitude=43.6777, Longitude=-79.6248 }
        };
        foreach (var a in seed)
        {
            command.CommandText = "SELECT COUNT(*) FROM Aircraft WHERE Name=@name;";
            command.Parameters.Clear(); command.Parameters.AddWithValue("@name", a.Name);
            if (Convert.ToInt32(command.ExecuteScalar()) == 0) Save(a);
        }
    }

    public static List<Aircraft> Search(string text, string type, int? minSpeed, int? minRange)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = @"SELECT * FROM Aircraft
WHERE (@text = '' OR Name LIKE @pattern OR Manufacturer LIKE @pattern OR Country LIKE @pattern OR BaseName LIKE @pattern OR Type LIKE @pattern)
AND (@type = 'Все типы' OR Type = @type)
AND (@speed IS NULL OR MaxSpeed >= @speed)
AND (@range IS NULL OR RangeKm >= @range)
ORDER BY Name;";
        command.Parameters.AddWithValue("@text", text.Trim());
        command.Parameters.AddWithValue("@pattern", $"%{text.Trim()}%");
        command.Parameters.AddWithValue("@type", type);
        command.Parameters.AddWithValue("@speed", (object?)minSpeed ?? DBNull.Value);
        command.Parameters.AddWithValue("@range", (object?)minRange ?? DBNull.Value);
        using var reader = command.ExecuteReader();
        var result = new List<Aircraft>();
        while (reader.Read()) result.Add(ReadAircraft(reader));
        return result;
    }

    public static List<Aircraft> All() => Search("", "Все типы", null, null);

    public static void Save(Aircraft a)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        if (a.Id == 0)
        {
            command.CommandText = @"INSERT INTO Aircraft(Name,Manufacturer,Country,Type,MaxSpeed,RangeKm,MaxAltitude,PassengerCapacity,BaseName,Latitude,Longitude)
VALUES(@name,@manufacturer,@country,@type,@speed,@range,@altitude,@capacity,@base,@lat,@lon);";
        }
        else
        {
            command.CommandText = @"UPDATE Aircraft SET Name=@name, Manufacturer=@manufacturer, Country=@country, Type=@type,
MaxSpeed=@speed, RangeKm=@range, MaxAltitude=@altitude, PassengerCapacity=@capacity, BaseName=@base, Latitude=@lat, Longitude=@lon WHERE Id=@id;";
            command.Parameters.AddWithValue("@id", a.Id);
        }
        command.Parameters.AddWithValue("@name", a.Name);
        command.Parameters.AddWithValue("@manufacturer", a.Manufacturer);
        command.Parameters.AddWithValue("@country", a.Country);
        command.Parameters.AddWithValue("@type", a.Type);
        command.Parameters.AddWithValue("@speed", a.MaxSpeed);
        command.Parameters.AddWithValue("@range", a.RangeKm);
        command.Parameters.AddWithValue("@altitude", a.MaxAltitude);
        command.Parameters.AddWithValue("@capacity", a.PassengerCapacity);
        command.Parameters.AddWithValue("@base", a.BaseName);
        command.Parameters.AddWithValue("@lat", a.Latitude);
        command.Parameters.AddWithValue("@lon", a.Longitude);
        command.ExecuteNonQuery();
    }

    public static void Delete(int id)
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Aircraft WHERE Id=@id;";
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    private static Aircraft ReadAircraft(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(0), Name = r.GetString(1), Manufacturer = r.GetString(2), Country = r.GetString(3),
        Type = r.GetString(4), MaxSpeed = r.GetInt32(5), RangeKm = r.GetInt32(6), MaxAltitude = r.GetInt32(7),
        PassengerCapacity = r.GetInt32(8), BaseName = r.GetString(9), Latitude = r.GetDouble(10), Longitude = r.GetDouble(11)
    };
}
