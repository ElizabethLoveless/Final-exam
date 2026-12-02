using System.Formats.Asn1;

Question1();
Question2();
Question3();
Question4();
Question5();
Question6();



static void Question1()
{
    System.Console.WriteLine("Welcome to CSCI ");
    System.Console.WriteLine("My motto is \"practice makes progress\"");
    System.Console.WriteLine("Time to write some code.");

}

static void Question2()
{
    string itemName = "Notebook";
    int Quantity = 3;
    Double price = 2.49;
    bool inStock = true;

 Console.WriteLine ("Item:" + itemName);
 Console.WriteLine ("Quantity:" + Quantity);
 Console.WriteLine ("Price:" + price);
 Console.WriteLine ("In stock:" + inStock);
}

static void Question3()

do
{
    Console.WriteLine("What is your name?");
    Console.WriteLine("How old are you?");
    Console.WriteLine("Hello, Maria! Next year you will be 20.");
while
    {
        
    }
    
}


static void Question4()
{
    Console.Write ("First Whole Number");
    int a = int.Parse (Console.ReadLine());
    Console.Write ("Second Whole Number");
    int b = int.Parse (Console.ReadLine());
    Console.WriteLine ($"{a} + {b} = {a + b}");
    Console.WriteLine ($"{a} - {b} = {a - b}");
    Console.WriteLine ($"{a} * {b} = {a * b}");
    Console.WriteLine ($"{a} / {b} = {a / b}");
    Console.WriteLine ($"{a} % {b} = {a % b}");
}


static void Question5()
{
    Console.Write ("Radius of a Circle");
    double.Parse = double.Radius (Console.ReadLine());
    double.Parse = Math.PI * Math.Pow (radius,2);
    Console.WriteLine ("Area" + Math.Round ("area,2"));



static void Question6()
{
    Console.Write("Score");
    int score = Convert.ToInt32 (Console.ReadLine());
    string grade;
    if (score >=90)
    {
        grade = "A";
    }
    else if (score >=80)
    {
        grade = "B";
    }
    else if (score >=70)
    {
        grade = "C";
    }
    else if (score >=60)
    {
        grade = "D";
    }
    else
    {
        grade = "F";
    }
}


