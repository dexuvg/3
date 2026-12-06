using System;
using System.Collections.Generic;
using System.IO;

namespace _2
{
    internal class Program
    {
        public class Reagent
        {
            public string name;
        }
        static void Main(string[] args)
        {
            Console.Clear();
            Reagent firstReagent = new Reagent();
            Console.Write("Введите название: ");
            firstReagent.name = Console.ReadLine();
            char[] firstNameArray = firstReagent.name.ToCharArray();
            string firstInFirst = "";
            string secondInFirst = "";
            string nameTemp = "";
            string firstInFirstCount = "1";
            string secondInFirstCount = "1";
            string countTemp = "1";

            Dictionary<string, string> FIRST = new Dictionary<string, string>()
            {
                 { "H", " водорода" },
                 { "Li", " лития" },
                 { "Na", " натрия" },
                 { "K", " калия" },
                 { "Rb", " рубидия" },
                 { "Cs", " цезия" },
                 { "Fr", " франция" },
                 { "Ag", " серебра" },
                 { "NH4", " аммония" },
                 { "Be", " бериллия" },
                 { "Mg", " магния" },
                 { "Ca", " кальция" },
                 { "Sr", " стронция" },
                 { "Ba", " бария" },
                 { "Ra", " радия" },
                 { "Zn", " цинка" },
                 { "Cd", " кадмия" },
                 { "Al", " алюминия" },
                 { "Ga", " галлия" },
                 { "In", " индия" },
                 { "Sc", " скандия" },
                 { "Cu", " меди" },
                 { "Hg", " ртути" },
                 { "Fe", " железа" },
                 { "Cr", " хрома" },
                 { "Mn", " марганца" },
                 { "Pb", " свинца" },
                 { "Sn", " олова" },
                 { "Ni", " никеля" },
                 { "Co", " кобальта" },
                 { "Bi", " висмута" },
                 { "Au", " золота" },
                 { "Pt", " платины" }
            };

            Dictionary<string, string> SEC = new Dictionary<string, string>()
            {
                { "OH", "Гидроксид" },
                { "O", "Оксид" },
                { "F", "Фторид" },
                { "Cl", "Хлорид" },
                { "Br", "Бромид" },
                { "I", "Иодид" },
                { "S", "Сульфид" },
                { "HS", "Гидросульфид" },
                { "CN", "Цианид" },
                { "SCN", "Роданид" },
                { "N", "Нитрид" },
                { "P", "Фосфид" },
                { "C", "Карбид" },
                { "Si", "Силицид" },
                { "H", "Гидрид" },
                { "SO4", "Сульфат" },
                { "SO3", "Сульфит" },
                { "S2O3", "Тиосульфат" },
                { "NO3", "Нитрат" },
                { "NO2", "Нитрит" },
                { "CO3", "Карбонат" },
                { "PO4", "Фосфат" },
                { "PO3", "Метафосфат" },
                { "SiO3", "Силикат" },
                { "ClO", "Гипохлорит" },
                { "ClO2", "Хлорит" },
                { "ClO3", "Хлорат" },
                { "ClO4", "Перхлорат" },
                { "BrO3", "Бромат" },
                { "IO3", "Иодат" },
                { "MnO4", "Перманганат" },
                { "CrO4", "Хромат" },
                { "Cr2O7", "Дихромат" },
                { "AlO2", "Алюминат" },
                { "ZnO2", "Цинкат" },
                { "CH3COO", "Ацетат" },
                { "HCOO", "Формиат" },
                { "C2O4", "Оксалат" },
                { "HSO4", "Гидросульфат" },
                { "HSO3", "Гидросульфит" },
                { "HCO3", "Гидрокарбонат" },
                { "HPO4", "Гидрофосфат" },
                { "H2PO4", "Дигидрофосфат" }
            };

            if (!String.IsNullOrEmpty(firstReagent.name))
            {
                for (int i = 0; i < firstNameArray.Length; i++)
                {
                    if (char.IsUpper(firstNameArray[i]) && nameTemp != "")
                    {
                        if (firstInFirst == "") firstInFirst = nameTemp;
                        else secondInFirst = nameTemp;
                        nameTemp = "";
                    }
                    if (char.IsDigit(firstNameArray[i]))
                    {
                        countTemp = Char.ToString(firstNameArray[i]);
                        if (firstInFirst == "") firstInFirstCount = countTemp;
                        else secondInFirstCount = countTemp;
                        continue;
                    }
                    else
                    {
                        nameTemp += firstNameArray[i];
                    }
                }
                if (nameTemp != "")
                {
                    if (firstInFirst == "") firstInFirst = nameTemp;
                    else secondInFirst = nameTemp;
                }
            }
            string[] groups = { "OH", "SO4", "NO3", "CO3", "PO4", "NH4" };
            foreach (string group in groups)
            {
                if (firstReagent.name.Contains(group))
                {
                    secondInFirst = group;
                    secondInFirstCount = "1";
                }
            }

            string filepath = "Recipes.json";

            Dictionary<string, string> recipes = new Dictionary<string, string>();

            FileStream F2 = new FileStream(filepath, FileMode.Open);
            StreamReader reader = new StreamReader(F2);
            string tempStr = reader.ReadToEnd();
            reader.Close();

            string[] lines = tempStr.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Contains(":"))
                {
                    string[] parts = lines[i].Split(':');
                    string key = parts[0].Trim().Trim('"');
                    string value = parts[1].Trim().TrimEnd(',').Trim('"');
                    recipes[key] = value;
                }
            }

            if (recipes.TryGetValue(firstReagent.name, out string savedName))
            {
                Console.WriteLine("Найдено в файле: " + savedName);
            }
            else
            {
                if (SEC.TryGetValue(secondInFirst, out string secName) &&
                    FIRST.TryGetValue(firstInFirst, out string firstName))
                {
                    string fullname = secName + firstName;
                    Console.WriteLine("Сгенерировано: " + fullname);

                    tempStr = tempStr.TrimEnd();
                    tempStr = tempStr.Substring(0, tempStr.Length - 1);

                    tempStr = tempStr + $",\n  \"{firstReagent.name}\": \"{fullname}\"\n}}";

                    FileStream F1 = new FileStream(filepath, FileMode.Create);
                    StreamWriter writer = new StreamWriter(F1);
                    writer.Write(tempStr);
                    writer.Close();
                    Console.WriteLine("Сохранено в Recipes.json");
                }
                else
                {
                    Console.WriteLine("Название не найдено ни в файле, ни в словарях.");
                }
            }

            Console.ReadKey();
        }
    }
}


