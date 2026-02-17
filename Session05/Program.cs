using Session05.EnumExample;
using Session05.SystemEample;
using System.Xml;

namespace Session05
{
	internal class Program
	{
		static void Main(string[] args)
		{
			#region Part 01 Enum

			#region  Enum

			#region Example 01
			//Priority Pir01 = Priority.Medium;
			//Console.WriteLine($"First Pir = {Pir01}");

			//Priority defaultPir = default;
			//Console.WriteLine(defaultPir);

			#endregion

			#region Example 02
			//Task task = new Task();
			//task.Id = 10;
			//task.Title = "First Task";
			//task.Priority = Priority.High;


			#endregion

			#region Example 03
			//int[] PropValue = (int[])Enum.GetValues(typeof(Priority));
			//foreach(var Prop in PropValue)
			//	Console.WriteLine(Prop);

			//string[] PropName= Enum.GetNames(typeof(Priority));
			//foreach (var item in PropName)
			//{
			//	Console.WriteLine(item);

			//}



			#endregion

			#endregion

			#region Using Enum [if , Switch]


			#region if
			Seasson CuurrentSesson = Seasson.Winter;

			//if (CuurrentSesson ==Seasson.Summer)
			//	Console.WriteLine($"Current ssesson is summer");
			//else
			//	Console.WriteLine($"Current ssesson is not summer");


			#endregion

			#region switch 

			//switch (CuurrentSesson)
			//{
			//	case Seasson.Spring:
			//		Console.WriteLine("Spring");
			//		break;
			//	case Seasson.Summer:
			//		Console.WriteLine("Summer");
			//		break;
			//	case Seasson.Winter:
			//		Console.WriteLine("Winter");
			//		break;
			//	case Seasson.Autumn:
			//		Console.WriteLine("Autumn");
			//		break;
			//}

			//Priority TaskPir = Priority.High;

			//string Task = TaskPir switch
			//{
			//	Priority.Low=>"Cant wait",
			//	Priority.Medium=>"Soon",
			//	Priority.High => "Immediate",
			//	_ => "Unknown"

			//};
			//Console.WriteLine(Task);


			#endregion

			#endregion

			#region Enum Casting & Conversion

			#region Enum <-> Int

			//Enum To Int
			//Seasson seasson = Seasson.Winter;
			//int SessionNumber =(int) seasson;
			//Console.WriteLine($"SessionNumber= {SessionNumber}");

			//Int To Enum
			//int numValue = 10;
			////Seasson seasson =(Seasson) numValue;
			////Console.WriteLine($"Session = {seasson}");//invalid session

			//bool IsDefine = Enum.IsDefined(typeof(Seasson), numValue);
			//Console.WriteLine(IsDefine);

			//int numValue = 1;
			//Seasson seasson;

			//if (Enum.IsDefined(typeof(Seasson),numValue))
			//{
			//	seasson =(Seasson) numValue;
			//	Console.WriteLine(seasson);

			//}
			//else
			//{
			//	seasson = Seasson.Winter;
			//}
			//Console.WriteLine(seasson);


			#endregion

			#region Enum <-> String

			#region Enum To String 
			//Seasson mySession = Seasson.Spring;
			//string sessionName= mySession.ToString();
			//Console.WriteLine($"SessionName= {sessionName}");
			#endregion

			#region String To Enum 
			#region Parse ()
			//string validInput = "Summerr";
			//Seasson parsedSession =(Seasson) Enum.Parse(typeof(Seasson), validInput);
			//Console.WriteLine(parsedSession);

			#endregion

			#region TryParse()

			//string input01 = "Winter";
			//if(Enum.TryParse<Seasson>(input01,out Seasson result01))
			//{
			//	Console.WriteLine($"Result={result01}");
			//}

			//string input02 = "InvalidSession";
			//if(!Enum.TryParse<Seasson>(input02,out Seasson result02))
			//{
			//	Console.WriteLine(result02);

			//}

			//if(Enum.TryParse<Seasson>("SUMMER",true,out Seasson result))
			//{
			//	Console.WriteLine(result);
			//}


			#endregion
			#endregion

			#endregion

			#endregion

			#region Enum Example 

			//Student student = new Student();
			//Console.WriteLine("Please Enter Student Data");
			//int Id;
			//bool isPArsed;
			//do
			//{
			//	Console.Write("Id: ");
			//	isPArsed= int.TryParse(Console.ReadLine(), out Id);

			//} while (!isPArsed);
			//student.Id = Id;

			//Console.Write("Name : ");
			//student.Name=Console.ReadLine();

			//Gender stdGender;
			//do
			//{
			//	Console.Write("Gender :");
			//	isPArsed= Enum.TryParse(Console.ReadLine(),out stdGender);

			//}while(!isPArsed|| ! Enum.IsDefined(stdGender));
			//student.Gender = stdGender;

			//Branch stdBranch;
			//do
			//{
			//	Console.Write("Branch :");
			//	isPArsed= Enum.TryParse<Branch>(Console.ReadLine(), out stdBranch);
			//}while (!isPArsed || !Enum.IsDefined(typeof(Branch), stdBranch));

			//student.Branch = stdBranch;
			//Console.Clear();
			//Console.WriteLine($" Hello {student.Name} , Welcom toRoute\n Your Branch is {student.Branch}");
			#endregion


			#endregion

			#region Part 02 Array 

			#region 1D Array

			#region Declaration
			//int[] arr01;//Declaration
			//arr01 = new int[3];
			//arr01[0] = 10;
			//arr01[1] = 20;
			//arr01[2] = 30;
			//int[] arr02 = new int[5];

			//inatallize with value
			//int[] arr03 =  { 10, 20, 30, 40, 50 };





			#endregion

			#region Example 01
			//int[] scores = { 10, 50, 20, 25, 30 };
			//int Max=scores[0];
			//for(int i = 1; i < scores.Length; i++)
			//{
			//	if (scores[i] >Max)
			//		Max=scores[i];
			//}
			//Console.WriteLine($"MaxValue= {Max}");

			#endregion

			#region Example 02
			//const int size = 3;
			//int[] numbers= new int[size];
			//for(int i = 0; i < numbers.Length; i++)
			//{
			//	Console.WriteLine($"Entry {i+1} of {numbers.Length}");
			//	while (true)
			//	{
			//		Console.WriteLine("Please enter postive number");
			//		if(int.TryParse(Console.ReadLine(),out int num) && num >= 0)
			//		{
			//			numbers[i] = num;
			//			break;

			//		}
			//		Console.ForegroundColor = ConsoleColor.Red;
			//		Console.WriteLine("Invalid input please enter postive number");
			//		Console.ResetColor();
			//	}
			//}
			//Console.Clear();
			//for(int i=0; i < numbers.Length; i++)
			//{
			//	Console.WriteLine($"Number[{i}] = {numbers[i]}");
			//}

			#endregion

			#endregion

			#region 2D Array 
			int[,] marks = { { 50, 70, 90 }, { 100, 60, 40 }, { 85, 95, 60 } };


			#region Nested For
			//for(int row =0;row< marks.GetLength(0); row++)
			//{
			//	Console.WriteLine($"Marks os student {row +1}");
			//	for(int col = 0; col < marks.GetLength(1); col++)
			//	{
			//		Console.WriteLine($"Sub {col +1} : {marks[row,col]}");

			//	}
			//	Console.WriteLine();
			//}



			#endregion

			#region flat iteration

			//for(int i=0; i < marks.Length; i++)
			//{
			//	Console.WriteLine(marks[i/marks.GetLength(1),i% marks.GetLength(1)]+ " ");
			//}

			//foreach (var i in marks)
			//	Console.WriteLine(i + " ");


			#endregion

			#region Sum Of Values

			//int total = 0;
			//foreach(var item in marks )
			//{
			//	total += item;
			//}
			//Console.WriteLine(total);


			//for(int row =0; row < marks.GetLength(0); row++)
			//{
			//	int rowsum = 0;
			//	for(int col=0; col < marks.GetLength(1); col++)
			//	{

			//		rowsum +=marks[row, col];
			//	}
			//	Console.WriteLine($"Row {row} Sum {rowsum}");
			//}
			#endregion

			#endregion

			#endregion

			#region Part 03 User-Defined Functions


			#region Function Prototype
			//PrintMessage(null);
			//PrintMessage(1);
			//int result = Add(10, 20);
			//Console.WriteLine($"Result = {result}");
			int[] numbers = { 10, 20, 30 };
			double result= CalcAverage(numbers);
			Console.WriteLine(result);
			#endregion

			#region Function Parameters Passing By Value

			#region Value Type 

			#endregion

			#region Reference Type

			#endregion

			#endregion

			#region Function Parameters Passing By Ref

			#region Value Type 

			#endregion

			#region Reference Type

			#endregion

			#endregion

			#region Function Parameters [Reference Type] Example 02 

			#region Passing By Value 


			#endregion

			#region Passing By Ref 


			#endregion

			#endregion

			#region Function Parameters [Passing By out]

			#endregion

			#region Function Parameters Optional & Named Parameters


			#endregion

			#region Function Parameters [Params]


			#endregion

			#endregion
		}

		#region Function 
		//static method [class member method]
		//Instance method [object member method]

		static void PrintMessage(string? name)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				Console.WriteLine("Hello World");
			}else
			{
				Console.WriteLine($"Hello {name}");
			}

			#endregion
		}

		static int Add(int x, int y)
		{
			return x + y;
		}
		static double CalcAverage(int[] numbers)
		{
			int sum = 0;
			foreach(var item in numbers)
				sum+=item;
			return sum / numbers.Length;
		}
	}
}
