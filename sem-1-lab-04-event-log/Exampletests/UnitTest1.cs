using System;
using System.IO;
using NUnit.Framework;

namespace Exampletests
{
    public class Tests
    {
        private LogEntry[] _entries = Array.Empty<LogEntry>();

        [SetUp]
        public void Setup()
        {
            Assert.That(File.Exists("event_server.log"), Is.True, "Файл event_server.log не найден рядом с тестами.");
            string[] lines = File.ReadAllLines("event_server.log");
            _entries = Program.ParseLog(lines);
        }

        [Test]
        public void ParseLog_ReadsNonEmptyEntries()
        {
            Assert.That(_entries, Is.Not.Empty);
            Assert.That(_entries[0].Level, Is.Not.Null.And.Not.Empty);
            Assert.That(_entries[0].Category, Is.Not.Null.And.Not.Empty);
        }

        [Test]
        public void FilterByLevel_ReturnsMatchingLevelOnly()
        {
            LogEntry[] errors = Program.FilterByLevel(_entries, "Error");

            foreach (LogEntry entry in errors)
            {
                Assert.That(entry.Level, Is.EqualTo("Error"));
            }
        }

        [Test]
        public void FilterByCategory_ReturnsMatchingCategoryOnly()
        {
            LogEntry[] combat = Program.FilterByCategory(_entries, "Combat");

            foreach (LogEntry entry in combat)
            {
                Assert.That(entry.Category, Is.EqualTo("Combat"));
            }
        }

        [Test]
        public void FilterByDate_ReturnsMatchingDateOnly()
        {
            DateTime targetDate = new DateTime(2026, 9, 2);
            LogEntry[] filtered = Program.FilterByDate(_entries, targetDate);

            foreach (LogEntry entry in filtered)
            {
                Assert.That(entry.Timestamp.Date, Is.EqualTo(targetDate.Date));
            }
        }

        [Test]
        public void Search_FindsTextCaseInsensitively()
        {
            LogEntry[] found = Program.Search(_entries, "сервер");

            Assert.That(found, Is.Not.Empty);
            foreach (LogEntry entry in found)
            {
                Assert.That(entry.Message.ToLowerInvariant(), Does.Contain("сервер"));
            }
        }

        [Test]
        public void CountByLevel_MatchesFilteredCount()
        {
            int count = Program.CountByLevel(_entries, "Warning");
            LogEntry[] filtered = Program.FilterByLevel(_entries, "Warning");

            Assert.That(count, Is.EqualTo(filtered.Length));
        }

        [Test]
        public void GetServerStatus_ReturnsCriticalWhenServerFatalExists()
        {
            string status = Program.GetServerStatus(_entries);

            Assert.That(status, Does.StartWith("КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен"));
        }

        [Test]
        public void ExportFiltered_WritesLogLinesToFile()
        {
            string tempPath = Path.Combine(Path.GetTempPath(), "test_filtered_events.log");
            LogEntry[] warnings = Program.FilterByLevel(_entries, "Warning");

            try
            {
                Program.ExportFiltered(tempPath, warnings);
                Assert.That(File.Exists(tempPath), Is.True);
                string[] exportedLines = File.ReadAllLines(tempPath);
                Assert.That(exportedLines.Length, Is.EqualTo(warnings.Length));
            }
            finally
            {
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                }
            }
        }
    }
}