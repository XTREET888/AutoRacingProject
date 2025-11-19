using UnitLab_4.Services;

var raceService = new RaceEventService();

Console.WriteLine("=== КОНВЕРТЕР ТИПОВ АВТОГОНОК ===");
Console.WriteLine("Введите номер типа гонки (1-7):");

if (int.TryParse(Console.ReadLine(), out int raceNumber))
{
    string raceType = raceService.GetRaceTypeByNumber(raceNumber);
    if (!string.IsNullOrEmpty(raceType))
    {
        int maxParticipants = raceService.GetMaxParticipants(raceType);
        Console.WriteLine($"Тип гонки: {raceType}");
        Console.WriteLine($"Максимум участников: {maxParticipants}");
    }
    else
    {
        Console.WriteLine("Неверный номер гонки!");
    }
}
else
{
    Console.WriteLine("Ошибка ввода!");
}