using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
/*
namespace test
{
    abstract class AbstractBase
    {
        protected void PrivateMethodA()
        {
            Console.WriteLine("AbstractBase.PrivateMethodA()");

        }
        public void PublicMethodA()
        {
            Console.WriteLine("AbstractBase.PublicMethodA()");
        }
        public abstract void AbstractMethodA();
    }
    class Derived : AbstractBase
    {
        public override void AbstractMethodA()
        {
            Console.WriteLine("DerivedAbstract");
            PrivateMethodA();
        }
    }


    class Math
    {
        public static int fiv(int n)
        {
            if (n < 2)
            {
                return 1;
            }
            else
            {
                return fiv(n-1)+fiv(n-2);
            }
        }

        public static void Swap(ref int a,ref  int b)
        {
            int dmp = a;
            a = b;
            b = dmp;

        }
        public static int cal(string a, int b, int c)
        {
            
            int output = a switch
            {
                "덧셈" => b + c,
                "뺄셈" => b - c,
                "곱셈" => b * c,
                "나눗셈" => b / c
            };
            return output;

            
        }
        public static void sosu()
        {
            Console.WriteLine("몇번째?");
            int n = int.Parse(Console.ReadLine());
            int count = 2;
            int j = 0;
            while (true)
            {
                if (count == 2)
                {
                    j = 1;
                    
                }
                for (int i = 2; i < count; i++)
                {
                    if (count % i == 0)
                    {
                        break;
                    }
                    if (i == count - 1)
                    {
                        j++;


                    }
                }
                if (n == j) { Console.WriteLine(count); break; }
                count++;

            }
        }
        public static void fac()
        {
            Console.Write("정수 입력 : ");
            int n = int.Parse(Console.ReadLine());
            static int fac2(int a)
            {
                if (a == 1) { return 1; }
                else
                {
                    return a * fac2(a - 1);
                }
            }
            Console.WriteLine($"{n}번째 팩토리얼 수 : {fac2(n)}");
        }

        public static void avg()
        {
            Console.Write(" 점수들 입력 : ");
            string [] k = Console.ReadLine().Split(new string[] {","}, StringSplitOptions.TrimEntries);
            static float avg2(params string[] a)
            {
                int sum = 0;
                foreach(string s in a)
                {
                    int k = int.Parse(s);
                    sum += k;

                }
                float avar = sum / a.Length;
                return avar;
            }
            Console.WriteLine(avg2(k));
        }
    }
    class NameCard
    {
        public string Name { get; set; } = "unknown";
        public int Age { get; set; } = 1;


    }
    record Here
    {
        public string To
        {
            get; init;
        }
        public string From { get; init; }
        public int Amount { get; init; }
        public override string ToString()
        {
            return $"{From, -10} -> {To, -10} : {Amount}";
        }
    }
    class here
    {
        public string To
        {
            get; init;
        }
        public string From { get; init; }
        public int Amount { get; init; }
        public override string ToString()
        {
            return $"{From,-10} -> {To,-10} : {Amount}";
        }
        public override bool Equals(object obj)
        {
            here z = (here) obj;
            if ( this.From == z.From &&  this.Amount == z.Amount && this.To == z.To)
            {
                return true;
            }
            else { return false; }
        }
    }
    class Program
    {
        static void change(string n)
        {
            int count = 0;
            string a = "I still have a dream. It is a dream deeply rooted in the American dream. I have a dream that one day this nation will rise up and live out the true meaning of its creed. We hold these truths to be self-evident that all men are created equal. I have a dream that one day out in the red hills of Georgia the sons of former slaves and the sons of former slaveowners will be able to sit down together at the table of brotherhood. I have a dream that one day even the state of Mississippi, a state sweltering with the heat of oppression, will be transformed into an oasis of freedom and justice. I have a dream that my four little children will one day live in a nation where they will not be judged by the color of their skin but by their character. I have a dream today. I have a dream that one day down in Alabama, with its vicious racists, with its governor having his lips dripping with the words of interposition and nullification; that one day right down in Alabama little black boys and black girls will be able to join hands with little white boys and white girls as sisters and brothers. I have a dream today. I have a dream that one day every valley shall be engulfed, every hill shall be exalted and every mountain shall be made low, the rough places will be made plains and the crooked places will be made straight and the glory of the Lord shall be revealed and all flesh shall see it together.";
            string[] sent = a.Split(new string[] { "." }, StringSplitOptions.None);
            foreach (string words in sent)
            {
                string[] word = words.Split(new string[] { " " }, StringSplitOptions.None);
                foreach (string word2 in word)
                {
                    if (word2 == "dream")
                    {
                        count++;
                    }
                }
                Console.WriteLine(words.Replace("dream", "hope"));
            }
            Console.WriteLine(count);
        }
        static void yang(int n)
        {
            string a = n > 0 ? "양수" : "음수";
            Console.WriteLine(a);
        }
        static void PrintArray(System.Array array)
        {
            foreach(var e in array)
            {
                Console.Write(e);
                Console.WriteLine(); 
            }
        }
        static void Main(string[] args)
        {
            char[] array = new char[('ㅎ' - 'ㄱ' + 1)];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = (char)('ㄱ' + 1);
            }

            PrintArray(array[..]);
            PrintArray(array[5..]);
            PrintArray(array[5..10]);
            PrintArray(array[^4..^1]);

            for (int i = 0;i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    for (int k = 0; k < 2; k++)
                    {
                        
                    }
                }
            }
        }
    }
}*/
/*
namespace d
{
    class MyList
    {
        private int[] array;
        public MyList() {
            array = new int[3];
        }
        public int this[int index]
        {
            get
            {
                return array[index];
            }
            set
            {
                if (index > array.Length)
                {
                    Array.Resize<int>(ref array, index + 1);

                }
                array[index] = value;
            }
        }
    }
    class namecard
    {
        public string name
        {
            get;set;
        }
        public DateTime birthday { get; set; }
        public int Age
        {
            get
            {
                return new DateTime(DateTime.Now.Subtract(birthday).Ticks).Year;
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            namecard cho = new namecard()
            {
                name = "아잉",
                birthday = new DateTime(1999, 4,18)
            };
            Console.Write(cho.name);
            Console.WriteLine(cho.birthday.ToShortDateString());
            Console.WriteLine(cho.Age);
        }
    }
}*/
/*
namespace fuck
{
    
    class mainApp
    {
        static void hash()
        {
            Hashtable ht = new Hashtable();

            Console.Write("회사 : ");
            string a = Console.ReadLine();
            ht[a] = $"www.{a}.com";

            Console.WriteLine(ht[a]);
        }
        static bool Sosu(int a)
        {
            int k = 0;
            if (a == 1)
            {
                return false;
            }
            else if (a == 2)
            {
                return true;
            }
            for (int i = 2; i < a; i++)
            {
                if (a % i == 0)
                {
                    break;
                }
                else if (i == a - 1)
                {
                    k = 1; 
                }

            }

            if (k == 1)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        static void chit()
        {
            Console.Write("숫자를 입력해 : ");
            string a = Console.ReadLine() ;
            int ab = int.Parse(a) ;
            int sum = 0 ;
            for(int i=0; i<a.Length; i++)
            {
                char b = a[i] ;
                int c = (int)b - 48 ;
                sum += c ;
                

            }

            if (ab % 2 == 0)
            {
                Console.WriteLine($"{a} is Harshad number");
            }
            else if (Sosu((ab /sum)) == true)
            {
                Console.WriteLine($"{a} is morgan number");
            }
            else
            {
                Console.WriteLine($"Neither");
            }






        }

        static void Main(string[] args)
        {
            chit();
        }
    }
}*/
namespace gal
{
    class dud
    {
        static string solution(string arr)
        {
            

        }
        static void Main(string[] args)
        {
            int[] arr = { };
            Console.WriteLine(solution(arr));
        }
    }
}
