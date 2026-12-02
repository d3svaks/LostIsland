//// H- ЭТО ИГРОК. T- ЭТО ДЕРЕВО / TREE  R- камень rock  F- FOOD/ еда. С-это костерок / кемп. ~ вода проще запомнить как волна 

using System;
using System.Text;

//// Констант
const int MaxHealth = 100;
const int MaxHunger = 100;
const int HungerLossPerTurn = 5;
const int HungerRestoreFromFood = 30;
const int HealthLossFromHunger = 15;

const int MapHeight = 10;
const int MapWidth = 12;

const int RequiredWood = 5;
const int RequiredStones = 3;

Console.OutputEncoding = Encoding.UTF8;

//// Характеристики игрока
int health = MaxHealth;
int hunger = MaxHunger;
int wood = 0;
int stones = 0;
int food = 0;

int posX = 1, posY = 1;

bool win = false;
bool gameOver = false;
bool exitGame = false; // переменная для выхода

//// Карта острова
string[] mapText =
{
    "############",
    "#..T....F..#",
    "#..R..T....#",
    "#F....R...~#",
    "#...T......#",
    "#..F...R.T.#",
    "#.....T....#",
    "#..R....C..#",
    "#..........#",
    "############"
};

char[,] map = new char[MapHeight, MapWidth];

for (int y = 0; y < MapHeight; y++)
{
    for (int x = 0; x < MapWidth; x++)
    {
        map[y, x] = mapText[y][x];
    }
}

//// Игровой цикл
while (!gameOver && !win && !exitGame)
{
    Console.Clear();

    Console.WriteLine("-----ЗАТЕРЯННЫЙ ОСТРОВ-----");

    Console.WriteLine();
    Console.WriteLine("Обозначения:");
    Console.WriteLine("H - Вы | T - Дерево | R - Камень");
    Console.WriteLine("F - Еда | C - Кемп | ~ - Водичкин");
    Console.WriteLine();

    //// Отрисовка карты
    for (int y = 0; y < MapHeight; y++)
    {
        for (int x = 0; x < MapWidth; x++)
        {
            if (x == posX && y == posY)
                Console.Write("H");
            else
                Console.Write(map[y, x]);
        }

        Console.WriteLine();
    }

    //// Характеристики игрока
    Console.WriteLine();
    Console.WriteLine("----- ВАШЕ СОСТОЯНИЕ -----");
    Console.WriteLine($"Здоровье: {health}/{MaxHealth}");
    Console.WriteLine($"Голод: {hunger}/{MaxHunger}");
    Console.WriteLine($"Древесина: {wood}");
    Console.WriteLine($"Камни: {stones}");
    Console.WriteLine($"Еда: {food}");

    Console.WriteLine();
    Console.WriteLine("----- УПРАВЛЕНИЕ -----");
    Console.WriteLine("W - Вверх | A - Влево | S - Вниз | D - Вправо");
    Console.WriteLine("E - Поесть | B - Построить костёр | Q - Выйти из игры");

    Console.WriteLine();
    Console.Write("Ваше действие: ");

    var key = Console.ReadKey(true);

    //// Обработка команд через switch
    switch (key.Key)
    {
        case ConsoleKey.Q:
            exitGame = true;
            break;

        case ConsoleKey.W:
        case ConsoleKey.A:
        case ConsoleKey.S:
        case ConsoleKey.D:
            int newX = posX;
            int newY = posY;

            //// Передвижение
            if (key.Key == ConsoleKey.W) newY--;
            else if (key.Key == ConsoleKey.S) newY++;
            else if (key.Key == ConsoleKey.A) newX--;
            else if (key.Key == ConsoleKey.D) newX++;

            //// Проверка движения
            if (newX >= 0 && newX < MapWidth && newY >= 0 && newY < MapHeight)
            {
                if (map[newY, newX] != '#' && map[newY, newX] != '~')
                {
                    posX = newX;
                    posY = newY;

                    //// собираем ресурсы
                    if (map[posY, posX] == 'T')
                    {
                        wood++;
                        map[posY, posX] = '.';
                        Console.WriteLine("Вы срубили дерево!");
                    }
                    else if (map[posY, posX] == 'R')
                    {
                        stones++;
                        map[posY, posX] = '.';
                        Console.WriteLine("Вы нашли камень!");
                    }
                    else if (map[posY, posX] == 'F')
                    {
                        food++;
                        map[posY, posX] = '.';
                        Console.WriteLine("Вы подобрали еду!");
                    }
                }
                else
                {
                    Console.WriteLine("Туда нельзя пройти! Там препятствие.");
                    Console.ReadKey();
                }
            }
            else
            {
                //// Проверка выхода за границу карты
                Console.WriteLine("Выход за границы карты запрещен!");
                Console.ReadKey();
            }
            break;

        case ConsoleKey.E:
            //// Кушаем
            if (food > 0)
            {
                food--;
                hunger += HungerRestoreFromFood;

                if (hunger > MaxHunger)
                    hunger = MaxHunger;

                Console.WriteLine("Вы поели!");
            }
            else
            {
                Console.WriteLine("У вас нет еды!");
            }
            Console.ReadKey();
            break;

        case ConsoleKey.B:
            //// Стройка костра
            if (map[posY, posX] == 'C' && wood >= RequiredWood && stones >= RequiredStones)
                win = true;
            else
            {
                Console.WriteLine("Недостаточно ресурсов или вы не у костра!");
                Console.ReadKey();
            }
            break;

        //// Обработка неверной команды
        default:
            Console.WriteLine("Неизвестная команда! Используйте W, A, S, D, E, B или Q.");
            Console.ReadKey();
            break;
    }

    //// Уменьшаем голод
    if (!exitGame)
    {
        hunger -= HungerLossPerTurn;

        if (hunger < 0)
            hunger = 0;

        //// Потеря здоровья от голода
        if (hunger == 0)
        {
            health -= HealthLossFromHunger;

            if (health < 0)
                health = 0;
        }

        //// Проверка смерти игрока
        if (health <= 0)
            gameOver = true;
    }
}

//// Конец игры
Console.Clear();

if (win)
{
    Console.WriteLine("ПОБЕДА!"); 
    Console.WriteLine("Вы построили сигнальный костёр!");
    Console.WriteLine("Спасатели скоро вас найдут!");
}
else if (gameOver)
{
    Console.WriteLine("ПОРАЖЕНИЕ!");
    Console.WriteLine("Вы не смогли выжить на острове...");
}
else if (exitGame)
{
    Console.WriteLine("Вы покинули игру.");
}

// Выводим итоговый счёт
Console.WriteLine($"Ваш итоговый счёт: Дерево - {wood}, Камни - {stones}, Еда - {food}, Здоровье - {health}");
Console.WriteLine();
Console.WriteLine("Нажмите любую клавишу для выхода...");
Console.ReadKey();