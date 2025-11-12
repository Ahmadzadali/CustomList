using Custom.Exceptions;
using System;
using System.Reflection;

namespace Custom;

public class CustomList<T>
{
    private T[] items;
    private int _count;
    public int Count { get { return _count; } }
    public int Capacity { get { return items.Length; } }

    public CustomList()
    {
        items = new T[1];
        _count = 0;
    }
    public void Capacityy()
    {
        if (_count >= Capacity)
        {
            T[] nItems = new T[Capacity * 2];
            for (int i = 0; i < items.Length; i++)
            {
                nItems[i] = items[i];
            }
            items = nItems;
        }
    }
    public void Add(T item)
    {
        Capacityy();
        items[_count] = item;
        _count++;
    }
    public override string ToString()
    {
        string result = "";
        for (int i = 0; i < _count; i++)
        {
            result += items[i] + " ";
        }
        return result;
    }
    public void AddRange(T[] arr)
    {
        if(typeof(T) == typeof(string))
        {
            throw new InvalidConvertException("String type is not acceptable");
        }
        for (int i = 0; i < arr.Length; i++)
        {
            Add(arr[i]);
        }
    }
    public void Insert(int index, T item)
    {
        if (index < 0 || index > _count)
            throw new IndexorException("Index is invalid");
        Capacityy();
        for(int i = _count; i > index; i--)
        {
            items[i] = items[i-1];
        }
        items[index] = item;
        _count++;
    }
    public void InsertRange(int index, T[] arr)
    {
        for(int i = 0; i < arr.Length; i++)
        {
            Insert(index+i, arr[i]);
        }
    }
    public void Find(T value)
    {
        for(int i = 0; i< _count; i++)
        {
            if (items[i].Equals(value))
            {
                Console.WriteLine($"{items[i]} finded ");
                return;
            }
        }
        Console.WriteLine("Not Found");
    }
    public bool Remove(T item)
    {
        for (int i = 0; i < _count; i++)
        {
            if (items[i].Equals(item))
            {
                for (int j = i; j < _count - 1; j++)
                {
                    items[j] = items[j + 1];
                }
                _count--;
                return true;
            }
        }
        return false; 
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index > _count)
            throw new IndexorException("Index is invalid");
        for (int i = index; i < _count - 1; i++)
        {
            items[i] = items[i + 1];
        }
        _count--;
    }
    public void Clear()
    {
        _count = 0;
    }
}
