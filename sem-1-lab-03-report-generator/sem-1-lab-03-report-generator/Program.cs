using System;
using System.IO;

namespace sem_1_lab_03_report_generator
{
    public class Program
    {
        public static void Main(string[] args)
        {
            if (File.Exists("event_server.log"))
            {
                string[] lines = File.ReadAllLines("event_server.log");
                Console.WriteLine(BuildReport(lines));
            }
        }

        public static string BuildReport(string[] lines)
        {
            if (lines == null || lines.Length == 0)
            {
                return string.Empty;
            }

            string eventTitle = ReadAfterMarker(lines, "Событие началось: ");
            DateTime eventDay = ReadEventDate(lines);
            string champion = ReadChampion(lines);
            int championScore = ReadValueBetween(lines, $"{champion} получили ", " очков события");
            string awardItem = ReadAfterMarker(lines, "получили ивентовый предмет: ");

            string secondClan = ReadSecondClan(lines).Replace("ые ", "ых ").Replace("волки", "волков");
            int secondScore = ReadValueBetween(lines, "утешительную награду: ", " очков");

            int warningTotal = CountByTag(lines, "[Warning]");
            int errorTotal = CountByTag(lines, "[Error]");
            string mvpPlayer = ReadTopPlayer(lines);

            string summary =
                $"# Итоги события: {eventTitle}\n" +
                $"Дата: {eventDay:dd.MM.yyyy}\n" +
                $"Победитель: {champion}\n" +
                $"Очки победителя: {championScore}\n" +
                $"Ивентовый предмет: {awardItem}\n" +
                $"Утешительная награда {secondClan}: {secondScore} очков\n" +
                $"Предупреждений во время события: {warningTotal}\n" +
                $"Ошибок во время события: {errorTotal}";

            if (!string.IsNullOrEmpty(mvpPlayer))
            {
                summary += $"\n{mvpPlayer}";
            }

            return summary;
        }

        private static DateTime ReadEventDate(string[] lines)
        {
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Contains("Событие началось:"))
                {
                    return DateTime.ParseExact(lines[i].Substring(0, 10), "yyyy-MM-dd", null);
                }
            }

            return DateTime.MinValue;
        }

        private static string ReadChampion(string[] lines)
        {
            bool active = false;
            const string tag = " объявлены победителями события";

            for (int i = 0; i < lines.Length; i++)
            {
                if (InEventWindow(lines[i], ref active) && lines[i].Contains(tag))
                {
                    int from = lines[i].LastIndexOf("] ") + 2;
                    int to = lines[i].IndexOf(tag);
                    return lines[i].Substring(from, to - from);
                }
            }

            return string.Empty;
        }

        private static string ReadSecondClan(string[] lines)
        {
            bool active = false;
            const string tag = " получили утешительную награду:";

            for (int i = 0; i < lines.Length; i++)
            {
                if (InEventWindow(lines[i], ref active) && lines[i].Contains(tag))
                {
                    int from = lines[i].LastIndexOf("] ") + 2;
                    int to = lines[i].IndexOf(tag);
                    return lines[i].Substring(from, to - from);
                }
            }

            return string.Empty;
        }

        private static string ReadAfterMarker(string[] lines, string marker)
        {
            bool active = false;

            for (int i = 0; i < lines.Length; i++)
            {
                if (InEventWindow(lines[i], ref active) && lines[i].Contains(marker))
                {
                    int start = lines[i].IndexOf(marker) + marker.Length;
                    return lines[i].Substring(start).Trim();
                }
            }

            return string.Empty;
        }

        private static int ReadValueBetween(string[] lines, string startTag, string endTag)
        {
            bool active = false;

            for (int i = 0; i < lines.Length; i++)
            {
                if (InEventWindow(lines[i], ref active) && lines[i].Contains(startTag) && lines[i].Contains(endTag))
                {
                    int start = lines[i].IndexOf(startTag) + startTag.Length;
                    int end = lines[i].IndexOf(endTag, start);
                    return int.Parse(lines[i].Substring(start, end - start));
                }
            }

            return 0;
        }

        private static int CountByTag(string[] lines, string tag)
        {
            bool active = false;
            int total = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (InEventWindow(lines[i], ref active) && lines[i].Contains(tag))
                {
                    total++;
                }
            }

            return total;
        }

        private static string ReadTopPlayer(string[] lines)
        {
            bool active = false;
            string bestName = string.Empty;
            int bestCount = -1;

            for (int i = 0; i < lines.Length; i++)
            {
                if (InEventWindow(lines[i], ref active) && lines[i].Contains("Игрок ") && lines[i].Contains(" победил "))
                {
                    int nameStart = lines[i].IndexOf("Игрок ") + 6;
                    int mid = lines[i].IndexOf(" победил ");
                    int end = lines[i].IndexOf(" врагов");

                    string player = lines[i].Substring(nameStart, mid - nameStart);
                    int kills = int.Parse(lines[i].Substring(mid + 9, end - (mid + 9)));

                    if (kills > bestCount)
                    {
                        bestCount = kills;
                        bestName = player;
                    }
                }
            }

            return bestCount >= 0 ? $"Лучший игрок: {bestName} (побеждено врагов: {bestCount})" : string.Empty;
        }

        private static bool InEventWindow(string line, ref bool active)
        {
            if (line.Contains("Событие началось:"))
            {
                active = true;
                return true;
            }

            if (active && line.Contains("Событие \"") && line.Contains("\" закрыто"))
            {
                active = false;
                return true;
            }

            return active;
        }
    }
}