using System.Numerics;
using System.Text.RegularExpressions;

string text = "Термин                               «регтест» (regtest)                           всего относится к локальной тестовой сети в блокчейне (например, Bitcoin), среде для регрессионного тестирования в программировании или встроенной функции для проверки текста";
string regexStr = "а";

 
// что ищем
Regex regex = new Regex(regexStr);
// в каком тексте это искать
var matches = regex.Matches(text);




// если совпадений больше 0
if (matches.Count > 0)
{

    // обходим совпадения 
    foreach (Match match in matches)
    {
        Console.WriteLine(match.Value);
    }
}

regexStr = @"\+?\d\s*\(?\d{3}\)?\s*\d{3}\s*\s*-?\s*\d{2}\s*?\s*\d{2}";
string[] phones = { "+79991234567", "+7 (999) 1234567", "+7(999)123-45-67", "8(999)123-4567" };
Regex phoneRegex = new Regex(regexStr);

foreach (string phone in phones)
{
    Console.Write($"phone: {phone}");
    string valid = phoneRegex.IsMatch(phone) ? " Valid" : " isNotValid";
    Console.WriteLine(valid);
}


regexStr = @"^[a-zA-Z0-9_]+\@[a-zA-Z0-9_]+\.[a-zA-Z]{2,}$";

string[] emails = 
    { 
    
    "qwe123@gmail.com", 
    "qwegmail.com", "123@gmail.com", 
    "1q@gmail." 
    };

Regex emailRegex = new Regex(regexStr);

foreach(string email in emails)
{
    Console.Write($"email: {email}");
    string valid = emailRegex.IsMatch(email) ? " Valid" : " IsNotValid";
    Console.WriteLine(valid);
}