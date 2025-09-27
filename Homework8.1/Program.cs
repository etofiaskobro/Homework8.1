#region 1
//int[] array = { 1, 2, 3, 4, 10, 100 };
//if (array.Length < 2) 
//{
//    Console.WriteLine("Array must contain at least two elements"); 
//    return;
//}
//int max = int.MinValue;
//int secondMax = int.MinValue;
//foreach (int number in array)
//{
//    if (number > max)
//    {
//        secondMax = max;
//        max = number;
//    }
//    else if (number > secondMax && number != max)
//    {
//        secondMax = number;
//    }
//}
//if (secondMax == int.MinValue)
//{
//    Console.WriteLine("There is no second largest element");
//}
//else
//{
//    Console.WriteLine($"The second largest element is: {secondMax}");
//}






#endregion
#region 2 
//int[,] matrix = {
//    { 1, 5, 4,},
//    { 6, 7, 3,},
//    { 2, 9, 8,}
//    };
//int rows = matrix.GetLength(0);
//int cols = matrix.GetLength(1);

//int[] temp = new int[rows * cols];
//int index = 0;

//for (int i = 0; i < rows; i++)
//{
//    for (int j = 0; j < cols; j++)
//    {
//        temp[index++] = matrix[i, j];
//    }
//}
//Array.Sort(temp);
//index = 0;

//for (int i = 0; i < rows; i++)
//{
//    for (int j = 0; j < cols; j++)
//    {
//        matrix[i, j] = temp[index++];
//    }
//}
//Console.WriteLine("Sorted Matrix:");
//for (int i = 0; i < rows; i++)
//{
//    for (int j = 0; j < cols; j++)
//    {
//        Console.Write(matrix[i, j] + " ");
//    }
//    Console.WriteLine();
//}




#endregion
#region 3 
//int[] arry = { 1, 2, 3, 4, 5, 6, 10, 40 };
//    Console.WriteLine("Starter array:");
//        foreach (int num in arry)
//    Console.Write(num + " ");
//Console.WriteLine();

//Console.Write("Enter a index to delete num:");
//int idx = int.Parse(Console.ReadLine());

//if (index < 0 || idx >= arry.Length)
//{
//    Console.WriteLine("Invalid index");
//    return;
//}

//int[] newArr = new int[arry.Length - 1];

//for (int i = 0, j = 0; i < arry.Length; i++)
//{
//    if (i == idx) continue;
//    newArr[j++] = arry[i];
//}
//Console.WriteLine("Array after deletion:");
//foreach (int num in newArr)
//    Console.Write(num + " ");



#endregion
#region 4
//int[,] matr = {
//    { 1, 2, 3 },
//    { 5, 6, 7 },
//    { 9, 10, 11}
//    };
//int r = matr.GetLength(0);
//int c = matr.GetLength(1);
//int diagsum = 0; 
//for (int i = 0; i < r; i++)
//{
//    diagsum += matr[i, i];
//}
//Console.WriteLine($"Sum of main diagonal elements: {diagsum}");


#endregion