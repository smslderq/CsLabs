using NUnit.Framework;

[TestFixture]
public class ExampleTests
{
    [Test]
    public void CheckConfiguration_StandardSetup_ReturnsReady()
    {
        string result = Program.CheckConfiguration(50, 8, true, false);

        Assert.That(result, Is.EqualTo("Сервер готов к запуску."));
    }

    [Test]
    public void CheckConfiguration_ZeroSlots_BlocksLaunch()
    {
        string result = Program.CheckConfiguration(0, 8, true, false);

        Assert.That(result, Is.EqualTo("Запуск невозможен: количество игроков должно быть больше нуля."));
    }

    [Test]
    public void CheckConfiguration_LowMemory_BlocksLaunch()
    {
        string result = Program.CheckConfiguration(50, 1, true, false);

        Assert.That(result, Is.EqualTo("Запуск невозможен: серверу недостаточно оперативной памяти."));
    }

    [Test]
    public void CheckConfiguration_PublicServerWithPassword_WarnsAdmin()
    {
        string result = Program.CheckConfiguration(50, 8, true, true);

        Assert.That(result, Is.EqualTo("Запуск возможен с предупреждением: публичный сервер защищён паролем."));
    }

    [Test]
    public void CheckConfiguration_HighSlotsLowRam_WarnsAdmin()
    {
        string result = Program.CheckConfiguration(150, 4, true, false);

        Assert.That(result, Is.EqualTo(
            "Запуск возможен с предупреждением: для такого количества игроков рекомендуется больше оперативной памяти."));
    }

    [Test]
    public void CheckConfiguration_BlockingErrorBeatsWarning()
    {
        string result = Program.CheckConfiguration(0, 8, true, true);

        Assert.That(result, Is.EqualTo("Запуск невозможен: количество игроков должно быть больше нуля."));
    }
}