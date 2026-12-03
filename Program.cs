using System;
using System.Collections.Generic;

string word = "Google".ToLower();

int maxLives = 7;
int currentLives = maxLives;

bool win = false;

List<char> guessedLetters = new List<char>();

while (currentLives > 0 && !win)
{
    foreach (char c in word)
    {
        if (guessedLetters.Contains(c))
        {
            Console.Write(c);
        }
        else
        {
            Console.Write("_");
        }
    }

    Console.WriteLine("\nPlease guess a letter!");
    Console.WriteLine(currentLives + "/" + maxLives + " lives remaining.");

    if (!char.TryParse(Console.ReadLine(), out char guess) ||
        !char.IsLetter(guess))
    {
        Console.WriteLine("Please enter a single letter!");
        continue;
    }

    guess = char.ToLower(guess);

    if (guessedLetters.Contains(guess))
    {
        Console.WriteLine("You have already guessed this letter!");
        continue;
    }

    guessedLetters.Add(guess);

    if (word.Contains(guess))
    {
        Console.WriteLine("Correct!");
    }
    else
    {
        Console.WriteLine("Incorrect!");
        currentLives--;
    }

    bool wordComplete = true;

    foreach (char c in word)
    {
        if (!guessedLetters.Contains(c))
        {
            wordComplete = false;
            break;
        }
    }

    win = wordComplete;
}

if (win)
{
    Console.WriteLine("Congrats, you win!");
}
else
{
    Console.WriteLine("You lose.");
}

Console.WriteLine("The word was: " + word);