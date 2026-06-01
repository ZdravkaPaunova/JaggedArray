using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad1pdf
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] grades =
            {
                {6,6,6,6,4,3,4,5,3,4,5,2,3 },
                {4,5,3,6,4,5,5,4,4,5,4,6,6 },
                {5,4,3,5,5,5,5,5,6,4,5,4,5 }
            };
            double[] sredenUspeh = new double[grades.GetLength(1)];
            double[] subjectGradeAvg= new double[grades.GetLength(0)];
            int excCount = 0;
            int countAvg = 0;
            for (int i = 0; i < grades.GetLength(0); i++)
            {
                if (i == 0) Console.Write("Мат: \t");
                else if (i == 1) Console.Write("Прог:\t");
                else if (i == 2) Console.Write("БЕЛ: \t");

                for (int j = 0; j < grades.GetLength(1); j++)
                {
                    Console.Write(grades[i, j] + "\t");
                }
                Console.WriteLine();
            }
            for (int i = 0; i<grades.GetLength(0); i++)
            {
                for (int j = 0; j<grades.GetLength(1); j++)
                {
                    
                    sredenUspeh[j]+=grades[i,j];
                    subjectGradeAvg[i]+=grades[i, j];
                    if(grades[i,j] ==6)
                    {
                        excCount++;
                    }
                    
                }
            }

            for(int p=0; p<sredenUspeh.Length; p++)
            {
                sredenUspeh[p]/=grades.GetLength(0);
                Console.WriteLine($"Student #{p}'s average grade: {sredenUspeh[p]:F2} ");
                if (sredenUspeh[p]>5.50) countAvg++; 
            }
            for(int m = 0; m<subjectGradeAvg.Length; m++)
            {
                subjectGradeAvg[m]/=grades.GetLength(1);
                if(m==0)Console.WriteLine($"Математика: {subjectGradeAvg[m]:F2}");
                if(m==1) Console.WriteLine($"Програмиране: {subjectGradeAvg[m]:F2}");
                if (m==2) Console.WriteLine($"Български език: {subjectGradeAvg[m]:F2}");
            }
            double maxVal = sredenUspeh[0];
            int maxIndex = 0;

            for (int i = 1; i < sredenUspeh.Length; i++)
            {
                if (sredenUspeh[i] > maxVal)
                {
                    maxVal = sredenUspeh[i];
                    maxIndex = i;
                }
            }

            Console.WriteLine($"\nНай-добър е ученик #{maxIndex} с успех {maxVal:F2}\nОбщ брой отлични оценки: {excCount} \nОбщ брой ученици със среден успех над 5.50: {countAvg}");

            int[,] adjustedGrades = new int[grades.GetLength(0), grades.GetLength(1)];

            for (int k = 0; k < grades.GetLength(0); k++)
            {
                for (int l = 0; l < grades.GetLength(1); l++)
                {
                    int currentGrade = grades[k, l];
                    if (currentGrade == 2 || currentGrade == 3)
                        adjustedGrades[k, l] = currentGrade + 1;
                    else
                        adjustedGrades[k, l] = currentGrade;
                }
            }

            Console.WriteLine("Нова таблица: ");
            for (int i = 0; i < adjustedGrades.GetLength(0); i++)
            {
                if (i == 0) Console.Write("Мат: \t");
                else if (i == 1) Console.Write("Прог:\t");
                else if (i == 2) Console.Write("БЕЛ: \t");

                for (int j = 0; j < adjustedGrades.GetLength(1); j++)
                {
                    Console.Write(adjustedGrades[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
