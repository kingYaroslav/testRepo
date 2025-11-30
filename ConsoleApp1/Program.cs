using System.Globalization;
using System.Text.RegularExpressions;

//CultureInfo ci = CultureInfo.InstalledUICulture;
//Thread.CurrentThread.CurrentCulture = ci;



string ReadWord(string prompt = "")
{
    string result = "";
    Console.Write(prompt);
    while (true)
    {
        ConsoleKeyInfo k = Console.ReadKey(false);
        if(string.IsNullOrWhiteSpace(k.KeyChar.ToString()))
        {
            //Console.WriteLine(result);
            if (string.IsNullOrWhiteSpace(result))
                return (ReadWord());
            return result;
        }
        else
        {
            result += k.KeyChar;
        }
    }
}
//Console.WriteLine("about to cin");

//Cin();

//Console.WriteLine("'cinnned'");
double CinDouble(string prompt = "")
{
    return double.Parse(
    ReadWord(prompt));
}
int CinInt(string prompt = "")
{
    return int.Parse(
    ReadWord(prompt));
}
float CinFloat(string prompt = "")
{
    return float.Parse(
    ReadWord(prompt));
}
double CinLong(string prompt = "")
{
    return long.Parse(
    ReadWord(prompt));
}

double testOfNewRead = CinDouble();
int testiNt = CinInt();

Console.WriteLine("result is");
Console.WriteLine(testiNt + testOfNewRead);
Console.WriteLine("continuation");


var s = Console.Read();

double d = 6.4;
//6.4  6,4
Console.InputEncoding = System.Text.Encoding.Unicode;
double x = 0;
Console.WriteLine(x);
double x1 = double.Parse(Console.ReadLine());
Console.WriteLine(x1);
Console.WriteLine( x);
Random.Shared.NextDouble();
List<double> list = new List<double>();
list.Add(2);
list.Add(2);
//{ 2,2}
HashSet<double> set = new HashSet<double>();

set.Add(2);
set.Add(2);

//{2}

return;

//string[] s = Console.ReadLine().Split(' ');
//int[] ints = new int[s.Length];
//for (int i = 0; i < s.Length; i++)
//{
//    string s2 = s[i];
//    ints[i] = Convert.ToInt32(s2);
//}
//Console.WriteLine(string.Join(", ", ints));

int[] ints = new int[100];

for (int i1 = 0; i1 < ints.Length; i1++)
{
    ints[i1] = Random.Shared.Next(10);
}
string str = string.Join(", ", ints);
Console.WriteLine(str);
//double m1 = Convert.ToDouble(s);
//double m2 = Convert.ToDouble(Console.ReadLine());

Console.Clear();
int[,] twodimensional = new int[10,10];
for(int i = 0; i <  twodimensional.GetLength(0); i++)
{
    for(int j = 0; j < twodimensional.GetLength(1); j++)
    {
        twodimensional[i, j] = i * 10 + j;
    }
}

    for (int i = 0; i < twodimensional.GetLength(0); i++)
    {
        for (int j = 0; j < twodimensional.GetLength(1); j++)
        {
        int size = twodimensional.GetLength(0);
        //10x10  i i 0 0   5 5   9 9    
        //pobichna diagonal 0 09 1 08 2 07
        int t = twodimensional[i, i];
        twodimensional[i, i] = twodimensional[i, size - i -1];
        twodimensional[i, size - i - 1] = t;
    }
    }


for (int i = 0; i < twodimensional.GetLength(0); i++)
{
    for (int j = 0; j < twodimensional.GetLength(1); j++)
    {
        if( i ==j)
        Console.ForegroundColor = ConsoleColor.Red;
        else
        {
            Console.ForegroundColor = ConsoleColor.Green;
        }
        //if (i == 9 - j)
        //    Console.BackgroundColor = ConsoleColor.Red;
        //else { Console.BackgroundColor = ConsoleColor.Black; }


        Console.Write(twodimensional[i, j]   + "  ");
    }
    Console.WriteLine();
}



twodimensional[0,0] = 0;
twodimensional[1,5] = 5;




int[][] otherway = new int[7][];

otherway[6] = new int[10];

otherway[6][5] = 5;



//double n1 = double.Parse(s);
//int mtry;
//while (!int.TryParse(Console.ReadLine(), out mtry))
//{
//    Console.WriteLine("Invalid input, please enter an integer.");
//}

int[] ar1 = { 1, 2 };
int[] ar2 = { 3, 2 };

//double[] nums = { -1 ,0,54,12,-12,34,-45 };
//double[] positives = nums.Where(x => x > 0).ToArray();
//double[] negatives = nums.Where(x => x < 0).ToArray();
//Console.WriteLine(string.Join(", " , positives));
//Console.WriteLine(string.Join(", " , negatives));




return;




var united = ar1.Concat(ar2);

Dictionary<int, int> slovnyk = new Dictionary<int, int>();
List<int> unique = new List<int>();
foreach (int elem in united)
{
    if (slovnyk.ContainsKey(elem))
    {
        slovnyk[elem]++;
        unique.Remove(elem);
    }
    else
    {
        slovnyk.Add(elem, 1);
        unique.Add(elem);
    }
}

var res =
 united.GroupBy(i => i).Where(g => g.Count() == 1).Select(g => g.Key);


Console.WriteLine(string.Join(", ", united));
Console.WriteLine(string.Join(", ", res));
Console.WriteLine(string.Join(", ", unique));






//int numberOfFriday13(int year) {
//    int answer = 0;
//for (int i = 1; i <= 12; i++) {
//        var d = new DateTime(year, i, 13);
//        if (d.DayOfWeek == DayOfWeek.Friday)
//        {
//            answer++;
//        }
//    }

//    return answer; 
//}

//int totalSum = 0;
//int k = Convert.ToInt32(Console.ReadLine());
//for(int i = 0; i < k; i++)
//{

//    string[] s =  Console.ReadLine().Split(' ');
//    // 1 23 456 3456 
//    foreach(string str in s)
//    {
//        double x = (double.Parse(str));
//    }
//    int A = Convert.ToInt32( s[0]);
//    int B = Convert.ToInt32( s[1]);
//    for(int j = A; j <= B; j++) 
//    {
//        totalSum += numberOfFriday13(j);
//    }
//}
//Console.WriteLine(totalSum);







































//class Solution
//{


static long getReversed(long num)
{
    //string numAsString = num.ToString();
    //var reversedString = numAsString.Reverse();
    //long answer = Convert.ToInt64(reversedString);
    long s = Convert.ToInt64(num.ToString().Reverse());

    return s;
}
//    static bool isNotPalindrom(long num)
//    {

//        return num != getReversed(num);
//    }
//    public static int getFriday13CountinYear(int year)
//    {
//        int count = 0;
//        for (int month = 1; month <= 12; month++)
//        {
//            DateTime date = new DateTime(year, month, 13);
//            if (date.DayOfWeek == DayOfWeek.Friday)
//            {
//                count++;
//            }
//        }
//        return count;
//    }

//    public static void Main(string[] args)
//    {
//        int tests = Convert.ToInt32(Console.ReadLine());
//        int answer = 0;
//        while (tests-- > 0)
//        {
//            string[] inputs = Console.ReadLine().Split(' ');
//            int startYear = Convert.ToInt32(inputs[0]);
//            int b = Convert.ToInt32(inputs[1]);
//           while(startYear <= b)
//            {
//answer += getFriday13CountinYear(startYear);
//                startYear++;
//            }
//        }
//        Console.WriteLine(answer);

//    }

//}



























