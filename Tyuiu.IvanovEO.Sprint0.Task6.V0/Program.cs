using Tyuiu.IvanovEO.Task6.V0.Lib;

int[] arraynums = new int[] {1, 2 ,3 ,4 ,5 };
Console.WriteLine("Cумма элементов массива = " + DataService.AdditionArray(arraynums));
Console.WriteLine("Разность элементов массива = " + DataService.SubtractionArray(arraynums));
Console.WriteLine("Произведение элементов массива = " + DataService.MultiplicationArray(arraynums));
Console.ReadKey();