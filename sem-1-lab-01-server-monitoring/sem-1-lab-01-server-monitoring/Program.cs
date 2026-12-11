using System;
using System.Globalization;

namespace ServerMonitoring
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            // Чтобы дробные числа корректно парсились и через точку, и через запятую
            CultureInfo culture = CultureInfo.InvariantCulture;

            Console.WriteLine("=== Мониторинг игрового сервера перед запуском ===");

            Console.Write("Название сервера: ");
            string serverName = Console.ReadLine() ?? "Без имени";

            Console.Write("Максимум слотов (игроков): ");
            int maxPlayers = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Текущий онлайн (игроков): ");
            int currentOnline = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Всего ОЗУ на сервере (ГБ): ");
            double totalRamGb = double.Parse((Console.ReadLine() ?? "0").Replace(',', '.'), culture);

            Console.Write("Занято ОЗУ процессом сервера (ГБ): ");
            double usedRamGb = double.Parse((Console.ReadLine() ?? "0").Replace(',', '.'), culture);

            Console.Write("Средний пинг игроков (мс): ");
            int avgPingMs = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Режим техработ/теста? (true/false): ");
            bool isMaintenance = bool.Parse(Console.ReadLine() ?? "false");

            // Вычисляемые показатели (приведение int -> double для точного деления)
            int freeSlots = maxPlayers - currentOnline;
            double loadPercent = maxPlayers > 0 ? ((double)currentOnline / maxPlayers) * 100.0 : 0.0;
            double freeRamGb = totalRamGb - usedRamGb;
            double ramUsagePercent = totalRamGb > 0 ? (usedRamGb / totalRamGb) * 100.0 : 0.0;
            double ramPerOnlinePlayerMb = currentOnline > 0 ? (usedRamGb * 1024.0) / currentOnline : 0.0;

            // Логические проверки состояния сервера
            bool highSlotLoad = loadPercent >= 85.0;
            bool highPing = avgPingMs > 120;
            bool lowFreeRam = freeRamGb < 2.0;

            bool needsAttention = highSlotLoad || highPing || (lowFreeRam && !isMaintenance);
            bool readyForPlayers = !isMaintenance && !highPing && !lowFreeRam;

            // Формирование понятной сводки для администратора
            Console.WriteLine("\n==========================================");
            Console.WriteLine("           СВОДКА СОСТОЯНИЯ СЕРВЕРА");
            Console.WriteLine("==========================================");
            Console.WriteLine("Сервер:                  " + serverName);
            Console.WriteLine("Режим техработ/теста:    " + isMaintenance);
            Console.WriteLine("Онлайн:                  " + currentOnline + " / " + maxPlayers + " (свободно слотов: " + freeSlots + ")");
            Console.WriteLine("Загрузка слотов:         " + Math.Round(loadPercent, 1) + "%");
            Console.WriteLine("ОЗУ:                     занято " + Math.Round(usedRamGb, 2) + " из " + Math.Round(totalRamGb, 2) + " ГБ (свободно: " + Math.Round(freeRamGb, 2) + " ГБ)");
            Console.WriteLine("Использование ОЗУ:       " + Math.Round(ramUsagePercent, 1) + "%");
            Console.WriteLine("ОЗУ на 1 игрока (оценка):~" + Math.Round(ramPerOnlinePlayerMb, 1) + " МБ");
            Console.WriteLine("Средний пинг:            " + avgPingMs + " мс");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Высокая загрузка слотов: " + highSlotLoad);
            Console.WriteLine("Высокий пинг (>120 мс):  " + highPing);
            Console.WriteLine("Мало свободной ОЗУ (<2ГБ):" + lowFreeRam);
            Console.WriteLine("Требует внимания админа: " + needsAttention);
            Console.WriteLine("Готов к игровому дню:    " + readyForPlayers);
            Console.WriteLine("==========================================");

            Console.WriteLine("Нажмите Enter для выхода...");
            Console.ReadLine();
        }
    }
}