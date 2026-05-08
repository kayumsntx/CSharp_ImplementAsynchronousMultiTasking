using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_ImplementAsynchronousMultiTasking
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
			try
			{
				await DoTask();
			}
			catch (Exception ex)
			{

				Console.WriteLine(ex.Message);
			}
			finally
			{
				Console.ReadLine();
			}
        }

     private async static Task DoTask()
        {
			Console.Title = "The 7 Wonders of Asynchronous Operation";
			Console.WriteLine("-----------------------Asynchronous Performation-------------------");
			await RunDemonstration();
        }

        private static async Task RunDemonstration()
        {
			Console.WriteLine("1: Task Factory.StartNew");
			await Task.Factory.StartNew(() => Console.WriteLine("Factroy: Legacy Approach"));
			Console.WriteLine();

			Console.WriteLine("2: Task Constructor");
			Task actionTask = new Task(new Action(HandleActionDelegate));
			actionTask.Start();
			await actionTask;
			Console.WriteLine();

			Console.WriteLine("3: Task using annonymous delegate");
			Task delegateTask = new Task(delegate { Console.WriteLine("Delegate: The Classic Way"); });
			delegateTask.Start();
			await delegateTask;
			Console.WriteLine();

			Console.WriteLine("4: Lambda+Name Method(Expression)");
			Task LambdaNamed = new Task(() => ExecuteNamedMethod());
			LambdaNamed.Start();
			await LambdaNamed;
			Console.WriteLine();

			Console.WriteLine("5: Lambda + annonymus Method");
			Task lambdaAnnonumous = new Task(() => { Console.WriteLine("perfect for multiline logic"); });
			lambdaAnnonumous.Start();
			await lambdaAnnonumous;
			Console.WriteLine();

			Console.WriteLine("6: Industry Standard");
			await ExecuteModernTask();
			await Task.Delay(1000);
			Console.WriteLine();

			Console.WriteLine("7: Task.FromResult (Optimized Returns)");
			await DemonstrateFromResult();

			
        }

        private static async Task DemonstrateFromResult()
        {
			Console.WriteLine("Enter First Number: ");
			int num1 = Convert.ToInt16(Console.ReadLine());
			Console.WriteLine("Enter second Number: ");
			int num2 = Convert.ToInt16(Console.ReadLine());
			int sum = await Task.FromResult(num1 + num2);
			Console.WriteLine($"Result of {num1}+{num2}={sum}");
        }

        private static async Task ExecuteModernTask()
        {
			await Task.Run(async () =>
			{
				await Task.Delay(1000);
				Console.WriteLine("Fast, Clean and Efficient syntex");
			});
        }

        private static void ExecuteNamedMethod()
        {
			Console.WriteLine("Task Lambda Named Method");
        }

        private static void HandleActionDelegate()
        {
			Console.WriteLine("Action Wrapping Delegate");
        }
    }
}
