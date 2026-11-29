using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();

            Dictionary<string, string> molecules = new Dictionary<string, string>()
            {
                { "H2O", "Вода"},
                {"CO2", "Углекислый газ"},
                {"CO", "Угарный газ"},
                {"O2", "Кислород"},
                {"O3", "Озон"},
                {"H2", "Водород"},
                {"N2", "Азот"},
                {"Cl2", "Хлор"},
                {"CH4", "Метан"},
                {"C2H6", "Этан"},
                {"C3H8", "Пропан"},
                {"C4H10", "Бутан"},
                {"C2H4", "Этилен"},
                {"C2H2", "Ацетилен"},
                {"C2H6O", "Этанол"},
                {"CH4O", "Метанол"},
                {"C2H4O2", "Уксусная кислота"},
                {"CH2O2", "Муравьиная кислота"},
                {"C3H6O", "Ацетон"},
                {"C6H12O6", "Глюкоза"},
                {"NaCl", "Поваренная соль"},
                {"HCl", "Соляная кислота"},
                {"NaOH", "Гидроксид натрия"},
                {"KOH", "Гидроксид калия"},
                {"LiOH", "Гидроксид лития"},
                {"H2SO4", "Серная кислота"},
                {"H2SO3", "Сернистая кислота"},
                {"H2S", "Сероводород"},
                {"HNO3", "Азотная кислота"},
                {"HNO2", "Азотистая кислота"},
                {"NH3", "Аммиак"},
                {"NH4Cl", "Хлорид аммония"},
                {"CaCO3", "Карбонат кальция"},
                {"CaCl2", "Хлорид кальция"},
                {"CaO", "Оксид кальция"},
                {"CaH2O2", "Гидроксид кальция"},
                {"Fe2O3", "Оксид железа (III)"},
                {"FeO", "Оксид железа (II)"},
                {"FeCl3", "Хлорид железа (III)"},
                {"FeCl2", "Хлорид железа (II)"},
                {"Al2O3", "Оксид алюминия"},
                {"AlCl3", "Хлорид алюминия"},
                {"CuO", "Оксид меди (II)"},
                {"CuSO4", "Сульфат меди (II)"},
                {"CuCl2", "Хлорид меди (II)"},
                {"SO2", "Сернистый газ"},
                {"SO3", "Оксид серы (VI)"},
                {"SiO2", "Диоксид кремния"},
                {"H2SiO3", "Кремниевая кислота"},
                {"H3PO4", "Ортофосфорная кислота"}
            };

            Console.Write("Введите формулу: ");
            string usersInput = Console.ReadLine();
            if (molecules.TryGetValue(usersInput, out string name))
                Console.WriteLine(name);
            else
                Console.WriteLine("Название не найдено");
            Console.ReadKey();

        }
    }
}
