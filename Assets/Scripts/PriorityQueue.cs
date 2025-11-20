using UnityEngine;
using System.Collections.Generic;
using System;

public class PriorityQueue<T>
{
    private List<Tuple<T, int>> elements = new List<Tuple<T, int>>();

    public int Count
    {
        get{return elements.Count;}
    }

    public T Dequeue()
    {
        int index = 0;
        for (int i = 0; i < elements.Count; i++)
        {
            if (elements[i].Item2<elements[index].Item2)
            index = i;
        }
        T bestitem = elements[index].Item1;
        elements.RemoveAt(index);
        return bestitem;
    }

    public void Enqueue(T element, int priority)
    {
        elements.Add(Tuple.Create(element, priority));
    }
}
