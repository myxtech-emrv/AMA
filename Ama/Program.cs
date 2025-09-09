
// Please implement a MultiValueDictionary class that supports the following operations:
// - Add a value to a key. If the value already exists, your MultiValueDictionary should store distinct values.
//    [1,"car"] is exists > Add new [1, "bus"]
//	 -if add [1, "car"] againg, just keep with one

// - Get a set of values by key.
//     key = 1:
//	 [1,"car"], [1,"bus"]
//	 key = 0;

// - Remove a value from a key.
// - Remove all values from a key.
// - etc, etc....


using Ama.MultiValueDic;
using System;

class Program
{
    static void Main(string[] args)
    {
        var multiValueDictionary = new MultiValueDictionary<int, string>
            {
                { 1, "car" },
                { 1, "bus" }
            };

        multiValueDictionary.Add(1, "car");

        Console.WriteLine("Values for key 1: " + string.Join(", ", multiValueDictionary.Get(1))); // Output: car, bus

    }
}



