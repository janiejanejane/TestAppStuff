using System;
using System.Collections.Generic;
using Polytoria.Datatypes;

namespace Polytoria.Datamodel;

public class Bee(string name) : Instance
{
    private int workDone = 0;


    public string Name {get;} = name;
    private float tiredness = 0;
    public float happiness => workDone * (25 - tiredness) / 10;


    public static new Bee New() => new("Bee");
    public static Bee New(string name) => new(name);

    public void Work()
    {
        if (tiredness == 25)
            return;

        tiredness += 5;
        workDone += 1;
    }

    public void Sleep()
    {
        if (tiredness == 0)
            return;
        
        tiredness /= 1.25f;
    }

    public override string ToString() => $"<{Name}: Happiness: {happiness:0.#}>";

    


}