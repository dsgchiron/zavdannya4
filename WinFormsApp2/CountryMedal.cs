using System;

namespace OlympicApp
{
    public class CountryMedal
    {
        public string countryName;
        public int athletesCount;
        public int goldMedals;
        public int silverMedals;
        public int bronzeMedals;

        public CountryMedal(string name)
        {
            countryName = name;
        }

        public CountryMedal(string name, int athletes)
        {
            countryName = name;
            athletesCount = athletes;
        }

        public CountryMedal(string name, int athletes, int gold, int silver, int bronze)
        {
            countryName = name;
            athletesCount = athletes;
            goldMedals = gold;
            silverMedals = silver;
            bronzeMedals = bronze;
        }

        public string GetInformation()
        {
            return $"Країна: {countryName} | Спортсменів: {athletesCount} | Медалі (З/С/Б): {goldMedals}/{silverMedals}/{bronzeMedals}\r\n";
        }
    }
}