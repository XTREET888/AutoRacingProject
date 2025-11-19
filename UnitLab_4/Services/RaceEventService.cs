using System;

namespace UnitLab_4.Services
{
    public class RaceEventService
    {
        public string GetRaceTypeByNumber(int raceNumber)
        {
            switch (raceNumber)
            {
                case 1: return "Драг-рейсинг";
                case 2: return "Кольцевые гонки";
                case 3: return "Ралли";
                case 4: return "Дрифт";
                case 5: return "Автокросс";
                case 6: return "Трофи";
                case 7: return "Трек-дэй";
                default: return string.Empty;
            }
        }

        public int GetMaxParticipants(string raceType)
        {
            switch (raceType)
            {
                case "Драг-рейсинг": return 2;
                case "Кольцевые гонки": return 20;
                case "Ралли": return 50;
                case "Дрифт": return 15;
                case "Автокросс": return 30;
                case "Трофи": return 25;
                case "Трек-дэй": return 40;
                default: return 0;
            }
        }
    }
}