using System;


namespace Polytoria;
using Polytoria.Datamodel;


public class Project
{
    static void Main(string[] args)
    {
        Bee Maikha = Bee.New("Maikha");
        Maikha.AddTag("Worker");
        
        Maikha.Work();
        Maikha.Work();
        Maikha.Work();
        Maikha.Work();
        Maikha.Work();
        Maikha.Sleep();
        Maikha.Sleep();
        Maikha.Sleep();
        Maikha.Sleep();
        Maikha.Sleep();

        Console.WriteLine(Maikha);
    }
}