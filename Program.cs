int age = 16;
double height = 1.4;

bool hasAdult = true;

if ((age >= 14 && height >= 1.5) ||
    (height < 1.5 && hasAdult)) {
    Console.WriteLine("Можно кататься");
} else {
    Console.WriteLine("Пока нельзя");
}



