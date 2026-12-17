



////1 ЗАДАНИЕ

//using System.IO;
//using System.Text;


//static void Main()
//{
//    Console.OutputEncoding = Encoding.UTF8;
//    Console.InputEncoding = Encoding.UTF8;

//    Console.Write("Введите количество контактов (n): ");
//    int n = int.Parse(Console.ReadLine());

//    string path = "contacts.csv";

//    using (var writer = new StreamWriter(path, false, new UTF8Encoding(true)))
//    {
//        writer.WriteLine("name;contact");

//        for (int i = 0; i < n; i++)
//        {
//            Console.WriteLine($"\nКонтакт №{i + 1}");
//            Console.Write("Название контакта: ");
//            string name = Console.ReadLine();
//            Console.Write("Контакт (телефон/email/и т.д.): ");
//            string contact = Console.ReadLine();

//            writer.WriteLine($"{EscapeCsv(name)};{EscapeCsv(contact)}");
//        }
//    }

//    Console.WriteLine($"\nДанные записаны в файл: {Path.GetFullPath(path)}");
//}

//static string EscapeCsv(string value)
//{
//    if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
//        return "\"" + value.Replace("\"", "\"\"") + "\"";
//    return value;
//}















////2 ЗАДАНИЕ




//static void Main()
//{
//    Console.OutputEncoding = Encoding.UTF8;

//    string path = "employees.csv";
//    if (!File.Exists(path))
//    {
//        Console.WriteLine($"Файл не найден: {Path.GetFullPath(path)}");
//        return;
//    }

//    string[] lines = File.ReadAllLines(path, Encoding.UTF8);
//    var rows = lines.Where(l => !string.IsNullOrWhiteSpace(l))
//                    .Select(l => l.Split(';'))
//                    .ToArray();

//    int columns = rows.Max(r => r.Length);
//    int[] widths = new int[columns];

//    foreach (var row in rows)
//        for (int j = 0; j < row.Length; j++)
//            if (row[j].Length > widths[j]) widths[j] = row[j].Length;


//    for (int i = 0; i < rows.Length; i++)
//    {
//        var line = "|";
//        for (int j = 0; j < columns; j++)
//        {
//            string cell = j < rows[i].Length ? rows[i][j] : "";
//            line += " " + cell.PadRight(widths[j]) + " |";
//        }
//        Console.WriteLine(line);
//    }
//}















////3 ЗАДАНИЕ

//static void Main()
//{
//    Console.OutputEncoding = Encoding.UTF8;
//    Console.InputEncoding = Encoding.UTF8;

//    Console.Write("Имя CSV-файла: ");
//    string srcPath = Console.ReadLine();

//    Console.Write("Новая кодировка (utf-8 / utf-16 / windows-1251): ");
//    string encName = Console.ReadLine();

//    Console.Write("Новый разделитель (; , \\t): ");
//    string newDelimiter = Console.ReadLine().Replace("\\t", "\t");

//    Console.Write("Новое имя файла: ");
//    string dstPath = Console.ReadLine();

//    if (!File.Exists(srcPath))
//    {
//        Console.WriteLine("Исходный файл не найден.");
//        return;
//    }

//    Encoding targetEnc = GetEncoding(encName);
//    char oldDelimiter = DetectDelimiter(File.ReadLines(srcPath).FirstOrDefault());

//    using (var reader = new StreamReader(srcPath))
//    using (var writer = new StreamWriter(dstPath, false, targetEnc))
//    {
//        string line;
//        while ((line = reader.ReadLine()) != null)
//        {
//            string[] parts = ParseCsvLine(line, oldDelimiter);
//            for (int i = 0; i < parts.Length; i++)
//                parts[i] = EscapeCsv(parts[i], newDelimiter);
//            writer.WriteLine(string.Join(newDelimiter, parts));
//        }
//    }

//    Console.WriteLine($"\nФайл переписан: {Path.GetFullPath(dstPath)}");
//}

//static string[] ParseCsvLine(string line, char delimiter)
//{
//    var result = new List<string>();
//    bool inQuotes = false;
//    var sb = new StringBuilder();

//    for (int i = 0; i < line.Length; i++)
//    {
//        char c = line[i];
//        if (inQuotes)
//        {
//            if (c == '"')
//            {
//                if (i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; }
//                else inQuotes = false;
//            }
//            else sb.Append(c);
//        }
//        else
//        {
//            if (c == '"') inQuotes = true;
//            else if (c == delimiter) { result.Add(sb.ToString()); sb.Clear(); }
//            else sb.Append(c);
//        }
//    }
//    result.Add(sb.ToString());
//    return result.ToArray();
//}

//static string EscapeCsv(string value, string delimiter)
//{
//    if (value.Contains(delimiter) || value.Contains('"') || value.Contains('\n'))
//        return "\"" + value.Replace("\"", "\"\"") + "\"";
//    return value;
//}

//static char DetectDelimiter(string line)
//{
//    if (string.IsNullOrEmpty(line)) return ';';
//    if (line.Contains(';')) return ';';
//    if (line.Contains(',')) return ',';
//    if (line.Contains('\t')) return '\t';
//    return ';';
//}

//static Encoding GetEncoding(string name)
//{
//    name = name.Trim().ToLower();
//    switch (name)
//    {
//        case "utf-8":
//        case "utf8": return new UTF8Encoding(true);
//        case "utf-16":
//        case "utf16": return Encoding.Unicode;
//        case "windows-1251":
//        case "cp1251":
//            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
//            return Encoding.GetEncoding(1251);
//        default:
//            Console.WriteLine("Неизвестная кодировка, используется UTF-8.");
//            return new UTF8Encoding(true);
//    }
//}
