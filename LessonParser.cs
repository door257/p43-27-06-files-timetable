static class LessonParser
{
    // Условие: README.md, пункт 1.
    public static Lesson? ParseLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return null;

        string[] parts = line.Split(';');
        if (parts.Length != 4)
            return null;

        string dayText = parts[0].Trim();
        string pairText = parts[1].Trim();
        string subject = parts[2].Trim();
        string room = parts[3].Trim();

        if (!int.TryParse(dayText, out int day) || day < 1 || day > 6)
            return null;

        if (!int.TryParse(pairText, out int pair) || pair < 1 || pair > 6)
            return null;

        if (subject.Length == 0)
            return null;

        return new Lesson(day, pair, subject, room);
    }
}