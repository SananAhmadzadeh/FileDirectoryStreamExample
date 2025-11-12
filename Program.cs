Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;


string path = "C:\\Users\\geniu\\Desktop\\MyTestFolder\\test.txt";

//Directory.CreateDirectory(path); -- //Burada C:\\Users\\geniu\\Desktop\\MyTestFolder - MyTestFolder yaradılır
//File.Create(path); -- // Burada isə C:\\Users\\geniu\\Desktop\\MyTestFolder\\test.txt - MyTestFolder daxilində - test.txt yaradılır

//StreamWriter ilə həmin path-da olan test.txt daxilində yazı üçün
using (StreamWriter sw = new StreamWriter(path))
{
    sw.WriteLine("Hər şey dəyişir, dəyişməyən tək şey isə dəyişikliyin məhz özüdür!!!");
}

using (StreamReader sr = new StreamReader(path))
{
    Console.WriteLine(sr.ReadToEnd());
}