// Define main stuff
Random random = new Random();

start:
Console.WriteLine("Це днд куби вибирайте що треба цифрами");

Console.WriteLine("How many times?");   //Checks How many cubs you want to throw
int trows = Convert.ToInt32(Console.ReadLine());

Console.Write("Chose type of dnd cube:");  //menu relay
Console.WriteLine("[1]Normal  [2]Odd(1d3,etc)");
int type = Convert.ToInt32(Console.ReadLine());



if (type == 1) //normal type
{
//Choice of type
string[] dice = { "d2", "d4", "d6", "d8", "d10", "d12", "d20", "d100" }; 
for (int i = 0; i < dice.Length; i++)
{
    Console.WriteLine($"[{i}] {trows}{dice[i]}");
}


//Random
int[] choice = { 2, 4, 6, 8, 10, 12, 20, 100};
int choice228 = Convert.ToInt32(Console.ReadLine());
int allScores = 0;
for (int trow = 1; trow <= trows; trow++)
 {
     int score = random.Next(0, choice[choice228]);
     allScores += score;
 }
//Result + Exit
Console.WriteLine($"You got: {allScores}");
Console.WriteLine("[1] Throw again [2]Exit");
int exit = Convert.ToInt32(Console.ReadLine());
    if (exit == 1)
    {
        goto start;
    }
    else{return;}
}



else if (type == 2) // bad type
{
//Choice of type
string[] dice = { "d3", "d5", "d7", "d9" };
for (int i = 0; i < dice.Length; i++)
{
    Console.WriteLine($"[{i}] {trows}{dice[i]}");
} 
//random
int[] choice = { 3, 5, 7, 9};
int choice228 = Convert.ToInt32(Console.ReadLine());
int allScores = 0;
for (int trow = 1; trow <= trows; trow++)
 {
     int score = random.Next(0, choice[choice228]);
     allScores += score;
 }

//Result + Exit
Console.WriteLine($"You got: {allScores}");
Console.WriteLine("[1] Throw again [2]Exit");
int exit = Convert.ToInt32(Console.ReadLine());
    if (exit == 1)
    {
        goto start;
    }
    else{return;}
}

else
{
    Console.Write("Soryy no option :3");
}