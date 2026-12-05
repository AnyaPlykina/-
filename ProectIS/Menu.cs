using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ProectIS
{
    public class Menu
    {
        private Factory factory { get; set; }
        private List<ItemMenu> itemsMenu { get; set; }

        private bool isRunning = true;

        public Menu(Factory factory)
        {
            this.factory = factory;
            InitializeMenu();
        }

        private void InitializeMenu()
        {

            itemsMenu = new List<ItemMenu>
            {
                new ItemMenu(1, "Считать с файла.", LoadFromFile),
                new ItemMenu(2, "Считать с консоли.", LoadFromConsole),
                new ItemMenu(3, "Показать список всех объектов.", factory.PrintAllSeas),
                new ItemMenu(4, "Запись в файл", SaveToFile),
                new ItemMenu(5, "Выход", Stop)
            };
        }
        public void Run()
        {
            while (isRunning)
            {
                PrintMenu();
                if (!GetChoice(out int choice))
                {
                    Console.WriteLine("Введите число от 1 до 5");
                    continue;
                }
                ItemMenu selectedItem = itemsMenu.Find(item => item.Id == choice);
                if (selectedItem != null)
                {
                    selectedItem.Function();
                }
                else
                {
                    Console.WriteLine("Такого пункта нет в меню");
                }
            }
        }
        private bool GetChoice(out int choice)
        {
            try
            {
                choice = int.Parse(Console.ReadLine());
                return true;
            }
            catch (FormatException)
            {
                choice = -1;
                return false;
            }
        }
        private void PrintMenu()
        {
            Console.WriteLine();
            Console.WriteLine("Выберите пункт из меню:");
            foreach (ItemMenu item in itemsMenu)
            {
                Console.WriteLine($"{item.Id}. {item.Description}");
            }
            Console.Write("Ваш выбор: ");
        }

        public void LoadFromFile()
        {
            Console.Write("Введите путь к файлу: ");
            string path = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("Путь не должен быть пустым");
                return;
            }
            try
            {
                foreach (string line in File.ReadAllLines(path))
                {
                    var prop = factory.Splitting(line);
                    NormalizeFileProperties(prop);
                    factory.AddSea(factory.CreateSea(prop));
                }
                AppLogger.Instance.Info("Загружено из файла.");
            }
            catch (Exception ex) { AppLogger.Instance.PError("Ошибка чтения", ex); }
        }

        public void NormalizeFileProperties(List<string> prop)
        {
            if (prop.Count != 6) return;
            prop.RemoveAt(1);
            if (prop[4].ToLower() == "да") prop[4] = "true";
            else if (prop[4].ToLower() == "нет") prop[4] = "false";
        }

        public void LoadFromConsole()
        {
            try
            {
                Console.WriteLine("\nВид (море, окраинное, внутреннее, межостровное):");
                string type = Console.ReadLine().ToLower();

                Console.WriteLine("Название, глубина, соленость (через пробел):");
                var props = factory.Splitting(Console.ReadLine());
                props.Insert(0, type);

                RequestSpecificProperties(type, props);
                factory.AddSea(factory.CreateSea(props));
            }
            catch (Exception ex) { AppLogger.Instance.PError("Ошибка консоли", ex); }
        }

        public void RequestSpecificProperties(string type, List<string> props)
        {
            if (type == "окраинное") props.Add(GetInput("Океан:"));
            else if (type == "внутреннее") props.Add(GetBooleanInput("Высокая испаряемость (да/нет):"));
            else if (type == "межостровное") props.Add(GetInput("Количество островов:"));
        }

        public string GetInput(string message)
        {
            Console.WriteLine(message);
            return Console.ReadLine();
        }

        public string GetBooleanInput(string message)
        {
            string val = GetInput(message).ToLower();
            return val == "да" ? "true" : "false";
        }

        public void SaveToFile()
        {
            Console.Write("Введите путь к файлу: ");
            string path = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("Путь не должен быть пустым");
                return;
            }
            try
            {
                string text = "";
                foreach (Sea sea1 in factory.seas) text += sea1.ToString() + "\n";
                File.WriteAllText(path, text);
                AppLogger.Instance.Info("Сохранено.");
            }
            catch (Exception ex) { AppLogger.Instance.PError("Ошибка записи", ex); }
        }
        private void Stop()
        {
            isRunning = false;
        }
    }
}
