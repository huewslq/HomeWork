# Вопросы
## Вопрос 1
#### Сколько элементов имеет следующий массив?
```1int[,,] numbers = new int[3, 2, 3];```
```
Варианты ответов
1 - 0
2 - 1
3 - 8
4 - 9
5 - 11
6 - 18
```
#### Ответ: 6

## Вопрос 2
#### Сколько измерений (размерность) имеет следующий массив?
```1int[,] numbers = new int[3, 3];```
#### Варианты ответов
```
1 - 1
2 - 2
3 - 3
4 - 6
```
#### Ответ: 2

## Вопрос 3
#### Что будет выведено на консоль в результате выполнения следующего кода:
```
int[][] nums = new int[3][];
nums[0] = new int[2] { 1, 2 };
nums[1] = new int[3] { 3, 4, 5 };
nums[2] = new int[5] { 6, 7, 8, 9, 10 };
Console.WriteLine(nums[3][2]);
```
#### Ответ: Ошибка индексации(Обращение к индексу которого нету) System.IndexOutOfRangeException:

## Вопрос 4
#### Дан следующий массив
```
int[][] nums = new int[3][];
nums[0] = new int[2] { 1, 2 };
nums[1] = new int[3] { 3, 4, 5 };
nums[2] = new int[5] { 6, 7, 8, 9, 10 };
```
#### Каким образом мы можем обратиться к числу 7 в этом массиве?
#### Варианты ответов
```
1 - nums[7]
2 - nums[2, 1]
3 - nums[2][1]
4 - nums[3]
5 - nums[3, 3]
6 - nums[3][3]
```
#### Ответ: nums[2][1]


# Практическое задание
```
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,,] mas = {
                { { 1, 2 },{ 3, 4 } },
                { { 4, 5 }, { 6, 7 } },
                { { 7, 8 }, { 9, 10 } },
                { { 10, 11 }, { 12, 13 }
                }
              };

            for (int i = 0; i < mas.GetLength(0); i++)
            {
                for (int j = 0; j < mas.GetLength(1); j++)
                {
                    for (int k = 0; k < mas.GetLength(2); k++)
                    {
                        Console.Write(mas[i, j, k]+ " ");
                    }
                }
            }
        }
    }
}
```
