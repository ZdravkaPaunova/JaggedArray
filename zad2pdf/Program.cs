using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace zad2pdf
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.Write("Брой филми: ");
            int n = int.Parse(Console.ReadLine());
            Console.ResetColor();
            double[][] films=new double[n][];
            string[] filmsNames = new string[n];
            double[] averageRating=new double[n];

            for (int i = 0; i < n; i++)
            {
                Console.ForegroundColor= ConsoleColor.Blue;
                Console.Write($"\nФилм №{i+1}: ");
                filmsNames[i]=Console.ReadLine();
                Console.Write("Брой на зрителите, които са го оценили: ");
                int count = int.Parse(Console.ReadLine());
                Console.ResetColor();
                films[i]=new double[count];
                for (int j = 0; j < count; j++)
                {
                    double rating = -1;
                    
                    do
                    {
                        Console.ForegroundColor=ConsoleColor.Blue;
                        Console.Write("Оценка: ");
                        rating = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                        Console.ResetColor() ;
                        if (rating<0 || rating>10)
                        {
                            Console.ForegroundColor=ConsoleColor.Red;
                            Console.WriteLine("Невалидна оценка. ");
                            Console.ResetColor();
                        }
                    } while (rating<0 || rating>10);
                    films[i][j]=rating;
                    averageRating[i]+=rating;
                }
                averageRating[i]/=films[i].Length;
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\n Средна оценка на филма: {averageRating[i]:F2}");
                Console.ResetColor();

            }
            int bestRatingsCount = 0;
            int averageRatingOverEight = 0;
            Console.ForegroundColor= ConsoleColor.DarkRed;
            for(int i=0;i<films.Length;i++)
            {
                if (averageRating[i]==averageRating.Max())
                {
                    Console.WriteLine($"\nФилма с най-висока средна оценка: {filmsNames[i]}, {averageRating[i]:F2}");
                }
                if (averageRating[i]>8)
                {
                    averageRatingOverEight++;
                }

                for (int j = 0; j<films[i].Length; j++)
                {
                    if (films[i][j]==10)
                    {
                        bestRatingsCount++;
                    }
                }

            }
            Console.ResetColor();
            Console.ForegroundColor= ConsoleColor.Green;
            Console.WriteLine($"\nОбщ брой оценки 10: {bestRatingsCount}");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nБрой филми със средна оценка над 8: {averageRatingOverEight} \n");
            Console.ResetColor();
           
            
            
            PrintTable(films, filmsNames, "Таблица на всички филми :");
            Console.ResetColor();

            double[][] adjustedRatings = new double[films.Length][];
            for (int i = 0; i<films.Length; i++)
            {
                adjustedRatings[i]=new double[films[i].Length];
                for(int j=0;j<films[i].Length; j++)
                {
                    if (films[i][j]<5)
                    {
                        adjustedRatings[i][j] = films[i][j]+1;
                    }else if (films[i][j]>8){
                        adjustedRatings[i][j]=10;
                    }
                    else
                    {
                        adjustedRatings[i][j]=films[i][j];
                    }
                }
            }
            PrintTable(adjustedRatings, filmsNames, "Подновена таблица на всички филми: ");
        }
        static void PrintTable(double[][] table, string[] namesOfFilms, string message)
        {
            Console.ForegroundColor=ConsoleColor.Magenta;
            Console.WriteLine(message);
            int counter = 0;
            foreach (double[] row in table)
            {
                Console.Write($"{namesOfFilms[counter]}: ");
                foreach (double el in row)
                {
                    Console.Write($"{el}   ");
                }
                Console.WriteLine('\n');
                counter++;
            }
            Console.ResetColor();
        }
    }
}
