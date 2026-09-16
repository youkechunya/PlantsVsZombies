using System.Collections.Generic;

public class TrainingQueue
{
    private List<UnitTechnology> list = new();

    public void Enqueue(UnitTechnology technology)
    {
        list.Add(technology);
    }

    public UnitTechnology Dequeue()
    {
        if (list.Count <= 0)
            return null;
        UnitTechnology tech = list[0];
        list.RemoveAt(0);
        tech.Training();
        return tech;
    }

    public void Remove(UnitTechnology technology)
    {
        List<UnitTechnology> temp = new(list);
        for (int i = list.Count - 1; i >= 0; i--)
        {
            if (list[i] == technology)
            {
                temp.RemoveAt(i);
                break;
            }
        }
        list = temp;
    }

    public void RemoveAll(UnitTechnology technology)
    {
        List<UnitTechnology> temp = new(list);
        for (int i = list.Count - 1; i >= 0; i--)
        {
            if (list[i] == technology)
            {
                temp.RemoveAt(i);
            }
        }
        list = temp;
    }

    public bool Contains(UnitTechnology technology)
    {
        return list.Contains(technology);
    }

    public int Count()
    {
        return list.Count;
    }
}
