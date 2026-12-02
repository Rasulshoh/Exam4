//task1
//интерфейс як метод таёр мекнем барои хама задачахо ки ура ранги инхеретенс (яьне наследия мегирем ай у ) ва бо медт кор мекнем 
//интерфейс бо харфи калон (I)ва баьд номи клас ё метод навшта мешавад 
//фарки он аз абсрак клас да онай ки абсрак класда абект сохта наметонем 
//ва метод агар абсрак монда шавад танхо дар класи абсраткти е дар класи ки аз он мерос гирифтай истифода карда метавоне

// task4
// ин списални клас буда барои рол навштан яьне ном навистан ки баьд он номоро ё ролорра файрорд кнем бе хатоги и кори моро 
// хело ва хелохам осн мекунад ин барои разработчикон пешина барои хато накардан дар маьлумот истифода мебурданд

//task3
// ин шакли умими буда яьне як тип барои хамаи типо дар ки метавонем уро дар хама холат алиш кнем типша
// у бо <T> навишта мешавад ки и симбола хамаи праграмистои умими чахон интихоб карданд яьне <T> ин Type мебошад

//task2
// ин сифни ки барои истифодаи бурдани ва сохтани обект лозим аст 
// аз ин клас абект сохта намешава метод ва перемения статики дора  


//task5


// int n = int.Parse(Console.ReadLine());
//         int[] arr = new int[n];

//         for (int i = 0; i < n; i++)
//         {
//             arr[i] = int.Parse(Console.ReadLine());
//         }

//         Stack<int> intStack = new Stack<int>();
//         foreach (int number in arr)
//         {
//             intStack.Push(number);
//         }

// try
// {
//     for (int i = 0 ; i<= n ; i++)
//     {
//         System.Console.WriteLine($"Pop  {intStack.Pop()}" );
//     }
// }


// catch (Exception)
// {
//     System.Console.WriteLine("Чтото пошло не так :(");
// }




//task 6 

ILibrary library = new Library();

 while (true)
{

    System.Console.WriteLine("Vorid Kuned ");
    string vorid = Console.ReadLine();

    try
    {
        switch (vorid)
        {
            case "1":
            library.AddBook(book);
            break;

            case "2":
            library.DeleteBook(int id);
            break;


            case "3":
            library.DisplayBooks();
            break;

               case "4":
               library.UpdateBook();
               break;
               

        }
    }
}