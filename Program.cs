//1)İki ədədi toplayan method yazın.

//string number1 = Console.ReadLine();
//int input = int.Parse(number1);

//string number2 = Console.ReadLine();
//int input2 = int.Parse(number2);

//int Plas(int a,int b)
//{
//    int sum = 0;
//    sum = a + b;
//    return sum;


//}

//Console.WriteLine(Plas(input, input2)); 



//2)Verilən ədədin cüt və ya tək olduğunu yoxlayan method yazın.



//string number1 = Console.ReadLine();
//int input = int.Parse(number1);


//string Cutluk(int a)
//{
//    if (a % 2 == 0)
//    {
//        return "cut";
//    }
//    else
//    {
//        return "tek";
//    }


//}

//Console.WriteLine(Cutluk(input));



//3)Array - dəki bütün ədədlərin cəmini tapan method yazın.


//int[] arr = [1, 5, 6, 9, 8, 7, 6];

//int Sum(int[] arryik)
//{
//    int sum = 0;

//    foreach (var item in arryik)
//    {
//        sum += item;
//    }

//    return sum;

//}

//Console.WriteLine(Sum(arr)); 



//4)Verilən string-i böyük hərflərlə qaytaran method yazın.


//string text = "salam";

//string Metod(string txt)
//{
//    return txt.ToUpper();
//}

//Console.WriteLine(Metod(text)); 




//5)Array - dəki ən böyük elementi tapan method yazın.


//int[] arr = [1, 55, 6, 7, 99, 88, 3, 4, 66];

//int Max(int[] arrayik)
//{
//    int biggest = arrayik[0];

//    foreach (var item in arrayik)
//    {
//        if (item > biggest)
//        {
//            biggest = item;
//        }
//    }
//    return biggest;
//}

//Console.WriteLine(Max(arr)); 




//6)Verilən ədədin faktorialını hesablayan method yazın.


//string number1 = Console.ReadLine();
//int input = int.Parse(number1);

//int Faktorial(int a)
//{
//    int startvalue = 1;
//    int res = 1;
//    if (a != 0)
//    {
//        while (startvalue<=a)
//        {
//            res = res * startvalue;
//            startvalue++;
//        }

//    }
//    else
//    {
//        Console.WriteLine("incorreck type!");
//    }

//    return res;


//}

//Console.WriteLine(Faktorial(input));





//7)Verilən sözün uzunluğunu qaytaran method yazın.


//string text = "salam";

//int Lens(string txt)
//{
//    return txt.Length;
//}

//Console.WriteLine(Lens(text));



//8)Array - də neçə element olduğunu qaytaran method yazın.


//int[] numbers = [1,5,7,9,88,6,3,1];

//int Lens(int[] arr)
//{
//    return arr.Length;
//}

//Console.WriteLine(Lens(numbers));



//9)Verilən ədədin müsbət, mənfi və ya sıfır olduğunu göstərən method yazın.

//string input = Console.ReadLine();
//int num = int.Parse(input);

//string Checker(int number)
//{
//    if (number > 0)
//    {
//        return "musbet";
//    }
//    else if (number < 0)
//    {
//        return "menfi";
//    }
//    else
//    {
//        return "sifir";
//    }
//}

//Console.WriteLine(Checker(num));



//10)Verilən string daxilində "a" hərfinin olub-olmadığını yoxlayan method yazın.

//string text = "salam";

//string Checker(string txt)
//{
//    if (txt.Contains("a"))
//    {
//        return "movcuddur";
//    }
//    else
//    {
//        return "movcud deyil";
//    }
//}

//Console.WriteLine(Checker(text));




