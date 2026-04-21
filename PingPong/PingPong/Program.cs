using System;
using System.Linq;
using System.Threading;

//ALTERAÇÃO: bordas arcade (novo conjunto de caracteres)
const int fieldLength = 50;
const int fieldWidth = 15;

const char horizontal = '═';
const char vertical = '║';
const char topLeft = '╔';
const char topRight = '╗';
const char bottomLeft = '╚';
const char bottomRight = '╝';

// ALTERAÇÃO: linha agora usa "═" em vez de '*'
string line = new string(horizontal, fieldLength - 2);

const int racketLength = fieldWidth / 4;
const char racketTile = '|';

int leftRacketHeight = 0;
int rightRacketHeight = 0;

int ballX = fieldLength / 2;
int ballY = fieldWidth / 2;
const char ballTile = 'O';

bool isBallGoingDown = true;
bool isBallGoingRight = true;

int leftPlayerPoints = 0;
int rightPlayerPoints = 0;

int scoreboardX = fieldLength / 2 - 2;
int scoreboardY = fieldWidth + 1;

while (true)
{
    Console.CursorVisible = false;

    Console.ForegroundColor = ConsoleColor.Green;
    Console.SetCursorPosition(0, 0);
    Console.Write(topLeft + line + topRight);

    for (int i = 1; i < fieldWidth; i++)
    {
        Console.SetCursorPosition(0, i);
        Console.Write(vertical);

        Console.SetCursorPosition(fieldLength - 1, i);
        Console.Write(vertical);
    }

    Console.SetCursorPosition(0, fieldWidth);
    Console.Write(bottomLeft + line + bottomRight);

    Console.ForegroundColor = ConsoleColor.Magenta;

    for (int i = 0; i < racketLength; i++)
    {
        Console.SetCursorPosition(1, i + 1 + leftRacketHeight);
        Console.Write(racketTile);

        Console.SetCursorPosition(fieldLength - 2, i + 1 + rightRacketHeight);
        Console.Write(racketTile);
    }

    while (!Console.KeyAvailable)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;

        Console.SetCursorPosition(ballX, ballY);
        Console.Write(ballTile);

        Thread.Sleep(50);

        Console.SetCursorPosition(ballX, ballY);
        Console.Write(" ");

        if (isBallGoingDown) ballY++;
        else ballY--;

        if (isBallGoingRight) ballX++;
        else ballX--;

        if (ballY == 1 || ballY == fieldWidth - 1)
        {
            isBallGoingDown = !isBallGoingDown;
        }

        // ALTERAÇÃO: colisão raquete esquerda com direção baseada no impacto
        if (ballX == 2)
        {
            if (ballY >= leftRacketHeight + 1 && ballY <= leftRacketHeight + racketLength)
            {
                int hitPos = ballY - leftRacketHeight;
                int mid = racketLength / 2;

                // ALTERAÇÃO: rebote com ângulo baseado na posição da raquete
                if (hitPos < mid)
                    isBallGoingDown = false;   // vai para cima
                else if (hitPos > mid)
                    isBallGoingDown = true;    // vai para baixo
                // se for no meio mantém trajetória vertical

                isBallGoingRight = true; // ALTERAÇÃO: sempre volta para a direita
            }
            else
            {
                rightPlayerPoints++;
                ballY = fieldWidth / 2;
                ballX = fieldLength / 2;

                Console.SetCursorPosition(scoreboardX, scoreboardY);
                Console.WriteLine($"{leftPlayerPoints} | {rightPlayerPoints}");

                if (rightPlayerPoints == 10)
                    goto outer;
            }
        }

        // ALTERAÇÃO: colisão raquete direita com direção baseada no impacto

        if (ballX == fieldLength - 3)
        {
            if (ballY >= rightRacketHeight + 1 && ballY <= rightRacketHeight + racketLength)
            {
                int hitPos = ballY - rightRacketHeight;
                int mid = racketLength / 2;

                // ALTERAÇÃO: rebote com ângulo baseado na posição da raquete
                if (hitPos < mid)
                    isBallGoingDown = false;   // sobe
                else if (hitPos > mid)
                    isBallGoingDown = true;    // desce
                // meio mantém trajetória

                isBallGoingRight = false; // ALTERAÇÃO: sempre volta para a esquerda
            }
            else
            {
                leftPlayerPoints++;
                ballY = fieldWidth / 2;
                ballX = fieldLength / 2;

                Console.SetCursorPosition(scoreboardX, scoreboardY);
                Console.WriteLine($"{leftPlayerPoints} | {rightPlayerPoints}");

                if (leftPlayerPoints == 10)
                    goto outer;
            }
        }
    }

    switch (Console.ReadKey(true).Key)
    {
        case ConsoleKey.UpArrow:
            if (rightRacketHeight > 0) rightRacketHeight--;
            break;

        case ConsoleKey.DownArrow:
            if (rightRacketHeight < fieldWidth - racketLength - 1)
                rightRacketHeight++;
            break;

        case ConsoleKey.W:
            if (leftRacketHeight > 0) leftRacketHeight--;
            break;

        case ConsoleKey.S:
            if (leftRacketHeight < fieldWidth - racketLength - 1)
                leftRacketHeight++;
            break;
    }

    for (int i = 1; i < fieldWidth; i++)
    {
        Console.SetCursorPosition(1, i);
        Console.Write(" ");

        Console.SetCursorPosition(fieldLength - 2, i);
        Console.Write(" ");
    }
}

outer:

Console.Clear();
Console.SetCursorPosition(0, 0);

if (rightPlayerPoints == 10)
    Console.WriteLine("Right player won!");
else
    Console.WriteLine("Left player won!");