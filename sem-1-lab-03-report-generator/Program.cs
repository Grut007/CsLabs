using System;
using System.IO;

namespace sem_1_lab_03_event_report
{
    public class Program
    {
        public static void Main()
        {
            try
            {
                string[] lines = File.ReadAllLines("event_server.log");
                Console.WriteLine(BuildReport(lines));
            }
            catch (IOException error)
            {
                Console.WriteLine("Не удалось прочитать журнал: " + error.Message);
            }
            catch (UnauthorizedAccessException error)
            {
                Console.WriteLine("Нет доступа к журналу: " + error.Message);
            }
        }

        public static string BuildReport(string[] lines)
        {
            string date = "";
            string winner = "";
            string winnerPoints = "";
            string item = "";
            string consolationReward = "";
            string pointsPlayer = "";
            string pointsValue = "";
            int warnings = 0;
            int errors = 0;
            int eventStart = -1;
            int eventEnd = lines.Length;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Contains("Событие началось: Восстание Ледяного Пламени"))
                {
                    eventStart = i;
                    break;
                }
            }
            if (eventStart == -1)
            {
                return "Событие не найдено.";
            }
            for (int i = eventStart; i < lines.Length; i++)
            {
                if (lines[i].Contains("Событие \"Восстание Ледяного Пламени\" закрыто"))
                {
                    eventEnd = i + 1;
                    break;
                }
            }

            string firstLine = lines[eventStart];
            int dateEnd = firstLine.IndexOf(' ');
            string dateText = firstLine.Substring(0, dateEnd);
            DateTime eventDate = DateTime.Parse(dateText);
            date = eventDate.ToString("dd.MM.yyyy");

            for (int i = eventStart; i < eventEnd; i++)
            {
                string line = lines[i];
                if (line.Contains("[Warning]"))
                {
                    warnings++;
                }

                if (line.Contains("[Error]"))
                {
                    errors++;
                }

                if (line.Contains("[Reward]") && line.Contains(" объявлены победителями события"))
                {
                    int messageStart = line.IndexOf("] ") + 2;
                    int winnerEnd = line.IndexOf(" объявлены победителями");
                    winner = line.Substring(messageStart, winnerEnd - messageStart);
                }

                if (line.Contains("[Loot]") && line.Contains("получили ивентовый предмет:"))
                {
                    int itemStart = line.IndexOf("получили ивентовый предмет:") + "получили ивентовый предмет:".Length;
                    item = line.Substring(itemStart).Trim();
                }

                if (line.Contains("[Reward]") && line.Contains("утешительную награду:"))
                {
                    int rewardStart = line.IndexOf("утешительную награду:") + "утешительную награду:".Length;
                    consolationReward = line.Substring(rewardStart).Trim();
                }

            }

            for (int i = eventStart; i < eventEnd; i++)
            {
                string line = lines[i];
                if (line.Contains("[Reward]") && line.Contains(" получили ") && line.Contains(" очков события"))
                {
                    int messageStart = line.IndexOf("] ") + 2;
                    int pointsStart = line.IndexOf(" получили ", messageStart);
                    int valueStart = pointsStart + " получили ".Length;
                    int pointsEnd = line.IndexOf(" очков события", valueStart);

                    pointsPlayer = line.Substring(messageStart, pointsStart - messageStart).Trim();
                    pointsValue = line.Substring(valueStart, pointsEnd - valueStart).Trim();

                    if (pointsPlayer == winner)
                    {
                        winnerPoints = pointsValue;
                        break;
                    }
                }
            }

            string report = "# Итоги события: Восстание Ледяного Пламени\n\n";
            report += "Дата: " + date + "\n";
            report += "Победитель: " + winner + "\n";
            report += "Очки победителя: " + winnerPoints + "\n";
            report += "Ивентовый предмет: " + item + "\n";
            report += "Утешительная награда Железных волков: " + consolationReward + "\n";
            report += "Предупреждений во время события: " + warnings + "\n";
            report += "Ошибок во время события: " + errors;
            return report;
        }
    }
}
