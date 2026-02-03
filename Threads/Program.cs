using System.IO;

Console.WriteLine("Task 1");

List<int> numbers = new List<int>();

for (int i = 0; i < 100; i++)
{
    numbers.Add(i);
}

bool isFibonacci(int n)
{
    if (n == 0 || n == 1)
    {
        return true;
    }

    int perfectSquarePos = 5 * n * n + 4;
    int perfectSquareNeg = 5 * n * n - 4;

    int sqrtPos = (int)Math.Sqrt(perfectSquarePos);
    int sqrtNeg = (int)Math.Sqrt(perfectSquareNeg);

    if (sqrtPos * sqrtPos == perfectSquarePos || sqrtNeg * sqrtNeg == perfectSquareNeg)
    {
        return true;
    }

    return false;
}

bool isPrime(int n)
{
    if (n <= 1) return false;

    int count = 0;

    for (int i = 1; i <= n; i++)
    {
        if (n % i == 0) { count++; }
        if (count > 2) { return false; }
    }

    return count == 2;
}

List<int> fibNums = new List<int>();
List<int> primeNums = new List<int>();

for (int i = 0; i < 100; i++)
{
    if (isFibonacci(i)) { fibNums.Add(i); }
    if (isPrime(i)) {  primeNums.Add(i); }
}

File.WriteAllText("task1_fib.txt", string.Join(" ", fibNums));
File.WriteAllText("task1_prime.txt", string.Join(" ", primeNums));

string primesRead = File.ReadAllText("task1_prime.txt");
Console.WriteLine(primesRead);

string fibRead = File.ReadAllText("task1_fib.txt");
Console.WriteLine(fibRead);

Console.WriteLine("Task 1 has successfully ended!");


Console.WriteLine("Task 2");

var task2Text = File.ReadAllText("task2.txt");
Console.WriteLine(task2Text);

Console.WriteLine("Enter a word to replace: ");
string? wordToReplace = Console.ReadLine();

Console.WriteLine("Enter a word to replace with: ");
string? wordToReplaceWith = Console.ReadLine();

string[] text2Splitted = task2Text.Split(' ');

string newText2 = string.Empty;

foreach (var word in  text2Splitted)
{
    if (word == wordToReplace) { newText2 += wordToReplaceWith + " "; }
    else { newText2 += word + " "; }
}

File.WriteAllText("task2.txt" ,newText2);

Console.WriteLine("Changed: ");
var task2TextChanged = File.ReadAllText("task2.txt");
Console.WriteLine(task2TextChanged);


Console.WriteLine("Task 3");
var task3Text = File.ReadAllText("task3.txt");
Console.WriteLine(task3Text);

string[] text3Splitted = task3Text.Split(' ', ',', '.', '!', '?', ':');

Console.WriteLine("Enter words to moderate (via space): ");
string? wordsToModerate = Console.ReadLine();

string[] wordsToModerateSplitted = wordsToModerate.Split(' ');

string moderatedText3 = string.Empty;

foreach (var word in text3Splitted)
{
    if (wordsToModerate.Contains(word)) { moderatedText3 += new string('*', word.Length) + " "; }
    else { moderatedText3 += word + " "; }
}

File.WriteAllText("task3.txt", moderatedText3);
Console.WriteLine("Changed: ");
Console.WriteLine(File.ReadAllText("task3.txt"));


Console.WriteLine("Task 4");
var text4Read = File.ReadAllText("task4.txt");
Console.WriteLine(text4Read);

string text4Reversed = new string (text4Read.ToCharArray().Reverse().ToArray());

File.WriteAllText("task4.txt", text4Reversed);

Console.WriteLine("Changed: ");
var text4ReadChanged = File.ReadAllText("task4.txt");
Console.WriteLine(text4ReadChanged);


Console.WriteLine("Task 5");

List<int> nums = new List<int>();

Random rnd = new Random();

for (int i = 0; i < 100000; i++)
{
    nums.Add(rnd.Next(-100000, 100000));
}

File.WriteAllText("task5.txt", string.Join(" ", nums));

var numsRead5 = File.ReadAllText("task5.txt");
List<int> nums5 = new List<int>();

string[] nums5Splitted = numsRead5.Split(' ');

List<int> posNums = new List<int>();
List<int> negNums = new List<int>();
List<int> zeroNums = new List<int>();
List<int> twoDigitNums = new List<int>();
List<int> fiveDigitNums = new List<int>();

int countPos = 0;
int countNeg = 0;
int countZero = 0;
int countTwoDigit = 0;
int countFiveDigit = 0;

foreach (string num in nums5Splitted)
{
    int number = int.Parse(num);

    if (number < 0) { negNums.Add(number); countNeg++; }
    else if (number > 0) { posNums.Add(number); countPos++; }
    else { zeroNums.Add(number); countZero++; }

    if (number > -100 && number <= -10 || number >= 10 && number < 100)
    {
        twoDigitNums.Add(number);
        countTwoDigit++;
    }
    else if (number > -100000 && number <= -10000 || number >= 10000 && number < 100000)
    {
        fiveDigitNums.Add(number);
        countFiveDigit++;
    }
}

File.WriteAllText("task5_pos.txt", string.Join(" ", posNums));
File.WriteAllText("task5_neg.txt", string.Join(" ", negNums));
File.WriteAllText("task5_zero.txt", string.Join(" ", zeroNums));
File.WriteAllText("task5_twoDigit.txt", string.Join(" ", twoDigitNums));
File.WriteAllText("task5_fiveDigit.txt", string.Join(" ", fiveDigitNums));

Console.WriteLine($"Pos Nums: {countPos}");
Console.WriteLine($"Neg Nums: {countNeg}");
Console.WriteLine($"Zero Nums: {countZero}");
Console.WriteLine($"Two Digit Nums: {countTwoDigit}");
Console.WriteLine($"Five Digit Nums: {countFiveDigit}");


Console.WriteLine("Task 6");

Console.WriteLine("Enter mask in format *.<extention>: ");
var extention = Console.ReadLine();

var files = Directory.GetFiles(@"D:\IT STEP\C#\Threads\Threads\testMask", extention, SearchOption.AllDirectories);

Console.WriteLine("Found: ");
foreach (var file in files)
{
    Console.WriteLine(file);
}


Console.WriteLine("\nTask 7");

Console.WriteLine("Enter mask in format *.<extention>: ");
var extention2 = Console.ReadLine();

var files2 = Directory.GetFiles(@"D:\IT STEP\C#\Threads\Threads\testMask", extention2, SearchOption.AllDirectories);

Console.WriteLine("Found: ");
foreach (var file in files2)
{
    Console.WriteLine($"Deleted: {file}");
    File.Delete(file);
}



