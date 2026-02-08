using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



void Main()
{

    Console.WriteLine("1 - notepad");
    Console.WriteLine("2 - google");
    Console.WriteLine("3 - calcualator");


    string choice = Console.ReadLine();


    switch (choice)
    {
        case "1":
            LaunchNotepad();
            break;
        case "2":
            LaunchBrowser("https://www.google.com");
            break;
        case "3":
            LaunchCalculator();
            break;
        default:
            Console.WriteLine("Error");
            break;
    }
}

static void LaunchNotepad()
{
    Process.Start("notepad.exe");
}

static void LaunchBrowser(string url)
{
    ProcessStartInfo psi = new ProcessStartInfo
    {
        FileName = url,
        UseShellExecute = true
    };
    Process.Start(psi);
}

static void LaunchCalculator()
{
    Process.Start(new ProcessStartInfo("calc") { UseShellExecute = true });
}

