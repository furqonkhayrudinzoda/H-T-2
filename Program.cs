// //1
// void Sum(int f)
// {
//     if(f<=0)return;
//     Sum(f-1);
//     Console.Write(f + " ");
// }
// int a = Convert.ToInt32(Console.ReadLine());
// Sum(a);


// //2
// void Nabarot(int f)
// {
//     if(f == 0)return;
//     Console.Write(f + " ");
//     Nabarot(f-1);
// }
// int a = Convert.ToInt32(Console.ReadLine());
// Nabarot(a);


// //3
// int Sum(int f)
// {
//     if(f <= 0)
//     {
//         return 0;
//     }
//      else
//     {
//         return f + Sum(f - 1);
//     }
// }
// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Sum(a));


// //4
// void Numbers(int f)
// {
//     if(f == 0) return;
//     Numbers(f / 10);
//     Console.Write(f % 10 + " ");
// }
// int a = Convert.ToInt32(Console.ReadLine());
// Numbers(a);


// //5
// int Shumora(int f)
// {
//     if(f == 0)return 0;
//     else
//     {
//         return 1 + Shumora(f / 10);
//     }
// }
// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine(Shumora(a));


// //6
// void Juft (int f)
// {
//     if(f<=0)return;
//     Juft(f-1);
//     if(f % 2 == 0)
//     {
//         Console.Write(f + " ");
//     }
// }
// void Toq (int f)
// {
//     if(f<=0)return;
//     Toq(f-1);
//     if(f % 2 != 0)
//     {
//         Console.Write(f + " ");
//     }
// }
// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("All even numbers from 1 to 20 are : ");
// Juft(a);

// Console.WriteLine();
// Console.WriteLine();

// Console.WriteLine("All odd numbers from 1 to 20 are : ");
// Toq(a);