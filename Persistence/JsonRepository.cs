using Cinema_Seat_Booking.Interfaces;
using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Cinema_Seat_Booking.Persistence;

namespace Cinema_Seat_Booking.Persistence
{
    internal class JsonRepository : IDataRepository
    {
        private readonly string filePath;

        private static readonly JsonSerializerOptions options = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            Converters =
            {
                new JsonStringEnumConverter()
            }
        };

        public JsonRepository(string? path = null)
        {
            filePath = path ?? Path.Combine(
                AppContext.BaseDirectory,
                "cinemaData.json"
            );
        }

        public void Save(CinemaData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            // Convert Domain Data to DTO
            CinemaDataDTO dto = CinemaDataMapper.ToDTO(data);

            data.ValidateRecords();
            string json = JsonSerializer.Serialize(dto, options);

            // Write to a temporary file first
            string tempPath = filePath + ".tmp";

            File.WriteAllText(tempPath, json);

            // Replace the old file after successful writing
            File.Move(tempPath, filePath, true);
        }

        public CinemaData Load()
        {
            if (!File.Exists(filePath))
                return new CinemaData();

            string json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
                throw new InvalidDataException(
                    "Cinema data file is empty."
                );

            try
            {
                CinemaDataDTO? dto =
                    JsonSerializer.Deserialize<CinemaDataDTO>(
                        json, options
                    );

                if (dto == null)
                    throw new InvalidDataException(
                        "JSON file contains null data."
                    );

                // Convert DTO back to Domain Data
                return CinemaDataMapper.ToDomain(dto);
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException(
                    "Cinema data file is corrupted or invalid.",
                    ex
                );
            }
        }
    }
}
