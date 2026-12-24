using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public static class Calculation
    {
        // Цены и монтаж — только в файле расчёта
        private static readonly Dictionary<string, int> prices = new Dictionary<string, int>
        {
            { "грильято", 900 },
            { "кассета", 1100 },
            { "реечный", 750 },
            { "акустический", 1400 }
        };

        private const int MountPrice = 400;

        // Файлы рядом с exe
        private static string HistoryPath =>
            Path.Combine(Application.StartupPath, "history.txt");

        private static string JournalPath =>
            Path.Combine(Application.StartupPath, "journal.txt");

        // Проверка ввода и расчёт. Возвращает null, если ввод не принят.
        public static string Calculate(string time, string employee,
                                       string obj, string areaText,
                                       string system, string mount)
        {
            // 1. Объект
            if (string.IsNullOrWhiteSpace(obj))
            {
                WriteJournal($"[ERROR] {time}, Ввод не принят: пустой объект");
                return null;
            }

            // 2. Площадь
            if (!int.TryParse(areaText?.Trim(), out int area) || area <= 0)
            {
                WriteJournal($"[ERROR] {time}, Ввод не принят: площадь «{areaText}»");
                return null;
            }

            // 3. Система
            if (string.IsNullOrEmpty(system) || !prices.ContainsKey(system))
            {
                WriteJournal($"[ERROR] {time}, Ввод не принят: система «{system}»");
                return null;
            }

            // 4. Монтаж
            if (mount != "да" && mount != "нет")
            {
                WriteJournal($"[ERROR] {time}, Ввод не принят: монтаж «{mount}»");
                return null;
            }

            // 5. Сумма
            long total = (long)area * prices[system];
            if (mount == "да")
                total += (long)area * MountPrice;

            string resultText = "Карточка объекта: " + total;

            // 6. Строка истории: время, сотрудник (если есть), ввод — фраза
            var parts = new List<string> { time };
            if (!string.IsNullOrWhiteSpace(employee))
                parts.Add(employee.Trim());
            parts.Add(obj.Trim());
            parts.Add(area.ToString());
            parts.Add(system);
            parts.Add(mount);

            string line = string.Join(", ", parts) + " — " + resultText;

            // 7. Пишем в файл истории и в журнал [INFO]
            try { File.AppendAllText(HistoryPath, line + Environment.NewLine); }
            catch { }

            WriteJournal("[INFO] " + line);

            return line;
        }

        // Запись в журнал (не стирается кнопкой «Очистить»)
        public static void WriteJournal(string text)
        {
            try { File.AppendAllText(JournalPath, text + Environment.NewLine); }
            catch { }
        }

        // Загрузка истории из файла (для показа на форме при запуске)
        public static string[] LoadHistory()
        {
            try
            {
                if (!File.Exists(HistoryPath)) return new string[0];
                return File.ReadAllLines(HistoryPath);
            }
            catch
            {
                return new string[0];
            }
        }

        // Очистка файла истории + запись [INFO] в журнал
        public static void ClearHistory(string time, string employee)
        {
            try { File.WriteAllText(HistoryPath, string.Empty); }
            catch { }

            string who = string.IsNullOrWhiteSpace(employee) ? "" : ", " + employee.Trim();
            WriteJournal($"[INFO] {time}{who}, История очищена");
        }
    }
}